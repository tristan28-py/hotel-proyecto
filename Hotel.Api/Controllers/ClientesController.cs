using Hotel.Dominio.EntidadesTipadas;
using Hotel.Dominio.Enums;
using Hotel.Dominio.InterfazLN;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Api.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class ClientesController : ApiControllerBase
    {
        private readonly IClienteLN _ln;

        public ClientesController(IClienteLN ln)
        {
            _ln = ln;
        }

        [HttpGet]
        [Authorize(Roles = $"{RolUsuarioConst.Administrador},{RolUsuarioConst.Recepcionista}")]
        public async Task<IActionResult> Listar([FromQuery] string? buscar = null)
        {
            var res = string.IsNullOrWhiteSpace(buscar)
                ? await _ln.ListarAsync()
                : await _ln.BuscarAsync(buscar);
            return ToActionResult(res);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Obtener(int id)
        {
            if (EsCliente())
            {
                int? miClienteId = ObtenerClienteId();
                if (!miClienteId.HasValue || miClienteId.Value != id)
                    return AccesoDenegado("Solo puede consultar su propio perfil de huésped.");
            }

            return ToActionResult(await _ln.ObtenerPorIdAsync(id));
        }

        [HttpGet("{id:int}/historial")]
        public async Task<IActionResult> ObtenerHistorial(int id)
        {
            if (EsCliente())
            {
                int? miClienteId = ObtenerClienteId();
                if (!miClienteId.HasValue || miClienteId.Value != id)
                    return AccesoDenegado("Solo puede consultar su propio historial de estadías.");
            }

            return ToActionResult(await _ln.ObtenerHistorialAsync(id));
        }

        [HttpPost]
        [Authorize(Roles = $"{RolUsuarioConst.Administrador},{RolUsuarioConst.Recepcionista}")]
        public async Task<IActionResult> Crear([FromBody] ETCliente dto) =>
            ToActionResult(await _ln.InsertarAsync(dto));

        [HttpPut("{id:int}")]
        [Authorize(Roles = $"{RolUsuarioConst.Administrador},{RolUsuarioConst.Recepcionista}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] ETCliente dto)
        {
            dto.Id = id;
            return ToActionResult(await _ln.ModificarAsync(dto));
        }
    }
}
