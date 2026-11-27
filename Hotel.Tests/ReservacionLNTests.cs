using System.Data;
using System.Linq.Expressions;
using Hotel.Dominio.Entidades;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Dominio.Enums;
using Hotel.Dominio.InterfazAD;
using Hotel.Dominio.ReglasNegocio;
using Hotel.LogicaNegocio.Implementaciones;
using Hotel.Tests.Infraestructura;
using Hotel.Utilitario;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Hotel.Tests
{
    public class ReservacionLNTests
    {
        private static ReservacionLN CrearLn(HotelTestFixture fixture) =>
            new(fixture.UnidadTrabajo, fixture.Mapper, fixture.Reloj, fixture.Opciones);

        [Fact]
        public async Task CrearReservacion_Retorna201_YReservaFuturaNoMarcaHabitacionReservadaHoy()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var ln = CrearLn(fixture);

            var cliente = await fixture.Context.Clientes.AsNoTracking()
                .FirstAsync(c => !c.EsClienteFrecuente);
            var hab101 = await fixture.Context.Habitaciones.AsNoTracking()
                .FirstAsync(h => h.Numero == "101");
            var hab201 = await fixture.Context.Habitaciones.AsNoTracking()
                .FirstAsync(h => h.Numero == "201");

            DateOnly hoy = fixture.Reloj.HoyHotel;

            // 1. Reserva futura confirmada con anticipo: retorna 201 y NO cambia habitación a Reservada hoy
            var resFutura = await ln.CrearReservacionAsync(new CrearReservacionRequestDTO
            {
                ClienteId = cliente.Id,
                HabitacionId = hab101.Id,
                FechaInicio = hoy.AddDays(5),
                FechaFin = hoy.AddDays(7),
                CantidadHuespedes = 1,
                ConfirmarConAnticipo = true,
                MontoAnticipoPagado = 100.00m,
                MetodoPagoAnticipo = MetodoPagoConst.TarjetaCredito,
                ReferenciaPagoAnticipo = "AUTH-FUT-01"
            });

            Assert.True(resFutura.Success, resFutura.Error);
            Assert.Equal(201, resFutura.StatusCode);
            Assert.Equal(EstadoReservacion.Confirmada, resFutura.Data!.Estado);
            Assert.NotNull(resFutura.Data.RowVersion);
            Assert.NotEmpty(resFutura.Data.RowVersion);

            var hab101Db = await fixture.Context.Habitaciones.AsNoTracking()
                .FirstAsync(h => h.Id == hab101.Id);
            Assert.Equal(EstadoHabitacion.Disponible, hab101Db.EstadoOperativo);

            // 2. Reserva confirmada que inicia hoy: retorna 201 y SÍ cambia habitación a Reservada hoy
            var resHoy = await ln.CrearReservacionAsync(new CrearReservacionRequestDTO
            {
                ClienteId = cliente.Id,
                HabitacionId = hab201.Id,
                FechaInicio = hoy,
                FechaFin = hoy.AddDays(2),
                CantidadHuespedes = 2,
                ConfirmarConAnticipo = true,
                MontoAnticipoPagado = 150.00m,
                MetodoPagoAnticipo = MetodoPagoConst.TransferenciaBancaria,
                ReferenciaPagoAnticipo = "TRF-HOY-01"
            });

            Assert.True(resHoy.Success, resHoy.Error);
            Assert.Equal(201, resHoy.StatusCode);

            var hab201Db = await fixture.Context.Habitaciones.AsNoTracking()
                .FirstAsync(h => h.Id == hab201.Id);
            Assert.Equal(EstadoHabitacion.Reservada, hab201Db.EstadoOperativo);

            // 3. Validaciones de horizonte (>365 noches y >2 años desde hoy)
            var resMasDe365 = await ln.CrearReservacionAsync(new CrearReservacionRequestDTO
            {
                ClienteId = cliente.Id,
                HabitacionId = hab101.Id,
                FechaInicio = hoy.AddDays(20),
                FechaFin = hoy.AddDays(20 + 366),
                CantidadHuespedes = 1
            });
            Assert.False(resMasDe365.Success);
            Assert.Equal(400, resMasDe365.StatusCode);

            var resMasDe2Anios = await ln.CrearReservacionAsync(new CrearReservacionRequestDTO
            {
                ClienteId = cliente.Id,
                HabitacionId = hab101.Id,
                FechaInicio = hoy.AddYears(2).AddDays(1),
                FechaFin = hoy.AddYears(2).AddDays(3),
                CantidadHuespedes = 1
            });
            Assert.False(resMasDe2Anios.Success);
            Assert.Equal(400, resMasDe2Anios.StatusCode);
        }

        [Fact]
        public async Task CrearReservacion_ConAnticipoTarjetaSinReferencia_Retorna400_YClienteEfectivoRetorna403()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var ln = CrearLn(fixture);

            var cliente = await fixture.Context.Clientes.AsNoTracking()
                .FirstAsync(c => !c.EsClienteFrecuente);
            var hab101 = await fixture.Context.Habitaciones.AsNoTracking()
                .FirstAsync(h => h.Numero == "101");

            DateOnly hoy = fixture.Reloj.HoyHotel;

            // Tarjeta sin referencia -> 400
            var resSinRef = await ln.CrearReservacionAsync(new CrearReservacionRequestDTO
            {
                ClienteId = cliente.Id,
                HabitacionId = hab101.Id,
                FechaInicio = hoy.AddDays(2),
                FechaFin = hoy.AddDays(4),
                CantidadHuespedes = 1,
                ConfirmarConAnticipo = true,
                MontoAnticipoPagado = 100.00m,
                MetodoPagoAnticipo = MetodoPagoConst.TarjetaCredito,
                ReferenciaPagoAnticipo = "   "
            });

            Assert.False(resSinRef.Success);
            Assert.Equal(400, resSinRef.StatusCode);

            // MontoAnticipoPagado sub-centavo (0.001m -> redondea a 0.00m) -> 400 antes del CHECK SQL
            var resAnticipoSubCentavo = await ln.CrearReservacionAsync(new CrearReservacionRequestDTO
            {
                ClienteId = cliente.Id,
                HabitacionId = hab101.Id,
                FechaInicio = hoy.AddDays(2),
                FechaFin = hoy.AddDays(4),
                CantidadHuespedes = 1,
                ConfirmarConAnticipo = true,
                MontoAnticipoPagado = 0.001m,
                MetodoPagoAnticipo = MetodoPagoConst.Efectivo
            });
            Assert.False(resAnticipoSubCentavo.Success);
            Assert.Equal(400, resAnticipoSubCentavo.StatusCode);

            // Efectivo con permitirEfectivo = false (rol Cliente) -> 403
            var resClienteEfectivo = await ln.CrearReservacionAsync(
                new CrearReservacionRequestDTO
                {
                    ClienteId = cliente.Id,
                    HabitacionId = hab101.Id,
                    FechaInicio = hoy.AddDays(2),
                    FechaFin = hoy.AddDays(4),
                    CantidadHuespedes = 1,
                    ConfirmarConAnticipo = true,
                    MontoAnticipoPagado = 100.00m,
                    MetodoPagoAnticipo = MetodoPagoConst.Efectivo
                },
                permitirEfectivo: false);

            Assert.False(resClienteEfectivo.Success);
            Assert.Equal(403, resClienteEfectivo.StatusCode);

            // Efectivo con permitirEfectivo = true (recepción) -> 201 sin referencia obligatoria
            var resRecepcionEfectivo = await ln.CrearReservacionAsync(
                new CrearReservacionRequestDTO
                {
                    ClienteId = cliente.Id,
                    HabitacionId = hab101.Id,
                    FechaInicio = hoy.AddDays(2),
                    FechaFin = hoy.AddDays(4),
                    CantidadHuespedes = 1,
                    ConfirmarConAnticipo = true,
                    MontoAnticipoPagado = 100.00m,
                    MetodoPagoAnticipo = MetodoPagoConst.Efectivo
                },
                permitirEfectivo: true);

            Assert.True(resRecepcionEfectivo.Success, resRecepcionEfectivo.Error);
            Assert.Equal(201, resRecepcionEfectivo.StatusCode);
        }

        [Fact]
        public async Task BuscarAsync_FiltroHastaEsInclusivo_NoExcluyeReservasQueInicianEseDia()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var ln = CrearLn(fixture);

            var cliente = await fixture.Context.Clientes.AsNoTracking().FirstAsync();
            var hab101 = await fixture.Context.Habitaciones.AsNoTracking()
                .FirstAsync(h => h.Numero == "101");

            DateOnly diaInicio = fixture.Reloj.HoyHotel.AddDays(3);
            var resCrear = await ln.CrearReservacionAsync(new CrearReservacionRequestDTO
            {
                ClienteId = cliente.Id,
                HabitacionId = hab101.Id,
                FechaInicio = diaInicio,
                FechaFin = diaInicio.AddDays(2),
                CantidadHuespedes = 1
            });
            Assert.True(resCrear.Success, resCrear.Error);

            // hasta == diaInicio debe incluir la reserva que inicia ese mismo día
            var resInclusivo = await ln.BuscarAsync(
                desde: diaInicio.AddDays(-2),
                hasta: diaInicio);

            Assert.True(resInclusivo.Success, resInclusivo.Error);
            var encontrada = Assert.Single(resInclusivo.Data!);
            Assert.Equal(resCrear.Data!.Id, encontrada.Id);
            Assert.NotNull(encontrada.RowVersion);
            Assert.NotEmpty(encontrada.RowVersion);

            // hasta == diaInicio - 1 no debe incluirla
            var resAnterior = await ln.BuscarAsync(
                desde: diaInicio.AddDays(-3),
                hasta: diaInicio.AddDays(-1));

            Assert.True(resAnterior.Success, resAnterior.Error);
            Assert.Empty(resAnterior.Data!);
        }

        [Fact]
        public async Task ModificarReservacion_BajarCostoDebajoDeLoYaPagado_Retorna409()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var ln = CrearLn(fixture);

            var cliente = await fixture.Context.Clientes.AsNoTracking()
                .FirstAsync(c => !c.EsClienteFrecuente);
            var hab101 = await fixture.Context.Habitaciones.AsNoTracking()
                .FirstAsync(h => h.Numero == "101");

            DateOnly hoy = fixture.Reloj.HoyHotel;

            // Cotizar 4 noches (100/noche * 4 = 400 + 16% = 464.00)
            var cotRes = await ln.CotizarAsync(new CotizacionRequestDTO
            {
                HabitacionId = hab101.Id,
                ClienteId = cliente.Id,
                FechaInicio = hoy,
                FechaFin = hoy.AddDays(4),
                CantidadHuespedes = 1
            });
            Assert.True(cotRes.Success, cotRes.Error);
            Assert.Equal(fixture.Opciones.PorcentajeIva, cotRes.Data!.PorcentajeIva);

            // Crear pagando el 100% de las 4 noches
            var crearRes = await ln.CrearReservacionAsync(new CrearReservacionRequestDTO
            {
                ClienteId = cliente.Id,
                HabitacionId = hab101.Id,
                FechaInicio = hoy,
                FechaFin = hoy.AddDays(4),
                CantidadHuespedes = 1,
                ConfirmarConAnticipo = true,
                MontoAnticipoPagado = cotRes.Data.CostoTotal,
                MetodoPagoAnticipo = MetodoPagoConst.TransferenciaBancaria,
                ReferenciaPagoAnticipo = "TRF-FULL-01"
            });
            Assert.True(crearRes.Success, crearRes.Error);

            // Reducir a 1 noche -> nuevo costo menor a lo ya pagado -> 409 Conflict
            var modRes = await ln.ModificarReservacionAsync(crearRes.Data!.Id, new ModificarReservacionRequestDTO
            {
                HabitacionId = hab101.Id,
                FechaInicio = hoy,
                FechaFin = hoy.AddDays(1),
                CantidadHuespedes = 1,
                RowVersion = crearRes.Data.RowVersion
            });

            Assert.False(modRes.Success);
            Assert.Equal(409, modRes.StatusCode);

            // Confirmar que la reserva permaneció intacta con 4 noches
            var reservaDb = await fixture.Context.Reservaciones.AsNoTracking()
                .FirstAsync(r => r.Id == crearRes.Data.Id);
            Assert.Equal(hoy.AddDays(4), reservaDb.FechaFin);
        }

        [Fact]
        public async Task ModificarReservacion_AmpliarNochesSinCubrir30PorCiento_RevierteAPendientePago()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var ln = CrearLn(fixture);

            var cliente = await fixture.Context.Clientes.AsNoTracking()
                .FirstAsync(c => !c.EsClienteFrecuente);
            var hab101 = await fixture.Context.Habitaciones.AsNoTracking()
                .FirstAsync(h => h.Numero == "101");

            DateOnly hoy = fixture.Reloj.HoyHotel;

            var cotRes = await ln.CotizarAsync(new CotizacionRequestDTO
            {
                HabitacionId = hab101.Id,
                ClienteId = cliente.Id,
                FechaInicio = hoy,
                FechaFin = hoy.AddDays(2),
                CantidadHuespedes = 1
            });
            Assert.True(cotRes.Success, cotRes.Error);

            // Pagar exactamente el 30% de 2 noches
            var crearRes = await ln.CrearReservacionAsync(new CrearReservacionRequestDTO
            {
                ClienteId = cliente.Id,
                HabitacionId = hab101.Id,
                FechaInicio = hoy,
                FechaFin = hoy.AddDays(2),
                CantidadHuespedes = 1,
                ConfirmarConAnticipo = true,
                MontoAnticipoPagado = cotRes.Data!.MontoAnticipoRequerido,
                MetodoPagoAnticipo = MetodoPagoConst.TarjetaDebito,
                ReferenciaPagoAnticipo = "DEB-30-01"
            });
            Assert.True(crearRes.Success, crearRes.Error);
            Assert.Equal(EstadoReservacion.Confirmada, crearRes.Data!.Estado);

            var habAntes = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync(h => h.Id == hab101.Id);
            Assert.Equal(EstadoHabitacion.Reservada, habAntes.EstadoOperativo);

            // Ampliar a 6 noches -> el pago previo ya no cubre el 30% -> revierte a PendientePago y libera habitación
            var modRes = await ln.ModificarReservacionAsync(crearRes.Data.Id, new ModificarReservacionRequestDTO
            {
                HabitacionId = hab101.Id,
                FechaInicio = hoy,
                FechaFin = hoy.AddDays(6),
                CantidadHuespedes = 1,
                RowVersion = crearRes.Data.RowVersion
            });

            Assert.True(modRes.Success, modRes.Error);
            Assert.Equal(EstadoReservacion.PendientePago, modRes.Data!.Estado);

            var habDespues = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync(h => h.Id == hab101.Id);
            Assert.Equal(EstadoHabitacion.Disponible, habDespues.EstadoOperativo);
        }

        [Fact]
        public async Task ModificarReservacion_ConRowVersionObsoleto_Retorna409YHaceRollback()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var ln = CrearLn(fixture);

            var cliente = await fixture.Context.Clientes.AsNoTracking()
                .FirstAsync(c => !c.EsClienteFrecuente);
            var hab101 = await fixture.Context.Habitaciones.AsNoTracking()
                .FirstAsync(h => h.Numero == "101");
            var hab201 = await fixture.Context.Habitaciones.AsNoTracking()
                .FirstAsync(h => h.Numero == "201");

            DateOnly hoy = fixture.Reloj.HoyHotel;

            var crearRes = await ln.CrearReservacionAsync(new CrearReservacionRequestDTO
            {
                ClienteId = cliente.Id,
                HabitacionId = hab101.Id,
                FechaInicio = hoy,
                FechaFin = hoy.AddDays(2),
                CantidadHuespedes = 1,
                Observaciones = "Original",
                ConfirmarConAnticipo = true,
                MontoAnticipoPagado = 100.00m,
                MetodoPagoAnticipo = MetodoPagoConst.Efectivo
            });
            Assert.True(crearRes.Success, crearRes.Error);
            byte[] rowVersionObsoleto = [.. crearRes.Data!.RowVersion!];
            int reservaId = crearRes.Data.Id;

            // Usuario 2 modifica primero usando otra UnidadTrabajo (actualiza RowVersion en SQLite)
            await using (var uow2 = fixture.CrearUnidadTrabajoAdicional())
            {
                var ln2 = new ReservacionLN(uow2, fixture.Mapper, fixture.Reloj, fixture.Opciones);
                var modUsuario2 = await ln2.ModificarReservacionAsync(reservaId, new ModificarReservacionRequestDTO
                {
                    HabitacionId = hab101.Id,
                    FechaInicio = hoy,
                    FechaFin = hoy.AddDays(2),
                    CantidadHuespedes = 1,
                    Observaciones = "Actualizada por usuario 2",
                    RowVersion = rowVersionObsoleto
                });
                Assert.True(modUsuario2.Success, modUsuario2.Error);
                Assert.False(rowVersionObsoleto.SequenceEqual(modUsuario2.Data!.RowVersion!));
            }

            // Usuario 1 intenta modificar con el RowVersion obsoleto cambiando habitación a 201
            await using (var uowStale = fixture.CrearUnidadTrabajoAdicional())
            {
                var lnStale = new ReservacionLN(uowStale, fixture.Mapper, fixture.Reloj, fixture.Opciones);
                var modConflicto = await lnStale.ModificarReservacionAsync(reservaId, new ModificarReservacionRequestDTO
                {
                    HabitacionId = hab201.Id,
                    FechaInicio = hoy,
                    FechaFin = hoy.AddDays(3),
                    CantidadHuespedes = 1,
                    Observaciones = "Sobrescritura obsoleta",
                    RowVersion = rowVersionObsoleto
                });

                Assert.False(modConflicto.Success);
                Assert.Equal(409, modConflicto.StatusCode);
            }

            // Verificar rollback completo: reserva mantiene datos de usuario 2 y hab 201 sigue Disponible
            await using var ctxVerif = fixture.CrearContextoAdicional();
            var reservaFinal = await ctxVerif.Reservaciones.AsNoTracking().FirstAsync(r => r.Id == reservaId);
            var hab101Final = await ctxVerif.Habitaciones.AsNoTracking().FirstAsync(h => h.Id == hab101.Id);
            var hab201Final = await ctxVerif.Habitaciones.AsNoTracking().FirstAsync(h => h.Id == hab201.Id);

            Assert.Equal("Actualizada por usuario 2", reservaFinal.Observaciones);
            Assert.Equal(hab101.Id, reservaFinal.HabitacionId);
            Assert.Equal(EstadoHabitacion.Reservada, hab101Final.EstadoOperativo);
            Assert.Equal(EstadoHabitacion.Disponible, hab201Final.EstadoOperativo);
        }

        [Fact]
        public async Task ConfirmarReservacion_BloqueaSiHabitacionEnMantenimientoOSinAnticipo30()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var ln = CrearLn(fixture);

            var cliente = await fixture.Context.Clientes.AsNoTracking()
                .FirstAsync(c => !c.EsClienteFrecuente);
            var hab101 = await fixture.Context.Habitaciones.AsNoTracking()
                .FirstAsync(h => h.Numero == "101");

            DateOnly hoy = fixture.Reloj.HoyHotel;

            // Crear en PendientePago sin anticipo
            var crearRes = await ln.CrearReservacionAsync(new CrearReservacionRequestDTO
            {
                ClienteId = cliente.Id,
                HabitacionId = hab101.Id,
                FechaInicio = hoy.AddDays(4),
                FechaFin = hoy.AddDays(6),
                CantidadHuespedes = 1,
                ConfirmarConAnticipo = false
            });
            Assert.True(crearRes.Success, crearRes.Error);
            int reservaId = crearRes.Data!.Id;

            // 1. Sin anticipo del 30% -> 400
            var resSinAnticipo = await ln.ConfirmarReservacionAsync(reservaId);
            Assert.False(resSinAnticipo.Success);
            Assert.Equal(400, resSinAnticipo.StatusCode);

            // Registrar pago que cubre el anticipo requerido
            fixture.Context.Pagos.Add(new Pago
            {
                ReservacionId = reservaId,
                Monto = crearRes.Data.MontoAnticipoRequerido,
                MetodoPago = MetodoPagoConst.TransferenciaBancaria,
                FechaPago = fixture.Reloj.UtcNow,
                ReferenciaTransaccion = "TRF-CONF-01",
                TipoComprobante = TipoComprobanteConst.Recibo,
                NumeroComprobante = $"REC-{reservaId:D4}-1"
            });

            // 2. Poner habitación en mantenimiento -> 409
            var habTracked = await fixture.Context.Habitaciones.FirstAsync(h => h.Id == hab101.Id);
            habTracked.EstadoOperativo = EstadoHabitacion.EnMantenimiento;
            await fixture.Context.SaveChangesAsync();
            fixture.Context.ChangeTracker.Clear();

            var resMantenimiento = await ln.ConfirmarReservacionAsync(reservaId);
            Assert.False(resMantenimiento.Success);
            Assert.Equal(409, resMantenimiento.StatusCode);

            // 3. Habilitar habitación nuevamente -> confirma y por ser futura mantiene Disponible
            habTracked = await fixture.Context.Habitaciones.FirstAsync(h => h.Id == hab101.Id);
            habTracked.EstadoOperativo = EstadoHabitacion.Disponible;
            await fixture.Context.SaveChangesAsync();
            fixture.Context.ChangeTracker.Clear();

            var resConfirmada = await ln.ConfirmarReservacionAsync(reservaId);
            Assert.True(resConfirmada.Success, resConfirmada.Error);
            Assert.Equal(EstadoReservacion.Confirmada, resConfirmada.Data!.Estado);

            var habFinal = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync(h => h.Id == hab101.Id);
            Assert.Equal(EstadoHabitacion.Disponible, habFinal.EstadoOperativo);
        }

        [Fact]
        public async Task CancelarReservacion_MotivoLargoNoExcede500Chars_YRestauraHabitacionSoloSiNoHayOtraHoy()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var ln = CrearLn(fixture);

            var cliente = await fixture.Context.Clientes.AsNoTracking()
                .FirstAsync(c => !c.EsClienteFrecuente);
            var hab101 = await fixture.Context.Habitaciones.AsNoTracking()
                .FirstAsync(h => h.Numero == "101");

            DateOnly hoy = fixture.Reloj.HoyHotel;

            // Reserva A: Confirmada cubriendo HOY (deja hab 101 en Reservada)
            var resA = await ln.CrearReservacionAsync(new CrearReservacionRequestDTO
            {
                ClienteId = cliente.Id,
                HabitacionId = hab101.Id,
                FechaInicio = hoy,
                FechaFin = hoy.AddDays(2),
                CantidadHuespedes = 1,
                ConfirmarConAnticipo = true,
                MontoAnticipoPagado = 100.00m,
                MetodoPagoAnticipo = MetodoPagoConst.Efectivo
            });
            Assert.True(resA.Success, resA.Error);

            // Reserva B: Confirmada futura en la misma habitación con observaciones largas
            var resB = await ln.CrearReservacionAsync(new CrearReservacionRequestDTO
            {
                ClienteId = cliente.Id,
                HabitacionId = hab101.Id,
                FechaInicio = hoy.AddDays(5),
                FechaFin = hoy.AddDays(7),
                CantidadHuespedes = 1,
                Observaciones = new string('A', 300),
                ConfirmarConAnticipo = true,
                MontoAnticipoPagado = 100.00m,
                MetodoPagoAnticipo = MetodoPagoConst.Efectivo
            });
            Assert.True(resB.Success, resB.Error);

            // Cancelar Reserva B con motivo de 400 caracteres -> no excede 500 y hab 101 SIGUE Reservada por Reserva A
            var cancelB = await ln.CancelarReservacionAsync(resB.Data!.Id, new string('M', 400));
            Assert.True(cancelB.Success, cancelB.Error);
            Assert.Equal(EstadoReservacion.Cancelada, cancelB.Data!.Estado);
            Assert.NotNull(cancelB.Data.Observaciones);
            Assert.True(cancelB.Data.Observaciones!.Length <= 500);

            var habTrasB = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync(h => h.Id == hab101.Id);
            Assert.Equal(EstadoHabitacion.Reservada, habTrasB.EstadoOperativo);

            // Cancelar Reserva A -> ahora ya no existe otra Confirmada hoy -> hab 101 vuelve a Disponible
            var cancelA = await ln.CancelarReservacionAsync(resA.Data!.Id, "Huésped canceló llegada");
            Assert.True(cancelA.Success, cancelA.Error);

            var habTrasA = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync(h => h.Id == hab101.Id);
            Assert.Equal(EstadoHabitacion.Disponible, habTrasA.EstadoOperativo);
        }

        [Fact]
        public async Task CheckIn_BloqueaEnLimpieza_HabitacionInactiva_YFueraDeVentanaLlegada()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var ln = CrearLn(fixture);

            var cliente = await fixture.Context.Clientes.AsNoTracking()
                .FirstAsync(c => !c.EsClienteFrecuente);
            var hab101 = await fixture.Context.Habitaciones.AsNoTracking()
                .FirstAsync(h => h.Numero == "101");
            var hab201 = await fixture.Context.Habitaciones.AsNoTracking()
                .FirstAsync(h => h.Numero == "201");

            DateOnly hoy = fixture.Reloj.HoyHotel;

            // 1. Fuera de ventana de llegada (inicia mañana -> HoyHotel < FechaInicio) -> 400
            var resFutura = await ln.CrearReservacionAsync(new CrearReservacionRequestDTO
            {
                ClienteId = cliente.Id,
                HabitacionId = hab201.Id,
                FechaInicio = hoy.AddDays(1),
                FechaFin = hoy.AddDays(3),
                CantidadHuespedes = 1,
                ConfirmarConAnticipo = true,
                MontoAnticipoPagado = 150.00m,
                MetodoPagoAnticipo = MetodoPagoConst.Efectivo
            });
            Assert.True(resFutura.Success, resFutura.Error);

            var ciTemprano = await ln.RegistrarCheckInAsync(new CheckInRequestDTO
            {
                ReservacionId = resFutura.Data!.Id,
                LlavesAsignadas = "LLAVE-201"
            });
            Assert.False(ciTemprano.Success);
            Assert.Equal(400, ciTemprano.StatusCode);

            // 2. Reserva válida para hoy en hab 101
            var resHoy = await ln.CrearReservacionAsync(new CrearReservacionRequestDTO
            {
                ClienteId = cliente.Id,
                HabitacionId = hab101.Id,
                FechaInicio = hoy,
                FechaFin = hoy.AddDays(2),
                CantidadHuespedes = 1,
                ConfirmarConAnticipo = true,
                MontoAnticipoPagado = 100.00m,
                MetodoPagoAnticipo = MetodoPagoConst.Efectivo
            });
            Assert.True(resHoy.Success, resHoy.Error);

            // Sin LlavesAsignadas -> 400
            var ciSinLlaves = await ln.RegistrarCheckInAsync(new CheckInRequestDTO
            {
                ReservacionId = resHoy.Data!.Id,
                LlavesAsignadas = "   "
            });
            Assert.False(ciSinLlaves.Success);
            Assert.Equal(400, ciSinLlaves.StatusCode);

            // 3. Habitación en limpieza -> 409
            var habTracked = await fixture.Context.Habitaciones.FirstAsync(h => h.Id == hab101.Id);
            habTracked.EstadoOperativo = EstadoHabitacion.EnLimpieza;
            await fixture.Context.SaveChangesAsync();
            fixture.Context.ChangeTracker.Clear();

            var ciLimpieza = await ln.RegistrarCheckInAsync(new CheckInRequestDTO
            {
                ReservacionId = resHoy.Data.Id,
                LlavesAsignadas = "TARJ-101"
            });
            Assert.False(ciLimpieza.Success);
            Assert.Equal(409, ciLimpieza.StatusCode);

            // 4. Habitación inactiva -> 409
            habTracked = await fixture.Context.Habitaciones.FirstAsync(h => h.Id == hab101.Id);
            habTracked.EstadoOperativo = EstadoHabitacion.Disponible;
            habTracked.Activa = false;
            await fixture.Context.SaveChangesAsync();
            fixture.Context.ChangeTracker.Clear();

            var ciInactiva = await ln.RegistrarCheckInAsync(new CheckInRequestDTO
            {
                ReservacionId = resHoy.Data.Id,
                LlavesAsignadas = "TARJ-101"
            });
            Assert.False(ciInactiva.Success);
            Assert.Equal(409, ciInactiva.StatusCode);

            // 5. Restaurar activa + Disponible -> Check-in exitoso
            habTracked = await fixture.Context.Habitaciones.FirstAsync(h => h.Id == hab101.Id);
            habTracked.Activa = true;
            habTracked.EstadoOperativo = EstadoHabitacion.Reservada;
            await fixture.Context.SaveChangesAsync();
            fixture.Context.ChangeTracker.Clear();

            var ciOk = await ln.RegistrarCheckInAsync(new CheckInRequestDTO
            {
                ReservacionId = resHoy.Data.Id,
                LlavesAsignadas = "TARJ-101",
                RowVersion = resHoy.Data.RowVersion
            });
            Assert.True(ciOk.Success, ciOk.Error);
            Assert.Equal(EstadoReservacion.EnCurso, ciOk.Data!.Estado);
            Assert.Equal(fixture.Reloj.UtcNow, ciOk.Data.FechaCheckInReal);

            var habOcupada = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync(h => h.Id == hab101.Id);
            Assert.Equal(EstadoHabitacion.Ocupada, habOcupada.EstadoOperativo);
        }

        [Fact]
        public async Task CheckOut_BloqueaConComandasAbiertas409_AjusteNegativoTotalNegativo400_PagoNegativo400_SaldoUnCentavo400()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var ln = CrearLn(fixture);

            var cliente = await fixture.Context.Clientes.AsNoTracking()
                .FirstAsync(c => !c.EsClienteFrecuente);
            var hab101 = await fixture.Context.Habitaciones.AsNoTracking()
                .FirstAsync(h => h.Numero == "101");

            DateOnly hoy = fixture.Reloj.HoyHotel;

            // Crear y hacer Check-in (2 noches Simple = 232.00; anticipo = 100.00; saldo hospedaje = 132.00)
            var crearRes = await ln.CrearReservacionAsync(new CrearReservacionRequestDTO
            {
                ClienteId = cliente.Id,
                HabitacionId = hab101.Id,
                FechaInicio = hoy,
                FechaFin = hoy.AddDays(2),
                CantidadHuespedes = 1,
                ConfirmarConAnticipo = true,
                MontoAnticipoPagado = 100.00m,
                MetodoPagoAnticipo = MetodoPagoConst.Efectivo
            });
            Assert.True(crearRes.Success, crearRes.Error);

            var ciRes = await ln.RegistrarCheckInAsync(new CheckInRequestDTO
            {
                ReservacionId = crearRes.Data!.Id,
                LlavesAsignadas = "TARJ-101"
            });
            Assert.True(ciRes.Success, ciRes.Error);
            int reservaId = crearRes.Data.Id;

            // Agregar comanda abierta en cocina (total = 20.00)
            var pedido = new PedidosRestaurante
            {
                ReservacionId = reservaId,
                FechaPedido = fixture.Reloj.UtcNow,
                FechaHoraDeseada = fixture.Reloj.UtcNow.AddMinutes(30),
                EstadoPedido = EstadoPedidoConst.EnCocina,
                Subtotal = 20.00m,
                RecargoServicio = 0m,
                Total = 20.00m,
                EsRoomService = false,
                NumeroMesa = "M1"
            };
            fixture.Context.PedidosRestaurantes.Add(pedido);
            await fixture.Context.SaveChangesAsync();
            fixture.Context.ChangeTracker.Clear();

            // 1. Comanda abierta -> 409
            var coComandaAbierta = await ln.RegistrarCheckOutAsync(new CheckOutRequestDTO
            {
                ReservacionId = reservaId,
                MontoPagoFinal = 152.00m,
                MetodoPagoFinal = MetodoPagoConst.Efectivo
            });
            Assert.False(coComandaAbierta.Success);
            Assert.Equal(409, coComandaAbierta.StatusCode);

            // Entregar pedido -> ahora saldo total = 232 + 20 - 100 = 152.00
            var pedidoTracked = await fixture.Context.PedidosRestaurantes.FirstAsync(p => p.Id == pedido.Id);
            pedidoTracked.EstadoPedido = EstadoPedidoConst.Entregado;
            await fixture.Context.SaveChangesAsync();
            fixture.Context.ChangeTracker.Clear();

            // 2. Ajuste negativo que produce total general negativo -> 400
            var coTotalNegativo = await ln.RegistrarCheckOutAsync(new CheckOutRequestDTO
            {
                ReservacionId = reservaId,
                AjustesCheckOut = -500.00m
            });
            Assert.False(coTotalNegativo.Success);
            Assert.Equal(400, coTotalNegativo.StatusCode);

            // 2b. AjustesCheckOut fuera del límite permitido (±10_000_000m) -> 400
            var coAjusteFueraLimitePos = await ln.RegistrarCheckOutAsync(new CheckOutRequestDTO
            {
                ReservacionId = reservaId,
                AjustesCheckOut = 10_000_000.01m
            });
            Assert.False(coAjusteFueraLimitePos.Success);
            Assert.Equal(400, coAjusteFueraLimitePos.StatusCode);

            var coAjusteFueraLimiteNeg = await ln.RegistrarCheckOutAsync(new CheckOutRequestDTO
            {
                ReservacionId = reservaId,
                AjustesCheckOut = -10_000_000.01m
            });
            Assert.False(coAjusteFueraLimiteNeg.Success);
            Assert.Equal(400, coAjusteFueraLimiteNeg.StatusCode);

            // 2c. Ajuste negativo con totalGeneral >= 0m (232 + 20 - 200 = 52.00) pero menor que pagadoActual (100.00) -> saldo negativo -> 400
            var coSaldoNegativoPorAjuste = await ln.RegistrarCheckOutAsync(new CheckOutRequestDTO
            {
                ReservacionId = reservaId,
                AjustesCheckOut = -200.00m
            });
            Assert.False(coSaldoNegativoPorAjuste.Success);
            Assert.Equal(400, coSaldoNegativoPorAjuste.StatusCode);

            // 3. MontoPagoFinal negativo, cero o sub-centavo (0.001m -> 0.00m) -> 400
            var coPagoNegativo = await ln.RegistrarCheckOutAsync(new CheckOutRequestDTO
            {
                ReservacionId = reservaId,
                MontoPagoFinal = -10.00m,
                MetodoPagoFinal = MetodoPagoConst.Efectivo
            });
            Assert.False(coPagoNegativo.Success);
            Assert.Equal(400, coPagoNegativo.StatusCode);

            var coPagoCero = await ln.RegistrarCheckOutAsync(new CheckOutRequestDTO
            {
                ReservacionId = reservaId,
                MontoPagoFinal = 0m,
                MetodoPagoFinal = MetodoPagoConst.Efectivo
            });
            Assert.False(coPagoCero.Success);
            Assert.Equal(400, coPagoCero.StatusCode);

            var coPagoSubCentavo = await ln.RegistrarCheckOutAsync(new CheckOutRequestDTO
            {
                ReservacionId = reservaId,
                MontoPagoFinal = 0.001m,
                MetodoPagoFinal = MetodoPagoConst.Efectivo
            });
            Assert.False(coPagoSubCentavo.Success);
            Assert.Equal(400, coPagoSubCentavo.StatusCode);

            // 4. Saldo pendiente de exactamente un centavo (0.01m) -> 400 (sin tolerancia)
            var coUnCentavo = await ln.RegistrarCheckOutAsync(new CheckOutRequestDTO
            {
                ReservacionId = reservaId,
                MontoPagoFinal = 145.99m,
                MetodoPagoFinal = MetodoPagoConst.Efectivo
            });
            Assert.False(coUnCentavo.Success);
            Assert.Equal(400, coUnCentavo.StatusCode);

            // Confirmar que ningún pago parcial se filtró tras el rollback
            var pagosCount = await fixture.Context.Pagos.CountAsync(p => p.ReservacionId == reservaId);
            Assert.Equal(1, pagosCount);

            // 5. Pago exacto con tarjeta y referencia -> 200
            var coOk = await ln.RegistrarCheckOutAsync(new CheckOutRequestDTO
            {
                ReservacionId = reservaId,
                MontoPagoFinal = 146.00m,
                MetodoPagoFinal = MetodoPagoConst.TarjetaCredito,
                ReferenciaPagoFinal = "AUTH-CO-01",
                TipoComprobante = TipoComprobanteConst.Factura,
                RowVersion = ciRes.Data!.RowVersion
            });
            Assert.True(coOk.Success, coOk.Error);
            Assert.Equal(EstadoReservacion.Completada, coOk.Data!.Estado);
            Assert.Equal(0m, coOk.Data.SaldoPendiente);
            Assert.Equal($"FAC-{reservaId:D4}-FIN", coOk.Data.NumeroFacturaFinal);
        }

        [Fact]
        public async Task CheckOut_Estadia100Prepagada_CompletaEmiteNumeroFacturaFinalYPasaHabitacionAEnLimpieza()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var ln = CrearLn(fixture);

            var cliente = await fixture.Context.Clientes.AsNoTracking()
                .FirstAsync(c => !c.EsClienteFrecuente);
            var hab101 = await fixture.Context.Habitaciones.AsNoTracking()
                .FirstAsync(h => h.Numero == "101");

            DateOnly hoy = fixture.Reloj.HoyHotel;

            // Sembrar 2 estadías completadas previas para probar también promoción a cliente frecuente en la 3ra
            fixture.Context.Reservaciones.AddRange(
                new Reservacione
                {
                    Codigo = "RES-HIST-A",
                    ClienteId = cliente.Id,
                    HabitacionId = hab101.Id,
                    FechaInicio = hoy.AddDays(-20),
                    FechaFin = hoy.AddDays(-18),
                    Estado = EstadoReservacion.Completada,
                    CantidadHuespedes = 1,
                    SubtotalHospedaje = 200m,
                    Impuestos = 32m,
                    CostoTotal = 232m,
                    MontoAnticipoRequerido = 69.60m,
                    FechaCreacion = fixture.Reloj.UtcNow.AddDays(-25)
                },
                new Reservacione
                {
                    Codigo = "RES-HIST-B",
                    ClienteId = cliente.Id,
                    HabitacionId = hab101.Id,
                    FechaInicio = hoy.AddDays(-10),
                    FechaFin = hoy.AddDays(-8),
                    Estado = EstadoReservacion.Completada,
                    CantidadHuespedes = 1,
                    SubtotalHospedaje = 200m,
                    Impuestos = 32m,
                    CostoTotal = 232m,
                    MontoAnticipoRequerido = 69.60m,
                    FechaCreacion = fixture.Reloj.UtcNow.AddDays(-15)
                });
            await fixture.Context.SaveChangesAsync();
            fixture.Context.ChangeTracker.Clear();

            // Cotizar y crear reserva 100% prepagada con Recibo
            var cotRes = await ln.CotizarAsync(new CotizacionRequestDTO
            {
                HabitacionId = hab101.Id,
                ClienteId = cliente.Id,
                FechaInicio = hoy,
                FechaFin = hoy.AddDays(2),
                CantidadHuespedes = 1
            });
            Assert.True(cotRes.Success, cotRes.Error);

            var crearRes = await ln.CrearReservacionAsync(new CrearReservacionRequestDTO
            {
                ClienteId = cliente.Id,
                HabitacionId = hab101.Id,
                FechaInicio = hoy,
                FechaFin = hoy.AddDays(2),
                CantidadHuespedes = 1,
                ConfirmarConAnticipo = true,
                MontoAnticipoPagado = cotRes.Data!.CostoTotal,
                MetodoPagoAnticipo = MetodoPagoConst.TransferenciaBancaria,
                ReferenciaPagoAnticipo = "TRF-PREPAGO-100"
            });
            Assert.True(crearRes.Success, crearRes.Error);

            var ciRes = await ln.RegistrarCheckInAsync(new CheckInRequestDTO
            {
                ReservacionId = crearRes.Data!.Id,
                LlavesAsignadas = "LLAVE-101"
            });
            Assert.True(ciRes.Success, ciRes.Error);

            // Check-out sin pago adicional (100% prepagada)
            var coRes = await ln.RegistrarCheckOutAsync(new CheckOutRequestDTO
            {
                ReservacionId = crearRes.Data.Id,
                AjustesCheckOut = 0m,
                MontoPagoFinal = null
            });

            Assert.True(coRes.Success, coRes.Error);
            Assert.Equal(200, coRes.StatusCode);
            Assert.Equal(EstadoReservacion.Completada, coRes.Data!.Estado);
            Assert.Equal(0m, coRes.Data.SaldoPendiente);
            Assert.Equal($"FAC-{crearRes.Data.Id:D4}-FINAL", coRes.Data.NumeroFacturaFinal);

            var habFinal = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync(h => h.Id == hab101.Id);
            Assert.Equal(EstadoHabitacion.EnLimpieza, habFinal.EstadoOperativo);

            var clienteFinal = await fixture.Context.Clientes.AsNoTracking().FirstAsync(c => c.Id == cliente.Id);
            Assert.True(clienteFinal.EsClienteFrecuente);
        }

        [Fact]
        public async Task MatrizOcupacion_EtiquetaCompletadaComoOcupada_YAnonimizaHuespedesCuandoSeSolicita()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var ln = CrearLn(fixture);

            var cliente = await fixture.Context.Clientes.AsNoTracking().FirstAsync();
            var hab101 = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync(h => h.Numero == "101");
            var hab201 = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync(h => h.Numero == "201");

            DateOnly hoy = fixture.Reloj.HoyHotel;

            fixture.Context.Reservaciones.AddRange(
                new Reservacione
                {
                    Codigo = "RES-COMP-01",
                    ClienteId = cliente.Id,
                    HabitacionId = hab101.Id,
                    FechaInicio = hoy.AddDays(-2),
                    FechaFin = hoy,
                    Estado = EstadoReservacion.Completada,
                    CantidadHuespedes = 1,
                    SubtotalHospedaje = 200m,
                    Impuestos = 32m,
                    CostoTotal = 232m,
                    MontoAnticipoRequerido = 69.60m,
                    FechaCreacion = fixture.Reloj.UtcNow.AddDays(-5)
                },
                new Reservacione
                {
                    Codigo = "RES-CONF-02",
                    ClienteId = cliente.Id,
                    HabitacionId = hab201.Id,
                    FechaInicio = hoy,
                    FechaFin = hoy.AddDays(2),
                    Estado = EstadoReservacion.Confirmada,
                    CantidadHuespedes = 2,
                    SubtotalHospedaje = 300m,
                    Impuestos = 48m,
                    CostoTotal = 348m,
                    MontoAnticipoRequerido = 104.40m,
                    FechaCreacion = fixture.Reloj.UtcNow.AddDays(-1)
                });
            await fixture.Context.SaveChangesAsync();
            fixture.Context.ChangeTracker.Clear();

            // 1. Vista staff (sin anonimizar)
            var resStaff = await ln.ObtenerMatrizOcupacionAsync(
                hoy.AddDays(-2),
                hoy.AddDays(3),
                anonimizarHuespedes: false);

            Assert.True(resStaff.Success, resStaff.Error);
            var fila101 = resStaff.Data!.Single(f => f.HabitacionId == hab101.Id);
            var diaCompletado = fila101.Dias.Single(d => d.Fecha == hoy.AddDays(-1));
            Assert.Equal(EstadoHabitacion.Ocupada, diaCompletado.Estado);
            Assert.Equal("RES-COMP-01", diaCompletado.CodigoReservacion);
            Assert.False(string.IsNullOrWhiteSpace(diaCompletado.HuespedNombre));

            var fila201 = resStaff.Data!.Single(f => f.HabitacionId == hab201.Id);
            var diaConfirmado = fila201.Dias.Single(d => d.Fecha == hoy);
            Assert.Equal(EstadoHabitacion.Reservada, diaConfirmado.Estado);
            Assert.Equal("RES-CONF-02", diaConfirmado.CodigoReservacion);
            Assert.False(string.IsNullOrWhiteSpace(diaConfirmado.HuespedNombre));

            // 2. Vista cliente (anonimizada)
            var resCliente = await ln.ObtenerMatrizOcupacionAsync(
                hoy.AddDays(-2),
                hoy.AddDays(3),
                anonimizarHuespedes: true);

            Assert.True(resCliente.Success, resCliente.Error);
            var fila101Anon = resCliente.Data!.Single(f => f.HabitacionId == hab101.Id);
            var diaCompAnon = fila101Anon.Dias.Single(d => d.Fecha == hoy.AddDays(-1));
            Assert.Equal(EstadoHabitacion.Ocupada, diaCompAnon.Estado);
            Assert.Null(diaCompAnon.CodigoReservacion);
            Assert.Null(diaCompAnon.HuespedNombre);

            var fila201Anon = resCliente.Data!.Single(f => f.HabitacionId == hab201.Id);
            var diaConfAnon = fila201Anon.Dias.Single(d => d.Fecha == hoy);
            Assert.Equal(EstadoHabitacion.Reservada, diaConfAnon.Estado);
            Assert.Null(diaConfAnon.CodigoReservacion);
            Assert.Null(diaConfAnon.HuespedNombre);

            // 3. Rango de 62 días permitido; 63 días rechazado con 400
            var res62 = await ln.ObtenerMatrizOcupacionAsync(hoy, hoy.AddDays(61));
            Assert.True(res62.Success, res62.Error);

            var res63 = await ln.ObtenerMatrizOcupacionAsync(hoy, hoy.AddDays(62));
            Assert.False(res63.Success);
            Assert.Equal(400, res63.StatusCode);
        }

        [Fact]
        public async Task CotizarYCrear_UsaPorcentajeIvaConfiguradoEnOpcionesHotel()
        {
            var opciones21 = new OpcionesHotel { PorcentajeIva = 0.21m };
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true, opciones: opciones21);
            var ln = CrearLn(fixture);

            var cliente = await fixture.Context.Clientes.AsNoTracking()
                .FirstAsync(c => !c.EsClienteFrecuente);
            var hab101 = await fixture.Context.Habitaciones.AsNoTracking()
                .FirstAsync(h => h.Numero == "101");

            DateOnly hoy = fixture.Reloj.HoyHotel;

            var cotRes = await ln.CotizarAsync(new CotizacionRequestDTO
            {
                HabitacionId = hab101.Id,
                ClienteId = cliente.Id,
                FechaInicio = hoy,
                FechaFin = hoy.AddDays(2),
                CantidadHuespedes = 1
            });

            Assert.True(cotRes.Success, cotRes.Error);
            Assert.Equal(0.21m, cotRes.Data!.PorcentajeIva);
            Assert.Equal(42.00m, cotRes.Data.Impuestos);
            Assert.Equal(242.00m, cotRes.Data.CostoTotal);

            var crearRes = await ln.CrearReservacionAsync(new CrearReservacionRequestDTO
            {
                ClienteId = cliente.Id,
                HabitacionId = hab101.Id,
                FechaInicio = hoy,
                FechaFin = hoy.AddDays(2),
                CantidadHuespedes = 1
            });

            Assert.True(crearRes.Success, crearRes.Error);
            Assert.Equal(201, crearRes.StatusCode);
            Assert.Equal(42.00m, crearRes.Data!.Impuestos);
            Assert.Equal(242.00m, crearRes.Data.CostoTotal);
        }

        [Fact]
        public async Task CheckOut_ConRowVersionObsoleto_Retorna409YReviertePagoFinal()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var ln = CrearLn(fixture);

            var cliente = await fixture.Context.Clientes.AsNoTracking()
                .FirstAsync(c => !c.EsClienteFrecuente);
            var hab101 = await fixture.Context.Habitaciones.AsNoTracking()
                .FirstAsync(h => h.Numero == "101");

            DateOnly hoy = fixture.Reloj.HoyHotel;

            var crearRes = await ln.CrearReservacionAsync(new CrearReservacionRequestDTO
            {
                ClienteId = cliente.Id,
                HabitacionId = hab101.Id,
                FechaInicio = hoy,
                FechaFin = hoy.AddDays(2),
                CantidadHuespedes = 1,
                ConfirmarConAnticipo = true,
                MontoAnticipoPagado = 100.00m,
                MetodoPagoAnticipo = MetodoPagoConst.Efectivo
            });
            Assert.True(crearRes.Success, crearRes.Error);

            var ciRes = await ln.RegistrarCheckInAsync(new CheckInRequestDTO
            {
                ReservacionId = crearRes.Data!.Id,
                LlavesAsignadas = "LLAVE-101"
            });
            Assert.True(ciRes.Success, ciRes.Error);
            byte[] staleRowVersion = [.. ciRes.Data!.RowVersion!];
            int reservaId = crearRes.Data.Id;

            // Modificar la fila directamente en otro contexto para avanzar RowVersion
            await using (var uow2 = fixture.CrearUnidadTrabajoAdicional())
            {
                var r2 = await uow2.TReservacion.ObtenerEntidadAsync(r => r.Id == reservaId);
                r2.Data!.Observaciones = "Nota concurrente";
                var upd2 = await uow2.TReservacion.ModificarAsync(r2.Data);
                Assert.True(upd2.Success, upd2.Error);
            }

            // Intentar Check-out con pago final y RowVersion obsoleto -> 409 y rollback del pago
            await using (var uowStale = fixture.CrearUnidadTrabajoAdicional())
            {
                var lnStale = new ReservacionLN(uowStale, fixture.Mapper, fixture.Reloj, fixture.Opciones);
                var coConflicto = await lnStale.RegistrarCheckOutAsync(new CheckOutRequestDTO
                {
                    ReservacionId = reservaId,
                    MontoPagoFinal = 126.00m,
                    MetodoPagoFinal = MetodoPagoConst.Efectivo,
                    RowVersion = staleRowVersion
                });

                Assert.False(coConflicto.Success);
                Assert.Equal(409, coConflicto.StatusCode);
            }

            await using var ctxVerif = fixture.CrearContextoAdicional();
            var pagosDb = await ctxVerif.Pagos.AsNoTracking().Where(p => p.ReservacionId == reservaId).ToListAsync();
            var resDb = await ctxVerif.Reservaciones.AsNoTracking().FirstAsync(r => r.Id == reservaId);
            var habDb = await ctxVerif.Habitaciones.AsNoTracking().FirstAsync(h => h.Id == hab101.Id);

            Assert.Single(pagosDb); // El pago final NO quedó huérfano
            Assert.Equal(EstadoReservacion.EnCurso, resDb.Estado);
            Assert.Equal(EstadoHabitacion.Ocupada, habDb.EstadoOperativo);
        }

        [Fact]
        public async Task CheckIn_BloqueaDiaSalidaYOtraReservaEnCursoYRowVersionObsoleto()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var ln = CrearLn(fixture);

            var cliente = await fixture.Context.Clientes.AsNoTracking()
                .FirstAsync(c => !c.EsClienteFrecuente);
            var hab101 = await fixture.Context.Habitaciones.AsNoTracking()
                .FirstAsync(h => h.Numero == "101");
            var hab201 = await fixture.Context.Habitaciones.AsNoTracking()
                .FirstAsync(h => h.Numero == "201");

            DateOnly hoy = fixture.Reloj.HoyHotel;

            // 1. Check-in en el día exacto de FechaFin -> 400 (ventana estricta [FechaInicio, FechaFin))
            var resDiaSalida = new Reservacione
            {
                Codigo = "RES-CI-FIN-01",
                ClienteId = cliente.Id,
                HabitacionId = hab201.Id,
                FechaInicio = hoy.AddDays(-2),
                FechaFin = hoy,
                Estado = EstadoReservacion.Confirmada,
                CantidadHuespedes = 1,
                SubtotalHospedaje = 300m,
                Impuestos = 48m,
                CostoTotal = 348m,
                MontoAnticipoRequerido = 104.40m,
                FechaCreacion = fixture.Reloj.UtcNow.AddDays(-3)
            };
            fixture.Context.Reservaciones.Add(resDiaSalida);

            // 2. Otra reserva EnCurso en hab 101 bloquea nuevo check-in con 409 aunque hab esté Disponible
            var resOtraEnCurso = new Reservacione
            {
                Codigo = "RES-CI-ENCURSO-01",
                ClienteId = cliente.Id,
                HabitacionId = hab101.Id,
                FechaInicio = hoy.AddDays(-2),
                FechaFin = hoy,
                Estado = EstadoReservacion.EnCurso,
                CantidadHuespedes = 1,
                SubtotalHospedaje = 200m,
                Impuestos = 32m,
                CostoTotal = 232m,
                MontoAnticipoRequerido = 69.60m,
                FechaCreacion = fixture.Reloj.UtcNow.AddDays(-3)
            };
            var resHoy = new Reservacione
            {
                Codigo = "RES-CI-HOY-02",
                ClienteId = cliente.Id,
                HabitacionId = hab101.Id,
                FechaInicio = hoy,
                FechaFin = hoy.AddDays(2),
                Estado = EstadoReservacion.Confirmada,
                CantidadHuespedes = 1,
                SubtotalHospedaje = 200m,
                Impuestos = 32m,
                CostoTotal = 232m,
                MontoAnticipoRequerido = 69.60m,
                FechaCreacion = fixture.Reloj.UtcNow.AddDays(-1)
            };
            fixture.Context.Reservaciones.AddRange(resOtraEnCurso, resHoy);
            await fixture.Context.SaveChangesAsync();
            fixture.Context.ChangeTracker.Clear();

            var ciDiaSalida = await ln.RegistrarCheckInAsync(new CheckInRequestDTO
            {
                ReservacionId = resDiaSalida.Id,
                LlavesAsignadas = "LLAVE-201"
            });
            Assert.False(ciDiaSalida.Success);
            Assert.Equal(400, ciDiaSalida.StatusCode);

            var ciOtraEnCurso = await ln.RegistrarCheckInAsync(new CheckInRequestDTO
            {
                ReservacionId = resHoy.Id,
                LlavesAsignadas = "LLAVE-101"
            });
            Assert.False(ciOtraEnCurso.Success);
            Assert.Equal(409, ciOtraEnCurso.StatusCode);

            // Cerrar la otra reserva EnCurso y probar RowVersion obsoleto en Check-in -> 409
            var otraTracked = await fixture.Context.Reservaciones.FirstAsync(r => r.Id == resOtraEnCurso.Id);
            otraTracked.Estado = EstadoReservacion.Completada;
            await fixture.Context.SaveChangesAsync();
            fixture.Context.ChangeTracker.Clear();

            var obtenida = await ln.ObtenerPorIdAsync(resHoy.Id);
            Assert.True(obtenida.Success, obtenida.Error);
            byte[] rvObsoleto = [.. obtenida.Data!.RowVersion!];

            await using (var uow2 = fixture.CrearUnidadTrabajoAdicional())
            {
                var r2 = await uow2.TReservacion.ObtenerEntidadAsync(r => r.Id == resHoy.Id);
                r2.Data!.Observaciones = "Actualizada antes de check-in";
                var upd2 = await uow2.TReservacion.ModificarAsync(r2.Data);
                Assert.True(upd2.Success, upd2.Error);
            }

            await using (var uowStale = fixture.CrearUnidadTrabajoAdicional())
            {
                var lnStale = new ReservacionLN(uowStale, fixture.Mapper, fixture.Reloj, fixture.Opciones);
                var ciStale = await lnStale.RegistrarCheckInAsync(new CheckInRequestDTO
                {
                    ReservacionId = resHoy.Id,
                    LlavesAsignadas = "LLAVE-101",
                    RowVersion = rvObsoleto
                });
                Assert.False(ciStale.Success);
                Assert.Equal(409, ciStale.StatusCode);
            }

            await using var ctxVerif = fixture.CrearContextoAdicional();
            var habFinal = await ctxVerif.Habitaciones.AsNoTracking().FirstAsync(h => h.Id == hab101.Id);
            Assert.Equal(EstadoHabitacion.Disponible, habFinal.EstadoOperativo);
        }

        [Fact]
        public async Task ReservacionLN_FailClosed_FalloEnRepositorioBloqueaYHaceRollback()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var lnReal = CrearLn(fixture);

            var cliente = await fixture.Context.Clientes.AsNoTracking()
                .FirstAsync(c => !c.EsClienteFrecuente);
            var hab101 = await fixture.Context.Habitaciones.AsNoTracking()
                .FirstAsync(h => h.Numero == "101");
            DateOnly hoy = fixture.Reloj.HoyHotel;

            // Crear reserva PendientePago con pago del 30% y otra EnCurso para probar fail-closed
            var crearPendiente = await lnReal.CrearReservacionAsync(new CrearReservacionRequestDTO
            {
                ClienteId = cliente.Id,
                HabitacionId = hab101.Id,
                FechaInicio = hoy.AddDays(5),
                FechaFin = hoy.AddDays(7),
                CantidadHuespedes = 1,
                ConfirmarConAnticipo = false
            });
            Assert.True(crearPendiente.Success, crearPendiente.Error);

            var hab201 = await fixture.Context.Habitaciones.AsNoTracking()
                .FirstAsync(h => h.Numero == "201");
            var crearHoy = await lnReal.CrearReservacionAsync(new CrearReservacionRequestDTO
            {
                ClienteId = cliente.Id,
                HabitacionId = hab201.Id,
                FechaInicio = hoy,
                FechaFin = hoy.AddDays(2),
                CantidadHuespedes = 1,
                ConfirmarConAnticipo = true,
                MontoAnticipoPagado = 339.00m,
                MetodoPagoAnticipo = MetodoPagoConst.Efectivo
            });
            Assert.True(crearHoy.Success, crearHoy.Error);

            var ciHoy = await lnReal.RegistrarCheckInAsync(new CheckInRequestDTO
            {
                ReservacionId = crearHoy.Data!.Id,
                LlavesAsignadas = "LLAVE-201"
            });
            Assert.True(ciHoy.Success, ciHoy.Error);

            var uowFallo = new UnidadTrabajoFalloContarStub(fixture.UnidadTrabajo);
            var lnFallo = new ReservacionLN(uowFallo, fixture.Mapper, fixture.Reloj, fixture.Opciones);

            // 1. CotizarAsync fail-closed cuando ContarAsync falla
            var cotFallo = await lnFallo.CotizarAsync(new CotizacionRequestDTO
            {
                HabitacionId = hab101.Id,
                FechaInicio = hoy.AddDays(10),
                FechaFin = hoy.AddDays(12),
                CantidadHuespedes = 1
            });
            Assert.False(cotFallo.Success);
            Assert.Equal(500, cotFallo.StatusCode);

            // 2. ConfirmarReservacionAsync fail-closed cuando ContarAsync de colisiones falla
            var confFallo = await lnFallo.ConfirmarReservacionAsync(crearPendiente.Data!.Id);
            Assert.False(confFallo.Success);
            Assert.Equal(500, confFallo.StatusCode);

            // 3. RegistrarCheckOutAsync fail-closed cuando TPedidoRestaurante.ContarAsync falla
            var coFallo = await lnFallo.RegistrarCheckOutAsync(new CheckOutRequestDTO
            {
                ReservacionId = crearHoy.Data.Id
            });
            Assert.False(coFallo.Success);
            Assert.Equal(500, coFallo.StatusCode);
            Assert.True(uowFallo.Rollbacks >= 2);

            // 4. Excepción secundaria dentro de RollbackAsync no escapa y DiscardChanges sigue ejecutándose
            await using var uowBaseSecundario = fixture.CrearUnidadTrabajoAdicional();
            var uowRollbackFalla = new UnidadTrabajoFalloContarStub(uowBaseSecundario)
            {
                LanzarEnRollback = true
            };
            var lnRollbackFalla = new ReservacionLN(uowRollbackFalla, fixture.Mapper, fixture.Reloj, fixture.Opciones);

            var confConRollbackRoto = await lnRollbackFalla.ConfirmarReservacionAsync(crearPendiente.Data.Id);
            Assert.False(confConRollbackRoto.Success);
            Assert.Equal(500, confConRollbackRoto.StatusCode);
            Assert.Equal(1, uowRollbackFalla.Rollbacks);
            Assert.Equal(1, uowRollbackFalla.DiscardCalls);
        }

        [Fact]
        public async Task CheckOut_FalloAlActualizarHabitacion_RevierteReservaYPagoFinal_YExcluyePedidosCanceladosDeSumaSql()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var ln = CrearLn(fixture);

            var cliente = await fixture.Context.Clientes.AsNoTracking()
                .FirstAsync(c => !c.EsClienteFrecuente);
            var hab101 = await fixture.Context.Habitaciones.AsNoTracking()
                .FirstAsync(h => h.Numero == "101");
            DateOnly hoy = fixture.Reloj.HoyHotel;

            // 2 noches Simple = 232.00; anticipo = 80.00
            var crearRes = await ln.CrearReservacionAsync(new CrearReservacionRequestDTO
            {
                ClienteId = cliente.Id,
                HabitacionId = hab101.Id,
                FechaInicio = hoy,
                FechaFin = hoy.AddDays(2),
                CantidadHuespedes = 1,
                ConfirmarConAnticipo = true,
                MontoAnticipoPagado = 80.00m,
                MetodoPagoAnticipo = MetodoPagoConst.Efectivo
            });
            Assert.True(crearRes.Success, crearRes.Error);
            int reservaId = crearRes.Data!.Id;

            // Agregar segundo pago parcial de 20.00 (total pagado = 100.00)
            fixture.Context.Pagos.Add(new Pago
            {
                ReservacionId = reservaId,
                Monto = 20.00m,
                MetodoPago = MetodoPagoConst.TransferenciaBancaria,
                FechaPago = fixture.Reloj.UtcNow,
                ReferenciaTransaccion = "TRF-PARCIAL-2",
                TipoComprobante = TipoComprobanteConst.Recibo,
                NumeroComprobante = $"REC-{reservaId:D4}-2"
            });
            await fixture.Context.SaveChangesAsync();
            fixture.Context.ChangeTracker.Clear();

            var ciRes = await ln.RegistrarCheckInAsync(new CheckInRequestDTO
            {
                ReservacionId = reservaId,
                LlavesAsignadas = "LLAVE-101"
            });
            Assert.True(ciRes.Success, ciRes.Error);

            // Cancelar en estado EnCurso debe rechazarse con 400
            var cancelEnCurso = await ln.CancelarReservacionAsync(reservaId, "Intento inválido");
            Assert.False(cancelEnCurso.Success);
            Assert.Equal(400, cancelEnCurso.StatusCode);

            // 2 pedidos Entregado (15.50 + 24.50 = 40.00) + 1 Cancelado (99.00, debe excluirse)
            fixture.Context.PedidosRestaurantes.AddRange(
                new PedidosRestaurante
                {
                    ReservacionId = reservaId,
                    FechaPedido = fixture.Reloj.UtcNow,
                    FechaHoraDeseada = fixture.Reloj.UtcNow.AddMinutes(20),
                    EstadoPedido = EstadoPedidoConst.Entregado,
                    Subtotal = 15.50m,
                    RecargoServicio = 0m,
                    Total = 15.50m,
                    EsRoomService = false,
                    NumeroMesa = "M1"
                },
                new PedidosRestaurante
                {
                    ReservacionId = reservaId,
                    FechaPedido = fixture.Reloj.UtcNow,
                    FechaHoraDeseada = fixture.Reloj.UtcNow.AddMinutes(30),
                    EstadoPedido = EstadoPedidoConst.Entregado,
                    Subtotal = 20.00m,
                    RecargoServicio = 4.50m,
                    Total = 24.50m,
                    EsRoomService = true
                },
                new PedidosRestaurante
                {
                    ReservacionId = reservaId,
                    FechaPedido = fixture.Reloj.UtcNow,
                    FechaHoraDeseada = fixture.Reloj.UtcNow.AddMinutes(40),
                    EstadoPedido = EstadoPedidoConst.Cancelado,
                    Subtotal = 99.00m,
                    RecargoServicio = 0m,
                    Total = 99.00m,
                    EsRoomService = false,
                    NumeroMesa = "M2"
                });
            await fixture.Context.SaveChangesAsync();
            fixture.Context.ChangeTracker.Clear();

            // Total esperado: 226.00 + 40.00 - 100.00 = 166.00
            // 1. Fallo en THabitacion.ModificarAsync a mitad de transacción -> revierte reserva Y pago final
            await using (var uowBase = fixture.CrearUnidadTrabajoAdicional())
            {
                var uowFalloHab = new UnidadTrabajoFalloModificarHabitacionStub(uowBase);
                var lnFalloHab = new ReservacionLN(uowFalloHab, fixture.Mapper, fixture.Reloj, fixture.Opciones);

                var coFallo = await lnFalloHab.RegistrarCheckOutAsync(new CheckOutRequestDTO
                {
                    ReservacionId = reservaId,
                    MontoPagoFinal = 166.00m,
                    MetodoPagoFinal = MetodoPagoConst.Efectivo
                });

                Assert.False(coFallo.Success);
                Assert.Equal(500, coFallo.StatusCode);
                Assert.Equal(1, uowFalloHab.Rollbacks);
            }

            await using (var ctxVerif = fixture.CrearContextoAdicional())
            {
                var reservaTrasFallo = await ctxVerif.Reservaciones.AsNoTracking().FirstAsync(r => r.Id == reservaId);
                var pagosTrasFallo = await ctxVerif.Pagos.AsNoTracking().CountAsync(p => p.ReservacionId == reservaId);
                var habTrasFallo = await ctxVerif.Habitaciones.AsNoTracking().FirstAsync(h => h.Id == hab101.Id);

                Assert.Equal(EstadoReservacion.EnCurso, reservaTrasFallo.Estado);
                Assert.Null(reservaTrasFallo.FechaCheckOutReal);
                Assert.Equal(2, pagosTrasFallo);
                Assert.Equal(EstadoHabitacion.Ocupada, habTrasFallo.EstadoOperativo);
            }

            // 2. Check-out real con saldo exacto 166.00 (excluye pedido cancelado de 99.00) -> 200
            var coOk = await ln.RegistrarCheckOutAsync(new CheckOutRequestDTO
            {
                ReservacionId = reservaId,
                MontoPagoFinal = 166.00m,
                MetodoPagoFinal = MetodoPagoConst.Efectivo
            });
            Assert.True(coOk.Success, coOk.Error);
            Assert.Equal(40.00m, coOk.Data!.TotalRestaurante);
            Assert.Equal(266.00m, coOk.Data.TotalGeneral);
            Assert.Equal(0m, coOk.Data.SaldoPendiente);

            // Cancelar en estado Completada debe rechazarse con 400
            var cancelCompletada = await ln.CancelarReservacionAsync(reservaId, "Ya finalizó");
            Assert.False(cancelCompletada.Success);
            Assert.Equal(400, cancelCompletada.StatusCode);
        }

        [Fact]
        public async Task CrearYModificar_ResuelveColisionComprobanteAnticipo_YSincronizaCambioHabitacionYFechaFinVencida()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var ln = CrearLn(fixture);

            var cliente = await fixture.Context.Clientes.AsNoTracking()
                .FirstAsync(c => !c.EsClienteFrecuente);
            var hab101 = await fixture.Context.Habitaciones.AsNoTracking()
                .FirstAsync(h => h.Numero == "101");
            var hab201 = await fixture.Context.Habitaciones.AsNoTracking()
                .FirstAsync(h => h.Numero == "201");
            DateOnly hoy = fixture.Reloj.HoyHotel;

            // Crear reserva 1 (ID = N) y sembrar un comprobante personalizado que colisionaría con REC-{N+1:D4}-1
            var res1 = await ln.CrearReservacionAsync(new CrearReservacionRequestDTO
            {
                ClienteId = cliente.Id,
                HabitacionId = hab101.Id,
                FechaInicio = hoy,
                FechaFin = hoy.AddDays(2),
                CantidadHuespedes = 1,
                ConfirmarConAnticipo = true,
                MontoAnticipoPagado = 100.00m,
                MetodoPagoAnticipo = MetodoPagoConst.Efectivo
            });
            Assert.True(res1.Success, res1.Error);

            int siguienteIdEsperado = res1.Data!.Id + 1;
            string comprobanteOcupado = $"REC-{siguienteIdEsperado:D4}-1";
            fixture.Context.Pagos.Add(new Pago
            {
                ReservacionId = res1.Data.Id,
                Monto = 10.00m,
                MetodoPago = MetodoPagoConst.Efectivo,
                FechaPago = fixture.Reloj.UtcNow,
                TipoComprobante = TipoComprobanteConst.Recibo,
                NumeroComprobante = comprobanteOcupado
            });
            await fixture.Context.SaveChangesAsync();
            fixture.Context.ChangeTracker.Clear();

            // Crear reserva 2 (ID = N+1) con anticipo -> no debe fallar por colisión de NumeroComprobante
            var res2 = await ln.CrearReservacionAsync(new CrearReservacionRequestDTO
            {
                ClienteId = cliente.Id,
                HabitacionId = hab201.Id,
                FechaInicio = hoy.AddDays(3),
                FechaFin = hoy.AddDays(5),
                CantidadHuespedes = 1,
                ConfirmarConAnticipo = true,
                MontoAnticipoPagado = 150.00m,
                MetodoPagoAnticipo = MetodoPagoConst.Efectivo
            });
            Assert.True(res2.Success, res2.Error);
            Assert.Equal(201, res2.StatusCode);

            var pagoRes2 = await fixture.Context.Pagos.AsNoTracking()
                .SingleAsync(p => p.ReservacionId == res2.Data!.Id);
            Assert.NotEqual(comprobanteOcupado, pagoRes2.NumeroComprobante);

            // Mover reserva 1 (hoy) de hab 101 -> hab 201: hab 101 vuelve a Disponible y hab 201 pasa a Reservada
            var modHab = await ln.ModificarReservacionAsync(res1.Data.Id, new ModificarReservacionRequestDTO
            {
                HabitacionId = hab201.Id,
                FechaInicio = hoy,
                FechaFin = hoy.AddDays(2),
                CantidadHuespedes = 1,
                RowVersion = res1.Data.RowVersion
            });
            Assert.True(modHab.Success, modHab.Error);
            Assert.Equal(EstadoReservacion.Confirmada, modHab.Data!.Estado);

            var hab101Db = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync(h => h.Id == hab101.Id);
            var hab201Db = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync(h => h.Id == hab201.Id);
            Assert.Equal(EstadoHabitacion.Disponible, hab101Db.EstadoOperativo);
            Assert.Equal(EstadoHabitacion.Reservada, hab201Db.EstadoOperativo);

            // Reserva con FechaInicio en el pasado no puede mover FechaFin a hoy o antes (400)
            var resPasada = new Reservacione
            {
                Codigo = "RES-MOD-PAST-01",
                ClienteId = cliente.Id,
                HabitacionId = hab101.Id,
                FechaInicio = hoy.AddDays(-2),
                FechaFin = hoy.AddDays(2),
                Estado = EstadoReservacion.PendientePago,
                CantidadHuespedes = 1,
                SubtotalHospedaje = 400m,
                Impuestos = 64m,
                CostoTotal = 464m,
                MontoAnticipoRequerido = 139.20m,
                FechaCreacion = fixture.Reloj.UtcNow.AddDays(-3)
            };
            fixture.Context.Reservaciones.Add(resPasada);
            await fixture.Context.SaveChangesAsync();
            fixture.Context.ChangeTracker.Clear();

            var modFechaFinHoy = await ln.ModificarReservacionAsync(resPasada.Id, new ModificarReservacionRequestDTO
            {
                HabitacionId = hab101.Id,
                FechaInicio = hoy.AddDays(-2),
                FechaFin = hoy,
                CantidadHuespedes = 1
            });
            Assert.False(modFechaFinHoy.Success);
            Assert.Equal(400, modFechaFinHoy.StatusCode);
        }

        private sealed class RepositorioFalloModificarStub<TEntity> : IRepositorioAD<TEntity>
            where TEntity : class
        {
            private readonly IRepositorioAD<TEntity> _inner;
            public RepositorioFalloModificarStub(IRepositorioAD<TEntity> inner) => _inner = inner;

            public Task<Result<TEntity>> InsertarAsync(TEntity objEntidad) => _inner.InsertarAsync(objEntidad);
            public Task<Result<TEntity>> ModificarAsync(TEntity objEntidad) =>
                Task.FromResult(Result<TEntity>.Fail("Error interno de persistencia.", 500));
            public Task<Result<bool>> EliminarAsync(TEntity objEntidad) => _inner.EliminarAsync(objEntidad);
            public void AplicarRowVersionOriginal(TEntity objEntidad, byte[] rowVersion) => _inner.AplicarRowVersionOriginal(objEntidad, rowVersion);
            public Task<Result<IEnumerable<TEntity>>> ListarAsync(List<string>? objIncludes = null) => _inner.ListarAsync(objIncludes);
            public Task<Result<IEnumerable<TEntity>>> BuscarAsync(Expression<Func<TEntity, bool>> objPredicado, List<string>? objIncludes = null) => _inner.BuscarAsync(objPredicado, objIncludes);
            public Task<Result<TEntity?>> ObtenerEntidadAsync(Expression<Func<TEntity, bool>> objPredicado, List<string>? objIncludes = null) => _inner.ObtenerEntidadAsync(objPredicado, objIncludes);
            public Task<Result<int?>> ContarAsync(Expression<Func<TEntity, bool>> objPredicado, List<string>? objIncludes = null) => _inner.ContarAsync(objPredicado, objIncludes);
            public IQueryable<TEntity> ObtenerQueryable(bool tracking = false) => _inner.ObtenerQueryable(tracking);
            public Task<Result<List<TResult>>> EjecutarConsultaAsync<TResult>(Func<IQueryable<TEntity>, IQueryable<TResult>> consulta, bool tracking = false) => _inner.EjecutarConsultaAsync(consulta, tracking);
            public Task<Result<TResult?>> EjecutarPrimeroAsync<TResult>(Func<IQueryable<TEntity>, IQueryable<TResult>> consulta, bool tracking = false) => _inner.EjecutarPrimeroAsync(consulta, tracking);
        }

        private sealed class UnidadTrabajoFalloModificarHabitacionStub : IUnidadTrabajoEF
        {
            private readonly IUnidadTrabajoEF _inner;
            public int Rollbacks { get; private set; }

            public UnidadTrabajoFalloModificarHabitacionStub(IUnidadTrabajoEF inner) => _inner = inner;

            public IRepositorioAD<TiposHabitacion> TTipoHabitacion => _inner.TTipoHabitacion;
            public IRepositorioAD<Habitacione> THabitacion => new RepositorioFalloModificarStub<Habitacione>(_inner.THabitacion);
            public IRepositorioAD<Cliente> TCliente => _inner.TCliente;
            public IRepositorioAD<Reservacione> TReservacion => _inner.TReservacion;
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
            public void Rollback() { Rollbacks++; _inner.Rollback(); }
            public Task RollbackAsync() { Rollbacks++; return _inner.RollbackAsync(); }
            public void DiscardChanges() => _inner.DiscardChanges();
            public void CerrarConexion() => _inner.CerrarConexion();
            public Task<bool> PuedeConectarAsync() => _inner.PuedeConectarAsync();
            public void Dispose() { }
            public ValueTask DisposeAsync() => ValueTask.CompletedTask;
        }

        private sealed class RepositorioFalloContarStub<TEntity> : IRepositorioAD<TEntity>
            where TEntity : class
        {
            private readonly IRepositorioAD<TEntity> _inner;
            public RepositorioFalloContarStub(IRepositorioAD<TEntity> inner) => _inner = inner;

            public Task<Result<TEntity>> InsertarAsync(TEntity objEntidad) => _inner.InsertarAsync(objEntidad);
            public Task<Result<TEntity>> ModificarAsync(TEntity objEntidad) => _inner.ModificarAsync(objEntidad);
            public Task<Result<bool>> EliminarAsync(TEntity objEntidad) => _inner.EliminarAsync(objEntidad);
            public void AplicarRowVersionOriginal(TEntity objEntidad, byte[] rowVersion) => _inner.AplicarRowVersionOriginal(objEntidad, rowVersion);
            public Task<Result<IEnumerable<TEntity>>> ListarAsync(List<string>? objIncludes = null) => _inner.ListarAsync(objIncludes);
            public Task<Result<IEnumerable<TEntity>>> BuscarAsync(Expression<Func<TEntity, bool>> objPredicado, List<string>? objIncludes = null) => _inner.BuscarAsync(objPredicado, objIncludes);
            public Task<Result<TEntity?>> ObtenerEntidadAsync(Expression<Func<TEntity, bool>> objPredicado, List<string>? objIncludes = null) => _inner.ObtenerEntidadAsync(objPredicado, objIncludes);
            public Task<Result<int?>> ContarAsync(Expression<Func<TEntity, bool>> objPredicado, List<string>? objIncludes = null) =>
                Task.FromResult(Result<int?>.Fail("Error interno de persistencia.", 500));
            public IQueryable<TEntity> ObtenerQueryable(bool tracking = false) => _inner.ObtenerQueryable(tracking);
            public Task<Result<List<TResult>>> EjecutarConsultaAsync<TResult>(Func<IQueryable<TEntity>, IQueryable<TResult>> consulta, bool tracking = false) => _inner.EjecutarConsultaAsync(consulta, tracking);
            public Task<Result<TResult?>> EjecutarPrimeroAsync<TResult>(Func<IQueryable<TEntity>, IQueryable<TResult>> consulta, bool tracking = false) => _inner.EjecutarPrimeroAsync(consulta, tracking);
        }

        private sealed class UnidadTrabajoFalloContarStub : IUnidadTrabajoEF
        {
            private readonly IUnidadTrabajoEF _inner;
            public int Rollbacks { get; private set; }
            public int DiscardCalls { get; private set; }
            public bool LanzarEnRollback { get; set; }

            public UnidadTrabajoFalloContarStub(IUnidadTrabajoEF inner) => _inner = inner;

            public IRepositorioAD<TiposHabitacion> TTipoHabitacion => _inner.TTipoHabitacion;
            public IRepositorioAD<Habitacione> THabitacion => _inner.THabitacion;
            public IRepositorioAD<Cliente> TCliente => _inner.TCliente;
            public IRepositorioAD<Reservacione> TReservacion => new RepositorioFalloContarStub<Reservacione>(_inner.TReservacion);
            public IRepositorioAD<Pago> TPago => _inner.TPago;
            public IRepositorioAD<CategoriasPlatillo> TCategoriaPlatillo => _inner.TCategoriaPlatillo;
            public IRepositorioAD<Platillo> TPlatillo => _inner.TPlatillo;
            public IRepositorioAD<PedidosRestaurante> TPedidoRestaurante => new RepositorioFalloContarStub<PedidosRestaurante>(_inner.TPedidoRestaurante);
            public IRepositorioAD<DetallePedido> TDetallePedido => _inner.TDetallePedido;
            public IRepositorioAD<Usuario> TUsuario => _inner.TUsuario;

            public int Completar() => _inner.Completar();
            public Task<int> CompletarAsync() => _inner.CompletarAsync();
            public void EmpezarTransaccion(IsolationLevel isolationLevel = IsolationLevel.ReadCommitted) => _inner.EmpezarTransaccion(isolationLevel);
            public Task EmpezarTransaccionAsync(IsolationLevel isolationLevel = IsolationLevel.ReadCommitted) => _inner.EmpezarTransaccionAsync(isolationLevel);
            public void CompletarTran() => _inner.CompletarTran();
            public Task CompletarTranAsync() => _inner.CompletarTranAsync();
            public void Rollback() { Rollbacks++; _inner.Rollback(); }
            public async Task RollbackAsync()
            {
                Rollbacks++;
                await _inner.RollbackAsync();
                if (LanzarEnRollback)
                    throw new InvalidOperationException("Conexión abortada durante el rollback.");
            }
            public void DiscardChanges() { DiscardCalls++; _inner.DiscardChanges(); }
            public void CerrarConexion() => _inner.CerrarConexion();
            public Task<bool> PuedeConectarAsync() => _inner.PuedeConectarAsync();
            public void Dispose() { }
            public ValueTask DisposeAsync() => ValueTask.CompletedTask;
        }
    }
}
