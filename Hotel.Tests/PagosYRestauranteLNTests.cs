using System.Data;
using System.Linq.Expressions;
using Hotel.Dominio.Entidades;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Dominio.Enums;
using Hotel.Dominio.InterfazAD;
using Hotel.LogicaNegocio.Implementaciones;
using Hotel.Tests.Infraestructura;
using Hotel.Utilitario;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Hotel.Tests
{
    public class PagosYRestauranteLNTests
    {
        private static PagoLN CrearPagoLn(HotelTestFixture fixture, IUnidadTrabajoEF? uow = null) =>
            new(uow ?? fixture.UnidadTrabajo, fixture.Mapper, fixture.Reloj);

        private static RestauranteLN CrearRestauranteLn(HotelTestFixture fixture, IUnidadTrabajoEF? uow = null) =>
            new(uow ?? fixture.UnidadTrabajo, fixture.Mapper, fixture.Reloj, fixture.Opciones);

        private static async Task<Reservacione> InsertarReservacionDirectaAsync(
            HotelTestFixture fixture,
            int clienteId,
            int habitacionId,
            DateOnly fechaInicio,
            DateOnly fechaFin,
            string estado,
            decimal costoTotal = 300.00m,
            decimal montoAnticipo = 90.00m,
            decimal ajustesCheckOut = 0m,
            string? codigo = null)
        {
            var reserva = new Reservacione
            {
                Codigo = codigo ?? $"RES-TEST-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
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
                MontoAnticipoRequerido = montoAnticipo,
                FechaCheckInReal = estado is EstadoReservacion.EnCurso or EstadoReservacion.Completada
                    ? fixture.Reloj.UtcNow.AddHours(-2)
                    : null,
                FechaCheckOutReal = estado == EstadoReservacion.Completada
                    ? fixture.Reloj.UtcNow.AddMinutes(-10)
                    : null,
                FechaCreacion = fixture.Reloj.UtcNow
            };

            fixture.Context.Reservaciones.Add(reserva);
            await fixture.Context.SaveChangesAsync();
            fixture.Context.ChangeTracker.Clear();
            return reserva;
        }

        [Fact]
        public async Task Pago_MontoSubCentavo0001_Retorna400_YTarjetaSinReferenciaRetorna400()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var pagoLn = CrearPagoLn(fixture);

            var cliente = await fixture.Context.Clientes.AsNoTracking().FirstAsync();
            var hab = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync(h => h.Numero == "101");
            DateOnly hoy = fixture.Reloj.HoyHotel;

            var reserva = await InsertarReservacionDirectaAsync(
                fixture, cliente.Id, hab.Id, hoy, hoy.AddDays(2), EstadoReservacion.PendientePago, 200m, 60m);

            // Monto sub-centavo ($0.001 -> redondea a $0.00) debe ser rechazado con 400
            var resSubCentavo = await pagoLn.RegistrarPagoAsync(new ETPago
            {
                ReservacionId = reserva.Id,
                Monto = 0.001m,
                MetodoPago = MetodoPagoConst.Efectivo,
                TipoComprobante = TipoComprobanteConst.Recibo
            });
            Assert.False(resSubCentavo.Success);
            Assert.Equal(400, resSubCentavo.StatusCode);

            // Monto excesivo (> 50,000,000) -> 400
            var resExcesivo = await pagoLn.RegistrarPagoAsync(new ETPago
            {
                ReservacionId = reserva.Id,
                Monto = 50_000_000.01m,
                MetodoPago = MetodoPagoConst.Efectivo,
                TipoComprobante = TipoComprobanteConst.Recibo
            });
            Assert.False(resExcesivo.Success);
            Assert.Equal(400, resExcesivo.StatusCode);

            // Tarjeta de crédito sin referencia -> 400
            var resTarjetaSinRef = await pagoLn.RegistrarPagoAsync(new ETPago
            {
                ReservacionId = reserva.Id,
                Monto = 60.00m,
                MetodoPago = MetodoPagoConst.TarjetaCredito,
                ReferenciaTransaccion = "   ",
                TipoComprobante = TipoComprobanteConst.Recibo
            });
            Assert.False(resTarjetaSinRef.Success);
            Assert.Equal(400, resTarjetaSinRef.StatusCode);

            // Transferencia bancaria sin referencia -> 400
            var resTransferSinRef = await pagoLn.RegistrarPagoAsync(new ETPago
            {
                ReservacionId = reserva.Id,
                Monto = 60.00m,
                MetodoPago = MetodoPagoConst.TransferenciaBancaria,
                ReferenciaTransaccion = null,
                TipoComprobante = TipoComprobanteConst.Recibo
            });
            Assert.False(resTransferSinRef.Success);
            Assert.Equal(400, resTransferSinRef.StatusCode);

            // Longitudes excesivas en NumeroComprobante (> 40) y Notas (> 250) -> 400
            var resCompLargo = await pagoLn.RegistrarPagoAsync(new ETPago
            {
                ReservacionId = reserva.Id,
                Monto = 60.00m,
                MetodoPago = MetodoPagoConst.Efectivo,
                NumeroComprobante = new string('X', 41)
            });
            Assert.False(resCompLargo.Success);
            Assert.Equal(400, resCompLargo.StatusCode);

            var resNotasLargas = await pagoLn.RegistrarPagoAsync(new ETPago
            {
                ReservacionId = reserva.Id,
                Monto = 60.00m,
                MetodoPago = MetodoPagoConst.Efectivo,
                Notas = new string('N', 251)
            });
            Assert.False(resNotasLargas.Success);
            Assert.Equal(400, resNotasLargas.StatusCode);

            Assert.Equal(0, await fixture.Context.Pagos.CountAsync());
        }

        [Fact]
        public async Task Pago_SobreReservaCompletadaOCancelada_Retorna400_YClienteEfectivoRetorna403()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var pagoLn = CrearPagoLn(fixture);

            var cliente = await fixture.Context.Clientes.AsNoTracking().FirstAsync();
            var hab101 = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync(h => h.Numero == "101");
            var hab201 = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync(h => h.Numero == "201");
            var hab301 = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync(h => h.Numero == "301");
            DateOnly hoy = fixture.Reloj.HoyHotel;

            var resCompletada = await InsertarReservacionDirectaAsync(
                fixture, cliente.Id, hab101.Id, hoy.AddDays(-2), hoy, EstadoReservacion.Completada, 200m, 60m);
            var resCancelada = await InsertarReservacionDirectaAsync(
                fixture, cliente.Id, hab201.Id, hoy.AddDays(1), hoy.AddDays(3), EstadoReservacion.Cancelada, 200m, 60m);
            var resPendiente = await InsertarReservacionDirectaAsync(
                fixture, cliente.Id, hab301.Id, hoy.AddDays(1), hoy.AddDays(3), EstadoReservacion.PendientePago, 200m, 60m);

            var pagoCompletada = await pagoLn.RegistrarPagoAsync(new ETPago
            {
                ReservacionId = resCompletada.Id,
                Monto = 50.00m,
                MetodoPago = MetodoPagoConst.TarjetaCredito,
                ReferenciaTransaccion = "AUTH-COMP-01"
            });
            Assert.False(pagoCompletada.Success);
            Assert.Equal(400, pagoCompletada.StatusCode);

            var pagoCancelada = await pagoLn.RegistrarPagoAsync(new ETPago
            {
                ReservacionId = resCancelada.Id,
                Monto = 50.00m,
                MetodoPago = MetodoPagoConst.TarjetaDebito,
                ReferenciaTransaccion = "AUTH-CANC-01"
            });
            Assert.False(pagoCancelada.Success);
            Assert.Equal(400, pagoCancelada.StatusCode);

            // Cliente remoto intentando pagar en Efectivo -> 403 Forbidden
            var pagoClienteEfectivo = await pagoLn.RegistrarPagoAsync(
                new ETPago
                {
                    ReservacionId = resPendiente.Id,
                    Monto = 60.00m,
                    MetodoPago = MetodoPagoConst.Efectivo
                },
                permitirEfectivo: false);
            Assert.False(pagoClienteEfectivo.Success);
            Assert.Equal(403, pagoClienteEfectivo.StatusCode);

            // Sobrepago mayor al saldo pendiente -> 400
            var sobrepago = await pagoLn.RegistrarPagoAsync(new ETPago
            {
                ReservacionId = resPendiente.Id,
                Monto = 200.01m,
                MetodoPago = MetodoPagoConst.TarjetaCredito,
                ReferenciaTransaccion = "AUTH-OVER-01"
            });
            Assert.False(sobrepago.Success);
            Assert.Equal(400, sobrepago.StatusCode);

            Assert.Equal(0, await fixture.Context.Pagos.CountAsync());
        }

        [Fact]
        public async Task Pago_AutoConfirmaReservaValidaYSincronizaHabitacionSoloSiIniciaHoy_YEmiteComprobanteDetallado()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var pagoLn = CrearPagoLn(fixture);
            var restLn = CrearRestauranteLn(fixture);

            var cliente = await fixture.Context.Clientes.AsNoTracking().FirstAsync(c => c.NumeroDocumento == "1-1111-1111");
            var hab101 = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync(h => h.Numero == "101");
            var hab201 = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync(h => h.Numero == "201");
            var platillo = await fixture.Context.Platillos.AsNoTracking().FirstAsync(p => p.Nombre == "Ceviche de Corvina");
            DateOnly hoy = fixture.Reloj.HoyHotel;

            // 1. Reserva FUTURA en PendientePago -> pago cubre anticipo -> auto-confirma pero habitación sigue Disponible
            var reservaFutura = await InsertarReservacionDirectaAsync(
                fixture, cliente.Id, hab101.Id, hoy.AddDays(4), hoy.AddDays(6), EstadoReservacion.PendientePago, 300.00m, 90.00m);

            var pagoFuturo = await pagoLn.RegistrarPagoAsync(new ETPago
            {
                ReservacionId = reservaFutura.Id,
                Monto = 100.00m,
                MetodoPago = MetodoPagoConst.TarjetaCredito,
                ReferenciaTransaccion = "AUTH-FUT-100",
                TipoComprobante = TipoComprobanteConst.Recibo
            });
            Assert.True(pagoFuturo.Success, pagoFuturo.Error);
            Assert.Equal(201, pagoFuturo.StatusCode);

            var reservaFuturaDb = await fixture.Context.Reservaciones.AsNoTracking().FirstAsync(r => r.Id == reservaFutura.Id);
            var hab101Db = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync(h => h.Id == hab101.Id);
            Assert.Equal(EstadoReservacion.Confirmada, reservaFuturaDb.Estado);
            Assert.Equal(EstadoHabitacion.Disponible, hab101Db.EstadoOperativo);

            // 2. Reserva que INICIA HOY en PendientePago -> pago cubre anticipo -> auto-confirma Y marca habitación Reservada
            var reservaHoy = await InsertarReservacionDirectaAsync(
                fixture, cliente.Id, hab201.Id, hoy, hoy.AddDays(3), EstadoReservacion.PendientePago, 450.00m, 135.00m, ajustesCheckOut: 10.00m);

            var pagoHoy = await pagoLn.RegistrarPagoAsync(new ETPago
            {
                ReservacionId = reservaHoy.Id,
                Monto = 150.00m,
                MetodoPago = MetodoPagoConst.TransferenciaBancaria,
                ReferenciaTransaccion = "SINPE-HOY-001",
                TipoComprobante = TipoComprobanteConst.Factura,
                Notas = "Anticipo inicial"
            });
            Assert.True(pagoHoy.Success, pagoHoy.Error);
            Assert.Equal(201, pagoHoy.StatusCode);

            var reservaHoyDb = await fixture.Context.Reservaciones.AsNoTracking().FirstAsync(r => r.Id == reservaHoy.Id);
            var hab201Db = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync(h => h.Id == hab201.Id);
            Assert.Equal(EstadoReservacion.Confirmada, reservaHoyDb.Estado);
            Assert.Equal(EstadoHabitacion.Reservada, hab201Db.EstadoOperativo);

            // 3. Simular estadía EnCurso con 1 pedido activo ($33 con room service) y 1 pedido cancelado (no debe sumar)
            var resTracking = await fixture.Context.Reservaciones.FirstAsync(r => r.Id == reservaHoy.Id);
            resTracking.Estado = EstadoReservacion.EnCurso;
            await fixture.Context.SaveChangesAsync();
            fixture.Context.ChangeTracker.Clear();

            var pedidoActivo = await restLn.CrearPedidoAsync(new CrearPedidoRestauranteRequestDTO
            {
                ReservacionId = reservaHoy.Id,
                FechaHoraDeseada = fixture.Reloj.UtcNow.AddMinutes(10),
                EsRoomService = true,
                Items = [new CrearPedidoItemDTO { PlatilloId = platillo.Id, Cantidad = 2 }] // 2 * 15 = 30 + 3 recargo = 33
            });
            Assert.True(pedidoActivo.Success, pedidoActivo.Error);

            var pedidoCancelado = await restLn.CrearPedidoAsync(new CrearPedidoRestauranteRequestDTO
            {
                ReservacionId = reservaHoy.Id,
                FechaHoraDeseada = fixture.Reloj.UtcNow.AddMinutes(15),
                EsRoomService = false,
                NumeroMesa = "M-4",
                Items = [new CrearPedidoItemDTO { PlatilloId = platillo.Id, Cantidad = 1 }]
            });
            Assert.True(pedidoCancelado.Success, pedidoCancelado.Error);
            var cancelRes = await restLn.CancelarPedidoAsync(pedidoCancelado.Data!.Id);
            Assert.True(cancelRes.Success, cancelRes.Error);

            // Emitir comprobante detallado del pago
            var compRes = await pagoLn.ObtenerComprobanteAsync(pagoHoy.Data!.Id);
            Assert.True(compRes.Success, compRes.Error);
            Assert.Equal(200, compRes.StatusCode);

            ComprobantePagoDTO comp = compRes.Data!;
            Assert.Equal(pagoHoy.Data.Id, comp.Pago.Id);
            Assert.Equal(reservaHoy.Id, comp.ReservacionId);
            Assert.Equal(reservaHoy.Codigo, comp.CodigoReservacion);
            Assert.Equal("Carlos Solís", comp.ClienteNombre);
            Assert.Equal("Cedula: 1-1111-1111", comp.ClienteDocumento);
            Assert.Equal("201", comp.HabitacionNumero);
            Assert.Equal(450.00m, comp.CostoHospedaje);
            Assert.Equal(33.00m, comp.TotalRestaurante);
            Assert.Equal(10.00m, comp.AjustesCheckOut);
            Assert.Equal(493.00m, comp.TotalGeneral);
            Assert.Equal(150.00m, comp.TotalPagadoAcumulado);
            Assert.Equal(343.00m, comp.SaldoRestante);
            Assert.Single(comp.ConsumosRestaurante);
            Assert.Equal(pedidoActivo.Data!.Id, comp.ConsumosRestaurante[0].Id);
            Assert.Single(comp.ConsumosRestaurante[0].Detalles);
            Assert.Equal(2, comp.ConsumosRestaurante[0].Detalles[0].Cantidad);

            // Comprobante inexistente -> 404
            var noExiste = await pagoLn.ObtenerComprobanteAsync(999_999);
            Assert.False(noExiste.Success);
            Assert.Equal(404, noExiste.StatusCode);
        }

        [Fact]
        public async Task Pago_BloqueaAutoConfirmacionSiHabitacionPasoAMantenimiento()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var pagoLn = CrearPagoLn(fixture);

            var cliente = await fixture.Context.Clientes.AsNoTracking().FirstAsync();
            var hab101 = await fixture.Context.Habitaciones.FirstAsync(h => h.Numero == "101");
            DateOnly hoy = fixture.Reloj.HoyHotel;

            var reserva = await InsertarReservacionDirectaAsync(
                fixture, cliente.Id, hab101.Id, hoy, hoy.AddDays(2), EstadoReservacion.PendientePago, 200.00m, 60.00m);

            // La habitación pasa a EnMantenimiento antes del pago que auto-confirmaría
            var habReload = await fixture.Context.Habitaciones.FirstAsync(h => h.Id == hab101.Id);
            habReload.EstadoOperativo = EstadoHabitacion.EnMantenimiento;
            await fixture.Context.SaveChangesAsync();
            fixture.Context.ChangeTracker.Clear();

            var resPago = await pagoLn.RegistrarPagoAsync(new ETPago
            {
                ReservacionId = reserva.Id,
                Monto = 60.00m,
                MetodoPago = MetodoPagoConst.TarjetaCredito,
                ReferenciaTransaccion = "AUTH-MANT-01"
            });

            Assert.False(resPago.Success);
            Assert.Equal(409, resPago.StatusCode);

            // Rollback atómico: ningún pago persistido y la reserva sigue PendientePago
            Assert.Equal(0, await fixture.Context.Pagos.CountAsync());
            var reservaDb = await fixture.Context.Reservaciones.AsNoTracking().FirstAsync(r => r.Id == reserva.Id);
            Assert.Equal(EstadoReservacion.PendientePago, reservaDb.Estado);
        }

        [Fact]
        public async Task Pago_ComprobanteDuplicado_Retorna409_YRollbackAtomicoSiFallaModificarReserva()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var pagoLn = CrearPagoLn(fixture);

            var cliente = await fixture.Context.Clientes.AsNoTracking().FirstAsync();
            var hab = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync(h => h.Numero == "101");
            DateOnly hoy = fixture.Reloj.HoyHotel;

            var reserva = await InsertarReservacionDirectaAsync(
                fixture, cliente.Id, hab.Id, hoy, hoy.AddDays(2), EstadoReservacion.Confirmada, 300.00m, 90.00m);

            var pago1 = await pagoLn.RegistrarPagoAsync(new ETPago
            {
                ReservacionId = reserva.Id,
                Monto = 50.00m,
                MetodoPago = MetodoPagoConst.Efectivo,
                NumeroComprobante = "REC-UNICO-001"
            });
            Assert.True(pago1.Success, pago1.Error);

            // Mismo número de comprobante (incluso con distinta capitalización) -> 409 Conflict
            var pagoDup = await pagoLn.RegistrarPagoAsync(new ETPago
            {
                ReservacionId = reserva.Id,
                Monto = 50.00m,
                MetodoPago = MetodoPagoConst.Efectivo,
                NumeroComprobante = "rec-unico-001"
            });
            Assert.False(pagoDup.Success);
            Assert.Equal(409, pagoDup.StatusCode);
            Assert.Equal(1, await fixture.Context.Pagos.CountAsync());

            // Simular fallo de ModificarAsync en Reservacion durante auto-confirmación -> Rollback total del pago
            var hab201 = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync(h => h.Numero == "201");
            var reservaPend = await InsertarReservacionDirectaAsync(
                fixture, cliente.Id, hab201.Id, hoy, hoy.AddDays(2), EstadoReservacion.PendientePago, 200.00m, 60.00m);

            var uowFalla = new UowConFalloModificarReserva(fixture.UnidadTrabajo);
            var pagoLnFalla = CrearPagoLn(fixture, uowFalla);

            var resFallo = await pagoLnFalla.RegistrarPagoAsync(new ETPago
            {
                ReservacionId = reservaPend.Id,
                Monto = 60.00m,
                MetodoPago = MetodoPagoConst.Efectivo
            });
            Assert.False(resFallo.Success);
            Assert.Equal(409, resFallo.StatusCode);
            Assert.Equal(0, await fixture.Context.Pagos.CountAsync(p => p.ReservacionId == reservaPend.Id));
            var reservaPendDb = await fixture.Context.Reservaciones.AsNoTracking().FirstAsync(r => r.Id == reservaPend.Id);
            Assert.Equal(EstadoReservacion.PendientePago, reservaPendDb.Estado);
        }

        [Fact]
        public async Task Restaurante_DesactivarCategoriaConPlatillosActivos_Retorna409SinMigrarNiDesactivarHijos()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var restLn = CrearRestauranteLn(fixture);

            var catEntradas = await fixture.Context.CategoriasPlatillos.AsNoTracking()
                .FirstAsync(c => c.Nombre == "Entradas");
            var cevicheAntes = await fixture.Context.Platillos.AsNoTracking()
                .FirstAsync(p => p.CategoriaId == catEntradas.Id);

            // 1. Vía DesactivarCategoriaAsync -> 409 Conflict
            var resDesactivar = await restLn.DesactivarCategoriaAsync(catEntradas.Id);
            Assert.False(resDesactivar.Success);
            Assert.Equal(409, resDesactivar.StatusCode);

            // 2. Vía GuardarCategoriaAsync con Activo = false -> 409 Conflict
            var resGuardarInactiva = await restLn.GuardarCategoriaAsync(new ETCategoriaPlatillo
            {
                Id = catEntradas.Id,
                Nombre = catEntradas.Nombre,
                Descripcion = catEntradas.Descripcion,
                Activo = false
            });
            Assert.False(resGuardarInactiva.Success);
            Assert.Equal(409, resGuardarInactiva.StatusCode);

            // Verificar que la categoría sigue activa y el platillo hijo NO fue migrado ni desactivado
            var catDb = await fixture.Context.CategoriasPlatillos.AsNoTracking().FirstAsync(c => c.Id == catEntradas.Id);
            var cevicheDb = await fixture.Context.Platillos.AsNoTracking().FirstAsync(p => p.Id == cevicheAntes.Id);
            Assert.True(catDb.Activo);
            Assert.True(cevicheDb.Activo);
            Assert.Equal(catEntradas.Id, cevicheDb.CategoriaId);

            // 3. También validar nombre duplicado al editar categoría -> 409
            var catFuertes = await fixture.Context.CategoriasPlatillos.AsNoTracking()
                .FirstAsync(c => c.Nombre == "Platos Fuertes");
            var resDupEdit = await restLn.GuardarCategoriaAsync(new ETCategoriaPlatillo
            {
                Id = catEntradas.Id,
                Nombre = "platos fuertes",
                Activo = true
            });
            Assert.False(resDupEdit.Success);
            Assert.Equal(409, resDupEdit.StatusCode);

            // 4. Si se desactivan primero sus platillos (sin comandas abiertas), ahora SÍ permite desactivar categoría
            var desactivarPlat = await restLn.DesactivarPlatilloAsync(cevicheAntes.Id);
            Assert.True(desactivarPlat.Success, desactivarPlat.Error);

            var resDesactivarOk = await restLn.DesactivarCategoriaAsync(catEntradas.Id);
            Assert.True(resDesactivarOk.Success, resDesactivarOk.Error);
            var catFinal = await fixture.Context.CategoriasPlatillos.AsNoTracking().FirstAsync(c => c.Id == catEntradas.Id);
            Assert.False(catFinal.Activo);
        }

        [Fact]
        public async Task Restaurante_DesactivarPlatilloEnComandaAbierta_Retorna409SugiriendoMarcarNoDisponible()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var restLn = CrearRestauranteLn(fixture);

            var cliente = await fixture.Context.Clientes.AsNoTracking().FirstAsync();
            var hab = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync(h => h.Numero == "101");
            var platillo = await fixture.Context.Platillos.AsNoTracking().FirstAsync(p => p.Nombre == "Ceviche de Corvina");
            DateOnly hoy = fixture.Reloj.HoyHotel;

            var reserva = await InsertarReservacionDirectaAsync(
                fixture, cliente.Id, hab.Id, hoy, hoy.AddDays(2), EstadoReservacion.EnCurso);

            var pedido = await restLn.CrearPedidoAsync(new CrearPedidoRestauranteRequestDTO
            {
                ReservacionId = reserva.Id,
                FechaHoraDeseada = fixture.Reloj.UtcNow.AddMinutes(10),
                EsRoomService = false,
                NumeroMesa = "M-1",
                Items = [new CrearPedidoItemDTO { PlatilloId = platillo.Id, Cantidad = 1 }]
            });
            Assert.True(pedido.Success, pedido.Error);

            // Intentar desactivar platillo con comanda abierta (Recibido) -> 409 sugiriendo Disponible = false
            var resDesactivar = await restLn.DesactivarPlatilloAsync(platillo.Id);
            Assert.False(resDesactivar.Success);
            Assert.Equal(409, resDesactivar.StatusCode);
            Assert.Contains("Disponible", resDesactivar.Error, StringComparison.OrdinalIgnoreCase);

            var platDb = await fixture.Context.Platillos.AsNoTracking().FirstAsync(p => p.Id == platillo.Id);
            Assert.True(platDb.Activo);

            // Marcar Disponible = false (manteniendo Activo = true) SÍ es permitido
            var resNoDisp = await restLn.GuardarPlatilloAsync(new ETPlatillo
            {
                Id = platillo.Id,
                CategoriaId = platillo.CategoriaId,
                Nombre = platillo.Nombre,
                Descripcion = platillo.Descripcion,
                Precio = platillo.Precio,
                TiempoPreparacionMinutos = platillo.TiempoPreparacionMinutos,
                Disponible = false,
                Activo = true
            });
            Assert.True(resNoDisp.Success, resNoDisp.Error);
            Assert.False(resNoDisp.Data!.Disponible);
            Assert.True(resNoDisp.Data.Activo);

            // Una vez entregado el pedido (comanda cerrada), ya permite desactivar el platillo
            Assert.True((await restLn.CambiarEstadoPedidoAsync(pedido.Data!.Id, EstadoPedidoConst.EnCocina)).Success);
            Assert.True((await restLn.CambiarEstadoPedidoAsync(pedido.Data.Id, EstadoPedidoConst.Entregado)).Success);

            var resDesactivarOk = await restLn.DesactivarPlatilloAsync(platillo.Id);
            Assert.True(resDesactivarOk.Success, resDesactivarOk.Error);
        }

        [Fact]
        public async Task Restaurante_CrearPedido_AgrupaPlatillosRepetidos_YBloqueaCategoriaInactiva()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var restLn = CrearRestauranteLn(fixture);

            var cliente = await fixture.Context.Clientes.AsNoTracking().FirstAsync();
            var hab = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync(h => h.Numero == "101");
            var ceviche = await fixture.Context.Platillos.AsNoTracking().FirstAsync(p => p.Nombre == "Ceviche de Corvina");
            var salmon = await fixture.Context.Platillos.AsNoTracking().FirstAsync(p => p.Nombre == "Salmón a la Parrilla");
            DateOnly hoy = fixture.Reloj.HoyHotel;

            var reserva = await InsertarReservacionDirectaAsync(
                fixture, cliente.Id, hab.Id, hoy, hoy.AddDays(2), EstadoReservacion.EnCurso);

            // 1. Repetir PlatilloId en Items -> se agrupa en una sola línea de DetallePedido
            var resPedido = await restLn.CrearPedidoAsync(new CrearPedidoRestauranteRequestDTO
            {
                ReservacionId = reserva.Id,
                FechaHoraDeseada = fixture.Reloj.UtcNow.AddMinutes(10),
                EsRoomService = true,
                Items =
                [
                    new CrearPedidoItemDTO { PlatilloId = ceviche.Id, Cantidad = 2 },
                    new CrearPedidoItemDTO { PlatilloId = ceviche.Id, Cantidad = 3 },
                    new CrearPedidoItemDTO { PlatilloId = salmon.Id, Cantidad = 1 }
                ]
            });

            Assert.True(resPedido.Success, resPedido.Error);
            Assert.Equal(201, resPedido.StatusCode);
            Assert.Equal(2, resPedido.Data!.Detalles.Count);
            var lineaCeviche = resPedido.Data.Detalles.First(d => d.PlatilloId == ceviche.Id);
            Assert.Equal(5, lineaCeviche.Cantidad);
            Assert.Equal(75.00m, lineaCeviche.Subtotal);
            Assert.Equal(103.00m, resPedido.Data.Subtotal); // 75 + 28
            Assert.Equal(10.30m, resPedido.Data.RecargoServicio); // 10%
            Assert.Equal(113.30m, resPedido.Data.Total);

            // Verificar que ObtenerPedidoPorIdAsync devuelve el mismo pedido proyectado
            var porIdRes = await restLn.ObtenerPedidoPorIdAsync(resPedido.Data.Id);
            Assert.True(porIdRes.Success, porIdRes.Error);
            Assert.Equal(resPedido.Data.Id, porIdRes.Data!.Id);
            Assert.Equal(2, porIdRes.Data.Detalles.Count);

            // Cantidad combinada > 50 -> 400
            var resCantidadExcedida = await restLn.CrearPedidoAsync(new CrearPedidoRestauranteRequestDTO
            {
                ReservacionId = reserva.Id,
                FechaHoraDeseada = fixture.Reloj.UtcNow.AddMinutes(10),
                EsRoomService = true,
                Items =
                [
                    new CrearPedidoItemDTO { PlatilloId = ceviche.Id, Cantidad = 30 },
                    new CrearPedidoItemDTO { PlatilloId = ceviche.Id, Cantidad = 25 }
                ]
            });
            Assert.False(resCantidadExcedida.Success);
            Assert.Equal(400, resCantidadExcedida.StatusCode);

            // 2. Desactivar categoría directamente en BD (simulando legado) -> pedido con platillo de categoría inactiva debe bloquearse
            var catEntradas = await fixture.Context.CategoriasPlatillos.FirstAsync(c => c.Id == ceviche.CategoriaId);
            catEntradas.Activo = false;
            await fixture.Context.SaveChangesAsync();
            fixture.Context.ChangeTracker.Clear();

            var resCatInactiva = await restLn.CrearPedidoAsync(new CrearPedidoRestauranteRequestDTO
            {
                ReservacionId = reserva.Id,
                FechaHoraDeseada = fixture.Reloj.UtcNow.AddMinutes(10),
                EsRoomService = false,
                NumeroMesa = "M-2",
                Items = [new CrearPedidoItemDTO { PlatilloId = ceviche.Id, Cantidad = 1 }]
            });
            Assert.False(resCatInactiva.Success);
            Assert.Equal(400, resCatInactiva.StatusCode);

            // También bloquear crear platillo en categoría inactiva
            var resPlatCatInactiva = await restLn.GuardarPlatilloAsync(new ETPlatillo
            {
                CategoriaId = catEntradas.Id,
                Nombre = "Carpaccio",
                Precio = 18.00m,
                TiempoPreparacionMinutos = 15,
                Disponible = true,
                Activo = true
            });
            Assert.False(resPlatCatInactiva.Success);
            Assert.Equal(409, resPlatCatInactiva.StatusCode);
        }

        [Fact]
        public async Task Restaurante_FechaHoraDeseada_RechazaPasada_FueraDeEstadia_YFueraDeHorario06a23()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            // Reloj inicia en 2026-06-15 10:00 local (16:00 UTC)
            var restLn = CrearRestauranteLn(fixture);

            var cliente = await fixture.Context.Clientes.AsNoTracking().FirstAsync();
            var hab = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync(h => h.Numero == "101");
            var ceviche = await fixture.Context.Platillos.AsNoTracking().FirstAsync(p => p.Nombre == "Ceviche de Corvina");
            DateOnly hoy = fixture.Reloj.HoyHotel; // 2026-06-15

            var reserva = await InsertarReservacionDirectaAsync(
                fixture, cliente.Id, hab.Id, hoy, hoy.AddDays(2), EstadoReservacion.EnCurso); // [2026-06-15, 2026-06-17]

            // 1. Fecha pasada (> 5 min antes de UtcNow) -> 400
            var resPasada = await restLn.CrearPedidoAsync(new CrearPedidoRestauranteRequestDTO
            {
                ReservacionId = reserva.Id,
                FechaHoraDeseada = fixture.Reloj.UtcNow.AddMinutes(-10),
                EsRoomService = true,
                Items = [new CrearPedidoItemDTO { PlatilloId = ceviche.Id, Cantidad = 1 }]
            });
            Assert.False(resPasada.Success);
            Assert.Equal(400, resPasada.StatusCode);

            // 2. Fecha fuera de la estadía (> FechaFin) -> 400
            var fechaFueraEstadiaLocal = new DateTime(2026, 6, 18, 12, 0, 0, DateTimeKind.Unspecified);
            var resFueraEstadia = await restLn.CrearPedidoAsync(new CrearPedidoRestauranteRequestDTO
            {
                ReservacionId = reserva.Id,
                FechaHoraDeseada = fechaFueraEstadiaLocal,
                EsRoomService = true,
                Items = [new CrearPedidoItemDTO { PlatilloId = ceviche.Id, Cantidad = 1 }]
            });
            Assert.False(resFueraEstadia.Success);
            Assert.Equal(400, resFueraEstadia.StatusCode);

            // 3. Fuera de horario del restaurante: 05:30 local (antes de 06:00) -> 400
            var fechaMadrugadaLocal = new DateTime(2026, 6, 16, 5, 30, 0, DateTimeKind.Unspecified);
            var resMadrugada = await restLn.CrearPedidoAsync(new CrearPedidoRestauranteRequestDTO
            {
                ReservacionId = reserva.Id,
                FechaHoraDeseada = fechaMadrugadaLocal,
                EsRoomService = true,
                Items = [new CrearPedidoItemDTO { PlatilloId = ceviche.Id, Cantidad = 1 }]
            });
            Assert.False(resMadrugada.Success);
            Assert.Equal(400, resMadrugada.StatusCode);

            // 4. Fuera de horario del restaurante: 23:15 local (después de 23:00) -> 400
            var fechaNocheLocal = new DateTime(2026, 6, 15, 23, 15, 0, DateTimeKind.Unspecified);
            var resNoche = await restLn.CrearPedidoAsync(new CrearPedidoRestauranteRequestDTO
            {
                ReservacionId = reserva.Id,
                FechaHoraDeseada = fechaNocheLocal,
                EsRoomService = true,
                Items = [new CrearPedidoItemDTO { PlatilloId = ceviche.Id, Cantidad = 1 }]
            });
            Assert.False(resNoche.Success);
            Assert.Equal(400, resNoche.StatusCode);

            // 5. Dentro de límites: 23:00 local (exacto en cierre) y 06:00 local mañana (exacto en apertura) -> 201 OK
            var resExactoCierre = await restLn.CrearPedidoAsync(new CrearPedidoRestauranteRequestDTO
            {
                ReservacionId = reserva.Id,
                FechaHoraDeseada = new DateTime(2026, 6, 15, 23, 0, 0, DateTimeKind.Unspecified),
                EsRoomService = true,
                Items = [new CrearPedidoItemDTO { PlatilloId = ceviche.Id, Cantidad = 1 }]
            });
            Assert.True(resExactoCierre.Success, resExactoCierre.Error);
            Assert.Equal(201, resExactoCierre.StatusCode);

            var resExactoApertura = await restLn.CrearPedidoAsync(new CrearPedidoRestauranteRequestDTO
            {
                ReservacionId = reserva.Id,
                FechaHoraDeseada = new DateTime(2026, 6, 16, 6, 0, 0, DateTimeKind.Unspecified),
                EsRoomService = true,
                Items = [new CrearPedidoItemDTO { PlatilloId = ceviche.Id, Cantidad = 1 }]
            });
            Assert.True(resExactoApertura.Success, resExactoApertura.Error);
            Assert.Equal(201, resExactoApertura.StatusCode);
        }

        [Fact]
        public async Task Restaurante_ModificarOCancelar_BloqueaEnCocina_YBloqueaPedidoProgramadoDentroDe15Min()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            // Reloj inicia en 2026-06-15 10:00 local (16:00 UTC)
            var restLn = CrearRestauranteLn(fixture);

            var cliente = await fixture.Context.Clientes.AsNoTracking().FirstAsync();
            var hab = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync(h => h.Numero == "101");
            var ceviche = await fixture.Context.Platillos.AsNoTracking().FirstAsync(p => p.Nombre == "Ceviche de Corvina");
            var salmon = await fixture.Context.Platillos.AsNoTracking().FirstAsync(p => p.Nombre == "Salmón a la Parrilla");
            DateOnly hoy = fixture.Reloj.HoyHotel;

            var reserva = await InsertarReservacionDirectaAsync(
                fixture, cliente.Id, hab.Id, hoy, hoy.AddDays(2), EstadoReservacion.EnCurso);

            // 1. Pedido inmediato -> pasa a EnCocina -> bloquear Modificar y Cancelar con 409
            var pedidoInmediato = await restLn.CrearPedidoAsync(new CrearPedidoRestauranteRequestDTO
            {
                ReservacionId = reserva.Id,
                FechaHoraDeseada = fixture.Reloj.UtcNow,
                EsRoomService = true,
                Items = [new CrearPedidoItemDTO { PlatilloId = ceviche.Id, Cantidad = 1 }]
            });
            Assert.True(pedidoInmediato.Success, pedidoInmediato.Error);

            var aCocina = await restLn.CambiarEstadoPedidoAsync(pedidoInmediato.Data!.Id, EstadoPedidoConst.EnCocina);
            Assert.True(aCocina.Success, aCocina.Error);

            var modEnCocina = await restLn.ModificarPedidoAsync(pedidoInmediato.Data.Id, new ModificarPedidoRestauranteRequestDTO
            {
                FechaHoraDeseada = fixture.Reloj.UtcNow.AddMinutes(10),
                EsRoomService = true,
                Items = [new CrearPedidoItemDTO { PlatilloId = salmon.Id, Cantidad = 1 }]
            });
            Assert.False(modEnCocina.Success);
            Assert.Equal(409, modEnCocina.StatusCode);

            var cancelEnCocina = await restLn.CancelarPedidoAsync(pedidoInmediato.Data.Id);
            Assert.False(cancelEnCocina.Success);
            Assert.Equal(409, cancelEnCocina.StatusCode);

            // 2. Pedido programado (+2 horas = 12:00 local / 18:00 UTC)
            DateTime deseadaProgramadaUtc = fixture.Reloj.UtcNow.AddHours(2);
            var pedidoProgramado = await restLn.CrearPedidoAsync(new CrearPedidoRestauranteRequestDTO
            {
                ReservacionId = reserva.Id,
                FechaHoraDeseada = deseadaProgramadaUtc,
                EsRoomService = true,
                Items = [new CrearPedidoItemDTO { PlatilloId = ceviche.Id, Cantidad = 1 }]
            });
            Assert.True(pedidoProgramado.Success, pedidoProgramado.Error);

            // Faltando 20 min -> modificación SÍ permitida
            fixture.Reloj.FijarUtc(deseadaProgramadaUtc.AddMinutes(-20));
            var mod20Min = await restLn.ModificarPedidoAsync(pedidoProgramado.Data!.Id, new ModificarPedidoRestauranteRequestDTO
            {
                FechaHoraDeseada = deseadaProgramadaUtc,
                EsRoomService = true,
                Items = [new CrearPedidoItemDTO { PlatilloId = salmon.Id, Cantidad = 2 }]
            });
            Assert.True(mod20Min.Success, mod20Min.Error);
            Assert.Equal(56.00m, mod20Min.Data!.Subtotal);

            // Faltando 10 min (< 15 min) -> bloquear Modificar Y Cancelar con 409
            fixture.Reloj.FijarUtc(deseadaProgramadaUtc.AddMinutes(-10));
            var mod10Min = await restLn.ModificarPedidoAsync(pedidoProgramado.Data.Id, new ModificarPedidoRestauranteRequestDTO
            {
                FechaHoraDeseada = deseadaProgramadaUtc,
                EsRoomService = true,
                Items = [new CrearPedidoItemDTO { PlatilloId = ceviche.Id, Cantidad = 1 }]
            });
            Assert.False(mod10Min.Success);
            Assert.Equal(409, mod10Min.StatusCode);

            var cancel10Min = await restLn.CancelarPedidoAsync(pedidoProgramado.Data.Id);
            Assert.False(cancel10Min.Success);
            Assert.Equal(409, cancel10Min.StatusCode);

            // También vía CambiarEstadoPedidoAsync(..., Cancelado) debe respetar el mismo guard (409)
            var estadoCancel10Min = await restLn.CambiarEstadoPedidoAsync(pedidoProgramado.Data.Id, EstadoPedidoConst.Cancelado);
            Assert.False(estadoCancel10Min.Success);
            Assert.Equal(409, estadoCancel10Min.StatusCode);
        }

        [Fact]
        public async Task Restaurante_RoomServiceExigeEnCaminoAntesDeEntregado_MesaPermiteEnCocinaAEntregado()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var restLn = CrearRestauranteLn(fixture);

            var cliente = await fixture.Context.Clientes.AsNoTracking().FirstAsync();
            var hab = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync(h => h.Numero == "101");
            var ceviche = await fixture.Context.Platillos.AsNoTracking().FirstAsync(p => p.Nombre == "Ceviche de Corvina");
            DateOnly hoy = fixture.Reloj.HoyHotel;

            var reserva = await InsertarReservacionDirectaAsync(
                fixture, cliente.Id, hab.Id, hoy, hoy.AddDays(2), EstadoReservacion.EnCurso);

            // 1. Pedido Room Service: EnCocina -> Entregado DEBE fallar (exige EnCamino)
            var pedidoRs = await restLn.CrearPedidoAsync(new CrearPedidoRestauranteRequestDTO
            {
                ReservacionId = reserva.Id,
                FechaHoraDeseada = fixture.Reloj.UtcNow.AddMinutes(5),
                EsRoomService = true,
                Items = [new CrearPedidoItemDTO { PlatilloId = ceviche.Id, Cantidad = 1 }]
            });
            Assert.True(pedidoRs.Success, pedidoRs.Error);

            // No puede saltar Recibido -> EnCamino ni Recibido -> Entregado
            Assert.False((await restLn.CambiarEstadoPedidoAsync(pedidoRs.Data!.Id, EstadoPedidoConst.EnCamino)).Success);
            Assert.False((await restLn.CambiarEstadoPedidoAsync(pedidoRs.Data.Id, EstadoPedidoConst.Entregado)).Success);

            Assert.True((await restLn.CambiarEstadoPedidoAsync(pedidoRs.Data.Id, EstadoPedidoConst.EnCocina)).Success);

            var saltoRs = await restLn.CambiarEstadoPedidoAsync(pedidoRs.Data.Id, EstadoPedidoConst.Entregado);
            Assert.False(saltoRs.Success);
            Assert.Equal(400, saltoRs.StatusCode);

            // Flujo válido Room Service: EnCocina -> EnCamino -> Entregado
            Assert.True((await restLn.CambiarEstadoPedidoAsync(pedidoRs.Data.Id, EstadoPedidoConst.EnCamino)).Success);
            var entregadoRs = await restLn.CambiarEstadoPedidoAsync(pedidoRs.Data.Id, EstadoPedidoConst.Entregado);
            Assert.True(entregadoRs.Success, entregadoRs.Error);
            Assert.Equal(EstadoPedidoConst.Entregado, entregadoRs.Data!.EstadoPedido);

            // Terminal: Entregado no admite más transiciones
            Assert.False((await restLn.CambiarEstadoPedidoAsync(pedidoRs.Data.Id, EstadoPedidoConst.EnCocina)).Success);

            // 2. Pedido en Mesa (!EsRoomService): EnCocina -> Entregado SÍ permitido
            var pedidoMesa = await restLn.CrearPedidoAsync(new CrearPedidoRestauranteRequestDTO
            {
                ReservacionId = reserva.Id,
                FechaHoraDeseada = fixture.Reloj.UtcNow.AddMinutes(5),
                EsRoomService = false,
                NumeroMesa = "Mesa 7",
                Items = [new CrearPedidoItemDTO { PlatilloId = ceviche.Id, Cantidad = 1 }]
            });
            Assert.True(pedidoMesa.Success, pedidoMesa.Error);
            Assert.Equal(0m, pedidoMesa.Data!.RecargoServicio);
            Assert.Equal("Mesa 7", pedidoMesa.Data.NumeroMesa);

            Assert.True((await restLn.CambiarEstadoPedidoAsync(pedidoMesa.Data.Id, EstadoPedidoConst.EnCocina)).Success);
            var entregadoMesa = await restLn.CambiarEstadoPedidoAsync(pedidoMesa.Data.Id, EstadoPedidoConst.Entregado);
            Assert.True(entregadoMesa.Success, entregadoMesa.Error);
            Assert.Equal(EstadoPedidoConst.Entregado, entregadoMesa.Data!.EstadoPedido);
        }

        [Fact]
        public async Task Restaurante_ListarPedidos_FiltraPorClienteHabitacionYRangoFechasSinDesfaseMedianocheUtc()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var restLn = CrearRestauranteLn(fixture);

            var cliente1 = await fixture.Context.Clientes.AsNoTracking().FirstAsync(c => c.NumeroDocumento == "1-1111-1111");
            var cliente2 = await fixture.Context.Clientes.AsNoTracking().FirstAsync(c => c.NumeroDocumento == "45891234");
            var hab101 = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync(h => h.Numero == "101");
            var hab201 = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync(h => h.Numero == "201");
            var ceviche = await fixture.Context.Platillos.AsNoTracking().FirstAsync(p => p.Nombre == "Ceviche de Corvina");

            // Estadías cubren 2026-06-14 .. 2026-06-18
            var res1 = await InsertarReservacionDirectaAsync(
                fixture, cliente1.Id, hab101.Id, new DateOnly(2026, 6, 14), new DateOnly(2026, 6, 18), EstadoReservacion.EnCurso);
            var res2 = await InsertarReservacionDirectaAsync(
                fixture, cliente2.Id, hab201.Id, new DateOnly(2026, 6, 14), new DateOnly(2026, 6, 18), EstadoReservacion.EnCurso);

            // Pedido A: 2026-06-15 21:30 hora local Costa Rica (UTC-6) = 2026-06-16 03:30 UTC (cruza medianoche UTC!)
            fixture.Reloj.FijarLocal(new DateTime(2026, 6, 15, 21, 30, 0, DateTimeKind.Unspecified));
            var pedidoA = await restLn.CrearPedidoAsync(new CrearPedidoRestauranteRequestDTO
            {
                ReservacionId = res1.Id,
                FechaHoraDeseada = new DateTime(2026, 6, 15, 22, 0, 0, DateTimeKind.Unspecified),
                EsRoomService = true,
                Items = [new CrearPedidoItemDTO { PlatilloId = ceviche.Id, Cantidad = 1 }]
            });
            Assert.True(pedidoA.Success, pedidoA.Error);

            // Pedido B: 2026-06-16 10:00 hora local = 2026-06-16 16:00 UTC (cliente 2, hab 201)
            fixture.Reloj.FijarLocal(new DateTime(2026, 6, 16, 10, 0, 0, DateTimeKind.Unspecified));
            var pedidoB = await restLn.CrearPedidoAsync(new CrearPedidoRestauranteRequestDTO
            {
                ReservacionId = res2.Id,
                FechaHoraDeseada = new DateTime(2026, 6, 16, 10, 30, 0, DateTimeKind.Unspecified),
                EsRoomService = false,
                NumeroMesa = "M-3",
                Items = [new CrearPedidoItemDTO { PlatilloId = ceviche.Id, Cantidad = 2 }]
            });
            Assert.True(pedidoB.Success, pedidoB.Error);

            // Pedido C: 2026-06-17 09:00 hora local (cliente 1, hab 101)
            fixture.Reloj.FijarLocal(new DateTime(2026, 6, 17, 9, 0, 0, DateTimeKind.Unspecified));
            var pedidoC = await restLn.CrearPedidoAsync(new CrearPedidoRestauranteRequestDTO
            {
                ReservacionId = res1.Id,
                FechaHoraDeseada = new DateTime(2026, 6, 17, 9, 30, 0, DateTimeKind.Unspecified),
                EsRoomService = true,
                Items = [new CrearPedidoItemDTO { PlatilloId = ceviche.Id, Cantidad = 1 }]
            });
            Assert.True(pedidoC.Success, pedidoC.Error);

            // 1. Filtrar por fecha exacta = 2026-06-15 -> DEBE encontrar Pedido A (aunque en UTC ya era 2026-06-16 03:30Z!)
            var porFecha15 = await restLn.ListarPedidosAsync(fecha: new DateOnly(2026, 6, 15));
            Assert.True(porFecha15.Success, porFecha15.Error);
            var lista15 = porFecha15.Data!.ToList();
            Assert.Single(lista15);
            Assert.Equal(pedidoA.Data!.Id, lista15[0].Id);

            // 2. Filtrar por fecha exacta = 2026-06-16 -> SOLO Pedido B (NO debe colarse Pedido A)
            var porFecha16 = await restLn.ListarPedidosAsync(fecha: new DateOnly(2026, 6, 16));
            Assert.True(porFecha16.Success, porFecha16.Error);
            var lista16 = porFecha16.Data!.ToList();
            Assert.Single(lista16);
            Assert.Equal(pedidoB.Data!.Id, lista16[0].Id);

            // 3. Filtrar por clienteId = cliente1 y rango [2026-06-15, 2026-06-16] -> SOLO Pedido A
            var porClienteYRango = await restLn.ListarPedidosAsync(
                clienteId: cliente1.Id,
                desde: new DateOnly(2026, 6, 15),
                hasta: new DateOnly(2026, 6, 16));
            Assert.True(porClienteYRango.Success, porClienteYRango.Error);
            var listaClienteRango = porClienteYRango.Data!.ToList();
            Assert.Single(listaClienteRango);
            Assert.Equal(pedidoA.Data.Id, listaClienteRango[0].Id);

            // 4. Filtrar por habitacionId = hab201 -> SOLO Pedido B
            var porHabitacion = await restLn.ListarPedidosAsync(habitacionId: hab201.Id);
            Assert.True(porHabitacion.Success, porHabitacion.Error);
            var listaHab = porHabitacion.Data!.ToList();
            Assert.Single(listaHab);
            Assert.Equal(pedidoB.Data.Id, listaHab[0].Id);

            // 5. Rango invertido (desde > hasta) -> 400
            var rangoInvalido = await restLn.ListarPedidosAsync(
                desde: new DateOnly(2026, 6, 18),
                hasta: new DateOnly(2026, 6, 15));
            Assert.False(rangoInvalido.Success);
            Assert.Equal(400, rangoInvalido.StatusCode);
        }

        [Fact]
        public async Task Restaurante_ValidacionesCatalogoYPlatillos_RechazaPreciosTiemposDuplicadosYComandasAbiertasEnCategoria()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var restLn = CrearRestauranteLn(fixture);

            var catEntradas = await fixture.Context.CategoriasPlatillos.AsNoTracking().FirstAsync(c => c.Nombre == "Entradas");
            var ceviche = await fixture.Context.Platillos.AsNoTracking().FirstAsync(p => p.Nombre == "Ceviche de Corvina");

            // Precio sub-centavo (0.001) y tiempo fuera de rango (0 y 481) -> 400
            Assert.Equal(400, (await restLn.GuardarPlatilloAsync(new ETPlatillo
            {
                CategoriaId = catEntradas.Id,
                Nombre = "Mini Bocadillo",
                Precio = 0.001m,
                TiempoPreparacionMinutos = 10
            })).StatusCode);

            Assert.Equal(400, (await restLn.GuardarPlatilloAsync(new ETPlatillo
            {
                CategoriaId = catEntradas.Id,
                Nombre = "Sopa Instantánea",
                Precio = 10.00m,
                TiempoPreparacionMinutos = 0
            })).StatusCode);

            Assert.Equal(400, (await restLn.GuardarPlatilloAsync(new ETPlatillo
            {
                CategoriaId = catEntradas.Id,
                Nombre = "Asado Lento",
                Precio = 10.00m,
                TiempoPreparacionMinutos = 481
            })).StatusCode);

            // Nombre duplicado activo dentro de la misma categoría -> 409
            var dupPlatillo = await restLn.GuardarPlatilloAsync(new ETPlatillo
            {
                CategoriaId = catEntradas.Id,
                Nombre = "ceviche de corvina",
                Precio = 16.00m,
                TiempoPreparacionMinutos = 12
            });
            Assert.False(dupPlatillo.Success);
            Assert.Equal(409, dupPlatillo.StatusCode);

            // Pedido inexistente -> 404
            var noPedido = await restLn.ObtenerPedidoPorIdAsync(999_999);
            Assert.False(noPedido.Success);
            Assert.Equal(404, noPedido.StatusCode);

            // Categoría cuyos platillos están inactivos pero tienen una comanda abierta -> 409
            var cliente = await fixture.Context.Clientes.AsNoTracking().FirstAsync();
            var hab = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync(h => h.Numero == "101");
            DateOnly hoy = fixture.Reloj.HoyHotel;
            var reserva = await InsertarReservacionDirectaAsync(
                fixture, cliente.Id, hab.Id, hoy, hoy.AddDays(2), EstadoReservacion.EnCurso);

            var pedido = await restLn.CrearPedidoAsync(new CrearPedidoRestauranteRequestDTO
            {
                ReservacionId = reserva.Id,
                FechaHoraDeseada = fixture.Reloj.UtcNow.AddMinutes(5),
                EsRoomService = true,
                Items = [new CrearPedidoItemDTO { PlatilloId = ceviche.Id, Cantidad = 1 }]
            });
            Assert.True(pedido.Success, pedido.Error);

            // Simular en BD que el platillo ya estaba inactivo mientras la comanda sigue abierta
            var cevicheTrack = await fixture.Context.Platillos.FirstAsync(p => p.Id == ceviche.Id);
            cevicheTrack.Activo = false;
            await fixture.Context.SaveChangesAsync();
            fixture.Context.ChangeTracker.Clear();

            var desactivarCatConComanda = await restLn.DesactivarCategoriaAsync(catEntradas.Id);
            Assert.False(desactivarCatConComanda.Success);
            Assert.Equal(409, desactivarCatConComanda.StatusCode);
        }

        [Fact]
        public async Task Restaurante_ModificarPedido_AgrupaDuplicados_CambiaModalidadYValidaHorario()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var restLn = CrearRestauranteLn(fixture);

            var cliente = await fixture.Context.Clientes.AsNoTracking().FirstAsync();
            var hab = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync(h => h.Numero == "101");
            var ceviche = await fixture.Context.Platillos.AsNoTracking().FirstAsync(p => p.Nombre == "Ceviche de Corvina");
            var salmon = await fixture.Context.Platillos.AsNoTracking().FirstAsync(p => p.Nombre == "Salmón a la Parrilla");
            DateOnly hoy = fixture.Reloj.HoyHotel;

            var reserva = await InsertarReservacionDirectaAsync(
                fixture, cliente.Id, hab.Id, hoy, hoy.AddDays(2), EstadoReservacion.EnCurso);

            var pedido = await restLn.CrearPedidoAsync(new CrearPedidoRestauranteRequestDTO
            {
                ReservacionId = reserva.Id,
                FechaHoraDeseada = fixture.Reloj.UtcNow.AddMinutes(10),
                EsRoomService = true,
                Items = [new CrearPedidoItemDTO { PlatilloId = ceviche.Id, Cantidad = 1 }]
            });
            Assert.True(pedido.Success, pedido.Error);

            // Modificar a salón sin mesa -> 400
            var sinMesa = await restLn.ModificarPedidoAsync(pedido.Data!.Id, new ModificarPedidoRestauranteRequestDTO
            {
                FechaHoraDeseada = fixture.Reloj.UtcNow.AddMinutes(15),
                EsRoomService = false,
                NumeroMesa = "  ",
                Items = [new CrearPedidoItemDTO { PlatilloId = salmon.Id, Cantidad = 1 }]
            });
            Assert.False(sinMesa.Success);
            Assert.Equal(400, sinMesa.StatusCode);

            // Modificar con hora fuera de horario (23:30 local) -> 400
            var fueraHorario = await restLn.ModificarPedidoAsync(pedido.Data.Id, new ModificarPedidoRestauranteRequestDTO
            {
                FechaHoraDeseada = new DateTime(2026, 6, 15, 23, 30, 0, DateTimeKind.Unspecified),
                EsRoomService = false,
                NumeroMesa = "M-9",
                Items = [new CrearPedidoItemDTO { PlatilloId = salmon.Id, Cantidad = 1 }]
            });
            Assert.False(fueraHorario.Success);
            Assert.Equal(400, fueraHorario.StatusCode);

            // Modificar válido: cambia a Mesa M-9 y agrupa PlatilloId repetidos sin dejar detalles huérfanos
            var modOk = await restLn.ModificarPedidoAsync(pedido.Data.Id, new ModificarPedidoRestauranteRequestDTO
            {
                FechaHoraDeseada = new DateTime(2026, 6, 15, 13, 0, 0, DateTimeKind.Unspecified),
                EsRoomService = false,
                NumeroMesa = "M-9",
                InstruccionesEspeciales = "Sin cebolla",
                Items =
                [
                    new CrearPedidoItemDTO { PlatilloId = salmon.Id, Cantidad = 2 },
                    new CrearPedidoItemDTO { PlatilloId = salmon.Id, Cantidad = 1 }
                ]
            });
            Assert.True(modOk.Success, modOk.Error);
            Assert.False(modOk.Data!.EsRoomService);
            Assert.Equal("M-9", modOk.Data.NumeroMesa);
            Assert.Equal(0m, modOk.Data.RecargoServicio);
            Assert.Equal(84.00m, modOk.Data.Subtotal); // 3 * 28
            Assert.Equal(84.00m, modOk.Data.Total);
            Assert.Single(modOk.Data.Detalles);
            Assert.Equal(3, modOk.Data.Detalles[0].Cantidad);

            // Verificar en BD que solo existe 1 línea de detalle para este pedido (cero huérfanos del ceviche anterior)
            Assert.Equal(1, await fixture.Context.DetallePedidos.CountAsync(d => d.PedidoId == pedido.Data.Id));
        }

        private sealed class UowConFalloModificarReserva : IUnidadTrabajoEF
        {
            private readonly IUnidadTrabajoEF _inner;
            private readonly RepoReservacionFallaModificar _repoReserva;

            public UowConFalloModificarReserva(IUnidadTrabajoEF inner)
            {
                _inner = inner;
                _repoReserva = new RepoReservacionFallaModificar(inner.TReservacion);
            }

            public IRepositorioAD<TiposHabitacion> TTipoHabitacion => _inner.TTipoHabitacion;
            public IRepositorioAD<Habitacione> THabitacion => _inner.THabitacion;
            public IRepositorioAD<Cliente> TCliente => _inner.TCliente;
            public IRepositorioAD<Reservacione> TReservacion => _repoReserva;
            public IRepositorioAD<Pago> TPago => _inner.TPago;
            public IRepositorioAD<CategoriasPlatillo> TCategoriaPlatillo => _inner.TCategoriaPlatillo;
            public IRepositorioAD<Platillo> TPlatillo => _inner.TPlatillo;
            public IRepositorioAD<PedidosRestaurante> TPedidoRestaurante => _inner.TPedidoRestaurante;
            public IRepositorioAD<DetallePedido> TDetallePedido => _inner.TDetallePedido;
            public IRepositorioAD<Usuario> TUsuario => _inner.TUsuario;

            public int Completar() => _inner.Completar();
            public Task<int> CompletarAsync() => _inner.CompletarAsync();
            public void EmpezarTransaccion(IsolationLevel isolationLevel = IsolationLevel.ReadCommitted) => _inner.EmpezarTransaccion(isolationLevel);
            public Task EmpezarTransaccionAsync(IsolationLevel isolationLevel = IsolationLevel.ReadCommitted) => _inner.EmpezarTransaccionAsync(isolationLevel);
            public void CompletarTran() => _inner.CompletarTran();
            public Task CompletarTranAsync() => _inner.CompletarTranAsync();
            public void Rollback() => _inner.Rollback();
            public Task RollbackAsync() => _inner.RollbackAsync();
            public void DiscardChanges() => _inner.DiscardChanges();
            public void CerrarConexion() => _inner.CerrarConexion();
            public Task<bool> PuedeConectarAsync() => _inner.PuedeConectarAsync();
            public void Dispose() => _inner.Dispose();
            public ValueTask DisposeAsync() => _inner.DisposeAsync();
        }

        private sealed class RepoReservacionFallaModificar : IRepositorioAD<Reservacione>
        {
            private readonly IRepositorioAD<Reservacione> _inner;

            public RepoReservacionFallaModificar(IRepositorioAD<Reservacione> inner) => _inner = inner;

            public Task<Result<Reservacione>> InsertarAsync(Reservacione objEntidad) => _inner.InsertarAsync(objEntidad);
            public Task<Result<Reservacione>> ModificarAsync(Reservacione objEntidad) =>
                Task.FromResult(Result<Reservacione>.Fail("Conflicto de concurrencia simulado.", 409));
            public Task<Result<bool>> EliminarAsync(Reservacione objEntidad) => _inner.EliminarAsync(objEntidad);
            public void AplicarRowVersionOriginal(Reservacione objEntidad, byte[] rowVersion) => _inner.AplicarRowVersionOriginal(objEntidad, rowVersion);
            public Task<Result<IEnumerable<Reservacione>>> ListarAsync(List<string>? objIncludes = null) => _inner.ListarAsync(objIncludes);
            public Task<Result<IEnumerable<Reservacione>>> BuscarAsync(Expression<Func<Reservacione, bool>> objPredicado, List<string>? objIncludes = null) => _inner.BuscarAsync(objPredicado, objIncludes);
            public Task<Result<Reservacione?>> ObtenerEntidadAsync(Expression<Func<Reservacione, bool>> objPredicado, List<string>? objIncludes = null) => _inner.ObtenerEntidadAsync(objPredicado, objIncludes);
            public Task<Result<int?>> ContarAsync(Expression<Func<Reservacione, bool>> objPredicado, List<string>? objIncludes = null) => _inner.ContarAsync(objPredicado, objIncludes);
            public IQueryable<Reservacione> ObtenerQueryable(bool tracking = false) => _inner.ObtenerQueryable(tracking);
            public Task<Result<List<TResult>>> EjecutarConsultaAsync<TResult>(Func<IQueryable<Reservacione>, IQueryable<TResult>> consulta, bool tracking = false) => _inner.EjecutarConsultaAsync(consulta, tracking);
            public Task<Result<TResult?>> EjecutarPrimeroAsync<TResult>(Func<IQueryable<Reservacione>, IQueryable<TResult>> consulta, bool tracking = false) => _inner.EjecutarPrimeroAsync(consulta, tracking);
        }
    }
}
