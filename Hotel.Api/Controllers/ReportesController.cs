using Hotel.Api.Servicios;
using Hotel.Dominio.Enums;
using Hotel.Dominio.InterfazLN;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Api.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class ReportesController : ApiControllerBase
    {
        private readonly IReporteLN _ln;
        private readonly IRegistroActividadOperativa _registroActividad;

        public ReportesController(IReporteLN ln, IRegistroActividadOperativa registroActividad)
        {
            _ln = ln;
            _registroActividad = registroActividad;
        }

        [HttpGet("dashboard")]
        [Authorize(Roles = $"{RolUsuarioConst.Administrador},{RolUsuarioConst.Recepcionista}")]
        public async Task<IActionResult> Dashboard() =>
            ToActionResult(await _ln.ObtenerDashboardKpisAsync());

        [HttpGet("ocupacion-mensual/{anio:int}")]
        [Authorize(Roles = $"{RolUsuarioConst.Administrador},{RolUsuarioConst.Recepcionista}")]
        public async Task<IActionResult> OcupacionMensual(int anio) =>
            ToActionResult(await _ln.ObtenerResumenMensualAsync(anio));

        [HttpGet("ocupacion-periodo")]
        [Authorize(Roles = $"{RolUsuarioConst.Administrador},{RolUsuarioConst.Recepcionista}")]
        public async Task<IActionResult> OcupacionPeriodo(
            [FromQuery] DateOnly fechaInicio,
            [FromQuery] DateOnly fechaFin) =>
            ToActionResult(await _ln.ObtenerOcupacionPeriodoAsync(fechaInicio, fechaFin));

        [HttpGet("ingresos")]
        [Authorize(Roles = $"{RolUsuarioConst.Administrador},{RolUsuarioConst.Recepcionista}")]
        public async Task<IActionResult> Ingresos(
            [FromQuery] DateOnly fechaInicio,
            [FromQuery] DateOnly fechaFin) =>
            ToActionResult(await _ln.ObtenerReporteIngresosAsync(fechaInicio, fechaFin));

        [HttpGet("platillos-top")]
        [Authorize(Roles = $"{RolUsuarioConst.Administrador},{RolUsuarioConst.Recepcionista}")]
        public async Task<IActionResult> PlatillosTop(
            [FromQuery] int top = 10,
            [FromQuery] DateOnly? fechaInicio = null,
            [FromQuery] DateOnly? fechaFin = null) =>
            ToActionResult(await _ln.ObtenerPlatillosMasSolicitadosAsync(top, fechaInicio, fechaFin));

        [HttpGet("contexto-operativo")]
        public async Task<IActionResult> ContextoOperativo([FromQuery] int maxEventos = 25)
        {
            string rol = ObtenerRol();
            int? clienteId = null;

            if (EsCliente())
            {
                clienteId = ObtenerClienteId();
                if (!clienteId.HasValue)
                    return AccesoDenegado("Su cuenta de cliente no tiene un perfil de huésped vinculado.");
            }

            var recientes = _registroActividad.ObtenerRecientes(
                cantidad: maxEventos,
                clienteId: EsCliente() ? clienteId : null);

            return ToActionResult(await _ln.ObtenerContextoOperativoAsync(rol, clienteId, recientes));
        }
    }
}
