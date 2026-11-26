using System.Globalization;
using System.Security.Claims;
using Hotel.Dominio.Enums;
using Hotel.Utilitario;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Hotel.Api.Controllers
{
    [ApiController]
    public abstract class ApiControllerBase : ControllerBase
    {
        protected const string RolesAutenticados =
            $"{RolUsuarioConst.Administrador},{RolUsuarioConst.Recepcionista},{RolUsuarioConst.Cliente}";

        protected const string RolesStaff =
            $"{RolUsuarioConst.Administrador},{RolUsuarioConst.Recepcionista}";

        protected IActionResult ToActionResult<T>(Result<T> result)
        {
            if (result.Success)
            {
                return result.StatusCode == StatusCodes.Status201Created
                    ? StatusCode(StatusCodes.Status201Created, result)
                    : Ok(result);
            }

            return result.StatusCode switch
            {
                StatusCodes.Status401Unauthorized => Unauthorized(result),
                StatusCodes.Status403Forbidden => StatusCode(StatusCodes.Status403Forbidden, result),
                StatusCodes.Status404NotFound => NotFound(result),
                StatusCodes.Status409Conflict => Conflict(result),
                StatusCodes.Status422UnprocessableEntity => UnprocessableEntity(result),
                StatusCodes.Status500InternalServerError => StatusCode(StatusCodes.Status500InternalServerError, result),
                _ => BadRequest(result)
            };
        }

        protected IActionResult AccesoDenegado(string mensaje = "No tiene permisos para acceder a este recurso.") =>
            StatusCode(StatusCodes.Status403Forbidden, Result<object>.Fail(mensaje, StatusCodes.Status403Forbidden));

        protected int? ObtenerUsuarioId()
        {
            string? valor = User?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                ?? User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            return int.TryParse(valor, NumberStyles.Integer, CultureInfo.InvariantCulture, out int id) && id > 0
                ? id
                : null;
        }

        protected string? ObtenerUsername()
        {
            return User?.FindFirst(JwtRegisteredClaimNames.UniqueName)?.Value
                ?? User?.FindFirst(ClaimTypes.Name)?.Value
                ?? User?.Identity?.Name;
        }

        protected string ObtenerRol()
        {
            return User?.FindFirst("role")?.Value
                ?? User?.FindFirst(ClaimTypes.Role)?.Value
                ?? string.Empty;
        }

        protected int? ObtenerClienteId()
        {
            string? valor = User?.FindFirst("cliente_id")?.Value;
            return int.TryParse(valor, NumberStyles.Integer, CultureInfo.InvariantCulture, out int clienteId) && clienteId > 0
                ? clienteId
                : null;
        }

        protected bool EsStaff()
        {
            string rol = ObtenerRol();
            return string.Equals(rol, RolUsuarioConst.Administrador, StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(rol, RolUsuarioConst.Recepcionista, StringComparison.OrdinalIgnoreCase);
        }

        protected bool EsCliente() =>
            string.Equals(ObtenerRol(), RolUsuarioConst.Cliente, StringComparison.OrdinalIgnoreCase);
    }
}
