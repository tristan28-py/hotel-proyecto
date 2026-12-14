using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Dominio.Enums;
using Hotel.Tests.Infraestructura;
using Hotel.Utilitario;
using Xunit;

namespace Hotel.Tests
{
    public class WebPortalEndToEndFlowTests
    {
        private static readonly JsonSerializerOptions JsonWebOptions = new(JsonSerializerDefaults.Web);

        private static async Task<LoginResponseDTO> LoginAsync(HttpClient client, string username, string password)
        {
            var resp = await client.PostAsJsonAsync(
                "/api/auth/login",
                new LoginRequestDTO { Username = username, Password = password });

            string body = await resp.Content.ReadAsStringAsync();
            Assert.True(resp.StatusCode == HttpStatusCode.OK, $"Login falló: {resp.StatusCode} - {body}");

            var res = JsonSerializer.Deserialize<Result<LoginResponseDTO>>(body, JsonWebOptions);
            Assert.NotNull(res);
            Assert.True(res!.Success, res.Error);
            return res.Data!;
        }

        private static async Task<(HttpClient Client, LoginResponseDTO Sesion)> CrearClienteAutenticadoAsync(
            HotelApiFactory factory,
            string username,
            string password)
        {
            var client = factory.CreateClient();
            var sesion = await LoginAsync(client, username, password);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", sesion.Token);
            return (client, sesion);
        }

        private static async Task<Result<T>> LeerResultAsync<T>(HttpResponseMessage response)
        {
            string body = await response.Content.ReadAsStringAsync();
            var res = JsonSerializer.Deserialize<Result<T>>(body, JsonWebOptions);
            Assert.NotNull(res);
            return res!;
        }

        [Fact]
        public async Task WebPortal_SirveArchivosEstaticosYSinElementosIndeseados()
        {
            using var factory = new HotelApiFactory();
            using var client = factory.CreateClient();

            var htmlResp = await client.GetAsync("/");
            Assert.Equal(HttpStatusCode.OK, htmlResp.StatusCode);
            string html = await htmlResp.Content.ReadAsStringAsync();

            var cssResp = await client.GetAsync("/styles.css");
            Assert.Equal(HttpStatusCode.OK, cssResp.StatusCode);

            var jsResp = await client.GetAsync("/app.js");
            Assert.Equal(HttpStatusCode.OK, jsResp.StatusCode);
            string js = await jsResp.Content.ReadAsStringAsync();

            string combinado = html + "\n" + js;
            Assert.DoesNotContain("Swagger", combinado, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("En vivo", combinado, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("DIMEX", combinado, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("SinpeMovil", combinado, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("EnLimpieza", combinado, StringComparison.Ordinal);
            Assert.Contains("EnMantenimiento", combinado, StringComparison.Ordinal);
            Assert.Contains("TransferenciaBancaria", combinado, StringComparison.Ordinal);
            Assert.Contains("payload.error", js, StringComparison.Ordinal);
            Assert.DoesNotContain("Check-in", html, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("Check-out", html, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("Recepción · Entradas y salidas", js, StringComparison.Ordinal);
            Assert.Contains("humanizarTexto", js, StringComparison.Ordinal);
        }

        [Fact]
        public async Task FlujoCompleto_RegistroReservaCheckInRestaurantePagoCheckOut_SinErrores400()
        {
            using var factory = new HotelApiFactory();
            DateOnly hoy = factory.Reloj.HoyHotel;
            DateOnly salida = hoy.AddDays(2);

            // 1. Registro de huésped nuevo desde el portal web
            using var guestClient = factory.CreateClient();
            var regResp = await guestClient.PostAsJsonAsync("/api/auth/registro", new RegistroHuespedRequestDTO
            {
                Username = "huesped.e2e",
                Password = "ClaveSegura123!",
                TipoDocumento = TipoDocumentoConst.Cedula,
                NumeroDocumento = "1-9090-8080",
                Nombres = "Laura",
                Apellidos = "Méndez Solís",
                Nacionalidad = "Costarricense",
                Email = "laura.e2e@costadorada.cr",
                Telefono = "8888-1122"
            });
            Assert.Equal(HttpStatusCode.Created, regResp.StatusCode);
            var regResult = await LeerResultAsync<LoginResponseDTO>(regResp);
            Assert.True(regResult.Success, regResult.Error);
            var guestSession = regResult.Data!;
            guestClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", guestSession.Token);
            Assert.True(guestSession.ClienteId.HasValue);

            // 2. Buscar disponibilidad y cotizar Suite 301
            var dispResp = await guestClient.GetAsync(
                $"/api/habitaciones/disponibles?fechaInicio={hoy:yyyy-MM-dd}&fechaFin={salida:yyyy-MM-dd}&huespedes=2");
            Assert.Equal(HttpStatusCode.OK, dispResp.StatusCode);
            var dispRes = await LeerResultAsync<List<ETHabitacion>>(dispResp);
            Assert.Contains(dispRes.Data!, h => h.Id == factory.Seed.Hab301Id);

            var cotResp = await guestClient.PostAsJsonAsync("/api/reservaciones/cotizar", new CotizacionRequestDTO
            {
                HabitacionId = factory.Seed.Hab301Id,
                ClienteId = guestSession.ClienteId!.Value,
                FechaInicio = hoy,
                FechaFin = salida,
                CantidadHuespedes = 2
            });
            Assert.Equal(HttpStatusCode.OK, cotResp.StatusCode);
            var cotRes = await LeerResultAsync<CotizacionResponseDTO>(cotResp);
            Assert.True(cotRes.Success && cotRes.Data!.Disponible, cotRes.Error);

            // 3. Crear reservación pagando anticipo con tarjeta y referencia
            var resCreateResp = await guestClient.PostAsJsonAsync("/api/reservaciones", new CrearReservacionRequestDTO
            {
                ClienteId = guestSession.ClienteId.Value,
                HabitacionId = factory.Seed.Hab301Id,
                FechaInicio = hoy,
                FechaFin = salida,
                CantidadHuespedes = 2,
                Observaciones = "Llegada tarde",
                ConfirmarConAnticipo = true,
                MontoAnticipoPagado = cotRes.Data.MontoAnticipoRequerido,
                MetodoPagoAnticipo = MetodoPagoConst.TarjetaCredito,
                ReferenciaPagoAnticipo = "WEB-125500"
            });
            Assert.Equal(HttpStatusCode.Created, resCreateResp.StatusCode);
            var creada = (await LeerResultAsync<ETReservacion>(resCreateResp)).Data!;
            Assert.Equal(EstadoReservacion.Confirmada, creada.Estado);

            // 4. Recepción realiza Check-in con llaves y RowVersion
            var (staffClient, _) = await CrearClienteAutenticadoAsync(
                factory, HotelApiFactory.RecepcionUsername, HotelApiFactory.RecepcionPassword);
            using (staffClient)
            {
                var checkInResp = await staffClient.PostAsJsonAsync("/api/reservaciones/checkin", new CheckInRequestDTO
                {
                    ReservacionId = creada.Id,
                    LlavesAsignadas = "LLAVE-301A",
                    Acompanantes = "Carlos Méndez",
                    Observaciones = "Check-in en recepción",
                    RowVersion = creada.RowVersion
                });
                string ciBody = await checkInResp.Content.ReadAsStringAsync();
                Assert.True(checkInResp.StatusCode == HttpStatusCode.OK, $"Check-in falló: {checkInResp.StatusCode} - {ciBody}");

                // 5. Huésped realiza pedido a habitación y pedido en mesa del salón
                DateTime horaDeseada = factory.Reloj.LocalNow.AddMinutes(20);
                var pedRoomResp = await guestClient.PostAsJsonAsync("/api/restaurante/pedidos", new CrearPedidoRestauranteRequestDTO
                {
                    ReservacionId = creada.Id,
                    FechaHoraDeseada = horaDeseada,
                    EsRoomService = true,
                    NumeroMesa = null,
                    InstruccionesEspeciales = "Sin picante",
                    Items = [new CrearPedidoItemDTO { PlatilloId = factory.Seed.PlatilloCevicheId, Cantidad = 1 }]
                });
                Assert.Equal(HttpStatusCode.Created, pedRoomResp.StatusCode);
                var pedRoom = (await LeerResultAsync<ETPedidoRestaurante>(pedRoomResp)).Data!;

                var pedMesaResp = await guestClient.PostAsJsonAsync("/api/restaurante/pedidos", new CrearPedidoRestauranteRequestDTO
                {
                    ReservacionId = creada.Id,
                    FechaHoraDeseada = horaDeseada,
                    EsRoomService = false,
                    NumeroMesa = "Mesa 101",
                    Items = [new CrearPedidoItemDTO { PlatilloId = factory.Seed.PlatilloSalmonId, Cantidad = 1 }]
                });
                Assert.Equal(HttpStatusCode.Created, pedMesaResp.StatusCode);
                var pedMesa = (await LeerResultAsync<ETPedidoRestaurante>(pedMesaResp)).Data!;

                // 6. Staff avanza ambos pedidos hasta Entregado (incluyendo cancelación si quedara alguno abierto)
                foreach (int pedidoId in new[] { pedRoom.Id, pedMesa.Id })
                {
                    foreach (string estado in new[] { EstadoPedidoConst.EnCocina, EstadoPedidoConst.EnCamino, EstadoPedidoConst.Entregado })
                    {
                        var stResp = await staffClient.PatchAsync($"/api/restaurante/pedidos/{pedidoId}/estado?estado={estado}", null);
                        Assert.Equal(HttpStatusCode.OK, stResp.StatusCode);
                    }
                }

                // 7. Abono parcial con TransferenciaBancaria y Check-out con saldo restante
                var abonoResp = await staffClient.PostAsJsonAsync("/api/pagos", new ETPago
                {
                    ReservacionId = creada.Id,
                    Monto = 10.00m,
                    MetodoPago = MetodoPagoConst.TransferenciaBancaria,
                    ReferenciaTransaccion = "ABONO-9988",
                    TipoComprobante = TipoComprobanteConst.Recibo
                });
                Assert.Equal(HttpStatusCode.Created, abonoResp.StatusCode);

                var estadoCuentaResp = await staffClient.GetAsync($"/api/reservaciones/{creada.Id}/estado-cuenta");
                var estadoCuenta = (await LeerResultAsync<EstadoCuentaReservacionDTO>(estadoCuentaResp)).Data!;
                Assert.True(estadoCuenta.SaldoPendiente > 0m);

                var reservActualResp = await staffClient.GetAsync($"/api/reservaciones/{creada.Id}");
                var reservActual = (await LeerResultAsync<ETReservacion>(reservActualResp)).Data!;

                var checkOutResp = await staffClient.PostAsJsonAsync("/api/reservaciones/checkout", new CheckOutRequestDTO
                {
                    ReservacionId = creada.Id,
                    AjustesCheckOut = 0m,
                    Observaciones = "Sin novedades",
                    MontoPagoFinal = estadoCuenta.SaldoPendiente,
                    MetodoPagoFinal = MetodoPagoConst.TarjetaCredito,
                    ReferenciaPagoFinal = "CIERRE-301",
                    TipoComprobante = TipoComprobanteConst.Factura,
                    RowVersion = reservActual.RowVersion
                });
                string coBody = await checkOutResp.Content.ReadAsStringAsync();
                Assert.True(checkOutResp.StatusCode == HttpStatusCode.OK, $"Check-out falló: {checkOutResp.StatusCode} - {coBody}");

                // 8. Habitación pasa de EnLimpieza a Disponible
                var habReadyResp = await staffClient.PatchAsync($"/api/habitaciones/{factory.Seed.Hab301Id}/estado?estado={EstadoHabitacion.Disponible}", null);
                Assert.Equal(HttpStatusCode.OK, habReadyResp.StatusCode);
            }
        }

        [Fact]
        public async Task CheckOut_ConSaldoCeroYMontoPagoFinalNull_CompletaSinError400()
        {
            using var factory = new HotelApiFactory();
            var (staffClient, _) = await CrearClienteAutenticadoAsync(
                factory, HotelApiFactory.RecepcionUsername, HotelApiFactory.RecepcionPassword);

            using (staffClient)
            {
                var ecResp = await staffClient.GetAsync($"/api/reservaciones/{factory.Seed.ReservaCliente1EnCursoId}/estado-cuenta");
                var ec = (await LeerResultAsync<EstadoCuentaReservacionDTO>(ecResp)).Data!;

                // Avanzar pedido abierto de seed (EnCocina -> EnCamino -> Entregado) para permitir check-out
                foreach (string st in new[] { EstadoPedidoConst.EnCamino, EstadoPedidoConst.Entregado })
                {
                    var advPed = await staffClient.PatchAsync($"/api/restaurante/pedidos/{factory.Seed.PedidoReserva1Id}/estado?estado={st}", null);
                    Assert.Equal(HttpStatusCode.OK, advPed.StatusCode);
                }

                // Pagar saldo completo en efectivo
                ecResp = await staffClient.GetAsync($"/api/reservaciones/{factory.Seed.ReservaCliente1EnCursoId}/estado-cuenta");
                ec = (await LeerResultAsync<EstadoCuentaReservacionDTO>(ecResp)).Data!;
                if (ec.SaldoPendiente > 0m)
                {
                    var payResp = await staffClient.PostAsJsonAsync("/api/pagos", new ETPago
                    {
                        ReservacionId = factory.Seed.ReservaCliente1EnCursoId,
                        Monto = ec.SaldoPendiente,
                        MetodoPago = MetodoPagoConst.Efectivo,
                        TipoComprobante = TipoComprobanteConst.Recibo
                    });
                    Assert.Equal(HttpStatusCode.Created, payResp.StatusCode);
                }

                // Enviar montoPagoFinal = 0 debe rechazar con HTTP 400 y texto claro en "error"
                var badCoResp = await staffClient.PostAsJsonAsync("/api/reservaciones/checkout", new CheckOutRequestDTO
                {
                    ReservacionId = factory.Seed.ReservaCliente1EnCursoId,
                    AjustesCheckOut = 0m,
                    MontoPagoFinal = 0m,
                    TipoComprobante = TipoComprobanteConst.Factura
                });
                Assert.Equal(HttpStatusCode.BadRequest, badCoResp.StatusCode);
                var badCo = await LeerResultAsync<EstadoCuentaReservacionDTO>(badCoResp);
                Assert.False(string.IsNullOrWhiteSpace(badCo.Error));

                // Enviar montoPagoFinal = null debe completar Check-out sin error 400
                var okCoResp = await staffClient.PostAsJsonAsync("/api/reservaciones/checkout", new CheckOutRequestDTO
                {
                    ReservacionId = factory.Seed.ReservaCliente1EnCursoId,
                    AjustesCheckOut = 0m,
                    MontoPagoFinal = null,
                    MetodoPagoFinal = null,
                    ReferenciaPagoFinal = null,
                    TipoComprobante = TipoComprobanteConst.Factura
                });
                string okBody = await okCoResp.Content.ReadAsStringAsync();
                Assert.True(okCoResp.StatusCode == HttpStatusCode.OK, okBody);
            }
        }

        [Fact]
        public async Task CheckIn_ReglasNegocio_RetornanErrorClaroEnCampoError()
        {
            using var factory = new HotelApiFactory();
            var (staffClient, _) = await CrearClienteAutenticadoAsync(
                factory, HotelApiFactory.RecepcionUsername, HotelApiFactory.RecepcionPassword);

            using (staffClient)
            {
                // 1. Check-in sobre PendientePago -> 400 con campo error en español
                var pendResp = await staffClient.PostAsJsonAsync("/api/reservaciones/checkin", new CheckInRequestDTO
                {
                    ReservacionId = factory.Seed.ReservaCliente1PendienteId,
                    LlavesAsignadas = "LLAVE-301A"
                });
                Assert.Equal(HttpStatusCode.BadRequest, pendResp.StatusCode);
                var pendErr = await LeerResultAsync<ETReservacion>(pendResp);
                Assert.Contains("Confirmada", pendErr.Error, StringComparison.OrdinalIgnoreCase);

                // 2. Check-in fuera de ventana de llegada (reserva futura) -> 400 con campo error claro
                DateOnly futuroInicio = factory.Reloj.HoyHotel.AddDays(10);
                var futCreate = await staffClient.PostAsJsonAsync("/api/reservaciones", new CrearReservacionRequestDTO
                {
                    ClienteId = factory.Seed.Cliente1Id,
                    HabitacionId = factory.Seed.Hab301Id,
                    FechaInicio = futuroInicio,
                    FechaFin = futuroInicio.AddDays(2),
                    CantidadHuespedes = 1,
                    ConfirmarConAnticipo = true,
                    MontoAnticipoPagado = 200.00m,
                    MetodoPagoAnticipo = MetodoPagoConst.Efectivo
                });
                Assert.Equal(HttpStatusCode.Created, futCreate.StatusCode);
                var futReserva = (await LeerResultAsync<ETReservacion>(futCreate)).Data!;

                var futCiResp = await staffClient.PostAsJsonAsync("/api/reservaciones/checkin", new CheckInRequestDTO
                {
                    ReservacionId = futReserva.Id,
                    LlavesAsignadas = "LLAVE-301A"
                });
                Assert.Equal(HttpStatusCode.BadRequest, futCiResp.StatusCode);
                var futCiErr = await LeerResultAsync<ETReservacion>(futCiResp);
                Assert.Contains("ventana de llegada", futCiErr.Error, StringComparison.OrdinalIgnoreCase);
            }
        }

        [Fact]
        public async Task NotificacionesOperativas_ContextoOperativo_RegistraYAislaEventosPorRol()
        {
            using var factory = new HotelApiFactory();
            var (staffClient, _) = await CrearClienteAutenticadoAsync(
                factory, HotelApiFactory.RecepcionUsername, HotelApiFactory.RecepcionPassword);
            var (cliente1Client, _) = await CrearClienteAutenticadoAsync(
                factory, HotelApiFactory.Cliente1Username, HotelApiFactory.Cliente1Password);
            var (cliente2Client, _) = await CrearClienteAutenticadoAsync(
                factory, HotelApiFactory.Cliente2Username, HotelApiFactory.Cliente2Password);

            using (staffClient)
            using (cliente1Client)
            using (cliente2Client)
            {
                // Cliente 2 hace check-in y ordena en restaurante sobre su reservación confirmada
                var ciResp = await staffClient.PostAsJsonAsync("/api/reservaciones/checkin", new CheckInRequestDTO
                {
                    ReservacionId = factory.Seed.ReservaCliente2ConfirmadaId,
                    LlavesAsignadas = "LLAVE-201A"
                });
                Assert.Equal(HttpStatusCode.OK, ciResp.StatusCode);

                var pedResp = await cliente2Client.PostAsJsonAsync("/api/restaurante/pedidos", new CrearPedidoRestauranteRequestDTO
                {
                    ReservacionId = factory.Seed.ReservaCliente2ConfirmadaId,
                    FechaHoraDeseada = factory.Reloj.LocalNow.AddMinutes(15),
                    EsRoomService = true,
                    Items = [new CrearPedidoItemDTO { PlatilloId = factory.Seed.PlatilloCevicheId, Cantidad = 1 }]
                });
                Assert.Equal(HttpStatusCode.Created, pedResp.StatusCode);

                // Staff ve todos los eventos operativos
                var ctxStaff = (await LeerResultAsync<ContextoOperativoDTO>(
                    await staffClient.GetAsync("/api/reportes/contexto-operativo?maxEventos=25"))).Data!;
                Assert.Contains(ctxStaff.EventosRecientes, e => e.ClienteId == factory.Seed.Cliente2Id);

                // Cliente 2 ve sus propios eventos, Cliente 1 NO ve eventos de Cliente 2
                var ctxC2 = (await LeerResultAsync<ContextoOperativoDTO>(
                    await cliente2Client.GetAsync("/api/reportes/contexto-operativo?maxEventos=25"))).Data!;
                Assert.NotEmpty(ctxC2.EventosRecientes);
                Assert.All(ctxC2.EventosRecientes, e =>
                    Assert.True(e.ClienteId == null || e.ClienteId == factory.Seed.Cliente2Id));

                var ctxC1 = (await LeerResultAsync<ContextoOperativoDTO>(
                    await cliente1Client.GetAsync("/api/reportes/contexto-operativo?maxEventos=25"))).Data!;
                Assert.DoesNotContain(ctxC1.EventosRecientes, e => e.ClienteId == factory.Seed.Cliente2Id);
            }
        }
    }
}
