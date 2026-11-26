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
    public class ClienteLN : IClienteLN
    {
        private const int EdadMinimaAdulto = 18;
        private const int EdadMaximaPermitida = 120;
        private const string NacionalidadPorDefecto = "Costarricense";

        private readonly IUnidadTrabajoEF _uow;
        private readonly IMapper _mapper;
        private readonly IRelojHotel _reloj;

        public ClienteLN(IUnidadTrabajoEF uow, IMapper mapper, IRelojHotel reloj)
        {
            _uow = uow;
            _mapper = mapper;
            _reloj = reloj;
        }

        public async Task<Result<IEnumerable<ETCliente>>> ListarAsync()
        {
            var res = await _uow.TCliente.EjecutarConsultaAsync(q =>
                q.OrderBy(c => c.Apellidos).ThenBy(c => c.Nombres));
            if (!res.Success) return Result<IEnumerable<ETCliente>>.Fail(res.Error, res.StatusCode);
            return Result<IEnumerable<ETCliente>>.Ok(_mapper.Map<IEnumerable<ETCliente>>(res.Data));
        }

        public async Task<Result<IEnumerable<ETCliente>>> BuscarAsync(string termino)
        {
            string term = (termino ?? string.Empty).Trim().ToLowerInvariant();
            var res = await _uow.TCliente.EjecutarConsultaAsync(q =>
                string.IsNullOrEmpty(term)
                    ? q.OrderBy(c => c.Apellidos).ThenBy(c => c.Nombres)
                    : q.Where(c =>
                        c.NumeroDocumento.ToLower().Contains(term) ||
                        c.Nombres.ToLower().Contains(term) ||
                        c.Apellidos.ToLower().Contains(term) ||
                        c.Email.ToLower().Contains(term))
                    .OrderBy(c => c.Apellidos));

            if (!res.Success) return Result<IEnumerable<ETCliente>>.Fail(res.Error, res.StatusCode);
            return Result<IEnumerable<ETCliente>>.Ok(_mapper.Map<IEnumerable<ETCliente>>(res.Data));
        }

        public async Task<Result<ETCliente>> ObtenerPorIdAsync(int id)
        {
            var res = await _uow.TCliente.ObtenerEntidadAsync(c => c.Id == id);
            if (!res.Success) return Result<ETCliente>.Fail(res.Error, res.StatusCode);
            if (res.Data == null) return Result<ETCliente>.Fail("Cliente no encontrado.", 404);
            return Result<ETCliente>.Ok(_mapper.Map<ETCliente>(res.Data));
        }

        public async Task<Result<ClienteHistorialDTO>> ObtenerHistorialAsync(int id)
        {
            var clienteRes = await ObtenerPorIdAsync(id);
            if (!clienteRes.Success) return Result<ClienteHistorialDTO>.Fail(clienteRes.Error, clienteRes.StatusCode);

            var reservasRes = await _uow.TReservacion.EjecutarConsultaAsync(q =>
                q.Where(r => r.ClienteId == id)
                 .OrderByDescending(r => r.FechaInicio)
                 .Select(r => new ETReservacion
                 {
                     Id = r.Id,
                     Codigo = r.Codigo,
                     ClienteId = r.ClienteId,
                     HabitacionId = r.HabitacionId,
                     HabitacionNumero = r.Habitacion.Numero,
                     TipoHabitacionNombre = r.Habitacion.TipoHabitacion.Nombre,
                     FechaInicio = r.FechaInicio,
                     FechaFin = r.FechaFin,
                     Estado = r.Estado,
                     CantidadHuespedes = r.CantidadHuespedes,
                     AjustesCheckOut = r.AjustesCheckOut,
                     CostoTotal = r.CostoTotal,
                     TotalPagado = r.Pagos.Sum(p => (decimal?)p.Monto) ?? 0m,
                     TotalConsumosRestaurante = r.PedidosRestaurantes
                         .Where(p => p.EstadoPedido != EstadoPedidoConst.Cancelado)
                         .Sum(p => (decimal?)p.Total) ?? 0m,
                     SaldoPendiente = r.Estado == EstadoReservacion.Cancelada
                         ? 0m
                         : (r.CostoTotal + r.AjustesCheckOut +
                             (r.PedidosRestaurantes
                                 .Where(p => p.EstadoPedido != EstadoPedidoConst.Cancelado)
                                 .Sum(p => (decimal?)p.Total) ?? 0m))
                           - (r.Pagos.Sum(p => (decimal?)p.Monto) ?? 0m)
                 }));

            if (!reservasRes.Success)
                return Result<ClienteHistorialDTO>.Fail(reservasRes.Error, reservasRes.StatusCode);

            var lista = reservasRes.Data!;
            var historial = new ClienteHistorialDTO
            {
                Cliente = clienteRes.Data!,
                TotalEstadias = lista.Count(r => r.Estado == EstadoReservacion.Completada),
                TotalFacturadoAcumulado = Math.Round(
                    lista.Where(r => r.Estado != EstadoReservacion.Cancelada)
                        .Sum(r => r.CostoTotal + r.TotalConsumosRestaurante + r.AjustesCheckOut),
                    2,
                    MidpointRounding.AwayFromZero),
                Reservaciones = lista
            };

            return Result<ClienteHistorialDTO>.Ok(historial);
        }

        public async Task<Result<ETCliente>> InsertarAsync(ETCliente dto)
        {
            if (dto == null)
                return Result<ETCliente>.Fail("Los datos del cliente son obligatorios.", 400);

            var validacion = await ValidarYNormalizarAsync(dto, esEdicion: false);
            if (validacion.Error != null)
                return Result<ETCliente>.Fail(validacion.Error.Value.msg, validacion.Error.Value.code);

            var entidad = _mapper.Map<Cliente>(dto);
            entidad.Id = 0;
            AplicarCamposNormalizados(entidad, dto, validacion.TipoDocumentoNormalizado!);
            entidad.FechaRegistro = _reloj.UtcNow;

            var res = await _uow.TCliente.InsertarAsync(entidad);
            if (!res.Success) return Result<ETCliente>.Fail(res.Error, res.StatusCode);
            return Result<ETCliente>.Ok(_mapper.Map<ETCliente>(res.Data), 201);
        }

        public async Task<Result<ETCliente>> ModificarAsync(ETCliente dto)
        {
            if (dto == null)
                return Result<ETCliente>.Fail("Los datos del cliente son obligatorios.", 400);

            var existenteRes = await _uow.TCliente.ObtenerEntidadAsync(c => c.Id == dto.Id);
            if (!existenteRes.Success) return Result<ETCliente>.Fail(existenteRes.Error, existenteRes.StatusCode);
            if (existenteRes.Data == null) return Result<ETCliente>.Fail("Cliente no encontrado.", 404);

            var validacion = await ValidarYNormalizarAsync(dto, esEdicion: true);
            if (validacion.Error != null)
                return Result<ETCliente>.Fail(validacion.Error.Value.msg, validacion.Error.Value.code);

            var entidad = existenteRes.Data;
            AplicarCamposNormalizados(entidad, dto, validacion.TipoDocumentoNormalizado!);
            entidad.EsClienteFrecuente = dto.EsClienteFrecuente;

            var res = await _uow.TCliente.ModificarAsync(entidad);
            if (!res.Success) return Result<ETCliente>.Fail(res.Error, res.StatusCode);
            return Result<ETCliente>.Ok(_mapper.Map<ETCliente>(res.Data));
        }

        private static void AplicarCamposNormalizados(Cliente entidad, ETCliente dto, string tipoDocumentoNormalizado)
        {
            entidad.TipoDocumento = tipoDocumentoNormalizado;
            entidad.NumeroDocumento = dto.NumeroDocumento.Trim();
            entidad.Nombres = dto.Nombres.Trim();
            entidad.Apellidos = dto.Apellidos.Trim();
            entidad.Nacionalidad = string.IsNullOrWhiteSpace(dto.Nacionalidad)
                ? NacionalidadPorDefecto
                : dto.Nacionalidad.Trim();
            entidad.Email = dto.Email.Trim().ToLowerInvariant();
            entidad.Telefono = dto.Telefono.Trim();
            entidad.TelefonoEmergencia = string.IsNullOrWhiteSpace(dto.TelefonoEmergencia)
                ? null
                : dto.TelefonoEmergencia.Trim();
            entidad.Direccion = string.IsNullOrWhiteSpace(dto.Direccion)
                ? null
                : dto.Direccion.Trim();
            entidad.FechaNacimiento = dto.FechaNacimiento;
            entidad.Preferencias = string.IsNullOrWhiteSpace(dto.Preferencias)
                ? null
                : dto.Preferencias.Trim();
        }

        private async Task<((string msg, int code)? Error, string? TipoDocumentoNormalizado)> ValidarYNormalizarAsync(
            ETCliente dto,
            bool esEdicion)
        {
            string? tipoDocNorm = ValidadorNegocio.NormalizarTipoDocumento(dto.TipoDocumento);
            if (tipoDocNorm == null)
                return (("Tipo de documento inválido. Use DNI, Pasaporte o Cedula.", 400), null);

            if (string.IsNullOrWhiteSpace(dto.NumeroDocumento))
                return (("El número de documento es obligatorio.", 400), null);
            if (string.IsNullOrWhiteSpace(dto.Nombres) || string.IsNullOrWhiteSpace(dto.Apellidos))
                return (("Nombres y apellidos son obligatorios.", 400), null);
            if (!ValidadorNegocio.EsEmailValido(dto.Email))
                return (("El correo electrónico no tiene un formato válido.", 400), null);
            if (string.IsNullOrWhiteSpace(dto.Telefono))
                return (("El teléfono principal es obligatorio.", 400), null);

            string? errLongitud =
                ValidadorNegocio.ValidarLongitud(dto.NumeroDocumento, 30, "NumeroDocumento") ??
                ValidadorNegocio.ValidarLongitud(dto.Nombres, 100, "Nombres") ??
                ValidadorNegocio.ValidarLongitud(dto.Apellidos, 100, "Apellidos") ??
                ValidadorNegocio.ValidarLongitud(dto.Nacionalidad, 60, "Nacionalidad") ??
                ValidadorNegocio.ValidarLongitud(dto.Email, 150, "Email") ??
                ValidadorNegocio.ValidarLongitud(dto.Telefono, 30, "Telefono") ??
                ValidadorNegocio.ValidarLongitud(dto.TelefonoEmergencia, 30, "TelefonoEmergencia") ??
                ValidadorNegocio.ValidarLongitud(dto.Direccion, 250, "Direccion") ??
                ValidadorNegocio.ValidarLongitud(dto.Preferencias, 250, "Preferencias");

            if (errLongitud != null)
                return ((errLongitud, 400), null);

            if (dto.FechaNacimiento.HasValue)
            {
                DateOnly hoy = _reloj.HoyHotel;
                DateOnly nac = dto.FechaNacimiento.Value;
                if (nac > hoy)
                    return (("La fecha de nacimiento no puede ser una fecha futura.", 400), null);

                int edad = hoy.Year - nac.Year;
                if (nac > hoy.AddYears(-edad))
                    edad--;

                if (edad < EdadMinimaAdulto || edad > EdadMaximaPermitida)
                    return (($"La edad del cliente debe estar entre {EdadMinimaAdulto} y {EdadMaximaPermitida} años.", 400), null);
            }

            string docNorm = dto.NumeroDocumento.Trim().ToLowerInvariant();
            var dupDoc = await _uow.TCliente.ContarAsync(c =>
                c.TipoDocumento == tipoDocNorm &&
                c.NumeroDocumento.ToLower() == docNorm &&
                (!esEdicion || c.Id != dto.Id));
            if (!dupDoc.Success)
                return ((dupDoc.Error, dupDoc.StatusCode), null);
            if ((dupDoc.Data ?? 0) > 0)
                return (("Ya existe un cliente registrado con ese tipo y número de documento.", 409), null);

            string emailNorm = dto.Email.Trim().ToLowerInvariant();
            var dupEmail = await _uow.TCliente.ContarAsync(c =>
                c.Email.ToLower() == emailNorm &&
                (!esEdicion || c.Id != dto.Id));
            if (!dupEmail.Success)
                return ((dupEmail.Error, dupEmail.StatusCode), null);
            if ((dupEmail.Data ?? 0) > 0)
                return (("Ya existe un cliente registrado con ese correo electrónico.", 409), null);

            return (null, tipoDocNorm);
        }
    }
}
