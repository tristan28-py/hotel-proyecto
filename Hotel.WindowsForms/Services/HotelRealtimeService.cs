using Hotel.WindowsForms.Models;
using Microsoft.AspNetCore.SignalR.Client;

namespace Hotel.WindowsForms.Services
{
    public class HotelRealtimeService : IAsyncDisposable
    {
        private readonly SemaphoreSlim _gate = new(1, 1);
        private readonly object _ctsLock = new();
        private CancellationTokenSource? _operacionCts;
        private HubConnection? _connection;
        private long _operacionVersion;

        public bool EstaConectado => Volatile.Read(ref _connection)?.State == HubConnectionState.Connected;

        public event Action<bool>? EstadoConexionCambiado;
        public event Action? DashboardActualizado;
        public event Action? HabitacionesActualizadas;
        public event Action? ReservacionesActualizadas;
        public event Action? RestauranteActualizado;
        public event Action<EventoOperativoModel>? EventoOperativoRegistrado;

        public async Task ConectarAsync(string apiBaseUrl, string? jwtToken = null)
        {
            var (cts, version) = IniciarNuevaOperacion();
            CancellationToken ct = cts.Token;

            bool gateAdquirido = false;
            try
            {
                await _gate.WaitAsync(ct);
                gateAdquirido = true;

                if (ct.IsCancellationRequested || !EsVersionActual(version))
                    return;

                await DesconectarInternoAsync();

                if (ct.IsCancellationRequested || !EsVersionActual(version))
                    return;

                if (!TryConstruirHubUrl(apiBaseUrl, out string hubUrl))
                {
                    if (!ct.IsCancellationRequested && EsVersionActual(version))
                        EstadoConexionCambiado?.Invoke(false);
                    return;
                }

                string? tokenNormalizado = HotelApiClient.EsTokenValidoParaHeader(jwtToken) ? jwtToken!.Trim() : null;
                HubConnection nuevaConexion = new HubConnectionBuilder()
                    .WithUrl(hubUrl, options =>
                    {
                        options.AccessTokenProvider = () => Task.FromResult(tokenNormalizado);
                    })
                    .WithAutomaticReconnect()
                    .Build();

                nuevaConexion.On<object>("DashboardActualizado", _ =>
                {
                    if (!ReferenceEquals(Volatile.Read(ref _connection), nuevaConexion)) return;
                    DashboardActualizado?.Invoke();
                });
                nuevaConexion.On<object>("HabitacionesActualizadas", _ =>
                {
                    if (!ReferenceEquals(Volatile.Read(ref _connection), nuevaConexion)) return;
                    HabitacionesActualizadas?.Invoke();
                });
                nuevaConexion.On<object>("ReservacionesActualizadas", _ =>
                {
                    if (!ReferenceEquals(Volatile.Read(ref _connection), nuevaConexion)) return;
                    ReservacionesActualizadas?.Invoke();
                });
                nuevaConexion.On<object>("RestauranteActualizado", _ =>
                {
                    if (!ReferenceEquals(Volatile.Read(ref _connection), nuevaConexion)) return;
                    RestauranteActualizado?.Invoke();
                });
                nuevaConexion.On<EventoOperativoModel>("EventoOperativoRegistrado", ev =>
                {
                    if (ev == null || !ReferenceEquals(Volatile.Read(ref _connection), nuevaConexion)) return;
                    EventoOperativoRegistrado?.Invoke(ev);
                });

                nuevaConexion.Reconnecting += _ =>
                {
                    if (ReferenceEquals(Volatile.Read(ref _connection), nuevaConexion))
                        EstadoConexionCambiado?.Invoke(false);
                    return Task.CompletedTask;
                };
                nuevaConexion.Reconnected += _ =>
                {
                    if (ReferenceEquals(Volatile.Read(ref _connection), nuevaConexion))
                        EstadoConexionCambiado?.Invoke(true);
                    return Task.CompletedTask;
                };
                nuevaConexion.Closed += _ =>
                {
                    if (ReferenceEquals(Volatile.Read(ref _connection), nuevaConexion))
                        EstadoConexionCambiado?.Invoke(false);
                    return Task.CompletedTask;
                };

                Volatile.Write(ref _connection, nuevaConexion);

                try
                {
                    await nuevaConexion.StartAsync(ct);

                    if (ct.IsCancellationRequested || !EsVersionActual(version))
                    {
                        Interlocked.CompareExchange(ref _connection, null, nuevaConexion);
                        await CerrarYDisponerAsync(nuevaConexion);
                        return;
                    }

                    if (ReferenceEquals(Volatile.Read(ref _connection), nuevaConexion))
                        EstadoConexionCambiado?.Invoke(true);
                }
                catch
                {
                    Interlocked.CompareExchange(ref _connection, null, nuevaConexion);
                    await CerrarYDisponerAsync(nuevaConexion);

                    if (!ct.IsCancellationRequested && EsVersionActual(version))
                        EstadoConexionCambiado?.Invoke(false);
                }
            }
            catch (OperationCanceledException)
            {
                // Operación cancelada por un nuevo ConectarAsync o DesconectarAsync
            }
            finally
            {
                if (gateAdquirido)
                    _gate.Release();

                LimpiarOperacionPropia(cts);
            }
        }

        public async Task DesconectarAsync()
        {
            var (version, canceloEnVuelo) = CancelarOperacionActiva();

            await _gate.WaitAsync();
            try
            {
                if (!EsVersionActual(version))
                    return;

                bool habiaConexion = await DesconectarInternoAsync();
                if ((habiaConexion || canceloEnVuelo) && EsVersionActual(version))
                    EstadoConexionCambiado?.Invoke(false);
            }
            finally
            {
                _gate.Release();
            }
        }

        public async ValueTask DisposeAsync()
        {
            await DesconectarAsync();
        }

        private (CancellationTokenSource Cts, long Version) IniciarNuevaOperacion()
        {
            var nuevoCts = new CancellationTokenSource();
            CancellationTokenSource? anterior;
            long version;

            lock (_ctsLock)
            {
                anterior = _operacionCts;
                _operacionCts = nuevoCts;
                version = ++_operacionVersion;
            }

            CancelarSilenciosamente(anterior);
            return (nuevoCts, version);
        }

        private (long Version, bool CanceloEnVuelo) CancelarOperacionActiva()
        {
            CancellationTokenSource? anterior;
            long version;

            lock (_ctsLock)
            {
                anterior = _operacionCts;
                _operacionCts = null;
                version = ++_operacionVersion;
            }

            CancelarSilenciosamente(anterior);
            return (version, anterior != null);
        }

        private void LimpiarOperacionPropia(CancellationTokenSource cts)
        {
            lock (_ctsLock)
            {
                if (ReferenceEquals(_operacionCts, cts))
                    _operacionCts = null;
            }

            cts.Dispose();
        }

        private bool EsVersionActual(long version)
        {
            lock (_ctsLock)
            {
                return _operacionVersion == version;
            }
        }

        private static void CancelarSilenciosamente(CancellationTokenSource? cts)
        {
            if (cts == null) return;
            try { cts.Cancel(); }
            catch (ObjectDisposedException) { }
        }

        private async Task<bool> DesconectarInternoAsync()
        {
            HubConnection? conn = Interlocked.Exchange(ref _connection, null);
            if (conn == null)
                return false;

            await CerrarYDisponerAsync(conn);
            return true;
        }

        private static async Task CerrarYDisponerAsync(HubConnection conn)
        {
            try { await conn.StopAsync(); } catch { }
            try { await conn.DisposeAsync(); } catch { }
        }

        private static bool TryConstruirHubUrl(string? apiBaseUrl, out string hubUrl)
        {
            hubUrl = string.Empty;
            if (string.IsNullOrWhiteSpace(apiBaseUrl))
                return false;

            string trimmed = apiBaseUrl.Trim().TrimEnd('/');
            if (!Uri.TryCreate(trimmed, UriKind.Absolute, out Uri? uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps) ||
                string.IsNullOrWhiteSpace(uri.Host) ||
                !string.IsNullOrEmpty(uri.Query) ||
                !string.IsNullOrEmpty(uri.Fragment))
            {
                return false;
            }

            hubUrl = uri.AbsoluteUri.TrimEnd('/') + "/hubs/hotel";
            return true;
        }
    }
}
