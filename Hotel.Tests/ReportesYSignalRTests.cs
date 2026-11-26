using System.Linq.Expressions;
using System.Security.Claims;
using Hotel.Api.Hubs;
using Hotel.Api.Servicios;
using Hotel.Dominio.Entidades;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Dominio.Enums;
using Hotel.Dominio.InterfazAD;
using Hotel.LogicaNegocio.Implementaciones;
using Hotel.Tests.Infraestructura;
using Hotel.Utilitario;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Hotel.Tests
{
    public class ReportesYSignalRTests
    {
        private static ReporteLN CrearReporteLn(HotelTestFixture fixture, IUnidadTrabajoEF? uow = null) =>
            new(uow ?? fixture.UnidadTrabajo, fixture.Reloj);

        private static async Task<Reservacione> InsertarReservacionAsync(
            HotelTestFixture fixture,
            int clienteId,
            int habitacionId,
            DateOnly fechaInicio,
            DateOnly fechaFin,
            string estado,
            decimal costoTotal = 200.00m,
            decimal ajustesCheckOut = 0m,
            string? codigo = null)
        {
            var reserva = new Reservacione
            {
                Codigo = codigo ?? $"RES-RPT-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
                ClienteId = clienteId,
                HabitacionId = habitacionId,
                FechaInicio = fechaInicio,
                FechaFin = fechaFin,
                Estado = estado,
                CantidadHuespedes = 1,
                SubtotalHospedaje = costoTotal,
                RecargoTemporada = 0m,
                RecargoPersonasExtra = 0m,
                DescuentoCliente = 0m,
                Impuestos = 0m,
                AjustesCheckOut = ajustesCheckOut,
                CostoTotal = costoTotal,
                MontoAnticipoRequerido = Math.Round(costoTotal * 0.30m, 2),
                FechaCheckInReal = estado is EstadoReservacion.EnCurso or EstadoReservacion.Completada
                    ? fixture.Reloj.UtcNow.AddHours(-4)
                    : null,
                FechaCheckOutReal = estado == EstadoReservacion.Completada
                    ? fixture.Reloj.UtcNow.AddHours(-1)
                    : null,
                FechaCreacion = fixture.Reloj.UtcNow
            };

            fixture.Context.Reservaciones.Add(reserva);
            await fixture.Context.SaveChangesAsync();
            fixture.Context.ChangeTracker.Clear();
            return reserva;
        }

        private static async Task<Pago> InsertarPagoAsync(
            HotelTestFixture fixture,
            int reservacionId,
            decimal monto,
            DateTime fechaPagoUtc,
            string metodo = MetodoPagoConst.TarjetaCredito)
        {
            var pago = new Pago
            {
                ReservacionId = reservacionId,
                Monto = monto,
                MetodoPago = metodo,
                FechaPago = fechaPagoUtc,
                ReferenciaTransaccion = $"REF-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
                TipoComprobante = TipoComprobanteConst.Recibo,
                NumeroComprobante = $"REC-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}"
            };

            fixture.Context.Pagos.Add(pago);
            await fixture.Context.SaveChangesAsync();
            fixture.Context.ChangeTracker.Clear();
            return pago;
        }

        private static async Task<PedidosRestaurante> InsertarPedidoAsync(
            HotelTestFixture fixture,
            int reservacionId,
            DateTime fechaPedidoUtc,
            string estadoPedido,
            params (int PlatilloId, int Cantidad, decimal PrecioUnitario)[] items)
        {
            decimal subtotal = items.Sum(i => i.Cantidad * i.PrecioUnitario);
            var pedido = new PedidosRestaurante
            {
                ReservacionId = reservacionId,
                FechaPedido = fechaPedidoUtc,
                FechaHoraDeseada = fechaPedidoUtc.AddMinutes(30),
                EstadoPedido = estadoPedido,
                Subtotal = subtotal,
                RecargoServicio = 0m,
                Total = subtotal,
                EsRoomService = true
            };

            foreach (var item in items)
            {
                pedido.DetallePedidos.Add(new DetallePedido
                {
                    PlatilloId = item.PlatilloId,
                    Cantidad = item.Cantidad,
                    PrecioUnitario = item.PrecioUnitario,
                    Subtotal = item.Cantidad * item.PrecioUnitario
                });
            }

            fixture.Context.PedidosRestaurantes.Add(pedido);
            await fixture.Context.SaveChangesAsync();
            fixture.Context.ChangeTracker.Clear();
            return pedido;
        }

        [Fact]
        public async Task DashboardKpis_SumaIngresosDelMesEnSql_EIncluyeBloqueadasEInactivas()
        {
            // RelojFalso es UTC-6. 2026-06-15 16:00 UTC => 2026-06-15 10:00 local (junio 2026)
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var tipo = await fixture.Context.TiposHabitacions.AsNoTracking().FirstAsync();

            var hab101 = await fixture.Context.Habitaciones.FirstAsync(h => h.Numero == "101");
            var hab201 = await fixture.Context.Habitaciones.FirstAsync(h => h.Numero == "201");
            var hab301 = await fixture.Context.Habitaciones.FirstAsync(h => h.Numero == "301");
            hab101.EstadoOperativo = EstadoHabitacion.Ocupada;
            hab201.EstadoOperativo = EstadoHabitacion.EnLimpieza;
            hab301.EstadoOperativo = EstadoHabitacion.EnMantenimiento;

            // Agregar habitación bloqueada (activa) y una habitación inactiva
            var habBloqueada = new Habitacione
            {
                Numero = "102",
                Piso = 1,
                TipoHabitacionId = tipo.Id,
                EstadoOperativo = EstadoHabitacion.Bloqueada,
                Activa = true
            };
            var habInactiva = new Habitacione
            {
                Numero = "999",
                Piso = 9,
                TipoHabitacionId = tipo.Id,
                EstadoOperativo = EstadoHabitacion.Disponible,
                Activa = false
            };
            fixture.Context.Habitaciones.AddRange(habBloqueada, habInactiva);
            await fixture.Context.SaveChangesAsync();
            fixture.Context.ChangeTracker.Clear();

            var cliente = await fixture.Context.Clientes.AsNoTracking().FirstAsync();
            var platillo = await fixture.Context.Platillos.AsNoTracking().FirstAsync();
            DateOnly hoy = fixture.Reloj.HoyHotel; // 2026-06-15

            var resLlegada = await InsertarReservacionAsync(
                fixture, cliente.Id, hab201.Id, hoy, hoy.AddDays(2), EstadoReservacion.Confirmada);
            var resSalida = await InsertarReservacionAsync(
                fixture, cliente.Id, hab101.Id, hoy.AddDays(-2), hoy, EstadoReservacion.EnCurso);

            // Pagos con límites exactos de mes local (UTC-6):
            // 2026-05-31 23:30 local = 2026-06-01 05:30 UTC -> mes ANTERIOR (excluido)
            await InsertarPagoAsync(fixture, resSalida.Id, 999.99m, new DateTime(2026, 6, 1, 5, 30, 0, DateTimeKind.Utc));
            // 2026-06-01 00:30 local = 2026-06-01 06:30 UTC -> mes ACTUAL (incluido)
            await InsertarPagoAsync(fixture, resLlegada.Id, 125.50m, new DateTime(2026, 6, 1, 6, 30, 0, DateTimeKind.Utc));
            // 2026-06-30 23:30 local = 2026-07-01 05:30 UTC -> mes ACTUAL nocturno (incluido)
            await InsertarPagoAsync(fixture, resSalida.Id, 74.50m, new DateTime(2026, 7, 1, 5, 30, 0, DateTimeKind.Utc));
            // 2026-07-01 00:00 local = 2026-07-01 06:00 UTC -> mes SIGUIENTE (excluido)
            await InsertarPagoAsync(fixture, resSalida.Id, 500.00m, new DateTime(2026, 7, 1, 6, 0, 0, DateTimeKind.Utc));

            await InsertarPedidoAsync(fixture, resSalida.Id, fixture.Reloj.UtcNow, EstadoPedidoConst.EnCocina, (platillo.Id, 2, 15.00m));
            await InsertarPedidoAsync(fixture, resSalida.Id, fixture.Reloj.UtcNow, EstadoPedidoConst.Entregado, (platillo.Id, 1, 15.00m));
            await InsertarPedidoAsync(fixture, resSalida.Id, fixture.Reloj.UtcNow, EstadoPedidoConst.Cancelado, (platillo.Id, 1, 15.00m));

            var pagoSpy = new PagoRepositorioSpy(fixture.UnidadTrabajo.TPago);
            var uowSpy = new UnidadTrabajoSpy(fixture.UnidadTrabajo, pagoOverride: pagoSpy);
            var reporteLn = CrearReporteLn(fixture, uowSpy);

            var res = await reporteLn.ObtenerDashboardKpisAsync();

            Assert.True(res.Success, res.Error);
            var kpi = res.Data!;
            Assert.Equal(4, kpi.TotalHabitacionesActivas);
            Assert.Equal(0, kpi.HabitacionesDisponibles);
            Assert.Equal(1, kpi.HabitacionesOcupadas);
            Assert.Equal(1, kpi.HabitacionesEnLimpieza);
            Assert.Equal(1, kpi.HabitacionesEnMantenimiento);
            Assert.Equal(1, kpi.HabitacionesBloqueadas);
            Assert.Equal(1, kpi.HabitacionesInactivas);
            Assert.Equal(25.0m, kpi.PorcentajeOcupacion);
            Assert.Equal(1, kpi.LlegadasPendientesHoy);
            Assert.Equal(1, kpi.SalidasProgramadasHoy);
            Assert.Equal(1, kpi.PedidosActivosCocina);
            Assert.Equal(200.00m, kpi.IngresosDelMes);

            // Confirmar que la suma de ingresos mensuales se ejecutó con agregación escalar SQL (EjecutarPrimeroAsync) y NO trayendo lista de montos
            Assert.True(pagoSpy.EjecutarPrimeroLlamado);
            Assert.False(pagoSpy.EjecutarConsultaLlamado);
        }

        [Fact]
        public async Task OcupacionPeriodo_AplicaPrioridadOcupadaSobreMantenimiento_ExcluyePendientePagoDeReservadas_YCalculaPorcentajesExactos()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var tipo = await fixture.Context.TiposHabitacions.AsNoTracking().FirstAsync();

            var hab101 = await fixture.Context.Habitaciones.FirstAsync(h => h.Numero == "101");
            var hab201 = await fixture.Context.Habitaciones.FirstAsync(h => h.Numero == "201");
            var hab301 = await fixture.Context.Habitaciones.FirstAsync(h => h.Numero == "301");

            // 101: EnMantenimiento hoy, pero tuvo reserva Completada la noche del 15 -> 15=Ocupada, 16=FueraDeServicio
            hab101.EstadoOperativo = EstadoHabitacion.EnMantenimiento;
            // 201: Disponible, Confirmada noche 15, PendientePago noche 16 -> 15=Reservada, 16=Disponible
            hab201.EstadoOperativo = EstadoHabitacion.Disponible;
            // 301: Inactiva sin reservas -> 15=FueraDeServicio, 16=FueraDeServicio
            hab301.Activa = false;

            // 102: Bloqueada con Confirmada noche 15 -> prioridad FueraDeServicio > Reservada -> 15=FueraDeServicio, 16=FueraDeServicio
            var hab102 = new Habitacione
            {
                Numero = "102",
                Piso = 1,
                TipoHabitacionId = tipo.Id,
                EstadoOperativo = EstadoHabitacion.Bloqueada,
                Activa = true
            };
            fixture.Context.Habitaciones.Add(hab102);
            await fixture.Context.SaveChangesAsync();
            fixture.Context.ChangeTracker.Clear();

            var cliente = await fixture.Context.Clientes.AsNoTracking().FirstAsync();
            DateOnly dia1 = new(2026, 6, 15);
            DateOnly dia2 = new(2026, 6, 16);

            await InsertarReservacionAsync(fixture, cliente.Id, hab101.Id, dia1, dia2, EstadoReservacion.Completada);
            await InsertarReservacionAsync(fixture, cliente.Id, hab201.Id, dia1, dia2, EstadoReservacion.Confirmada);
            await InsertarReservacionAsync(fixture, cliente.Id, hab201.Id, dia2, dia2.AddDays(1), EstadoReservacion.PendientePago);
            await InsertarReservacionAsync(fixture, cliente.Id, hab102.Id, dia1, dia2, EstadoReservacion.Confirmada);

            var reporteLn = CrearReporteLn(fixture);
            var res = await reporteLn.ObtenerOcupacionPeriodoAsync(dia1, dia2);

            Assert.True(res.Success, res.Error);
            var dto = res.Data!;

            Assert.Equal(dia1, dto.FechaInicio);
            Assert.Equal(dia2, dto.FechaFin);
            Assert.Equal(2, dto.DiasPeriodo);
            Assert.Equal(4, dto.TotalHabitaciones);
            Assert.Equal(3, dto.HabitacionesActivas);
            Assert.Equal(3, dto.HabitacionesFueraDeServicio);
            Assert.Equal(1, dto.HabitacionesOperativas);

            Assert.Equal(1, dto.NochesOcupadas);
            Assert.Equal(1, dto.NochesReservadas);
            Assert.Equal(1, dto.NochesLibres);
            Assert.Equal(5, dto.NochesFueraDeServicio);
            Assert.Equal(3, dto.NochesDisponiblesTotales);
            Assert.Equal(33.3m, dto.PorcentajeOcupacionPeriodo);
            Assert.Equal(66.7m, dto.PorcentajeCompromisoPeriodo);

            Assert.Equal(2, dto.ResumenPorDia.Count);
            Assert.Equal(dia1, dto.ResumenPorDia[0].Fecha);
            Assert.Equal(1, dto.ResumenPorDia[0].Ocupadas);
            Assert.Equal(1, dto.ResumenPorDia[0].Reservadas);
            Assert.Equal(0, dto.ResumenPorDia[0].Disponibles);
            Assert.Equal(2, dto.ResumenPorDia[0].FueraDeServicio);

            Assert.Equal(dia2, dto.ResumenPorDia[1].Fecha);
            Assert.Equal(0, dto.ResumenPorDia[1].Ocupadas);
            Assert.Equal(0, dto.ResumenPorDia[1].Reservadas);
            Assert.Equal(1, dto.ResumenPorDia[1].Disponibles);
            Assert.Equal(3, dto.ResumenPorDia[1].FueraDeServicio);

            var det101 = Assert.Single(dto.DetallePorHabitacion, h => h.Numero == "101");
            Assert.Equal(1, det101.NochesOcupadas);
            Assert.Equal(0, det101.NochesReservadas);
            Assert.Equal(0, det101.NochesDisponibles);
            Assert.Equal(1, det101.NochesFueraDeServicio);
            Assert.Equal(100.0m, det101.PorcentajeOcupacion);

            var det201 = Assert.Single(dto.DetallePorHabitacion, h => h.Numero == "201");
            Assert.Equal(0, det201.NochesOcupadas);
            Assert.Equal(1, det201.NochesReservadas);
            Assert.Equal(1, det201.NochesDisponibles);
            Assert.Equal(0, det201.NochesFueraDeServicio);
            Assert.Equal(0.0m, det201.PorcentajeOcupacion);

            var det301 = Assert.Single(dto.DetallePorHabitacion, h => h.Numero == "301");
            Assert.False(det301.Activa);
            Assert.Equal(2, det301.NochesFueraDeServicio);
            Assert.Equal(0.0m, det301.PorcentajeOcupacion);

            // Validación de rangos inválidos
            var rangoInvertido = await reporteLn.ObtenerOcupacionPeriodoAsync(dia2, dia1);
            Assert.False(rangoInvertido.Success);
            Assert.Equal(400, rangoInvertido.StatusCode);

            var rangoExcesivo = await reporteLn.ObtenerOcupacionPeriodoAsync(new DateOnly(2026, 1, 1), new DateOnly(2027, 1, 2));
            Assert.False(rangoExcesivo.Success);
            Assert.Equal(400, rangoExcesivo.StatusCode);
        }

        [Fact]
        public async Task ReporteIngresos_UsaLimitesLocalAUtcSinPerderPagosNocturnos()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var cliente = await fixture.Context.Clientes.AsNoTracking().FirstAsync();
            var hab = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync(h => h.Numero == "101");
            var platillo = await fixture.Context.Platillos.AsNoTracking().FirstAsync();
            DateOnly fechaObjetivo = new(2026, 6, 15);

            var reserva = await InsertarReservacionAsync(
                fixture, cliente.Id, hab.Id, fechaObjetivo, fechaObjetivo.AddDays(2), EstadoReservacion.EnCurso, 300.00m, 25.00m);

            // 2026-06-14 22:30 local = 2026-06-15 04:30 UTC -> fuera (día anterior local)
            await InsertarPagoAsync(fixture, reserva.Id, 50.00m, new DateTime(2026, 6, 15, 4, 30, 0, DateTimeKind.Utc));
            // 2026-06-15 09:00 local = 2026-06-15 15:00 UTC -> incluido
            await InsertarPagoAsync(fixture, reserva.Id, 110.00m, new DateTime(2026, 6, 15, 15, 0, 0, DateTimeKind.Utc));
            // 2026-06-15 22:45 local = 2026-06-16 04:45 UTC -> pago nocturno incluido!
            await InsertarPagoAsync(fixture, reserva.Id, 90.00m, new DateTime(2026, 6, 16, 4, 45, 0, DateTimeKind.Utc));
            // 2026-06-16 00:00 local = 2026-06-16 06:00 UTC -> fuera (medianoche día siguiente)
            await InsertarPagoAsync(fixture, reserva.Id, 75.00m, new DateTime(2026, 6, 16, 6, 0, 0, DateTimeKind.Utc));

            // Pedidos restaurante en UTC con límite local
            await InsertarPedidoAsync(fixture, reserva.Id, new DateTime(2026, 6, 16, 4, 0, 0, DateTimeKind.Utc), EstadoPedidoConst.Entregado, (platillo.Id, 2, 15.00m));
            await InsertarPedidoAsync(fixture, reserva.Id, new DateTime(2026, 6, 15, 16, 0, 0, DateTimeKind.Utc), EstadoPedidoConst.Cancelado, (platillo.Id, 5, 15.00m));
            await InsertarPedidoAsync(fixture, reserva.Id, new DateTime(2026, 6, 15, 3, 0, 0, DateTimeKind.Utc), EstadoPedidoConst.Entregado, (platillo.Id, 4, 15.00m));

            var reporteLn = CrearReporteLn(fixture);
            var res = await reporteLn.ObtenerReporteIngresosAsync(fechaObjetivo, fechaObjetivo);

            Assert.True(res.Success, res.Error);
            var dto = res.Data!;
            Assert.Equal(200.00m, dto.TotalPagosRecibidos);
            Assert.Equal(2, dto.CantidadTransacciones);
            Assert.Equal(2, dto.DetallePagos.Count);
            Assert.Equal(325.00m, dto.TotalHospedajeProyectado);
            Assert.Equal(30.00m, dto.TotalConsumosRestaurante);
        }

        [Fact]
        public async Task PlatillosTop_RespetaFiltroFechasYTopClamp()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var cliente = await fixture.Context.Clientes.AsNoTracking().FirstAsync();
            var hab = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync(h => h.Numero == "101");
            var platillos = await fixture.Context.Platillos.AsNoTracking().OrderBy(p => p.Id).ToListAsync();
            var platillo1 = platillos[0];
            var platillo2 = platillos[1];

            DateOnly dia = new(2026, 6, 15);
            var reserva = await InsertarReservacionAsync(
                fixture, cliente.Id, hab.Id, dia, dia.AddDays(3), EstadoReservacion.EnCurso);

            // Dentro del día 2026-06-15 local (nocturno: 2026-06-16 04:00 UTC)
            await InsertarPedidoAsync(
                fixture, reserva.Id, new DateTime(2026, 6, 16, 4, 0, 0, DateTimeKind.Utc), EstadoPedidoConst.Entregado,
                (platillo1.Id, 5, platillo1.Precio),
                (platillo2.Id, 2, platillo2.Precio));

            // Pedido cancelado dentro del día -> debe excluirse
            await InsertarPedidoAsync(
                fixture, reserva.Id, new DateTime(2026, 6, 15, 18, 0, 0, DateTimeKind.Utc), EstadoPedidoConst.Cancelado,
                (platillo2.Id, 50, platillo2.Precio));

            // Pedido día siguiente local (2026-06-16 14:00 local = 2026-06-16 20:00 UTC) -> fuera del filtro de dia
            await InsertarPedidoAsync(
                fixture, reserva.Id, new DateTime(2026, 6, 16, 20, 0, 0, DateTimeKind.Utc), EstadoPedidoConst.Entregado,
                (platillo2.Id, 20, platillo2.Precio));

            var reporteLn = CrearReporteLn(fixture);

            // Filtrado por 2026-06-15 con top = 1 -> gana platillo1 (5 unidades)
            var top1 = await reporteLn.ObtenerPlatillosMasSolicitadosAsync(top: 1, fechaInicio: dia, fechaFin: dia);
            Assert.True(top1.Success, top1.Error);
            var listaTop1 = top1.Data!.ToList();
            Assert.Single(listaTop1);
            Assert.Equal(platillo1.Id, listaTop1[0].PlatilloId);
            Assert.Equal(5, listaTop1[0].CantidadTotalSolicitada);

            // Sin filtro de fechas -> gana platillo2 (22 unidades no canceladas)
            var sinFiltro = await reporteLn.ObtenerPlatillosMasSolicitadosAsync(top: -5);
            Assert.True(sinFiltro.Success, sinFiltro.Error);
            var listaSinFiltro = sinFiltro.Data!.ToList();
            Assert.Equal(2, listaSinFiltro.Count);
            Assert.Equal(platillo2.Id, listaSinFiltro[0].PlatilloId);
            Assert.Equal(22, listaSinFiltro[0].CantidadTotalSolicitada);

            // Clamp superior top > 100 no falla y retorna datos
            var topClampAlto = await reporteLn.ObtenerPlatillosMasSolicitadosAsync(top: 500, fechaInicio: dia, fechaFin: dia);
            Assert.True(topClampAlto.Success, topClampAlto.Error);
            Assert.Equal(2, topClampAlto.Data!.Count());

            // Rango invertido -> 400
            var invalido = await reporteLn.ObtenerPlatillosMasSolicitadosAsync(10, dia.AddDays(2), dia);
            Assert.False(invalido.Success);
            Assert.Equal(400, invalido.StatusCode);
        }

        [Fact]
        public async Task ContextoOperativo_ClienteSoloVeSusDatosYEventosPropios_StaffVeAlertasYKpis()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var clientes = await fixture.Context.Clientes.AsNoTracking().OrderBy(c => c.Id).ToListAsync();
            var cliente1 = clientes[0];
            var cliente2 = clientes[1];

            var hab101 = await fixture.Context.Habitaciones.FirstAsync(h => h.Numero == "101");
            var hab201 = await fixture.Context.Habitaciones.FirstAsync(h => h.Numero == "201");
            var hab301 = await fixture.Context.Habitaciones.FirstAsync(h => h.Numero == "301");
            hab101.EstadoOperativo = EstadoHabitacion.Ocupada;
            hab201.EstadoOperativo = EstadoHabitacion.EnLimpieza;
            await fixture.Context.SaveChangesAsync();
            fixture.Context.ChangeTracker.Clear();

            var platillo = await fixture.Context.Platillos.AsNoTracking().FirstAsync();
            DateOnly hoy = fixture.Reloj.HoyHotel;

            // Reservas cliente 1: 1 EnCurso (salida hoy, saldo 150 + 30 rest - 80 pago = 100), 1 Completada (excluida de activas)
            var resC1Activa = await InsertarReservacionAsync(
                fixture, cliente1.Id, hab101.Id, hoy.AddDays(-1), hoy, EstadoReservacion.EnCurso, 150.00m);
            await InsertarReservacionAsync(
                fixture, cliente1.Id, hab301.Id, hoy.AddDays(-5), hoy.AddDays(-3), EstadoReservacion.Completada, 250.00m);
            await InsertarPagoAsync(fixture, resC1Activa.Id, 80.00m, fixture.Reloj.UtcNow);
            await InsertarPedidoAsync(fixture, resC1Activa.Id, fixture.Reloj.UtcNow, EstadoPedidoConst.EnCocina, (platillo.Id, 2, 15.00m));

            // Reservas cliente 2: 1 Confirmada (llegada hoy) + 1 PendientePago + 1 pedido activo
            var resC2Confirmada = await InsertarReservacionAsync(
                fixture, cliente2.Id, hab201.Id, hoy, hoy.AddDays(2), EstadoReservacion.Confirmada, 300.00m);
            await InsertarReservacionAsync(
                fixture, cliente2.Id, hab301.Id, hoy.AddDays(3), hoy.AddDays(5), EstadoReservacion.PendientePago, 400.00m);
            await InsertarPedidoAsync(fixture, resC2Confirmada.Id, fixture.Reloj.UtcNow, EstadoPedidoConst.Recibido, (platillo.Id, 1, 15.00m));

            var eventos = new List<EventoOperativoDTO>
            {
                new()
                {
                    Id = "ev-staff",
                    Evento = EventosTiempoReal.HabitacionesActualizadas,
                    Modulo = "Habitaciones",
                    Accion = "Estado",
                    EntidadId = hab201.Id,
                    ClienteId = null,
                    Resumen = "Habitación 201 marcada EnLimpieza",
                    Usuario = "admin",
                    Rol = RolUsuarioConst.Administrador,
                    FechaUtc = fixture.Reloj.UtcNow.AddMinutes(-5)
                },
                new()
                {
                    Id = "ev-c1",
                    Evento = EventosTiempoReal.RestauranteActualizado,
                    Modulo = "Restaurante",
                    Accion = "CambiarEstado",
                    EntidadId = 1,
                    ClienteId = cliente1.Id,
                    Resumen = "Pedido en cocina",
                    Usuario = "recep1",
                    Rol = RolUsuarioConst.Recepcionista,
                    FechaUtc = fixture.Reloj.UtcNow.AddMinutes(-2)
                },
                new()
                {
                    Id = "ev-c2",
                    Evento = EventosTiempoReal.ReservacionesActualizadas,
                    Modulo = "Reservaciones",
                    Accion = "Crear",
                    EntidadId = resC2Confirmada.Id,
                    ClienteId = cliente2.Id,
                    Resumen = "Reserva de otro huésped",
                    Usuario = "valeria",
                    Rol = RolUsuarioConst.Cliente,
                    FechaUtc = fixture.Reloj.UtcNow.AddMinutes(-1)
                }
            };

            var reporteLn = CrearReporteLn(fixture);

            // 1. Vista Cliente: aislamiento total
            var resCliente = await reporteLn.ObtenerContextoOperativoAsync(RolUsuarioConst.Cliente, cliente1.Id, eventos);
            Assert.True(resCliente.Success, resCliente.Error);
            var ctxCliente = resCliente.Data!;
            Assert.Null(ctxCliente.Kpis);
            Assert.Empty(ctxCliente.Alertas);
            Assert.Equal(cliente1.Id, ctxCliente.ClienteId);
            Assert.Single(ctxCliente.ReservacionesCliente);
            Assert.Equal(resC1Activa.Id, ctxCliente.ReservacionesCliente[0].Id);
            Assert.Single(ctxCliente.PedidosActivosCliente);
            Assert.Equal(resC1Activa.Id, ctxCliente.PedidosActivosCliente[0].ReservacionId);
            Assert.Equal(100.00m, ctxCliente.SaldoPendienteCliente);
            var evCliente = Assert.Single(ctxCliente.EventosRecientes);
            Assert.Equal("ev-c1", evCliente.Id);
            Assert.Null(evCliente.Usuario); // No filtra username interno de staff
            Assert.Null(evCliente.Rol);
            Assert.NotEmpty(ctxCliente.AccionesSugeridas);

            // 2. Vista Staff: KPIs + 5 alertas accionables + todos los eventos recientes
            var resStaff = await reporteLn.ObtenerContextoOperativoAsync(RolUsuarioConst.Recepcionista, null, eventos);
            Assert.True(resStaff.Success, resStaff.Error);
            var ctxStaff = resStaff.Data!;
            Assert.NotNull(ctxStaff.Kpis);
            Assert.Empty(ctxStaff.ReservacionesCliente);
            Assert.Empty(ctxStaff.PedidosActivosCliente);
            Assert.Equal(3, ctxStaff.EventosRecientes.Count);

            var codigosAlertas = ctxStaff.Alertas.Select(a => a.Codigo).ToHashSet();
            Assert.Contains("habitacionesEnLimpieza", codigosAlertas);
            Assert.Contains("llegadasPendientesHoy", codigosAlertas);
            Assert.Contains("salidasProgramadasHoy", codigosAlertas);
            Assert.Contains("pedidosActivosCocina", codigosAlertas);
            Assert.Contains("reservasPendientesPago", codigosAlertas);

            // 3. Cliente sin clienteId -> 403; rol desconocido -> 403
            var sinCliente = await reporteLn.ObtenerContextoOperativoAsync(RolUsuarioConst.Cliente, null, eventos);
            Assert.False(sinCliente.Success);
            Assert.Equal(403, sinCliente.StatusCode);

            var rolInvalido = await reporteLn.ObtenerContextoOperativoAsync("Invitado", null, eventos);
            Assert.False(rolInvalido.Success);
            Assert.Equal(403, rolInvalido.StatusCode);
        }

        [Fact]
        public async Task SignalRNotificador_EnrutaDashboardSoloAStaff_YOperacionClienteSoloAStaffYGrupoPropio()
        {
            var fakeHubContext = new FakeHubContext();
            var registro = new RegistroActividadOperativa();
            var reloj = new RelojFalso();
            var notificador = new SignalRNotificador(fakeHubContext, registro, reloj);

            // 1. Operación de cliente con Dashboard incluido
            await notificador.NotificarOperacionClienteAsync(
                eventos: [EventosTiempoReal.ReservacionesActualizadas, EventosTiempoReal.HabitacionesActualizadas],
                modulo: "Reservaciones",
                accion: "Confirmar",
                entidadId: 77,
                clienteId: 42,
                resumen: "Reservación confirmada",
                usuario: "recep_ana",
                rol: RolUsuarioConst.Recepcionista,
                incluirDashboard: true);

            Assert.False(fakeHubContext.ClientsSpy.AllAccessed);

            var envios = fakeHubContext.ClientsSpy.SentMessages;

            // DashboardActualizado -> SOLO "staff"
            var enviosDashboard = envios.Where(m => m.Method == EventosTiempoReal.DashboardActualizado).ToList();
            Assert.Single(enviosDashboard);
            Assert.Equal(GruposSignalR.Staff, enviosDashboard[0].Group);

            // ReservacionesActualizadas -> "staff" y "cliente:42" únicamente
            var enviosReserva = envios.Where(m => m.Method == EventosTiempoReal.ReservacionesActualizadas).ToList();
            Assert.Equal(2, enviosReserva.Count);
            Assert.Contains(enviosReserva, m => m.Group == GruposSignalR.Staff);
            Assert.Contains(enviosReserva, m => m.Group == "cliente:42");
            Assert.DoesNotContain(enviosReserva, m => m.Group == GruposSignalR.Catalogo);

            // HabitacionesActualizadas -> "catalogo" (sin PII)
            var enviosHab = envios.Where(m => m.Method == EventosTiempoReal.HabitacionesActualizadas).ToList();
            Assert.Single(enviosHab);
            Assert.Equal(GruposSignalR.Catalogo, enviosHab[0].Group);

            // EventoOperativoRegistrado -> "staff" (con usuario) y "cliente:42" (sin usuario staff)
            var enviosOp = envios.Where(m => m.Method == EventosTiempoReal.EventoOperativoRegistrado).ToList();
            Assert.Equal(2, enviosOp.Count);
            var payloadStaff = Assert.IsType<EventoOperativoDTO>(enviosOp.Single(m => m.Group == GruposSignalR.Staff).Args[0]);
            var payloadCliente = Assert.IsType<EventoOperativoDTO>(enviosOp.Single(m => m.Group == "cliente:42").Args[0]);
            Assert.Equal("recep_ana", payloadStaff.Usuario);
            Assert.Null(payloadCliente.Usuario);
            Assert.Null(payloadCliente.Rol);

            // 2. NotificarCatalogoAsync -> "catalogo" + EventoOperativoRegistrado solo a "staff"
            fakeHubContext.ClientsSpy.SentMessages.Clear();
            await notificador.NotificarCatalogoAsync(
                evento: EventosTiempoReal.RestauranteActualizado,
                modulo: "Restaurante",
                accion: "ActualizarPlatillo",
                entidadId: 5,
                resumen: "Catálogo actualizado",
                usuario: "admin",
                rol: RolUsuarioConst.Administrador);

            Assert.False(fakeHubContext.ClientsSpy.AllAccessed);
            Assert.Contains(fakeHubContext.ClientsSpy.SentMessages, m =>
                m.Group == GruposSignalR.Catalogo && m.Method == EventosTiempoReal.RestauranteActualizado);
            Assert.Contains(fakeHubContext.ClientsSpy.SentMessages, m =>
                m.Group == GruposSignalR.Staff && m.Method == EventosTiempoReal.EventoOperativoRegistrado);
            Assert.DoesNotContain(fakeHubContext.ClientsSpy.SentMessages, m =>
                m.Method == EventosTiempoReal.DashboardActualizado);

            // 3. Overload legacy NotificarAsync -> enruta a "staff", NUNCA Clients.All
            fakeHubContext.ClientsSpy.SentMessages.Clear();
            await notificador.NotificarAsync(EventosTiempoReal.DashboardActualizado);
            Assert.False(fakeHubContext.ClientsSpy.AllAccessed);
            var legacy = Assert.Single(fakeHubContext.ClientsSpy.SentMessages);
            Assert.Equal(GruposSignalR.Staff, legacy.Group);
            Assert.Equal(EventosTiempoReal.DashboardActualizado, legacy.Method);

            // 4. RegistroActividadOperativa recibió los 3 eventos y filtra por cliente
            Assert.Equal(3, registro.ObtenerRecientes(25).Count);
            var eventosCliente42 = registro.ObtenerRecientes(25, clienteId: 42);
            Assert.Single(eventosCliente42);
            Assert.Equal(77, eventosCliente42[0].EntidadId);
            Assert.Empty(registro.ObtenerRecientes(25, clienteId: 99));

            // 5. HotelHub tiene [Authorize] y asigna grupos estrictos en OnConnectedAsync
            Assert.NotEmpty(typeof(HotelHub).GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true));

            var gruposAdmin = await ConectarHubYObtenerGruposAsync(
                "conn-admin",
                new Claim(ClaimTypes.Role, RolUsuarioConst.Administrador));
            Assert.Equal(["catalogo", "staff"], gruposAdmin.OrderBy(g => g).ToArray());

            var gruposRecep = await ConectarHubYObtenerGruposAsync(
                "conn-recep",
                new Claim("role", RolUsuarioConst.Recepcionista));
            Assert.Equal(["catalogo", "staff"], gruposRecep.OrderBy(g => g).ToArray());

            var gruposCliente = await ConectarHubYObtenerGruposAsync(
                "conn-cli",
                new Claim("role", RolUsuarioConst.Cliente),
                new Claim("cliente_id", "42"));
            Assert.Equal(["catalogo", "cliente:42"], gruposCliente.OrderBy(g => g).ToArray());

            // 6. incluirDashboard: false no envía DashboardActualizado
            fakeHubContext.ClientsSpy.SentMessages.Clear();
            await notificador.NotificarOperacionClienteAsync(
                eventos: [EventosTiempoReal.RestauranteActualizado],
                modulo: "Restaurante",
                accion: "Editar",
                entidadId: 88,
                clienteId: 42,
                resumen: "Pedido actualizado",
                usuario: "cliente42",
                rol: RolUsuarioConst.Cliente,
                incluirDashboard: false);
            Assert.False(fakeHubContext.ClientsSpy.AllAccessed);
            Assert.DoesNotContain(fakeHubContext.ClientsSpy.SentMessages, m =>
                m.Method == EventosTiempoReal.DashboardActualizado);

            // 7. Resolución DI sin IRegistroActividadOperativa registrado (compatibilidad previa a Task 7)
            var servicesSinRegistro = new ServiceCollection();
            servicesSinRegistro.AddSingleton<IHubContext<HotelHub>>(fakeHubContext);
            servicesSinRegistro.AddSingleton<INotificadorTiempoReal, SignalRNotificador>();
            using var providerSinRegistro = servicesSinRegistro.BuildServiceProvider();
            var resuelto = providerSinRegistro.GetRequiredService<INotificadorTiempoReal>();
            Assert.IsType<SignalRNotificador>(resuelto);
            await resuelto.NotificarAsync(EventosTiempoReal.DashboardActualizado);
            Assert.False(fakeHubContext.ClientsSpy.AllAccessed);
        }

        [Fact]
        public async Task ResumenMensual_ValidaRangoAnio2000A2100_YRegistroActividadRespetaLimite100()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var reporteLn = CrearReporteLn(fixture);

            var anioBajo = await reporteLn.ObtenerResumenMensualAsync(1999);
            Assert.False(anioBajo.Success);
            Assert.Equal(400, anioBajo.StatusCode);

            var anioAlto = await reporteLn.ObtenerResumenMensualAsync(2101);
            Assert.False(anioAlto.Success);
            Assert.Equal(400, anioAlto.StatusCode);

            var cliente = await fixture.Context.Clientes.AsNoTracking().FirstAsync();
            var hab = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync();
            await InsertarReservacionAsync(fixture, cliente.Id, hab.Id, new DateOnly(2026, 6, 10), new DateOnly(2026, 6, 12), EstadoReservacion.Confirmada, 200m, 20m);
            await InsertarReservacionAsync(fixture, cliente.Id, hab.Id, new DateOnly(2026, 6, 15), new DateOnly(2026, 6, 17), EstadoReservacion.Cancelada, 999m, 0m);

            var resumen2026 = await reporteLn.ObtenerResumenMensualAsync(2026);
            Assert.True(resumen2026.Success, resumen2026.Error);
            var junio = Assert.Single(resumen2026.Data!);
            Assert.Equal(6, junio.Mes);
            Assert.Equal(1, junio.CantidadReservaciones);
            Assert.Equal(220.00m, junio.TotalFacturado);
            Assert.False(string.IsNullOrWhiteSpace(junio.MesNombre));

            // Límite circular de 100 eventos y seguridad multihilo en RegistroActividadOperativa
            var registro = new RegistroActividadOperativa();
            Parallel.For(0, 150, i =>
            {
                registro.Registrar(new EventoOperativoDTO
                {
                    Evento = EventosTiempoReal.ReservacionesActualizadas,
                    Modulo = "Reservaciones",
                    Accion = "Test",
                    EntidadId = i,
                    ClienteId = i % 2 == 0 ? 10 : 20,
                    Resumen = $"Evento #{i}"
                });
            });

            var recientes = registro.ObtenerRecientes(200);
            Assert.Equal(100, recientes.Count);
            Assert.All(registro.ObtenerRecientes(100, clienteId: 10), e => Assert.Equal(10, e.ClienteId));
        }

        [Fact]
        public async Task ReporteLN_FailClosed_CuandoRepositorioFalla_PropagaErrorSinEnmascarar()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var pagoFallido = new PagoRepositorioSpy(fixture.UnidadTrabajo.TPago, forzarErrorPrimero: true);
            var uowSpy = new UnidadTrabajoSpy(fixture.UnidadTrabajo, pagoOverride: pagoFallido);
            var reporteLn = CrearReporteLn(fixture, uowSpy);

            var kpiRes = await reporteLn.ObtenerDashboardKpisAsync();
            Assert.False(kpiRes.Success);
            Assert.Equal(500, kpiRes.StatusCode);
        }

        private static async Task<List<string>> ConectarHubYObtenerGruposAsync(string connectionId, params Claim[] claims)
        {
            var groupManager = new FakeGroupManager();
            var callerProxy = new RecordingClientProxy("caller", new List<SentSignalRMessage>());
            var hubClients = new FakeHubCallerClients(callerProxy);
            var identity = new ClaimsIdentity(claims, "TestAuth");
            var principal = new ClaimsPrincipal(identity);

            using var hub = new HotelHub
            {
                Context = new FakeHubCallerContext(connectionId, principal),
                Groups = groupManager,
                Clients = hubClients
            };

            await hub.OnConnectedAsync();
            return groupManager.AddedGroups;
        }

        // --- Dobles ligeros de prueba para SignalR y Repository Spy ---

        private sealed record SentSignalRMessage(string Group, string Method, object?[] Args);

        private sealed class FakeHubContext : IHubContext<HotelHub>
        {
            public FakeHubClients ClientsSpy { get; } = new();
            public IHubClients Clients => ClientsSpy;
            public IGroupManager Groups { get; } = new FakeGroupManager();
        }

        private sealed class FakeHubClients : IHubClients
        {
            public bool AllAccessed { get; private set; }
            public List<SentSignalRMessage> SentMessages { get; } = new();

            public IClientProxy All
            {
                get
                {
                    AllAccessed = true;
                    return new RecordingClientProxy("ALL", SentMessages);
                }
            }

            public IClientProxy AllExcept(IReadOnlyList<string> excludedConnectionIds) =>
                throw new NotSupportedException();
            public IClientProxy Client(string connectionId) =>
                new RecordingClientProxy($"client:{connectionId}", SentMessages);
            public IClientProxy Clients(IReadOnlyList<string> connectionIds) =>
                throw new NotSupportedException();
            public IClientProxy Group(string groupName) =>
                new RecordingClientProxy(groupName, SentMessages);
            public IClientProxy GroupExcept(string groupName, IReadOnlyList<string> excludedConnectionIds) =>
                throw new NotSupportedException();
            public IClientProxy Groups(IReadOnlyList<string> groupNames) =>
                throw new NotSupportedException();
            public IClientProxy User(string userId) =>
                throw new NotSupportedException();
            public IClientProxy Users(IReadOnlyList<string> userIds) =>
                throw new NotSupportedException();
        }

        private sealed class RecordingClientProxy : IClientProxy
        {
            private readonly string _group;
            private readonly List<SentSignalRMessage> _sink;

            public RecordingClientProxy(string group, List<SentSignalRMessage> sink)
            {
                _group = group;
                _sink = sink;
            }

            public Task SendCoreAsync(string method, object?[] args, CancellationToken cancellationToken = default)
            {
                _sink.Add(new SentSignalRMessage(_group, method, args));
                return Task.CompletedTask;
            }
        }

        private sealed class FakeGroupManager : IGroupManager
        {
            public List<string> AddedGroups { get; } = new();

            public Task AddToGroupAsync(string connectionId, string groupName, CancellationToken cancellationToken = default)
            {
                AddedGroups.Add(groupName);
                return Task.CompletedTask;
            }

            public Task RemoveFromGroupAsync(string connectionId, string groupName, CancellationToken cancellationToken = default) =>
                Task.CompletedTask;
        }

        private sealed class FakeHubCallerClients : IHubCallerClients
        {
            private readonly IClientProxy _caller;
            public FakeHubCallerClients(IClientProxy caller) => _caller = caller;
            public IClientProxy Caller => _caller;
            public IClientProxy Others => throw new NotSupportedException();
            public IClientProxy OthersInGroup(string groupName) => throw new NotSupportedException();
            public IClientProxy All => throw new NotSupportedException();
            public IClientProxy AllExcept(IReadOnlyList<string> excludedConnectionIds) => throw new NotSupportedException();
            public IClientProxy Client(string connectionId) => throw new NotSupportedException();
            public IClientProxy Clients(IReadOnlyList<string> connectionIds) => throw new NotSupportedException();
            public IClientProxy Group(string groupName) => throw new NotSupportedException();
            public IClientProxy GroupExcept(string groupName, IReadOnlyList<string> excludedConnectionIds) => throw new NotSupportedException();
            public IClientProxy Groups(IReadOnlyList<string> groupNames) => throw new NotSupportedException();
            public IClientProxy User(string userId) => throw new NotSupportedException();
            public IClientProxy Users(IReadOnlyList<string> userIds) => throw new NotSupportedException();
        }

        private sealed class FakeHubCallerContext : HubCallerContext
        {
            private readonly string _connectionId;
            private readonly ClaimsPrincipal _user;
            private readonly Dictionary<object, object?> _items = new();
            private readonly IFeatureCollection _features = new FeatureCollection();

            public FakeHubCallerContext(string connectionId, ClaimsPrincipal user)
            {
                _connectionId = connectionId;
                _user = user;
            }

            public override string ConnectionId => _connectionId;
            public override string? UserIdentifier => _user.FindFirst("sub")?.Value;
            public override ClaimsPrincipal? User => _user;
            public override IDictionary<object, object?> Items => _items;
            public override IFeatureCollection Features => _features;
            public override CancellationToken ConnectionAborted => CancellationToken.None;
            public override void Abort() { }
        }

        private sealed class PagoRepositorioSpy : IRepositorioAD<Pago>
        {
            private readonly IRepositorioAD<Pago> _inner;
            private readonly bool _forzarErrorPrimero;

            public bool EjecutarPrimeroLlamado { get; private set; }
            public bool EjecutarConsultaLlamado { get; private set; }

            public PagoRepositorioSpy(IRepositorioAD<Pago> inner, bool forzarErrorPrimero = false)
            {
                _inner = inner;
                _forzarErrorPrimero = forzarErrorPrimero;
            }

            public Task<Result<Pago>> InsertarAsync(Pago objEntidad) => _inner.InsertarAsync(objEntidad);
            public Task<Result<Pago>> ModificarAsync(Pago objEntidad) => _inner.ModificarAsync(objEntidad);
            public Task<Result<bool>> EliminarAsync(Pago objEntidad) => _inner.EliminarAsync(objEntidad);
            public void AplicarRowVersionOriginal(Pago objEntidad, byte[] rowVersion) => _inner.AplicarRowVersionOriginal(objEntidad, rowVersion);
            public Task<Result<IEnumerable<Pago>>> ListarAsync(List<string>? objIncludes = null) => _inner.ListarAsync(objIncludes);
            public Task<Result<IEnumerable<Pago>>> BuscarAsync(Expression<Func<Pago, bool>> objPredicado, List<string>? objIncludes = null) => _inner.BuscarAsync(objPredicado, objIncludes);
            public Task<Result<Pago?>> ObtenerEntidadAsync(Expression<Func<Pago, bool>> objPredicado, List<string>? objIncludes = null) => _inner.ObtenerEntidadAsync(objPredicado, objIncludes);
            public Task<Result<int?>> ContarAsync(Expression<Func<Pago, bool>> objPredicado, List<string>? objIncludes = null) => _inner.ContarAsync(objPredicado, objIncludes);
            public IQueryable<Pago> ObtenerQueryable(bool tracking = false) => _inner.ObtenerQueryable(tracking);

            public Task<Result<List<TResult>>> EjecutarConsultaAsync<TResult>(
                Func<IQueryable<Pago>, IQueryable<TResult>> consulta, bool tracking = false)
            {
                EjecutarConsultaLlamado = true;
                return _inner.EjecutarConsultaAsync(consulta, tracking);
            }

            public Task<Result<TResult?>> EjecutarPrimeroAsync<TResult>(
                Func<IQueryable<Pago>, IQueryable<TResult>> consulta, bool tracking = false)
            {
                EjecutarPrimeroLlamado = true;
                if (_forzarErrorPrimero)
                    return Task.FromResult(Result<TResult?>.Fail("Error simulado de base de datos.", 500));

                return _inner.EjecutarPrimeroAsync(consulta, tracking);
            }
        }

        private sealed class UnidadTrabajoSpy : IUnidadTrabajoEF
        {
            private readonly IUnidadTrabajoEF _inner;
            private readonly IRepositorioAD<Pago>? _pagoOverride;

            public UnidadTrabajoSpy(IUnidadTrabajoEF inner, IRepositorioAD<Pago>? pagoOverride = null)
            {
                _inner = inner;
                _pagoOverride = pagoOverride;
            }

            public IRepositorioAD<TiposHabitacion> TTipoHabitacion => _inner.TTipoHabitacion;
            public IRepositorioAD<Habitacione> THabitacion => _inner.THabitacion;
            public IRepositorioAD<Cliente> TCliente => _inner.TCliente;
            public IRepositorioAD<Reservacione> TReservacion => _inner.TReservacion;
            public IRepositorioAD<Pago> TPago => _pagoOverride ?? _inner.TPago;
            public IRepositorioAD<CategoriasPlatillo> TCategoriaPlatillo => _inner.TCategoriaPlatillo;
            public IRepositorioAD<Platillo> TPlatillo => _inner.TPlatillo;
            public IRepositorioAD<PedidosRestaurante> TPedidoRestaurante => _inner.TPedidoRestaurante;
            public IRepositorioAD<DetallePedido> TDetallePedido => _inner.TDetallePedido;
            public IRepositorioAD<Usuario> TUsuario => _inner.TUsuario;
            public int Completar() => _inner.Completar();
            public Task<int> CompletarAsync() => _inner.CompletarAsync();
            public void EmpezarTransaccion(System.Data.IsolationLevel isolationLevel = System.Data.IsolationLevel.ReadCommitted) => _inner.EmpezarTransaccion(isolationLevel);
            public Task EmpezarTransaccionAsync(System.Data.IsolationLevel isolationLevel = System.Data.IsolationLevel.ReadCommitted) => _inner.EmpezarTransaccionAsync(isolationLevel);
            public void CompletarTran() => _inner.CompletarTran();
            public Task CompletarTranAsync() => _inner.CompletarTranAsync();
            public void Rollback() => _inner.Rollback();
            public Task RollbackAsync() => _inner.RollbackAsync();
            public void DiscardChanges() => _inner.DiscardChanges();
            public void CerrarConexion() => _inner.CerrarConexion();
            public Task<bool> PuedeConectarAsync() => _inner.PuedeConectarAsync();
            public void Dispose() { }
            public ValueTask DisposeAsync() => ValueTask.CompletedTask;
        }
    }
}
