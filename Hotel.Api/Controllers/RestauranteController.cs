using Hotel.Api.Hubs;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Dominio.Enums;
using Hotel.Dominio.InterfazLN;
using Hotel.Utilitario;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Api.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class RestauranteController : ApiControllerBase
    {
        private readonly IRestauranteLN _ln;
        private readonly IReservacionLN _reservacionLn;
        private readonly INotificadorTiempoReal _notificador;

        public RestauranteController(
            IRestauranteLN ln,
            IReservacionLN reservacionLn,
            INotificadorTiempoReal notificador)
        {
            _ln = ln;
            _reservacionLn = reservacionLn;
            _notificador = notificador;
        }

        [HttpGet("categorias")]
        public async Task<IActionResult> ListarCategorias([FromQuery] bool soloActivas = false) =>
            ToActionResult(await _ln.ListarCategoriasAsync(soloActivas));

        [HttpPost("categorias")]
        [Authorize(Roles = RolUsuarioConst.Administrador)]
        public async Task<IActionResult> GuardarCategoria([FromBody] ETCategoriaPlatillo dto)
        {
            string accion = dto.Id > 0 ? "ActualizarCategoria" : "CrearCategoria";
            var res = await _ln.GuardarCategoriaAsync(dto);
            if (res.Success)
            {
                await _notificador.NotificarCatalogoAsync(
                    evento: EventosTiempoReal.RestauranteActualizado,
                    modulo: "Restaurante",
                    accion: accion,
                    entidadId: res.Data?.Id,
                    resumen: $"Categoría de restaurante guardada: {res.Data?.Nombre}",
                    usuario: ObtenerUsername(),
                    rol: ObtenerRol());
            }
            return ToActionResult(res);
        }

        [HttpPut("categorias/{id:int}")]
        [Authorize(Roles = RolUsuarioConst.Administrador)]
        public async Task<IActionResult> ActualizarCategoria(int id, [FromBody] ETCategoriaPlatillo dto)
        {
            if (id <= 0)
                return BadRequest(Result<object>.Fail("El identificador de la categoría debe ser mayor que cero.", 400));

            dto.Id = id;
            var res = await _ln.GuardarCategoriaAsync(dto);
            if (res.Success)
            {
                await _notificador.NotificarCatalogoAsync(
                    evento: EventosTiempoReal.RestauranteActualizado,
                    modulo: "Restaurante",
                    accion: "ActualizarCategoria",
                    entidadId: res.Data?.Id ?? id,
                    resumen: $"Categoría de restaurante actualizada: {res.Data?.Nombre}",
                    usuario: ObtenerUsername(),
                    rol: ObtenerRol());
            }
            return ToActionResult(res);
        }

        [HttpDelete("categorias/{id:int}")]
        [Authorize(Roles = RolUsuarioConst.Administrador)]
        public async Task<IActionResult> DesactivarCategoria(int id)
        {
            var res = await _ln.DesactivarCategoriaAsync(id);
            if (res.Success)
            {
                await _notificador.NotificarCatalogoAsync(
                    evento: EventosTiempoReal.RestauranteActualizado,
                    modulo: "Restaurante",
                    accion: "DesactivarCategoria",
                    entidadId: id,
                    resumen: $"Categoría de restaurante #{id} desactivada",
                    usuario: ObtenerUsername(),
                    rol: ObtenerRol());
            }
            return ToActionResult(res);
        }

        [HttpGet("platillos")]
        public async Task<IActionResult> ListarPlatillos(
            [FromQuery] int? categoriaId = null,
            [FromQuery] bool soloDisponibles = false) =>
            ToActionResult(await _ln.ListarPlatillosAsync(categoriaId, soloDisponibles));

        [HttpPost("platillos")]
        [Authorize(Roles = RolUsuarioConst.Administrador)]
        public async Task<IActionResult> GuardarPlatillo([FromBody] ETPlatillo dto)
        {
            string accion = dto.Id > 0 ? "ActualizarPlatillo" : "CrearPlatillo";
            var res = await _ln.GuardarPlatilloAsync(dto);
            if (res.Success)
            {
                await _notificador.NotificarCatalogoAsync(
                    evento: EventosTiempoReal.RestauranteActualizado,
                    modulo: "Restaurante",
                    accion: accion,
                    entidadId: res.Data?.Id,
                    resumen: $"Platillo guardado: {res.Data?.Nombre}",
                    usuario: ObtenerUsername(),
                    rol: ObtenerRol());
            }
            return ToActionResult(res);
        }

        [HttpPut("platillos/{id:int}")]
        [Authorize(Roles = RolUsuarioConst.Administrador)]
        public async Task<IActionResult> ActualizarPlatillo(int id, [FromBody] ETPlatillo dto)
        {
            if (id <= 0)
                return BadRequest(Result<object>.Fail("El identificador del platillo debe ser mayor que cero.", 400));

            dto.Id = id;
            var res = await _ln.GuardarPlatilloAsync(dto);
            if (res.Success)
            {
                await _notificador.NotificarCatalogoAsync(
                    evento: EventosTiempoReal.RestauranteActualizado,
                    modulo: "Restaurante",
                    accion: "ActualizarPlatillo",
                    entidadId: res.Data?.Id ?? id,
                    resumen: $"Platillo actualizado: {res.Data?.Nombre}",
                    usuario: ObtenerUsername(),
                    rol: ObtenerRol());
            }
            return ToActionResult(res);
        }

        [HttpDelete("platillos/{id:int}")]
        [Authorize(Roles = RolUsuarioConst.Administrador)]
        public async Task<IActionResult> DesactivarPlatillo(int id)
        {
            var res = await _ln.DesactivarPlatilloAsync(id);
            if (res.Success)
            {
                await _notificador.NotificarCatalogoAsync(
                    evento: EventosTiempoReal.RestauranteActualizado,
                    modulo: "Restaurante",
                    accion: "DesactivarPlatillo",
                    entidadId: id,
                    resumen: $"Platillo #{id} desactivado",
                    usuario: ObtenerUsername(),
                    rol: ObtenerRol());
            }
            return ToActionResult(res);
        }

        [HttpGet("pedidos")]
        public async Task<IActionResult> ListarPedidos(
            [FromQuery] int? reservacionId = null,
            [FromQuery] string? estado = null,
            [FromQuery] DateOnly? fecha = null,
            [FromQuery] int? clienteId = null,
            [FromQuery] int? habitacionId = null,
            [FromQuery] DateOnly? desde = null,
            [FromQuery] DateOnly? hasta = null)
        {
            if (EsCliente())
            {
                int? miClienteId = ObtenerClienteId();
                if (!miClienteId.HasValue)
                    return AccesoDenegado("Su cuenta de cliente no tiene un perfil de huésped vinculado.");

                if (reservacionId.HasValue)
                {
                    var denegado = await VerificarPropiedadReservacionAsync(
                        reservacionId.Value,
                        "No tiene permisos para consultar pedidos de otra reservación.");
                    if (denegado != null)
                        return denegado;
                }

                clienteId = miClienteId.Value;
            }

            return ToActionResult(await _ln.ListarPedidosAsync(
                reservacionId,
                estado,
                fecha,
                clienteId,
                habitacionId,
                desde,
                hasta));
        }

        [HttpGet("pedidos/{id:int}")]
        public async Task<IActionResult> ObtenerPedido(int id)
        {
            if (EsCliente() && !ObtenerClienteId().HasValue)
                return AccesoDenegado("Su cuenta de cliente no tiene un perfil de huésped vinculado.");

            var res = await _ln.ObtenerPedidoPorIdAsync(id);
            if (!res.Success)
                return ToActionResult(res);

            if (EsCliente() && res.Data != null)
            {
                var denegado = await VerificarPropiedadReservacionAsync(
                    res.Data.ReservacionId,
                    "No tiene permisos para consultar este pedido de restaurante.");
                if (denegado != null)
                    return denegado;
            }

            return ToActionResult(res);
        }

        [HttpPost("pedidos")]
        public async Task<IActionResult> CrearPedido([FromBody] CrearPedidoRestauranteRequestDTO request)
        {
            int? clienteIdNotificacion = null;

            if (EsCliente())
            {
                var denegado = await VerificarPropiedadReservacionAsync(
                    request.ReservacionId,
                    "No puede registrar pedidos sobre la reservación de otro huésped.");
                if (denegado != null)
                    return denegado;

                clienteIdNotificacion = ObtenerClienteId();
            }

            var res = await _ln.CrearPedidoAsync(request);
            if (res.Success)
            {
                clienteIdNotificacion ??= await ResolverClienteIdReservaAsync(request.ReservacionId);
                await NotificarOperacionPedidoAsync(
                    accion: "CrearPedido",
                    entidadId: res.Data?.Id,
                    clienteId: clienteIdNotificacion,
                    resumen: $"Pedido de restaurante #{res.Data?.Id} creado");
            }
            return ToActionResult(res);
        }

        [HttpPut("pedidos/{id:int}")]
        public async Task<IActionResult> ModificarPedido(int id, [FromBody] ModificarPedidoRestauranteRequestDTO request)
        {
            int? clienteIdNotificacion = null;

            if (EsCliente())
            {
                var pedidoRes = await _ln.ObtenerPedidoPorIdAsync(id);
                if (!pedidoRes.Success)
                    return ToActionResult(pedidoRes);

                var denegado = await VerificarPropiedadReservacionAsync(
                    pedidoRes.Data!.ReservacionId,
                    "No tiene permisos para modificar este pedido de restaurante.");
                if (denegado != null)
                    return denegado;

                clienteIdNotificacion = ObtenerClienteId();
            }

            var res = await _ln.ModificarPedidoAsync(id, request);
            if (res.Success)
            {
                if (!clienteIdNotificacion.HasValue && res.Data != null)
                    clienteIdNotificacion = await ResolverClienteIdReservaAsync(res.Data.ReservacionId);

                await NotificarOperacionPedidoAsync(
                    accion: "ModificarPedido",
                    entidadId: res.Data?.Id ?? id,
                    clienteId: clienteIdNotificacion,
                    resumen: $"Pedido de restaurante #{res.Data?.Id ?? id} modificado");
            }
            return ToActionResult(res);
        }

        [HttpPatch("pedidos/{id:int}/estado")]
        [Authorize(Roles = $"{RolUsuarioConst.Administrador},{RolUsuarioConst.Recepcionista}")]
        public async Task<IActionResult> CambiarEstadoPedido(int id, [FromQuery] string estado)
        {
            var res = await _ln.CambiarEstadoPedidoAsync(id, estado);
            if (res.Success)
            {
                int? clienteId = res.Data != null
                    ? await ResolverClienteIdReservaAsync(res.Data.ReservacionId)
                    : null;

                await NotificarOperacionPedidoAsync(
                    accion: "CambiarEstadoPedido",
                    entidadId: res.Data?.Id ?? id,
                    clienteId: clienteId,
                    resumen: $"Pedido de restaurante #{res.Data?.Id ?? id} cambió a estado {res.Data?.EstadoPedido}");
            }
            return ToActionResult(res);
        }

        [HttpPost("pedidos/{id:int}/cancelar")]
        public async Task<IActionResult> CancelarPedido(int id)
        {
            int? clienteIdNotificacion = null;

            if (EsCliente())
            {
                var pedidoRes = await _ln.ObtenerPedidoPorIdAsync(id);
                if (!pedidoRes.Success)
                    return ToActionResult(pedidoRes);

                var denegado = await VerificarPropiedadReservacionAsync(
                    pedidoRes.Data!.ReservacionId,
                    "No tiene permisos para cancelar este pedido de restaurante.");
                if (denegado != null)
                    return denegado;

                clienteIdNotificacion = ObtenerClienteId();
            }

            var res = await _ln.CancelarPedidoAsync(id);
            if (res.Success)
            {
                if (!clienteIdNotificacion.HasValue && res.Data != null)
                    clienteIdNotificacion = await ResolverClienteIdReservaAsync(res.Data.ReservacionId);

                await NotificarOperacionPedidoAsync(
                    accion: "CancelarPedido",
                    entidadId: res.Data?.Id ?? id,
                    clienteId: clienteIdNotificacion,
                    resumen: $"Pedido de restaurante #{res.Data?.Id ?? id} cancelado");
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

        private async Task<int?> ResolverClienteIdReservaAsync(int reservacionId)
        {
            var reservaRes = await _reservacionLn.ObtenerPorIdAsync(reservacionId);
            return reservaRes.Success ? reservaRes.Data?.ClienteId : null;
        }

        private Task NotificarOperacionPedidoAsync(string accion, int? entidadId, int? clienteId, string resumen) =>
            _notificador.NotificarOperacionClienteAsync(
                eventos: [EventosTiempoReal.RestauranteActualizado],
                modulo: "Restaurante",
                accion: accion,
                entidadId: entidadId,
                clienteId: clienteId,
                resumen: resumen,
                usuario: ObtenerUsername(),
                rol: ObtenerRol(),
                incluirDashboard: true);
    }
}
