using System.Data;
using System.Text.RegularExpressions;
using AutoMapper;
using Hotel.Dominio.Entidades;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Dominio.Enums;
using Hotel.Dominio.InterfazAD;
using Hotel.Dominio.InterfazLN;
using Hotel.Dominio.ReglasNegocio;
using Hotel.LogicaNegocio.Servicios;
using Hotel.Utilitario;

namespace Hotel.LogicaNegocio.Implementaciones
{
    public class AuthLN : IAuthLN
    {
        private const int LongitudMinUsername = 3;
        private const int LongitudMaxUsername = 50;
        private const int LongitudMinPassword = 6;
        private const int LongitudMaxPassword = 100;
        private const int LongitudMaxNombreCompleto = 120;
        private const string NacionalidadPorDefecto = "Costarricense";

        private static readonly Regex RegexUsername = new(
            "^[a-zA-Z0-9._-]+$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant,
            TimeSpan.FromMilliseconds(250));

        private readonly IUnidadTrabajoEF _uow;
        private readonly IMapper _mapper;
        private readonly IRelojHotel _reloj;

        public AuthLN(IUnidadTrabajoEF uow, IMapper mapper, IRelojHotel reloj)
        {
            _uow = uow ?? throw new ArgumentNullException(nameof(uow));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _reloj = reloj ?? throw new ArgumentNullException(nameof(reloj));
        }

        public async Task<Result<LoginResponseDTO>> LoginAsync(LoginRequestDTO request)
        {
            if (request == null ||
                string.IsNullOrWhiteSpace(request.Username) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return Result<LoginResponseDTO>.Fail("Debe ingresar usuario y contraseña.", 400);
            }

            string userNorm = request.Username.Trim().ToLowerInvariant();

            var res = await _uow.TUsuario.ObtenerEntidadAsync(u => u.Username.ToLower() == userNorm);
            if (!res.Success)
                return Result<LoginResponseDTO>.Fail(res.Error, res.StatusCode);

            var usuario = res.Data;
            if (usuario == null ||
                !SeguridadHelper.VerifyPassword(request.Password, usuario.PasswordHash, out bool needsRehash))
            {
                return Result<LoginResponseDTO>.Fail("Usuario o contraseña incorrectos.", 401);
            }

            if (!usuario.Activo)
                return Result<LoginResponseDTO>.Fail("Este usuario se encuentra desactivado.", 403);

            if (needsRehash)
            {
                usuario.PasswordHash = SeguridadHelper.HashPassword(request.Password);
                var updRes = await _uow.TUsuario.ModificarAsync(usuario);
                if (!updRes.Success)
                    return Result<LoginResponseDTO>.Fail(updRes.Error, updRes.StatusCode);
            }

            return Result<LoginResponseDTO>.Ok(new LoginResponseDTO
            {
                UsuarioId = usuario.Id,
                Username = usuario.Username,
                NombreCompleto = usuario.NombreCompleto,
                Rol = usuario.Rol,
                ClienteId = usuario.ClienteId
            });
        }

        public async Task<Result<LoginResponseDTO>> RegistrarHuespedAsync(RegistroHuespedRequestDTO request)
        {
            if (request == null)
                return Result<LoginResponseDTO>.Fail("Los datos de registro son obligatorios.", 400);

            string? errUsername = ValidarUsername(request.Username);
            if (errUsername != null)
                return Result<LoginResponseDTO>.Fail(errUsername, 400);

            string? errPassword = ValidarPassword(request.Password);
            if (errPassword != null)
                return Result<LoginResponseDTO>.Fail(errPassword, 400);

            if (string.IsNullOrWhiteSpace(request.Nombres) || string.IsNullOrWhiteSpace(request.Apellidos))
                return Result<LoginResponseDTO>.Fail("Nombres y apellidos son obligatorios.", 400);

            if (string.IsNullOrWhiteSpace(request.NumeroDocumento) || string.IsNullOrWhiteSpace(request.Telefono))
                return Result<LoginResponseDTO>.Fail("Número de documento y teléfono son obligatorios.", 400);

            if (!ValidadorNegocio.EsEmailValido(request.Email))
                return Result<LoginResponseDTO>.Fail("El correo electrónico no tiene un formato válido.", 400);

            string? tipoDocNorm = ValidadorNegocio.NormalizarTipoDocumento(request.TipoDocumento);
            if (tipoDocNorm == null)
                return Result<LoginResponseDTO>.Fail("Tipo de documento inválido. Use DNI, Pasaporte o Cedula.", 400);

            string nombresLimpio = request.Nombres.Trim();
            string apellidosLimpio = request.Apellidos.Trim();
            string nombreCompleto = $"{nombresLimpio} {apellidosLimpio}";
            string nacionalidadLimpia = string.IsNullOrWhiteSpace(request.Nacionalidad)
                ? NacionalidadPorDefecto
                : request.Nacionalidad.Trim();

            string? errLongitud =
                ValidadorNegocio.ValidarLongitud(request.NumeroDocumento, 30, "NumeroDocumento") ??
                ValidadorNegocio.ValidarLongitud(nombresLimpio, 100, "Nombres") ??
                ValidadorNegocio.ValidarLongitud(apellidosLimpio, 100, "Apellidos") ??
                ValidadorNegocio.ValidarLongitud(nombreCompleto, LongitudMaxNombreCompleto, "NombreCompleto") ??
                ValidadorNegocio.ValidarLongitud(nacionalidadLimpia, 60, "Nacionalidad") ??
                ValidadorNegocio.ValidarLongitud(request.Email, 150, "Email") ??
                ValidadorNegocio.ValidarLongitud(request.Telefono, 30, "Telefono");

            if (errLongitud != null)
                return Result<LoginResponseDTO>.Fail(errLongitud, 400);

            string userNorm = request.Username.Trim().ToLowerInvariant();
            string docLimpio = request.NumeroDocumento.Trim();
            string docNorm = docLimpio.ToLowerInvariant();
            string emailNorm = request.Email.Trim().ToLowerInvariant();
            string telefonoLimpio = request.Telefono.Trim();

            await _uow.EmpezarTransaccionAsync(IsolationLevel.Serializable);
            try
            {
                var dupUser = await _uow.TUsuario.ContarAsync(u => u.Username.ToLower() == userNorm);
                if (!dupUser.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<LoginResponseDTO>.Fail(dupUser.Error, dupUser.StatusCode);
                }
                if ((dupUser.Data ?? 0) > 0)
                {
                    await RollbackSeguroAsync();
                    return Result<LoginResponseDTO>.Fail("El nombre de usuario ya está en uso.", 409);
                }

                var dupDoc = await _uow.TCliente.ContarAsync(c =>
                    c.TipoDocumento == tipoDocNorm && c.NumeroDocumento.ToLower() == docNorm);
                if (!dupDoc.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<LoginResponseDTO>.Fail(dupDoc.Error, dupDoc.StatusCode);
                }
                if ((dupDoc.Data ?? 0) > 0)
                {
                    await RollbackSeguroAsync();
                    return Result<LoginResponseDTO>.Fail("Ya existe un cliente con ese tipo y número de documento.", 409);
                }

                var dupEmail = await _uow.TCliente.ContarAsync(c => c.Email.ToLower() == emailNorm);
                if (!dupEmail.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<LoginResponseDTO>.Fail(dupEmail.Error, dupEmail.StatusCode);
                }
                if ((dupEmail.Data ?? 0) > 0)
                {
                    await RollbackSeguroAsync();
                    return Result<LoginResponseDTO>.Fail("Ya existe un cliente registrado con ese correo electrónico.", 409);
                }

                DateTime ahoraUtc = _reloj.UtcNow;

                var cliente = new Cliente
                {
                    TipoDocumento = tipoDocNorm,
                    NumeroDocumento = docLimpio,
                    Nombres = nombresLimpio,
                    Apellidos = apellidosLimpio,
                    Nacionalidad = nacionalidadLimpia,
                    Email = emailNorm,
                    Telefono = telefonoLimpio,
                    EsClienteFrecuente = false,
                    FechaRegistro = ahoraUtc
                };

                var insCli = await _uow.TCliente.InsertarAsync(cliente);
                if (!insCli.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<LoginResponseDTO>.Fail(insCli.Error, insCli.StatusCode);
                }

                var usuario = new Usuario
                {
                    Username = userNorm,
                    PasswordHash = SeguridadHelper.HashPassword(request.Password),
                    NombreCompleto = nombreCompleto,
                    Rol = RolUsuarioConst.Cliente,
                    ClienteId = cliente.Id,
                    Activo = true,
                    FechaCreacion = ahoraUtc
                };

                var insUsr = await _uow.TUsuario.InsertarAsync(usuario);
                if (!insUsr.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<LoginResponseDTO>.Fail(insUsr.Error, insUsr.StatusCode);
                }

                await _uow.CompletarTranAsync();

                return Result<LoginResponseDTO>.Ok(new LoginResponseDTO
                {
                    UsuarioId = usuario.Id,
                    Username = usuario.Username,
                    NombreCompleto = usuario.NombreCompleto,
                    Rol = usuario.Rol,
                    ClienteId = usuario.ClienteId
                }, 201);
            }
            catch
            {
                await RollbackSeguroAsync();
                return Result<LoginResponseDTO>.Fail("No se pudo completar el registro de huésped.", 500);
            }
        }

        public async Task<Result<IEnumerable<ETUsuario>>> ListarUsuariosAsync()
        {
            var res = await _uow.TUsuario.EjecutarConsultaAsync(q =>
                q.OrderBy(u => u.Rol).ThenBy(u => u.Username));

            if (!res.Success)
                return Result<IEnumerable<ETUsuario>>.Fail(res.Error, res.StatusCode);

            return Result<IEnumerable<ETUsuario>>.Ok(_mapper.Map<IEnumerable<ETUsuario>>(res.Data));
        }

        public async Task<Result<ETUsuario>> CrearUsuarioAsync(CrearUsuarioRequestDTO request)
        {
            if (request == null)
                return Result<ETUsuario>.Fail("Los datos del usuario son obligatorios.", 400);

            string? errUsername = ValidarUsername(request.Username);
            if (errUsername != null)
                return Result<ETUsuario>.Fail(errUsername, 400);

            string? errPassword = ValidarPassword(request.Password);
            if (errPassword != null)
                return Result<ETUsuario>.Fail(errPassword, 400);

            if (string.IsNullOrWhiteSpace(request.NombreCompleto))
                return Result<ETUsuario>.Fail("El nombre completo es obligatorio.", 400);

            string? errNombre = ValidadorNegocio.ValidarLongitud(
                request.NombreCompleto, LongitudMaxNombreCompleto, "NombreCompleto");
            if (errNombre != null)
                return Result<ETUsuario>.Fail(errNombre, 400);

            string? rolCanonico = NormalizarRol(request.Rol);
            if (rolCanonico == null)
                return Result<ETUsuario>.Fail("Rol inválido. Use Administrador, Recepcionista o Cliente.", 400);

            if (rolCanonico == RolUsuarioConst.Cliente &&
                (!request.ClienteId.HasValue || request.ClienteId.Value <= 0))
            {
                return Result<ETUsuario>.Fail(
                    "Un usuario con rol Cliente debe especificar un ClienteId válido.", 400);
            }

            string userNorm = request.Username.Trim().ToLowerInvariant();
            string nombreCompletoLimpio = request.NombreCompleto.Trim();

            await _uow.EmpezarTransaccionAsync(IsolationLevel.Serializable);
            try
            {
                int? clienteIdFinal = null;
                if (rolCanonico == RolUsuarioConst.Cliente)
                {
                    int clienteId = request.ClienteId!.Value;

                    var existeCli = await _uow.TCliente.ContarAsync(c => c.Id == clienteId);
                    if (!existeCli.Success)
                    {
                        await RollbackSeguroAsync();
                        return Result<ETUsuario>.Fail(existeCli.Error, existeCli.StatusCode);
                    }
                    if ((existeCli.Data ?? 0) == 0)
                    {
                        await RollbackSeguroAsync();
                        return Result<ETUsuario>.Fail("El cliente especificado no existe.", 404);
                    }

                    var cliYaVinculado = await _uow.TUsuario.ContarAsync(u =>
                        u.ClienteId == clienteId && u.Activo);
                    if (!cliYaVinculado.Success)
                    {
                        await RollbackSeguroAsync();
                        return Result<ETUsuario>.Fail(cliYaVinculado.Error, cliYaVinculado.StatusCode);
                    }
                    if ((cliYaVinculado.Data ?? 0) > 0)
                    {
                        await RollbackSeguroAsync();
                        return Result<ETUsuario>.Fail(
                            "El cliente especificado ya tiene un usuario activo vinculado.", 409);
                    }

                    clienteIdFinal = clienteId;
                }

                var dup = await _uow.TUsuario.ContarAsync(u => u.Username.ToLower() == userNorm);
                if (!dup.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETUsuario>.Fail(dup.Error, dup.StatusCode);
                }
                if ((dup.Data ?? 0) > 0)
                {
                    await RollbackSeguroAsync();
                    return Result<ETUsuario>.Fail("Ese nombre de usuario ya existe.", 409);
                }

                var usuario = new Usuario
                {
                    Username = userNorm,
                    PasswordHash = SeguridadHelper.HashPassword(request.Password),
                    NombreCompleto = nombreCompletoLimpio,
                    Rol = rolCanonico,
                    ClienteId = clienteIdFinal,
                    Activo = true,
                    FechaCreacion = _reloj.UtcNow
                };

                var ins = await _uow.TUsuario.InsertarAsync(usuario);
                if (!ins.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETUsuario>.Fail(ins.Error, ins.StatusCode);
                }

                await _uow.CompletarTranAsync();
                return Result<ETUsuario>.Ok(_mapper.Map<ETUsuario>(ins.Data), 201);
            }
            catch
            {
                await RollbackSeguroAsync();
                return Result<ETUsuario>.Fail("No se pudo crear el usuario.", 500);
            }
        }

        public async Task<Result<ETUsuario>> CambiarEstadoAsync(int usuarioId, bool activo, int? actorUsuarioId = null)
        {
            if (usuarioId <= 0)
                return Result<ETUsuario>.Fail("El identificador del usuario es inválido.", 400);

            if (actorUsuarioId.HasValue && actorUsuarioId.Value == usuarioId && !activo)
                return Result<ETUsuario>.Fail("Un administrador no puede desactivar su propia cuenta.", 409);

            await _uow.EmpezarTransaccionAsync(IsolationLevel.Serializable);
            try
            {
                var res = await _uow.TUsuario.ObtenerEntidadAsync(u => u.Id == usuarioId);
                if (!res.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETUsuario>.Fail(res.Error, res.StatusCode);
                }
                if (res.Data == null)
                {
                    await RollbackSeguroAsync();
                    return Result<ETUsuario>.Fail("Usuario no encontrado.", 404);
                }

                var usuario = res.Data;

                if (!activo &&
                    string.Equals(usuario.Rol, RolUsuarioConst.Administrador, StringComparison.OrdinalIgnoreCase))
                {
                    var otrosAdmins = await _uow.TUsuario.ContarAsync(u =>
                        u.Id != usuarioId &&
                        u.Activo &&
                        u.Rol == RolUsuarioConst.Administrador);
                    if (!otrosAdmins.Success)
                    {
                        await RollbackSeguroAsync();
                        return Result<ETUsuario>.Fail(otrosAdmins.Error, otrosAdmins.StatusCode);
                    }
                    if ((otrosAdmins.Data ?? 0) == 0)
                    {
                        await RollbackSeguroAsync();
                        return Result<ETUsuario>.Fail(
                            "No se puede desactivar el último administrador activo del sistema.", 409);
                    }
                }

                if (activo &&
                    !usuario.Activo &&
                    string.Equals(usuario.Rol, RolUsuarioConst.Cliente, StringComparison.OrdinalIgnoreCase) &&
                    usuario.ClienteId.HasValue)
                {
                    var otroUsuarioActivo = await _uow.TUsuario.ContarAsync(u =>
                        u.Id != usuarioId &&
                        u.ClienteId == usuario.ClienteId.Value &&
                        u.Activo);
                    if (!otroUsuarioActivo.Success)
                    {
                        await RollbackSeguroAsync();
                        return Result<ETUsuario>.Fail(otroUsuarioActivo.Error, otroUsuarioActivo.StatusCode);
                    }
                    if ((otroUsuarioActivo.Data ?? 0) > 0)
                    {
                        await RollbackSeguroAsync();
                        return Result<ETUsuario>.Fail(
                            "El cliente ya tiene otro usuario activo vinculado.", 409);
                    }
                }

                usuario.Activo = activo;
                var upd = await _uow.TUsuario.ModificarAsync(usuario);
                if (!upd.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETUsuario>.Fail(upd.Error, upd.StatusCode);
                }

                await _uow.CompletarTranAsync();
                return Result<ETUsuario>.Ok(_mapper.Map<ETUsuario>(upd.Data));
            }
            catch
            {
                await RollbackSeguroAsync();
                return Result<ETUsuario>.Fail("No se pudo actualizar el estado del usuario.", 500);
            }
        }

        public async Task<Result<bool>> EliminarUsuarioAsync(int usuarioId, int? actorUsuarioId = null)
        {
            if (usuarioId <= 0)
                return Result<bool>.Fail("El identificador del usuario es inválido.", 400);

            if (actorUsuarioId.HasValue && actorUsuarioId.Value == usuarioId)
                return Result<bool>.Fail("Un administrador no puede eliminar su propia cuenta.", 409);

            await _uow.EmpezarTransaccionAsync(IsolationLevel.Serializable);
            try
            {
                var res = await _uow.TUsuario.ObtenerEntidadAsync(u => u.Id == usuarioId);
                if (!res.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<bool>.Fail(res.Error, res.StatusCode);
                }
                if (res.Data == null)
                {
                    await RollbackSeguroAsync();
                    return Result<bool>.Fail("Usuario no encontrado.", 404);
                }

                var usuario = res.Data;

                if (usuario.Activo &&
                    string.Equals(usuario.Rol, RolUsuarioConst.Administrador, StringComparison.OrdinalIgnoreCase))
                {
                    var otrosAdmins = await _uow.TUsuario.ContarAsync(u =>
                        u.Id != usuarioId &&
                        u.Activo &&
                        u.Rol == RolUsuarioConst.Administrador);
                    if (!otrosAdmins.Success)
                    {
                        await RollbackSeguroAsync();
                        return Result<bool>.Fail(otrosAdmins.Error, otrosAdmins.StatusCode);
                    }
                    if ((otrosAdmins.Data ?? 0) == 0)
                    {
                        await RollbackSeguroAsync();
                        return Result<bool>.Fail(
                            "No se puede eliminar el último administrador activo del sistema.", 409);
                    }
                }

                if (usuario.ClienteId.HasValue)
                {
                    var reservasCliente = await _uow.TReservacion.ContarAsync(r => r.ClienteId == usuario.ClienteId.Value);
                    if (!reservasCliente.Success)
                    {
                        await RollbackSeguroAsync();
                        return Result<bool>.Fail(reservasCliente.Error, reservasCliente.StatusCode);
                    }
                    if ((reservasCliente.Data ?? 0) > 0)
                    {
                        await RollbackSeguroAsync();
                        return Result<bool>.Fail(
                            "Este usuario está vinculado a un huésped con reservaciones registradas. Desactívelo para conservar el historial.", 409);
                    }
                }

                var del = await _uow.TUsuario.EliminarAsync(usuario);
                if (!del.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<bool>.Fail(del.Error, del.StatusCode);
                }

                await _uow.CompletarTranAsync();
                return Result<bool>.Ok(true);
            }
            catch
            {
                await RollbackSeguroAsync();
                return Result<bool>.Fail("No se pudo eliminar el usuario.", 500);
            }
        }

        public async Task<bool> EsUsuarioActivoAsync(int usuarioId)
        {
            if (usuarioId <= 0)
                return false;

            var res = await _uow.TUsuario.EjecutarPrimeroAsync(q =>
                q.Where(u => u.Id == usuarioId)
                 .Select(u => (bool?)u.Activo));

            return res.Success && res.Data == true;
        }

        private static string? ValidarUsername(string? username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return "El nombre de usuario es obligatorio.";

            string limpio = username.Trim();
            if (limpio.Length < LongitudMinUsername || limpio.Length > LongitudMaxUsername)
                return $"El nombre de usuario debe tener entre {LongitudMinUsername} y {LongitudMaxUsername} caracteres.";

            if (!RegexUsername.IsMatch(limpio))
                return "El nombre de usuario solo puede contener letras, números, puntos, guiones y guiones bajos.";

            return null;
        }

        private static string? ValidarPassword(string? password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return "La contraseña es obligatoria.";

            if (password.Length < LongitudMinPassword || password.Length > LongitudMaxPassword)
                return $"La contraseña debe tener entre {LongitudMinPassword} y {LongitudMaxPassword} caracteres.";

            return null;
        }

        private static string? NormalizarRol(string? rol)
        {
            if (string.IsNullOrWhiteSpace(rol))
                return null;

            string limpio = rol.Trim();
            return RolUsuarioConst.Todos.FirstOrDefault(r =>
                string.Equals(r, limpio, StringComparison.OrdinalIgnoreCase));
        }

        private async Task RollbackSeguroAsync()
        {
            try
            {
                await _uow.RollbackAsync();
            }
            catch
            {
                // Ignorar fallos secundarios de rollback para no enmascarar el error principal
            }
            finally
            {
                _uow.DiscardChanges();
            }
        }
    }
}
