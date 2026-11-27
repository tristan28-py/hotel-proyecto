using System.Data;
using System.Linq.Expressions;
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
    public class RestauranteLN : IRestauranteLN
    {
        private const decimal PorcentajeRecargoRoomService = 0.10m;
        private const decimal PrecioMaximoPlatillo = 500_000m;
        private const int TiempoPreparacionMinimo = 1;
        private const int TiempoPreparacionMaximo = 480;
        private const int CantidadMinimaItem = 1;
        private const int CantidadMaximaItem = 50;
        private const int ToleranciaPasadoMinutos = 5;
        private const int UmbralPedidoProgramadoMinutos = 30;

        private readonly IUnidadTrabajoEF _uow;
        private readonly IMapper _mapper;
        private readonly IRelojHotel _reloj;
        private readonly OpcionesHotel _opciones;

        public RestauranteLN(
            IUnidadTrabajoEF uow,
            IMapper mapper,
            IRelojHotel reloj,
            OpcionesHotel? opciones = null)
        {
            _uow = uow ?? throw new ArgumentNullException(nameof(uow));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _reloj = reloj ?? throw new ArgumentNullException(nameof(reloj));
            _opciones = opciones ?? new OpcionesHotel();
        }

        private static Expression<Func<PedidosRestaurante, ETPedidoRestaurante>> ProyeccionPedido =>
            p => new ETPedidoRestaurante
            {
                Id = p.Id,
                ReservacionId = p.ReservacionId,
                CodigoReservacion = p.Reservacion.Codigo,
                HabitacionNumero = p.Reservacion.Habitacion.Numero,
                ClienteNombre = p.Reservacion.Cliente.Nombres + " " + p.Reservacion.Cliente.Apellidos,
                FechaPedido = p.FechaPedido,
                FechaHoraDeseada = p.FechaHoraDeseada,
                EstadoPedido = p.EstadoPedido,
                Subtotal = p.Subtotal,
                RecargoServicio = p.RecargoServicio,
                Total = p.Total,
                EsRoomService = p.EsRoomService,
                NumeroMesa = p.NumeroMesa,
                InstruccionesEspeciales = p.InstruccionesEspeciales,
                Detalles = p.DetallePedidos.Select(d => new ETDetallePedido
                {
                    Id = d.Id,
                    PedidoId = d.PedidoId,
                    PlatilloId = d.PlatilloId,
                    PlatilloNombre = d.Platillo.Nombre,
                    Cantidad = d.Cantidad,
                    PrecioUnitario = d.PrecioUnitario,
                    Subtotal = d.Subtotal
                }).ToList()
            };

        public async Task<Result<IEnumerable<ETCategoriaPlatillo>>> ListarCategoriasAsync(bool soloActivas = false)
        {
            var res = await _uow.TCategoriaPlatillo.EjecutarConsultaAsync(q =>
            {
                if (soloActivas) q = q.Where(c => c.Activo);
                return q.OrderBy(c => c.Nombre);
            });

            if (!res.Success)
                return Result<IEnumerable<ETCategoriaPlatillo>>.Fail(res.Error, res.StatusCode);

            return Result<IEnumerable<ETCategoriaPlatillo>>.Ok(_mapper.Map<IEnumerable<ETCategoriaPlatillo>>(res.Data));
        }

        public async Task<Result<ETCategoriaPlatillo>> GuardarCategoriaAsync(ETCategoriaPlatillo dto)
        {
            if (dto == null)
                return Result<ETCategoriaPlatillo>.Fail("Los datos de la categoría son obligatorios.", 400);

            if (dto.Id < 0)
                return Result<ETCategoriaPlatillo>.Fail("El identificador de la categoría es inválido.", 400);

            if (string.IsNullOrWhiteSpace(dto.Nombre))
                return Result<ETCategoriaPlatillo>.Fail("El nombre de la categoría es obligatorio.", 400);

            string? errNombre = ValidadorNegocio.ValidarLongitud(dto.Nombre, 80, "Nombre");
            if (errNombre != null)
                return Result<ETCategoriaPlatillo>.Fail(errNombre, 400);

            string? errDesc = ValidadorNegocio.ValidarLongitud(dto.Descripcion, 250, "Descripcion");
            if (errDesc != null)
                return Result<ETCategoriaPlatillo>.Fail(errDesc, 400);

            string nombreLimpio = dto.Nombre.Trim();
            string nombreLower = nombreLimpio.ToLowerInvariant();
            string? descLimpia = string.IsNullOrWhiteSpace(dto.Descripcion) ? null : dto.Descripcion.Trim();

            await _uow.EmpezarTransaccionAsync(IsolationLevel.Serializable);
            try
            {
                if (dto.Id == 0)
                {
                    var dup = await _uow.TCategoriaPlatillo.ContarAsync(c => c.Nombre.ToLower() == nombreLower);
                    if (!dup.Success)
                    {
                        await RollbackSeguroAsync();
                        return Result<ETCategoriaPlatillo>.Fail(dup.Error, dup.StatusCode);
                    }

                    if ((dup.Data ?? 0) > 0)
                    {
                        await RollbackSeguroAsync();
                        return Result<ETCategoriaPlatillo>.Fail("Ya existe una categoría con ese nombre.", 409);
                    }

                    var entidad = new CategoriasPlatillo
                    {
                        Nombre = nombreLimpio,
                        Descripcion = descLimpia,
                        Activo = dto.Activo
                    };

                    var ins = await _uow.TCategoriaPlatillo.InsertarAsync(entidad);
                    if (!ins.Success)
                    {
                        await RollbackSeguroAsync();
                        return Result<ETCategoriaPlatillo>.Fail(ins.Error, ins.StatusCode);
                    }

                    await _uow.CompletarTranAsync();
                    return Result<ETCategoriaPlatillo>.Ok(_mapper.Map<ETCategoriaPlatillo>(ins.Data), 201);
                }
                else
                {
                    var exist = await _uow.TCategoriaPlatillo.ObtenerEntidadAsync(c => c.Id == dto.Id);
                    if (!exist.Success)
                    {
                        await RollbackSeguroAsync();
                        return Result<ETCategoriaPlatillo>.Fail(exist.Error, exist.StatusCode);
                    }

                    if (exist.Data == null)
                    {
                        await RollbackSeguroAsync();
                        return Result<ETCategoriaPlatillo>.Fail("Categoría no encontrada.", 404);
                    }

                    var dup = await _uow.TCategoriaPlatillo.ContarAsync(c =>
                        c.Id != dto.Id && c.Nombre.ToLower() == nombreLower);
                    if (!dup.Success)
                    {
                        await RollbackSeguroAsync();
                        return Result<ETCategoriaPlatillo>.Fail(dup.Error, dup.StatusCode);
                    }

                    if ((dup.Data ?? 0) > 0)
                    {
                        await RollbackSeguroAsync();
                        return Result<ETCategoriaPlatillo>.Fail("Ya existe otra categoría con ese nombre.", 409);
                    }

                    if (!dto.Activo)
                    {
                        var valDesact = await ValidarDesactivacionCategoriaAsync(dto.Id);
                        if (!valDesact.Success)
                        {
                            await RollbackSeguroAsync();
                            return Result<ETCategoriaPlatillo>.Fail(valDesact.Error, valDesact.StatusCode);
                        }
                    }

                    exist.Data.Nombre = nombreLimpio;
                    exist.Data.Descripcion = descLimpia;
                    exist.Data.Activo = dto.Activo;

                    var upd = await _uow.TCategoriaPlatillo.ModificarAsync(exist.Data);
                    if (!upd.Success)
                    {
                        await RollbackSeguroAsync();
                        return Result<ETCategoriaPlatillo>.Fail(upd.Error, upd.StatusCode);
                    }

                    await _uow.CompletarTranAsync();
                    return Result<ETCategoriaPlatillo>.Ok(_mapper.Map<ETCategoriaPlatillo>(upd.Data));
                }
            }
            catch
            {
                await RollbackSeguroAsync();
                return Result<ETCategoriaPlatillo>.Fail("Error interno al guardar la categoría.", 500);
            }
        }

        public async Task<Result<bool>> DesactivarCategoriaAsync(int id)
        {
            await _uow.EmpezarTransaccionAsync(IsolationLevel.Serializable);
            try
            {
                var exist = await _uow.TCategoriaPlatillo.ObtenerEntidadAsync(c => c.Id == id);
                if (!exist.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<bool>.Fail(exist.Error, exist.StatusCode);
                }

                if (exist.Data == null)
                {
                    await RollbackSeguroAsync();
                    return Result<bool>.Fail("Categoría no encontrada.", 404);
                }

                var valDesact = await ValidarDesactivacionCategoriaAsync(id);
                if (!valDesact.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<bool>.Fail(valDesact.Error, valDesact.StatusCode);
                }

                exist.Data.Activo = false;
                var upd = await _uow.TCategoriaPlatillo.ModificarAsync(exist.Data);
                if (!upd.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<bool>.Fail(upd.Error, upd.StatusCode);
                }

                await _uow.CompletarTranAsync();
                return Result<bool>.Ok(true);
            }
            catch
            {
                await RollbackSeguroAsync();
                return Result<bool>.Fail("Error interno al desactivar la categoría.", 500);
            }
        }

        public async Task<Result<IEnumerable<ETPlatillo>>> ListarPlatillosAsync(int? categoriaId = null, bool soloDisponibles = false)
        {
            var res = await _uow.TPlatillo.EjecutarConsultaAsync(q =>
            {
                q = q.Where(p => p.Activo);
                if (categoriaId.HasValue) q = q.Where(p => p.CategoriaId == categoriaId.Value);
                if (soloDisponibles) q = q.Where(p => p.Disponible && p.Categoria.Activo);

                return q.OrderBy(p => p.Categoria.Nombre)
                        .ThenBy(p => p.Nombre)
                        .Select(p => new ETPlatillo
                        {
                            Id = p.Id,
                            CategoriaId = p.CategoriaId,
                            CategoriaNombre = p.Categoria.Nombre,
                            Nombre = p.Nombre,
                            Descripcion = p.Descripcion,
                            Precio = p.Precio,
                            TiempoPreparacionMinutos = p.TiempoPreparacionMinutos,
                            Disponible = p.Disponible,
                            Activo = p.Activo,
                            ImagenUrl = p.ImagenUrl
                        });
            });

            if (!res.Success)
                return Result<IEnumerable<ETPlatillo>>.Fail(res.Error, res.StatusCode);

            return Result<IEnumerable<ETPlatillo>>.Ok(res.Data!);
        }

        public async Task<Result<ETPlatillo>> GuardarPlatilloAsync(ETPlatillo dto)
        {
            if (dto == null)
                return Result<ETPlatillo>.Fail("Los datos del platillo son obligatorios.", 400);

            if (dto.Id < 0)
                return Result<ETPlatillo>.Fail("El identificador del platillo es inválido.", 400);

            if (dto.CategoriaId <= 0)
                return Result<ETPlatillo>.Fail("Debe seleccionar una categoría válida.", 400);

            if (string.IsNullOrWhiteSpace(dto.Nombre))
                return Result<ETPlatillo>.Fail("El nombre del platillo es obligatorio.", 400);

            string? errNombre = ValidadorNegocio.ValidarLongitud(dto.Nombre, 120, "Nombre");
            if (errNombre != null)
                return Result<ETPlatillo>.Fail(errNombre, 400);

            string? errDesc = ValidadorNegocio.ValidarLongitud(dto.Descripcion, 350, "Descripcion");
            if (errDesc != null)
                return Result<ETPlatillo>.Fail(errDesc, 400);

            string? errImg = ValidadorNegocio.ValidarLongitud(dto.ImagenUrl, 300, "ImagenUrl");
            if (errImg != null)
                return Result<ETPlatillo>.Fail(errImg, 400);

            decimal precio = Math.Round(dto.Precio, 2);
            if (precio <= 0m || precio > PrecioMaximoPlatillo)
                return Result<ETPlatillo>.Fail(
                    $"El precio del platillo debe ser mayor que cero y no exceder {PrecioMaximoPlatillo:N2}.", 400);

            if (dto.TiempoPreparacionMinutos < TiempoPreparacionMinimo ||
                dto.TiempoPreparacionMinutos > TiempoPreparacionMaximo)
                return Result<ETPlatillo>.Fail(
                    $"El tiempo de preparación debe estar entre {TiempoPreparacionMinimo} y {TiempoPreparacionMaximo} minutos.", 400);

            string nombreLimpio = dto.Nombre.Trim();
            string nombreLower = nombreLimpio.ToLowerInvariant();
            string? descLimpia = string.IsNullOrWhiteSpace(dto.Descripcion) ? null : dto.Descripcion.Trim();
            string? imagenLimpia = string.IsNullOrWhiteSpace(dto.ImagenUrl) ? null : dto.ImagenUrl.Trim();
            bool activoObjetivo = dto.Id == 0 || dto.Activo;

            await _uow.EmpezarTransaccionAsync(IsolationLevel.Serializable);
            try
            {
                Platillo? existente = null;
                if (dto.Id > 0)
                {
                    var exist = await _uow.TPlatillo.ObtenerEntidadAsync(p => p.Id == dto.Id);
                    if (!exist.Success)
                    {
                        await RollbackSeguroAsync();
                        return Result<ETPlatillo>.Fail(exist.Error, exist.StatusCode);
                    }

                    if (exist.Data == null)
                    {
                        await RollbackSeguroAsync();
                        return Result<ETPlatillo>.Fail("Platillo no encontrado.", 404);
                    }

                    existente = exist.Data;
                }

                var catRes = await _uow.TCategoriaPlatillo.ObtenerEntidadAsync(c => c.Id == dto.CategoriaId);
                if (!catRes.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETPlatillo>.Fail(catRes.Error, catRes.StatusCode);
                }

                if (catRes.Data == null)
                {
                    await RollbackSeguroAsync();
                    return Result<ETPlatillo>.Fail("La categoría seleccionada no existe.", 400);
                }

                if (activoObjetivo && !catRes.Data.Activo)
                {
                    await RollbackSeguroAsync();
                    return Result<ETPlatillo>.Fail(
                        $"La categoría '{catRes.Data.Nombre}' está inactiva; no se pueden asignar ni activar platillos en ella.", 409);
                }

                if (activoObjetivo)
                {
                    var dupRes = await _uow.TPlatillo.ContarAsync(p =>
                        p.Id != dto.Id &&
                        p.CategoriaId == dto.CategoriaId &&
                        p.Activo &&
                        p.Nombre.ToLower() == nombreLower);

                    if (!dupRes.Success)
                    {
                        await RollbackSeguroAsync();
                        return Result<ETPlatillo>.Fail(dupRes.Error, dupRes.StatusCode);
                    }

                    if ((dupRes.Data ?? 0) > 0)
                    {
                        await RollbackSeguroAsync();
                        return Result<ETPlatillo>.Fail(
                            $"Ya existe un platillo activo llamado '{nombreLimpio}' en la categoría '{catRes.Data.Nombre}'.", 409);
                    }
                }

                if (existente == null)
                {
                    var entidad = new Platillo
                    {
                        CategoriaId = dto.CategoriaId,
                        Nombre = nombreLimpio,
                        Descripcion = descLimpia,
                        Precio = precio,
                        TiempoPreparacionMinutos = dto.TiempoPreparacionMinutos,
                        Disponible = dto.Disponible,
                        Activo = true,
                        ImagenUrl = imagenLimpia
                    };

                    var ins = await _uow.TPlatillo.InsertarAsync(entidad);
                    if (!ins.Success)
                    {
                        await RollbackSeguroAsync();
                        return Result<ETPlatillo>.Fail(ins.Error, ins.StatusCode);
                    }

                    await _uow.CompletarTranAsync();

                    var salida = _mapper.Map<ETPlatillo>(ins.Data);
                    salida.CategoriaNombre = catRes.Data.Nombre;
                    return Result<ETPlatillo>.Ok(salida, 201);
                }
                else
                {
                    if (!activoObjetivo)
                    {
                        var valDesact = await ValidarDesactivacionPlatilloAsync(dto.Id);
                        if (!valDesact.Success)
                        {
                            await RollbackSeguroAsync();
                            return Result<ETPlatillo>.Fail(valDesact.Error, valDesact.StatusCode);
                        }
                    }

                    existente.CategoriaId = dto.CategoriaId;
                    existente.Nombre = nombreLimpio;
                    existente.Descripcion = descLimpia;
                    existente.Precio = precio;
                    existente.TiempoPreparacionMinutos = dto.TiempoPreparacionMinutos;
                    existente.Disponible = activoObjetivo && dto.Disponible;
                    existente.Activo = activoObjetivo;
                    existente.ImagenUrl = imagenLimpia;

                    var upd = await _uow.TPlatillo.ModificarAsync(existente);
                    if (!upd.Success)
                    {
                        await RollbackSeguroAsync();
                        return Result<ETPlatillo>.Fail(upd.Error, upd.StatusCode);
                    }

                    await _uow.CompletarTranAsync();

                    var salida = _mapper.Map<ETPlatillo>(upd.Data);
                    salida.CategoriaNombre = catRes.Data.Nombre;
                    return Result<ETPlatillo>.Ok(salida);
                }
            }
            catch
            {
                await RollbackSeguroAsync();
                return Result<ETPlatillo>.Fail("Error interno al guardar el platillo.", 500);
            }
        }

        public async Task<Result<bool>> DesactivarPlatilloAsync(int id)
        {
            await _uow.EmpezarTransaccionAsync(IsolationLevel.Serializable);
            try
            {
                var exist = await _uow.TPlatillo.ObtenerEntidadAsync(p => p.Id == id);
                if (!exist.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<bool>.Fail(exist.Error, exist.StatusCode);
                }

                if (exist.Data == null)
                {
                    await RollbackSeguroAsync();
                    return Result<bool>.Fail("Platillo no encontrado.", 404);
                }

                var valDesact = await ValidarDesactivacionPlatilloAsync(id);
                if (!valDesact.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<bool>.Fail(valDesact.Error, valDesact.StatusCode);
                }

                exist.Data.Activo = false;
                exist.Data.Disponible = false;

                var upd = await _uow.TPlatillo.ModificarAsync(exist.Data);
                if (!upd.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<bool>.Fail(upd.Error, upd.StatusCode);
                }

                await _uow.CompletarTranAsync();
                return Result<bool>.Ok(true);
            }
            catch
            {
                await RollbackSeguroAsync();
                return Result<bool>.Fail("Error interno al desactivar el platillo.", 500);
            }
        }

        public async Task<Result<ETPedidoRestaurante>> ObtenerPedidoPorIdAsync(int pedidoId)
        {
            var res = await _uow.TPedidoRestaurante.EjecutarPrimeroAsync(q =>
                q.Where(p => p.Id == pedidoId)
                 .Select(ProyeccionPedido));

            if (!res.Success)
                return Result<ETPedidoRestaurante>.Fail(res.Error, res.StatusCode);

            if (res.Data == null)
                return Result<ETPedidoRestaurante>.Fail("Pedido no encontrado.", 404);

            return Result<ETPedidoRestaurante>.Ok(res.Data);
        }

        public async Task<Result<IEnumerable<ETPedidoRestaurante>>> ListarPedidosAsync(
            int? reservacionId = null,
            string? estado = null,
            DateOnly? fecha = null,
            int? clienteId = null,
            int? habitacionId = null,
            DateOnly? desde = null,
            DateOnly? hasta = null)
        {
            string? estadoNorm = null;
            if (!string.IsNullOrWhiteSpace(estado))
            {
                estadoNorm = NormalizarEstadoPedido(estado);
                if (estadoNorm == null)
                    return Result<IEnumerable<ETPedidoRestaurante>>.Fail($"Estado de pedido inválido: '{estado}'.", 400);
            }

            if (desde.HasValue && hasta.HasValue && desde.Value > hasta.Value)
                return Result<IEnumerable<ETPedidoRestaurante>>.Fail(
                    "La fecha inicial ('desde') no puede ser posterior a la fecha final ('hasta').", 400);

            DateTime? fechaInicioUtc = null;
            DateTime? fechaFinExclusivoUtc = null;
            if (fecha.HasValue)
            {
                (fechaInicioUtc, fechaFinExclusivoUtc) = _reloj.RangoLocalAUtc(fecha.Value, fecha.Value);
            }

            DateTime? desdeUtc = null;
            DateTime? hastaExclusivoUtc = null;
            if (desde.HasValue && hasta.HasValue)
            {
                (desdeUtc, hastaExclusivoUtc) = _reloj.RangoLocalAUtc(desde.Value, hasta.Value);
            }
            else if (desde.HasValue)
            {
                (desdeUtc, _) = _reloj.RangoLocalAUtc(desde.Value, desde.Value);
            }
            else if (hasta.HasValue)
            {
                (_, hastaExclusivoUtc) = _reloj.RangoLocalAUtc(hasta.Value, hasta.Value);
            }

            var res = await _uow.TPedidoRestaurante.EjecutarConsultaAsync(q =>
            {
                if (reservacionId.HasValue)
                    q = q.Where(p => p.ReservacionId == reservacionId.Value);
                if (clienteId.HasValue)
                    q = q.Where(p => p.Reservacion.ClienteId == clienteId.Value);
                if (habitacionId.HasValue)
                    q = q.Where(p => p.Reservacion.HabitacionId == habitacionId.Value);
                if (estadoNorm != null)
                    q = q.Where(p => p.EstadoPedido == estadoNorm);
                if (fechaInicioUtc.HasValue && fechaFinExclusivoUtc.HasValue)
                    q = q.Where(p => p.FechaPedido >= fechaInicioUtc.Value && p.FechaPedido < fechaFinExclusivoUtc.Value);
                if (desdeUtc.HasValue)
                    q = q.Where(p => p.FechaPedido >= desdeUtc.Value);
                if (hastaExclusivoUtc.HasValue)
                    q = q.Where(p => p.FechaPedido < hastaExclusivoUtc.Value);

                return q.OrderByDescending(p => p.FechaPedido)
                        .ThenByDescending(p => p.Id)
                        .Select(ProyeccionPedido);
            });

            if (!res.Success)
                return Result<IEnumerable<ETPedidoRestaurante>>.Fail(res.Error, res.StatusCode);

            return Result<IEnumerable<ETPedidoRestaurante>>.Ok(res.Data!);
        }

        public async Task<Result<ETPedidoRestaurante>> CrearPedidoAsync(CrearPedidoRestauranteRequestDTO request)
        {
            if (request == null)
                return Result<ETPedidoRestaurante>.Fail("Los datos del pedido son obligatorios.", 400);

            if (request.ReservacionId <= 0)
                return Result<ETPedidoRestaurante>.Fail("Debe indicar una reservación válida.", 400);

            var validacionItems = ValidarYAgruparItems(request.Items);
            if (!validacionItems.Success)
                return Result<ETPedidoRestaurante>.Fail(validacionItems.Error, validacionItems.StatusCode);

            string? errModalidad = ValidarModalidadYTextosPedido(
                request.EsRoomService, request.NumeroMesa, request.InstruccionesEspeciales);
            if (errModalidad != null)
                return Result<ETPedidoRestaurante>.Fail(errModalidad, 400);

            var itemsAgrupados = validacionItems.Data!;

            await _uow.EmpezarTransaccionAsync(IsolationLevel.Serializable);
            try
            {
                var resReserva = await _uow.TReservacion.ObtenerEntidadAsync(r => r.Id == request.ReservacionId);
                if (!resReserva.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETPedidoRestaurante>.Fail(resReserva.Error, resReserva.StatusCode);
                }

                if (resReserva.Data == null)
                {
                    await RollbackSeguroAsync();
                    return Result<ETPedidoRestaurante>.Fail("La reservación indicada no existe.", 404);
                }

                var reserva = resReserva.Data;
                if (reserva.Estado != EstadoReservacion.EnCurso)
                {
                    await RollbackSeguroAsync();
                    return Result<ETPedidoRestaurante>.Fail(
                        $"Solo huéspedes con estadía activa ('EnCurso') pueden cargar pedidos a la habitación. Estado actual: {reserva.Estado}.", 400);
                }

                DateTime ahoraUtc = _reloj.UtcNow;
                DateTime fechaDeseadaUtc = request.FechaHoraDeseada == default
                    ? ahoraUtc
                    : _reloj.ConvertirLocalAUtc(request.FechaHoraDeseada);

                string? errFecha = ValidarFechaHoraDeseada(fechaDeseadaUtc, ahoraUtc, reserva, exigirNoPasada: true);
                if (errFecha != null)
                {
                    await RollbackSeguroAsync();
                    return Result<ETPedidoRestaurante>.Fail(errFecha, 400);
                }

                var detallesRes = await ConstruirDetallesPedidoAsync(itemsAgrupados, pedidoId: 0);
                if (!detallesRes.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETPedidoRestaurante>.Fail(detallesRes.Error, detallesRes.StatusCode);
                }

                var (detalles, subtotal) = detallesRes.Data;
                decimal recargo = request.EsRoomService ? Math.Round(subtotal * PorcentajeRecargoRoomService, 2) : 0m;
                decimal total = Math.Round(subtotal + recargo, 2);

                var pedido = new PedidosRestaurante
                {
                    ReservacionId = request.ReservacionId,
                    FechaPedido = ahoraUtc,
                    FechaHoraDeseada = fechaDeseadaUtc,
                    EstadoPedido = EstadoPedidoConst.Recibido,
                    Subtotal = subtotal,
                    RecargoServicio = recargo,
                    Total = total,
                    EsRoomService = request.EsRoomService,
                    NumeroMesa = request.EsRoomService ? null : request.NumeroMesa!.Trim(),
                    InstruccionesEspeciales = string.IsNullOrWhiteSpace(request.InstruccionesEspeciales)
                        ? null
                        : request.InstruccionesEspeciales.Trim(),
                    DetallePedidos = detalles
                };

                var ins = await _uow.TPedidoRestaurante.InsertarAsync(pedido);
                if (!ins.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETPedidoRestaurante>.Fail(ins.Error, ins.StatusCode);
                }

                await _uow.CompletarTranAsync();

                var creadoRes = await ObtenerPedidoPorIdAsync(pedido.Id);
                if (!creadoRes.Success)
                    return Result<ETPedidoRestaurante>.Fail(creadoRes.Error, creadoRes.StatusCode);

                return Result<ETPedidoRestaurante>.Ok(creadoRes.Data!, 201);
            }
            catch
            {
                await RollbackSeguroAsync();
                return Result<ETPedidoRestaurante>.Fail("Error interno al crear el pedido de restaurante.", 500);
            }
        }

        public async Task<Result<ETPedidoRestaurante>> ModificarPedidoAsync(int pedidoId, ModificarPedidoRestauranteRequestDTO request)
        {
            if (request == null)
                return Result<ETPedidoRestaurante>.Fail("Los datos de modificación del pedido son obligatorios.", 400);

            var validacionItems = ValidarYAgruparItems(request.Items);
            if (!validacionItems.Success)
                return Result<ETPedidoRestaurante>.Fail(validacionItems.Error, validacionItems.StatusCode);

            string? errModalidad = ValidarModalidadYTextosPedido(
                request.EsRoomService, request.NumeroMesa, request.InstruccionesEspeciales);
            if (errModalidad != null)
                return Result<ETPedidoRestaurante>.Fail(errModalidad, 400);

            var itemsAgrupados = validacionItems.Data!;

            await _uow.EmpezarTransaccionAsync(IsolationLevel.Serializable);
            try
            {
                var resPedido = await _uow.TPedidoRestaurante.ObtenerEntidadAsync(p => p.Id == pedidoId);
                if (!resPedido.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETPedidoRestaurante>.Fail(resPedido.Error, resPedido.StatusCode);
                }

                if (resPedido.Data == null)
                {
                    await RollbackSeguroAsync();
                    return Result<ETPedidoRestaurante>.Fail("Pedido no encontrado.", 404);
                }

                var pedido = resPedido.Data;
                string? errPermiso = ValidarPermiteModificarOCancelar(pedido, "modificar");
                if (errPermiso != null)
                {
                    await RollbackSeguroAsync();
                    return Result<ETPedidoRestaurante>.Fail(errPermiso, 409);
                }

                var resReserva = await _uow.TReservacion.ObtenerEntidadAsync(r => r.Id == pedido.ReservacionId);
                if (!resReserva.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETPedidoRestaurante>.Fail(resReserva.Error, resReserva.StatusCode);
                }

                if (resReserva.Data == null || resReserva.Data.Estado != EstadoReservacion.EnCurso)
                {
                    await RollbackSeguroAsync();
                    return Result<ETPedidoRestaurante>.Fail(
                        "La estadía asociada ya no se encuentra 'EnCurso'; no es posible modificar el pedido.", 400);
                }

                DateTime ahoraUtc = _reloj.UtcNow;
                bool fechaSolicitadaExplicita = request.FechaHoraDeseada != default;
                DateTime fechaDeseadaUtc = fechaSolicitadaExplicita
                    ? _reloj.ConvertirLocalAUtc(request.FechaHoraDeseada)
                    : AsegurarUtcDesdeBd(pedido.FechaHoraDeseada);

                string? errFecha = ValidarFechaHoraDeseada(
                    fechaDeseadaUtc, ahoraUtc, resReserva.Data, exigirNoPasada: fechaSolicitadaExplicita);
                if (errFecha != null)
                {
                    await RollbackSeguroAsync();
                    return Result<ETPedidoRestaurante>.Fail(errFecha, 400);
                }

                var detallesRes = await ConstruirDetallesPedidoAsync(itemsAgrupados, pedidoId: pedido.Id);
                if (!detallesRes.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETPedidoRestaurante>.Fail(detallesRes.Error, detallesRes.StatusCode);
                }

                var (nuevosDetalles, subtotal) = detallesRes.Data;

                var detallesActualesRes = await _uow.TDetallePedido.EjecutarConsultaAsync(
                    q => q.Where(d => d.PedidoId == pedido.Id),
                    tracking: true);
                if (!detallesActualesRes.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETPedidoRestaurante>.Fail(detallesActualesRes.Error, detallesActualesRes.StatusCode);
                }

                foreach (var detViejo in detallesActualesRes.Data ?? [])
                {
                    var delRes = await _uow.TDetallePedido.EliminarAsync(detViejo);
                    if (!delRes.Success)
                    {
                        await RollbackSeguroAsync();
                        return Result<ETPedidoRestaurante>.Fail(delRes.Error, delRes.StatusCode);
                    }
                }

                foreach (var detNuevo in nuevosDetalles)
                {
                    var insDet = await _uow.TDetallePedido.InsertarAsync(detNuevo);
                    if (!insDet.Success)
                    {
                        await RollbackSeguroAsync();
                        return Result<ETPedidoRestaurante>.Fail(insDet.Error, insDet.StatusCode);
                    }
                }

                decimal recargo = request.EsRoomService ? Math.Round(subtotal * PorcentajeRecargoRoomService, 2) : 0m;
                decimal total = Math.Round(subtotal + recargo, 2);

                pedido.FechaHoraDeseada = fechaDeseadaUtc;
                pedido.EsRoomService = request.EsRoomService;
                pedido.NumeroMesa = request.EsRoomService ? null : request.NumeroMesa!.Trim();
                pedido.InstruccionesEspeciales = string.IsNullOrWhiteSpace(request.InstruccionesEspeciales)
                    ? null
                    : request.InstruccionesEspeciales.Trim();
                pedido.Subtotal = subtotal;
                pedido.RecargoServicio = recargo;
                pedido.Total = total;

                var updRes = await _uow.TPedidoRestaurante.ModificarAsync(pedido);
                if (!updRes.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETPedidoRestaurante>.Fail(updRes.Error, updRes.StatusCode);
                }

                await _uow.CompletarTranAsync();
                return await ObtenerPedidoPorIdAsync(pedido.Id);
            }
            catch
            {
                await RollbackSeguroAsync();
                return Result<ETPedidoRestaurante>.Fail("Error interno al modificar el pedido de restaurante.", 500);
            }
        }

        public async Task<Result<ETPedidoRestaurante>> CambiarEstadoPedidoAsync(int pedidoId, string nuevoEstado)
        {
            string? estadoNorm = NormalizarEstadoPedido(nuevoEstado);
            if (estadoNorm == null)
                return Result<ETPedidoRestaurante>.Fail($"Estado de pedido inválido: '{nuevoEstado}'.", 400);

            if (estadoNorm == EstadoPedidoConst.Cancelado)
                return await CancelarPedidoAsync(pedidoId);

            await _uow.EmpezarTransaccionAsync(IsolationLevel.Serializable);
            try
            {
                var res = await _uow.TPedidoRestaurante.ObtenerEntidadAsync(p => p.Id == pedidoId);
                if (!res.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETPedidoRestaurante>.Fail(res.Error, res.StatusCode);
                }

                if (res.Data == null)
                {
                    await RollbackSeguroAsync();
                    return Result<ETPedidoRestaurante>.Fail("Pedido no encontrado.", 404);
                }

                var pedido = res.Data;
                if (pedido.EstadoPedido is EstadoPedidoConst.Entregado or EstadoPedidoConst.Cancelado)
                {
                    await RollbackSeguroAsync();
                    return Result<ETPedidoRestaurante>.Fail(
                        $"El pedido ya está '{pedido.EstadoPedido}' y no admite más cambios.", 400);
                }

                if (pedido.EstadoPedido == EstadoPedidoConst.EnCocina &&
                    estadoNorm == EstadoPedidoConst.Entregado &&
                    pedido.EsRoomService)
                {
                    await RollbackSeguroAsync();
                    return Result<ETPedidoRestaurante>.Fail(
                        "Los pedidos de Room Service deben pasar por el estado 'EnCamino' antes de marcarse como 'Entregado'.",
                        400);
                }

                bool transicionValida = (pedido.EstadoPedido, estadoNorm) switch
                {
                    (EstadoPedidoConst.Recibido, EstadoPedidoConst.EnCocina) => true,
                    (EstadoPedidoConst.EnCocina, EstadoPedidoConst.EnCamino) => true,
                    (EstadoPedidoConst.EnCocina, EstadoPedidoConst.Entregado) => !pedido.EsRoomService,
                    (EstadoPedidoConst.EnCamino, EstadoPedidoConst.Entregado) => true,
                    _ => false
                };

                if (!transicionValida)
                {
                    await RollbackSeguroAsync();
                    return Result<ETPedidoRestaurante>.Fail(
                        $"Transición incompatible de '{pedido.EstadoPedido}' a '{estadoNorm}'. Flujo: Recibido -> EnCocina -> EnCamino -> Entregado.",
                        400);
                }

                pedido.EstadoPedido = estadoNorm;
                var upd = await _uow.TPedidoRestaurante.ModificarAsync(pedido);
                if (!upd.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETPedidoRestaurante>.Fail(upd.Error, upd.StatusCode);
                }

                await _uow.CompletarTranAsync();
                return await ObtenerPedidoPorIdAsync(pedido.Id);
            }
            catch
            {
                await RollbackSeguroAsync();
                return Result<ETPedidoRestaurante>.Fail("Error interno al cambiar el estado del pedido.", 500);
            }
        }

        public async Task<Result<ETPedidoRestaurante>> CancelarPedidoAsync(int pedidoId)
        {
            await _uow.EmpezarTransaccionAsync(IsolationLevel.Serializable);
            try
            {
                var res = await _uow.TPedidoRestaurante.ObtenerEntidadAsync(p => p.Id == pedidoId);
                if (!res.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETPedidoRestaurante>.Fail(res.Error, res.StatusCode);
                }

                if (res.Data == null)
                {
                    await RollbackSeguroAsync();
                    return Result<ETPedidoRestaurante>.Fail("Pedido no encontrado.", 404);
                }

                var pedido = res.Data;
                string? errPermiso = ValidarPermiteModificarOCancelar(pedido, "cancelar");
                if (errPermiso != null)
                {
                    await RollbackSeguroAsync();
                    return Result<ETPedidoRestaurante>.Fail(errPermiso, 409);
                }

                pedido.EstadoPedido = EstadoPedidoConst.Cancelado;
                var upd = await _uow.TPedidoRestaurante.ModificarAsync(pedido);
                if (!upd.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETPedidoRestaurante>.Fail(upd.Error, upd.StatusCode);
                }

                await _uow.CompletarTranAsync();
                return await ObtenerPedidoPorIdAsync(pedido.Id);
            }
            catch
            {
                await RollbackSeguroAsync();
                return Result<ETPedidoRestaurante>.Fail("Error interno al cancelar el pedido.", 500);
            }
        }

        private async Task<Result<bool>> ValidarDesactivacionCategoriaAsync(int categoriaId)
        {
            var platillosActivosRes = await _uow.TPlatillo.ContarAsync(p =>
                p.CategoriaId == categoriaId && p.Activo);
            if (!platillosActivosRes.Success)
                return Result<bool>.Fail(platillosActivosRes.Error, platillosActivosRes.StatusCode);

            int platillosActivos = platillosActivosRes.Data ?? 0;
            if (platillosActivos > 0)
            {
                return Result<bool>.Fail(
                    $"No se puede desactivar la categoría porque tiene {platillosActivos} platillo(s) activo(s) dependiente(s). Reasigne o desactive primero los platillos.",
                    409);
            }

            var comandasAbiertasRes = await _uow.TDetallePedido.ContarAsync(d =>
                d.Platillo.CategoriaId == categoriaId &&
                (d.Pedido.EstadoPedido == EstadoPedidoConst.Recibido ||
                 d.Pedido.EstadoPedido == EstadoPedidoConst.EnCocina ||
                 d.Pedido.EstadoPedido == EstadoPedidoConst.EnCamino));
            if (!comandasAbiertasRes.Success)
                return Result<bool>.Fail(comandasAbiertasRes.Error, comandasAbiertasRes.StatusCode);

            int comandasAbiertas = comandasAbiertasRes.Data ?? 0;
            if (comandasAbiertas > 0)
            {
                return Result<bool>.Fail(
                    $"No se puede desactivar la categoría porque existen {comandasAbiertas} línea(s) de platillos de esta categoría en comandas abiertas.",
                    409);
            }

            return Result<bool>.Ok(true);
        }

        private async Task<Result<bool>> ValidarDesactivacionPlatilloAsync(int platilloId)
        {
            var abiertasRes = await _uow.TDetallePedido.ContarAsync(d =>
                d.PlatilloId == platilloId &&
                (d.Pedido.EstadoPedido == EstadoPedidoConst.Recibido ||
                 d.Pedido.EstadoPedido == EstadoPedidoConst.EnCocina ||
                 d.Pedido.EstadoPedido == EstadoPedidoConst.EnCamino));
            if (!abiertasRes.Success)
                return Result<bool>.Fail(abiertasRes.Error, abiertasRes.StatusCode);

            int abiertas = abiertasRes.Data ?? 0;
            if (abiertas > 0)
            {
                return Result<bool>.Fail(
                    $"No se puede desactivar el platillo porque figura en {abiertas} comanda(s) abierta(s). Marque Disponible = false para detener nuevos pedidos sin afectar las comandas en curso.",
                    409);
            }

            return Result<bool>.Ok(true);
        }

        private static Result<List<CrearPedidoItemDTO>> ValidarYAgruparItems(List<CrearPedidoItemDTO>? items)
        {
            if (items == null || items.Count == 0)
                return Result<List<CrearPedidoItemDTO>>.Fail(
                    "Debe seleccionar al menos un platillo para el pedido.", 400);

            foreach (var item in items)
            {
                if (item == null || item.PlatilloId <= 0)
                    return Result<List<CrearPedidoItemDTO>>.Fail(
                        "Todos los platillos seleccionados deben tener un identificador válido.", 400);

                if (item.Cantidad < CantidadMinimaItem || item.Cantidad > CantidadMaximaItem)
                    return Result<List<CrearPedidoItemDTO>>.Fail(
                        $"La cantidad por platillo debe estar entre {CantidadMinimaItem} y {CantidadMaximaItem}.", 400);
            }

            var agrupados = items
                .GroupBy(i => i.PlatilloId)
                .Select(g => new CrearPedidoItemDTO
                {
                    PlatilloId = g.Key,
                    Cantidad = g.Sum(x => x.Cantidad)
                })
                .ToList();

            if (agrupados.Any(i => i.Cantidad < CantidadMinimaItem || i.Cantidad > CantidadMaximaItem))
                return Result<List<CrearPedidoItemDTO>>.Fail(
                    $"La cantidad acumulada por platillo debe estar entre {CantidadMinimaItem} y {CantidadMaximaItem}.", 400);

            return Result<List<CrearPedidoItemDTO>>.Ok(agrupados);
        }

        private static string? ValidarModalidadYTextosPedido(
            bool esRoomService,
            string? numeroMesa,
            string? instruccionesEspeciales)
        {
            if (!esRoomService && string.IsNullOrWhiteSpace(numeroMesa))
                return "Debe indicar el número de mesa para pedidos en salón.";

            string? errMesa = ValidadorNegocio.ValidarLongitud(numeroMesa, 20, "NumeroMesa");
            if (errMesa != null)
                return errMesa;

            string? errInst = ValidadorNegocio.ValidarLongitud(instruccionesEspeciales, 500, "InstruccionesEspeciales");
            if (errInst != null)
                return errInst;

            return null;
        }

        private string? ValidarFechaHoraDeseada(
            DateTime fechaDeseadaUtc,
            DateTime ahoraUtc,
            Reservacione reserva,
            bool exigirNoPasada)
        {
            if (exigirNoPasada && fechaDeseadaUtc < ahoraUtc.AddMinutes(-ToleranciaPasadoMinutos))
                return "La fecha y hora deseada del pedido no puede ser anterior a la hora actual.";

            DateOnly fechaLocal = _reloj.ConvertirUtcAFechaHotel(fechaDeseadaUtc);
            if (fechaLocal < reserva.FechaInicio || fechaLocal > reserva.FechaFin)
                return $"La fecha deseada ({fechaLocal:yyyy-MM-dd}) debe estar dentro de la estadía ({reserva.FechaInicio:yyyy-MM-dd} a {reserva.FechaFin:yyyy-MM-dd}).";

            TimeOnly horaLocal = _reloj.ConvertirUtcAHoraHotel(fechaDeseadaUtc);
            if (horaLocal < _opciones.HoraAperturaRestaurante || horaLocal > _opciones.HoraCierreRestaurante)
                return $"El horario de atención del restaurante es de {_opciones.HoraAperturaRestaurante:HH:mm} a {_opciones.HoraCierreRestaurante:HH:mm}.";

            return null;
        }

        private string? ValidarPermiteModificarOCancelar(PedidosRestaurante pedido, string accion)
        {
            if (pedido.EstadoPedido != EstadoPedidoConst.Recibido)
                return $"Solo se puede {accion} un pedido en estado 'Recibido'. Estado actual: '{pedido.EstadoPedido}'.";

            DateTime fechaPedidoUtc = AsegurarUtcDesdeBd(pedido.FechaPedido);
            DateTime fechaDeseadaUtc = AsegurarUtcDesdeBd(pedido.FechaHoraDeseada);
            bool esProgramado = fechaDeseadaUtc > fechaPedidoUtc.AddMinutes(UmbralPedidoProgramadoMinutos);

            if (esProgramado)
            {
                TimeSpan limite = TimeSpan.FromMinutes(_opciones.MinutosLimiteModificacionPedido);
                if (fechaDeseadaUtc - _reloj.UtcNow < limite)
                {
                    return $"No se puede {accion} un pedido programado cuando faltan menos de {_opciones.MinutosLimiteModificacionPedido} minutos para la hora deseada.";
                }
            }

            return null;
        }

        private async Task<Result<(List<DetallePedido> Detalles, decimal Subtotal)>> ConstruirDetallesPedidoAsync(
            List<CrearPedidoItemDTO> itemsAgrupados,
            int pedidoId)
        {
            var idsPlatillos = itemsAgrupados.Select(i => i.PlatilloId).ToList();
            var platillosRes = await _uow.TPlatillo.BuscarAsync(p => idsPlatillos.Contains(p.Id), ["Categoria"]);
            if (!platillosRes.Success)
                return Result<(List<DetallePedido>, decimal)>.Fail(platillosRes.Error, platillosRes.StatusCode);

            var mapaPlatillos = platillosRes.Data!.ToDictionary(p => p.Id);
            var detalles = new List<DetallePedido>();
            decimal subtotal = 0m;

            foreach (var item in itemsAgrupados)
            {
                if (!mapaPlatillos.TryGetValue(item.PlatilloId, out var platillo))
                    return Result<(List<DetallePedido>, decimal)>.Fail($"El platillo ID {item.PlatilloId} no existe.", 404);

                if (!platillo.Activo || !platillo.Disponible)
                    return Result<(List<DetallePedido>, decimal)>.Fail(
                        $"El platillo '{platillo.Nombre}' no está disponible en este momento.", 400);

                if (platillo.Categoria == null || !platillo.Categoria.Activo)
                    return Result<(List<DetallePedido>, decimal)>.Fail(
                        $"La categoría del platillo '{platillo.Nombre}' se encuentra inactiva.", 400);

                decimal subItem = Math.Round(platillo.Precio * item.Cantidad, 2);
                subtotal = Math.Round(subtotal + subItem, 2);

                var detalle = new DetallePedido
                {
                    PlatilloId = platillo.Id,
                    Cantidad = item.Cantidad,
                    PrecioUnitario = platillo.Precio,
                    Subtotal = subItem
                };
                if (pedidoId > 0)
                    detalle.PedidoId = pedidoId;

                detalles.Add(detalle);
            }

            return Result<(List<DetallePedido>, decimal)>.Ok((detalles, subtotal));
        }

        private static string? NormalizarEstadoPedido(string? estado)
        {
            if (string.IsNullOrWhiteSpace(estado))
                return null;

            return EstadoPedidoConst.Todos.FirstOrDefault(e =>
                e.Equals(estado.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        private static DateTime AsegurarUtcDesdeBd(DateTime fecha) => fecha.Kind switch
        {
            DateTimeKind.Utc => fecha,
            DateTimeKind.Local => fecha.ToUniversalTime(),
            _ => DateTime.SpecifyKind(fecha, DateTimeKind.Utc)
        };

        private async Task RollbackSeguroAsync()
        {
            try
            {
                await _uow.RollbackAsync();
            }
            catch
            {
                // Ignorar si la conexión o transacción ya fue abortada durante un fallo de persistencia
            }
            finally
            {
                try
                {
                    _uow.DiscardChanges();
                }
                catch
                {
                    // Ignorar si la conexión ya no está disponible tras un error de persistencia
                }
            }
        }
    }
}
