using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Hotel.Api.Servicios;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Dominio.Enums;
using Hotel.Dominio.InterfazLN;
using Hotel.Tests.Infraestructura;
using Hotel.Utilitario;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Xunit;

namespace Hotel.Tests
{
    public class ApiSeguridadIntegrationTests
    {
        private static readonly JsonSerializerOptions JsonWebOptions = new(JsonSerializerDefaults.Web);

        private static HttpClient CrearClienteAnonimo(HotelApiFactory factory) =>
            factory.CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });

        private static async Task<LoginResponseDTO> LoginAsync(
            HttpClient client,
            string username,
            string password)
        {
            var response = await client.PostAsJsonAsync(
                "/api/auth/login",
                new LoginRequestDTO { Username = username, Password = password });

            string body = await response.Content.ReadAsStringAsync();
            Assert.True(
                response.StatusCode == HttpStatusCode.OK,
                $"Login falló para '{username}': HTTP {(int)response.StatusCode} - {body}");

            var result = JsonSerializer.Deserialize<Result<LoginResponseDTO>>(body, JsonWebOptions);
            Assert.NotNull(result);
            Assert.True(result!.Success, result.Error);
            Assert.NotNull(result.Data);
            Assert.False(string.IsNullOrWhiteSpace(result.Data!.Token));

            return result.Data;
        }

        private static async Task<(HttpClient Client, LoginResponseDTO Sesion)> CrearClienteAutenticadoAsync(
            HotelApiFactory factory,
            string username,
            string password)
        {
            var client = CrearClienteAnonimo(factory);
            var sesion = await LoginAsync(client, username, password);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", sesion.Token);
            return (client, sesion);
        }

        private static async Task<Result<T>> LeerResultAsync<T>(HttpResponseMessage response)
        {
            string body = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<Result<T>>(body, JsonWebOptions);
            Assert.NotNull(result);
            return result!;
        }

        private sealed record CasoEndpointProhibido(
            string Descripcion,
            Func<Task<HttpResponseMessage>> Ejecutar,
            string? TextoEsperadoEnError = null);

        private static async Task<string?> ValidarErrorResultCamelCaseAsync(
            HttpResponseMessage response,
            HttpStatusCode expectedStatus,
            string? textoEsperadoEnError = null)
        {
            string body = await response.Content.ReadAsStringAsync();
            if (response.StatusCode != expectedStatus)
                return $"esperado HTTP {(int)expectedStatus}, recibido HTTP {(int)response.StatusCode}. Body: {body}";

            if (string.IsNullOrWhiteSpace(body))
                return "la respuesta de error no debe estar vacía.";

            JsonDocument doc;
            try
            {
                doc = JsonDocument.Parse(body);
            }
            catch (JsonException ex)
            {
                return $"el cuerpo no es JSON válido ({ex.Message}): {body}";
            }

            using (doc)
            {
                var root = doc.RootElement;

                if (!root.TryGetProperty("success", out var successProp))
                    return $"falta 'success' en camelCase: {body}";
                if (root.TryGetProperty("Success", out _))
                    return $"no debe serializar 'Success' en PascalCase: {body}";
                if (successProp.ValueKind != JsonValueKind.False)
                    return $"'success' debe ser false: {body}";

                if (!root.TryGetProperty("statusCode", out var statusProp))
                    return $"falta 'statusCode' en camelCase: {body}";
                if (statusProp.ValueKind != JsonValueKind.Number || statusProp.GetInt32() != (int)expectedStatus)
                    return $"'statusCode' esperado {(int)expectedStatus}: {body}";

                if (!root.TryGetProperty("error", out var errorProp))
                    return $"falta 'error' en camelCase: {body}";
                string? errorMsg = errorProp.ValueKind == JsonValueKind.String ? errorProp.GetString() : null;
                if (string.IsNullOrWhiteSpace(errorMsg))
                    return $"el mensaje 'error' no debe estar vacío: {body}";

                if (!root.TryGetProperty("data", out var dataProp))
                    return $"falta 'data' en camelCase: {body}";
                if (dataProp.ValueKind != JsonValueKind.Null)
                    return $"'data' debe ser null: {body}";

                if (!string.IsNullOrWhiteSpace(textoEsperadoEnError) &&
                    !errorMsg.Contains(textoEsperadoEnError, StringComparison.OrdinalIgnoreCase))
                {
                    return $"el error '{errorMsg}' no contiene '{textoEsperadoEnError}'.";
                }
            }

            return null;
        }

        private static async Task AssertErrorResultCamelCaseAsync(
            HttpResponseMessage response,
            HttpStatusCode expectedStatus,
            string? textoEsperadoEnError = null)
        {
            string? fallo = await ValidarErrorResultCamelCaseAsync(response, expectedStatus, textoEsperadoEnError);
            Assert.True(fallo is null, fallo);
        }

        private static async Task VerificarMatrizProhibidosAsync(
            IEnumerable<CasoEndpointProhibido> casos,
            HttpStatusCode expectedStatus = HttpStatusCode.Forbidden)
        {
            var fallos = new List<string>();

            foreach (var caso in casos)
            {
                using var response = await caso.Ejecutar();
                string? fallo = await ValidarErrorResultCamelCaseAsync(
                    response,
                    expectedStatus,
                    caso.TextoEsperadoEnError);

                if (fallo is not null)
                {
                    fallos.Add($"[{caso.Descripcion}] {fallo}");
                }
            }

            Assert.True(
                fallos.Count == 0,
                $"Fallaron {fallos.Count} verificaciones de matriz (HTTP {(int)expectedStatus}):{Environment.NewLine}{string.Join(Environment.NewLine, fallos)}");
        }

        private static string GenerarJwtPersonalizado(
            string signingKey,
            int usuarioId,
            string username,
            string nombreCompleto,
            string rol,
            DateTime issuedAtUtc,
            DateTime expiresUtc,
            int? clienteId = null)
        {
            var claims = new Dictionary<string, object>
            {
                [JwtRegisteredClaimNames.Sub] = usuarioId.ToString(CultureInfo.InvariantCulture),
                [JwtRegisteredClaimNames.UniqueName] = username,
                [JwtRegisteredClaimNames.Name] = nombreCompleto,
                ["role"] = rol,
                [JwtRegisteredClaimNames.Jti] = Guid.NewGuid().ToString("N")
            };

            if (clienteId.HasValue && clienteId.Value > 0)
            {
                claims["cliente_id"] = clienteId.Value.ToString(CultureInfo.InvariantCulture);
            }

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey));
            var descriptor = new SecurityTokenDescriptor
            {
                Issuer = HotelApiFactory.TestJwtIssuer,
                Audience = HotelApiFactory.TestJwtAudience,
                IssuedAt = issuedAtUtc,
                NotBefore = issuedAtUtc,
                Expires = expiresUtc,
                Claims = claims,
                SigningCredentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256)
            };

            return new JsonWebTokenHandler().CreateToken(descriptor);
        }

        private static IReadOnlyList<CasoEndpointProhibido> CrearMatrizSoloStaff(
            HttpClient client,
            ApiSeedData seed) =>
        [
            new("Cliente -> PUT /api/clientes/{propio}", () => client.PutAsJsonAsync(
                $"/api/clientes/{seed.Cliente1Id}",
                new ETCliente
                {
                    Id = seed.Cliente1Id,
                    TipoDocumento = TipoDocumentoConst.Cedula,
                    NumeroDocumento = "1-1111-1111",
                    Nombres = "Carlos",
                    Apellidos = "Solís",
                    Nacionalidad = "Costarricense",
                    Email = "carlos.solis@test.com",
                    Telefono = "+506 8888-1111",
                    EsClienteFrecuente = true
                })),
            new("Cliente -> GET /api/clientes", () => client.GetAsync("/api/clientes")),
            new("Cliente -> POST /api/clientes", () => client.PostAsJsonAsync("/api/clientes", new ETCliente
            {
                TipoDocumento = TipoDocumentoConst.Cedula,
                NumeroDocumento = "9-9999-9999",
                Nombres = "Intento",
                Apellidos = "Bloqueado",
                Email = "bloqueado@test.com",
                Telefono = "+506 8000-0000"
            })),
            new("Cliente -> PATCH /api/habitaciones/{id}/estado", () =>
                client.PatchAsync($"/api/habitaciones/{seed.Hab301Id}/estado?estado=EnMantenimiento", null)),
            new("Cliente -> POST /api/reservaciones/{id}/confirmar", () =>
                client.PostAsync($"/api/reservaciones/{seed.ReservaCliente1PendienteId}/confirmar", null)),
            new("Cliente -> POST /api/reservaciones/checkin", () => client.PostAsJsonAsync("/api/reservaciones/checkin", new CheckInRequestDTO
            {
                ReservacionId = seed.ReservaCliente2ConfirmadaId,
                LlavesAsignadas = "LLAVE-201"
            })),
            new("Cliente -> POST /api/reservaciones/checkout", () => client.PostAsJsonAsync("/api/reservaciones/checkout", new CheckOutRequestDTO
            {
                ReservacionId = seed.ReservaCliente1EnCursoId
            })),
            new("Cliente -> GET /api/reportes/dashboard", () => client.GetAsync("/api/reportes/dashboard")),
            new("Cliente -> GET /api/reportes/ocupacion-mensual/2026", () => client.GetAsync("/api/reportes/ocupacion-mensual/2026")),
            new("Cliente -> GET /api/reportes/ocupacion-periodo", () =>
                client.GetAsync("/api/reportes/ocupacion-periodo?fechaInicio=2026-06-15&fechaFin=2026-06-17")),
            new("Cliente -> GET /api/reportes/ingresos", () =>
                client.GetAsync("/api/reportes/ingresos?fechaInicio=2026-06-01&fechaFin=2026-06-30")),
            new("Cliente -> GET /api/reportes/platillos-top", () => client.GetAsync("/api/reportes/platillos-top")),
            new("Cliente -> PATCH /api/restaurante/pedidos/{id}/estado", () =>
                client.PatchAsync($"/api/restaurante/pedidos/{seed.PedidoReserva1Id}/estado?estado=EnCamino", null))
        ];

        private static IReadOnlyList<CasoEndpointProhibido> CrearMatrizSoloAdmin(
            HttpClient client,
            ApiSeedData seed,
            string rolEtiqueta) =>
        [
            new($"{rolEtiqueta} -> GET /api/auth/usuarios", () => client.GetAsync("/api/auth/usuarios")),
            new($"{rolEtiqueta} -> POST /api/auth/usuarios", () => client.PostAsJsonAsync("/api/auth/usuarios", new CrearUsuarioRequestDTO
            {
                Username = $"intento.{rolEtiqueta.ToLowerInvariant()}",
                Password = "Password2026!",
                NombreCompleto = "Intento No Autorizado",
                Rol = RolUsuarioConst.Recepcionista
            })),
            new($"{rolEtiqueta} -> PATCH /api/auth/usuarios/{{id}}/estado", () =>
                client.PatchAsync($"/api/auth/usuarios/{seed.AdminUsuarioId}/estado?activo=false", null)),
            new($"{rolEtiqueta} -> POST /api/tiposhabitacion", () => client.PostAsJsonAsync("/api/tiposhabitacion", new ETTipoHabitacion
            {
                Nombre = "Presidencial",
                CapacidadAdultos = 4,
                CapacidadNinos = 2,
                PrecioBasePorNoche = 500m
            })),
            new($"{rolEtiqueta} -> PUT /api/tiposhabitacion/{{id}}", () => client.PutAsJsonAsync(
                $"/api/tiposhabitacion/{seed.TipoSimpleId}",
                new ETTipoHabitacion
                {
                    Id = seed.TipoSimpleId,
                    Nombre = "Simple Editada",
                    CapacidadAdultos = 1,
                    CapacidadNinos = 1,
                    PrecioBasePorNoche = 50m
                })),
            new($"{rolEtiqueta} -> DELETE /api/tiposhabitacion/{{id}}", () =>
                client.DeleteAsync($"/api/tiposhabitacion/{seed.TipoSimpleId}")),
            new($"{rolEtiqueta} -> POST /api/habitaciones", () => client.PostAsJsonAsync("/api/habitaciones", new ETHabitacion
            {
                Numero = "999",
                Piso = 9,
                TipoHabitacionId = seed.TipoSimpleId,
                EstadoOperativo = EstadoHabitacion.Disponible
            })),
            new($"{rolEtiqueta} -> PUT /api/habitaciones/{{id}}", () => client.PutAsJsonAsync(
                $"/api/habitaciones/{seed.Hab301Id}",
                new ETHabitacion
                {
                    Id = seed.Hab301Id,
                    Numero = "301",
                    Piso = 3,
                    TipoHabitacionId = seed.TipoSuiteId,
                    EstadoOperativo = EstadoHabitacion.Disponible,
                    Activa = true
                })),
            new($"{rolEtiqueta} -> DELETE /api/habitaciones/{{id}}", () =>
                client.DeleteAsync($"/api/habitaciones/{seed.Hab301Id}")),
            new($"{rolEtiqueta} -> POST /api/restaurante/categorias", () => client.PostAsJsonAsync(
                "/api/restaurante/categorias",
                new ETCategoriaPlatillo
                {
                    Nombre = "Postres",
                    Activo = true
                })),
            new($"{rolEtiqueta} -> PUT /api/restaurante/categorias/{{id}}", () => client.PutAsJsonAsync(
                $"/api/restaurante/categorias/{seed.CategoriaEntradasId}",
                new ETCategoriaPlatillo
                {
                    Id = seed.CategoriaEntradasId,
                    Nombre = "Entradas Editadas",
                    Activo = true
                })),
            new($"{rolEtiqueta} -> DELETE /api/restaurante/categorias/{{id}}", () =>
                client.DeleteAsync($"/api/restaurante/categorias/{seed.CategoriaEntradasId}")),
            new($"{rolEtiqueta} -> POST /api/restaurante/platillos", () => client.PostAsJsonAsync(
                "/api/restaurante/platillos",
                new ETPlatillo
                {
                    CategoriaId = seed.CategoriaEntradasId,
                    Nombre = "Flan",
                    Precio = 10m,
                    TiempoPreparacionMinutos = 5,
                    Disponible = true,
                    Activo = true
                })),
            new($"{rolEtiqueta} -> PUT /api/restaurante/platillos/{{id}}", () => client.PutAsJsonAsync(
                $"/api/restaurante/platillos/{seed.PlatilloCevicheId}",
                new ETPlatillo
                {
                    Id = seed.PlatilloCevicheId,
                    CategoriaId = seed.CategoriaEntradasId,
                    Nombre = "Ceviche Editado",
                    Precio = 1m,
                    TiempoPreparacionMinutos = 10,
                    Disponible = true,
                    Activo = true
                })),
            new($"{rolEtiqueta} -> DELETE /api/restaurante/platillos/{{id}}", () =>
                client.DeleteAsync($"/api/restaurante/platillos/{seed.PlatilloCevicheId}"))
        ];

        [Fact]
        public async Task EndpointsProtegidos_SinToken_Retornan401_YHealthEsPublico200()
        {
            await using var factory = new HotelApiFactory();
            using var client = CrearClienteAnonimo(factory);

            // Verificar que la configuración de prueba inyectó el JwtSettings:Key esperado
            var jwtSettings = factory.Services.GetRequiredService<JwtSettings>();
            Assert.Equal(HotelApiFactory.TestJwtKey, jwtSettings.Key);

            // Health es público ([AllowAnonymous])
            var healthResp = await client.GetAsync("/api/health");
            Assert.Equal(HttpStatusCode.OK, healthResp.StatusCode);
            string healthBody = await healthResp.Content.ReadAsStringAsync();
            using (var doc = JsonDocument.Parse(healthBody))
            {
                Assert.Equal("Saludable", doc.RootElement.GetProperty("estado").GetString());
                Assert.True(doc.RootElement.GetProperty("baseDatosConectada").GetBoolean());
            }

            // Todos los endpoints protegidos sin token deben devolver 401 envuelto en Result camelCase
            var getProtegidos = new[]
            {
                "/api/auth/usuarios",
                "/api/tiposhabitacion",
                "/api/habitaciones",
                "/api/clientes",
                "/api/reservaciones",
                "/api/restaurante/pedidos",
                "/api/reportes/dashboard",
                "/api/reportes/contexto-operativo"
            };

            foreach (string ruta in getProtegidos)
            {
                var resp = await client.GetAsync(ruta);
                await AssertErrorResultCamelCaseAsync(resp, HttpStatusCode.Unauthorized);
                Assert.Contains(
                    resp.Headers.WwwAuthenticate,
                    h => string.Equals(h.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase));
            }

            var pagoAnonResp = await client.PostAsJsonAsync("/api/pagos", new ETPago
            {
                ReservacionId = factory.Seed.ReservaCliente1PendienteId,
                Monto = 50.00m,
                MetodoPago = MetodoPagoConst.TarjetaCredito,
                ReferenciaTransaccion = "ANON-01"
            });
            await AssertErrorResultCamelCaseAsync(pagoAnonResp, HttpStatusCode.Unauthorized);

            // Token manipulado / inválido también debe retornar 401 en formato Result camelCase
            using var reqMalToken = new HttpRequestMessage(HttpMethod.Get, "/api/habitaciones");
            reqMalToken.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "header.payload.firmaInvalida");
            var malTokenResp = await client.SendAsync(reqMalToken);
            await AssertErrorResultCamelCaseAsync(malTokenResp, HttpStatusCode.Unauthorized);

            // Token JWT bien formado pero firmado con otra clave secreta debe ser rechazado con 401
            var jwtOtroSecreto = new JwtTokenService(new JwtSettings
            {
                Key = "ClaveSecretaDiferente_NoAutorizada_ParaFirmaJwt_2026_64CharsXYZ1",
                Issuer = HotelApiFactory.TestJwtIssuer,
                Audience = HotelApiFactory.TestJwtAudience,
                ExpirationMinutes = 60
            });
            var (tokenFirmaAjena, _) = jwtOtroSecreto.GenerarToken(new LoginResponseDTO
            {
                UsuarioId = factory.Seed.AdminUsuarioId,
                Username = HotelApiFactory.AdminUsername,
                NombreCompleto = "Administrador Sistema",
                Rol = RolUsuarioConst.Administrador
            });
            using var reqFirmaAjena = new HttpRequestMessage(HttpMethod.Get, "/api/auth/usuarios");
            reqFirmaAjena.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokenFirmaAjena);
            var firmaAjenaResp = await client.SendAsync(reqFirmaAjena);
            await AssertErrorResultCamelCaseAsync(firmaAjenaResp, HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task SignalRHubNegotiate_SinTokenRetorna401SinEnvoltorioApi_YConAccessTokenEnQueryRetorna200()
        {
            await using var factory = new HotelApiFactory();
            using var anonClient = CrearClienteAnonimo(factory);

            // Sin token: 401 con bypass de OnChallenge para /hubs/hotel (cuerpo vacío, sin envoltorio Result JSON)
            using var sinTokenResp = await anonClient.PostAsync("/hubs/hotel/negotiate?negotiateVersion=1", content: null);
            Assert.Equal(HttpStatusCode.Unauthorized, sinTokenResp.StatusCode);
            Assert.Contains(
                sinTokenResp.Headers.WwwAuthenticate,
                h => string.Equals(h.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase));
            string sinTokenBody = await sinTokenResp.Content.ReadAsStringAsync();
            Assert.True(
                string.IsNullOrWhiteSpace(sinTokenBody),
                $"OnChallenge para /hubs/hotel no debe escribir cuerpo JSON personalizado: {sinTokenBody}");

            // Token inválido en query string: también retorna 401 sin envoltorio personalizado
            using var invalidoResp = await anonClient.PostAsync(
                "/hubs/hotel/negotiate?negotiateVersion=1&access_token=header.payload.firmaInvalida",
                content: null);
            Assert.Equal(HttpStatusCode.Unauthorized, invalidoResp.StatusCode);
            Assert.True(string.IsNullOrWhiteSpace(await invalidoResp.Content.ReadAsStringAsync()));

            // Con JWT válido en ?access_token (sin header Authorization): OnMessageReceived lo extrae y negotiate responde 200
            var sesion = await LoginAsync(anonClient, HotelApiFactory.Cliente1Username, HotelApiFactory.Cliente1Password);
            string tokenEscapado = Uri.EscapeDataString(sesion.Token);

            using var conTokenResp = await anonClient.PostAsync(
                $"/hubs/hotel/negotiate?negotiateVersion=1&access_token={tokenEscapado}",
                content: null);
            string negotiateBody = await conTokenResp.Content.ReadAsStringAsync();
            Assert.True(
                conTokenResp.StatusCode == HttpStatusCode.OK,
                $"SignalR negotiate con ?access_token falló: HTTP {(int)conTokenResp.StatusCode} - {negotiateBody}");

            using (var doc = JsonDocument.Parse(negotiateBody))
            {
                var root = doc.RootElement;
                Assert.True(root.TryGetProperty("connectionId", out var connIdProp), negotiateBody);
                Assert.False(string.IsNullOrWhiteSpace(connIdProp.GetString()), negotiateBody);
                Assert.True(root.TryGetProperty("availableTransports", out var transportsProp), negotiateBody);
                Assert.Equal(JsonValueKind.Array, transportsProp.ValueKind);
                Assert.True(transportsProp.GetArrayLength() > 0, negotiateBody);
            }

            // El mismo ?access_token NO debe aceptarse en rutas REST fuera de /hubs/hotel
            using var restConQueryTokenResp = await anonClient.GetAsync($"/api/habitaciones?access_token={tokenEscapado}");
            await AssertErrorResultCamelCaseAsync(restConQueryTokenResp, HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task TokenJwtExpiradoConClaveValida_Retorna401EnApiYSignalR()
        {
            await using var factory = new HotelApiFactory();
            using var client = CrearClienteAnonimo(factory);

            DateTime ahoraUtc = DateTime.UtcNow;
            string tokenExpirado = GenerarJwtPersonalizado(
                signingKey: HotelApiFactory.TestJwtKey,
                usuarioId: factory.Seed.AdminUsuarioId,
                username: HotelApiFactory.AdminUsername,
                nombreCompleto: "Administrador Sistema",
                rol: RolUsuarioConst.Administrador,
                issuedAtUtc: ahoraUtc.AddMinutes(-10),
                expiresUtc: ahoraUtc.AddMinutes(-5));

            using (var reqUsuarios = new HttpRequestMessage(HttpMethod.Get, "/api/auth/usuarios"))
            {
                reqUsuarios.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokenExpirado);
                using var respUsuarios = await client.SendAsync(reqUsuarios);
                await AssertErrorResultCamelCaseAsync(respUsuarios, HttpStatusCode.Unauthorized);
                Assert.Contains(
                    respUsuarios.Headers.WwwAuthenticate,
                    h => string.Equals(h.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase));
            }

            using (var reqHabitaciones = new HttpRequestMessage(HttpMethod.Get, "/api/habitaciones"))
            {
                reqHabitaciones.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokenExpirado);
                using var respHabitaciones = await client.SendAsync(reqHabitaciones);
                await AssertErrorResultCamelCaseAsync(respHabitaciones, HttpStatusCode.Unauthorized);
            }

            using (var respHub = await client.PostAsync(
                $"/hubs/hotel/negotiate?negotiateVersion=1&access_token={Uri.EscapeDataString(tokenExpirado)}",
                content: null))
            {
                Assert.Equal(HttpStatusCode.Unauthorized, respHub.StatusCode);
                Assert.True(string.IsNullOrWhiteSpace(await respHub.Content.ReadAsStringAsync()));
            }

            // Control positivo: el mismo generador con expiración futura sí autentica (200)
            string tokenVigente = GenerarJwtPersonalizado(
                signingKey: HotelApiFactory.TestJwtKey,
                usuarioId: factory.Seed.AdminUsuarioId,
                username: HotelApiFactory.AdminUsername,
                nombreCompleto: "Administrador Sistema",
                rol: RolUsuarioConst.Administrador,
                issuedAtUtc: ahoraUtc.AddMinutes(-1),
                expiresUtc: ahoraUtc.AddMinutes(10));

            using var reqVigente = new HttpRequestMessage(HttpMethod.Get, "/api/auth/usuarios");
            reqVigente.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokenVigente);
            using var respVigente = await client.SendAsync(reqVigente);
            Assert.Equal(HttpStatusCode.OK, respVigente.StatusCode);
        }

        [Fact]
        public async Task TokenJwtClienteSinClaimClienteId_Retorna403EnEndpointsDeHuesped()
        {
            await using var factory = new HotelApiFactory();
            using var client = CrearClienteAnonimo(factory);

            DateTime ahoraUtc = DateTime.UtcNow;
            string tokenSinClienteId = GenerarJwtPersonalizado(
                signingKey: HotelApiFactory.TestJwtKey,
                usuarioId: factory.Seed.Cliente1UsuarioId,
                username: HotelApiFactory.Cliente1Username,
                nombreCompleto: "Carlos Solís",
                rol: RolUsuarioConst.Cliente,
                issuedAtUtc: ahoraUtc.AddMinutes(-1),
                expiresUtc: ahoraUtc.AddMinutes(30),
                clienteId: null);

            var jwtLeido = new JsonWebTokenHandler().ReadJsonWebToken(tokenSinClienteId);
            Assert.False(jwtLeido.TryGetClaim("cliente_id", out _));

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokenSinClienteId);

            await VerificarMatrizProhibidosAsync(
            [
                new("Cliente sin cliente_id -> GET /api/reservaciones",
                    () => client.GetAsync("/api/reservaciones"),
                    "perfil de huésped"),
                new("Cliente sin cliente_id -> GET /api/reportes/contexto-operativo",
                    () => client.GetAsync("/api/reportes/contexto-operativo"),
                    "perfil de huésped"),
                new("Cliente sin cliente_id -> GET /api/restaurante/pedidos",
                    () => client.GetAsync("/api/restaurante/pedidos"),
                    "perfil de huésped")
            ]);

            // Control positivo: el token es válido en firma, vigencia, usuario activo y rol en rutas de catálogo
            using var catalogoResp = await client.GetAsync("/api/habitaciones");
            Assert.Equal(HttpStatusCode.OK, catalogoResp.StatusCode);
        }

        [Fact]
        public async Task LoginConHashLegacySha256_RetornaJwtValido_YActualizaHashAPbkdf2EnBd()
        {
            await using var factory = new HotelApiFactory();
            using var client = CrearClienteAnonimo(factory);

            await using (var ctxAntes = factory.CrearContextoVerificacion())
            {
                var adminAntes = await ctxAntes.Usuarios.AsNoTracking()
                    .SingleAsync(u => u.Id == factory.Seed.AdminUsuarioId);
                Assert.Equal(HotelApiFactory.LegacyAdminPasswordHash, adminAntes.PasswordHash);
            }

            var sesion = await LoginAsync(client, HotelApiFactory.AdminUsername, HotelApiFactory.AdminPassword);
            Assert.Equal(factory.Seed.AdminUsuarioId, sesion.UsuarioId);
            Assert.Equal(RolUsuarioConst.Administrador, sesion.Rol);
            Assert.True(sesion.ExpiraUtc > DateTime.UtcNow.AddMinutes(470));

            // Verificar que el JWT emitido autentica inmediatamente una ruta protegida
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", sesion.Token);
            var usuariosResp = await client.GetAsync("/api/auth/usuarios");
            Assert.Equal(HttpStatusCode.OK, usuariosResp.StatusCode);

            // Verificar en BD que el hash heredado SHA-256 se migró automáticamente a PBKDF2
            await using (var ctxDespues = factory.CrearContextoVerificacion())
            {
                var adminDespues = await ctxDespues.Usuarios.AsNoTracking()
                    .SingleAsync(u => u.Id == factory.Seed.AdminUsuarioId);

                Assert.NotEqual(HotelApiFactory.LegacyAdminPasswordHash, adminDespues.PasswordHash);
                Assert.StartsWith("PBKDF2$100000$", adminDespues.PasswordHash, StringComparison.Ordinal);
                Assert.True(SeguridadHelper.VerifyPassword(
                    HotelApiFactory.AdminPassword,
                    adminDespues.PasswordHash,
                    out bool needsRehash));
                Assert.False(needsRehash);
            }

            // Verificar que el siguiente login funciona usando el nuevo hash PBKDF2
            using var otroCliente = CrearClienteAnonimo(factory);
            var segundaSesion = await LoginAsync(otroCliente, HotelApiFactory.AdminUsername, HotelApiFactory.AdminPassword);
            Assert.False(string.IsNullOrWhiteSpace(segundaSesion.Token));
        }

        [Fact]
        public async Task DesactivarUsuarioConJwtActivo_RechazaSiguientePeticionInmediatamenteCon401()
        {
            await using var factory = new HotelApiFactory();
            var (recepClient, _) = await CrearClienteAutenticadoAsync(
                factory,
                HotelApiFactory.RecepcionUsername,
                HotelApiFactory.RecepcionPassword);
            var (adminClient, _) = await CrearClienteAutenticadoAsync(
                factory,
                HotelApiFactory.AdminUsername,
                HotelApiFactory.AdminPassword);
            using var _1 = recepClient;
            using var _2 = adminClient;

            // Antes de desactivar, el JWT de recepción funciona con normalidad
            var antesResp = await recepClient.GetAsync("/api/clientes");
            Assert.Equal(HttpStatusCode.OK, antesResp.StatusCode);

            // Admin desactiva al recepcionista
            var desactivarResp = await adminClient.PatchAsync(
                $"/api/auth/usuarios/{factory.Seed.RecepcionUsuarioId}/estado?activo=false",
                content: null);
            Assert.Equal(HttpStatusCode.OK, desactivarResp.StatusCode);
            var desactivarResult = await LeerResultAsync<ETUsuario>(desactivarResp);
            Assert.True(desactivarResult.Success);
            Assert.False(desactivarResult.Data!.Activo);

            // La siguiente petición con el MISMO JWT aún vigente debe rechazarse inmediatamente con 401
            var despuesResp = await recepClient.GetAsync("/api/clientes");
            await AssertErrorResultCamelCaseAsync(despuesResp, HttpStatusCode.Unauthorized, "inactiva");

            // Incluso en otra ruta autenticada general
            var habResp = await recepClient.GetAsync("/api/habitaciones");
            await AssertErrorResultCamelCaseAsync(habResp, HttpStatusCode.Unauthorized, "inactiva");

            // Un intento de login nuevo mientras está inactivo retorna 403
            using var anon = CrearClienteAnonimo(factory);
            var reLoginResp = await anon.PostAsJsonAsync("/api/auth/login", new LoginRequestDTO
            {
                Username = HotelApiFactory.RecepcionUsername,
                Password = HotelApiFactory.RecepcionPassword
            });
            await AssertErrorResultCamelCaseAsync(reLoginResp, HttpStatusCode.Forbidden, "desactivado");
        }

        [Fact]
        public async Task AdminNoPuedeDesactivarseASiMismo_NiDesactivarUltimoAdmin_Retorna409()
        {
            await using var factory = new HotelApiFactory();
            var (adminClient, _) = await CrearClienteAutenticadoAsync(
                factory,
                HotelApiFactory.AdminUsername,
                HotelApiFactory.AdminPassword);
            using var _ = adminClient;

            // 1. El administrador no puede desactivarse a sí mismo (aún siendo el único admin)
            var selfResp1 = await adminClient.PatchAsync(
                $"/api/auth/usuarios/{factory.Seed.AdminUsuarioId}/estado?activo=false",
                content: null);
            await AssertErrorResultCamelCaseAsync(selfResp1, HttpStatusCode.Conflict, "propia cuenta");

            // 2. Crear un segundo administrador y comprobar que aún con 2 admins, el admin no puede autodesactivarse
            var crearAdmin2Resp = await adminClient.PostAsJsonAsync("/api/auth/usuarios", new CrearUsuarioRequestDTO
            {
                Username = "admin.respaldo",
                Password = "Password2026!",
                NombreCompleto = "Administrador Respaldo",
                Rol = RolUsuarioConst.Administrador
            });
            Assert.Equal(HttpStatusCode.Created, crearAdmin2Resp.StatusCode);
            var admin2 = (await LeerResultAsync<ETUsuario>(crearAdmin2Resp)).Data!;

            var selfResp2 = await adminClient.PatchAsync(
                $"/api/auth/usuarios/{factory.Seed.AdminUsuarioId}/estado?activo=false",
                content: null);
            await AssertErrorResultCamelCaseAsync(selfResp2, HttpStatusCode.Conflict, "propia cuenta");

            // 3. Sí puede desactivar al segundo administrador mientras quede al menos otro activo
            var desactivarAdmin2Resp = await adminClient.PatchAsync(
                $"/api/auth/usuarios/{admin2.Id}/estado?activo=false",
                content: null);
            Assert.Equal(HttpStatusCode.OK, desactivarAdmin2Resp.StatusCode);

            // 4. Quedando solo el administrador original activo, la guarda de último administrador bloquea su desactivación con 409
            using (var scope = factory.Services.CreateScope())
            {
                var authLn = scope.ServiceProvider.GetRequiredService<IAuthLN>();
                var ultimoAdminRes = await authLn.CambiarEstadoAsync(
                    factory.Seed.AdminUsuarioId,
                    activo: false,
                    actorUsuarioId: null);

                Assert.False(ultimoAdminRes.Success);
                Assert.Equal(409, ultimoAdminRes.StatusCode);
                Assert.Contains("último administrador", ultimoAdminRes.Error, StringComparison.OrdinalIgnoreCase);
            }

            await using var ctx = factory.CrearContextoVerificacion();
            var adminDb = await ctx.Usuarios.AsNoTracking().SingleAsync(u => u.Id == factory.Seed.AdminUsuarioId);
            Assert.True(adminDb.Activo);
        }

        [Fact]
        public async Task CrearUsuarioClienteSinClienteId_Retorna400()
        {
            await using var factory = new HotelApiFactory();
            var (adminClient, _) = await CrearClienteAutenticadoAsync(
                factory,
                HotelApiFactory.AdminUsername,
                HotelApiFactory.AdminPassword);
            using var _ = adminClient;

            var sinClienteResp = await adminClient.PostAsJsonAsync("/api/auth/usuarios", new CrearUsuarioRequestDTO
            {
                Username = "huesped.huerfano",
                Password = "Password2026!",
                NombreCompleto = "Huésped Sin Perfil",
                Rol = RolUsuarioConst.Cliente,
                ClienteId = null
            });
            await AssertErrorResultCamelCaseAsync(sinClienteResp, HttpStatusCode.BadRequest, "ClienteId");

            var clienteCeroResp = await adminClient.PostAsJsonAsync("/api/auth/usuarios", new CrearUsuarioRequestDTO
            {
                Username = "huesped.cero",
                Password = "Password2026!",
                NombreCompleto = "Huésped Cero",
                Rol = RolUsuarioConst.Cliente,
                ClienteId = 0
            });
            await AssertErrorResultCamelCaseAsync(clienteCeroResp, HttpStatusCode.BadRequest, "ClienteId");

            await using var ctx = factory.CrearContextoVerificacion();
            Assert.False(await ctx.Usuarios.AnyAsync(u =>
                u.Username == "huesped.huerfano" || u.Username == "huesped.cero"));
        }

        [Fact]
        public async Task Cliente_NoPuedeLlamarPutClientes_NiCrearUsuarios_NiGestionarCatalogos_Retorna403()
        {
            await using var factory = new HotelApiFactory();
            var (cliClient, _) = await CrearClienteAutenticadoAsync(
                factory,
                HotelApiFactory.Cliente1Username,
                HotelApiFactory.Cliente1Password);
            var (recepClient, _) = await CrearClienteAutenticadoAsync(
                factory,
                HotelApiFactory.RecepcionUsername,
                HotelApiFactory.RecepcionPassword);
            using var _1 = cliClient;
            using var _2 = recepClient;

            // Cliente recibe 403 en todos los endpoints exclusivos de Staff y Administrador
            await VerificarMatrizProhibidosAsync(
                CrearMatrizSoloStaff(cliClient, factory.Seed)
                    .Concat(CrearMatrizSoloAdmin(cliClient, factory.Seed, "Cliente")));

            // Contraste positivo: cliente sí puede leer catálogos públicos para usuarios autenticados y su propio perfil
            Assert.Equal(HttpStatusCode.OK, (await cliClient.GetAsync("/api/tiposhabitacion")).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await cliClient.GetAsync("/api/habitaciones")).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await cliClient.GetAsync("/api/restaurante/platillos")).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await cliClient.GetAsync($"/api/clientes/{factory.Seed.Cliente1Id}")).StatusCode);

            // Recepcionista también recibe 403 en todos los endpoints exclusivos de Administrador
            await VerificarMatrizProhibidosAsync(
                CrearMatrizSoloAdmin(recepClient, factory.Seed, "Recepcionista"));
        }

        [Fact]
        public async Task Cliente_NoPuedeConsultarPagarNiPedirSobreReservaDeOtroHuesped_Retorna403()
        {
            await using var factory = new HotelApiFactory();
            var (cli1Client, _) = await CrearClienteAutenticadoAsync(
                factory,
                HotelApiFactory.Cliente1Username,
                HotelApiFactory.Cliente1Password);
            var (cli2Client, _) = await CrearClienteAutenticadoAsync(
                factory,
                HotelApiFactory.Cliente2Username,
                HotelApiFactory.Cliente2Password);
            using var _1 = cli1Client;
            using var _2 = cli2Client;

            var seed = factory.Seed;
            DateOnly hoy = factory.Reloj.HoyHotel;

            await VerificarMatrizProhibidosAsync(
            [
                // Cliente1 intentando acceder a perfil, historial, reservación, pagos y pedidos de Cliente2
                new("IDOR Cliente1 -> GET /api/clientes/{Cliente2}", () => cli1Client.GetAsync($"/api/clientes/{seed.Cliente2Id}")),
                new("IDOR Cliente1 -> GET /api/clientes/{Cliente2}/historial", () => cli1Client.GetAsync($"/api/clientes/{seed.Cliente2Id}/historial")),
                new("IDOR Cliente1 -> GET /api/reservaciones/{ReservaCliente2}", () => cli1Client.GetAsync($"/api/reservaciones/{seed.ReservaCliente2ConfirmadaId}")),
                new("IDOR Cliente1 -> GET /api/reservaciones/codigo/{CodigoCliente2}", () => cli1Client.GetAsync($"/api/reservaciones/codigo/{seed.ReservaCliente2ConfirmadaCodigo}")),
                new("IDOR Cliente1 -> GET /api/reservaciones/{ReservaCliente2}/estado-cuenta", () => cli1Client.GetAsync($"/api/reservaciones/{seed.ReservaCliente2ConfirmadaId}/estado-cuenta")),
                new("IDOR Cliente1 -> PUT /api/reservaciones/{ReservaCliente2}", () => cli1Client.PutAsJsonAsync(
                    $"/api/reservaciones/{seed.ReservaCliente2ConfirmadaId}",
                    new ModificarReservacionRequestDTO
                    {
                        HabitacionId = seed.Hab201Id,
                        FechaInicio = hoy,
                        FechaFin = hoy.AddDays(4),
                        CantidadHuespedes = 2
                    })),
                new("IDOR Cliente1 -> POST /api/reservaciones/{ReservaCliente2}/cancelar", () =>
                    cli1Client.PostAsync($"/api/reservaciones/{seed.ReservaCliente2ConfirmadaId}/cancelar?motivo=Intento", null)),
                new("IDOR Cliente1 -> POST /api/reservaciones/cotizar para Cliente2", () => cli1Client.PostAsJsonAsync(
                    "/api/reservaciones/cotizar",
                    new CotizacionRequestDTO
                    {
                        HabitacionId = seed.Hab301Id,
                        ClienteId = seed.Cliente2Id,
                        FechaInicio = hoy.AddDays(10),
                        FechaFin = hoy.AddDays(12),
                        CantidadHuespedes = 1
                    })),
                new("IDOR Cliente1 -> POST /api/reservaciones para Cliente2", () => cli1Client.PostAsJsonAsync(
                    "/api/reservaciones",
                    new CrearReservacionRequestDTO
                    {
                        ClienteId = seed.Cliente2Id,
                        HabitacionId = seed.Hab301Id,
                        FechaInicio = hoy.AddDays(10),
                        FechaFin = hoy.AddDays(12),
                        CantidadHuespedes = 1
                    })),
                new("IDOR Cliente1 -> GET /api/pagos/reservacion/{ReservaCliente2}", () => cli1Client.GetAsync($"/api/pagos/reservacion/{seed.ReservaCliente2ConfirmadaId}")),
                new("IDOR Cliente1 -> GET /api/pagos/{PagoCliente2}/comprobante", () => cli1Client.GetAsync($"/api/pagos/{seed.PagoReserva2Id}/comprobante")),
                new("IDOR Cliente1 -> POST /api/pagos con Tarjeta sobre ReservaCliente2", () => cli1Client.PostAsJsonAsync(
                    "/api/pagos",
                    new ETPago
                    {
                        ReservacionId = seed.ReservaCliente2ConfirmadaId,
                        Monto = 50.00m,
                        MetodoPago = MetodoPagoConst.TarjetaCredito,
                        ReferenciaTransaccion = "VISA-AJENO-01"
                    }),
                    "otro huésped"),
                new("IDOR Cliente1 -> GET /api/restaurante/pedidos?reservacionId={ReservaCliente2}", () =>
                    cli1Client.GetAsync($"/api/restaurante/pedidos?reservacionId={seed.ReservaCliente2ConfirmadaId}")),

                // Cliente2 intentando pedir, leer, modificar o cancelar sobre la estadía EnCurso y pedido de Cliente1
                new("IDOR Cliente2 -> POST /api/restaurante/pedidos sobre ReservaCliente1", () => cli2Client.PostAsJsonAsync(
                    "/api/restaurante/pedidos",
                    new CrearPedidoRestauranteRequestDTO
                    {
                        ReservacionId = seed.ReservaCliente1EnCursoId,
                        FechaHoraDeseada = factory.Reloj.LocalNow.AddHours(1),
                        EsRoomService = true,
                        Items = [new CrearPedidoItemDTO { PlatilloId = seed.PlatilloCevicheId, Cantidad = 1 }]
                    }),
                    "otro huésped"),
                new("IDOR Cliente2 -> GET /api/restaurante/pedidos/{PedidoCliente1}", () => cli2Client.GetAsync($"/api/restaurante/pedidos/{seed.PedidoReserva1Id}")),
                new("IDOR Cliente2 -> PUT /api/restaurante/pedidos/{PedidoCliente1}", () => cli2Client.PutAsJsonAsync(
                    $"/api/restaurante/pedidos/{seed.PedidoReserva1Id}",
                    new ModificarPedidoRestauranteRequestDTO
                    {
                        FechaHoraDeseada = factory.Reloj.LocalNow.AddHours(2),
                        EsRoomService = true,
                        Items = [new CrearPedidoItemDTO { PlatilloId = seed.PlatilloSalmonId, Cantidad = 1 }]
                    })),
                new("IDOR Cliente2 -> POST /api/restaurante/pedidos/{PedidoCliente1}/cancelar", () =>
                    cli2Client.PostAsync($"/api/restaurante/pedidos/{seed.PedidoReserva1Id}/cancelar", null))
            ]);

            // Aunque Cliente2 pase ?clienteId=Cliente1Id en listados, el API fuerza su propio clienteId sin filtrar datos ajenos
            var buscarResp = await cli2Client.GetAsync($"/api/reservaciones?clienteId={seed.Cliente1Id}");
            Assert.Equal(HttpStatusCode.OK, buscarResp.StatusCode);
            var buscarResult = await LeerResultAsync<List<ETReservacion>>(buscarResp);
            Assert.True(buscarResult.Success);
            Assert.NotEmpty(buscarResult.Data!);
            Assert.All(buscarResult.Data!, r => Assert.Equal(seed.Cliente2Id, r.ClienteId));

            var pedidosOtroCliResp = await cli2Client.GetAsync($"/api/restaurante/pedidos?clienteId={seed.Cliente1Id}");
            Assert.Equal(HttpStatusCode.OK, pedidosOtroCliResp.StatusCode);
            var pedidosOtroCliRes = await LeerResultAsync<List<ETPedidoRestaurante>>(pedidosOtroCliResp);
            Assert.True(pedidosOtroCliRes.Success);
            Assert.Empty(pedidosOtroCliRes.Data!);

            // Contraste positivo: Cliente1 sí accede a su propia reserva y comprobante
            Assert.Equal(HttpStatusCode.OK, (await cli1Client.GetAsync($"/api/reservaciones/{seed.ReservaCliente1EnCursoId}")).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await cli1Client.GetAsync($"/api/pagos/{seed.PagoReserva1Id}/comprobante")).StatusCode);
        }

        [Fact]
        public async Task Cliente_NoPuedePagarEnEfectivo_Retorna403()
        {
            await using var factory = new HotelApiFactory();
            var (cli1Client, _) = await CrearClienteAutenticadoAsync(
                factory,
                HotelApiFactory.Cliente1Username,
                HotelApiFactory.Cliente1Password);
            var (recepClient, _) = await CrearClienteAutenticadoAsync(
                factory,
                HotelApiFactory.RecepcionUsername,
                HotelApiFactory.RecepcionPassword);
            using var _1 = cli1Client;
            using var _2 = recepClient;

            var seed = factory.Seed;
            DateOnly hoy = factory.Reloj.HoyHotel;

            // 1. POST /api/pagos con Efectivo sobre reserva PROPIA del cliente -> 403
            var pagoEfectivoResp = await cli1Client.PostAsJsonAsync("/api/pagos", new ETPago
            {
                ReservacionId = seed.ReservaCliente1PendienteId,
                Monto = 100.00m,
                MetodoPago = MetodoPagoConst.Efectivo,
                TipoComprobante = TipoComprobanteConst.Recibo
            });
            await AssertErrorResultCamelCaseAsync(pagoEfectivoResp, HttpStatusCode.Forbidden, "efectivo");

            // 2. POST /api/reservaciones con anticipo en Efectivo por cliente -> 403
            var reservaEfectivoResp = await cli1Client.PostAsJsonAsync("/api/reservaciones", new CrearReservacionRequestDTO
            {
                ClienteId = seed.Cliente1Id,
                HabitacionId = seed.Hab301Id,
                FechaInicio = hoy.AddDays(10),
                FechaFin = hoy.AddDays(12),
                CantidadHuespedes = 1,
                ConfirmarConAnticipo = true,
                MetodoPagoAnticipo = MetodoPagoConst.Efectivo,
                MontoAnticipoPagado = 200.00m
            });
            await AssertErrorResultCamelCaseAsync(reservaEfectivoResp, HttpStatusCode.Forbidden, "efectivo");

            // 3. Cliente SÍ puede pagar su propia reserva con TarjetaCredito + referencia -> 201
            var pagoTarjetaResp = await cli1Client.PostAsJsonAsync("/api/pagos", new ETPago
            {
                ReservacionId = seed.ReservaCliente1PendienteId,
                Monto = 50.00m,
                MetodoPago = MetodoPagoConst.TarjetaCredito,
                ReferenciaTransaccion = "VISA-ONLINE-001",
                TipoComprobante = TipoComprobanteConst.Recibo
            });
            Assert.Equal(HttpStatusCode.Created, pagoTarjetaResp.StatusCode);

            // 4. Recepcionista (staff) SÍ puede registrar pago en Efectivo -> 201
            var pagoEfectivoRecepResp = await recepClient.PostAsJsonAsync("/api/pagos", new ETPago
            {
                ReservacionId = seed.ReservaCliente1PendienteId,
                Monto = 50.00m,
                MetodoPago = MetodoPagoConst.Efectivo,
                TipoComprobante = TipoComprobanteConst.Recibo
            });
            Assert.Equal(HttpStatusCode.Created, pagoEfectivoRecepResp.StatusCode);
        }

        [Fact]
        public async Task Cliente_MatrizOcupacionAnonimizaNombresYCodigosDeTerceros()
        {
            await using var factory = new HotelApiFactory();
            var (recepClient, _) = await CrearClienteAutenticadoAsync(
                factory,
                HotelApiFactory.RecepcionUsername,
                HotelApiFactory.RecepcionPassword);
            var (cli1Client, _) = await CrearClienteAutenticadoAsync(
                factory,
                HotelApiFactory.Cliente1Username,
                HotelApiFactory.Cliente1Password);
            using var _1 = recepClient;
            using var _2 = cli1Client;

            DateOnly hoy = factory.Reloj.HoyHotel;
            string url = $"/api/reservaciones/matriz-ocupacion?fechaInicio={hoy:yyyy-MM-dd}&fechaFin={hoy.AddDays(2):yyyy-MM-dd}";

            // Staff recibe códigos y nombres de huéspedes completos
            var staffResp = await recepClient.GetAsync(url);
            Assert.Equal(HttpStatusCode.OK, staffResp.StatusCode);
            var staffMatriz = (await LeerResultAsync<List<MatrizOcupacionHabitacionDTO>>(staffResp)).Data!;

            var staffHab101Dia0 = staffMatriz.Single(h => h.Numero == "101").Dias.Single(d => d.Fecha == hoy);
            Assert.Equal(EstadoHabitacion.Ocupada, staffHab101Dia0.Estado);
            Assert.Equal(factory.Seed.ReservaCliente1EnCursoCodigo, staffHab101Dia0.CodigoReservacion);
            Assert.Equal("Carlos Solís", staffHab101Dia0.HuespedNombre);

            var staffHab201Dia0 = staffMatriz.Single(h => h.Numero == "201").Dias.Single(d => d.Fecha == hoy);
            Assert.Equal(EstadoHabitacion.Reservada, staffHab201Dia0.Estado);
            Assert.Equal(factory.Seed.ReservaCliente2ConfirmadaCodigo, staffHab201Dia0.CodigoReservacion);
            Assert.Equal("Valeria Mendoza", staffHab201Dia0.HuespedNombre);

            // Cliente recibe los mismos estados operativos/ocupación, pero con nombres y códigos anonimizados
            var cliResp = await cli1Client.GetAsync(url);
            Assert.Equal(HttpStatusCode.OK, cliResp.StatusCode);
            var cliMatriz = (await LeerResultAsync<List<MatrizOcupacionHabitacionDTO>>(cliResp)).Data!;

            Assert.Equal(staffMatriz.Count, cliMatriz.Count);
            Assert.Equal(EstadoHabitacion.Ocupada, cliMatriz.Single(h => h.Numero == "101").Dias.Single(d => d.Fecha == hoy).Estado);
            Assert.Equal(EstadoHabitacion.Reservada, cliMatriz.Single(h => h.Numero == "201").Dias.Single(d => d.Fecha == hoy).Estado);

            foreach (var hab in cliMatriz)
            {
                foreach (var dia in hab.Dias)
                {
                    Assert.Null(dia.CodigoReservacion);
                    Assert.Null(dia.HuespedNombre);
                }
            }
        }

        [Fact]
        public async Task ModificarReservacion_ConRowVersionObsoletoViaHttp_Retorna409()
        {
            await using var factory = new HotelApiFactory();
            var (recepClient, _) = await CrearClienteAutenticadoAsync(
                factory,
                HotelApiFactory.RecepcionUsername,
                HotelApiFactory.RecepcionPassword);
            using var _ = recepClient;

            int reservaId = factory.Seed.ReservaCliente1PendienteId;

            // Lectura inicial: dos operadores obtienen la misma versión v1
            var getInicialResp = await recepClient.GetAsync($"/api/reservaciones/{reservaId}");
            Assert.Equal(HttpStatusCode.OK, getInicialResp.StatusCode);
            var reservaV1 = (await LeerResultAsync<ETReservacion>(getInicialResp)).Data!;
            Assert.NotNull(reservaV1.RowVersion);
            Assert.NotEmpty(reservaV1.RowVersion);
            byte[] rowVersionV1 = [.. reservaV1.RowVersion!];

            // Operador 1 actualiza primero con rowVersionV1 -> 200 OK y trigger actualiza RowVersion a v2
            var putGanadorResp = await recepClient.PutAsJsonAsync(
                $"/api/reservaciones/{reservaId}",
                new ModificarReservacionRequestDTO
                {
                    HabitacionId = reservaV1.HabitacionId,
                    FechaInicio = reservaV1.FechaInicio,
                    FechaFin = reservaV1.FechaFin,
                    CantidadHuespedes = reservaV1.CantidadHuespedes,
                    Observaciones = "Actualización ganadora HTTP",
                    RowVersion = rowVersionV1
                });
            Assert.Equal(HttpStatusCode.OK, putGanadorResp.StatusCode);
            var reservaV2 = (await LeerResultAsync<ETReservacion>(putGanadorResp)).Data!;
            Assert.NotNull(reservaV2.RowVersion);
            Assert.False(rowVersionV1.SequenceEqual(reservaV2.RowVersion!));
            Assert.Equal("Actualización ganadora HTTP", reservaV2.Observaciones);

            // Operador 2 envía su edición con rowVersionV1 obsoleto -> 409 Conflict
            var putObsoletoResp = await recepClient.PutAsJsonAsync(
                $"/api/reservaciones/{reservaId}",
                new ModificarReservacionRequestDTO
                {
                    HabitacionId = reservaV1.HabitacionId,
                    FechaInicio = reservaV1.FechaInicio,
                    FechaFin = reservaV1.FechaFin.AddDays(1),
                    CantidadHuespedes = reservaV1.CantidadHuespedes,
                    Observaciones = "Actualización obsoleta rechazada",
                    RowVersion = rowVersionV1
                });
            await AssertErrorResultCamelCaseAsync(putObsoletoResp, HttpStatusCode.Conflict);

            // Verificar que los datos de la actualización ganadora no se corrompieron
            var getFinalResp = await recepClient.GetAsync($"/api/reservaciones/{reservaId}");
            Assert.Equal(HttpStatusCode.OK, getFinalResp.StatusCode);
            var reservaFinal = (await LeerResultAsync<ETReservacion>(getFinalResp)).Data!;
            Assert.Equal("Actualización ganadora HTTP", reservaFinal.Observaciones);
            Assert.Equal(reservaV1.FechaFin, reservaFinal.FechaFin);
            Assert.True(reservaV2.RowVersion!.SequenceEqual(reservaFinal.RowVersion!));
        }

        [Fact]
        public async Task ModelStateInvalido_Retorna400EnvueltoEnResultCamelCaseConSuccessFalse()
        {
            await using var factory = new HotelApiFactory();
            using var anonClient = CrearClienteAnonimo(factory);
            var (adminClient, _) = await CrearClienteAutenticadoAsync(
                factory,
                HotelApiFactory.AdminUsername,
                HotelApiFactory.AdminPassword);
            using var _ = adminClient;

            // 1. JSON malformado en endpoint público
            using var jsonMalformado = new StringContent("{ \"username\": ", Encoding.UTF8, "application/json");
            var respJsonMalformado = await anonClient.PostAsync("/api/auth/login", jsonMalformado);
            await AssertErrorResultCamelCaseAsync(respJsonMalformado, HttpStatusCode.BadRequest);

            // 2. Parámetro de query con tipo inválido (DateOnly)
            var respQueryInvalido = await adminClient.GetAsync(
                "/api/reservaciones/matriz-ocupacion?fechaInicio=fecha-invalida&fechaFin=2026-06-17");
            await AssertErrorResultCamelCaseAsync(respQueryInvalido, HttpStatusCode.BadRequest);

            // 3. Body con tipos incompatibles en DTO
            using var tiposInvalidos = new StringContent(
                "{\"clienteId\":\"no-entero\",\"habitacionId\":\"xyz\",\"fechaInicio\":\"2026-99-99\"}",
                Encoding.UTF8,
                "application/json");
            var respBodyInvalido = await adminClient.PostAsync("/api/reservaciones", tiposInvalidos);
            await AssertErrorResultCamelCaseAsync(respBodyInvalido, HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task ContextoOperativo_StaffRecibeAlertasYActividad_ClienteRecibeSoloLoPropio()
        {
            await using var factory = new HotelApiFactory();
            var (adminClient, _) = await CrearClienteAutenticadoAsync(
                factory,
                HotelApiFactory.AdminUsername,
                HotelApiFactory.AdminPassword);
            var (recepClient, _) = await CrearClienteAutenticadoAsync(
                factory,
                HotelApiFactory.RecepcionUsername,
                HotelApiFactory.RecepcionPassword);
            var (cli1Client, _) = await CrearClienteAutenticadoAsync(
                factory,
                HotelApiFactory.Cliente1Username,
                HotelApiFactory.Cliente1Password);
            var (cli2Client, _) = await CrearClienteAutenticadoAsync(
                factory,
                HotelApiFactory.Cliente2Username,
                HotelApiFactory.Cliente2Password);
            using var _1 = adminClient;
            using var _2 = recepClient;
            using var _3 = cli1Client;
            using var _4 = cli2Client;

            var seed = factory.Seed;

            // Generar actividad real en el buffer: catálogo (sin cliente), pago de Cliente1 y pago de Cliente2 (hecho por staff)
            var crearTipoResp = await adminClient.PostAsJsonAsync("/api/tiposhabitacion", new ETTipoHabitacion
            {
                Nombre = "Junior Suite",
                Descripcion = "Catálogo nuevo",
                CapacidadAdultos = 2,
                CapacidadNinos = 1,
                PrecioBasePorNoche = 190.00m
            });
            Assert.Equal(HttpStatusCode.Created, crearTipoResp.StatusCode);

            // Pago parcial (< 174) mantiene la reserva en PendientePago para que la alerta siga activa
            var pagoCli1Resp = await cli1Client.PostAsJsonAsync("/api/pagos", new ETPago
            {
                ReservacionId = seed.ReservaCliente1PendienteId,
                Monto = 50.00m,
                MetodoPago = MetodoPagoConst.TarjetaCredito,
                ReferenciaTransaccion = "VISA-CTX-1"
            });
            Assert.Equal(HttpStatusCode.Created, pagoCli1Resp.StatusCode);

            var pagoCli2Resp = await recepClient.PostAsJsonAsync("/api/pagos", new ETPago
            {
                ReservacionId = seed.ReservaCliente2ConfirmadaId,
                Monto = 50.00m,
                MetodoPago = MetodoPagoConst.Efectivo
            });
            Assert.Equal(HttpStatusCode.Created, pagoCli2Resp.StatusCode);

            // 1. Contexto de Staff (Recepcionista): KPIs + alertas accionables + actividad de todos los módulos/clientes
            var staffResp = await recepClient.GetAsync("/api/reportes/contexto-operativo");
            Assert.Equal(HttpStatusCode.OK, staffResp.StatusCode);
            var staffCtx = (await LeerResultAsync<ContextoOperativoDTO>(staffResp)).Data!;

            Assert.Equal(RolUsuarioConst.Recepcionista, staffCtx.Rol);
            Assert.Null(staffCtx.ClienteId);
            Assert.NotNull(staffCtx.Kpis);
            Assert.Equal(1, staffCtx.Kpis!.HabitacionesOcupadas);
            Assert.Equal(1, staffCtx.Kpis.HabitacionesReservadas);
            Assert.Equal(1, staffCtx.Kpis.HabitacionesEnLimpieza);
            Assert.Equal(1, staffCtx.Kpis.LlegadasPendientesHoy);
            Assert.Equal(1, staffCtx.Kpis.PedidosActivosCocina);

            var codigosAlertas = staffCtx.Alertas.Select(a => a.Codigo).ToHashSet(StringComparer.Ordinal);
            Assert.Contains("habitacionesEnLimpieza", codigosAlertas);
            Assert.Contains("llegadasPendientesHoy", codigosAlertas);
            Assert.Contains("pedidosActivosCocina", codigosAlertas);
            Assert.Contains("reservasPendientesPago", codigosAlertas);

            Assert.Contains(staffCtx.EventosRecientes, e => e.Modulo == "TiposHabitacion" && e.ClienteId == null);
            Assert.Contains(staffCtx.EventosRecientes, e => e.Modulo == "Pagos" && e.ClienteId == seed.Cliente1Id);
            Assert.Contains(staffCtx.EventosRecientes, e => e.Modulo == "Pagos" && e.ClienteId == seed.Cliente2Id);

            // 2. Contexto de Cliente1: sin KPIs ni alertas internas, solo reservas/pedidos/eventos propios
            var cli1Resp = await cli1Client.GetAsync("/api/reportes/contexto-operativo");
            Assert.Equal(HttpStatusCode.OK, cli1Resp.StatusCode);
            var cli1Ctx = (await LeerResultAsync<ContextoOperativoDTO>(cli1Resp)).Data!;

            Assert.Equal(RolUsuarioConst.Cliente, cli1Ctx.Rol);
            Assert.Equal(seed.Cliente1Id, cli1Ctx.ClienteId);
            Assert.Null(cli1Ctx.Kpis);
            Assert.Empty(cli1Ctx.Alertas);
            Assert.Equal(2, cli1Ctx.ReservacionesCliente.Count);
            Assert.All(cli1Ctx.ReservacionesCliente, r => Assert.Equal(seed.Cliente1Id, r.ClienteId));
            Assert.Single(cli1Ctx.PedidosActivosCliente);
            Assert.Equal(seed.PedidoReserva1Id, cli1Ctx.PedidosActivosCliente[0].Id);
            Assert.True(cli1Ctx.SaldoPendienteCliente > 0m);
            Assert.NotEmpty(cli1Ctx.EventosRecientes);
            Assert.All(cli1Ctx.EventosRecientes, e => Assert.Equal(seed.Cliente1Id, e.ClienteId));

            // 3. Contexto de Cliente2: solo sus propios datos y sin filtrar identidad del staff en eventos
            var cli2Resp = await cli2Client.GetAsync("/api/reportes/contexto-operativo");
            Assert.Equal(HttpStatusCode.OK, cli2Resp.StatusCode);
            var cli2Ctx = (await LeerResultAsync<ContextoOperativoDTO>(cli2Resp)).Data!;

            Assert.Equal(seed.Cliente2Id, cli2Ctx.ClienteId);
            Assert.Null(cli2Ctx.Kpis);
            Assert.Empty(cli2Ctx.Alertas);
            var unicaReservaCli2 = Assert.Single(cli2Ctx.ReservacionesCliente);
            Assert.Equal(seed.ReservaCliente2ConfirmadaCodigo, unicaReservaCli2.Codigo);
            Assert.Empty(cli2Ctx.PedidosActivosCliente);
            var unicoEventoCli2 = Assert.Single(cli2Ctx.EventosRecientes);
            Assert.Equal(seed.Cliente2Id, unicoEventoCli2.ClienteId);
            Assert.Null(unicoEventoCli2.Usuario);
            Assert.Null(unicoEventoCli2.Rol);
        }

        [Fact]
        public async Task ReporteOcupacionPeriodo_YComprobantePago_Retornan200ConDesgloseEsperado()
        {
            await using var factory = new HotelApiFactory();
            var (adminClient, _) = await CrearClienteAutenticadoAsync(
                factory,
                HotelApiFactory.AdminUsername,
                HotelApiFactory.AdminPassword);
            var (cli1Client, _) = await CrearClienteAutenticadoAsync(
                factory,
                HotelApiFactory.Cliente1Username,
                HotelApiFactory.Cliente1Password);
            using var _1 = adminClient;
            using var _2 = cli1Client;

            DateOnly hoy = factory.Reloj.HoyHotel; // 2026-06-15
            DateOnly fin = hoy.AddDays(2);         // 2026-06-17 (3 días)

            // 1. GET /api/reportes/ocupacion-periodo
            var reporteResp = await adminClient.GetAsync(
                $"/api/reportes/ocupacion-periodo?fechaInicio={hoy:yyyy-MM-dd}&fechaFin={fin:yyyy-MM-dd}");
            Assert.Equal(HttpStatusCode.OK, reporteResp.StatusCode);
            var reporteRes = await LeerResultAsync<ReporteOcupacionPeriodoDTO>(reporteResp);
            Assert.True(reporteRes.Success, reporteRes.Error);
            var rpt = reporteRes.Data!;

            Assert.Equal(hoy, rpt.FechaInicio);
            Assert.Equal(fin, rpt.FechaFin);
            Assert.Equal(3, rpt.DiasPeriodo);
            Assert.Equal(5, rpt.TotalHabitaciones);
            Assert.Equal(5, rpt.HabitacionesActivas);
            Assert.Equal(1, rpt.HabitacionesFueraDeServicio);
            Assert.Equal(4, rpt.HabitacionesOperativas);

            // Hab101 (EnCurso 14..17): 2 Ocupadas + 1 Libre
            // Hab201 (Confirmada 15..18): 3 Reservadas
            // Hab301 (Disponible, PendientePago 20..22): 3 Libres
            // Hab302 (EnLimpieza): 3 Libres
            // Hab303 (EnMantenimiento): 3 FueraDeServicio
            Assert.Equal(2, rpt.NochesOcupadas);
            Assert.Equal(3, rpt.NochesReservadas);
            Assert.Equal(7, rpt.NochesLibres);
            Assert.Equal(3, rpt.NochesFueraDeServicio);
            Assert.Equal(12, rpt.NochesDisponiblesTotales);
            Assert.Equal(16.7m, rpt.PorcentajeOcupacionPeriodo);
            Assert.Equal(41.7m, rpt.PorcentajeCompromisoPeriodo);

            Assert.Equal(3, rpt.ResumenPorDia.Count);
            var dia1 = rpt.ResumenPorDia.Single(d => d.Fecha == hoy);
            Assert.Equal(1, dia1.Ocupadas);
            Assert.Equal(1, dia1.Reservadas);
            Assert.Equal(2, dia1.Disponibles);
            Assert.Equal(1, dia1.FueraDeServicio);

            var dia3 = rpt.ResumenPorDia.Single(d => d.Fecha == fin);
            Assert.Equal(0, dia3.Ocupadas);
            Assert.Equal(1, dia3.Reservadas);
            Assert.Equal(3, dia3.Disponibles);
            Assert.Equal(1, dia3.FueraDeServicio);

            Assert.Equal(5, rpt.DetallePorHabitacion.Count);
            var det101 = rpt.DetallePorHabitacion.Single(h => h.Numero == "101");
            Assert.Equal(2, det101.NochesOcupadas);
            Assert.Equal(1, det101.NochesDisponibles);

            // 2. GET /api/pagos/{id}/comprobante (accesible tanto para Staff como para el Cliente dueño)
            foreach (var client in new[] { adminClient, cli1Client })
            {
                var compResp = await client.GetAsync($"/api/pagos/{factory.Seed.PagoReserva1Id}/comprobante");
                Assert.Equal(HttpStatusCode.OK, compResp.StatusCode);
                var compRes = await LeerResultAsync<ComprobantePagoDTO>(compResp);
                Assert.True(compRes.Success, compRes.Error);
                var comp = compRes.Data!;

                Assert.Equal(factory.Seed.PagoReserva1Id, comp.Pago.Id);
                Assert.Equal(150.00m, comp.Pago.Monto);
                Assert.Equal("REC-API-0001", comp.Pago.NumeroComprobante);
                Assert.Equal(factory.Seed.ReservaCliente1EnCursoId, comp.ReservacionId);
                Assert.Equal(factory.Seed.ReservaCliente1EnCursoCodigo, comp.CodigoReservacion);
                Assert.Equal("Carlos Solís", comp.ClienteNombre);
                Assert.Equal("Cedula: 1-1111-1111", comp.ClienteDocumento);
                Assert.Equal("101", comp.HabitacionNumero);
                Assert.Equal(348.00m, comp.CostoHospedaje);
                Assert.Equal(33.00m, comp.TotalRestaurante);
                Assert.Equal(0.00m, comp.AjustesCheckOut);
                Assert.Equal(381.00m, comp.TotalGeneral);
                Assert.Equal(150.00m, comp.TotalPagadoAcumulado);
                Assert.Equal(231.00m, comp.SaldoRestante);

                var consumo = Assert.Single(comp.ConsumosRestaurante);
                Assert.Equal(30.00m, consumo.Subtotal);
                Assert.Equal(3.00m, consumo.RecargoServicio);
                Assert.Equal(33.00m, consumo.Total);
                var detalle = Assert.Single(consumo.Detalles);
                Assert.Equal("Ceviche de Corvina", detalle.PlatilloNombre);
                Assert.Equal(2, detalle.Cantidad);
            }
        }

        [Fact]
        public async Task RegistroHuesped_NormalizaCedula_ValidaEntradas400_YRechazaDuplicados409()
        {
            await using var factory = new HotelApiFactory();
            using var anonClient = CrearClienteAnonimo(factory);

            // Validaciones 400: username inválido, password corto, email inválido
            var badUserResp = await anonClient.PostAsJsonAsync("/api/auth/registro", new RegistroHuespedRequestDTO
            {
                Username = "ab",
                Password = "Password2026!",
                TipoDocumento = "Cédula",
                NumeroDocumento = "2-2222-2222",
                Nombres = "Elena",
                Apellidos = "Rojas",
                Email = "elena.rojas@test.com",
                Telefono = "+506 8888-2222"
            });
            await AssertErrorResultCamelCaseAsync(badUserResp, HttpStatusCode.BadRequest);

            var badUserCharsResp = await anonClient.PostAsJsonAsync("/api/auth/registro", new RegistroHuespedRequestDTO
            {
                Username = "elena rojas",
                Password = "Password2026!",
                TipoDocumento = "Cédula",
                NumeroDocumento = "2-2222-2222",
                Nombres = "Elena",
                Apellidos = "Rojas",
                Email = "elena.rojas@test.com",
                Telefono = "+506 8888-2222"
            });
            await AssertErrorResultCamelCaseAsync(badUserCharsResp, HttpStatusCode.BadRequest);

            var badPassResp = await anonClient.PostAsJsonAsync("/api/auth/registro", new RegistroHuespedRequestDTO
            {
                Username = "elena.rojas",
                Password = "123",
                TipoDocumento = "Cédula",
                NumeroDocumento = "2-2222-2222",
                Nombres = "Elena",
                Apellidos = "Rojas",
                Email = "elena.rojas@test.com",
                Telefono = "+506 8888-2222"
            });
            await AssertErrorResultCamelCaseAsync(badPassResp, HttpStatusCode.BadRequest);

            var badEmailResp = await anonClient.PostAsJsonAsync("/api/auth/registro", new RegistroHuespedRequestDTO
            {
                Username = "elena.rojas",
                Password = "Password2026!",
                TipoDocumento = "Cédula",
                NumeroDocumento = "2-2222-2222",
                Nombres = "Elena",
                Apellidos = "Rojas",
                Email = "correo-invalido",
                Telefono = "+506 8888-2222"
            });
            await AssertErrorResultCamelCaseAsync(badEmailResp, HttpStatusCode.BadRequest);

            // Registro exitoso con normalización de "Cédula" -> "Cedula", email en minúsculas y nacionalidad por defecto
            var okResp = await anonClient.PostAsJsonAsync("/api/auth/registro", new RegistroHuespedRequestDTO
            {
                Username = "Elena.Rojas",
                Password = "Password2026!",
                TipoDocumento = "Cédula",
                NumeroDocumento = "2-2222-2222",
                Nombres = "Elena",
                Apellidos = "Rojas",
                Nacionalidad = "   ",
                Email = "Elena.Rojas@Test.COM",
                Telefono = "+506 8888-2222"
            });
            Assert.Equal(HttpStatusCode.Created, okResp.StatusCode);
            var okRes = await LeerResultAsync<LoginResponseDTO>(okResp);
            Assert.True(okRes.Success, okRes.Error);
            var sesion = okRes.Data!;
            Assert.Equal("elena.rojas", sesion.Username);
            Assert.Equal(RolUsuarioConst.Cliente, sesion.Rol);
            Assert.True(sesion.ClienteId > 0);
            Assert.False(string.IsNullOrWhiteSpace(sesion.Token));

            await using (var ctx = factory.CrearContextoVerificacion())
            {
                var cliDb = await ctx.Clientes.AsNoTracking().SingleAsync(c => c.Id == sesion.ClienteId!.Value);
                Assert.Equal(TipoDocumentoConst.Cedula, cliDb.TipoDocumento);
                Assert.Equal("elena.rojas@test.com", cliDb.Email);
                Assert.Equal("Costarricense", cliDb.Nacionalidad);
            }

            // El JWT devuelto por /registro debe funcionar de inmediato sobre su propio perfil
            using var nuevoClienteHttp = CrearClienteAnonimo(factory);
            nuevoClienteHttp.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", sesion.Token);
            Assert.Equal(HttpStatusCode.OK, (await nuevoClienteHttp.GetAsync($"/api/clientes/{sesion.ClienteId}")).StatusCode);

            // Duplicados -> 409 (username, documento y email)
            var dupUserResp = await anonClient.PostAsJsonAsync("/api/auth/registro", new RegistroHuespedRequestDTO
            {
                Username = "elena.rojas",
                Password = "Password2026!",
                TipoDocumento = "Cedula",
                NumeroDocumento = "3-3333-3333",
                Nombres = "Otra",
                Apellidos = "Persona",
                Email = "otra@test.com",
                Telefono = "+506 8888-3333"
            });
            await AssertErrorResultCamelCaseAsync(dupUserResp, HttpStatusCode.Conflict);

            var dupDocResp = await anonClient.PostAsJsonAsync("/api/auth/registro", new RegistroHuespedRequestDTO
            {
                Username = "persona.nueva",
                Password = "Password2026!",
                TipoDocumento = "cedula",
                NumeroDocumento = "2-2222-2222",
                Nombres = "Otra",
                Apellidos = "Persona",
                Email = "otra2@test.com",
                Telefono = "+506 8888-4444"
            });
            await AssertErrorResultCamelCaseAsync(dupDocResp, HttpStatusCode.Conflict);

            var dupEmailResp = await anonClient.PostAsJsonAsync("/api/auth/registro", new RegistroHuespedRequestDTO
            {
                Username = "persona.nueva2",
                Password = "Password2026!",
                TipoDocumento = "Cedula",
                NumeroDocumento = "4-4444-4444",
                Nombres = "Otra",
                Apellidos = "Persona",
                Email = "ELENA.ROJAS@TEST.COM",
                Telefono = "+506 8888-5555"
            });
            await AssertErrorResultCamelCaseAsync(dupEmailResp, HttpStatusCode.Conflict);
        }

        [Fact]
        public async Task GestionUsuarios_CoerceClienteIdStaff_ValidaClienteInexistente404_YBloqueaVinculoDuplicado409()
        {
            await using var factory = new HotelApiFactory();
            var (adminClient, _) = await CrearClienteAutenticadoAsync(
                factory,
                HotelApiFactory.AdminUsername,
                HotelApiFactory.AdminPassword);
            using var _ = adminClient;

            var seed = factory.Seed;

            // 1. Usuario staff enviado con ClienteId se fuerza a ClienteId = null
            var staffResp = await adminClient.PostAsJsonAsync("/api/auth/usuarios", new CrearUsuarioRequestDTO
            {
                Username = "recep.noche",
                Password = "Password2026!",
                NombreCompleto = "Recepción Nocturna",
                Rol = RolUsuarioConst.Recepcionista,
                ClienteId = seed.Cliente1Id
            });
            Assert.Equal(HttpStatusCode.Created, staffResp.StatusCode);
            var staffUser = (await LeerResultAsync<ETUsuario>(staffResp)).Data!;
            Assert.Equal(RolUsuarioConst.Recepcionista, staffUser.Rol);
            Assert.Null(staffUser.ClienteId);

            // 2. Usuario Cliente con ClienteId inexistente -> 404
            var notFoundResp = await adminClient.PostAsJsonAsync("/api/auth/usuarios", new CrearUsuarioRequestDTO
            {
                Username = "cliente.inexistente",
                Password = "Password2026!",
                NombreCompleto = "Inexistente",
                Rol = RolUsuarioConst.Cliente,
                ClienteId = 99999
            });
            await AssertErrorResultCamelCaseAsync(notFoundResp, HttpStatusCode.NotFound);

            // 3. Usuario Cliente con ClienteId ya vinculado a cuenta activa -> 409
            var dupLinkResp = await adminClient.PostAsJsonAsync("/api/auth/usuarios", new CrearUsuarioRequestDTO
            {
                Username = "cliente1.duplicado",
                Password = "Password2026!",
                NombreCompleto = "Carlos Duplicado",
                Rol = RolUsuarioConst.Cliente,
                ClienteId = seed.Cliente1Id
            });
            await AssertErrorResultCamelCaseAsync(dupLinkResp, HttpStatusCode.Conflict, "vinculado");

            // 4. Reactivar un usuario Cliente inactivo cuando su ClienteId ya fue reasignado a otro usuario activo -> 409
            var cli3AResp = await adminClient.PostAsJsonAsync("/api/auth/usuarios", new CrearUsuarioRequestDTO
            {
                Username = "diego.cuenta1",
                Password = "Password2026!",
                NombreCompleto = "Diego Cuenta 1",
                Rol = RolUsuarioConst.Cliente,
                ClienteId = seed.Cliente3SinUsuarioId
            });
            Assert.Equal(HttpStatusCode.Created, cli3AResp.StatusCode);
            var cli3A = (await LeerResultAsync<ETUsuario>(cli3AResp)).Data!;

            var desactivarAResp = await adminClient.PatchAsync($"/api/auth/usuarios/{cli3A.Id}/estado?activo=false", null);
            Assert.Equal(HttpStatusCode.OK, desactivarAResp.StatusCode);

            var cli3BResp = await adminClient.PostAsJsonAsync("/api/auth/usuarios", new CrearUsuarioRequestDTO
            {
                Username = "diego.cuenta2",
                Password = "Password2026!",
                NombreCompleto = "Diego Cuenta 2",
                Rol = RolUsuarioConst.Cliente,
                ClienteId = seed.Cliente3SinUsuarioId
            });
            Assert.Equal(HttpStatusCode.Created, cli3BResp.StatusCode);

            var reactivarAResp = await adminClient.PatchAsync($"/api/auth/usuarios/{cli3A.Id}/estado?activo=true", null);
            await AssertErrorResultCamelCaseAsync(reactivarAResp, HttpStatusCode.Conflict, "vinculado");

            await using var ctx = factory.CrearContextoVerificacion();
            var staffDb = await ctx.Usuarios.AsNoTracking().SingleAsync(u => u.Id == staffUser.Id);
            Assert.Null(staffDb.ClienteId);
            var cli3ADb = await ctx.Usuarios.AsNoTracking().SingleAsync(u => u.Id == cli3A.Id);
            Assert.False(cli3ADb.Activo);
        }

        [Fact]
        public async Task CrearHabitacionYCrearReservacion_Retornan201Created()
        {
            await using var factory = new HotelApiFactory();
            var (adminClient, _) = await CrearClienteAutenticadoAsync(
                factory,
                HotelApiFactory.AdminUsername,
                HotelApiFactory.AdminPassword);
            var (cli1Client, _) = await CrearClienteAutenticadoAsync(
                factory,
                HotelApiFactory.Cliente1Username,
                HotelApiFactory.Cliente1Password);
            using var _1 = adminClient;
            using var _2 = cli1Client;

            var seed = factory.Seed;
            DateOnly hoy = factory.Reloj.HoyHotel;

            // POST /api/habitaciones -> 201 Created
            var habResp = await adminClient.PostAsJsonAsync("/api/habitaciones", new ETHabitacion
            {
                Numero = "401",
                Piso = 4,
                TipoHabitacionId = seed.TipoSuiteId,
                EstadoOperativo = EstadoHabitacion.Disponible,
                TieneJacuzzi = true,
                TieneVistaMar = true,
                TieneWifi6 = true,
                TieneFrigobar = true,
                Activa = true
            });
            Assert.Equal(HttpStatusCode.Created, habResp.StatusCode);
            var habResult = await LeerResultAsync<ETHabitacion>(habResp);
            Assert.True(habResult.Success, habResult.Error);
            Assert.Equal(201, habResult.StatusCode);
            Assert.Equal("401", habResult.Data!.Numero);

            // POST /api/reservaciones (staff) -> 201 Created con RowVersion asignado
            var resResp = await adminClient.PostAsJsonAsync("/api/reservaciones", new CrearReservacionRequestDTO
            {
                ClienteId = seed.Cliente1Id,
                HabitacionId = habResult.Data.Id,
                FechaInicio = hoy.AddDays(10),
                FechaFin = hoy.AddDays(12),
                CantidadHuespedes = 2,
                Observaciones = "Reserva de prueba 201 Created"
            });
            Assert.Equal(HttpStatusCode.Created, resResp.StatusCode);
            var resResult = await LeerResultAsync<ETReservacion>(resResp);
            Assert.True(resResult.Success, resResult.Error);
            Assert.Equal(201, resResult.StatusCode);
            Assert.NotNull(resResult.Data!.RowVersion);
            Assert.NotEmpty(resResult.Data.RowVersion!);

            // POST /api/reservaciones (cliente con ClienteId=0) -> asigna automáticamente su propio ClienteId y retorna 201 Created
            var resCliResp = await cli1Client.PostAsJsonAsync("/api/reservaciones", new CrearReservacionRequestDTO
            {
                ClienteId = 0,
                HabitacionId = habResult.Data.Id,
                FechaInicio = hoy.AddDays(15),
                FechaFin = hoy.AddDays(17),
                CantidadHuespedes = 1
            });
            Assert.Equal(HttpStatusCode.Created, resCliResp.StatusCode);
            var resCliResult = await LeerResultAsync<ETReservacion>(resCliResp);
            Assert.True(resCliResult.Success, resCliResult.Error);
            Assert.Equal(201, resCliResult.StatusCode);
            Assert.Equal(seed.Cliente1Id, resCliResult.Data!.ClienteId);
        }
    }
}
