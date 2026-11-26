using System.Globalization;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Dominio.Enums;
using Hotel.Dominio.InterfazAD;
using Hotel.Dominio.InterfazLN;
using Hotel.Dominio.ReglasNegocio;
using Hotel.Utilitario;

namespace Hotel.LogicaNegocio.Implementaciones
{
    public class ReporteLN : IReporteLN
    {
        private const int MaxDiasPeriodoOcupacion = 366;
        private const int MaxEventosContexto = 25;
        private const int MinAnioReporte = 2000;
        private const int MaxAnioReporte = 2100;

        private readonly IUnidadTrabajoEF _uow;
        private readonly IRelojHotel _reloj;

        public ReporteLN(IUnidadTrabajoEF uow, IRelojHotel reloj)
        {
            _uow = uow;
            _reloj = reloj;
        }

        public async Task<Result<DashboardKpiDTO>> ObtenerDashboardKpisAsync()
        {
            DateOnly hoy = _reloj.HoyHotel;
            DateOnly primerDiaMes = new(hoy.Year, hoy.Month, 1);
            DateOnly ultimoDiaMes = new(hoy.Year, hoy.Month, DateTime.DaysInMonth(hoy.Year, hoy.Month));
            var (inicioMesUtc, finMesExclusivoUtc) = _reloj.RangoLocalAUtc(primerDiaMes, ultimoDiaMes);

            var habsRes = await _uow.THabitacion.EjecutarConsultaAsync(q =>
                q.GroupBy(h => new { h.Activa, h.EstadoOperativo })
                 .Select(g => new
                 {
                     g.Key.Activa,
                     Estado = g.Key.EstadoOperativo,
                     Cantidad = g.Count()
                 }));

            if (!habsRes.Success)
                return Result<DashboardKpiDTO>.Fail(habsRes.Error, habsRes.StatusCode);

            var filasHabitaciones = habsRes.Data!;
            int inactivas = filasHabitaciones.Where(x => !x.Activa).Sum(x => x.Cantidad);
            var conteosActivas = filasHabitaciones
                .Where(x => x.Activa)
                .ToDictionary(x => x.Estado, x => x.Cantidad);

            int totalActivas = conteosActivas.Values.Sum();
            int disponibles = conteosActivas.GetValueOrDefault(EstadoHabitacion.Disponible);
            int ocupadas = conteosActivas.GetValueOrDefault(EstadoHabitacion.Ocupada);
            int reservadas = conteosActivas.GetValueOrDefault(EstadoHabitacion.Reservada);
            int enLimpieza = conteosActivas.GetValueOrDefault(EstadoHabitacion.EnLimpieza);
            int enMantenimiento = conteosActivas.GetValueOrDefault(EstadoHabitacion.EnMantenimiento);
            int bloqueadas = conteosActivas.GetValueOrDefault(EstadoHabitacion.Bloqueada);

            var llegadasRes = await _uow.TReservacion.ContarAsync(r =>
                r.Estado == EstadoReservacion.Confirmada && r.FechaInicio == hoy);
            if (!llegadasRes.Success)
                return Result<DashboardKpiDTO>.Fail(llegadasRes.Error, llegadasRes.StatusCode);

            var salidasRes = await _uow.TReservacion.ContarAsync(r =>
                r.Estado == EstadoReservacion.EnCurso && r.FechaFin == hoy);
            if (!salidasRes.Success)
                return Result<DashboardKpiDTO>.Fail(salidasRes.Error, salidasRes.StatusCode);

            var ingresosMesRes = await _uow.TPago.EjecutarPrimeroAsync(q =>
                q.Where(p => p.FechaPago >= inicioMesUtc && p.FechaPago < finMesExclusivoUtc)
                 .GroupBy(_ => 1)
                 .Select(g => (decimal?)g.Sum(p => p.Monto)));
            if (!ingresosMesRes.Success)
                return Result<DashboardKpiDTO>.Fail(ingresosMesRes.Error, ingresosMesRes.StatusCode);

            var cocinaRes = await _uow.TPedidoRestaurante.ContarAsync(p =>
                p.EstadoPedido == EstadoPedidoConst.Recibido ||
                p.EstadoPedido == EstadoPedidoConst.EnCocina ||
                p.EstadoPedido == EstadoPedidoConst.EnCamino);
            if (!cocinaRes.Success)
                return Result<DashboardKpiDTO>.Fail(cocinaRes.Error, cocinaRes.StatusCode);

            decimal pctOcupacion = totalActivas > 0
                ? Math.Round((decimal)ocupadas / totalActivas * 100m, 1)
                : 0m;

            return Result<DashboardKpiDTO>.Ok(new DashboardKpiDTO
            {
                TotalHabitacionesActivas = totalActivas,
                HabitacionesDisponibles = disponibles,
                HabitacionesOcupadas = ocupadas,
                HabitacionesReservadas = reservadas,
                HabitacionesEnLimpieza = enLimpieza,
                HabitacionesEnMantenimiento = enMantenimiento,
                HabitacionesBloqueadas = bloqueadas,
                HabitacionesInactivas = inactivas,
                PorcentajeOcupacion = pctOcupacion,
                LlegadasPendientesHoy = llegadasRes.Data ?? 0,
                SalidasProgramadasHoy = salidasRes.Data ?? 0,
                IngresosDelMes = Math.Round(ingresosMesRes.Data ?? 0m, 2),
                PedidosActivosCocina = cocinaRes.Data ?? 0
            });
        }

        public async Task<Result<ReporteOcupacionPeriodoDTO>> ObtenerOcupacionPeriodoAsync(
            DateOnly fechaInicio,
            DateOnly fechaFin)
        {
            if (fechaInicio > fechaFin)
                return Result<ReporteOcupacionPeriodoDTO>.Fail(
                    "La fecha inicio debe ser menor o igual a la fecha fin.", 400);

            int diasPeriodo = (fechaFin.DayNumber - fechaInicio.DayNumber) + 1;
            if (diasPeriodo > MaxDiasPeriodoOcupacion)
                return Result<ReporteOcupacionPeriodoDTO>.Fail(
                    $"El período del reporte de ocupación no puede superar los {MaxDiasPeriodoOcupacion} días.", 400);

            var habsRes = await _uow.THabitacion.EjecutarConsultaAsync(q =>
                q.OrderBy(h => h.Piso).ThenBy(h => h.Numero)
                 .Select(h => new
                 {
                     h.Id,
                     h.Numero,
                     h.Piso,
                     TipoHabitacion = h.TipoHabitacion.Nombre,
                     h.EstadoOperativo,
                     h.Activa
                 }));
            if (!habsRes.Success)
                return Result<ReporteOcupacionPeriodoDTO>.Fail(habsRes.Error, habsRes.StatusCode);

            DateOnly finExclusivo = fechaFin.AddDays(1);
            var reservasRes = await _uow.TReservacion.EjecutarConsultaAsync(q =>
                q.Where(r =>
                    (r.Estado == EstadoReservacion.EnCurso ||
                     r.Estado == EstadoReservacion.Completada ||
                     r.Estado == EstadoReservacion.Confirmada) &&
                    r.FechaInicio < finExclusivo &&
                    r.FechaFin > fechaInicio)
                 .Select(r => new
                 {
                     r.HabitacionId,
                     r.FechaInicio,
                     r.FechaFin,
                     r.Estado
                 }));
            if (!reservasRes.Success)
                return Result<ReporteOcupacionPeriodoDTO>.Fail(reservasRes.Error, reservasRes.StatusCode);

            var habitaciones = habsRes.Data!;
            int totalHabitaciones = habitaciones.Count;
            int habitacionesActivas = habitaciones.Count(h => h.Activa);
            int habitacionesFueraDeServicio = habitaciones.Count(h =>
                !h.Activa ||
                h.EstadoOperativo is EstadoHabitacion.EnMantenimiento or EstadoHabitacion.Bloqueada);
            int habitacionesOperativas = totalHabitaciones - habitacionesFueraDeServicio;

            var resumenPorDia = new List<OcupacionDiaResumenDTO>(diasPeriodo);
            for (int i = 0; i < diasPeriodo; i++)
            {
                resumenPorDia.Add(new OcupacionDiaResumenDTO
                {
                    Fecha = fechaInicio.AddDays(i)
                });
            }

            var reservasPorHab = reservasRes.Data!.ToLookup(r => r.HabitacionId);
            var detallePorHabitacion = new List<OcupacionHabitacionResumenDTO>(totalHabitaciones);

            int totalNochesOcupadas = 0;
            int totalNochesReservadas = 0;
            int totalNochesLibres = 0;
            int totalNochesFueraDeServicio = 0;

            foreach (var hab in habitaciones)
            {
                bool fueraDeServicioActual = !hab.Activa ||
                    hab.EstadoOperativo is EstadoHabitacion.EnMantenimiento or EstadoHabitacion.Bloqueada;
                var reservasHab = reservasPorHab[hab.Id].ToList();

                int nochesOcupadasHab = 0;
                int nochesReservadasHab = 0;
                int nochesDisponiblesHab = 0;
                int nochesFueraDeServicioHab = 0;

                for (int i = 0; i < diasPeriodo; i++)
                {
                    DateOnly d = fechaInicio.AddDays(i);
                    var diaResumen = resumenPorDia[i];

                    // Prioridad estricta (Sección 5.2 #8):
                    // 1. Ocupada (EnCurso / Completada)
                    // 2. FueraDeServicio (!Activa || EnMantenimiento || Bloqueada)
                    // 3. Reservada (solo Confirmada; PendientePago excluida)
                    // 4. Disponible
                    bool esOcupada = reservasHab.Any(r =>
                        (r.Estado == EstadoReservacion.EnCurso || r.Estado == EstadoReservacion.Completada) &&
                        r.FechaInicio <= d && r.FechaFin > d);

                    if (esOcupada)
                    {
                        nochesOcupadasHab++;
                        diaResumen.Ocupadas++;
                    }
                    else if (fueraDeServicioActual)
                    {
                        nochesFueraDeServicioHab++;
                        diaResumen.FueraDeServicio++;
                    }
                    else
                    {
                        bool esReservada = reservasHab.Any(r =>
                            r.Estado == EstadoReservacion.Confirmada &&
                            r.FechaInicio <= d && r.FechaFin > d);

                        if (esReservada)
                        {
                            nochesReservadasHab++;
                            diaResumen.Reservadas++;
                        }
                        else
                        {
                            nochesDisponiblesHab++;
                            diaResumen.Disponibles++;
                        }
                    }
                }

                totalNochesOcupadas += nochesOcupadasHab;
                totalNochesReservadas += nochesReservadasHab;
                totalNochesLibres += nochesDisponiblesHab;
                totalNochesFueraDeServicio += nochesFueraDeServicioHab;

                int nochesOperativasHab = nochesOcupadasHab + nochesReservadasHab + nochesDisponiblesHab;
                decimal porcentajeHab = nochesOperativasHab > 0
                    ? Math.Round((decimal)nochesOcupadasHab / nochesOperativasHab * 100m, 1)
                    : 0m;

                detallePorHabitacion.Add(new OcupacionHabitacionResumenDTO
                {
                    HabitacionId = hab.Id,
                    Numero = hab.Numero,
                    Piso = hab.Piso,
                    TipoHabitacion = hab.TipoHabitacion,
                    EstadoOperativoActual = hab.EstadoOperativo,
                    Activa = hab.Activa,
                    NochesOcupadas = nochesOcupadasHab,
                    NochesReservadas = nochesReservadasHab,
                    NochesDisponibles = nochesDisponiblesHab,
                    NochesFueraDeServicio = nochesFueraDeServicioHab,
                    PorcentajeOcupacion = porcentajeHab
                });
            }

            int nochesDisponiblesTotales = totalNochesOcupadas + totalNochesReservadas + totalNochesLibres;
            decimal porcentajeOcupacionPeriodo = nochesDisponiblesTotales > 0
                ? Math.Round((decimal)totalNochesOcupadas / nochesDisponiblesTotales * 100m, 1)
                : 0m;
            decimal porcentajeCompromisoPeriodo = nochesDisponiblesTotales > 0
                ? Math.Round((decimal)(totalNochesOcupadas + totalNochesReservadas) / nochesDisponiblesTotales * 100m, 1)
                : 0m;

            return Result<ReporteOcupacionPeriodoDTO>.Ok(new ReporteOcupacionPeriodoDTO
            {
                FechaInicio = fechaInicio,
                FechaFin = fechaFin,
                DiasPeriodo = diasPeriodo,
                TotalHabitaciones = totalHabitaciones,
                HabitacionesActivas = habitacionesActivas,
                HabitacionesFueraDeServicio = habitacionesFueraDeServicio,
                HabitacionesOperativas = habitacionesOperativas,
                NochesOcupadas = totalNochesOcupadas,
                NochesReservadas = totalNochesReservadas,
                NochesLibres = totalNochesLibres,
                NochesFueraDeServicio = totalNochesFueraDeServicio,
                NochesDisponiblesTotales = nochesDisponiblesTotales,
                PorcentajeOcupacionPeriodo = porcentajeOcupacionPeriodo,
                PorcentajeCompromisoPeriodo = porcentajeCompromisoPeriodo,
                ResumenPorDia = resumenPorDia,
                DetallePorHabitacion = detallePorHabitacion
            });
        }

        public async Task<Result<IEnumerable<ResumenMensualOcupacionDTO>>> ObtenerResumenMensualAsync(int anio)
        {
            if (anio < MinAnioReporte || anio > MaxAnioReporte)
                return Result<IEnumerable<ResumenMensualOcupacionDTO>>.Fail(
                    $"El año debe estar comprendido entre {MinAnioReporte} y {MaxAnioReporte}.", 400);

            DateOnly inicioAnio = new(anio, 1, 1);
            DateOnly finAnio = new(anio, 12, 31);

            var res = await _uow.TReservacion.EjecutarConsultaAsync(q =>
                q.Where(r =>
                    r.FechaInicio >= inicioAnio &&
                    r.FechaInicio <= finAnio &&
                    r.Estado != EstadoReservacion.Cancelada)
                 .GroupBy(r => new { r.FechaInicio.Year, r.FechaInicio.Month })
                 .Select(g => new ResumenMensualOcupacionDTO
                 {
                     Anio = g.Key.Year,
                     Mes = g.Key.Month,
                     CantidadReservaciones = g.Count(),
                     TotalFacturado = g.Sum(r => r.CostoTotal + r.AjustesCheckOut)
                 })
                 .OrderBy(x => x.Mes));

            if (!res.Success)
                return Result<IEnumerable<ResumenMensualOcupacionDTO>>.Fail(res.Error, res.StatusCode);

            var cultura = new CultureInfo("es-ES");
            foreach (var item in res.Data!)
            {
                item.MesNombre = cultura.DateTimeFormat.GetMonthName(item.Mes);
                item.TotalFacturado = Math.Round(item.TotalFacturado, 2);
            }

            return Result<IEnumerable<ResumenMensualOcupacionDTO>>.Ok(res.Data!);
        }

        public async Task<Result<ReporteIngresosDTO>> ObtenerReporteIngresosAsync(DateOnly fechaInicio, DateOnly fechaFin)
        {
            if (fechaInicio > fechaFin)
                return Result<ReporteIngresosDTO>.Fail("La fecha inicio debe ser menor o igual a la fecha fin.", 400);

            var (dtInicioUtc, dtFinExclusivoUtc) = _reloj.RangoLocalAUtc(fechaInicio, fechaFin);

            var pagosRes = await _uow.TPago.EjecutarConsultaAsync(q =>
                q.Where(p => p.FechaPago >= dtInicioUtc && p.FechaPago < dtFinExclusivoUtc)
                 .OrderByDescending(p => p.FechaPago)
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
            if (!pagosRes.Success)
                return Result<ReporteIngresosDTO>.Fail(pagosRes.Error, pagosRes.StatusCode);

            var hospRes = await _uow.TReservacion.EjecutarPrimeroAsync(q =>
                q.Where(r => r.Estado != EstadoReservacion.Cancelada && r.FechaInicio >= fechaInicio && r.FechaInicio <= fechaFin)
                 .GroupBy(_ => 1)
                 .Select(g => (decimal?)g.Sum(r => r.CostoTotal + r.AjustesCheckOut)));
            if (!hospRes.Success)
                return Result<ReporteIngresosDTO>.Fail(hospRes.Error, hospRes.StatusCode);

            var restRes = await _uow.TPedidoRestaurante.EjecutarPrimeroAsync(q =>
                q.Where(p => p.EstadoPedido != EstadoPedidoConst.Cancelado && p.FechaPedido >= dtInicioUtc && p.FechaPedido < dtFinExclusivoUtc)
                 .GroupBy(_ => 1)
                 .Select(g => (decimal?)g.Sum(p => p.Total)));
            if (!restRes.Success)
                return Result<ReporteIngresosDTO>.Fail(restRes.Error, restRes.StatusCode);

            var detalle = pagosRes.Data!;
            return Result<ReporteIngresosDTO>.Ok(new ReporteIngresosDTO
            {
                FechaInicio = fechaInicio,
                FechaFin = fechaFin,
                TotalPagosRecibidos = Math.Round(detalle.Sum(p => p.Monto), 2),
                TotalHospedajeProyectado = Math.Round(hospRes.Data ?? 0m, 2),
                TotalConsumosRestaurante = Math.Round(restRes.Data ?? 0m, 2),
                CantidadTransacciones = detalle.Count,
                DetallePagos = detalle
            });
        }

        public async Task<Result<IEnumerable<PlatilloMasSolicitadoDTO>>> ObtenerPlatillosMasSolicitadosAsync(
            int top = 10,
            DateOnly? fechaInicio = null,
            DateOnly? fechaFin = null)
        {
            if (fechaInicio.HasValue && fechaFin.HasValue && fechaInicio.Value > fechaFin.Value)
                return Result<IEnumerable<PlatilloMasSolicitadoDTO>>.Fail(
                    "La fecha inicio debe ser menor o igual a la fecha fin.", 400);

            if (top <= 0) top = 10;
            else if (top > 100) top = 100;

            DateTime? inicioUtc = null;
            DateTime? finExclusivoUtc = null;

            if (fechaInicio.HasValue && fechaFin.HasValue)
            {
                var rango = _reloj.RangoLocalAUtc(fechaInicio.Value, fechaFin.Value);
                inicioUtc = rango.InicioUtc;
                finExclusivoUtc = rango.FinExclusivoUtc;
            }
            else if (fechaInicio.HasValue)
            {
                inicioUtc = _reloj.RangoLocalAUtc(fechaInicio.Value, fechaInicio.Value).InicioUtc;
            }
            else if (fechaFin.HasValue)
            {
                finExclusivoUtc = _reloj.RangoLocalAUtc(fechaFin.Value, fechaFin.Value).FinExclusivoUtc;
            }

            var res = await _uow.TDetallePedido.EjecutarConsultaAsync(q =>
            {
                var query = q.Where(d => d.Pedido.EstadoPedido != EstadoPedidoConst.Cancelado);

                if (inicioUtc.HasValue)
                    query = query.Where(d => d.Pedido.FechaPedido >= inicioUtc.Value);

                if (finExclusivoUtc.HasValue)
                    query = query.Where(d => d.Pedido.FechaPedido < finExclusivoUtc.Value);

                return query
                    .GroupBy(d => new { d.PlatilloId, d.Platillo.Nombre, Categoria = d.Platillo.Categoria.Nombre })
                    .Select(g => new PlatilloMasSolicitadoDTO
                    {
                        PlatilloId = g.Key.PlatilloId,
                        Nombre = g.Key.Nombre,
                        Categoria = g.Key.Categoria,
                        CantidadTotalSolicitada = g.Sum(x => x.Cantidad),
                        MontoTotalGenerado = g.Sum(x => x.Subtotal)
                    })
                    .OrderByDescending(x => x.CantidadTotalSolicitada)
                    .ThenBy(x => x.Nombre)
                    .Take(top);
            });

            if (!res.Success)
                return Result<IEnumerable<PlatilloMasSolicitadoDTO>>.Fail(res.Error, res.StatusCode);

            foreach (var item in res.Data!)
                item.MontoTotalGenerado = Math.Round(item.MontoTotalGenerado, 2);

            return Result<IEnumerable<PlatilloMasSolicitadoDTO>>.Ok(res.Data!);
        }

        public async Task<Result<ContextoOperativoDTO>> ObtenerContextoOperativoAsync(
            string rol,
            int? clienteId,
            IEnumerable<EventoOperativoDTO> eventosRecientes)
        {
            string rolNormalizado = (rol ?? string.Empty).Trim();
            bool esAdmin = string.Equals(rolNormalizado, RolUsuarioConst.Administrador, StringComparison.OrdinalIgnoreCase);
            bool esRecep = string.Equals(rolNormalizado, RolUsuarioConst.Recepcionista, StringComparison.OrdinalIgnoreCase);
            bool esCliente = string.Equals(rolNormalizado, RolUsuarioConst.Cliente, StringComparison.OrdinalIgnoreCase);

            if (esAdmin || esRecep)
                return await ConstruirContextoStaffAsync(
                    esAdmin ? RolUsuarioConst.Administrador : RolUsuarioConst.Recepcionista,
                    eventosRecientes);

            if (esCliente)
                return await ConstruirContextoClienteAsync(clienteId, eventosRecientes);

            return Result<ContextoOperativoDTO>.Fail(
                "Rol no autorizado para consultar el contexto operativo.", 403);
        }

        private async Task<Result<ContextoOperativoDTO>> ConstruirContextoStaffAsync(
            string rolCanonico,
            IEnumerable<EventoOperativoDTO> eventosRecientes)
        {
            var kpisRes = await ObtenerDashboardKpisAsync();
            if (!kpisRes.Success)
                return Result<ContextoOperativoDTO>.Fail(kpisRes.Error, kpisRes.StatusCode);

            var pendientesPagoRes = await _uow.TReservacion.ContarAsync(r =>
                r.Estado == EstadoReservacion.PendientePago);
            if (!pendientesPagoRes.Success)
                return Result<ContextoOperativoDTO>.Fail(pendientesPagoRes.Error, pendientesPagoRes.StatusCode);

            var kpis = kpisRes.Data!;
            int reservasPendientesPago = pendientesPagoRes.Data ?? 0;

            var alertas = new List<AlertaOperativaDTO>();
            var acciones = new List<string>();

            if (kpis.HabitacionesEnLimpieza > 0)
            {
                alertas.Add(new AlertaOperativaDTO
                {
                    Codigo = "habitacionesEnLimpieza",
                    Severidad = "Advertencia",
                    Titulo = "Habitaciones en limpieza",
                    Mensaje = $"Hay {kpis.HabitacionesEnLimpieza} habitación(es) pendientes de liberar tras limpieza.",
                    Cantidad = kpis.HabitacionesEnLimpieza,
                    Modulo = "Habitaciones"
                });
                acciones.Add("Revisar y liberar habitaciones marcadas en limpieza");
            }

            if (kpis.LlegadasPendientesHoy > 0)
            {
                alertas.Add(new AlertaOperativaDTO
                {
                    Codigo = "llegadasPendientesHoy",
                    Severidad = "Info",
                    Titulo = "Llegadas pendientes hoy",
                    Mensaje = $"Se esperan {kpis.LlegadasPendientesHoy} llegada(s) confirmada(s) para hoy.",
                    Cantidad = kpis.LlegadasPendientesHoy,
                    Modulo = "Reservaciones"
                });
                acciones.Add("Preparar check-in para las llegadas confirmadas de hoy");
            }

            if (kpis.SalidasProgramadasHoy > 0)
            {
                alertas.Add(new AlertaOperativaDTO
                {
                    Codigo = "salidasProgramadasHoy",
                    Severidad = "Advertencia",
                    Titulo = "Salidas programadas hoy",
                    Mensaje = $"Hay {kpis.SalidasProgramadasHoy} estadía(s) en curso con check-out programado para hoy.",
                    Cantidad = kpis.SalidasProgramadasHoy,
                    Modulo = "Reservaciones"
                });
                acciones.Add("Verificar estados de cuenta y check-out de salidas de hoy");
            }

            if (kpis.PedidosActivosCocina > 0)
            {
                alertas.Add(new AlertaOperativaDTO
                {
                    Codigo = "pedidosActivosCocina",
                    Severidad = "Advertencia",
                    Titulo = "Pedidos activos en cocina",
                    Mensaje = $"Existen {kpis.PedidosActivosCocina} pedido(s) de restaurante pendientes de entrega.",
                    Cantidad = kpis.PedidosActivosCocina,
                    Modulo = "Restaurante"
                });
                acciones.Add("Dar seguimiento a pedidos activos de restaurante y room service");
            }

            if (reservasPendientesPago > 0)
            {
                alertas.Add(new AlertaOperativaDTO
                {
                    Codigo = "reservasPendientesPago",
                    Severidad = "Alta",
                    Titulo = "Reservaciones pendientes de pago",
                    Mensaje = $"Hay {reservasPendientesPago} reservación(es) pendientes de anticipo para confirmar.",
                    Cantidad = reservasPendientesPago,
                    Modulo = "Pagos"
                });
                acciones.Add("Gestionar cobro de anticipos pendientes para confirmar reservaciones");
            }

            if (acciones.Count == 0)
                acciones.Add("Monitorear ocupación del período y actividad operativa del hotel");

            var recientes = (eventosRecientes ?? Enumerable.Empty<EventoOperativoDTO>())
                .Where(e => e != null)
                .OrderByDescending(e => e.FechaUtc)
                .Take(MaxEventosContexto)
                .ToList();

            return Result<ContextoOperativoDTO>.Ok(new ContextoOperativoDTO
            {
                GeneradoUtc = _reloj.UtcNow,
                FechaHotel = _reloj.HoyHotel,
                Rol = rolCanonico,
                ClienteId = null,
                Kpis = kpis,
                Alertas = alertas,
                EventosRecientes = recientes,
                AccionesSugeridas = acciones
            });
        }

        private async Task<Result<ContextoOperativoDTO>> ConstruirContextoClienteAsync(
            int? clienteId,
            IEnumerable<EventoOperativoDTO> eventosRecientes)
        {
            if (!clienteId.HasValue || clienteId.Value <= 0)
                return Result<ContextoOperativoDTO>.Fail(
                    "No se pudo identificar el huésped autenticado.", 403);

            int idCliente = clienteId.Value;

            var reservasRes = await _uow.TReservacion.EjecutarConsultaAsync(q =>
                q.Where(r =>
                    r.ClienteId == idCliente &&
                    (r.Estado == EstadoReservacion.PendientePago ||
                     r.Estado == EstadoReservacion.Confirmada ||
                     r.Estado == EstadoReservacion.EnCurso))
                 .OrderBy(r => r.FechaInicio)
                 .Select(r => new ETReservacion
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
                 }));
            if (!reservasRes.Success)
                return Result<ContextoOperativoDTO>.Fail(reservasRes.Error, reservasRes.StatusCode);

            var pedidosRes = await _uow.TPedidoRestaurante.EjecutarConsultaAsync(q =>
                q.Where(p =>
                    p.Reservacion.ClienteId == idCliente &&
                    (p.EstadoPedido == EstadoPedidoConst.Recibido ||
                     p.EstadoPedido == EstadoPedidoConst.EnCocina ||
                     p.EstadoPedido == EstadoPedidoConst.EnCamino))
                 .OrderByDescending(p => p.FechaPedido)
                 .Select(p => new ETPedidoRestaurante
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
                 }));
            if (!pedidosRes.Success)
                return Result<ContextoOperativoDTO>.Fail(pedidosRes.Error, pedidosRes.StatusCode);

            var reservacionesCliente = reservasRes.Data!;
            foreach (var r in reservacionesCliente)
            {
                r.TotalPagado = Math.Round(r.TotalPagado, 2);
                r.TotalConsumosRestaurante = Math.Round(r.TotalConsumosRestaurante, 2);
                r.SaldoPendiente = Math.Round(r.SaldoPendiente, 2);
            }

            decimal saldoPendienteCliente = Math.Round(
                reservacionesCliente.Sum(r => r.SaldoPendiente > 0m ? r.SaldoPendiente : 0m), 2);

            var eventosPropios = (eventosRecientes ?? Enumerable.Empty<EventoOperativoDTO>())
                .Where(e => e != null && e.ClienteId == idCliente)
                .OrderByDescending(e => e.FechaUtc)
                .Take(MaxEventosContexto)
                .Select(e =>
                {
                    bool accionPropiaCliente = string.Equals(e.Rol, RolUsuarioConst.Cliente, StringComparison.OrdinalIgnoreCase);
                    return new EventoOperativoDTO
                    {
                        Id = e.Id,
                        Evento = e.Evento,
                        Modulo = e.Modulo,
                        Accion = e.Accion,
                        EntidadId = e.EntidadId,
                        ClienteId = e.ClienteId,
                        Resumen = e.Resumen,
                        Usuario = accionPropiaCliente ? e.Usuario : null,
                        Rol = accionPropiaCliente ? e.Rol : null,
                        FechaUtc = e.FechaUtc
                    };
                })
                .ToList();

            var acciones = new List<string>();
            if (saldoPendienteCliente > 0m)
                acciones.Add("Registrar pago en línea de saldo pendiente");
            if (reservacionesCliente.Any(r => r.Estado == EstadoReservacion.EnCurso))
                acciones.Add("Solicitar room service o pedido de restaurante");
            acciones.Add("Consultar disponibilidad de habitaciones y cotizar una reservación");
            acciones.Add("Consultar estado de cuenta y comprobantes de pago propios");

            return Result<ContextoOperativoDTO>.Ok(new ContextoOperativoDTO
            {
                GeneradoUtc = _reloj.UtcNow,
                FechaHotel = _reloj.HoyHotel,
                Rol = RolUsuarioConst.Cliente,
                ClienteId = idCliente,
                Kpis = null,
                Alertas = new List<AlertaOperativaDTO>(),
                ReservacionesCliente = reservacionesCliente,
                PedidosActivosCliente = pedidosRes.Data!,
                SaldoPendienteCliente = saldoPendienteCliente,
                EventosRecientes = eventosPropios,
                AccionesSugeridas = acciones
            });
        }
    }
}
