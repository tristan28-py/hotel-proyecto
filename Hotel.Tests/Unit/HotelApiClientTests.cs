using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.WindowsForms.Controllers;
using Hotel.WindowsForms.Helpers;
using Hotel.WindowsForms.Models;
using Hotel.WindowsForms.Services;
using Xunit;

namespace Hotel.Tests.Unit
{
    public class HotelApiClientTests
    {
        private static readonly JsonSerializerOptions WebJsonOptions = new(JsonSerializerDefaults.Web);

        [Fact]
        public void HotelApiClient_EsTokenValidoParaHeader_RechazaNoAsciiControlYEspacios()
        {
            Assert.False(HotelApiClient.EsTokenValidoParaHeader(null));
            Assert.False(HotelApiClient.EsTokenValidoParaHeader(string.Empty));
            Assert.False(HotelApiClient.EsTokenValidoParaHeader("   "));
            Assert.False(HotelApiClient.EsTokenValidoParaHeader("abcñdef"));
            Assert.False(HotelApiClient.EsTokenValidoParaHeader("abc\r\ndef"));
            Assert.False(HotelApiClient.EsTokenValidoParaHeader("abc def"));
            Assert.False(HotelApiClient.EsTokenValidoParaHeader("abc\tdef"));
            Assert.True(HotelApiClient.EsTokenValidoParaHeader("eyJhbGciOiJIUzI1NiJ9.payload.sig"));
        }

        [Fact]
        public async Task HotelApiClient_EstablecerToken_EnviaBearerSoloCuandoTokenEsValido()
        {
            using var handler = new CapturingHttpMessageHandler();
            var client = new HotelApiClient("http://localhost:5295", handler);

            client.EstablecerToken("abcñdef");
            await client.GetAsync<object>("api/test/1");
            Assert.Null(handler.UltimaSolicitud!.Headers.Authorization);

            client.EstablecerToken("abc\r\ndef");
            await client.GetAsync<object>("api/test/2");
            Assert.Null(handler.UltimaSolicitud!.Headers.Authorization);

            const string jwtValido = "eyJhbGciOiJIUzI1NiJ9.payload.sig";
            client.EstablecerToken($"  {jwtValido}  ");
            await client.GetAsync<object>("api/test/3");
            Assert.NotNull(handler.UltimaSolicitud!.Headers.Authorization);
            Assert.Equal("Bearer", handler.UltimaSolicitud.Headers.Authorization!.Scheme);
            Assert.Equal(jwtValido, handler.UltimaSolicitud.Headers.Authorization.Parameter);

            // Un token inválido posterior debe limpiar el token previo
            client.EstablecerToken("token con espacios");
            await client.GetAsync<object>("api/test/4");
            Assert.Null(handler.UltimaSolicitud!.Headers.Authorization);

            // Verificar que HotelAppContext.SesionActual solo expone setter no público
            var sesionProp = typeof(HotelAppContext).GetProperty(nameof(HotelAppContext.SesionActual));
            Assert.NotNull(sesionProp);
            Assert.True(sesionProp!.SetMethod is { IsPublic: false });
        }

        [Fact]
        public void HotelApiClient_BaseUrl_NormalizaYValida()
        {
            var invalido = new HotelApiClient("not-a-url");
            Assert.Equal("http://localhost:5295", invalido.BaseUrl);

            var normalizado = new HotelApiClient("http://127.0.0.1:5295/");
            Assert.Equal("http://127.0.0.1:5295", normalizado.BaseUrl);

            bool actualizado = normalizado.ActualizarBaseUrl("http://localhost:6000/");
            Assert.True(actualizado);
            Assert.Equal("http://localhost:6000", normalizado.BaseUrl);

            Assert.False(normalizado.ActualizarBaseUrl("not-a-url"));
            Assert.Equal("http://localhost:6000", normalizado.BaseUrl);
        }

        [Theory]
        [InlineData("es-CR")]
        [InlineData("es-ES")]
        public async Task HotelControllers_GeneranQueryStringsInvariantesBajoCulturaEspanola(string culturaNombre)
        {
            CultureInfo culturaAnterior = CultureInfo.CurrentCulture;
            CultureInfo uiCulturaAnterior = CultureInfo.CurrentUICulture;
            try
            {
                var cultura = new CultureInfo(culturaNombre);
                CultureInfo.CurrentCulture = cultura;
                CultureInfo.CurrentUICulture = cultura;

                using var handler = new CapturingHttpMessageHandler();
                var api = new HotelApiClient("http://localhost:5295", handler);

                var habCtrl = new HabitacionesMvcController(api);
                await habCtrl.ListarHabitacionesAsync(
                    soloActivas: true,
                    tipoHabitacionId: 2,
                    estado: "  EnLimpieza  ",
                    capacidadMinima: 3,
                    tarifaMin: 125.50m,
                    tarifaMax: 450.75m,
                    ordenarPor: " precio_asc ");
                Assert.Equal(HttpMethod.Get, handler.UltimaSolicitud!.Method);
                Assert.Equal(
                    "/api/habitaciones?soloActivas=True&tipoHabitacionId=2&estado=EnLimpieza&capacidadMinima=3&tarifaMin=125.50&tarifaMax=450.75&ordenarPor=precio_asc",
                    handler.UltimaSolicitud.RequestUri!.PathAndQuery);

                await habCtrl.BuscarDisponiblesAsync(
                    new DateOnly(2026, 12, 1),
                    new DateOnly(2026, 12, 5),
                    huespedes: 2,
                    tipoId: 3,
                    tarifaMin: 100.25m,
                    tarifaMax: 299.99m);
                Assert.Equal(
                    "/api/habitaciones/disponibles?fechaInicio=2026-12-01&fechaFin=2026-12-05&huespedes=2&tipoHabitacionId=3&tarifaMin=100.25&tarifaMax=299.99",
                    handler.UltimaSolicitud.RequestUri!.PathAndQuery);

                var resCtrl = new ReservacionesMvcController(api);
                await resCtrl.BuscarAsync(
                    buscar: "  Ana Pérez  ",
                    estado: " Confirmada ",
                    desde: new DateOnly(2026, 12, 1),
                    hasta: new DateOnly(2026, 12, 10),
                    clienteId: 7,
                    habitacionId: 12);
                Assert.Equal(
                    "/api/reservaciones?buscar=Ana%20P%C3%A9rez&clienteId=7&habitacionId=12&estado=Confirmada&desde=2026-12-01&hasta=2026-12-10",
                    handler.UltimaSolicitud.RequestUri!.PathAndQuery);

                await resCtrl.ObtenerComprobanteAsync(99);
                Assert.Equal(HttpMethod.Get, handler.UltimaSolicitud.Method);
                Assert.Equal("/api/pagos/99/comprobante", handler.UltimaSolicitud.RequestUri!.PathAndQuery);

                var restCtrl = new RestauranteMvcController(api);
                await restCtrl.ActualizarCategoriaAsync(new CategoriaPlatilloModel { Id = 5, Nombre = "Bebidas" });
                Assert.Equal(HttpMethod.Put, handler.UltimaSolicitud.Method);
                Assert.Equal("/api/restaurante/categorias/5", handler.UltimaSolicitud.RequestUri!.PathAndQuery);

                await restCtrl.DesactivarCategoriaAsync(5);
                Assert.Equal(HttpMethod.Delete, handler.UltimaSolicitud.Method);
                Assert.Equal("/api/restaurante/categorias/5", handler.UltimaSolicitud.RequestUri!.PathAndQuery);

                await restCtrl.ActualizarPlatilloAsync(new PlatilloModel { Id = 8, Nombre = "Ceviche" });
                Assert.Equal(HttpMethod.Put, handler.UltimaSolicitud.Method);
                Assert.Equal("/api/restaurante/platillos/8", handler.UltimaSolicitud.RequestUri!.PathAndQuery);

                await restCtrl.ListarPedidosAsync(
                    reservacionId: 42,
                    estado: " EnCocina ",
                    fecha: new DateOnly(2026, 12, 2),
                    clienteId: 7,
                    habitacionId: 12,
                    desde: new DateOnly(2026, 12, 1),
                    hasta: new DateOnly(2026, 12, 5));
                Assert.Equal(
                    "/api/restaurante/pedidos?reservacionId=42&estado=EnCocina&fecha=2026-12-02&clienteId=7&habitacionId=12&desde=2026-12-01&hasta=2026-12-05",
                    handler.UltimaSolicitud.RequestUri!.PathAndQuery);

                var repCtrl = new ReportesMvcController(api);
                await repCtrl.ObtenerOcupacionPeriodoAsync(new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 15));
                Assert.Equal(
                    "/api/reportes/ocupacion-periodo?fechaInicio=2026-12-01&fechaFin=2026-12-15",
                    handler.UltimaSolicitud.RequestUri!.PathAndQuery);

                await repCtrl.ObtenerContextoOperativoAsync(30);
                Assert.Equal(
                    "/api/reportes/contexto-operativo?maxEventos=30",
                    handler.UltimaSolicitud.RequestUri!.PathAndQuery);

                await repCtrl.ObtenerPlatillosTopAsync(5, new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 31));
                Assert.Equal(
                    "/api/reportes/platillos-top?top=5&fechaInicio=2026-12-01&fechaFin=2026-12-31",
                    handler.UltimaSolicitud.RequestUri!.PathAndQuery);
            }
            finally
            {
                CultureInfo.CurrentCulture = culturaAnterior;
                CultureInfo.CurrentUICulture = uiCulturaAnterior;
            }
        }

        [Fact]
        public async Task HotelRealtimeService_DesconectarSinConexion_NoLanzaExcepcion()
        {
            await using var realtime = new HotelRealtimeService();

            Action<EventoOperativoModel> handler = _ => { };
            realtime.EventoOperativoRegistrado += handler;
            realtime.EventoOperativoRegistrado -= handler;

            await realtime.DesconectarAsync();
            await realtime.DesconectarAsync();

            Assert.False(realtime.EstaConectado);
        }

        [Fact]
        public async Task HotelRealtimeService_UrlInvalidaYCancelacionEnLogout_ManejaConcurrenciaSinExcepcion()
        {
            await using var realtime = new HotelRealtimeService();
            var estados = new List<bool>();
            realtime.EstadoConexionCambiado += conectado =>
            {
                lock (estados) estados.Add(conectado);
            };

            foreach (string urlInvalida in new[] { "", "   ", "not-a-url", "ftp://invalido" })
            {
                var ex = await Record.ExceptionAsync(() => realtime.ConectarAsync(urlInvalida, "eyJhbGciOiJIUzI1NiJ9.payload.sig"));
                Assert.Null(ex);
                Assert.False(realtime.EstaConectado);
            }

            Assert.NotEmpty(estados);
            Assert.All(estados, estado => Assert.False(estado));

            // Conectar contra puerto cerrado e interrumpir inmediatamente con DesconectarAsync (escenario de logout)
            Task conectarTask = realtime.ConectarAsync("http://127.0.0.1:1", "eyJhbGciOiJIUzI1NiJ9.payload.sig");
            Task desconectarTask = realtime.DesconectarAsync();
            Task segundoConectar = realtime.ConectarAsync("http://127.0.0.1:1", "eyJhbGciOiJIUzI1NiJ9.payload.sig");
            Task logoutFinal = realtime.DesconectarAsync();

            var exConc = await Record.ExceptionAsync(() => Task.WhenAll(conectarTask, desconectarTask, segundoConectar, logoutFinal));
            Assert.Null(exConc);
            Assert.False(realtime.EstaConectado);
        }

        [Fact]
        public void HotelClientModels_DeserializaContratosFase1()
        {
            var reservaDto = new ETReservacion
            {
                Id = 42,
                Codigo = "RES-2026-0042",
                ClienteId = 7,
                ClienteNombreCompleto = "Ana Pérez",
                ClienteDocumento = "1-1234-5678",
                HabitacionId = 12,
                HabitacionNumero = "204",
                TipoHabitacionNombre = "Suite Vista Mar",
                FechaInicio = new DateOnly(2026, 12, 1),
                FechaFin = new DateOnly(2026, 12, 4),
                Estado = "Confirmada",
                CantidadHuespedes = 2,
                CostoTotal = 450.00m,
                SaldoPendiente = 200.00m,
                RowVersion = [1, 2, 3, 4, 5, 6, 7, 8]
            };
            string reservaJson = JsonSerializer.Serialize(reservaDto, WebJsonOptions);
            var reserva = JsonSerializer.Deserialize<ReservacionModel>(reservaJson, WebJsonOptions);
            Assert.NotNull(reserva);
            Assert.Equal(42, reserva!.Id);
            Assert.Equal("RES-2026-0042", reserva.Codigo);
            Assert.Equal(new DateOnly(2026, 12, 1), reserva.FechaInicio);
            Assert.Equal(new DateOnly(2026, 12, 4), reserva.FechaFin);
            Assert.Equal(new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 }, reserva.RowVersion);

            var cotizacionDto = new CotizacionResponseDTO
            {
                HabitacionId = 12,
                HabitacionNumero = "204",
                TipoHabitacion = "Suite Vista Mar",
                Disponible = true,
                Noches = 3,
                TarifaBasePorNoche = 150.00m,
                SubtotalHospedaje = 450.00m,
                RecargoTemporada = 45.00m,
                RecargoPersonasExtra = 20.00m,
                DescuentoCliente = 15.00m,
                PorcentajeIva = 0.13m,
                Impuestos = 65.00m,
                CostoTotal = 565.00m,
                MontoAnticipoRequerido = 169.50m,
                DetalleTemporada = "Temporada alta"
            };
            var cotizacion = JsonSerializer.Deserialize<CotizacionResponseModel>(
                JsonSerializer.Serialize(cotizacionDto, WebJsonOptions), WebJsonOptions);
            Assert.NotNull(cotizacion);
            Assert.Equal(0.13m, cotizacion!.PorcentajeIva);
            Assert.Equal(565.00m, cotizacion.CostoTotal);

            var estadoCuentaDto = new EstadoCuentaReservacionDTO
            {
                ReservacionId = 42,
                Codigo = "RES-2026-0042",
                ClienteNombre = "Ana Pérez",
                HabitacionNumero = "204",
                Estado = "Completada",
                CostoHospedaje = 565.00m,
                TotalRestaurante = 85.00m,
                AjustesCheckOut = 10.00m,
                TotalGeneral = 660.00m,
                TotalPagado = 660.00m,
                SaldoPendiente = 0.00m,
                NumeroFacturaFinal = "FAC-2026-0001"
            };
            var estadoCuenta = JsonSerializer.Deserialize<EstadoCuentaModel>(
                JsonSerializer.Serialize(estadoCuentaDto, WebJsonOptions), WebJsonOptions);
            Assert.NotNull(estadoCuenta);
            Assert.Equal("FAC-2026-0001", estadoCuenta!.NumeroFacturaFinal);
            Assert.Equal(660.00m, estadoCuenta.TotalGeneral);

            var kpiDto = new DashboardKpiDTO
            {
                TotalHabitacionesActivas = 20,
                HabitacionesDisponibles = 10,
                HabitacionesOcupadas = 5,
                HabitacionesReservadas = 2,
                HabitacionesEnLimpieza = 1,
                HabitacionesEnMantenimiento = 1,
                HabitacionesBloqueadas = 1,
                HabitacionesInactivas = 3,
                PorcentajeOcupacion = 25.0m,
                LlegadasPendientesHoy = 4,
                SalidasProgramadasHoy = 2,
                IngresosDelMes = 12450.50m,
                PedidosActivosCocina = 6
            };
            var kpi = JsonSerializer.Deserialize<DashboardKpiModel>(
                JsonSerializer.Serialize(kpiDto, WebJsonOptions), WebJsonOptions);
            Assert.NotNull(kpi);
            Assert.Equal(3, kpi!.HabitacionesInactivas);
            Assert.Equal(20, kpi.TotalHabitacionesActivas);
            Assert.Equal(12450.50m, kpi.IngresosDelMes);

            var comprobanteDto = new ComprobantePagoDTO
            {
                Pago = new ETPago
                {
                    Id = 99,
                    ReservacionId = 42,
                    CodigoReservacion = "RES-2026-0042",
                    Monto = 250.00m,
                    MetodoPago = "Tarjeta",
                    FechaPago = new DateTime(2026, 12, 2, 14, 30, 0, DateTimeKind.Utc),
                    ReferenciaTransaccion = "TX-9988",
                    TipoComprobante = "Recibo",
                    NumeroComprobante = "REC-2026-0099",
                    Notas = "Abono parcial"
                },
                ReservacionId = 42,
                CodigoReservacion = "RES-2026-0042",
                ClienteNombre = "Ana Pérez",
                ClienteDocumento = "1-1234-5678",
                HabitacionNumero = "204",
                CostoHospedaje = 565.00m,
                TotalRestaurante = 85.00m,
                AjustesCheckOut = 10.00m,
                TotalGeneral = 660.00m,
                TotalPagadoAcumulado = 450.00m,
                SaldoRestante = 210.00m,
                ConsumosRestaurante =
                [
                    new ETPedidoRestaurante
                    {
                        Id = 15,
                        ReservacionId = 42,
                        EstadoPedido = "Entregado",
                        Subtotal = 75.00m,
                        RecargoServicio = 10.00m,
                        Total = 85.00m,
                        EsRoomService = true
                    }
                ]
            };
            var comprobante = JsonSerializer.Deserialize<ComprobantePagoModel>(
                JsonSerializer.Serialize(comprobanteDto, WebJsonOptions), WebJsonOptions);
            Assert.NotNull(comprobante);
            Assert.Equal(99, comprobante!.Pago.Id);
            Assert.Equal("REC-2026-0099", comprobante.Pago.NumeroComprobante);
            Assert.Equal(42, comprobante.ReservacionId);
            Assert.Equal("RES-2026-0042", comprobante.CodigoReservacion);
            Assert.Equal("Ana Pérez", comprobante.ClienteNombre);
            Assert.Equal("1-1234-5678", comprobante.ClienteDocumento);
            Assert.Equal("204", comprobante.HabitacionNumero);
            Assert.Equal(565.00m, comprobante.CostoHospedaje);
            Assert.Equal(85.00m, comprobante.TotalRestaurante);
            Assert.Equal(10.00m, comprobante.AjustesCheckOut);
            Assert.Equal(660.00m, comprobante.TotalGeneral);
            Assert.Equal(450.00m, comprobante.TotalPagadoAcumulado);
            Assert.Equal(210.00m, comprobante.SaldoRestante);
            Assert.Single(comprobante.ConsumosRestaurante);
            Assert.Equal(85.00m, comprobante.ConsumosRestaurante[0].Total);

            var ocupacionDto = new ReporteOcupacionPeriodoDTO
            {
                FechaInicio = new DateOnly(2026, 12, 1),
                FechaFin = new DateOnly(2026, 12, 3),
                DiasPeriodo = 3,
                TotalHabitaciones = 10,
                HabitacionesActivas = 9,
                HabitacionesFueraDeServicio = 1,
                HabitacionesOperativas = 8,
                NochesOcupadas = 12,
                NochesReservadas = 6,
                NochesLibres = 6,
                NochesFueraDeServicio = 3,
                NochesDisponiblesTotales = 24,
                PorcentajeOcupacionPeriodo = 50.0m,
                PorcentajeCompromisoPeriodo = 75.0m,
                ResumenPorDia =
                [
                    new OcupacionDiaResumenDTO
                    {
                        Fecha = new DateOnly(2026, 12, 1),
                        Ocupadas = 4,
                        Reservadas = 2,
                        Disponibles = 2,
                        FueraDeServicio = 1
                    }
                ],
                DetallePorHabitacion =
                [
                    new OcupacionHabitacionResumenDTO
                    {
                        HabitacionId = 12,
                        Numero = "204",
                        Piso = 2,
                        TipoHabitacion = "Suite Vista Mar",
                        EstadoOperativoActual = "Ocupada",
                        Activa = true,
                        NochesOcupadas = 2,
                        NochesReservadas = 1,
                        NochesDisponibles = 0,
                        NochesFueraDeServicio = 0,
                        PorcentajeOcupacion = 66.67m
                    }
                ]
            };
            var ocupacion = JsonSerializer.Deserialize<ReporteOcupacionPeriodoModel>(
                JsonSerializer.Serialize(ocupacionDto, WebJsonOptions), WebJsonOptions);
            Assert.NotNull(ocupacion);
            Assert.Equal(new DateOnly(2026, 12, 1), ocupacion!.FechaInicio);
            Assert.Equal(new DateOnly(2026, 12, 3), ocupacion.FechaFin);
            Assert.Equal(3, ocupacion.DiasPeriodo);
            Assert.Equal(10, ocupacion.TotalHabitaciones);
            Assert.Equal(9, ocupacion.HabitacionesActivas);
            Assert.Equal(1, ocupacion.HabitacionesFueraDeServicio);
            Assert.Equal(8, ocupacion.HabitacionesOperativas);
            Assert.Equal(12, ocupacion.NochesOcupadas);
            Assert.Equal(6, ocupacion.NochesReservadas);
            Assert.Equal(6, ocupacion.NochesLibres);
            Assert.Equal(3, ocupacion.NochesFueraDeServicio);
            Assert.Equal(24, ocupacion.NochesDisponiblesTotales);
            Assert.Equal(50.0m, ocupacion.PorcentajeOcupacionPeriodo);
            Assert.Equal(75.0m, ocupacion.PorcentajeCompromisoPeriodo);
            Assert.Single(ocupacion.ResumenPorDia);
            Assert.Equal(4, ocupacion.ResumenPorDia[0].Ocupadas);
            Assert.Equal(1, ocupacion.ResumenPorDia[0].FueraDeServicio);
            Assert.Single(ocupacion.DetallePorHabitacion);
            Assert.Equal("204", ocupacion.DetallePorHabitacion[0].Numero);
            Assert.True(ocupacion.DetallePorHabitacion[0].Activa);
            Assert.Equal(66.67m, ocupacion.DetallePorHabitacion[0].PorcentajeOcupacion);

            var contextoDto = new ContextoOperativoDTO
            {
                GeneradoUtc = new DateTime(2026, 12, 1, 15, 0, 0, DateTimeKind.Utc),
                FechaHotel = new DateOnly(2026, 12, 1),
                Rol = "Administrador",
                ClienteId = null,
                Kpis = kpiDto,
                Alertas =
                [
                    new AlertaOperativaDTO
                    {
                        Codigo = "LLEGADAS_HOY",
                        Severidad = "Alerta",
                        Titulo = "Llegadas pendientes",
                        Mensaje = "Hay 3 llegadas por registrar hoy.",
                        Cantidad = 3,
                        Modulo = "CheckInOut"
                    }
                ],
                ReservacionesCliente = [reservaDto],
                PedidosActivosCliente = [comprobanteDto.ConsumosRestaurante[0]],
                SaldoPendienteCliente = 210.00m,
                EventosRecientes =
                [
                    new EventoOperativoDTO
                    {
                        Id = "evt001",
                        Evento = "ReservacionesActualizadas",
                        Modulo = "Reservaciones",
                        Accion = "Crear",
                        EntidadId = 42,
                        ClienteId = 7,
                        Resumen = "Reservación RES-2026-0042 creada",
                        Usuario = "admin",
                        Rol = "Administrador",
                        FechaUtc = new DateTime(2026, 12, 1, 14, 55, 0, DateTimeKind.Utc),
                        Datos = new { codigo = "RES-2026-0042" }
                    }
                ],
                AccionesSugeridas = ["Revisar llegadas pendientes de hoy"]
            };
            var contexto = JsonSerializer.Deserialize<ContextoOperativoModel>(
                JsonSerializer.Serialize(contextoDto, WebJsonOptions), WebJsonOptions);
            Assert.NotNull(contexto);
            Assert.Equal(new DateOnly(2026, 12, 1), contexto!.FechaHotel);
            Assert.Equal("Administrador", contexto.Rol);
            Assert.Null(contexto.ClienteId);
            Assert.NotNull(contexto.Kpis);
            Assert.Equal(3, contexto.Kpis!.HabitacionesInactivas);
            Assert.Single(contexto.Alertas);
            Assert.Equal("LLEGADAS_HOY", contexto.Alertas[0].Codigo);
            Assert.Equal("Alerta", contexto.Alertas[0].Severidad);
            Assert.Equal(3, contexto.Alertas[0].Cantidad);
            Assert.Equal("CheckInOut", contexto.Alertas[0].Modulo);
            Assert.Single(contexto.ReservacionesCliente);
            Assert.Equal(new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 }, contexto.ReservacionesCliente[0].RowVersion);
            Assert.Single(contexto.PedidosActivosCliente);
            Assert.Equal(210.00m, contexto.SaldoPendienteCliente);
            Assert.Single(contexto.EventosRecientes);
            Assert.Equal("evt001", contexto.EventosRecientes[0].Id);
            Assert.Equal("ReservacionesActualizadas", contexto.EventosRecientes[0].Evento);
            Assert.Equal("Reservaciones", contexto.EventosRecientes[0].Modulo);
            Assert.Equal("Crear", contexto.EventosRecientes[0].Accion);
            Assert.Equal(42, contexto.EventosRecientes[0].EntidadId);
            Assert.Equal(7, contexto.EventosRecientes[0].ClienteId);
            Assert.Equal("admin", contexto.EventosRecientes[0].Usuario);
            Assert.Equal("Administrador", contexto.EventosRecientes[0].Rol);
            Assert.NotNull(contexto.EventosRecientes[0].Datos);
            Assert.Single(contexto.AccionesSugeridas);
            Assert.Equal("Revisar llegadas pendientes de hoy", contexto.AccionesSugeridas[0]);

            // Verificar también round-trip de RowVersion en modelos de solicitud
            var modReq = new ModificarReservacionRequestModel { HabitacionId = 12, RowVersion = [9, 8, 7] };
            var modDto = JsonSerializer.Deserialize<ModificarReservacionRequestDTO>(
                JsonSerializer.Serialize(modReq, WebJsonOptions), WebJsonOptions);
            Assert.Equal(new byte[] { 9, 8, 7 }, modDto!.RowVersion);

            var ciReq = new CheckInRequestModel { ReservacionId = 42, RowVersion = [4, 5] };
            var ciDto = JsonSerializer.Deserialize<CheckInRequestDTO>(
                JsonSerializer.Serialize(ciReq, WebJsonOptions), WebJsonOptions);
            Assert.Equal(new byte[] { 4, 5 }, ciDto!.RowVersion);

            var coReq = new CheckOutRequestModel { ReservacionId = 42, RowVersion = [6, 7] };
            var coDto = JsonSerializer.Deserialize<CheckOutRequestDTO>(
                JsonSerializer.Serialize(coReq, WebJsonOptions), WebJsonOptions);
            Assert.Equal(new byte[] { 6, 7 }, coDto!.RowVersion);
        }

        [Fact]
        public void UiTheme_AjustarSplitSeguro_NuncaLanzaExcepcionConAnchoPequeno()
        {
            EjecutarEnSta(() =>
            {
                using var form = new Form { ClientSize = new Size(800, 400) };
                using var contenedor = new Panel { Dock = DockStyle.Fill };
                using var split = new SplitContainer
                {
                    Orientation = Orientation.Vertical,
                    Dock = DockStyle.Fill
                };
                contenedor.Controls.Add(split);
                form.Controls.Add(contenedor);
                form.CreateControl();
                form.PerformLayout();

                // 1. Estado amplio inicial
                UiTheme.AjustarSplitSeguro(split, 420, 260, 260);
                Assert.Equal(800, split.Width);
                Assert.Equal(420, split.SplitterDistance);
                Assert.Equal(260, split.Panel1MinSize);
                Assert.Equal(260, split.Panel2MinSize);

                // 2. Reducción dinámica del contenedor padre de 800 -> 200
                form.ClientSize = new Size(200, 400);
                form.PerformLayout();
                var exShrink = Record.Exception(() => UiTheme.AjustarSplitSeguro(split, 420, 260, 260));
                Assert.Null(exShrink);
                Assert.True(split.Width <= 200, $"Se esperaba split.Width <= 200 pero fue {split.Width}");
                Assert.True(split.Panel1MinSize < 260, $"Se esperaba Panel1MinSize < 260 pero fue {split.Panel1MinSize}");
                Assert.InRange(split.SplitterDistance, split.Panel1MinSize, split.Width - split.Panel2MinSize - split.SplitterWidth);

                // 3. Caso Width <= SplitterWidth (disponible <= 0)
                using var splitMinimo = new SplitContainer
                {
                    Orientation = Orientation.Vertical,
                    Panel1MinSize = 0,
                    Panel2MinSize = 0,
                    SplitterWidth = 4
                };
                splitMinimo.Size = new Size(4, 200);
                Assert.True(splitMinimo.Width <= splitMinimo.SplitterWidth, $"Se esperaba Width <= SplitterWidth pero Width={splitMinimo.Width}, SplitterWidth={splitMinimo.SplitterWidth}");
                Assert.Null(Record.Exception(() => UiTheme.AjustarSplitSeguro(splitMinimo, 100, 50, 50)));

                // 4. Caso Panel1Collapsed = true
                split.Panel1Collapsed = true;
                Assert.Null(Record.Exception(() => UiTheme.AjustarSplitSeguro(split, 100, 50, 50)));
                split.Panel1Collapsed = false;

                // 5. Orientación horizontal con alto reducido
                using var splitHoriz = new SplitContainer
                {
                    Orientation = Orientation.Horizontal,
                    Size = new Size(400, 180)
                };
                form.Controls.Add(splitHoriz);
                var exHoriz = Record.Exception(() => UiTheme.AjustarSplitSeguro(splitHoriz, 300, 200, 200));
                Assert.Null(exHoriz);
                Assert.InRange(splitHoriz.SplitterDistance, splitHoriz.Panel1MinSize, splitHoriz.Height - splitHoriz.Panel2MinSize - splitHoriz.SplitterWidth);
            });
        }

        [Fact]
        public void UiTheme_ConfigurarBarraFiltros_CambioDePadreYDisposeNoFalla()
        {
            EjecutarEnSta(() =>
            {
                using var parent1 = new Panel { Size = new Size(640, 400), Padding = new Padding(10) };
                using var parent2 = new Panel { Size = new Size(500, 400), Padding = new Padding(15) };
                var flp = new FlowLayoutPanel();

                UiTheme.ConfigurarBarraFiltros(flp);
                parent1.Controls.Add(flp);
                // Llamada repetida no debe duplicar suscripciones ni fallar
                UiTheme.ConfigurarBarraFiltros(flp);

                Assert.Equal(DockStyle.Top, flp.Dock);
                Assert.True(flp.AutoSize);
                Assert.Equal(AutoSizeMode.GrowAndShrink, flp.AutoSizeMode);
                Assert.True(flp.WrapContents);
                Assert.Equal(FlowDirection.LeftToRight, flp.FlowDirection);
                Assert.Equal(UiTheme.SuperficieLino, flp.BackColor);
                Assert.Equal(new Padding(12, 8, 12, 8), flp.Padding);
                Assert.Equal(new Size(620, 0), flp.MaximumSize);

                parent1.Size = new Size(480, 400);
                Assert.Equal(new Size(460, 0), flp.MaximumSize);

                // Cambiar de padre: parent1 ya no debe alterar MaximumSize; parent2 sí
                parent1.Controls.Remove(flp);
                parent2.Controls.Add(flp);
                Assert.Equal(new Size(470, 0), flp.MaximumSize);

                parent1.Size = new Size(900, 400);
                Assert.Equal(new Size(470, 0), flp.MaximumSize);

                parent2.Size = new Size(340, 400);
                Assert.Equal(new Size(310, 0), flp.MaximumSize);

                parent2.Size = new Size(120, 400);
                Assert.Equal(new Size(200, 0), flp.MaximumSize);

                // Disponer flp y luego redimensionar parent2 no debe lanzar excepciones
                flp.Dispose();
                Assert.Null(Record.Exception(() => parent2.Size = new Size(720, 400)));
                Assert.Null(Record.Exception(() => UiTheme.ConfigurarBarraFiltros(flp)));
                Assert.Null(Record.Exception(() => UiTheme.LimpiarControlesConDispose(flp)));

                using var tab = new TabControl();
                UiTheme.EstilizarTabControl(tab, 150);
                Assert.Equal(150, tab.ItemSize.Width);

                Assert.Equal("Crítica", UiTheme.EtiquetaEstadoLegible("Critica"));
                Assert.Equal("Bloqueada", UiTheme.EtiquetaEstadoLegible("Bloqueada"));
                Assert.Equal("Inactiva", UiTheme.EtiquetaEstadoLegible("Inactiva"));
                Assert.Equal("Alerta", UiTheme.EtiquetaEstadoLegible("Alerta"));
                Assert.Equal("Info", UiTheme.EtiquetaEstadoLegible("Info"));

                using var bmp = new Bitmap(24, 24);
                using var g = Graphics.FromImage(bmp);
                Assert.Null(Record.Exception(() => VectorIcons.Draw(g, IconKind.MessageCircle, new RectangleF(4, 4, 16, 16), UiTheme.Primario)));
                Assert.Null(Record.Exception(() => VectorIcons.Draw(g, IconKind.Send, new RectangleF(4, 4, 16, 16), UiTheme.Primario)));
            });
        }

        [Fact]
        public void UiTheme_LimpiarControlesConDispose_DisponeHijosYLimpiaColeccion()
        {
            EjecutarEnSta(() =>
            {
                using var parent = new Panel();
                var hijos = new[] { new Panel(), new Panel(), new Panel() };
                foreach (var hijo in hijos)
                {
                    parent.Controls.Add(hijo);
                }

                UiTheme.LimpiarControlesConDispose(parent);

                Assert.Empty(parent.Controls);
                foreach (var hijo in hijos)
                {
                    Assert.True(hijo.IsDisposed);
                }
            });
        }

        private sealed class CapturingHttpMessageHandler : HttpMessageHandler
        {
            public HttpRequestMessage? UltimaSolicitud { get; private set; }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                UltimaSolicitud = request;
                var response = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("{\"success\":true,\"data\":null,\"statusCode\":200}", Encoding.UTF8, "application/json")
                };
                return Task.FromResult(response);
            }
        }

        private static void EjecutarEnSta(Action accion)
        {
            Exception? error = null;
            var hilo = new Thread(() =>
            {
                try
                {
                    accion();
                }
                catch (Exception ex)
                {
                    error = ex;
                }
            });
            hilo.SetApartmentState(ApartmentState.STA);
            hilo.Start();
            hilo.Join();

            if (error != null)
            {
                ExceptionDispatchInfo.Capture(error).Throw();
            }
        }
    }
}
