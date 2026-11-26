using Hotel.Api.Hubs;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Dominio.Enums;
using Hotel.Dominio.InterfazLN;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Api.Controllers
{
    [Route("api/[controller]")]
    [Authorize(Roles = RolesAutenticados)]
    public class TiposHabitacionController : ApiControllerBase
    {
        private readonly ITipoHabitacionLN _ln;
        private readonly INotificadorTiempoReal _notificador;

        public TiposHabitacionController(ITipoHabitacionLN ln, INotificadorTiempoReal notificador)
        {
            _ln = ln;
            _notificador = notificador;
        }

        [HttpGet]
        public async Task<IActionResult> Listar() => ToActionResult(await _ln.ListarAsync());

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Obtener(int id) => ToActionResult(await _ln.ObtenerPorIdAsync(id));

        [HttpPost]
        [Authorize(Roles = RolUsuarioConst.Administrador)]
        public async Task<IActionResult> Crear([FromBody] ETTipoHabitacion dto)
        {
            var res = await _ln.InsertarAsync(dto);
            if (res.Success)
            {
                await _notificador.NotificarCatalogoAsync(
                    evento: EventosTiempoReal.HabitacionesActualizadas,
                    modulo: "TiposHabitacion",
                    accion: "Crear",
                    entidadId: res.Data?.Id,
                    resumen: $"Tipo de habitación creado: {res.Data?.Nombre}",
                    usuario: ObtenerUsername(),
                    rol: ObtenerRol());
            }
            return ToActionResult(res);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = RolUsuarioConst.Administrador)]
        public async Task<IActionResult> Actualizar(int id, [FromBody] ETTipoHabitacion dto)
        {
            dto.Id = id;
            var res = await _ln.ModificarAsync(dto);
            if (res.Success)
            {
                await _notificador.NotificarCatalogoAsync(
                    evento: EventosTiempoReal.HabitacionesActualizadas,
                    modulo: "TiposHabitacion",
                    accion: "Actualizar",
                    entidadId: res.Data?.Id ?? id,
                    resumen: $"Tipo de habitación actualizado: {res.Data?.Nombre}",
                    usuario: ObtenerUsername(),
                    rol: ObtenerRol());
            }
            return ToActionResult(res);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = RolUsuarioConst.Administrador)]
        public async Task<IActionResult> Eliminar(int id)
        {
            var res = await _ln.EliminarAsync(id);
            if (res.Success)
            {
                await _notificador.NotificarCatalogoAsync(
                    evento: EventosTiempoReal.HabitacionesActualizadas,
                    modulo: "TiposHabitacion",
                    accion: "Eliminar",
                    entidadId: id,
                    resumen: $"Tipo de habitación #{id} eliminado",
                    usuario: ObtenerUsername(),
                    rol: ObtenerRol());
            }
            return ToActionResult(res);
        }
    }
}
