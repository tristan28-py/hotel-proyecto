using Hotel.Dominio.EntidadesTipadas;
using Hotel.Utilitario;

namespace Hotel.Dominio.InterfazLN
{
    public interface ITipoHabitacionLN
    {
        Task<Result<IEnumerable<ETTipoHabitacion>>> ListarAsync();
        Task<Result<ETTipoHabitacion>> ObtenerPorIdAsync(int id);
        Task<Result<ETTipoHabitacion>> InsertarAsync(ETTipoHabitacion dto);
        Task<Result<ETTipoHabitacion>> ModificarAsync(ETTipoHabitacion dto);
        Task<Result<bool>> EliminarAsync(int id);
    }

    public interface IHabitacionLN
    {
        Task<Result<IEnumerable<ETHabitacion>>> ListarAsync(
            bool soloActivas = false,
            int? tipoHabitacionId = null,
            string? estado = null,
            int? capacidadMinima = null,
            decimal? tarifaMin = null,
            decimal? tarifaMax = null,
            string? ordenarPor = null);
        Task<Result<ETHabitacion>> ObtenerPorIdAsync(int id);
        Task<Result<ETHabitacion>> InsertarAsync(ETHabitacion dto);
        Task<Result<ETHabitacion>> ModificarAsync(ETHabitacion dto);
        Task<Result<ETHabitacion>> CambiarEstadoOperativoAsync(int id, string nuevoEstado);
        Task<Result<bool>> DesactivarAsync(int id);
        Task<Result<IEnumerable<ETHabitacion>>> BuscarDisponiblesAsync(
            DateOnly fechaInicio,
            DateOnly fechaFin,
            int cantidadHuespedes,
            int? tipoHabitacionId = null,
            decimal? tarifaMin = null,
            decimal? tarifaMax = null);
    }

    public interface IClienteLN
    {
        Task<Result<IEnumerable<ETCliente>>> ListarAsync();
        Task<Result<IEnumerable<ETCliente>>> BuscarAsync(string termino);
        Task<Result<ETCliente>> ObtenerPorIdAsync(int id);
        Task<Result<ClienteHistorialDTO>> ObtenerHistorialAsync(int id);
        Task<Result<ETCliente>> InsertarAsync(ETCliente dto);
        Task<Result<ETCliente>> ModificarAsync(ETCliente dto);
    }

    public interface IReservacionLN
    {
        Task<Result<IEnumerable<ETReservacion>>> BuscarAsync(
            string? codigoODocumento = null,
            int? clienteId = null,
            int? habitacionId = null,
            string? estado = null,
            DateOnly? desde = null,
            DateOnly? hasta = null);
        Task<Result<ETReservacion>> ObtenerPorIdAsync(int id);
        Task<Result<ETReservacion>> ObtenerPorCodigoAsync(string codigo);
        Task<Result<CotizacionResponseDTO>> CotizarAsync(CotizacionRequestDTO request);
        Task<Result<ETReservacion>> CrearReservacionAsync(CrearReservacionRequestDTO request, bool permitirEfectivo = true);
        Task<Result<ETReservacion>> ModificarReservacionAsync(int reservacionId, ModificarReservacionRequestDTO request);
        Task<Result<ETReservacion>> ConfirmarReservacionAsync(int reservacionId);
        Task<Result<ETReservacion>> CancelarReservacionAsync(int reservacionId, string? motivo = null);
        Task<Result<ETReservacion>> RegistrarCheckInAsync(CheckInRequestDTO request);
        Task<Result<EstadoCuentaReservacionDTO>> RegistrarCheckOutAsync(CheckOutRequestDTO request);
        Task<Result<EstadoCuentaReservacionDTO>> ObtenerEstadoCuentaAsync(int reservacionId);
        Task<Result<IEnumerable<MatrizOcupacionHabitacionDTO>>> ObtenerMatrizOcupacionAsync(
            DateOnly fechaInicio,
            DateOnly fechaFin,
            bool anonimizarHuespedes = false);
    }

    public interface IPagoLN
    {
        Task<Result<IEnumerable<ETPago>>> ListarPorReservacionAsync(int reservacionId);
        Task<Result<ETPago>> RegistrarPagoAsync(ETPago dto, bool permitirEfectivo = true);
        Task<Result<ComprobantePagoDTO>> ObtenerComprobanteAsync(int pagoId);
    }

    public interface IRestauranteLN
    {
        Task<Result<IEnumerable<ETCategoriaPlatillo>>> ListarCategoriasAsync(bool soloActivas = false);
        Task<Result<ETCategoriaPlatillo>> GuardarCategoriaAsync(ETCategoriaPlatillo dto);
        Task<Result<bool>> DesactivarCategoriaAsync(int id);

        Task<Result<IEnumerable<ETPlatillo>>> ListarPlatillosAsync(int? categoriaId = null, bool soloDisponibles = false);
        Task<Result<ETPlatillo>> GuardarPlatilloAsync(ETPlatillo dto);
        Task<Result<bool>> DesactivarPlatilloAsync(int id);

        Task<Result<ETPedidoRestaurante>> ObtenerPedidoPorIdAsync(int pedidoId);
        Task<Result<IEnumerable<ETPedidoRestaurante>>> ListarPedidosAsync(
            int? reservacionId = null,
            string? estado = null,
            DateOnly? fecha = null,
            int? clienteId = null,
            int? habitacionId = null,
            DateOnly? desde = null,
            DateOnly? hasta = null);
        Task<Result<ETPedidoRestaurante>> CrearPedidoAsync(CrearPedidoRestauranteRequestDTO request);
        Task<Result<ETPedidoRestaurante>> ModificarPedidoAsync(int pedidoId, ModificarPedidoRestauranteRequestDTO request);
        Task<Result<ETPedidoRestaurante>> CambiarEstadoPedidoAsync(int pedidoId, string nuevoEstado);
        Task<Result<ETPedidoRestaurante>> CancelarPedidoAsync(int pedidoId);
    }

    public interface IReporteLN
    {
        Task<Result<DashboardKpiDTO>> ObtenerDashboardKpisAsync();
        Task<Result<ReporteOcupacionPeriodoDTO>> ObtenerOcupacionPeriodoAsync(DateOnly fechaInicio, DateOnly fechaFin);
        Task<Result<IEnumerable<ResumenMensualOcupacionDTO>>> ObtenerResumenMensualAsync(int anio);
        Task<Result<ReporteIngresosDTO>> ObtenerReporteIngresosAsync(DateOnly fechaInicio, DateOnly fechaFin);
        Task<Result<IEnumerable<PlatilloMasSolicitadoDTO>>> ObtenerPlatillosMasSolicitadosAsync(
            int top = 10,
            DateOnly? fechaInicio = null,
            DateOnly? fechaFin = null);
        Task<Result<ContextoOperativoDTO>> ObtenerContextoOperativoAsync(
            string rol,
            int? clienteId,
            IEnumerable<EventoOperativoDTO> eventosRecientes);
    }

    public interface IAuthLN
    {
        Task<Result<LoginResponseDTO>> LoginAsync(LoginRequestDTO request);
        Task<Result<LoginResponseDTO>> RegistrarHuespedAsync(RegistroHuespedRequestDTO request);
        Task<Result<IEnumerable<ETUsuario>>> ListarUsuariosAsync();
        Task<Result<ETUsuario>> CrearUsuarioAsync(CrearUsuarioRequestDTO request);
        Task<Result<ETUsuario>> CambiarEstadoAsync(int usuarioId, bool activo, int? actorUsuarioId = null);
        Task<Result<bool>> EliminarUsuarioAsync(int usuarioId, int? actorUsuarioId = null);
        Task<bool> EsUsuarioActivoAsync(int usuarioId);
    }
}
