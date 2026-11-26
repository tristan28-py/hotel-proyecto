using Hotel.Dominio.InterfazAD;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class HealthController : ControllerBase
    {
        private readonly IUnidadTrabajoEF _uow;

        public HealthController(IUnidadTrabajoEF uow)
        {
            _uow = uow;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            bool dbOk = await _uow.PuedeConectarAsync();
            return Ok(new
            {
                Servicio = "Hotel.Api",
                Estado = dbOk ? "Saludable" : "SinConexionBD",
                BaseDatosConectada = dbOk,
                FechaUtc = DateTime.UtcNow
            });
        }
    }
}
