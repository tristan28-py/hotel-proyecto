using System.Security.Claims;
using Hotel.Api.Servicios;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Dominio.Enums;
using Hotel.Dominio.ReglasNegocio;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Hotel.Api.Hubs
{
    public static class EventosTiempoReal
    {
        public const string DashboardActualizado = "DashboardActualizado";
        public const string HabitacionesActualizadas = "HabitacionesActualizadas";
        public const string ReservacionesActualizadas = "ReservacionesActualizadas";
        public const string RestauranteActualizado = "RestauranteActualizado";
        public const string EventoOperativoRegistrado = "EventoOperativoRegistrado";
    }

    public static class GruposSignalR
    {
        public const string Staff = "staff";
        public const string Catalogo = "catalogo";

        public static string Cliente(int clienteId) => $"cliente:{clienteId}";
    }

    [Authorize]
    public class HotelHub : Hub
    {
        public override async Task OnConnectedAsync()
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, GruposSignalR.Catalogo);

            if (TieneRol(RolUsuarioConst.Administrador) || TieneRol(RolUsuarioConst.Recepcionista))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, GruposSignalR.Staff);
            }
            else if (TieneRol(RolUsuarioConst.Cliente))
            {
                int? clienteId = ObtenerClienteId();
                if (clienteId.HasValue)
                {
                    await Groups.AddToGroupAsync(Context.ConnectionId, GruposSignalR.Cliente(clienteId.Value));
                }
            }

            await Clients.Caller.SendAsync("Conectado", Context.ConnectionId);
            await base.OnConnectedAsync();
        }

        private bool TieneRol(string rol)
        {
            var user = Context.User;
            if (user == null)
                return false;

            if (user.IsInRole(rol))
                return true;

            return user.Claims.Any(c =>
                (c.Type == ClaimTypes.Role || string.Equals(c.Type, "role", StringComparison.OrdinalIgnoreCase)) &&
                string.Equals(c.Value, rol, StringComparison.OrdinalIgnoreCase));
        }

        private int? ObtenerClienteId()
        {
            string? valor = Context.User?.FindFirst("cliente_id")?.Value;
            return int.TryParse(valor, out int clienteId) && clienteId > 0 ? clienteId : null;
        }
    }

    public interface INotificadorTiempoReal
    {
        Task NotificarCatalogoAsync(
            string evento,
            string modulo,
            string accion,
            int? entidadId,
            string resumen,
            string? usuario = null,
            string? rol = null,
            bool incluirDashboard = false);

        Task NotificarOperacionClienteAsync(
            string[] eventos,
            string modulo,
            string accion,
            int? entidadId,
            int? clienteId,
            string resumen,
            string? usuario = null,
            string? rol = null,
            bool incluirDashboard = true);

        Task NotificarAsync(string evento, object? payload = null);
    }

    public class SignalRNotificador : INotificadorTiempoReal
    {
        private readonly IHubContext<HotelHub> _hubContext;
        private readonly IRegistroActividadOperativa? _registroActividad;
        private readonly IRelojHotel? _reloj;

        public SignalRNotificador(
            IHubContext<HotelHub> hubContext,
            IRegistroActividadOperativa? registroActividad = null,
            IRelojHotel? reloj = null)
        {
            _hubContext = hubContext;
            _registroActividad = registroActividad;
            _reloj = reloj;
        }

        public async Task NotificarCatalogoAsync(
            string evento,
            string modulo,
            string accion,
            int? entidadId,
            string resumen,
            string? usuario = null,
            string? rol = null,
            bool incluirDashboard = false)
        {
            if (string.IsNullOrWhiteSpace(evento))
                return;

            DateTime fechaUtc = _reloj?.UtcNow ?? DateTime.UtcNow;
            var eventoOperativo = new EventoOperativoDTO
            {
                Id = Guid.NewGuid().ToString("N"),
                Evento = evento,
                Modulo = modulo,
                Accion = accion,
                EntidadId = entidadId,
                ClienteId = null,
                Resumen = resumen,
                Usuario = usuario,
                Rol = rol,
                FechaUtc = fechaUtc
            };

            _registroActividad?.Registrar(eventoOperativo);

            if (string.Equals(evento, EventosTiempoReal.DashboardActualizado, StringComparison.Ordinal))
            {
                await _hubContext.Clients.Group(GruposSignalR.Staff)
                    .SendAsync(EventosTiempoReal.DashboardActualizado, new { Modulo = modulo, Accion = accion, EntidadId = entidadId, Fecha = fechaUtc });
            }
            else
            {
                // Payload neutro sin PII ni datos de operador para el grupo de catálogo
                var payloadCatalogo = new
                {
                    Evento = evento,
                    Modulo = modulo,
                    Accion = accion,
                    EntidadId = entidadId,
                    Resumen = resumen,
                    Fecha = fechaUtc
                };

                await _hubContext.Clients.Group(GruposSignalR.Catalogo)
                    .SendAsync(evento, payloadCatalogo);

                if (incluirDashboard)
                {
                    await _hubContext.Clients.Group(GruposSignalR.Staff)
                        .SendAsync(EventosTiempoReal.DashboardActualizado, new { Modulo = modulo, Accion = accion, EntidadId = entidadId, Fecha = fechaUtc });
                }
            }

            await _hubContext.Clients.Group(GruposSignalR.Staff)
                .SendAsync(EventosTiempoReal.EventoOperativoRegistrado, eventoOperativo);
        }

        public async Task NotificarOperacionClienteAsync(
            string[] eventos,
            string modulo,
            string accion,
            int? entidadId,
            int? clienteId,
            string resumen,
            string? usuario = null,
            string? rol = null,
            bool incluirDashboard = true)
        {
            string[] eventosLimpios = (eventos ?? Array.Empty<string>())
                .Where(e => !string.IsNullOrWhiteSpace(e))
                .Distinct(StringComparer.Ordinal)
                .ToArray();

            string eventoPrincipal = eventosLimpios.FirstOrDefault() ?? EventosTiempoReal.ReservacionesActualizadas;
            DateTime fechaUtc = _reloj?.UtcNow ?? DateTime.UtcNow;

            var eventoOperativo = new EventoOperativoDTO
            {
                Id = Guid.NewGuid().ToString("N"),
                Evento = eventoPrincipal,
                Modulo = modulo,
                Accion = accion,
                EntidadId = entidadId,
                ClienteId = clienteId,
                Resumen = resumen,
                Usuario = usuario,
                Rol = rol,
                FechaUtc = fechaUtc
            };

            _registroActividad?.Registrar(eventoOperativo);

            bool accionDeCliente = string.Equals(rol, RolUsuarioConst.Cliente, StringComparison.OrdinalIgnoreCase);
            var eventoParaCliente = new EventoOperativoDTO
            {
                Id = eventoOperativo.Id,
                Evento = eventoOperativo.Evento,
                Modulo = eventoOperativo.Modulo,
                Accion = eventoOperativo.Accion,
                EntidadId = eventoOperativo.EntidadId,
                ClienteId = eventoOperativo.ClienteId,
                Resumen = eventoOperativo.Resumen,
                Usuario = accionDeCliente ? usuario : null,
                Rol = accionDeCliente ? rol : null,
                FechaUtc = fechaUtc
            };

            bool tieneClienteValido = clienteId.HasValue && clienteId.Value > 0;
            string? grupoCliente = tieneClienteValido ? GruposSignalR.Cliente(clienteId!.Value) : null;
            bool dashboardEnviado = false;

            foreach (string ev in eventosLimpios)
            {
                if (string.Equals(ev, EventosTiempoReal.DashboardActualizado, StringComparison.Ordinal))
                {
                    await _hubContext.Clients.Group(GruposSignalR.Staff)
                        .SendAsync(EventosTiempoReal.DashboardActualizado, new { Modulo = modulo, Accion = accion, EntidadId = entidadId, Fecha = fechaUtc });
                    dashboardEnviado = true;
                }
                else if (string.Equals(ev, EventosTiempoReal.HabitacionesActualizadas, StringComparison.Ordinal))
                {
                    // Actualización de disponibilidad/estado sin PII hacia "catalogo"
                    await _hubContext.Clients.Group(GruposSignalR.Catalogo)
                        .SendAsync(EventosTiempoReal.HabitacionesActualizadas, new { Evento = ev, Modulo = modulo, Accion = accion, Fecha = fechaUtc });
                }
                else
                {
                    await _hubContext.Clients.Group(GruposSignalR.Staff)
                        .SendAsync(ev, eventoOperativo);

                    if (grupoCliente != null)
                    {
                        await _hubContext.Clients.Group(grupoCliente)
                            .SendAsync(ev, eventoParaCliente);
                    }
                }
            }

            if (incluirDashboard && !dashboardEnviado)
            {
                await _hubContext.Clients.Group(GruposSignalR.Staff)
                    .SendAsync(EventosTiempoReal.DashboardActualizado, new { Modulo = modulo, Accion = accion, EntidadId = entidadId, Fecha = fechaUtc });
            }

            await _hubContext.Clients.Group(GruposSignalR.Staff)
                .SendAsync(EventosTiempoReal.EventoOperativoRegistrado, eventoOperativo);

            if (grupoCliente != null)
            {
                await _hubContext.Clients.Group(grupoCliente)
                    .SendAsync(EventosTiempoReal.EventoOperativoRegistrado, eventoParaCliente);
            }
        }

        public async Task NotificarAsync(string evento, object? payload = null)
        {
            if (string.IsNullOrWhiteSpace(evento))
                return;

            DateTime fechaUtc = _reloj?.UtcNow ?? DateTime.UtcNow;
            var eventoOperativo = new EventoOperativoDTO
            {
                Id = Guid.NewGuid().ToString("N"),
                Evento = evento,
                Modulo = "General",
                Accion = "Notificar",
                Resumen = $"Evento {evento}",
                FechaUtc = fechaUtc,
                Datos = payload
            };

            _registroActividad?.Registrar(eventoOperativo);

            await _hubContext.Clients.Group(GruposSignalR.Staff)
                .SendAsync(evento, payload ?? new { Fecha = fechaUtc });
        }
    }
}
