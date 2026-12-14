using System.Data;
using System.Linq.Expressions;
using Hotel.Dominio.Entidades;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Dominio.Enums;
using Hotel.Dominio.InterfazAD;
using Hotel.LogicaNegocio.Implementaciones;
using Hotel.LogicaNegocio.Servicios;
using Hotel.Tests.Infraestructura;
using Hotel.Utilitario;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Hotel.Tests
{
    public class CatalogosYClientesLNTests
    {
        [Fact]
        public async Task TipoHabitacion_ReducirCapacidadPorDebajoDeReservaActiva_Retorna409()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var ln = new TipoHabitacionLN(fixture.UnidadTrabajo, fixture.Mapper);

            var tipoDoble = await fixture.Context.TiposHabitacions.AsNoTracking()
                .FirstAsync(t => t.Nombre == "Doble Estándar");
            var hab201 = await fixture.Context.Habitaciones.AsNoTracking()
                .FirstAsync(h => h.Numero == "201");
            var cliente = await fixture.Context.Clientes.AsNoTracking().FirstAsync();

            await InsertarReservacionAsync(
                fixture,
                "RES-TIPO-CAP-01",
                cliente.Id,
                hab201.Id,
                fixture.Reloj.HoyHotel.AddDays(2),
                fixture.Reloj.HoyHotel.AddDays(5),
                EstadoReservacion.Confirmada,
                cantidadHuespedes: 3);

            // Reducir de 4 (2+2) a 2 (2+0) debe bloquear con 409
            var resConflicto = await ln.ModificarAsync(new ETTipoHabitacion
            {
                Id = tipoDoble.Id,
                Nombre = tipoDoble.Nombre,
                Descripcion = tipoDoble.Descripcion,
                CapacidadAdultos = 2,
                CapacidadNinos = 0,
                PrecioBasePorNoche = tipoDoble.PrecioBasePorNoche
            });

            Assert.False(resConflicto.Success);
            Assert.Equal(409, resConflicto.StatusCode);
            Assert.Contains("1", resConflicto.Error);

            // Reducir a 3 (2+1) si cubre los 3 huéspedes activos -> 200
            var resValido = await ln.ModificarAsync(new ETTipoHabitacion
            {
                Id = tipoDoble.Id,
                Nombre = tipoDoble.Nombre,
                Descripcion = "  Actualizada  ",
                CapacidadAdultos = 2,
                CapacidadNinos = 1,
                PrecioBasePorNoche = 155.556m
            });

            Assert.True(resValido.Success, resValido.Error);
            Assert.Equal(200, resValido.StatusCode);
            Assert.Equal(155.56m, resValido.Data!.PrecioBasePorNoche);
            Assert.Equal("Actualizada", resValido.Data.Descripcion);

            // Límites de longitudes y rangos
            var resNombreLargo = await ln.InsertarAsync(new ETTipoHabitacion
            {
                Nombre = new string('X', 81),
                CapacidadAdultos = 2,
                CapacidadNinos = 0,
                PrecioBasePorNoche = 100m
            });
            Assert.False(resNombreLargo.Success);
            Assert.Equal(400, resNombreLargo.StatusCode);

            var resDescLarga = await ln.InsertarAsync(new ETTipoHabitacion
            {
                Nombre = "Tipo Valido",
                Descripcion = new string('D', 301),
                CapacidadAdultos = 2,
                CapacidadNinos = 0,
                PrecioBasePorNoche = 100m
            });
            Assert.False(resDescLarga.Success);
            Assert.Equal(400, resDescLarga.StatusCode);

            var resAdultosAlto = await ln.InsertarAsync(new ETTipoHabitacion
            {
                Nombre = "Tipo Adultos Exceso",
                CapacidadAdultos = 21,
                CapacidadNinos = 0,
                PrecioBasePorNoche = 100m
            });
            Assert.False(resAdultosAlto.Success);
            Assert.Equal(400, resAdultosAlto.StatusCode);

            var resNinosAlto = await ln.InsertarAsync(new ETTipoHabitacion
            {
                Nombre = "Tipo Ninos Exceso",
                CapacidadAdultos = 1,
                CapacidadNinos = 21,
                PrecioBasePorNoche = 100m
            });
            Assert.False(resNinosAlto.Success);
            Assert.Equal(400, resNinosAlto.StatusCode);

            var resPrecioRedondeoCero = await ln.InsertarAsync(new ETTipoHabitacion
            {
                Nombre = "Tipo Micro Precio",
                CapacidadAdultos = 1,
                CapacidadNinos = 0,
                PrecioBasePorNoche = 0.001m
            });
            Assert.False(resPrecioRedondeoCero.Success);
            Assert.Equal(400, resPrecioRedondeoCero.StatusCode);

            var resPrecioExcesivo = await ln.InsertarAsync(new ETTipoHabitacion
            {
                Nombre = "Tipo Mega Precio",
                CapacidadAdultos = 1,
                CapacidadNinos = 0,
                PrecioBasePorNoche = 10_000_000.01m
            });
            Assert.False(resPrecioExcesivo.Success);
            Assert.Equal(400, resPrecioExcesivo.StatusCode);
        }

        [Fact]
        public async Task TipoHabitacion_EliminarConHabitacionInactivaAsociada_Retorna409()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var ln = new TipoHabitacionLN(fixture.UnidadTrabajo, fixture.Mapper);

            var resCrear = await ln.InsertarAsync(new ETTipoHabitacion
            {
                Nombre = "Bungalow Privado",
                Descripcion = "Tipo para prueba de eliminación",
                CapacidadAdultos = 2,
                CapacidadNinos = 1,
                PrecioBasePorNoche = 220m
            });
            Assert.True(resCrear.Success, resCrear.Error);
            Assert.Equal(201, resCrear.StatusCode);
            int tipoId = resCrear.Data!.Id;

            fixture.Context.Habitaciones.Add(new Habitacione
            {
                Numero = "901",
                Piso = 9,
                TipoHabitacionId = tipoId,
                EstadoOperativo = EstadoHabitacion.Bloqueada,
                Activa = false
            });
            await fixture.Context.SaveChangesAsync();
            fixture.Context.ChangeTracker.Clear();

            var resEliminar = await ln.EliminarAsync(tipoId);

            Assert.False(resEliminar.Success);
            Assert.Equal(409, resEliminar.StatusCode);

            // Un tipo sin habitaciones asociadas sí se elimina
            var resTipoLibre = await ln.InsertarAsync(new ETTipoHabitacion
            {
                Nombre = "Tipo Sin Habitaciones",
                CapacidadAdultos = 1,
                CapacidadNinos = 0,
                PrecioBasePorNoche = 90m
            });
            Assert.True(resTipoLibre.Success, resTipoLibre.Error);

            var resEliminarLibre = await ln.EliminarAsync(resTipoLibre.Data!.Id);
            Assert.True(resEliminarLibre.Success, resEliminarLibre.Error);
        }

        [Fact]
        public async Task Habitacion_InsertarConEstadoOcupadaOReservada_Retorna400_YValidaRetorna201()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var ln = new HabitacionLN(fixture.UnidadTrabajo, fixture.Mapper, fixture.Reloj);
            var tipo = await fixture.Context.TiposHabitacions.AsNoTracking().FirstAsync();

            var resOcupada = await ln.InsertarAsync(new ETHabitacion
            {
                Numero = "401",
                Piso = 4,
                TipoHabitacionId = tipo.Id,
                EstadoOperativo = EstadoHabitacion.Ocupada,
                Activa = true
            });
            Assert.False(resOcupada.Success);
            Assert.Equal(400, resOcupada.StatusCode);

            var resReservada = await ln.InsertarAsync(new ETHabitacion
            {
                Numero = "402",
                Piso = 4,
                TipoHabitacionId = tipo.Id,
                EstadoOperativo = EstadoHabitacion.Reservada,
                Activa = true
            });
            Assert.False(resReservada.Success);
            Assert.Equal(400, resReservada.StatusCode);

            var resPisoAlto = await ln.InsertarAsync(new ETHabitacion
            {
                Numero = "403",
                Piso = 101,
                TipoHabitacionId = tipo.Id,
                EstadoOperativo = EstadoHabitacion.Disponible,
                Activa = true
            });
            Assert.False(resPisoAlto.Success);
            Assert.Equal(400, resPisoAlto.StatusCode);

            var resNumLargo = await ln.InsertarAsync(new ETHabitacion
            {
                Numero = "HAB12345678",
                Piso = 4,
                TipoHabitacionId = tipo.Id,
                EstadoOperativo = EstadoHabitacion.Disponible,
                Activa = true
            });
            Assert.False(resNumLargo.Success);
            Assert.Equal(400, resNumLargo.StatusCode);

            var resAmenidadesLargas = await ln.InsertarAsync(new ETHabitacion
            {
                Numero = "404",
                Piso = 4,
                TipoHabitacionId = tipo.Id,
                EstadoOperativo = EstadoHabitacion.Disponible,
                AmenidadesAdicionales = new string('A', 251),
                Activa = true
            });
            Assert.False(resAmenidadesLargas.Success);
            Assert.Equal(400, resAmenidadesLargas.StatusCode);

            var resValida = await ln.InsertarAsync(new ETHabitacion
            {
                Numero = " 405b ",
                Piso = 4,
                TipoHabitacionId = tipo.Id,
                EstadoOperativo = EstadoHabitacion.Disponible,
                AmenidadesAdicionales = "  Vista al jardín  ",
                Activa = true
            });

            Assert.True(resValida.Success, resValida.Error);
            Assert.Equal(201, resValida.StatusCode);
            Assert.Equal("405B", resValida.Data!.Numero);
            Assert.Equal("Vista al jardín", resValida.Data.AmenidadesAdicionales);
        }

        [Fact]
        public async Task Habitacion_CambiarTipoMenorCapacidadConReservaActiva_Retorna409()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var ln = new HabitacionLN(fixture.UnidadTrabajo, fixture.Mapper, fixture.Reloj);

            var tipoSimple = await fixture.Context.TiposHabitacions.AsNoTracking()
                .FirstAsync(t => t.Nombre == "Simple");
            var tipoSuite = await fixture.Context.TiposHabitacions.AsNoTracking()
                .FirstAsync(t => t.Nombre == "Suite Ejecutiva");
            var hab201 = await fixture.Context.Habitaciones.AsNoTracking()
                .FirstAsync(h => h.Numero == "201");
            var cliente = await fixture.Context.Clientes.AsNoTracking().FirstAsync();

            await InsertarReservacionAsync(
                fixture,
                "RES-HAB-TIPO-01",
                cliente.Id,
                hab201.Id,
                fixture.Reloj.HoyHotel.AddDays(3),
                fixture.Reloj.HoyHotel.AddDays(6),
                EstadoReservacion.PendientePago,
                cantidadHuespedes: 3);

            // Cambiar habitación 201 de Doble (cap 4) a Simple (cap 2) debe fallar con 409
            var resConflicto = await ln.ModificarAsync(new ETHabitacion
            {
                Id = hab201.Id,
                Numero = hab201.Numero,
                Piso = hab201.Piso,
                TipoHabitacionId = tipoSimple.Id,
                EstadoOperativo = hab201.EstadoOperativo,
                Activa = hab201.Activa
            });

            Assert.False(resConflicto.Success);
            Assert.Equal(409, resConflicto.StatusCode);

            // Cambiar a Suite Ejecutiva (cap 4 >= 3) sí debe permitirse
            var resValido = await ln.ModificarAsync(new ETHabitacion
            {
                Id = hab201.Id,
                Numero = hab201.Numero,
                Piso = hab201.Piso,
                TipoHabitacionId = tipoSuite.Id,
                EstadoOperativo = hab201.EstadoOperativo,
                Activa = hab201.Activa
            });

            Assert.True(resValido.Success, resValido.Error);
            Assert.Equal(tipoSuite.Id, resValido.Data!.TipoHabitacionId);
        }

        [Fact]
        public async Task Habitacion_CambiarEstadoManualAOcupada_Retorna400_YEnCursoBloqueaCambio409()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var ln = new HabitacionLN(fixture.UnidadTrabajo, fixture.Mapper, fixture.Reloj);

            var hab101 = await fixture.Context.Habitaciones.AsNoTracking()
                .FirstAsync(h => h.Numero == "101");
            var hab301 = await fixture.Context.Habitaciones.AsNoTracking()
                .FirstAsync(h => h.Numero == "301");
            var cliente = await fixture.Context.Clientes.AsNoTracking().FirstAsync();

            // 1. Asignar Ocupada manualmente -> 400 (en CambiarEstadoOperativoAsync y ModificarAsync)
            var resManualOcupada = await ln.CambiarEstadoOperativoAsync(hab101.Id, EstadoHabitacion.Ocupada);
            Assert.False(resManualOcupada.Success);
            Assert.Equal(400, resManualOcupada.StatusCode);

            var resModOcupada = await ln.ModificarAsync(new ETHabitacion
            {
                Id = hab101.Id,
                Numero = hab101.Numero,
                Piso = hab101.Piso,
                TipoHabitacionId = hab101.TipoHabitacionId,
                EstadoOperativo = EstadoHabitacion.Ocupada,
                Activa = true
            });
            Assert.False(resModOcupada.Success);
            Assert.Equal(400, resModOcupada.StatusCode);

            // 2. Habitación con reservación EnCurso bloquea cambio de estado -> 409
            await InsertarReservacionAsync(
                fixture,
                "RES-HAB-ENCURSO-01",
                cliente.Id,
                hab101.Id,
                fixture.Reloj.HoyHotel,
                fixture.Reloj.HoyHotel.AddDays(2),
                EstadoReservacion.EnCurso,
                cantidadHuespedes: 1);

            var resCambioConEnCurso = await ln.CambiarEstadoOperativoAsync(hab101.Id, EstadoHabitacion.EnLimpieza);
            Assert.False(resCambioConEnCurso.Success);
            Assert.Equal(409, resCambioConEnCurso.StatusCode);

            var resModConEnCurso = await ln.ModificarAsync(new ETHabitacion
            {
                Id = hab101.Id,
                Numero = hab101.Numero,
                Piso = hab101.Piso,
                TipoHabitacionId = hab101.TipoHabitacionId,
                EstadoOperativo = EstadoHabitacion.EnMantenimiento,
                Activa = true
            });
            Assert.False(resModConEnCurso.Success);
            Assert.Equal(409, resModConEnCurso.StatusCode);

            // 3. Habitación inactiva bloquea CambiarEstadoOperativoAsync -> 400
            var resDesactivar = await ln.DesactivarAsync(hab301.Id);
            Assert.True(resDesactivar.Success, resDesactivar.Error);

            var resCambioInactiva = await ln.CambiarEstadoOperativoAsync(hab301.Id, EstadoHabitacion.Disponible);
            Assert.False(resCambioInactiva.Success);
            Assert.Equal(400, resCambioInactiva.StatusCode);
        }

        [Fact]
        public async Task Habitacion_PasarAMantenimientoConReservaConfirmadaHoy_Retorna409()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var ln = new HabitacionLN(fixture.UnidadTrabajo, fixture.Mapper, fixture.Reloj);

            var hab101 = await fixture.Context.Habitaciones.AsNoTracking()
                .FirstAsync(h => h.Numero == "101");
            var hab201 = await fixture.Context.Habitaciones.AsNoTracking()
                .FirstAsync(h => h.Numero == "201");
            var cliente = await fixture.Context.Clientes.AsNoTracking().FirstAsync();

            // Reservación Confirmada que cubre HoyHotel
            await InsertarReservacionAsync(
                fixture,
                "RES-MANT-HOY-01",
                cliente.Id,
                hab101.Id,
                fixture.Reloj.HoyHotel,
                fixture.Reloj.HoyHotel.AddDays(2),
                EstadoReservacion.Confirmada,
                cantidadHuespedes: 1);

            var resMant = await ln.CambiarEstadoOperativoAsync(hab101.Id, EstadoHabitacion.EnMantenimiento);
            Assert.False(resMant.Success);
            Assert.Equal(409, resMant.StatusCode);

            var resBloq = await ln.CambiarEstadoOperativoAsync(hab101.Id, EstadoHabitacion.Bloqueada);
            Assert.False(resBloq.Success);
            Assert.Equal(409, resBloq.StatusCode);

            var resModMant = await ln.ModificarAsync(new ETHabitacion
            {
                Id = hab101.Id,
                Numero = hab101.Numero,
                Piso = hab101.Piso,
                TipoHabitacionId = hab101.TipoHabitacionId,
                EstadoOperativo = EstadoHabitacion.EnMantenimiento,
                Activa = true
            });
            Assert.False(resModMant.Success);
            Assert.Equal(409, resModMant.StatusCode);

            // Reservación Confirmada futura (no cubre hoy) NO bloquea mantenimiento hoy
            await InsertarReservacionAsync(
                fixture,
                "RES-MANT-FUT-01",
                cliente.Id,
                hab201.Id,
                fixture.Reloj.HoyHotel.AddDays(3),
                fixture.Reloj.HoyHotel.AddDays(5),
                EstadoReservacion.Confirmada,
                cantidadHuespedes: 2);

            var resMantFutura = await ln.CambiarEstadoOperativoAsync(hab201.Id, EstadoHabitacion.EnMantenimiento);
            Assert.True(resMantFutura.Success, resMantFutura.Error);
            Assert.Equal(EstadoHabitacion.EnMantenimiento, resMantFutura.Data!.EstadoOperativo);
        }

        [Fact]
        public async Task Habitacion_DesactivarConReservaPendientePago_Retorna409()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var ln = new HabitacionLN(fixture.UnidadTrabajo, fixture.Mapper, fixture.Reloj);

            var hab101 = await fixture.Context.Habitaciones.AsNoTracking()
                .FirstAsync(h => h.Numero == "101");
            var hab201 = await fixture.Context.Habitaciones.AsNoTracking()
                .FirstAsync(h => h.Numero == "201");
            var cliente = await fixture.Context.Clientes.AsNoTracking().FirstAsync();

            await InsertarReservacionAsync(
                fixture,
                "RES-DESACT-PEND-01",
                cliente.Id,
                hab101.Id,
                fixture.Reloj.HoyHotel.AddDays(4),
                fixture.Reloj.HoyHotel.AddDays(6),
                EstadoReservacion.PendientePago,
                cantidadHuespedes: 1);

            var resDesactivar = await ln.DesactivarAsync(hab101.Id);
            Assert.False(resDesactivar.Success);
            Assert.Equal(409, resDesactivar.StatusCode);

            // Tampoco puede evadir la regla desactivando vía ModificarAsync
            var resModDesactivar = await ln.ModificarAsync(new ETHabitacion
            {
                Id = hab101.Id,
                Numero = hab101.Numero,
                Piso = hab101.Piso,
                TipoHabitacionId = hab101.TipoHabitacionId,
                EstadoOperativo = hab101.EstadoOperativo,
                Activa = false
            });
            Assert.False(resModDesactivar.Success);
            Assert.Equal(409, resModDesactivar.StatusCode);

            // Una habitación con solo reservas Canceladas/Completadas sí puede desactivarse
            await InsertarReservacionAsync(
                fixture,
                "RES-DESACT-CANC-01",
                cliente.Id,
                hab201.Id,
                fixture.Reloj.HoyHotel.AddDays(4),
                fixture.Reloj.HoyHotel.AddDays(6),
                EstadoReservacion.Cancelada,
                cantidadHuespedes: 2);

            var resDesactivarOk = await ln.DesactivarAsync(hab201.Id);
            Assert.True(resDesactivarOk.Success, resDesactivarOk.Error);
        }

        [Fact]
        public async Task Habitacion_ListarConFiltrosTarifaYOrdenamiento_YBuscarDisponiblesRechazaFechaPasada()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var ln = new HabitacionLN(fixture.UnidadTrabajo, fixture.Mapper, fixture.Reloj);

            // SeedBase: 101 Simple ($100, cap 2), 201 Doble ($150, cap 4), 301 Suite ($250, cap 4)
            // Agregar un tipo económico ($90) para verificar comparación/ordenamiento numérico (no lexicográfico)
            var tipoEco = new TiposHabitacion
            {
                Nombre = "Económica",
                CapacidadAdultos = 1,
                CapacidadNinos = 0,
                PrecioBasePorNoche = 90m
            };
            fixture.Context.TiposHabitacions.Add(tipoEco);
            await fixture.Context.SaveChangesAsync();
            fixture.Context.Habitaciones.Add(new Habitacione
            {
                Numero = "102",
                Piso = 1,
                TipoHabitacionId = tipoEco.Id,
                EstadoOperativo = EstadoHabitacion.Disponible,
                Activa = true
            });
            await fixture.Context.SaveChangesAsync();
            fixture.Context.ChangeTracker.Clear();

            var resRangoInvalido = await ln.ListarAsync(tarifaMin: 200m, tarifaMax: 100m);
            Assert.False(resRangoInvalido.Success);
            Assert.Equal(400, resRangoInvalido.StatusCode);

            var resFiltroTarifa = await ln.ListarAsync(
                soloActivas: true,
                tarifaMin: 120m,
                tarifaMax: 200m);
            Assert.True(resFiltroTarifa.Success, resFiltroTarifa.Error);
            var listaTarifa = resFiltroTarifa.Data!.ToList();
            Assert.Single(listaTarifa);
            Assert.Equal("201", listaTarifa[0].Numero);

            var resTarifaDesc = await ln.ListarAsync(
                soloActivas: true,
                capacidadMinima: 4,
                ordenarPor: "tarifa_desc");
            Assert.True(resTarifaDesc.Success, resTarifaDesc.Error);
            Assert.Equal(["301", "201"], resTarifaDesc.Data!.Select(h => h.Numero).ToArray());

            var resTarifaAsc = await ln.ListarAsync(ordenarPor: "tarifa_asc");
            Assert.True(resTarifaAsc.Success, resTarifaAsc.Error);
            Assert.Equal(["102", "101", "201", "301"], resTarifaAsc.Data!.Select(h => h.Numero).ToArray());

            var resCapacidadDesc = await ln.ListarAsync(ordenarPor: "capacidad_desc");
            Assert.True(resCapacidadDesc.Success, resCapacidadDesc.Error);
            Assert.Equal("102", resCapacidadDesc.Data!.Last().Numero);

            var resCapacidadAsc = await ln.ListarAsync(ordenarPor: "capacidad_asc");
            Assert.True(resCapacidadAsc.Success, resCapacidadAsc.Error);
            Assert.Equal("102", resCapacidadAsc.Data!.First().Numero);

            // BuscarDisponibles rechaza fecha anterior a HoyHotel
            var resPasada = await ln.BuscarDisponiblesAsync(
                fixture.Reloj.HoyHotel.AddDays(-1),
                fixture.Reloj.HoyHotel.AddDays(1),
                cantidadHuespedes: 1);
            Assert.False(resPasada.Success);
            Assert.Equal(400, resPasada.StatusCode);

            // BuscarDisponibles rechaza tarifaMin > tarifaMax
            var resTarifaInv = await ln.BuscarDisponiblesAsync(
                fixture.Reloj.HoyHotel.AddDays(1),
                fixture.Reloj.HoyHotel.AddDays(3),
                cantidadHuespedes: 2,
                tarifaMin: 300m,
                tarifaMax: 150m);
            Assert.False(resTarifaInv.Success);
            Assert.Equal(400, resTarifaInv.StatusCode);

            // BuscarDisponibles filtra por tarifa y excluye traslape PendientePago
            var hab201 = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync(h => h.Numero == "201");
            var cliente = await fixture.Context.Clientes.AsNoTracking().FirstAsync();

            var inicio = fixture.Reloj.HoyHotel.AddDays(5);
            var fin = fixture.Reloj.HoyHotel.AddDays(8);

            var resDispAntes = await ln.BuscarDisponiblesAsync(
                inicio, fin, cantidadHuespedes: 2, tarifaMin: 120m, tarifaMax: 260m);
            Assert.True(resDispAntes.Success, resDispAntes.Error);
            Assert.Equal(["201", "301"], resDispAntes.Data!.Select(h => h.Numero).ToArray());

            await InsertarReservacionAsync(
                fixture,
                "RES-DISP-TRASLAPE-01",
                cliente.Id,
                hab201.Id,
                inicio.AddDays(1),
                fin,
                EstadoReservacion.PendientePago,
                cantidadHuespedes: 2);

            var resDispDespues = await ln.BuscarDisponiblesAsync(
                inicio, fin, cantidadHuespedes: 2, tarifaMin: 120m, tarifaMax: 260m);
            Assert.True(resDispDespues.Success, resDispDespues.Error);
            Assert.Equal(["301"], resDispDespues.Data!.Select(h => h.Numero).ToArray());
        }

        [Fact]
        public async Task Cliente_NormalizaCedulaConTilde_TrimCampos_ValidaLongitudesYEdadAdulta()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var ln = new ClienteLN(fixture.UnidadTrabajo, fixture.Mapper, fixture.Reloj);

            var resCrear = await ln.InsertarAsync(new ETCliente
            {
                TipoDocumento = " Cédula ",
                NumeroDocumento = "  2-0456-0789  ",
                Nombres = "  María José  ",
                Apellidos = "  Vargas Solano  ",
                Nacionalidad = "   ",
                Email = "  Maria.Vargas@Ejemplo.CR  ",
                Telefono = "  +506 8700-1234  ",
                TelefonoEmergencia = "  +506 8700-9999  ",
                Direccion = "  San José, Escazú  ",
                Preferencias = "  Habitación silenciosa  ",
                FechaNacimiento = fixture.Reloj.HoyHotel.AddYears(-18) // exactamente 18 años hoy
            });

            Assert.True(resCrear.Success, resCrear.Error);
            Assert.Equal(201, resCrear.StatusCode);
            Assert.Equal(TipoDocumentoConst.Cedula, resCrear.Data!.TipoDocumento);
            Assert.Equal("2-0456-0789", resCrear.Data.NumeroDocumento);
            Assert.Equal("María José", resCrear.Data.Nombres);
            Assert.Equal("Vargas Solano", resCrear.Data.Apellidos);
            Assert.Equal("Costarricense", resCrear.Data.Nacionalidad);
            Assert.Equal("maria.vargas@ejemplo.cr", resCrear.Data.Email);
            Assert.Equal("+506 8700-1234", resCrear.Data.Telefono);
            Assert.Equal("+506 8700-9999", resCrear.Data.TelefonoEmergencia);
            Assert.Equal("San José, Escazú", resCrear.Data.Direccion);
            Assert.Equal("Habitación silenciosa", resCrear.Data.Preferencias);
            Assert.Equal(fixture.Reloj.UtcNow, resCrear.Data.FechaRegistro);

            // Duplicado con variante "cedula" sin tilde debe retornar 409
            var resDupDoc = await ln.InsertarAsync(new ETCliente
            {
                TipoDocumento = "cedula",
                NumeroDocumento = "2-0456-0789",
                Nombres = "Otro",
                Apellidos = "Cliente",
                Email = "otro.cliente@ejemplo.cr",
                Telefono = "8888-0000"
            });
            Assert.False(resDupDoc.Success);
            Assert.Equal(409, resDupDoc.StatusCode);

            // Menor de edad (17 años: cumple 18 mañana) -> 400
            var resMenor = await ln.InsertarAsync(new ETCliente
            {
                TipoDocumento = "DNI",
                NumeroDocumento = "99887766",
                Nombres = "Joven",
                Apellidos = "Prueba",
                Email = "joven@ejemplo.cr",
                Telefono = "8888-0001",
                FechaNacimiento = fixture.Reloj.HoyHotel.AddYears(-18).AddDays(1)
            });
            Assert.False(resMenor.Success);
            Assert.Equal(400, resMenor.StatusCode);

            // Mayor de 120 años -> 400
            var resMuyMayor = await ln.InsertarAsync(new ETCliente
            {
                TipoDocumento = "DNI",
                NumeroDocumento = "99887765",
                Nombres = "Longevo",
                Apellidos = "Prueba",
                Email = "longevo@ejemplo.cr",
                Telefono = "8888-0002",
                FechaNacimiento = fixture.Reloj.HoyHotel.AddYears(-121)
            });
            Assert.False(resMuyMayor.Success);
            Assert.Equal(400, resMuyMayor.StatusCode);

            // Email sin dominio con punto -> 400
            var resEmailInv = await ln.InsertarAsync(new ETCliente
            {
                TipoDocumento = "pasaporte",
                NumeroDocumento = "P-998877",
                Nombres = "Correo",
                Apellidos = "Invalido",
                Email = "usuario@localhost",
                Telefono = "8888-0003"
            });
            Assert.False(resEmailInv.Success);
            Assert.Equal(400, resEmailInv.StatusCode);

            // Longitudes máximas SQL (NumeroDocumento > 30, Nombres > 100, Direccion > 250) -> 400
            var resDocLargo = await ln.InsertarAsync(new ETCliente
            {
                TipoDocumento = "Pasaporte",
                NumeroDocumento = new string('9', 31),
                Nombres = "Largo",
                Apellidos = "Doc",
                Email = "doclargo@ejemplo.cr",
                Telefono = "8888-0004"
            });
            Assert.False(resDocLargo.Success);
            Assert.Equal(400, resDocLargo.StatusCode);

            var resDirLarga = await ln.InsertarAsync(new ETCliente
            {
                TipoDocumento = "Pasaporte",
                NumeroDocumento = "P-112233",
                Nombres = "Largo",
                Apellidos = "Dir",
                Email = "dirlarga@ejemplo.cr",
                Telefono = "8888-0005",
                Direccion = new string('Z', 251)
            });
            Assert.False(resDirLarga.Success);
            Assert.Equal(400, resDirLarga.StatusCode);

            // ModificarAsync también normaliza TipoDocumento ("dni" -> "DNI") y aplica Trim uniforme
            var resMod = await ln.ModificarAsync(new ETCliente
            {
                Id = resCrear.Data.Id,
                TipoDocumento = " dni ",
                NumeroDocumento = "  55443322  ",
                Nombres = "  María  ",
                Apellidos = "  Vargas  ",
                Nacionalidad = "",
                Email = "  MARIA.ACTUALIZADA@EJEMPLO.CR  ",
                Telefono = "  8888-4444  ",
                TelefonoEmergencia = "  8888-5555  ",
                Direccion = "  Heredia  ",
                Preferencias = "  Cama king  ",
                FechaNacimiento = fixture.Reloj.HoyHotel.AddYears(-30)
            });

            Assert.True(resMod.Success, resMod.Error);
            Assert.Equal(TipoDocumentoConst.DNI, resMod.Data!.TipoDocumento);
            Assert.Equal("55443322", resMod.Data.NumeroDocumento);
            Assert.Equal("Costarricense", resMod.Data.Nacionalidad);
            Assert.Equal("maria.actualizada@ejemplo.cr", resMod.Data.Email);
            Assert.Equal("Heredia", resMod.Data.Direccion);
        }

        [Fact]
        public async Task Cliente_HistorialIncluyeAjustesCheckOutYSaldoPendienteReal()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var ln = new ClienteLN(fixture.UnidadTrabajo, fixture.Mapper, fixture.Reloj);

            var cliente = await fixture.Context.Clientes.AsNoTracking().FirstAsync();
            var hab101 = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync(h => h.Numero == "101");
            var hab201 = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync(h => h.Numero == "201");
            var hab301 = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync(h => h.Numero == "301");

            // Reserva 1: Completada -> Hospedaje 300 + Rest 30 (pedido cancelado 50 ignorado) + Ajustes 45.50 = 375.50, Pagado 375.50 -> Saldo 0
            int res1Id = await InsertarReservacionAsync(
                fixture,
                "RES-HIST-01",
                cliente.Id,
                hab101.Id,
                fixture.Reloj.HoyHotel.AddDays(-10),
                fixture.Reloj.HoyHotel.AddDays(-7),
                EstadoReservacion.Completada,
                cantidadHuespedes: 1,
                costoTotal: 300m,
                ajustesCheckOut: 45.50m);

            // Reserva 2: EnCurso -> Hospedaje 200 + Rest 25 + Ajustes -15.00 = 210.00, Pagado 100.00 -> Saldo 110.00
            int res2Id = await InsertarReservacionAsync(
                fixture,
                "RES-HIST-02",
                cliente.Id,
                hab201.Id,
                fixture.Reloj.HoyHotel,
                fixture.Reloj.HoyHotel.AddDays(2),
                EstadoReservacion.EnCurso,
                cantidadHuespedes: 2,
                costoTotal: 200m,
                ajustesCheckOut: -15.00m);

            // Reserva 3: Cancelada -> excluida de TotalFacturadoAcumulado y SaldoPendiente = 0
            await InsertarReservacionAsync(
                fixture,
                "RES-HIST-03",
                cliente.Id,
                hab301.Id,
                fixture.Reloj.HoyHotel.AddDays(10),
                fixture.Reloj.HoyHotel.AddDays(12),
                EstadoReservacion.Cancelada,
                cantidadHuespedes: 2,
                costoTotal: 500m,
                ajustesCheckOut: 20m);

            fixture.Context.PedidosRestaurantes.AddRange(
                new PedidosRestaurante
                {
                    ReservacionId = res1Id,
                    FechaPedido = fixture.Reloj.UtcNow.AddDays(-9),
                    FechaHoraDeseada = fixture.Reloj.UtcNow.AddDays(-9),
                    EstadoPedido = EstadoPedidoConst.Entregado,
                    Subtotal = 27m,
                    RecargoServicio = 3m,
                    Total = 30m,
                    EsRoomService = true
                },
                new PedidosRestaurante
                {
                    ReservacionId = res1Id,
                    FechaPedido = fixture.Reloj.UtcNow.AddDays(-9),
                    FechaHoraDeseada = fixture.Reloj.UtcNow.AddDays(-9),
                    EstadoPedido = EstadoPedidoConst.Cancelado,
                    Subtotal = 50m,
                    RecargoServicio = 0m,
                    Total = 50m,
                    EsRoomService = false
                },
                new PedidosRestaurante
                {
                    ReservacionId = res2Id,
                    FechaPedido = fixture.Reloj.UtcNow,
                    FechaHoraDeseada = fixture.Reloj.UtcNow,
                    EstadoPedido = EstadoPedidoConst.Entregado,
                    Subtotal = 25m,
                    RecargoServicio = 0m,
                    Total = 25m,
                    EsRoomService = false
                });

            fixture.Context.Pagos.AddRange(
                new Pago
                {
                    ReservacionId = res1Id,
                    Monto = 375.50m,
                    MetodoPago = MetodoPagoConst.TarjetaCredito,
                    FechaPago = fixture.Reloj.UtcNow.AddDays(-7),
                    ReferenciaTransaccion = "REF-01",
                    TipoComprobante = TipoComprobanteConst.Factura,
                    NumeroComprobante = "FAC-HIST-01"
                },
                new Pago
                {
                    ReservacionId = res2Id,
                    Monto = 100.00m,
                    MetodoPago = MetodoPagoConst.TransferenciaBancaria,
                    FechaPago = fixture.Reloj.UtcNow,
                    ReferenciaTransaccion = "REF-02",
                    TipoComprobante = TipoComprobanteConst.Recibo,
                    NumeroComprobante = "REC-HIST-02"
                });

            await fixture.Context.SaveChangesAsync();
            fixture.Context.ChangeTracker.Clear();

            var resHistorial = await ln.ObtenerHistorialAsync(cliente.Id);
            Assert.True(resHistorial.Success, resHistorial.Error);

            var historial = resHistorial.Data!;
            Assert.Equal(1, historial.TotalEstadias);
            Assert.Equal(585.50m, historial.TotalFacturadoAcumulado);
            Assert.Equal(3, historial.Reservaciones.Count);

            var r1 = historial.Reservaciones.Single(r => r.Codigo == "RES-HIST-01");
            Assert.Equal(45.50m, r1.AjustesCheckOut);
            Assert.Equal(30m, r1.TotalConsumosRestaurante);
            Assert.Equal(375.50m, r1.TotalPagado);
            Assert.Equal(0m, r1.SaldoPendiente);

            var r2 = historial.Reservaciones.Single(r => r.Codigo == "RES-HIST-02");
            Assert.Equal(-15.00m, r2.AjustesCheckOut);
            Assert.Equal(25m, r2.TotalConsumosRestaurante);
            Assert.Equal(100m, r2.TotalPagado);
            Assert.Equal(110.00m, r2.SaldoPendiente);

            var r3 = historial.Reservaciones.Single(r => r.Codigo == "RES-HIST-03");
            Assert.Equal(0m, r3.SaldoPendiente);
        }

        [Fact]
        public void ValidadorNegocio_Helpers_NormalizanYValidanCorrectamente()
        {
            Assert.Equal(TipoDocumentoConst.Cedula, ValidadorNegocio.NormalizarTipoDocumento("Cédula"));
            Assert.Equal(TipoDocumentoConst.Cedula, ValidadorNegocio.NormalizarTipoDocumento("cedula"));
            Assert.Equal(TipoDocumentoConst.Cedula, ValidadorNegocio.NormalizarTipoDocumento(" CÉDULA "));
            Assert.Equal(TipoDocumentoConst.DNI, ValidadorNegocio.NormalizarTipoDocumento("dni"));
            Assert.Equal(TipoDocumentoConst.Pasaporte, ValidadorNegocio.NormalizarTipoDocumento("pasaporte"));
            Assert.Null(ValidadorNegocio.NormalizarTipoDocumento("Licencia"));
            Assert.Null(ValidadorNegocio.NormalizarTipoDocumento("   "));

            Assert.True(ValidadorNegocio.EsEmailValido("huesped@hotel.cr"));
            Assert.False(ValidadorNegocio.EsEmailValido("huesped@localhost"));
            Assert.False(ValidadorNegocio.EsEmailValido("Nombre <huesped@hotel.cr>"));
            Assert.False(ValidadorNegocio.EsEmailValido("huesped@hotel..cr"));
            Assert.False(ValidadorNegocio.EsEmailValido(null));

            Assert.Null(ValidadorNegocio.ValidarLongitud("abc", 3, "Nombre"));
            Assert.NotNull(ValidadorNegocio.ValidarLongitud("abcd", 3, "Nombre"));

            Assert.Equal("Cancelación: cliente desistió",
                ValidadorNegocio.AnexarObservacionSegura(null, "Cancelación: cliente desistió"));
            Assert.Equal("Nota 1 | Nota 2",
                ValidadorNegocio.AnexarObservacionSegura("Nota 1", "Nota 2"));
            string truncada = ValidadorNegocio.AnexarObservacionSegura(new string('A', 495), "Cancelación: motivo largo", 500);
            Assert.True(truncada.Length <= 500);
            string sinSeparadorColgante = ValidadorNegocio.AnexarObservacionSegura(new string('B', 498), "Motivo", 500);
            Assert.Equal(new string('B', 498), sinSeparadorColgante);
        }

        [Fact]
        public async Task FailClosed_CuandoContarFalla_PropagarErrorYNoContinuar()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var uowFallo = new UnidadTrabajoFalloContarStub(fixture.UnidadTrabajo);

            var tipoLn = new TipoHabitacionLN(uowFallo, fixture.Mapper);
            var resTipo = await tipoLn.InsertarAsync(new ETTipoHabitacion
            {
                Nombre = "Tipo FailClosed",
                CapacidadAdultos = 2,
                CapacidadNinos = 0,
                PrecioBasePorNoche = 120m
            });
            Assert.False(resTipo.Success);
            Assert.Equal(500, resTipo.StatusCode);

            var habLn = new HabitacionLN(uowFallo, fixture.Mapper, fixture.Reloj);
            var hab101 = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync(h => h.Numero == "101");
            var resDesact = await habLn.DesactivarAsync(hab101.Id);
            Assert.False(resDesact.Success);
            Assert.Equal(500, resDesact.StatusCode);

            var clienteLn = new ClienteLN(uowFallo, fixture.Mapper, fixture.Reloj);
            var resCliente = await clienteLn.InsertarAsync(new ETCliente
            {
                TipoDocumento = "Cedula",
                NumeroDocumento = "9-9999-9999",
                Nombres = "Test",
                Apellidos = "FailClosed",
                Email = "failclosed@hotel.cr",
                Telefono = "8888-7777"
            });
            Assert.False(resCliente.Success);
            Assert.Equal(500, resCliente.StatusCode);
        }

        [Fact]
        public async Task AuthLN_EliminarUsuario_ProtegeAdminPropioUltimoAdminYReservasYEliminaLibre()
        {
            await using var fixture = await HotelTestFixture.CrearAsync(conDatosBase: true);
            var authLn = new AuthLN(fixture.UnidadTrabajo, fixture.Mapper, fixture.Reloj);

            var admin = await fixture.Context.Usuarios.AsNoTracking().FirstAsync(u => u.Username == "admin");
            var recep = await fixture.Context.Usuarios.AsNoTracking().FirstAsync(u => u.Username == "recepcion");

            // 1. No puede eliminarse a sí mismo -> 409
            var resPropio = await authLn.EliminarUsuarioAsync(admin.Id, admin.Id);
            Assert.False(resPropio.Success);
            Assert.Equal(409, resPropio.StatusCode);

            // 2. No puede eliminar al último administrador activo -> 409
            var resUltimo = await authLn.EliminarUsuarioAsync(admin.Id, recep.Id);
            Assert.False(resUltimo.Success);
            Assert.Equal(409, resUltimo.StatusCode);

            // 3. No puede eliminar usuario vinculado a un huésped con reservaciones -> 409
            var cli = await fixture.Context.Clientes.AsNoTracking()
                .FirstAsync(c => !fixture.Context.Usuarios.Any(u => u.ClienteId == c.Id));
            var hab = await fixture.Context.Habitaciones.AsNoTracking().FirstAsync();
            await InsertarReservacionAsync(
                fixture,
                "RES-USR-DEL-01",
                cli.Id,
                hab.Id,
                fixture.Reloj.HoyHotel.AddDays(1),
                fixture.Reloj.HoyHotel.AddDays(3),
                EstadoReservacion.Confirmada,
                1);

            var usrCliente = await authLn.CrearUsuarioAsync(new CrearUsuarioRequestDTO
            {
                Username = "cliente.con.reserva",
                Password = "Password123!",
                NombreCompleto = "Cliente Con Reserva",
                Rol = RolUsuarioConst.Cliente,
                ClienteId = cli.Id
            });
            Assert.True(usrCliente.Success, usrCliente.Error);

            var resConReserva = await authLn.EliminarUsuarioAsync(usrCliente.Data!.Id, admin.Id);
            Assert.False(resConReserva.Success);
            Assert.Equal(409, resConReserva.StatusCode);

            // 4. Usuario operativo sin historial dependiente sí se elimina -> 200
            var usrTemp = await authLn.CrearUsuarioAsync(new CrearUsuarioRequestDTO
            {
                Username = "recep.temporal",
                Password = "Password123!",
                NombreCompleto = "Recepción Temporal",
                Rol = RolUsuarioConst.Recepcionista
            });
            Assert.True(usrTemp.Success, usrTemp.Error);

            var resOk = await authLn.EliminarUsuarioAsync(usrTemp.Data!.Id, admin.Id);
            Assert.True(resOk.Success, resOk.Error);
            Assert.Equal(200, resOk.StatusCode);
            Assert.Null(await fixture.Context.Usuarios.AsNoTracking().FirstOrDefaultAsync(u => u.Id == usrTemp.Data.Id));
        }

        private static async Task<int> InsertarReservacionAsync(
            HotelTestFixture fixture,
            string codigo,
            int clienteId,
            int habitacionId,
            DateOnly fechaInicio,
            DateOnly fechaFin,
            string estado,
            int cantidadHuespedes,
            decimal costoTotal = 200m,
            decimal ajustesCheckOut = 0m)
        {
            var res = await fixture.UnidadTrabajo.TReservacion.InsertarAsync(new Reservacione
            {
                Codigo = codigo,
                ClienteId = clienteId,
                HabitacionId = habitacionId,
                FechaInicio = fechaInicio,
                FechaFin = fechaFin,
                Estado = estado,
                CantidadHuespedes = cantidadHuespedes,
                SubtotalHospedaje = costoTotal,
                Impuestos = 0m,
                AjustesCheckOut = ajustesCheckOut,
                CostoTotal = costoTotal,
                MontoAnticipoRequerido = Math.Round(costoTotal * 0.30m, 2),
                FechaCreacion = fixture.Reloj.UtcNow
            });
            Assert.True(res.Success, res.Error);
            fixture.Context.ChangeTracker.Clear();
            return res.Data!.Id;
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
            public UnidadTrabajoFalloContarStub(IUnidadTrabajoEF inner) => _inner = inner;

            public IRepositorioAD<TiposHabitacion> TTipoHabitacion => new RepositorioFalloContarStub<TiposHabitacion>(_inner.TTipoHabitacion);
            public IRepositorioAD<Habitacione> THabitacion => new RepositorioFalloContarStub<Habitacione>(_inner.THabitacion);
            public IRepositorioAD<Cliente> TCliente => new RepositorioFalloContarStub<Cliente>(_inner.TCliente);
            public IRepositorioAD<Reservacione> TReservacion => new RepositorioFalloContarStub<Reservacione>(_inner.TReservacion);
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
            public void Dispose() { }
            public ValueTask DisposeAsync() => ValueTask.CompletedTask;
        }
    }
}
