using System.Data;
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
    public class PagoLN : IPagoLN
    {
        private const decimal MontoMaximoPago = 50_000_000m;
        private const string MensajeEfectivoSoloRecepcion =
            "Los pagos en efectivo solo pueden ser registrados presencialmente en recepción.";

        private readonly IUnidadTrabajoEF _uow;
        private readonly IMapper _mapper;
        private readonly IRelojHotel _reloj;

        public PagoLN(IUnidadTrabajoEF uow, IMapper mapper, IRelojHotel reloj)
        {
            _uow = uow ?? throw new ArgumentNullException(nameof(uow));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _reloj = reloj ?? throw new ArgumentNullException(nameof(reloj));
        }

        public async Task<Result<IEnumerable<ETPago>>> ListarPorReservacionAsync(int reservacionId)
        {
            var res = await _uow.TPago.EjecutarConsultaAsync(q =>
                q.Where(p => p.ReservacionId == reservacionId)
                 .OrderByDescending(p => p.FechaPago)
                 .ThenByDescending(p => p.Id)
                 .Select(p => new ETPago
                 {
                     Id = p.Id,
                     ReservacionId = p.ReservacionId,
                     CodigoReservacion = p.Reservacion.Codigo,
                     Monto = p.Monto,
                     MetodoPago = p.MetodoPago,
                     FechaPago = p.FechaPago,
                     ReferenciaTransaccion = p.ReferenciaTransaccion,
                     TipoComprobante = p.TipoComprobante,
                     NumeroComprobante = p.NumeroComprobante,
                     Notas = p.Notas
                 }));

            if (!res.Success)
                return Result<IEnumerable<ETPago>>.Fail(res.Error, res.StatusCode);

            return Result<IEnumerable<ETPago>>.Ok(res.Data!);
        }

        public async Task<Result<ETPago>> RegistrarPagoAsync(ETPago dto, bool permitirEfectivo = true)
        {
            if (dto == null)
                return Result<ETPago>.Fail("Los datos del pago son obligatorios.", 400);

            if (dto.ReservacionId <= 0)
                return Result<ETPago>.Fail("Debe indicar una reservación válida.", 400);

            decimal monto = Math.Round(dto.Monto, 2);
            if (monto <= 0m)
                return Result<ETPago>.Fail("El monto del pago debe ser mayor que cero.", 400);

            if (monto > MontoMaximoPago)
                return Result<ETPago>.Fail($"El monto del pago no puede exceder {MontoMaximoPago:N2}.", 400);

            string? metodoPago = NormalizarMetodoPago(dto.MetodoPago);
            if (metodoPago == null)
                return Result<ETPago>.Fail($"Método de pago inválido: '{dto.MetodoPago}'.", 400);

            if (!permitirEfectivo && metodoPago == MetodoPagoConst.Efectivo)
                return Result<ETPago>.Fail(MensajeEfectivoSoloRecepcion, 403);

            string? errRef = ValidadorNegocio.ValidarLongitud(dto.ReferenciaTransaccion, 100, "ReferenciaTransaccion");
            if (errRef != null)
                return Result<ETPago>.Fail(errRef, 400);

            if (metodoPago != MetodoPagoConst.Efectivo && string.IsNullOrWhiteSpace(dto.ReferenciaTransaccion))
                return Result<ETPago>.Fail(
                    $"La referencia de transacción es obligatoria para pagos con '{metodoPago}'.", 400);

            string? tipoComp = string.IsNullOrWhiteSpace(dto.TipoComprobante)
                ? TipoComprobanteConst.Recibo
                : NormalizarTipoComprobante(dto.TipoComprobante);
            if (tipoComp == null)
                return Result<ETPago>.Fail("Tipo de comprobante inválido (Recibo o Factura).", 400);

            string? errComp = ValidadorNegocio.ValidarLongitud(dto.NumeroComprobante, 40, "NumeroComprobante");
            if (errComp != null)
                return Result<ETPago>.Fail(errComp, 400);

            string? errNotas = ValidadorNegocio.ValidarLongitud(dto.Notas, 250, "Notas");
            if (errNotas != null)
                return Result<ETPago>.Fail(errNotas, 400);

            string? referenciaLimpia = string.IsNullOrWhiteSpace(dto.ReferenciaTransaccion)
                ? null
                : dto.ReferenciaTransaccion.Trim();
            string? numeroComprobanteSolicitado = string.IsNullOrWhiteSpace(dto.NumeroComprobante)
                ? null
                : dto.NumeroComprobante.Trim();
            string? notasLimpias = string.IsNullOrWhiteSpace(dto.Notas)
                ? null
                : dto.Notas.Trim();

            await _uow.EmpezarTransaccionAsync(IsolationLevel.Serializable);
            try
            {
                var resReserva = await _uow.TReservacion.ObtenerEntidadAsync(r => r.Id == dto.ReservacionId, ["Habitacion"]);
                if (!resReserva.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETPago>.Fail(resReserva.Error, resReserva.StatusCode);
                }

                if (resReserva.Data == null)
                {
                    await RollbackSeguroAsync();
                    return Result<ETPago>.Fail("Reservación no encontrada.", 404);
                }

                var reserva = resReserva.Data;
                if (reserva.Estado == EstadoReservacion.Cancelada)
                {
                    await RollbackSeguroAsync();
                    return Result<ETPago>.Fail("No se pueden registrar pagos sobre una reservación cancelada.", 400);
                }

                if (reserva.Estado == EstadoReservacion.Completada)
                {
                    await RollbackSeguroAsync();
                    return Result<ETPago>.Fail("No se pueden registrar pagos sobre una reservación completada.", 400);
                }

                var totalRestRes = await ObtenerTotalRestauranteAsync(reserva.Id);
                if (!totalRestRes.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETPago>.Fail(totalRestRes.Error, totalRestRes.StatusCode);
                }

                var pagadoPrevioRes = await ObtenerTotalPagadoAsync(reserva.Id);
                if (!pagadoPrevioRes.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETPago>.Fail(pagadoPrevioRes.Error, pagadoPrevioRes.StatusCode);
                }

                decimal totalRestaurante = totalRestRes.Data;
                decimal pagadoPrevio = pagadoPrevioRes.Data;
                decimal totalGeneral = Math.Round(reserva.CostoTotal + totalRestaurante + reserva.AjustesCheckOut, 2);
                decimal saldoPendiente = Math.Round(totalGeneral - pagadoPrevio, 2);

                if (saldoPendiente <= 0m)
                {
                    await RollbackSeguroAsync();
                    return Result<ETPago>.Fail("La reservación ya se encuentra saldada por completo.", 400);
                }

                if (monto > saldoPendiente)
                {
                    await RollbackSeguroAsync();
                    return Result<ETPago>.Fail(
                        $"El monto ({monto:C2}) excede el saldo pendiente de la reservación ({saldoPendiente:C2}).", 400);
                }

                string numeroComprobanteFinal;
                if (numeroComprobanteSolicitado != null)
                {
                    string compLower = numeroComprobanteSolicitado.ToLowerInvariant();
                    var dupComp = await _uow.TPago.ContarAsync(p =>
                        p.NumeroComprobante != null && p.NumeroComprobante.ToLower() == compLower);
                    if (!dupComp.Success)
                    {
                        await RollbackSeguroAsync();
                        return Result<ETPago>.Fail(dupComp.Error, dupComp.StatusCode);
                    }

                    if ((dupComp.Data ?? 0) > 0)
                    {
                        await RollbackSeguroAsync();
                        return Result<ETPago>.Fail(
                            $"Ya existe un pago registrado con el comprobante '{numeroComprobanteSolicitado}'.", 409);
                    }

                    numeroComprobanteFinal = numeroComprobanteSolicitado;
                }
                else
                {
                    var genComp = await GenerarNumeroComprobanteUnicoAsync(reserva.Id, tipoComp);
                    if (!genComp.Success)
                    {
                        await RollbackSeguroAsync();
                        return Result<ETPago>.Fail(genComp.Error, genComp.StatusCode);
                    }

                    numeroComprobanteFinal = genComp.Data!;
                }

                decimal nuevoTotalPagado = Math.Round(pagadoPrevio + monto, 2);
                bool debeAutoConfirmar = reserva.Estado == EstadoReservacion.PendientePago &&
                                         nuevoTotalPagado >= reserva.MontoAnticipoRequerido;
                DateOnly hoy = _reloj.HoyHotel;

                if (debeAutoConfirmar)
                {
                    if (!reserva.Habitacion.Activa ||
                        reserva.Habitacion.EstadoOperativo is EstadoHabitacion.EnMantenimiento or EstadoHabitacion.Bloqueada)
                    {
                        await RollbackSeguroAsync();
                        return Result<ETPago>.Fail(
                            $"No se puede confirmar la reservación porque la habitación {reserva.Habitacion.Numero} no está operativa (estado: {reserva.Habitacion.EstadoOperativo}).",
                            409);
                    }

                    if (reserva.FechaFin <= hoy)
                    {
                        await RollbackSeguroAsync();
                        return Result<ETPago>.Fail(
                            "No se puede confirmar una reservación cuya fecha de salida ya venció.", 400);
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
                        return Result<ETPago>.Fail(colisiones.Error, colisiones.StatusCode);
                    }

                    if ((colisiones.Data ?? 0) > 0)
                    {
                        await RollbackSeguroAsync();
                        return Result<ETPago>.Fail(
                            "La habitación ya fue confirmada para otra reserva en las mismas fechas.", 409);
                    }
                }

                var pago = new Pago
                {
                    ReservacionId = reserva.Id,
                    Monto = monto,
                    MetodoPago = metodoPago,
                    FechaPago = _reloj.UtcNow,
                    ReferenciaTransaccion = referenciaLimpia,
                    TipoComprobante = tipoComp,
                    NumeroComprobante = numeroComprobanteFinal,
                    Notas = notasLimpias
                };

                var insPago = await _uow.TPago.InsertarAsync(pago);
                if (!insPago.Success)
                {
                    await RollbackSeguroAsync();
                    return Result<ETPago>.Fail(insPago.Error, insPago.StatusCode);
                }

                if (debeAutoConfirmar)
                {
                    reserva.Estado = EstadoReservacion.Confirmada;
                    var updReserva = await _uow.TReservacion.ModificarAsync(reserva);
                    if (!updReserva.Success)
                    {
                        await RollbackSeguroAsync();
                        return Result<ETPago>.Fail(updReserva.Error, updReserva.StatusCode);
                    }

                    if (reserva.FechaInicio <= hoy &&
                        reserva.Habitacion.EstadoOperativo == EstadoHabitacion.Disponible)
                    {
                        reserva.Habitacion.EstadoOperativo = EstadoHabitacion.Reservada;
                        var updHab = await _uow.THabitacion.ModificarAsync(reserva.Habitacion);
                        if (!updHab.Success)
                        {
                            await RollbackSeguroAsync();
                            return Result<ETPago>.Fail(updHab.Error, updHab.StatusCode);
                        }
                    }
                }

                await _uow.CompletarTranAsync();

                var dtoSalida = _mapper.Map<ETPago>(pago);
                dtoSalida.CodigoReservacion = reserva.Codigo;
                return Result<ETPago>.Ok(dtoSalida, 201);
            }
            catch
            {
                await RollbackSeguroAsync();
                return Result<ETPago>.Fail("Error interno al registrar el pago.", 500);
            }
        }

        public async Task<Result<ComprobantePagoDTO>> ObtenerComprobanteAsync(int pagoId)
        {
            var baseRes = await _uow.TPago.EjecutarPrimeroAsync(q =>
                q.Where(p => p.Id == pagoId)
                 .Select(p => new ComprobantePagoDTO
                 {
                     Pago = new ETPago
                     {
                         Id = p.Id,
                         ReservacionId = p.ReservacionId,
                         CodigoReservacion = p.Reservacion.Codigo,
                         Monto = p.Monto,
                         MetodoPago = p.MetodoPago,
                         FechaPago = p.FechaPago,
                         ReferenciaTransaccion = p.ReferenciaTransaccion,
                         TipoComprobante = p.TipoComprobante,
                         NumeroComprobante = p.NumeroComprobante,
                         Notas = p.Notas
                     },
                     ReservacionId = p.ReservacionId,
                     CodigoReservacion = p.Reservacion.Codigo,
                     ClienteNombre = p.Reservacion.Cliente.Nombres + " " + p.Reservacion.Cliente.Apellidos,
                     ClienteDocumento = p.Reservacion.Cliente.TipoDocumento + ": " + p.Reservacion.Cliente.NumeroDocumento,
                     HabitacionNumero = p.Reservacion.Habitacion.Numero,
                     CostoHospedaje = p.Reservacion.CostoTotal,
                     AjustesCheckOut = p.Reservacion.AjustesCheckOut
                 }));

            if (!baseRes.Success)
                return Result<ComprobantePagoDTO>.Fail(baseRes.Error, baseRes.StatusCode);

            if (baseRes.Data == null)
                return Result<ComprobantePagoDTO>.Fail("Pago no encontrado.", 404);

            var comprobante = baseRes.Data;

            var totalRestRes = await ObtenerTotalRestauranteAsync(comprobante.ReservacionId);
            if (!totalRestRes.Success)
                return Result<ComprobantePagoDTO>.Fail(totalRestRes.Error, totalRestRes.StatusCode);

            var totalPagadoRes = await ObtenerTotalPagadoAsync(comprobante.ReservacionId);
            if (!totalPagadoRes.Success)
                return Result<ComprobantePagoDTO>.Fail(totalPagadoRes.Error, totalPagadoRes.StatusCode);

            var consumosRes = await _uow.TPedidoRestaurante.EjecutarConsultaAsync(q =>
                q.Where(p => p.ReservacionId == comprobante.ReservacionId &&
                             p.EstadoPedido != EstadoPedidoConst.Cancelado)
                 .OrderBy(p => p.FechaPedido)
                 .ThenBy(p => p.Id)
                 .Select(p => new ETPedidoRestaurante
                 {
                     Id = p.Id,
                     ReservacionId = p.ReservacionId,
                     CodigoReservacion = comprobante.CodigoReservacion,
                     HabitacionNumero = comprobante.HabitacionNumero,
                     ClienteNombre = comprobante.ClienteNombre,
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

            if (!consumosRes.Success)
                return Result<ComprobantePagoDTO>.Fail(consumosRes.Error, consumosRes.StatusCode);

            comprobante.CostoHospedaje = Math.Round(comprobante.CostoHospedaje, 2);
            comprobante.TotalRestaurante = totalRestRes.Data;
            comprobante.AjustesCheckOut = Math.Round(comprobante.AjustesCheckOut, 2);
            comprobante.TotalGeneral = Math.Round(
                comprobante.CostoHospedaje + comprobante.TotalRestaurante + comprobante.AjustesCheckOut, 2);
            comprobante.TotalPagadoAcumulado = totalPagadoRes.Data;
            comprobante.SaldoRestante = Math.Round(comprobante.TotalGeneral - comprobante.TotalPagadoAcumulado, 2);
            comprobante.ConsumosRestaurante = consumosRes.Data ?? new List<ETPedidoRestaurante>();

            return Result<ComprobantePagoDTO>.Ok(comprobante);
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

        private async Task<Result<string>> GenerarNumeroComprobanteUnicoAsync(int reservacionId, string tipoComprobante)
        {
            var conteoRes = await _uow.TPago.ContarAsync(p => p.ReservacionId == reservacionId);
            if (!conteoRes.Success)
                return Result<string>.Fail(conteoRes.Error, conteoRes.StatusCode);

            string prefijo = tipoComprobante == TipoComprobanteConst.Factura ? "FAC" : "REC";
            int secuenciaBase = (conteoRes.Data ?? 0) + 1;

            for (int intento = 0; intento < 25; intento++)
            {
                string candidato = $"{prefijo}-{reservacionId:D4}-{secuenciaBase + intento}";
                string candidatoLower = candidato.ToLowerInvariant();

                var existe = await _uow.TPago.ContarAsync(p =>
                    p.NumeroComprobante != null && p.NumeroComprobante.ToLower() == candidatoLower);
                if (!existe.Success)
                    return Result<string>.Fail(existe.Error, existe.StatusCode);

                if ((existe.Data ?? 0) == 0)
                    return Result<string>.Ok(candidato);
            }

            string fallback = $"{prefijo}-{reservacionId:D4}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";
            return Result<string>.Ok(fallback);
        }

        private static string? NormalizarMetodoPago(string? metodo)
        {
            if (string.IsNullOrWhiteSpace(metodo))
                return null;

            return MetodoPagoConst.Todos.FirstOrDefault(m =>
                m.Equals(metodo.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        private static string? NormalizarTipoComprobante(string? tipo)
        {
            if (string.IsNullOrWhiteSpace(tipo))
                return null;

            return TipoComprobanteConst.Todos.FirstOrDefault(t =>
                t.Equals(tipo.Trim(), StringComparison.OrdinalIgnoreCase));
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
