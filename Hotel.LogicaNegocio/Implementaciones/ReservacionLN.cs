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
    public class ReservacionLN : IReservacionLN
    {
        private const int MaxNochesReserva = 365;
        private const int MaxAniosAnticipacion = 2;
        private const int MaxDiasMatriz = 62;
        private const decimal MaxAjusteCheckOutAbsoluto = 10_000_000m;
        private const string MensajeEfectivoSoloRecepcion =
            "Los pagos en efectivo solo pueden ser registrados presencialmente en recepción.";

        private readonly IUnidadTrabajoEF _uow;
        private readonly IMapper _mapper;
        private readonly IRelojHotel _reloj;
        private readonly OpcionesHotel _opciones;

        public ReservacionLN(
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

        private static Expression<Func<Reservacione, ETReservacion>> ProyeccionReservacion =>
            r => new ETReservacion
            {
                Id = r.Id,
                Codigo = r.Codigo,
                ClienteId = r.ClienteId,
                ClienteNombreCompleto = r.Cliente.Nombres + " " + r.Cliente.Apellidos,
                ClienteDocumento = r.Cliente.TipoDocumento + ": " + r.Cliente.NumeroDocumento,
                HabitacionId = r.HabitacionId,
                HabitacionNumero = r.Habitacion.Numero,
                TipoHabitacionNombre = r.Habitacion.TipoHabitacion.Nombre,
                FechaInicio = r.FechaInicio,
                FechaFin = r.FechaFin,
                HoraLlegadaPactada = r.HoraLlegadaPactada,
                Estado = r.Estado,
                CantidadHuespedes = r.CantidadHuespedes,
                SubtotalHospedaje = r.SubtotalHospedaje,
                RecargoTemporada = r.RecargoTemporada,
                RecargoPersonasExtra = r.RecargoPersonasExtra,
                DescuentoCliente = r.DescuentoCliente,
                Impuestos = r.Impuestos,
                AjustesCheckOut = r.AjustesCheckOut,
                CostoTotal = r.CostoTotal,
                MontoAnticipoRequerido = r.MontoAnticipoRequerido,
                TotalPagado = r.Pagos.Sum(p => (decimal?)p.Monto) ?? 0m,
                TotalConsumosRestaurante = r.PedidosRestaurantes
                    .Where(p => p.EstadoPedido != EstadoPedidoConst.Cancelado)
                    .Sum(p => (decimal?)p.Total) ?? 0m,
                SaldoPendiente = (r.CostoTotal + r.AjustesCheckOut +
                    (r.PedidosRestaurantes
                        .Where(p => p.EstadoPedido != EstadoPedidoConst.Cancelado)
                        .Sum(p => (decimal?)p.Total) ?? 0m))
                    - (r.Pagos.Sum(p => (decimal?)p.Monto) ?? 0m),
                FechaCheckInReal = r.FechaCheckInReal,
                FechaCheckOutReal = r.FechaCheckOutReal,
                Acompanantes = r.Acompanantes,
                LlavesAsignadas = r.LlavesAsignadas,
                Observaciones = r.Observaciones,
                FechaCreacion = r.FechaCreacion,
                RowVersion = r.RowVersion
            };

        public async Task<Result<IEnumerable<ETReservacion>>> BuscarAsync(
            string? codigoODocumento = null,
            int? clienteId = null,
            int? habitacionId = null,
            string? estado = null,
            DateOnly? desde = null,
            DateOnly? hasta = null)
        {
            if (desde.HasValue && hasta.HasValue && desde.Value > hasta.Value)
                return Result<IEnumerable<ETReservacion>>.Fail(
                    "La fecha 'desde' no puede ser posterior a la fecha 'hasta'.", 400);

            string term = (codigoODocumento ?? string.Empty).Trim().ToLowerInvariant();
            string? estadoFiltro = string.IsNullOrWhiteSpace(estado) ? null : estado.Trim();

            var res = await _uow.TReservacion.EjecutarConsultaAsync(q =>
            {
                if (!string.IsNullOrEmpty(term))
                {
                    q = q.Where(r =>
                        r.Codigo.ToLower().Contains(term) ||
                        r.Cliente.NumeroDocumento.ToLower().Contains(term) ||
                        r.Cliente.Nombres.ToLower().Contains(term) ||
                        r.Cliente.Apellidos.ToLower().Contains(term) ||
                        r.Habitacion.Numero.ToLower().Contains(term));
                }

                if (clienteId.HasValue) q = q.Where(r => r.ClienteId == clienteId.Value);
                if (habitacionId.HasValue) q = q.Where(r => r.HabitacionId == habitacionId.Value);
                if (estadoFiltro != null) q = q.Where(r => r.Estado == estadoFiltro);
                if (desde.HasValue) q = q.Where(r => r.FechaFin > desde.Value);
                if (hasta.HasValue) q = q.Where(r => r.FechaInicio <= hasta.Value);

                return q.OrderByDescending(r => r.FechaCreacion)
                        .Select(ProyeccionReservacion);
            });

            if (!res.Success) return Result<IEnumerable<ETReservacion>>.Fail(res.Error, res.StatusCode);
            return Result<IEnumerable<ETReservacion>>.Ok(res.Data!);
        }

        public async Task<Result<ETReservacion>> ObtenerPorIdAsync(int id)
        {
            var res = await _uow.TReservacion.EjecutarPrimeroAsync(q =>
                q.Where(r => r.Id == id)
                 .Select(ProyeccionReservacion));

            if (!res.Success) return Result<ETReservacion>.Fail(res.Error, res.StatusCode);
            if (res.Data == null) return Result<ETReservacion>.Fail("Reservación no encontrada.", 404);
            return Result<ETReservacion>.Ok(res.Data);
        }

        public async Task<Result<ETReservacion>> ObtenerPorCodigoAsync(string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo))
                return Result<ETReservacion>.Fail("El código de reservación es obligatorio.", 400);

            string cod = codigo.Trim().ToUpperInvariant();
            var res = await _uow.TReservacion.EjecutarPrimeroAsync(q =>
                q.Where(r => r.Codigo.ToUpper() == cod)
                 .Select(ProyeccionReservacion));

            if (!res.Success) return Result<ETReservacion>.Fail(res.Error, res.StatusCode);
            if (res.Data == null) return Result<ETReservacion>.Fail($"No existe una reservación con código '{codigo.Trim()}'.", 404);
            return Result<ETReservacion>.Ok(res.Data);
        }

        public async Task<Result<CotizacionResponseDTO>> CotizarAsync(CotizacionRequestDTO request)
        {
            if (request == null)
                return Result<CotizacionResponseDTO>.Fail("Los datos de cotización son obligatorios.", 400);

            string? errorFechas = ValidarRangoYHorizonte(request.FechaInicio, request.FechaFin, exigirNoPasado: true);
            if (errorFechas != null)
                return Result<CotizacionResponseDTO>.Fail(errorFechas, 400);

            if (request.CantidadHuespedes <= 0)
                return Result<CotizacionResponseDTO>.Fail("La cantidad de huéspedes debe ser mayor que cero.", 400);

            var habRes = await _uow.THabitacion.ObtenerEntidadAsync(h => h.Id == request.HabitacionId, ["TipoHabitacion"]);
            if (!habRes.Success) return Result<CotizacionResponseDTO>.Fail(habRes.Error, habRes.StatusCode);
            if (habRes.Data == null) return Result<CotizacionResponseDTO>.Fail("Habitación no encontrada.", 404);

            var hab = habRes.Data;
            int capacidadTotal = hab.TipoHabitacion.CapacidadAdultos + hab.TipoHabitacion.CapacidadNinos;
            if (request.CantidadHuespedes > capacidadTotal)
                return Result<CotizacionResponseDTO>.Fail(
                    $"La habitación {hab.Numero} admite máximo {capacidadTotal} huéspedes.", 400);

            bool esClienteFrecuente = false;
            if (request.ClienteId.HasValue)
            {
                var cliRes = await _uow.TCliente.ObtenerEntidadAsync(c => c.Id == request.ClienteId.Value);
                if (!cliRes.Success) return Result<CotizacionResponseDTO>.Fail(cliRes.Error, cliRes.StatusCode);
                if (cliRes.Data != null)
                    esClienteFrecuente = cliRes.Data.EsClienteFrecuente;
            }

            bool disponible = hab.Activa &&
                hab.EstadoOperativo != EstadoHabitacion.EnMantenimiento &&
                hab.EstadoOperativo != EstadoHabitacion.Bloqueada;

            string? motivo = disponible
                ? null
                : !hab.Activa
                    ? $"La habitación {hab.Numero} está inactiva."
                    : $"La habitación {hab.Numero} está en estado '{hab.EstadoOperativo}'.";

            if (disponible)
            {
                var traslapes = await _uow.TReservacion.ContarAsync(r =>
                    r.HabitacionId == hab.Id &&
                    r.Estado != EstadoReservacion.Cancelada &&
                    r.Estado != EstadoReservacion.Completada &&
                    r.FechaInicio < request.FechaFin &&
                    r.FechaFin > request.FechaInicio);

                if (!traslapes.Success)
                    return Result<CotizacionResponseDTO>.Fail(traslapes.Error, traslapes.StatusCode);

                if ((traslapes.Data ?? 0) > 0)
                {
                    disponible = false;
                    motivo = $"La habitación {hab.Numero} ya tiene una reservación que se cruza con las fechas solicitadas.";
                }
            }

            var calculo = CalculadoraTarifas.Calcular(
                request.FechaInicio,
                request.FechaFin,
                hab.TipoHabitacion.PrecioBasePorNoche,
                hab.TipoHabitacion.CapacidadAdultos,
                request.CantidadHuespedes,
                esClienteFrecuente,
                _opciones.PorcentajeIva);

            return Result<CotizacionResponseDTO>.Ok(new CotizacionResponseDTO
            {
                HabitacionId = hab.Id,
                HabitacionNumero = hab.Numero,
                TipoHabitacion = hab.TipoHabitacion.Nombre,
                Disponible = disponible,
                MensajeDisponibilidad = motivo ?? "Disponible para el período seleccionado.",
                Noches = calculo.Noches,
                TarifaBasePorNoche = calculo.TarifaBasePorNoche,
                SubtotalHospedaje = calculo.SubtotalHospedaje,
                RecargoTemporada = calculo.RecargoTemporada,
                RecargoPersonasExtra = calculo.RecargoPersonasExtra,
                DescuentoCliente = calculo.DescuentoCliente,
                PorcentajeIva = calculo.PorcentajeIva,
                Impuestos = calculo.Impuestos,
                CostoTotal = calculo.CostoTotal,
                MontoAnticipoRequerido = calculo.MontoAnticipoRequerido,
                DetalleTemporada = calculo.DetalleTemporada
            });
        }

        public async Task<Result<ETReservacion>> CrearReservacionAsync(
            CrearReservacionRequestDTO request,
            bool permitirEfectivo = true)
        {
            if (request == null)
                return Result<ETReservacion>.Fail("Los datos de la reservación son obligatorios.", 400);

            string? errorFechas = ValidarRangoYHorizonte(request.FechaInicio, request.FechaFin, exigirNoPasado: true);
            if (errorFechas != null)
                return Result<ETReservacion>.Fail(errorFechas, 400);

            if (request.CantidadHuespedes <= 0)
                return Result<ETReservacion>.Fail("La cantidad de huéspedes debe ser mayor que cero.", 400);

            string? errorLongitud =
                ValidadorNegocio.ValidarLongitud(request.Acompanantes, 500, "Acompañantes") ??
                ValidadorNegocio.ValidarLongitud(request.Observaciones, 500, "Observaciones") ??
                ValidadorNegocio.ValidarLongitud(request.ReferenciaPagoAnticipo, 100, "Referencia de pago del anticipo");
            if (errorLongitud != null)
                return Result<ETReservacion>.Fail(errorLongitud, 400);

            string? metodoAnticipo = null;
            decimal montoAnticipo = 0m;
            if (request.ConfirmarConAnticipo)
            {
                metodoAnticipo = NormalizarMetodoPago(request.MetodoPagoAnticipo);
                if (metodoAnticipo == null)
                    return Result<ETReservacion>.Fail("Método de pago inválido para el anticipo.", 400);

                if (!permitirEfectivo && metodoAnticipo == MetodoPagoConst.Efectivo)
                    return Result<ETReservacion>.Fail(MensajeEfectivoSoloRecepcion, 403);

                if (metodoAnticipo != MetodoPagoConst.Efectivo && string.IsNullOrWhiteSpace(request.ReferenciaPagoAnticipo))
                    return Result<ETReservacion>.Fail(
                        "La referencia de transacción es obligatoria para pagos con tarjeta o transferencia.", 400);

                if (!request.MontoAnticipoPagado.HasValue)
                    return Result<ETReservacion>.Fail("Debe indicar el monto del anticipo para confirmar la reservación.", 400);

                montoAnticipo = Math.Round(request.MontoAnticipoPagado.Value, 2);
                if (montoAnticipo <= 0m)
                    return Result<ETReservacion>.Fail("El monto del anticipo debe ser mayor que cero.", 400);
            }

            await _uow.EmpezarTransaccionAsync(IsolationLevel.Serializable);
            try
            {
                var clienteRes = await _uow.TCliente.ObtenerEntidadAsync(c => c.Id == request.ClienteId);
                if (!clienteRes.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail(clienteRes.Error, clienteRes.StatusCode);
                }
                if (clienteRes.Data == null)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail("El cliente seleccionado no existe.", 404);
                }

                var habRes = await _uow.THabitacion.ObtenerEntidadAsync(h => h.Id == request.HabitacionId, ["TipoHabitacion"]);
                if (!habRes.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail(habRes.Error, habRes.StatusCode);
                }
                if (habRes.Data == null)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail("La habitación seleccionada no existe.", 404);
                }

                var hab = habRes.Data;
                if (!hab.Activa || hab.EstadoOperativo is EstadoHabitacion.EnMantenimiento or EstadoHabitacion.Bloqueada)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail(
                        $"La habitación {hab.Numero} no está habilitada para reservas (estado: {hab.EstadoOperativo}).", 409);
                }

                int capMax = hab.TipoHabitacion.CapacidadAdultos + hab.TipoHabitacion.CapacidadNinos;
                if (request.CantidadHuespedes > capMax)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail(
                        $"La cantidad de huéspedes ({request.CantidadHuespedes}) supera la capacidad máxima de la habitación ({capMax}).", 400);
                }

                var colisiones = await _uow.TReservacion.ContarAsync(r =>
                    r.HabitacionId == hab.Id &&
                    r.Estado != EstadoReservacion.Cancelada &&
                    r.Estado != EstadoReservacion.Completada &&
                    r.FechaInicio < request.FechaFin &&
                    r.FechaFin > request.FechaInicio);

                if (!colisiones.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail(colisiones.Error, colisiones.StatusCode);
                }

                if ((colisiones.Data ?? 0) > 0)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail(
                        $"Conflicto de disponibilidad: la habitación {hab.Numero} acaba de ser reservada para ese rango de fechas.", 409);
                }

                var calculo = CalculadoraTarifas.Calcular(
                    request.FechaInicio,
                    request.FechaFin,
                    hab.TipoHabitacion.PrecioBasePorNoche,
                    hab.TipoHabitacion.CapacidadAdultos,
                    request.CantidadHuespedes,
                    clienteRes.Data.EsClienteFrecuente,
                    _opciones.PorcentajeIva);

                string estadoInicial = EstadoReservacion.PendientePago;
                if (request.ConfirmarConAnticipo)
                {
                    if (montoAnticipo < calculo.MontoAnticipoRequerido)
                    {
                        await RollbackSeguroAsync();
                        return Result<ETReservacion>.Fail(
                            $"Para confirmar se requiere un anticipo mínimo de {calculo.MontoAnticipoRequerido:C2}.", 400);
                    }
                    if (montoAnticipo > calculo.CostoTotal)
                    {
                        await RollbackSeguroAsync();
                        return Result<ETReservacion>.Fail("El anticipo no puede superar el costo total de la reservación.", 400);
                    }
                    estadoInicial = EstadoReservacion.Confirmada;
                }

                var codigoRes = await GenerarCodigoUnicoAsync();
                if (!codigoRes.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail(codigoRes.Error, codigoRes.StatusCode);
                }

                DateTime ahoraUtc = _reloj.UtcNow;
                var nuevaReserva = new Reservacione
                {
                    Codigo = codigoRes.Data!,
                    ClienteId = request.ClienteId,
                    HabitacionId = request.HabitacionId,
                    FechaInicio = request.FechaInicio,
                    FechaFin = request.FechaFin,
                    HoraLlegadaPactada = request.HoraLlegadaPactada,
                    Estado = estadoInicial,
                    CantidadHuespedes = request.CantidadHuespedes,
                    SubtotalHospedaje = calculo.SubtotalHospedaje,
                    RecargoTemporada = calculo.RecargoTemporada,
                    RecargoPersonasExtra = calculo.RecargoPersonasExtra,
                    DescuentoCliente = calculo.DescuentoCliente,
                    Impuestos = calculo.Impuestos,
                    AjustesCheckOut = 0m,
                    CostoTotal = calculo.CostoTotal,
                    MontoAnticipoRequerido = calculo.MontoAnticipoRequerido,
                    Acompanantes = string.IsNullOrWhiteSpace(request.Acompanantes) ? null : request.Acompanantes.Trim(),
                    Observaciones = string.IsNullOrWhiteSpace(request.Observaciones) ? null : request.Observaciones.Trim(),
                    FechaCreacion = ahoraUtc
                };

                var insRes = await _uow.TReservacion.InsertarAsync(nuevaReserva);
                if (!insRes.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail(insRes.Error, insRes.StatusCode);
                }

                if (request.ConfirmarConAnticipo)
                {
                    var numeroCompRes = await GenerarNumeroComprobanteUnicoAsync(
                        nuevaReserva.Id,
                        TipoComprobanteConst.Recibo,
                        "1");
                    if (!numeroCompRes.Success)
                    {
                        await RollbackSeguroAsync();
                        return Result<ETReservacion>.Fail(numeroCompRes.Error, numeroCompRes.StatusCode);
                    }

                    var pago = new Pago
                    {
                        ReservacionId = nuevaReserva.Id,
                        Monto = montoAnticipo,
                        MetodoPago = metodoAnticipo!,
                        FechaPago = ahoraUtc,
                        ReferenciaTransaccion = string.IsNullOrWhiteSpace(request.ReferenciaPagoAnticipo)
                            ? null
                            : request.ReferenciaPagoAnticipo.Trim(),
                        TipoComprobante = TipoComprobanteConst.Recibo,
                        NumeroComprobante = numeroCompRes.Data!,
                        Notas = "Anticipo inicial al crear reservación"
                    };

                    var insPago = await _uow.TPago.InsertarAsync(pago);
                    if (!insPago.Success)
                    {
                        await RollbackSeguroAsync();
                        return Result<ETReservacion>.Fail(insPago.Error, insPago.StatusCode);
                    }

                    var syncHab = await SincronizarEstadoHabitacionReservaAsync(hab, permitirMarcarReservada: true);
                    if (!syncHab.Success)
                    {
                        await RollbackSeguroAsync();
                        return Result<ETReservacion>.Fail(syncHab.Error, syncHab.StatusCode);
                    }
                }

                await _uow.CompletarTranAsync();

                var creadaRes = await ObtenerPorIdAsync(nuevaReserva.Id);
                if (!creadaRes.Success)
                    return creadaRes;

                return Result<ETReservacion>.Ok(creadaRes.Data!, 201);
            }
            catch
            {
                await RollbackSeguroAsync();
                return Result<ETReservacion>.Fail("Error interno al crear la reservación.", 500);
            }
        }

        public async Task<Result<ETReservacion>> ModificarReservacionAsync(
            int reservacionId,
            ModificarReservacionRequestDTO request)
        {
            if (request == null)
                return Result<ETReservacion>.Fail("Los datos para modificar la reservación son obligatorios.", 400);

            string? errorFechas = ValidarRangoYHorizonte(request.FechaInicio, request.FechaFin, exigirNoPasado: false);
            if (errorFechas != null)
                return Result<ETReservacion>.Fail(errorFechas, 400);

            if (request.CantidadHuespedes <= 0)
                return Result<ETReservacion>.Fail("La cantidad de huéspedes debe ser mayor que cero.", 400);

            string? errorLongitud =
                ValidadorNegocio.ValidarLongitud(request.Acompanantes, 500, "Acompañantes") ??
                ValidadorNegocio.ValidarLongitud(request.Observaciones, 500, "Observaciones");
            if (errorLongitud != null)
                return Result<ETReservacion>.Fail(errorLongitud, 400);

            await _uow.EmpezarTransaccionAsync(IsolationLevel.Serializable);
            try
            {
                var resReserva = await _uow.TReservacion.ObtenerEntidadAsync(r => r.Id == reservacionId);
                if (!resReserva.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail(resReserva.Error, resReserva.StatusCode);
                }
                if (resReserva.Data == null)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail("Reservación no encontrada.", 404);
                }

                var reserva = resReserva.Data;
                if (reserva.Estado is not (EstadoReservacion.PendientePago or EstadoReservacion.Confirmada))
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail(
                        $"Solo se pueden modificar reservaciones en estado 'PendientePago' o 'Confirmada'. Estado actual: '{reserva.Estado}'.", 400);
                }

                DateOnly hoy = _reloj.HoyHotel;
                if (request.FechaInicio != reserva.FechaInicio && request.FechaInicio < hoy)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail("No se permiten reservaciones con fecha de entrada anterior a hoy.", 400);
                }
                if (request.FechaFin != reserva.FechaFin && request.FechaFin <= hoy)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail("La fecha de salida debe ser posterior a hoy.", 400);
                }

                var clienteRes = await _uow.TCliente.ObtenerEntidadAsync(c => c.Id == reserva.ClienteId);
                if (!clienteRes.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail(clienteRes.Error, clienteRes.StatusCode);
                }
                if (clienteRes.Data == null)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail("El cliente asociado no existe.", 404);
                }

                var habDestinoRes = await _uow.THabitacion.ObtenerEntidadAsync(h => h.Id == request.HabitacionId, ["TipoHabitacion"]);
                if (!habDestinoRes.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail(habDestinoRes.Error, habDestinoRes.StatusCode);
                }
                if (habDestinoRes.Data == null)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail("La habitación seleccionada no existe.", 404);
                }

                var habDestino = habDestinoRes.Data;
                if (!habDestino.Activa || habDestino.EstadoOperativo is EstadoHabitacion.EnMantenimiento or EstadoHabitacion.Bloqueada)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail(
                        $"La habitación {habDestino.Numero} no está habilitada para reservas (estado: {habDestino.EstadoOperativo}).", 409);
                }

                int capMax = habDestino.TipoHabitacion.CapacidadAdultos + habDestino.TipoHabitacion.CapacidadNinos;
                if (request.CantidadHuespedes > capMax)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail(
                        $"La cantidad de huéspedes ({request.CantidadHuespedes}) supera la capacidad máxima de la habitación ({capMax}).", 400);
                }

                var colisiones = await _uow.TReservacion.ContarAsync(r =>
                    r.Id != reservacionId &&
                    r.HabitacionId == habDestino.Id &&
                    r.Estado != EstadoReservacion.Cancelada &&
                    r.Estado != EstadoReservacion.Completada &&
                    r.FechaInicio < request.FechaFin &&
                    r.FechaFin > request.FechaInicio);

                if (!colisiones.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail(colisiones.Error, colisiones.StatusCode);
                }

                if ((colisiones.Data ?? 0) > 0)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail(
                        $"Conflicto de disponibilidad: la habitación {habDestino.Numero} ya tiene una reservación que se traslapa con ese rango de fechas.", 409);
                }

                var calculo = CalculadoraTarifas.Calcular(
                    request.FechaInicio,
                    request.FechaFin,
                    habDestino.TipoHabitacion.PrecioBasePorNoche,
                    habDestino.TipoHabitacion.CapacidadAdultos,
                    request.CantidadHuespedes,
                    clienteRes.Data.EsClienteFrecuente,
                    _opciones.PorcentajeIva);

                var pagadoRes = await ObtenerTotalPagadoAsync(reserva.Id);
                if (!pagadoRes.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail(pagadoRes.Error, pagadoRes.StatusCode);
                }

                var restauranteRes = await ObtenerTotalRestauranteAsync(reserva.Id);
                if (!restauranteRes.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail(restauranteRes.Error, restauranteRes.StatusCode);
                }

                decimal totalPagado = pagadoRes.Data;
                decimal totalRestaurante = restauranteRes.Data;

                if (calculo.CostoTotal + totalRestaurante < totalPagado)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail(
                        $"El nuevo total ({calculo.CostoTotal + totalRestaurante:C2}) no puede ser inferior al monto ya pagado ({totalPagado:C2}).", 409);
                }

                int habitacionAnteriorId = reserva.HabitacionId;

                reserva.HabitacionId = habDestino.Id;
                reserva.FechaInicio = request.FechaInicio;
                reserva.FechaFin = request.FechaFin;
                reserva.HoraLlegadaPactada = request.HoraLlegadaPactada;
                reserva.CantidadHuespedes = request.CantidadHuespedes;
                reserva.SubtotalHospedaje = calculo.SubtotalHospedaje;
                reserva.RecargoTemporada = calculo.RecargoTemporada;
                reserva.RecargoPersonasExtra = calculo.RecargoPersonasExtra;
                reserva.DescuentoCliente = calculo.DescuentoCliente;
                reserva.Impuestos = calculo.Impuestos;
                reserva.CostoTotal = calculo.CostoTotal;
                reserva.MontoAnticipoRequerido = calculo.MontoAnticipoRequerido;
                reserva.Acompanantes = string.IsNullOrWhiteSpace(request.Acompanantes) ? null : request.Acompanantes.Trim();
                reserva.Observaciones = string.IsNullOrWhiteSpace(request.Observaciones) ? null : request.Observaciones.Trim();

                if (reserva.Estado == EstadoReservacion.Confirmada && totalPagado < calculo.MontoAnticipoRequerido)
                    reserva.Estado = EstadoReservacion.PendientePago;
                else if (reserva.Estado == EstadoReservacion.PendientePago &&
                         totalPagado >= calculo.MontoAnticipoRequerido &&
                         totalPagado > 0m &&
                         reserva.FechaFin > hoy)
                    reserva.Estado = EstadoReservacion.Confirmada;

                if (request.RowVersion is { Length: > 0 })
                    _uow.TReservacion.AplicarRowVersionOriginal(reserva, request.RowVersion);

                var updRes = await _uow.TReservacion.ModificarAsync(reserva);
                if (!updRes.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail(updRes.Error, updRes.StatusCode);
                }

                if (habitacionAnteriorId != habDestino.Id)
                {
                    var habAntRes = await _uow.THabitacion.ObtenerEntidadAsync(h => h.Id == habitacionAnteriorId);
                    if (!habAntRes.Success)
                    {
                        await RollbackSeguroAsync();
                        return Result<ETReservacion>.Fail(habAntRes.Error, habAntRes.StatusCode);
                    }

                    if (habAntRes.Data != null)
                    {
                        var syncAnt = await SincronizarEstadoHabitacionReservaAsync(habAntRes.Data, permitirMarcarReservada: false);
                        if (!syncAnt.Success)
                        {
                            await RollbackSeguroAsync();
                            return Result<ETReservacion>.Fail(syncAnt.Error, syncAnt.StatusCode);
                        }
                    }
                }

                var syncDest = await SincronizarEstadoHabitacionReservaAsync(
                    habDestino,
                    permitirMarcarReservada: reserva.Estado == EstadoReservacion.Confirmada);
                if (!syncDest.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail(syncDest.Error, syncDest.StatusCode);
                }

                await _uow.CompletarTranAsync();
                return await ObtenerPorIdAsync(reserva.Id);
            }
            catch
            {
                await RollbackSeguroAsync();
                return Result<ETReservacion>.Fail("Error interno al modificar la reservación.", 500);
            }
        }

        public async Task<Result<ETReservacion>> ConfirmarReservacionAsync(int reservacionId)
        {
            await _uow.EmpezarTransaccionAsync(IsolationLevel.Serializable);
            try
            {
                var res = await _uow.TReservacion.ObtenerEntidadAsync(r => r.Id == reservacionId, ["Habitacion"]);
                if (!res.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail(res.Error, res.StatusCode);
                }
                if (res.Data == null)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail("Reservación no encontrada.", 404);
                }

                var reserva = res.Data;
                if (reserva.Estado != EstadoReservacion.PendientePago)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail(
                        $"Solo se pueden confirmar reservaciones en estado 'PendientePago'. Estado actual: {reserva.Estado}.", 400);
                }

                if (!reserva.Habitacion.Activa ||
                    reserva.Habitacion.EstadoOperativo is EstadoHabitacion.EnMantenimiento or EstadoHabitacion.Bloqueada)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail(
                        $"La habitación {reserva.Habitacion.Numero} no está disponible para confirmar la reservación (estado: {reserva.Habitacion.EstadoOperativo}).", 409);
                }

                if (reserva.FechaFin <= _reloj.HoyHotel)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail("No se puede confirmar una reservación cuya fecha de salida ya venció.", 400);
                }

                var colisiones = await _uow.TReservacion.ContarAsync(r =>
                    r.Id != reserva.Id &&
                    r.HabitacionId == reserva.HabitacionId &&
                    (r.Estado == EstadoReservacion.Confirmada || r.Estado == EstadoReservacion.EnCurso) &&
                    r.FechaInicio < reserva.FechaFin &&
                    r.FechaFin > reserva.FechaInicio);

                if (!colisiones.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail(colisiones.Error, colisiones.StatusCode);
                }

                if ((colisiones.Data ?? 0) > 0)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail("Existe otra reservación confirmada o en curso que se traslapa con estas fechas.", 409);
                }

                var pagadoRes = await ObtenerTotalPagadoAsync(reserva.Id);
                if (!pagadoRes.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail(pagadoRes.Error, pagadoRes.StatusCode);
                }

                decimal pagado = pagadoRes.Data;
                if (pagado < reserva.MontoAnticipoRequerido)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail(
                        $"No cumple con la seña mínima requerida ({reserva.MontoAnticipoRequerido:C2}). Pagado actual: {pagado:C2}.", 400);
                }

                reserva.Estado = EstadoReservacion.Confirmada;
                var updReserva = await _uow.TReservacion.ModificarAsync(reserva);
                if (!updReserva.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail(updReserva.Error, updReserva.StatusCode);
                }

                var syncHab = await SincronizarEstadoHabitacionReservaAsync(reserva.Habitacion, permitirMarcarReservada: true);
                if (!syncHab.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail(syncHab.Error, syncHab.StatusCode);
                }

                await _uow.CompletarTranAsync();
                return await ObtenerPorIdAsync(reserva.Id);
            }
            catch
            {
                await RollbackSeguroAsync();
                return Result<ETReservacion>.Fail("Error interno al confirmar la reservación.", 500);
            }
        }

        public async Task<Result<ETReservacion>> CancelarReservacionAsync(int reservacionId, string? motivo = null)
        {
            await _uow.EmpezarTransaccionAsync(IsolationLevel.Serializable);
            try
            {
                var res = await _uow.TReservacion.ObtenerEntidadAsync(r => r.Id == reservacionId, ["Habitacion"]);
                if (!res.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail(res.Error, res.StatusCode);
                }
                if (res.Data == null)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail("Reservación no encontrada.", 404);
                }

                var reserva = res.Data;
                if (reserva.Estado is EstadoReservacion.Completada or EstadoReservacion.Cancelada)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail($"No es posible cancelar una reservación en estado '{reserva.Estado}'.", 400);
                }
                if (reserva.Estado == EstadoReservacion.EnCurso)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail("No se puede cancelar una estadía en curso; debe realizar el Check-out.", 400);
                }
                if (reserva.Estado is not (EstadoReservacion.PendientePago or EstadoReservacion.Confirmada))
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail($"No es posible cancelar una reservación en estado '{reserva.Estado}'.", 400);
                }

                reserva.Estado = EstadoReservacion.Cancelada;
                if (!string.IsNullOrWhiteSpace(motivo))
                {
                    reserva.Observaciones = ValidadorNegocio.AnexarObservacionSegura(
                        reserva.Observaciones,
                        $"Cancelación: {motivo.Trim()}",
                        500);
                }

                var updReserva = await _uow.TReservacion.ModificarAsync(reserva);
                if (!updReserva.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail(updReserva.Error, updReserva.StatusCode);
                }

                var syncHab = await SincronizarEstadoHabitacionReservaAsync(reserva.Habitacion, permitirMarcarReservada: false);
                if (!syncHab.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail(syncHab.Error, syncHab.StatusCode);
                }

                await _uow.CompletarTranAsync();
                return await ObtenerPorIdAsync(reserva.Id);
            }
            catch
            {
                await RollbackSeguroAsync();
                return Result<ETReservacion>.Fail("Error interno al cancelar la reservación.", 500);
            }
        }

        public async Task<Result<ETReservacion>> RegistrarCheckInAsync(CheckInRequestDTO request)
        {
            if (request == null)
                return Result<ETReservacion>.Fail("Los datos de Check-in son obligatorios.", 400);

            if (string.IsNullOrWhiteSpace(request.LlavesAsignadas))
                return Result<ETReservacion>.Fail("Debe indicar las llaves o tarjetas asignadas para completar el Check-in.", 400);

            string? errorLongitud =
                ValidadorNegocio.ValidarLongitud(request.LlavesAsignadas, 100, "Llaves asignadas") ??
                ValidadorNegocio.ValidarLongitud(request.Acompanantes, 500, "Acompañantes") ??
                ValidadorNegocio.ValidarLongitud(request.Observaciones, 500, "Observaciones");
            if (errorLongitud != null)
                return Result<ETReservacion>.Fail(errorLongitud, 400);

            await _uow.EmpezarTransaccionAsync(IsolationLevel.Serializable);
            try
            {
                var res = await _uow.TReservacion.ObtenerEntidadAsync(r => r.Id == request.ReservacionId, ["Habitacion"]);
                if (!res.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail(res.Error, res.StatusCode);
                }
                if (res.Data == null)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail("Reservación no encontrada.", 404);
                }

                var reserva = res.Data;
                if (reserva.Estado != EstadoReservacion.Confirmada)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail(
                        $"Solo se permite Check-in para reservaciones 'Confirmada'. Estado actual: '{reserva.Estado}'.", 400);
                }

                DateOnly hoy = _reloj.HoyHotel;
                if (hoy < reserva.FechaInicio || hoy >= reserva.FechaFin)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail(
                        $"Check-in fuera de la ventana de llegada permitida ({reserva.FechaInicio:yyyy-MM-dd} al {reserva.FechaFin:yyyy-MM-dd}).", 400);
                }

                if (!reserva.Habitacion.Activa)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail(
                        $"La habitación {reserva.Habitacion.Numero} está inactiva y no puede recibir huéspedes.", 409);
                }

                if (reserva.Habitacion.EstadoOperativo is not (EstadoHabitacion.Disponible or EstadoHabitacion.Reservada))
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail(
                        $"La habitación {reserva.Habitacion.Numero} se encuentra '{reserva.Habitacion.EstadoOperativo}' y no puede recibir huéspedes.", 409);
                }

                var otrasEnCurso = await _uow.TReservacion.ContarAsync(r =>
                    r.Id != reserva.Id &&
                    r.HabitacionId == reserva.HabitacionId &&
                    r.Estado == EstadoReservacion.EnCurso);

                if (!otrasEnCurso.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail(otrasEnCurso.Error, otrasEnCurso.StatusCode);
                }

                if ((otrasEnCurso.Data ?? 0) > 0)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail(
                        $"La habitación {reserva.Habitacion.Numero} ya tiene otra estadía en curso.", 409);
                }

                reserva.Estado = EstadoReservacion.EnCurso;
                reserva.FechaCheckInReal = _reloj.UtcNow;
                reserva.LlavesAsignadas = request.LlavesAsignadas.Trim();

                if (!string.IsNullOrWhiteSpace(request.Acompanantes))
                    reserva.Acompanantes = request.Acompanantes.Trim();
                if (!string.IsNullOrWhiteSpace(request.Observaciones))
                    reserva.Observaciones = request.Observaciones.Trim();

                if (request.RowVersion is { Length: > 0 })
                    _uow.TReservacion.AplicarRowVersionOriginal(reserva, request.RowVersion);

                var updReserva = await _uow.TReservacion.ModificarAsync(reserva);
                if (!updReserva.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail(updReserva.Error, updReserva.StatusCode);
                }

                reserva.Habitacion.EstadoOperativo = EstadoHabitacion.Ocupada;
                var updHab = await _uow.THabitacion.ModificarAsync(reserva.Habitacion);
                if (!updHab.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETReservacion>.Fail(updHab.Error, updHab.StatusCode);
                }

                await _uow.CompletarTranAsync();
                return await ObtenerPorIdAsync(reserva.Id);
            }
            catch
            {
                await RollbackSeguroAsync();
                return Result<ETReservacion>.Fail("Error interno al registrar el Check-in.", 500);
            }
        }

        public async Task<Result<EstadoCuentaReservacionDTO>> RegistrarCheckOutAsync(CheckOutRequestDTO request)
        {
            if (request == null)
                return Result<EstadoCuentaReservacionDTO>.Fail("Los datos de Check-out son obligatorios.", 400);

            string? errorLongitud =
                ValidadorNegocio.ValidarLongitud(request.Observaciones, 500, "Observaciones") ??
                ValidadorNegocio.ValidarLongitud(request.ReferenciaPagoFinal, 100, "Referencia de pago final");
            if (errorLongitud != null)
                return Result<EstadoCuentaReservacionDTO>.Fail(errorLongitud, 400);

            decimal ajustes = Math.Round(request.AjustesCheckOut, 2);
            if (ajustes < -MaxAjusteCheckOutAbsoluto || ajustes > MaxAjusteCheckOutAbsoluto)
                return Result<EstadoCuentaReservacionDTO>.Fail(
                    $"Los ajustes de check-out deben estar entre {-MaxAjusteCheckOutAbsoluto:N2} y {MaxAjusteCheckOutAbsoluto:N2}.", 400);

            decimal? montoPagoFinal = null;
            string? metodoPagoFinal = null;
            string tipoComprobante = TipoComprobanteConst.Factura;

            if (request.MontoPagoFinal.HasValue)
            {
                decimal montoRedondeado = Math.Round(request.MontoPagoFinal.Value, 2);
                if (montoRedondeado <= 0m)
                    return Result<EstadoCuentaReservacionDTO>.Fail("El monto del pago final debe ser mayor que cero.", 400);

                metodoPagoFinal = NormalizarMetodoPago(request.MetodoPagoFinal);
                if (metodoPagoFinal == null)
                    return Result<EstadoCuentaReservacionDTO>.Fail("Método de pago inválido para el cobro de Check-out.", 400);

                if (metodoPagoFinal != MetodoPagoConst.Efectivo && string.IsNullOrWhiteSpace(request.ReferenciaPagoFinal))
                    return Result<EstadoCuentaReservacionDTO>.Fail(
                        "La referencia de transacción es obligatoria para pagos con tarjeta o transferencia.", 400);

                if (!string.IsNullOrWhiteSpace(request.TipoComprobante))
                {
                    string? tipoNorm = TipoComprobanteConst.Todos.FirstOrDefault(t =>
                        t.Equals(request.TipoComprobante.Trim(), StringComparison.OrdinalIgnoreCase));
                    if (tipoNorm == null)
                        return Result<EstadoCuentaReservacionDTO>.Fail(
                            $"Tipo de comprobante inválido: '{request.TipoComprobante}'.", 400);
                    tipoComprobante = tipoNorm;
                }

                montoPagoFinal = montoRedondeado;
            }

            await _uow.EmpezarTransaccionAsync(IsolationLevel.Serializable);
            try
            {
                var res = await _uow.TReservacion.ObtenerEntidadAsync(r => r.Id == request.ReservacionId, ["Habitacion", "Cliente"]);
                if (!res.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<EstadoCuentaReservacionDTO>.Fail(res.Error, res.StatusCode);
                }
                if (res.Data == null)
                {
                    await RollbackSeguroAsync();
                    return Result<EstadoCuentaReservacionDTO>.Fail("Reservación no encontrada.", 404);
                }

                var reserva = res.Data;
                if (reserva.Estado != EstadoReservacion.EnCurso)
                {
                    await RollbackSeguroAsync();
                    return Result<EstadoCuentaReservacionDTO>.Fail(
                        "No se puede realizar Check-out sin un Check-in previo en estado 'EnCurso'.", 400);
                }

                var pedidosAbiertosRes = await _uow.TPedidoRestaurante.ContarAsync(p =>
                    p.ReservacionId == reserva.Id &&
                    (p.EstadoPedido == EstadoPedidoConst.Recibido ||
                     p.EstadoPedido == EstadoPedidoConst.EnCocina ||
                     p.EstadoPedido == EstadoPedidoConst.EnCamino));

                if (!pedidosAbiertosRes.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<EstadoCuentaReservacionDTO>.Fail(pedidosAbiertosRes.Error, pedidosAbiertosRes.StatusCode);
                }

                if ((pedidosAbiertosRes.Data ?? 0) > 0)
                {
                    await RollbackSeguroAsync();
                    return Result<EstadoCuentaReservacionDTO>.Fail(
                        $"No se puede realizar el Check-out: existen {pedidosAbiertosRes.Data} pedido(s) de restaurante abiertos que deben entregarse o cancelarse antes de cerrar la cuenta.",
                        409);
                }

                var restRes = await ObtenerTotalRestauranteAsync(reserva.Id);
                if (!restRes.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<EstadoCuentaReservacionDTO>.Fail(restRes.Error, restRes.StatusCode);
                }

                var pagosRes = await ObtenerTotalPagadoAsync(reserva.Id);
                if (!pagosRes.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<EstadoCuentaReservacionDTO>.Fail(pagosRes.Error, pagosRes.StatusCode);
                }

                decimal totalRestaurante = restRes.Data;
                decimal pagadoActual = pagosRes.Data;

                decimal totalGeneral = Math.Round(reserva.CostoTotal + totalRestaurante + ajustes, 2);
                if (totalGeneral < 0m)
                {
                    await RollbackSeguroAsync();
                    return Result<EstadoCuentaReservacionDTO>.Fail(
                        "El total general tras los ajustes de check-out no puede ser negativo.", 400);
                }

                decimal saldoPendiente = Math.Round(totalGeneral - pagadoActual, 2);

                if (montoPagoFinal.HasValue)
                {
                    if (montoPagoFinal.Value > saldoPendiente)
                    {
                        await RollbackSeguroAsync();
                        return Result<EstadoCuentaReservacionDTO>.Fail(
                            $"El pago final ({montoPagoFinal.Value:C2}) excede el saldo pendiente ({saldoPendiente:C2}).", 400);
                    }

                    saldoPendiente = Math.Round(saldoPendiente - montoPagoFinal.Value, 2);
                }

                if (saldoPendiente > 0m)
                {
                    await RollbackSeguroAsync();
                    return Result<EstadoCuentaReservacionDTO>.Fail(
                        $"Saldo pendiente sin liquidar: {saldoPendiente:C2}. Registre el pago restante exacto para completar el Check-out.", 400);
                }

                if (saldoPendiente < 0m)
                {
                    await RollbackSeguroAsync();
                    return Result<EstadoCuentaReservacionDTO>.Fail(
                        $"El ajuste genera un saldo negativo ({saldoPendiente:C2}) respecto a lo ya pagado.", 400);
                }

                DateTime ahoraUtc = _reloj.UtcNow;

                reserva.AjustesCheckOut = ajustes;
                reserva.FechaCheckOutReal = ahoraUtc;
                reserva.Estado = EstadoReservacion.Completada;
                if (!string.IsNullOrWhiteSpace(request.Observaciones))
                {
                    reserva.Observaciones = ValidadorNegocio.AnexarObservacionSegura(
                        reserva.Observaciones,
                        $"Check-out: {request.Observaciones.Trim()}",
                        500);
                }

                if (request.RowVersion is { Length: > 0 })
                    _uow.TReservacion.AplicarRowVersionOriginal(reserva, request.RowVersion);

                var updReserva = await _uow.TReservacion.ModificarAsync(reserva);
                if (!updReserva.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<EstadoCuentaReservacionDTO>.Fail(updReserva.Error, updReserva.StatusCode);
                }

                if (montoPagoFinal.HasValue)
                {
                    var numeroCompRes = await GenerarNumeroComprobanteUnicoAsync(
                        reserva.Id,
                        tipoComprobante,
                        "FIN");
                    if (!numeroCompRes.Success)
                    {
                        await RollbackSeguroAsync();
                        return Result<EstadoCuentaReservacionDTO>.Fail(numeroCompRes.Error, numeroCompRes.StatusCode);
                    }

                    var pagoFinal = new Pago
                    {
                        ReservacionId = reserva.Id,
                        Monto = montoPagoFinal.Value,
                        MetodoPago = metodoPagoFinal!,
                        FechaPago = ahoraUtc,
                        ReferenciaTransaccion = string.IsNullOrWhiteSpace(request.ReferenciaPagoFinal)
                            ? null
                            : request.ReferenciaPagoFinal.Trim(),
                        TipoComprobante = tipoComprobante,
                        NumeroComprobante = numeroCompRes.Data!,
                        Notas = "Liquidación final Check-out"
                    };

                    var insPago = await _uow.TPago.InsertarAsync(pagoFinal);
                    if (!insPago.Success)
                    {
                        await RollbackSeguroAsync();
                        return Result<EstadoCuentaReservacionDTO>.Fail(insPago.Error, insPago.StatusCode);
                    }
                }

                reserva.Habitacion.EstadoOperativo = EstadoHabitacion.EnLimpieza;
                var updHab = await _uow.THabitacion.ModificarAsync(reserva.Habitacion);
                if (!updHab.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<EstadoCuentaReservacionDTO>.Fail(updHab.Error, updHab.StatusCode);
                }

                var estadiasCompletadas = await _uow.TReservacion.ContarAsync(r =>
                    r.ClienteId == reserva.ClienteId && r.Estado == EstadoReservacion.Completada);
                if (!estadiasCompletadas.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<EstadoCuentaReservacionDTO>.Fail(estadiasCompletadas.Error, estadiasCompletadas.StatusCode);
                }

                if ((estadiasCompletadas.Data ?? 0) >= 3 && !reserva.Cliente.EsClienteFrecuente)
                {
                    reserva.Cliente.EsClienteFrecuente = true;
                    var updCliente = await _uow.TCliente.ModificarAsync(reserva.Cliente);
                    if (!updCliente.Success)
                    {
                        await RollbackSeguroAsync();
                        return Result<EstadoCuentaReservacionDTO>.Fail(updCliente.Error, updCliente.StatusCode);
                    }
                }

                await _uow.CompletarTranAsync();
                return await ObtenerEstadoCuentaAsync(reserva.Id);
            }
            catch
            {
                await RollbackSeguroAsync();
                return Result<EstadoCuentaReservacionDTO>.Fail("Error interno al registrar el Check-out.", 500);
            }
        }

        public async Task<Result<EstadoCuentaReservacionDTO>> ObtenerEstadoCuentaAsync(int reservacionId)
        {
            var res = await ObtenerPorIdAsync(reservacionId);
            if (!res.Success || res.Data == null)
                return Result<EstadoCuentaReservacionDTO>.Fail(res.Error, res.StatusCode);

            var r = res.Data;

            var pagosRes = await _uow.TPago.EjecutarConsultaAsync(q =>
                q.Where(p => p.ReservacionId == reservacionId)
                 .OrderBy(p => p.FechaPago)
                 .ThenBy(p => p.Id));

            if (!pagosRes.Success)
                return Result<EstadoCuentaReservacionDTO>.Fail(pagosRes.Error, pagosRes.StatusCode);

            var pedidosRes = await _uow.TPedidoRestaurante.EjecutarConsultaAsync(q =>
                q.Where(p => p.ReservacionId == reservacionId)
                 .OrderByDescending(p => p.FechaPedido)
                 .Select(p => new ETPedidoRestaurante
                 {
                     Id = p.Id,
                     ReservacionId = p.ReservacionId,
                     CodigoReservacion = r.Codigo,
                     HabitacionNumero = r.HabitacionNumero,
                     ClienteNombre = r.ClienteNombreCompleto,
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
                 }));

            if (!pedidosRes.Success)
                return Result<EstadoCuentaReservacionDTO>.Fail(pedidosRes.Error, pedidosRes.StatusCode);

            var pagosLista = pagosRes.Data!;
            decimal totalRest = Math.Round(r.TotalConsumosRestaurante, 2);
            decimal totalPagado = Math.Round(r.TotalPagado, 2);
            decimal totalGeneral = Math.Round(r.CostoTotal + totalRest + r.AjustesCheckOut, 2);

            string? numeroFacturaFinal = pagosLista
                .Where(p => p.TipoComprobante == TipoComprobanteConst.Factura && !string.IsNullOrWhiteSpace(p.NumeroComprobante))
                .LastOrDefault()?.NumeroComprobante;

            if (string.IsNullOrWhiteSpace(numeroFacturaFinal) && r.Estado == EstadoReservacion.Completada)
                numeroFacturaFinal = $"FAC-{r.Id:D4}-FINAL";

            return Result<EstadoCuentaReservacionDTO>.Ok(new EstadoCuentaReservacionDTO
            {
                ReservacionId = r.Id,
                Codigo = r.Codigo,
                ClienteNombre = r.ClienteNombreCompleto ?? string.Empty,
                HabitacionNumero = r.HabitacionNumero ?? string.Empty,
                Estado = r.Estado,
                CostoHospedaje = r.CostoTotal,
                TotalRestaurante = totalRest,
                AjustesCheckOut = r.AjustesCheckOut,
                TotalGeneral = totalGeneral,
                TotalPagado = totalPagado,
                SaldoPendiente = Math.Round(totalGeneral - totalPagado, 2),
                NumeroFacturaFinal = numeroFacturaFinal,
                Pagos = _mapper.Map<List<ETPago>>(pagosLista),
                Pedidos = pedidosRes.Data!
            });
        }

        public async Task<Result<IEnumerable<MatrizOcupacionHabitacionDTO>>> ObtenerMatrizOcupacionAsync(
            DateOnly fechaInicio,
            DateOnly fechaFin,
            bool anonimizarHuespedes = false)
        {
            if (fechaInicio > fechaFin)
                return Result<IEnumerable<MatrizOcupacionHabitacionDTO>>.Fail(
                    "La fecha de inicio debe ser menor o igual a la fecha fin.", 400);

            int diasRango = (fechaFin.DayNumber - fechaInicio.DayNumber) + 1;
            if (diasRango > MaxDiasMatriz)
                return Result<IEnumerable<MatrizOcupacionHabitacionDTO>>.Fail(
                    $"El rango de la matriz no debe superar los {MaxDiasMatriz} días.", 400);

            var habsRes = await _uow.THabitacion.EjecutarConsultaAsync(q =>
                q.Where(h => h.Activa)
                 .OrderBy(h => h.Piso).ThenBy(h => h.Numero)
                 .Select(h => new
                 {
                     h.Id,
                     h.Numero,
                     h.Piso,
                     Tipo = h.TipoHabitacion.Nombre,
                     h.EstadoOperativo
                 }));

            if (!habsRes.Success)
                return Result<IEnumerable<MatrizOcupacionHabitacionDTO>>.Fail(habsRes.Error, habsRes.StatusCode);

            DateOnly finExclusivo = fechaFin.AddDays(1);
            var reservasRes = await _uow.TReservacion.EjecutarConsultaAsync(q =>
                q.Where(r =>
                    r.Estado != EstadoReservacion.Cancelada &&
                    r.FechaInicio < finExclusivo &&
                    r.FechaFin > fechaInicio)
                 .Select(r => new
                 {
                     r.HabitacionId,
                     r.FechaInicio,
                     r.FechaFin,
                     r.Estado,
                     r.Codigo,
                     Cliente = r.Cliente.Nombres + " " + r.Cliente.Apellidos
                 }));

            if (!reservasRes.Success)
                return Result<IEnumerable<MatrizOcupacionHabitacionDTO>>.Fail(reservasRes.Error, reservasRes.StatusCode);

            DateOnly hoy = _reloj.HoyHotel;
            var reservas = reservasRes.Data!;
            var matriz = new List<MatrizOcupacionHabitacionDTO>();

            foreach (var h in habsRes.Data!)
            {
                var fila = new MatrizOcupacionHabitacionDTO
                {
                    HabitacionId = h.Id,
                    Numero = h.Numero,
                    Piso = h.Piso,
                    TipoHabitacion = h.Tipo,
                    EstadoOperativoActual = h.EstadoOperativo
                };

                for (var d = fechaInicio; d <= fechaFin; d = d.AddDays(1))
                {
                    var match = reservas
                        .Where(r => r.HabitacionId == h.Id && r.FechaInicio <= d && r.FechaFin > d)
                        .OrderByDescending(r =>
                            r.Estado is EstadoReservacion.EnCurso or EstadoReservacion.Completada ? 2 :
                            r.Estado == EstadoReservacion.Confirmada ? 1 : 0)
                        .FirstOrDefault();

                    string estadoDia;
                    if (match != null && match.Estado is EstadoReservacion.EnCurso or EstadoReservacion.Completada)
                        estadoDia = EstadoHabitacion.Ocupada;
                    else if (h.EstadoOperativo is EstadoHabitacion.EnMantenimiento or EstadoHabitacion.Bloqueada)
                        estadoDia = h.EstadoOperativo;
                    else if (match != null)
                        estadoDia = EstadoHabitacion.Reservada;
                    else if (d == hoy && h.EstadoOperativo == EstadoHabitacion.EnLimpieza)
                        estadoDia = EstadoHabitacion.EnLimpieza;
                    else
                        estadoDia = EstadoHabitacion.Disponible;

                    fila.Dias.Add(new MatrizOcupacionDiaDTO
                    {
                        Fecha = d,
                        Estado = estadoDia,
                        CodigoReservacion = anonimizarHuespedes ? null : match?.Codigo,
                        HuespedNombre = anonimizarHuespedes ? null : match?.Cliente
                    });
                }

                matriz.Add(fila);
            }

            return Result<IEnumerable<MatrizOcupacionHabitacionDTO>>.Ok(matriz);
        }

        private string? ValidarRangoYHorizonte(DateOnly fechaInicio, DateOnly fechaFin, bool exigirNoPasado)
        {
            RangoFechas rango;
            try
            {
                rango = new RangoFechas(fechaInicio, fechaFin);
            }
            catch (ArgumentException ex)
            {
                return ex.Message;
            }

            if (rango.Noches > MaxNochesReserva)
                return $"La estadía no puede superar las {MaxNochesReserva} noches.";

            DateOnly hoy = _reloj.HoyHotel;
            if (exigirNoPasado && fechaInicio < hoy)
                return "No se permiten reservaciones con fecha de entrada anterior a hoy.";

            if (fechaInicio > hoy.AddYears(MaxAniosAnticipacion))
                return $"La fecha de entrada no puede superar los {MaxAniosAnticipacion} años desde la fecha actual.";

            return null;
        }

        private static string? NormalizarMetodoPago(string? metodo)
        {
            if (string.IsNullOrWhiteSpace(metodo))
                return null;

            return MetodoPagoConst.Todos.FirstOrDefault(m =>
                m.Equals(metodo.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        private async Task<Result<decimal>> ObtenerTotalPagadoAsync(int reservacionId)
        {
            var res = await _uow.TPago.EjecutarPrimeroAsync(q =>
                q.Where(p => p.ReservacionId == reservacionId)
                 .GroupBy(_ => 1)
                 .Select(g => (decimal?)g.Sum(p => p.Monto)));

            if (!res.Success)
                return Result<decimal>.Fail(res.Error, res.StatusCode);

            return Result<decimal>.Ok(Math.Round(res.Data ?? 0m, 2));
        }

        private async Task<Result<decimal>> ObtenerTotalRestauranteAsync(int reservacionId)
        {
            var res = await _uow.TPedidoRestaurante.EjecutarPrimeroAsync(q =>
                q.Where(p => p.ReservacionId == reservacionId && p.EstadoPedido != EstadoPedidoConst.Cancelado)
                 .GroupBy(_ => 1)
                 .Select(g => (decimal?)g.Sum(p => p.Total)));

            if (!res.Success)
                return Result<decimal>.Fail(res.Error, res.StatusCode);

            return Result<decimal>.Ok(Math.Round(res.Data ?? 0m, 2));
        }

        private async Task<Result<bool>> SincronizarEstadoHabitacionReservaAsync(
            Habitacione habitacion,
            bool permitirMarcarReservada)
        {
            if (habitacion.EstadoOperativo is not (EstadoHabitacion.Disponible or EstadoHabitacion.Reservada))
                return Result<bool>.Ok(true);

            DateOnly hoy = _reloj.HoyHotel;
            var confirmadasHoyRes = await _uow.TReservacion.ContarAsync(r =>
                r.HabitacionId == habitacion.Id &&
                r.Estado == EstadoReservacion.Confirmada &&
                r.FechaInicio <= hoy &&
                r.FechaFin > hoy);

            if (!confirmadasHoyRes.Success)
                return Result<bool>.Fail(confirmadasHoyRes.Error, confirmadasHoyRes.StatusCode);

            bool tieneConfirmadaHoy = (confirmadasHoyRes.Data ?? 0) > 0;

            if (permitirMarcarReservada && tieneConfirmadaHoy && habitacion.EstadoOperativo == EstadoHabitacion.Disponible)
            {
                habitacion.EstadoOperativo = EstadoHabitacion.Reservada;
                var updRes = await _uow.THabitacion.ModificarAsync(habitacion);
                if (!updRes.Success)
                    return Result<bool>.Fail(updRes.Error, updRes.StatusCode);
            }
            else if (!tieneConfirmadaHoy && habitacion.EstadoOperativo == EstadoHabitacion.Reservada)
            {
                habitacion.EstadoOperativo = EstadoHabitacion.Disponible;
                var updRes = await _uow.THabitacion.ModificarAsync(habitacion);
                if (!updRes.Success)
                    return Result<bool>.Fail(updRes.Error, updRes.StatusCode);
            }

            return Result<bool>.Ok(true);
        }

        private async Task<Result<string>> GenerarCodigoUnicoAsync()
        {
            int anio = _reloj.HoyHotel.Year;
            var totalRes = await _uow.TReservacion.ContarAsync(_ => true);
            if (!totalRes.Success)
                return Result<string>.Fail(totalRes.Error, totalRes.StatusCode);

            int seq = (totalRes.Data ?? 0) + 1;

            for (int intento = 0; intento < 25; intento++)
            {
                string candidato = $"RES-{anio}-{(seq + intento):D4}";
                var existe = await _uow.TReservacion.ContarAsync(r => r.Codigo == candidato);
                if (!existe.Success)
                    return Result<string>.Fail(existe.Error, existe.StatusCode);

                if ((existe.Data ?? 0) == 0)
                    return Result<string>.Ok(candidato);
            }

            return Result<string>.Ok($"RES-{anio}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}");
        }

        private async Task<Result<string>> GenerarNumeroComprobanteUnicoAsync(
            int reservacionId,
            string tipoComprobante,
            string sufijoBase)
        {
            string prefijo = tipoComprobante == TipoComprobanteConst.Factura ? "FAC" : "REC";
            string baseNumero = $"{prefijo}-{reservacionId:D4}-{sufijoBase}";

            var existeBase = await _uow.TPago.ContarAsync(p => p.NumeroComprobante == baseNumero);
            if (!existeBase.Success)
                return Result<string>.Fail(existeBase.Error, existeBase.StatusCode);

            if ((existeBase.Data ?? 0) == 0)
                return Result<string>.Ok(baseNumero);

            for (int intento = 2; intento <= 25; intento++)
            {
                string candidato = $"{baseNumero}-{intento}";
                var existe = await _uow.TPago.ContarAsync(p => p.NumeroComprobante == candidato);
                if (!existe.Success)
                    return Result<string>.Fail(existe.Error, existe.StatusCode);

                if ((existe.Data ?? 0) == 0)
                    return Result<string>.Ok(candidato);
            }

            return Result<string>.Ok($"{baseNumero}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}");
        }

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
