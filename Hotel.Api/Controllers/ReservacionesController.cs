using Hotel.Api.Hubs;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Dominio.Enums;
using Hotel.Dominio.InterfazLN;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Api.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class ReservacionesController : ApiControllerBase
    {
        private readonly IReservacionLN _ln;
        private readonly INotificadorTiempoReal _notificador;

        public ReservacionesController(IReservacionLN ln, INotificadorTiempoReal notificador)
        {
            _ln = ln;
            _notificador = notificador;
        }

        [HttpGet]
        public async Task<IActionResult> Buscar(
            [FromQuery] string? buscar = null,
            [FromQuery] int? clienteId = null,
            [FromQuery] int? habitacionId = null,
            [FromQuery] string? estado = null,
            [FromQuery] DateOnly? desde = null,
            [FromQuery] DateOnly? hasta = null)
        {
            if (EsCliente())
            {
                int? miClienteId = ObtenerClienteId();
                if (!miClienteId.HasValue)
                    return AccesoDenegado("Su cuenta de cliente no tiene un perfil de huésped vinculado.");

                clienteId = miClienteId.Value;
            }

            return ToActionResult(await _ln.BuscarAsync(buscar, clienteId, habitacionId, estado, desde, hasta));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Obtener(int id)
        {
            if (EsCliente() && !ObtenerClienteId().HasValue)
                return AccesoDenegado("Su cuenta de cliente no tiene un perfil de huésped vinculado.");

            var res = await _ln.ObtenerPorIdAsync(id);
            if (!res.Success)
                return ToActionResult(res);

            if (EsCliente() && res.Data != null && res.Data.ClienteId != ObtenerClienteId()!.Value)
                return AccesoDenegado("No tiene permisos para consultar esta reservación.");

            return ToActionResult(res);
        }

        [HttpGet("codigo/{codigo}")]
        public async Task<IActionResult> ObtenerPorCodigo(string codigo)
        {
            if (EsCliente() && !ObtenerClienteId().HasValue)
                return AccesoDenegado("Su cuenta de cliente no tiene un perfil de huésped vinculado.");

            var res = await _ln.ObtenerPorCodigoAsync(codigo);
            if (!res.Success)
                return ToActionResult(res);

            if (EsCliente() && res.Data != null && res.Data.ClienteId != ObtenerClienteId()!.Value)
                return AccesoDenegado("No tiene permisos para consultar esta reservación.");

            return ToActionResult(res);
        }

        [HttpGet("{id:int}/estado-cuenta")]
        public async Task<IActionResult> ObtenerEstadoCuenta(int id)
        {
            if (EsCliente())
            {
                var denegado = await VerificarPropiedadReservacionAsync(id, "No tiene permisos para consultar el estado de cuenta de esta reservación.");
                if (denegado != null)
                    return denegado;
            }

            return ToActionResult(await _ln.ObtenerEstadoCuentaAsync(id));
        }

        [HttpGet("matriz-ocupacion")]
        public async Task<IActionResult> ObtenerMatriz(
            [FromQuery] DateOnly fechaInicio,
            [FromQuery] DateOnly fechaFin) =>
            ToActionResult(await _ln.ObtenerMatrizOcupacionAsync(
                fechaInicio,
                fechaFin,
                anonimizarHuespedes: EsCliente()));

        [HttpPost("cotizar")]
        public async Task<IActionResult> Cotizar([FromBody] CotizacionRequestDTO request)
        {
            if (EsCliente())
            {
                int? miClienteId = ObtenerClienteId();
                if (!miClienteId.HasValue)
                    return AccesoDenegado("Su cuenta de cliente no tiene un perfil de huésped vinculado.");

                if (request.ClienteId.HasValue && request.ClienteId.Value != miClienteId.Value)
                    return AccesoDenegado("Solo puede cotizar utilizando su propio perfil de huésped.");

                request.ClienteId = miClienteId.Value;
            }

            return ToActionResult(await _ln.CotizarAsync(request));
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] CrearReservacionRequestDTO request)
        {
            if (EsCliente())
            {
                int? miClienteId = ObtenerClienteId();
                if (!miClienteId.HasValue)
                    return AccesoDenegado("Su cuenta de cliente no tiene un perfil de huésped vinculado.");

                if (request.ClienteId > 0 && request.ClienteId != miClienteId.Value)
                    return AccesoDenegado("No puede crear reservaciones a nombre de otro huésped.");

                request.ClienteId = miClienteId.Value;
            }

            var res = await _ln.CrearReservacionAsync(request, permitirEfectivo: !EsCliente());
            if (res.Success)
            {
                await NotificarCambiosReservaAsync(
                    accion: "Crear",
                    entidadId: res.Data?.Id,
                    clienteId: res.Data?.ClienteId,
                    resumen: $"Reservación {res.Data?.Codigo} creada");
            }
            return ToActionResult(res);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Modificar(int id, [FromBody] ModificarReservacionRequestDTO request)
        {
            if (EsCliente())
            {
                var denegado = await VerificarPropiedadReservacionAsync(id, "No tiene permisos para modificar esta reservación.");
                if (denegado != null)
                    return denegado;
            }

            var res = await _ln.ModificarReservacionAsync(id, request);
            if (res.Success)
            {
                await NotificarCambiosReservaAsync(
                    accion: "Modificar",
                    entidadId: res.Data?.Id ?? id,
                    clienteId: res.Data?.ClienteId,
                    resumen: $"Reservación {res.Data?.Codigo} modificada");
            }
            return ToActionResult(res);
        }

        [HttpPost("{id:int}/confirmar")]
        [Authorize(Roles = $"{RolUsuarioConst.Administrador},{RolUsuarioConst.Recepcionista}")]
        public async Task<IActionResult> Confirmar(int id)
        {
            var res = await _ln.ConfirmarReservacionAsync(id);
            if (res.Success)
            {
                await NotificarCambiosReservaAsync(
                    accion: "Confirmar",
                    entidadId: res.Data?.Id ?? id,
                    clienteId: res.Data?.ClienteId,
                    resumen: $"Reservación {res.Data?.Codigo} confirmada");
            }
            return ToActionResult(res);
        }

        [HttpPost("{id:int}/cancelar")]
        public async Task<IActionResult> Cancelar(int id, [FromQuery] string? motivo = null)
        {
            if (EsCliente())
            {
                var denegado = await VerificarPropiedadReservacionAsync(id, "No tiene permisos para cancelar esta reservación.");
                if (denegado != null)
                    return denegado;
            }

            var res = await _ln.CancelarReservacionAsync(id, motivo);
            if (res.Success)
            {
                await NotificarCambiosReservaAsync(
                    accion: "Cancelar",
                    entidadId: res.Data?.Id ?? id,
                    clienteId: res.Data?.ClienteId,
                    resumen: $"Reservación {res.Data?.Codigo} cancelada");
            }
            return ToActionResult(res);
        }

        [HttpPost("checkin")]
        [Authorize(Roles = $"{RolUsuarioConst.Administrador},{RolUsuarioConst.Recepcionista}")]
        public async Task<IActionResult> CheckIn([FromBody] CheckInRequestDTO request)
        {
            var res = await _ln.RegistrarCheckInAsync(request);
            if (res.Success)
            {
                await NotificarCambiosReservaAsync(
                    accion: "CheckIn",
                    entidadId: res.Data?.Id ?? request.ReservacionId,
                    clienteId: res.Data?.ClienteId,
                    resumen: $"Check-in registrado para reservación {res.Data?.Codigo}");
            }
            return ToActionResult(res);
        }

        [HttpPost("checkout")]
        [Authorize(Roles = $"{RolUsuarioConst.Administrador},{RolUsuarioConst.Recepcionista}")]
        public async Task<IActionResult> CheckOut([FromBody] CheckOutRequestDTO request)
        {
            var res = await _ln.RegistrarCheckOutAsync(request);
            if (res.Success)
            {
                var reservaRes = await _ln.ObtenerPorIdAsync(request.ReservacionId);
                int? clienteId = reservaRes.Success ? reservaRes.Data?.ClienteId : null;

                await NotificarCambiosReservaAsync(
                    accion: "CheckOut",
                    entidadId: request.ReservacionId,
                    clienteId: clienteId,
                    resumen: $"Check-out registrado para reservación {res.Data?.Codigo}");
            }
            return ToActionResult(res);
        }

        private async Task<IActionResult?> VerificarPropiedadReservacionAsync(int reservacionId, string mensajeDenegado)
        {
            int? miClienteId = ObtenerClienteId();
            if (!miClienteId.HasValue)
                return AccesoDenegado("Su cuenta de cliente no tiene un perfil de huésped vinculado.");

            var reservaRes = await _ln.ObtenerPorIdAsync(reservacionId);
            if (!reservaRes.Success)
                return ToActionResult(reservaRes);

            if (reservaRes.Data == null || reservaRes.Data.ClienteId != miClienteId.Value)
                return AccesoDenegado(mensajeDenegado);

            return null;
        }

        private Task NotificarCambiosReservaAsync(string accion, int? entidadId, int? clienteId, string resumen) =>
            _notificador.NotificarOperacionClienteAsync(
                eventos: [EventosTiempoReal.ReservacionesActualizadas, EventosTiempoReal.HabitacionesActualizadas],
                modulo: "Reservaciones",
                accion: accion,
                entidadId: entidadId,
                clienteId: clienteId,
                resumen: resumen,
                usuario: ObtenerUsername(),
                rol: ObtenerRol(),
                incluirDashboard: true);
    }
}
