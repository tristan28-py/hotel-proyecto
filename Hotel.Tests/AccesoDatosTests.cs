using Hotel.AccesoDatos.Contexto;
using Hotel.AccesoDatos.Implementaciones;
using Hotel.Dominio.Entidades;
using Hotel.Dominio.Enums;
using Hotel.Tests.Infraestructura;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Hotel.Tests
{
    public class AccesoDatosTests
    {
        [Fact]
        public async Task DiscardChanges_NoLanzaInvalidOperationException_AlDescartarEntidadAgregadaYModificada()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);

            var existente = await fixture.Context.TiposHabitacions.FirstAsync();
            string nombreOriginal = existente.Nombre;
            existente.Nombre = "NombreModificadoSinGuardar";

            var agregada = new TiposHabitacion
            {
                Nombre = "TipoTemporalSinGuardar",
                Descripcion = "Debe quedar detached",
                CapacidadAdultos = 2,
                CapacidadNinos = 0,
                PrecioBasePorNoche = 99.00m
            };
            fixture.Context.TiposHabitacions.Add(agregada);

            var excepcion = Record.Exception(() => fixture.UnidadTrabajo.DiscardChanges());

            Assert.Null(excepcion);
            Assert.Equal(EntityState.Detached, fixture.Context.Entry(agregada).State);
            Assert.Equal(EntityState.Unchanged, fixture.Context.Entry(existente).State);
            Assert.Equal(nombreOriginal, existente.Nombre);
        }

        [Fact]
        public async Task AplicarRowVersionOriginal_ConTokenObsoleto_Retorna409ConMensajeAmigable()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);

            var cliente = await fixture.Context.Clientes.AsNoTracking().FirstAsync();
            var habitacion = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync();

            var nuevaReserva = new Reservacione
            {
                Codigo = "RES-TEST-CONC-01",
                ClienteId = cliente.Id,
                HabitacionId = habitacion.Id,
                FechaInicio = fixture.Reloj.HoyHotel.AddDays(2),
                FechaFin = fixture.Reloj.HoyHotel.AddDays(4),
                Estado = EstadoReservacion.PendientePago,
                CantidadHuespedes = 1,
                SubtotalHospedaje = 200m,
                Impuestos = 32m,
                CostoTotal = 232m,
                MontoAnticipoRequerido = 69.60m,
                Observaciones = "Versión inicial",
                FechaCreacion = fixture.Reloj.UtcNow
            };

            var resInsert = await fixture.UnidadTrabajo.TReservacion.InsertarAsync(nuevaReserva);
            Assert.True(resInsert.Success, resInsert.Error);
            Assert.NotNull(resInsert.Data!.RowVersion);
            Assert.NotEmpty(resInsert.Data.RowVersion);

            byte[] tokenOriginal = [.. resInsert.Data.RowVersion];
            int reservacionId = resInsert.Data.Id;

            // Simular un segundo usuario actualizando primero la misma reservación
            await using (var uowUsuario2 = fixture.CrearUnidadTrabajoAdicional())
            {
                var resObtener2 = await uowUsuario2.TReservacion.ObtenerEntidadAsync(r => r.Id == reservacionId);
                Assert.True(resObtener2.Success);
                Assert.NotNull(resObtener2.Data);

                resObtener2.Data!.Observaciones = "Actualizada por usuario 2";
                var resMod2 = await uowUsuario2.TReservacion.ModificarAsync(resObtener2.Data);
                Assert.True(resMod2.Success, resMod2.Error);
                Assert.NotNull(resMod2.Data!.RowVersion);
                Assert.False(tokenOriginal.SequenceEqual(resMod2.Data.RowVersion));
            }

            // Simular una tercera petición que trae el token obsoleto desde el cliente HTTP
            await using (var uowStale = fixture.CrearUnidadTrabajoAdicional())
            {
                var resObtenerStale = await uowStale.TReservacion.ObtenerEntidadAsync(r => r.Id == reservacionId);
                Assert.True(resObtenerStale.Success);
                var entidadStale = resObtenerStale.Data!;

                entidadStale.Observaciones = "Intento con RowVersion obsoleto";
                uowStale.TReservacion.AplicarRowVersionOriginal(entidadStale, tokenOriginal);

                var resConflicto = await uowStale.TReservacion.ModificarAsync(entidadStale);
                Assert.False(resConflicto.Success);
                Assert.Equal(409, resConflicto.StatusCode);
                Assert.False(string.IsNullOrWhiteSpace(resConflicto.Error));
                Assert.DoesNotContain("SQLite", resConflicto.Error, StringComparison.OrdinalIgnoreCase);
                Assert.DoesNotContain("DbUpdateConcurrencyException", resConflicto.Error, StringComparison.OrdinalIgnoreCase);
            }

            // Confirmar que los cambios del usuario 2 permanecieron intactos
            await using var ctxVerificacion = fixture.CrearContextoAdicional();
            var finalDb = await ctxVerificacion.Reservaciones.AsNoTracking().FirstAsync(r => r.Id == reservacionId);
            Assert.Equal("Actualizada por usuario 2", finalDb.Observaciones);
        }

        [Fact]
        public async Task AplicarRowVersionOriginal_EntidadDetachedConTokenObsoleto_Retorna409()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);

            var cliente = await fixture.Context.Clientes.AsNoTracking().FirstAsync();
            var habitacion = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync();

            var resInsert = await fixture.UnidadTrabajo.TReservacion.InsertarAsync(new Reservacione
            {
                Codigo = "RES-TEST-DETACHED-01",
                ClienteId = cliente.Id,
                HabitacionId = habitacion.Id,
                FechaInicio = fixture.Reloj.HoyHotel.AddDays(10),
                FechaFin = fixture.Reloj.HoyHotel.AddDays(12),
                Estado = EstadoReservacion.PendientePago,
                CantidadHuespedes = 1,
                SubtotalHospedaje = 200m,
                Impuestos = 32m,
                CostoTotal = 232m,
                MontoAnticipoRequerido = 69.60m,
                Observaciones = "Inicial",
                FechaCreacion = fixture.Reloj.UtcNow
            });
            Assert.True(resInsert.Success, resInsert.Error);
            byte[] tokenOriginal = [.. resInsert.Data!.RowVersion];
            int reservacionId = resInsert.Data.Id;

            await using (var uowUsuario2 = fixture.CrearUnidadTrabajoAdicional())
            {
                var resObtener2 = await uowUsuario2.TReservacion.ObtenerEntidadAsync(r => r.Id == reservacionId);
                Assert.True(resObtener2.Success);
                resObtener2.Data!.Observaciones = "Actualizada por otro proceso";
                var resMod2 = await uowUsuario2.TReservacion.ModificarAsync(resObtener2.Data);
                Assert.True(resMod2.Success, resMod2.Error);
            }

            await using (var ctxDetached = fixture.CrearContextoAdicional())
            await using (var uowDetached = new UnidadTrabajoEF(ctxDetached))
            {
                var entidadDetached = await ctxDetached.Reservaciones
                    .AsNoTracking()
                    .FirstAsync(r => r.Id == reservacionId);
                Assert.Equal(EntityState.Detached, ctxDetached.Entry(entidadDetached).State);

                entidadDetached.Observaciones = "Modificación detached con token viejo";
                uowDetached.TReservacion.AplicarRowVersionOriginal(entidadDetached, tokenOriginal);

                var resConflicto = await uowDetached.TReservacion.ModificarAsync(entidadDetached);
                Assert.False(resConflicto.Success);
                Assert.Equal(409, resConflicto.StatusCode);
                Assert.DoesNotContain("SQLite", resConflicto.Error, StringComparison.OrdinalIgnoreCase);
            }

            await using var ctxCheck = fixture.CrearContextoAdicional();
            var finalDb = await ctxCheck.Reservaciones.AsNoTracking().FirstAsync(r => r.Id == reservacionId);
            Assert.Equal("Actualizada por otro proceso", finalDb.Observaciones);
        }

        [Fact]
        public async Task AplicarRowVersionOriginal_EntidadUnchangedConTokenObsoleto_Retorna409()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);

            var cliente = await fixture.Context.Clientes.AsNoTracking().FirstAsync();
            var habitacion = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync();

            var resInsert = await fixture.UnidadTrabajo.TReservacion.InsertarAsync(new Reservacione
            {
                Codigo = "RES-TEST-UNCHANGED-01",
                ClienteId = cliente.Id,
                HabitacionId = habitacion.Id,
                FechaInicio = fixture.Reloj.HoyHotel.AddDays(15),
                FechaFin = fixture.Reloj.HoyHotel.AddDays(17),
                Estado = EstadoReservacion.PendientePago,
                CantidadHuespedes = 1,
                SubtotalHospedaje = 200m,
                Impuestos = 32m,
                CostoTotal = 232m,
                MontoAnticipoRequerido = 69.60m,
                Observaciones = "Sin cambios de campos",
                FechaCreacion = fixture.Reloj.UtcNow
            });
            Assert.True(resInsert.Success, resInsert.Error);
            byte[] tokenOriginal = [.. resInsert.Data!.RowVersion];
            int reservacionId = resInsert.Data.Id;

            await using (var uowUsuario2 = fixture.CrearUnidadTrabajoAdicional())
            {
                var resObtener2 = await uowUsuario2.TReservacion.ObtenerEntidadAsync(r => r.Id == reservacionId);
                Assert.True(resObtener2.Success);
                resObtener2.Data!.Observaciones = "Rotación previa de RowVersion";
                var resMod2 = await uowUsuario2.TReservacion.ModificarAsync(resObtener2.Data);
                Assert.True(resMod2.Success, resMod2.Error);
            }

            await using var ctxUnchanged = fixture.CrearContextoAdicional();
            await using var uowUnchanged = new UnidadTrabajoEF(ctxUnchanged);

            var resObtener = await uowUnchanged.TReservacion.ObtenerEntidadAsync(r => r.Id == reservacionId);
            Assert.True(resObtener.Success);
            var entidad = resObtener.Data!;

            // No mutar ninguna propiedad escalar: estado debe ser Unchanged
            Assert.Equal(EntityState.Unchanged, ctxUnchanged.Entry(entidad).State);
            uowUnchanged.TReservacion.AplicarRowVersionOriginal(entidad, tokenOriginal);

            var resConflicto = await uowUnchanged.TReservacion.ModificarAsync(entidad);
            Assert.False(resConflicto.Success);
            Assert.Equal(409, resConflicto.StatusCode);
            Assert.DoesNotContain("SQLite", resConflicto.Error, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task InsertarDuplicado_SanitizaErrorSqlYNoFiltraDetallesInternos()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);

            await using var uow = fixture.CrearUnidadTrabajoAdicional();
            var duplicado = new TiposHabitacion
            {
                Nombre = "Simple", // Ya existe en SeedBaseAsync (UQ_TiposHabitacion_Nombre)
                Descripcion = "Duplicado",
                CapacidadAdultos = 1,
                CapacidadNinos = 0,
                PrecioBasePorNoche = 80m
            };

            var res = await uow.TTipoHabitacion.InsertarAsync(duplicado);

            Assert.False(res.Success);
            Assert.Equal(409, res.StatusCode);
            Assert.False(string.IsNullOrWhiteSpace(res.Error));
            Assert.DoesNotContain("UNIQUE constraint failed", res.Error, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("UQ_", res.Error, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("SQLite Error", res.Error, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task InsertarConFkInexistente_SanitizaErrorSqlYNoFiltraDetallesInternos()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);

            await using var uow = fixture.CrearUnidadTrabajoAdicional();
            var habitacionInvalida = new Habitacione
            {
                Numero = "999",
                Piso = 9,
                TipoHabitacionId = 999999,
                EstadoOperativo = EstadoHabitacion.Disponible,
                Activa = true
            };

            var res = await uow.THabitacion.InsertarAsync(habitacionInvalida);

            Assert.False(res.Success);
            Assert.Equal(409, res.StatusCode);
            Assert.False(string.IsNullOrWhiteSpace(res.Error));
            Assert.DoesNotContain("FOREIGN KEY constraint failed", res.Error, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("FK_", res.Error, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("SQLite Error", res.Error, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task EliminarConDependenciasFk_SanitizaErrorSqlYRetorna409()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);

            await using var uow = fixture.CrearUnidadTrabajoAdicional();
            var resTipo = await uow.TTipoHabitacion.ObtenerEntidadAsync(t => t.Nombre == "Simple");
            Assert.True(resTipo.Success);
            Assert.NotNull(resTipo.Data);

            var resEliminar = await uow.TTipoHabitacion.EliminarAsync(resTipo.Data!);

            Assert.False(resEliminar.Success);
            Assert.Equal(409, resEliminar.StatusCode);
            Assert.False(string.IsNullOrWhiteSpace(resEliminar.Error));
            Assert.DoesNotContain("FOREIGN KEY", resEliminar.Error, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("FK_", resEliminar.Error, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("SQLite Error", resEliminar.Error, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task DbUpdateExceptionNoReconocida_Retorna500GenericoSinFiltrarDetallesInternos()
        {
            await using var fixture = await HotelTestFixture.CrearAsync();
            await using var stubContext = new SqliteHotelContextDbUpdateErrorStub(
                fixture.DbOptions,
                new DbUpdateException(
                    "An error occurred while saving the entity changes.",
                    new TimeoutException("Execution Timeout Expired against internal-sql-host-01.")));
            var repo = new RepositorioAD<TiposHabitacion>(stubContext);

            var res = await repo.InsertarAsync(new TiposHabitacion
            {
                Nombre = "TipoTimeout",
                CapacidadAdultos = 1,
                CapacidadNinos = 0,
                PrecioBasePorNoche = 100m
            });

            Assert.False(res.Success);
            Assert.Equal(500, res.StatusCode);
            Assert.Equal("Error interno de persistencia.", res.Error);
            Assert.DoesNotContain("Timeout", res.Error, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("internal-sql-host", res.Error, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task AplicarRowVersionOriginal_ConTokenVigente_PermiteActualizarYRotaRowVersion()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);

            var cliente = await fixture.Context.Clientes.AsNoTracking().FirstAsync();
            var habitacion = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync();

            var resInsert = await fixture.UnidadTrabajo.TReservacion.InsertarAsync(new Reservacione
            {
                Codigo = "RES-TEST-CONC-02",
                ClienteId = cliente.Id,
                HabitacionId = habitacion.Id,
                FechaInicio = fixture.Reloj.HoyHotel.AddDays(5),
                FechaFin = fixture.Reloj.HoyHotel.AddDays(7),
                Estado = EstadoReservacion.PendientePago,
                CantidadHuespedes = 1,
                SubtotalHospedaje = 200m,
                Impuestos = 32m,
                CostoTotal = 232m,
                MontoAnticipoRequerido = 69.60m,
                Observaciones = "Inicial",
                FechaCreacion = fixture.Reloj.UtcNow
            });
            Assert.True(resInsert.Success, resInsert.Error);
            byte[] tokenVigente = [.. resInsert.Data!.RowVersion];
            int id = resInsert.Data.Id;

            await using var uow = fixture.CrearUnidadTrabajoAdicional();
            var resObtener = await uow.TReservacion.ObtenerEntidadAsync(r => r.Id == id);
            Assert.True(resObtener.Success);

            resObtener.Data!.Observaciones = "Actualización válida";
            uow.TReservacion.AplicarRowVersionOriginal(resObtener.Data, tokenVigente);
            var resMod = await uow.TReservacion.ModificarAsync(resObtener.Data);

            Assert.True(resMod.Success, resMod.Error);
            Assert.NotNull(resMod.Data!.RowVersion);
            Assert.False(tokenVigente.SequenceEqual(resMod.Data.RowVersion));
        }

        [Fact]
        public async Task ErrorInesperadoEnRepositorio_Retorna500GenericoSinFiltrarDetallesInternos()
        {
            var fixture = await HotelTestFixture.CrearAsync();
            var uowDisposed = fixture.UnidadTrabajo;
            await fixture.DisposeAsync();

            var res = await uowDisposed.TTipoHabitacion.ListarAsync();

            Assert.False(res.Success);
            Assert.Equal(500, res.StatusCode);
            Assert.Equal("Error interno de persistencia.", res.Error);
            Assert.DoesNotContain("ObjectDisposed", res.Error, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task PuedeConectarAsync_RetornaTrueConConexionActiva()
        {
            await using var fixture = await HotelTestFixture.CrearAsync();

            bool puedeConectar = await fixture.UnidadTrabajo.PuedeConectarAsync();

            Assert.True(puedeConectar);
        }

        private sealed class SqliteHotelContextDbUpdateErrorStub : SqliteHotelContext
        {
            private readonly DbUpdateException _excepcionSimulada;

            public SqliteHotelContextDbUpdateErrorStub(
                DbContextOptions<HotelContext> options,
                DbUpdateException excepcionSimulada)
                : base(options)
            {
                _excepcionSimulada = excepcionSimulada;
            }

            public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
                => Task.FromException<int>(_excepcionSimulada);
        }
    }
}
