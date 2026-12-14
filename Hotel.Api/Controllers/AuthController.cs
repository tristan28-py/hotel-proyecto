using Hotel.Api.Servicios;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Dominio.Enums;
using Hotel.Dominio.InterfazLN;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Api.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class AuthController : ApiControllerBase
    {
        private readonly IAuthLN _ln;
        private readonly IJwtTokenService _jwtTokenService;

        public AuthController(IAuthLN ln, IJwtTokenService jwtTokenService)
        {
            _ln = ln;
            _jwtTokenService = jwtTokenService;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginRequestDTO request)
        {
            var res = await _ln.LoginAsync(request);
            if (res.Success && res.Data != null)
            {
                var (token, expiraUtc) = _jwtTokenService.GenerarToken(res.Data);
                res.Data.Token = token;
                res.Data.ExpiraUtc = expiraUtc;
            }
            return ToActionResult(res);
        }

        [HttpPost("registro")]
        [AllowAnonymous]
        public async Task<IActionResult> Registro([FromBody] RegistroHuespedRequestDTO request)
        {
            var res = await _ln.RegistrarHuespedAsync(request);
            if (res.Success && res.Data != null)
            {
                var (token, expiraUtc) = _jwtTokenService.GenerarToken(res.Data);
                res.Data.Token = token;
                res.Data.ExpiraUtc = expiraUtc;
            }
            return ToActionResult(res);
        }

        [HttpGet("usuarios")]
        [Authorize(Roles = RolUsuarioConst.Administrador)]
        public async Task<IActionResult> ListarUsuarios() =>
            ToActionResult(await _ln.ListarUsuariosAsync());

        [HttpPost("usuarios")]
        [Authorize(Roles = RolUsuarioConst.Administrador)]
        public async Task<IActionResult> CrearUsuario([FromBody] CrearUsuarioRequestDTO request) =>
            ToActionResult(await _ln.CrearUsuarioAsync(request));

        [HttpPatch("usuarios/{id:int}/estado")]
        [Authorize(Roles = RolUsuarioConst.Administrador)]
        public async Task<IActionResult> CambiarEstado(int id, [FromQuery] bool activo) =>
            ToActionResult(await _ln.CambiarEstadoAsync(id, activo, ObtenerUsuarioId()));

        [HttpDelete("usuarios/{id:int}")]
        [Authorize(Roles = RolUsuarioConst.Administrador)]
        public async Task<IActionResult> EliminarUsuario(int id) =>
            ToActionResult(await _ln.EliminarUsuarioAsync(id, ObtenerUsuarioId()));
    }
}
