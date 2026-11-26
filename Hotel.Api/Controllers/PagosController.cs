using System.Globalization;
using Hotel.Api.Hubs;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Dominio.InterfazLN;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Api.Controllers
{
    [Route("api/[controller]")]
    [Authorize(Roles = RolesAutenticados)]
    public class PagosController : ApiControllerBase
    {
        private readonly IPagoLN _ln;
        private readonly IReservacionLN _reservacionLn;
        private readonly INotificadorTiempoReal _notificador;

        public PagosController(
            IPagoLN ln,
            IReservacionLN reservacionLn,
            INotificadorTiempoReal notificador)
        {
            _ln = ln;
            _reservacionLn = reservacionLn;
            _notificador = notificador;
        }

        [HttpGet("reservacion/{reservacionId:int}")]
        public async Task<IActionResult> ListarPorReservacion(int reservacionId)
        {
            if (!EsStaff())
            {
                var denegado = await VerificarPropiedadReservacionAsync(
                    reservacionId,
                    "No tiene permisos para consultar los pagos de esta reservación.");
                if (denegado != null)
                    return denegado;
            }

            return ToActionResult(await _ln.ListarPorReservacionAsync(reservacionId));
        }

        [HttpGet("{id:int}/comprobante")]
        public async Task<IActionResult> ObtenerComprobante(int id)
        {
            if (!EsStaff() && !ObtenerClienteId().HasValue)
                return AccesoDenegado("Su cuenta de cliente no tiene un perfil de huésped vinculado.");

            var res = await _ln.ObtenerComprobanteAsync(id);
            if (!res.Success)
                return ToActionResult(res);

            if (!EsStaff() && res.Data != null)
            {
                var denegado = await VerificarPropiedadReservacionAsync(
                    res.Data.ReservacionId,
                    "No tiene permisos para consultar este comprobante de pago.");
                if (denegado != null)
                    return denegado;
            }

            return ToActionResult(res);
        }

        [HttpPost]
        public async Task<IActionResult> Registrar([FromBody] ETPago dto)
        {
            int? clienteIdNotificacion = null;
            bool esStaff = EsStaff();

            if (!esStaff)
            {
                var denegado = await VerificarPropiedadReservacionAsync(
                    dto.ReservacionId,
                    "No puede registrar pagos sobre la reservación de otro huésped.");
                if (denegado != null)
                    return denegado;

                clienteIdNotificacion = ObtenerClienteId();
            }

            var res = await _ln.RegistrarPagoAsync(dto, permitirEfectivo: esStaff);
            if (res.Success)
            {
                if (!clienteIdNotificacion.HasValue)
                {
                    var reservaRes = await _reservacionLn.ObtenerPorIdAsync(dto.ReservacionId);
                    clienteIdNotificacion = reservaRes.Success ? reservaRes.Data?.ClienteId : null;
                }

                string montoFormateado = res.Data != null
                    ? res.Data.Monto.ToString("0.00", CultureInfo.InvariantCulture)
                    : "0.00";

                await _notificador.NotificarOperacionClienteAsync(
                    eventos: [EventosTiempoReal.ReservacionesActualizadas, EventosTiempoReal.HabitacionesActualizadas],
                    modulo: "Pagos",
                    accion: "RegistrarPago",
                    entidadId: res.Data?.Id,
                    clienteId: clienteIdNotificacion,
                    resumen: $"Pago registrado por {montoFormateado} ({res.Data?.MetodoPago})",
                    usuario: ObtenerUsername(),
                    rol: ObtenerRol(),
                    incluirDashboard: true);
            }

            return ToActionResult(res);
        }

        private async Task<IActionResult?> VerificarPropiedadReservacionAsync(int reservacionId, string mensajeDenegado)
        {
            int? miClienteId = ObtenerClienteId();
            if (!miClienteId.HasValue)
                return AccesoDenegado("Su cuenta de cliente no tiene un perfil de huésped vinculado.");

            var reservaRes = await _reservacionLn.ObtenerPorIdAsync(reservacionId);
            if (!reservaRes.Success)
                return ToActionResult(reservaRes);

            if (reservaRes.Data == null || reservaRes.Data.ClienteId != miClienteId.Value)
                return AccesoDenegado(mensajeDenegado);

            return null;
        }
    }
}
