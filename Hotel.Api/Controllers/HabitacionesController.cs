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
    public class HabitacionesController : ApiControllerBase
    {
        private readonly IHabitacionLN _ln;
        private readonly INotificadorTiempoReal _notificador;

        public HabitacionesController(IHabitacionLN ln, INotificadorTiempoReal notificador)
        {
            _ln = ln;
            _notificador = notificador;
        }

        [HttpGet]
        public async Task<IActionResult> Listar(
            [FromQuery] bool soloActivas = false,
            [FromQuery] int? tipoHabitacionId = null,
            [FromQuery] string? estado = null,
            [FromQuery] int? capacidadMinima = null,
            [FromQuery] decimal? tarifaMin = null,
            [FromQuery] decimal? tarifaMax = null,
            [FromQuery] string? ordenarPor = null) =>
            ToActionResult(await _ln.ListarAsync(
                soloActivas,
                tipoHabitacionId,
                estado,
                capacidadMinima,
                tarifaMin,
                tarifaMax,
                ordenarPor));

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Obtener(int id) =>
            ToActionResult(await _ln.ObtenerPorIdAsync(id));

        [HttpGet("disponibles")]
        public async Task<IActionResult> BuscarDisponibles(
            [FromQuery] DateOnly fechaInicio,
            [FromQuery] DateOnly fechaFin,
            [FromQuery] int huespedes = 1,
            [FromQuery] int? tipoHabitacionId = null,
            [FromQuery] decimal? tarifaMin = null,
            [FromQuery] decimal? tarifaMax = null) =>
            ToActionResult(await _ln.BuscarDisponiblesAsync(
                fechaInicio,
                fechaFin,
                huespedes,
                tipoHabitacionId,
                tarifaMin,
                tarifaMax));

        [HttpPost]
        [Authorize(Roles = RolUsuarioConst.Administrador)]
        public async Task<IActionResult> Crear([FromBody] ETHabitacion dto)
        {
            var res = await _ln.InsertarAsync(dto);
            if (res.Success)
            {
                await _notificador.NotificarCatalogoAsync(
                    evento: EventosTiempoReal.HabitacionesActualizadas,
                    modulo: "Habitaciones",
                    accion: "Crear",
                    entidadId: res.Data?.Id,
                    resumen: $"Habitación {res.Data?.Numero} creada",
                    usuario: ObtenerUsername(),
                    rol: ObtenerRol(),
                    incluirDashboard: true);
            }
            return ToActionResult(res);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = RolUsuarioConst.Administrador)]
        public async Task<IActionResult> Actualizar(int id, [FromBody] ETHabitacion dto)
        {
            dto.Id = id;
            var res = await _ln.ModificarAsync(dto);
            if (res.Success)
            {
                await _notificador.NotificarCatalogoAsync(
                    evento: EventosTiempoReal.HabitacionesActualizadas,
                    modulo: "Habitaciones",
                    accion: "Actualizar",
                    entidadId: res.Data?.Id ?? id,
                    resumen: $"Habitación {res.Data?.Numero} actualizada",
                    usuario: ObtenerUsername(),
                    rol: ObtenerRol(),
                    incluirDashboard: true);
            }
            return ToActionResult(res);
        }

        [HttpPatch("{id:int}/estado")]
        [Authorize(Roles = $"{RolUsuarioConst.Administrador},{RolUsuarioConst.Recepcionista}")]
        public async Task<IActionResult> CambiarEstado(int id, [FromQuery] string estado)
        {
            var res = await _ln.CambiarEstadoOperativoAsync(id, estado);
            if (res.Success)
            {
                await _notificador.NotificarCatalogoAsync(
                    evento: EventosTiempoReal.HabitacionesActualizadas,
                    modulo: "Habitaciones",
                    accion: "CambiarEstado",
                    entidadId: res.Data?.Id ?? id,
                    resumen: $"Habitación {res.Data?.Numero} cambió a estado {res.Data?.EstadoOperativo}",
                    usuario: ObtenerUsername(),
                    rol: ObtenerRol(),
                    incluirDashboard: true);
            }
            return ToActionResult(res);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = RolUsuarioConst.Administrador)]
        public async Task<IActionResult> Desactivar(int id)
        {
            var res = await _ln.DesactivarAsync(id);
            if (res.Success)
            {
                await _notificador.NotificarCatalogoAsync(
                    evento: EventosTiempoReal.HabitacionesActualizadas,
                    modulo: "Habitaciones",
                    accion: "Desactivar",
                    entidadId: id,
                    resumen: $"Habitación #{id} desactivada",
                    usuario: ObtenerUsername(),
                    rol: ObtenerRol(),
                    incluirDashboard: true);
            }
            return ToActionResult(res);
        }
    }
}
