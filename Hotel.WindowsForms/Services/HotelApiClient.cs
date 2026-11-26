using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Hotel.Utilitario;

namespace Hotel.WindowsForms.Services
{
    public class HotelApiClient
    {
        private const string DefaultBaseUrl = "http://localhost:5295";
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private HttpClient _http;
        private string? _token;

        public string BaseUrl { get; private set; }

        public HotelApiClient(string baseUrl)
        {
            if (!TryNormalizarBaseUrl(baseUrl, out Uri? baseUri, out string normalizada))
            {
                baseUri = new Uri(DefaultBaseUrl + "/");
                normalizada = DefaultBaseUrl;
            }

            BaseUrl = normalizada;
            _http = CrearHttpClient(baseUri!, _token);
        }

        public bool ActualizarBaseUrl(string nuevaUrl)
        {
            if (!TryNormalizarBaseUrl(nuevaUrl, out Uri? baseUri, out string normalizada))
                return false;

            if (string.Equals(normalizada, BaseUrl, StringComparison.OrdinalIgnoreCase))
                return true;

            HttpClient nuevoHttp = CrearHttpClient(baseUri!, _token);
            HttpClient anterior = _http;
            _http = nuevoHttp;
            BaseUrl = normalizada;
            anterior.Dispose();
            return true;
        }

        public void EstablecerToken(string? token)
        {
            _token = string.IsNullOrWhiteSpace(token) ? null : token.Trim();
            AplicarHeaderAutorizacion(_http, _token);
        }

        public void LimpiarToken()
        {
            _token = null;
            AplicarHeaderAutorizacion(_http, null);
        }

        public async Task<bool> VerificarSaludAsync()
        {
            try
            {
                using var res = await _http.GetAsync("api/health");
                return res.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<Result<T>> GetAsync<T>(string endpoint)
        {
            try
            {
                using var response = await _http.GetAsync(endpoint.TrimStart('/'));
                return await DeserializarRespuestaAsync<T>(response);
            }
            catch (TaskCanceledException)
            {
                return Result<T>.Fail("Tiempo de espera agotado al conectar con el servidor.", 408);
            }
            catch (HttpRequestException ex)
            {
                return Result<T>.Fail($"No se pudo conectar con la API ({BaseUrl}): {ex.Message}", 503);
            }
            catch (Exception ex)
            {
                return Result<T>.Fail($"Error inesperado: {ex.Message}", 500);
            }
        }

        public async Task<Result<T>> PostAsync<T>(string endpoint, object? body = null)
        {
            try
            {
                using HttpResponseMessage response = body == null
                    ? await _http.PostAsync(endpoint.TrimStart('/'), null)
                    : await _http.PostAsJsonAsync(endpoint.TrimStart('/'), body, JsonOptions);
                return await DeserializarRespuestaAsync<T>(response);
            }
            catch (TaskCanceledException)
            {
                return Result<T>.Fail("Tiempo de espera agotado al enviar datos al servidor.", 408);
            }
            catch (HttpRequestException ex)
            {
                return Result<T>.Fail($"Error de red con la API ({BaseUrl}): {ex.Message}", 503);
            }
            catch (Exception ex)
            {
                return Result<T>.Fail($"Error inesperado: {ex.Message}", 500);
            }
        }

        public async Task<Result<T>> PutAsync<T>(string endpoint, object body)
        {
            try
            {
                using var response = await _http.PutAsJsonAsync(endpoint.TrimStart('/'), body, JsonOptions);
                return await DeserializarRespuestaAsync<T>(response);
            }
            catch (TaskCanceledException)
            {
                return Result<T>.Fail("Tiempo de espera agotado al actualizar datos en el servidor.", 408);
            }
            catch (HttpRequestException ex)
            {
                return Result<T>.Fail($"Error de red con la API ({BaseUrl}): {ex.Message}", 503);
            }
            catch (Exception ex)
            {
                return Result<T>.Fail($"Error inesperado: {ex.Message}", 500);
            }
        }

        public async Task<Result<T>> PatchAsync<T>(string endpoint)
        {
            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Patch, endpoint.TrimStart('/'));
                using var response = await _http.SendAsync(request);
                return await DeserializarRespuestaAsync<T>(response);
            }
            catch (TaskCanceledException)
            {
                return Result<T>.Fail("Tiempo de espera agotado al actualizar el estado en el servidor.", 408);
            }
            catch (HttpRequestException ex)
            {
                return Result<T>.Fail($"Error de red con la API ({BaseUrl}): {ex.Message}", 503);
            }
            catch (Exception ex)
            {
                return Result<T>.Fail($"Error inesperado: {ex.Message}", 500);
            }
        }

        public async Task<Result<T>> DeleteAsync<T>(string endpoint)
        {
            try
            {
                using var response = await _http.DeleteAsync(endpoint.TrimStart('/'));
                return await DeserializarRespuestaAsync<T>(response);
            }
            catch (TaskCanceledException)
            {
                return Result<T>.Fail("Tiempo de espera agotado al eliminar datos en el servidor.", 408);
            }
            catch (HttpRequestException ex)
            {
                return Result<T>.Fail($"Error de red con la API ({BaseUrl}): {ex.Message}", 503);
            }
            catch (Exception ex)
            {
                return Result<T>.Fail($"Error inesperado: {ex.Message}", 500);
            }
        }

        private static HttpClient CrearHttpClient(Uri baseUri, string? token)
        {
            var client = new HttpClient
            {
                BaseAddress = baseUri,
                Timeout = TimeSpan.FromSeconds(25)
            };
            AplicarHeaderAutorizacion(client, token);
            return client;
        }

        private static void AplicarHeaderAutorizacion(HttpClient client, string? token)
        {
            client.DefaultRequestHeaders.Authorization = string.IsNullOrWhiteSpace(token)
                ? null
                : new AuthenticationHeaderValue("Bearer", token);
        }

        private static bool TryNormalizarBaseUrl(string? url, out Uri? baseUri, out string normalizada)
        {
            baseUri = null;
            normalizada = string.Empty;

            if (string.IsNullOrWhiteSpace(url))
                return false;

            string trimmed = url.Trim().TrimEnd('/');
            if (!Uri.TryCreate(trimmed, UriKind.Absolute, out Uri? parsed) ||
                (parsed.Scheme != Uri.UriSchemeHttp && parsed.Scheme != Uri.UriSchemeHttps) ||
                string.IsNullOrWhiteSpace(parsed.Host) ||
                !string.IsNullOrEmpty(parsed.Query) ||
                !string.IsNullOrEmpty(parsed.Fragment))
            {
                return false;
            }

            string baseConBarra = parsed.AbsoluteUri.EndsWith('/')
                ? parsed.AbsoluteUri
                : parsed.AbsoluteUri + "/";

            if (!Uri.TryCreate(baseConBarra, UriKind.Absolute, out baseUri))
                return false;

            normalizada = baseConBarra.TrimEnd('/');
            return true;
        }

        private static async Task<Result<T>> DeserializarRespuestaAsync<T>(HttpResponseMessage response)
        {
            int statusCode = (int)response.StatusCode;
            string raw = await response.Content.ReadAsStringAsync();

            if (string.IsNullOrWhiteSpace(raw))
            {
                return response.IsSuccessStatusCode
                    ? Result<T>.Ok(default!, statusCode)
                    : Result<T>.Fail($"El servidor respondió con código HTTP {statusCode}.", statusCode);
            }

            try
            {
                using var doc = JsonDocument.Parse(raw);
                if (doc.RootElement.ValueKind == JsonValueKind.Object)
                {
                    if (TienePropiedadSuccessBooleana(doc.RootElement))
                    {
                        try
                        {
                            var parsed = JsonSerializer.Deserialize<Result<T>>(raw, JsonOptions);
                            if (parsed != null)
                            {
                                if (!response.IsSuccessStatusCode && parsed.Success)
                                {
                                    string msg = string.IsNullOrWhiteSpace(parsed.Error)
                                        ? $"El servidor respondió con error HTTP {statusCode}."
                                        : parsed.Error;
                                    return Result<T>.Fail(msg, statusCode);
                                }

                                if (!parsed.Success && string.IsNullOrWhiteSpace(parsed.Error))
                                    parsed.Error = $"El servidor respondió con error HTTP {statusCode}.";

                                if (parsed.StatusCode <= 0 ||
                                    !TienePropiedad(doc.RootElement, "statusCode") ||
                                    (!response.IsSuccessStatusCode && parsed.StatusCode < 400) ||
                                    (response.IsSuccessStatusCode && parsed.Success && parsed.StatusCode >= 400))
                                {
                                    parsed.StatusCode = statusCode;
                                }

                                return parsed;
                            }
                        }
                        catch (JsonException ex)
                        {
                            if (!response.IsSuccessStatusCode)
                                return Result<T>.Fail(ExtraerMensajeErrorJson(doc.RootElement, statusCode, raw), statusCode);

                            return Result<T>.Fail($"Error al procesar la respuesta del servidor: {ex.Message}", statusCode);
                        }
                    }

                    if (!response.IsSuccessStatusCode)
                    {
                        string mensaje = ExtraerMensajeErrorJson(doc.RootElement, statusCode, raw);
                        return Result<T>.Fail(mensaje, statusCode);
                    }
                }
            }
            catch (JsonException)
            {
                // Fallback si la respuesta no es JSON válido
            }

            return response.IsSuccessStatusCode
                ? Result<T>.Ok(default!, statusCode)
                : Result<T>.Fail($"Error HTTP {statusCode}: {RecortarMensaje(raw)}", statusCode);
        }

        private static bool TienePropiedad(JsonElement root, string nombre)
        {
            foreach (JsonProperty prop in root.EnumerateObject())
            {
                if (string.Equals(prop.Name, nombre, StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return false;
        }

        private static bool TienePropiedadSuccessBooleana(JsonElement root)
        {
            foreach (JsonProperty prop in root.EnumerateObject())
            {
                if (string.Equals(prop.Name, "success", StringComparison.OrdinalIgnoreCase))
                {
                    return prop.Value.ValueKind == JsonValueKind.True ||
                           prop.Value.ValueKind == JsonValueKind.False;
                }
            }

            return false;
        }

        private static string ExtraerMensajeErrorJson(JsonElement root, int statusCode, string raw)
        {
            string? error = LeerPropiedadTexto(root, "error");
            if (!string.IsNullOrWhiteSpace(error))
                return error;

            string? detail = LeerPropiedadTexto(root, "detail");
            string? title = LeerPropiedadTexto(root, "title");
            if (!string.IsNullOrWhiteSpace(detail))
            {
                return !string.IsNullOrWhiteSpace(title) && !string.Equals(title, detail, StringComparison.OrdinalIgnoreCase)
                    ? $"{title}: {detail}"
                    : detail;
            }

            string? message = LeerPropiedadTexto(root, "message");
            if (!string.IsNullOrWhiteSpace(message))
                return message;

            if (!string.IsNullOrWhiteSpace(title))
                return title;

            return $"Error HTTP {statusCode}: {RecortarMensaje(raw)}";
        }

        private static string? LeerPropiedadTexto(JsonElement root, string nombre)
        {
            foreach (JsonProperty prop in root.EnumerateObject())
            {
                if (string.Equals(prop.Name, nombre, StringComparison.OrdinalIgnoreCase) &&
                    prop.Value.ValueKind == JsonValueKind.String)
                {
                    return prop.Value.GetString();
                }
            }

            return null;
        }

        private static string RecortarMensaje(string raw)
        {
            const int maxLen = 300;
            string limpio = raw.Trim();
            return limpio.Length <= maxLen ? limpio : limpio[..maxLen] + "...";
        }
    }
}
