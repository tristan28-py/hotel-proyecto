using Hotel.WindowsForms.Models;
using Microsoft.AspNetCore.SignalR.Client;

namespace Hotel.WindowsForms.Services
{
    public class HotelRealtimeService : IAsyncDisposable
    {
        private HubConnection? _connection;

        public bool EstaConectado => _connection?.State == HubConnectionState.Connected;

        public event Action<bool>? EstadoConexionCambiado;
        public event Action? DashboardActualizado;
        public event Action? HabitacionesActualizadas;
        public event Action? ReservacionesActualizadas;
        public event Action? RestauranteActualizado;
        public event Action<EventoOperativoModel>? EventoOperativoRegistrado;

        public async Task ConectarAsync(string apiBaseUrl, string? jwtToken = null)
        {
            await DesconectarAsync();

            string hubUrl = apiBaseUrl.TrimEnd('/') + "/hubs/hotel";
            string? tokenNormalizado = HotelApiClient.EsTokenValidoParaHeader(jwtToken) ? jwtToken!.Trim() : null;
            HubConnection nuevaConexion = new HubConnectionBuilder()
                .WithUrl(hubUrl, options =>
                {
                    options.AccessTokenProvider = () => Task.FromResult(tokenNormalizado);
                })
                .WithAutomaticReconnect()
                .Build();

            nuevaConexion.On<object>("DashboardActualizado", _ => DashboardActualizado?.Invoke());
            nuevaConexion.On<object>("HabitacionesActualizadas", _ => HabitacionesActualizadas?.Invoke());
            nuevaConexion.On<object>("ReservacionesActualizadas", _ => ReservacionesActualizadas?.Invoke());
            nuevaConexion.On<object>("RestauranteActualizado", _ => RestauranteActualizado?.Invoke());
            nuevaConexion.On<EventoOperativoModel>("EventoOperativoRegistrado", ev =>
            {
                if (ev != null)
                    EventoOperativoRegistrado?.Invoke(ev);
            });

            nuevaConexion.Reconnecting += _ =>
            {
                if (ReferenceEquals(_connection, nuevaConexion))
                    EstadoConexionCambiado?.Invoke(false);
                return Task.CompletedTask;
            };
            nuevaConexion.Reconnected += _ =>
            {
                if (ReferenceEquals(_connection, nuevaConexion))
                    EstadoConexionCambiado?.Invoke(true);
                return Task.CompletedTask;
            };
            nuevaConexion.Closed += _ =>
            {
                if (ReferenceEquals(_connection, nuevaConexion))
                    EstadoConexionCambiado?.Invoke(false);
                return Task.CompletedTask;
            };

            HubConnection? anterior = Interlocked.Exchange(ref _connection, nuevaConexion);
            if (anterior != null)
            {
                try { await anterior.StopAsync(); } catch { }
                try { await anterior.DisposeAsync(); } catch { }
            }

            try
            {
                await nuevaConexion.StartAsync();
                if (ReferenceEquals(_connection, nuevaConexion))
                    EstadoConexionCambiado?.Invoke(true);
            }
            catch
            {
                if (ReferenceEquals(_connection, nuevaConexion))
                    EstadoConexionCambiado?.Invoke(false);
            }
        }

        public async Task DesconectarAsync()
        {
            HubConnection? conn = Interlocked.Exchange(ref _connection, null);
            if (conn != null)
            {
                try { await conn.StopAsync(); } catch { }
                try { await conn.DisposeAsync(); } catch { }
                EstadoConexionCambiado?.Invoke(false);
            }
        }

        public async ValueTask DisposeAsync()
        {
            await DesconectarAsync();
        }
    }
}
