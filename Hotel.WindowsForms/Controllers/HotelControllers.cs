using static System.FormattableString;
using Hotel.Utilitario;
using Hotel.WindowsForms.Models;
using Hotel.WindowsForms.Services;

namespace Hotel.WindowsForms.Controllers
{
    public class HotelAppContext
    {
        public HotelApiClient Api { get; }
        public HotelRealtimeService Realtime { get; }
        public LoginResponseModel? SesionActual { get; private set; }

        public HotelAppContext(string apiBaseUrl)
            : this(new HotelApiClient(apiBaseUrl))
        {
        }

        internal HotelAppContext(HotelApiClient api)
        {
            ArgumentNullException.ThrowIfNull(api);
            Api = api;
            Realtime = new HotelRealtimeService();
        }

        public void IniciarSesion(LoginResponseModel sesion)
        {
            ArgumentNullException.ThrowIfNull(sesion);
            SesionActual = sesion;
            Api.EstablecerToken(sesion.Token);
        }

        public void CerrarSesion()
        {
            SesionActual = null;
            Api.LimpiarToken();
        }
    }

    public class AuthMvcController
    {
        private readonly HotelApiClient _api;
        public AuthMvcController(HotelApiClient api) => _api = api;

        public Task<Result<LoginResponseModel>> LoginAsync(LoginRequestModel req) =>
            _api.PostAsync<LoginResponseModel>("api/auth/login", req);

        public Task<Result<LoginResponseModel>> RegistrarHuespedAsync(RegistroHuespedRequestModel req) =>
            _api.PostAsync<LoginResponseModel>("api/auth/registro", req);

        public Task<Result<List<UsuarioModel>>> ListarUsuariosAsync() =>
            _api.GetAsync<List<UsuarioModel>>("api/auth/usuarios");

        public Task<Result<UsuarioModel>> CrearUsuarioAsync(CrearUsuarioRequestModel req) =>
            _api.PostAsync<UsuarioModel>("api/auth/usuarios", req);

        public Task<Result<UsuarioModel>> CambiarEstadoAsync(int id, bool activo) =>
            _api.PatchAsync<UsuarioModel>(Invariant($"api/auth/usuarios/{id}/estado?activo={activo}"));

        public Task<Result<bool>> EliminarUsuarioAsync(int id) =>
            _api.DeleteAsync<bool>(Invariant($"api/auth/usuarios/{id}"));
    }

    public class HabitacionesMvcController
    {
        private readonly HotelApiClient _api;
        public HabitacionesMvcController(HotelApiClient api) => _api = api;

        public Task<Result<List<TipoHabitacionModel>>> ListarTiposAsync() =>
            _api.GetAsync<List<TipoHabitacionModel>>("api/tiposhabitacion");

        public Task<Result<TipoHabitacionModel>> CrearTipoAsync(TipoHabitacionModel dto) =>
            _api.PostAsync<TipoHabitacionModel>("api/tiposhabitacion", dto);

        public Task<Result<TipoHabitacionModel>> ActualizarTipoAsync(TipoHabitacionModel dto) =>
            _api.PutAsync<TipoHabitacionModel>(Invariant($"api/tiposhabitacion/{dto.Id}"), dto);

        public Task<Result<bool>> EliminarTipoAsync(int id) =>
            _api.DeleteAsync<bool>(Invariant($"api/tiposhabitacion/{id}"));

        public Task<Result<List<HabitacionModel>>> ListarHabitacionesAsync(
            bool soloActivas = false,
            int? tipoHabitacionId = null,
            string? estado = null,
            int? capacidadMinima = null,
            decimal? tarifaMin = null,
            decimal? tarifaMax = null,
            string? ordenarPor = null)
        {
            var qs = new List<string> { Invariant($"soloActivas={soloActivas}") };
            if (tipoHabitacionId.HasValue) qs.Add(Invariant($"tipoHabitacionId={tipoHabitacionId.Value}"));
            if (!string.IsNullOrWhiteSpace(estado)) qs.Add($"estado={Uri.EscapeDataString(estado.Trim())}");
            if (capacidadMinima.HasValue) qs.Add(Invariant($"capacidadMinima={capacidadMinima.Value}"));
            if (tarifaMin.HasValue) qs.Add(Invariant($"tarifaMin={tarifaMin.Value}"));
            if (tarifaMax.HasValue) qs.Add(Invariant($"tarifaMax={tarifaMax.Value}"));
            if (!string.IsNullOrWhiteSpace(ordenarPor)) qs.Add($"ordenarPor={Uri.EscapeDataString(ordenarPor.Trim())}");
            return _api.GetAsync<List<HabitacionModel>>($"api/habitaciones?{string.Join("&", qs)}");
        }

        public Task<Result<HabitacionModel>> CrearHabitacionAsync(HabitacionModel dto) =>
            _api.PostAsync<HabitacionModel>("api/habitaciones", dto);

        public Task<Result<HabitacionModel>> ActualizarHabitacionAsync(HabitacionModel dto) =>
            _api.PutAsync<HabitacionModel>(Invariant($"api/habitaciones/{dto.Id}"), dto);

        public Task<Result<HabitacionModel>> CambiarEstadoAsync(int id, string estado) =>
            _api.PatchAsync<HabitacionModel>(Invariant($"api/habitaciones/{id}/estado?estado={Uri.EscapeDataString(estado.Trim())}"));

        public Task<Result<bool>> DesactivarHabitacionAsync(int id) =>
            _api.DeleteAsync<bool>(Invariant($"api/habitaciones/{id}"));

        public Task<Result<List<HabitacionModel>>> BuscarDisponiblesAsync(
            DateOnly inicio,
            DateOnly fin,
            int huespedes,
            int? tipoId = null,
            decimal? tarifaMin = null,
            decimal? tarifaMax = null)
        {
            var qs = new List<string>
            {
                Invariant($"fechaInicio={inicio:yyyy-MM-dd}"),
                Invariant($"fechaFin={fin:yyyy-MM-dd}"),
                Invariant($"huespedes={huespedes}")
            };
            if (tipoId.HasValue) qs.Add(Invariant($"tipoHabitacionId={tipoId.Value}"));
            if (tarifaMin.HasValue) qs.Add(Invariant($"tarifaMin={tarifaMin.Value}"));
            if (tarifaMax.HasValue) qs.Add(Invariant($"tarifaMax={tarifaMax.Value}"));
            return _api.GetAsync<List<HabitacionModel>>($"api/habitaciones/disponibles?{string.Join("&", qs)}");
        }
    }

    public class ClientesMvcController
    {
        private readonly HotelApiClient _api;
        public ClientesMvcController(HotelApiClient api) => _api = api;

        public Task<Result<List<ClienteModel>>> ListarAsync(string? buscar = null)
        {
            string url = string.IsNullOrWhiteSpace(buscar)
                ? "api/clientes"
                : $"api/clientes?buscar={Uri.EscapeDataString(buscar.Trim())}";
            return _api.GetAsync<List<ClienteModel>>(url);
        }

        public Task<Result<ClienteHistorialModel>> ObtenerHistorialAsync(int id) =>
            _api.GetAsync<ClienteHistorialModel>(Invariant($"api/clientes/{id}/historial"));

        public Task<Result<ClienteModel>> CrearAsync(ClienteModel dto) =>
            _api.PostAsync<ClienteModel>("api/clientes", dto);

        public Task<Result<ClienteModel>> ActualizarAsync(ClienteModel dto) =>
            _api.PutAsync<ClienteModel>(Invariant($"api/clientes/{dto.Id}"), dto);
    }

    public class ReservacionesMvcController
    {
        private readonly HotelApiClient _api;
        public ReservacionesMvcController(HotelApiClient api) => _api = api;

        public Task<Result<List<ReservacionModel>>> BuscarAsync(
            string? buscar = null,
            string? estado = null,
            DateOnly? desde = null,
            DateOnly? hasta = null,
            int? clienteId = null,
            int? habitacionId = null)
        {
            var qs = new List<string>();
            if (!string.IsNullOrWhiteSpace(buscar)) qs.Add($"buscar={Uri.EscapeDataString(buscar.Trim())}");
            if (clienteId.HasValue) qs.Add(Invariant($"clienteId={clienteId.Value}"));
            if (habitacionId.HasValue) qs.Add(Invariant($"habitacionId={habitacionId.Value}"));
            if (!string.IsNullOrWhiteSpace(estado)) qs.Add($"estado={Uri.EscapeDataString(estado.Trim())}");
            if (desde.HasValue) qs.Add(Invariant($"desde={desde.Value:yyyy-MM-dd}"));
            if (hasta.HasValue) qs.Add(Invariant($"hasta={hasta.Value:yyyy-MM-dd}"));
            string url = qs.Count > 0 ? $"api/reservaciones?{string.Join("&", qs)}" : "api/reservaciones";
            return _api.GetAsync<List<ReservacionModel>>(url);
        }

        public Task<Result<CotizacionResponseModel>> CotizarAsync(CotizacionRequestModel req) =>
            _api.PostAsync<CotizacionResponseModel>("api/reservaciones/cotizar", req);

        public Task<Result<ReservacionModel>> CrearAsync(CrearReservacionRequestModel req) =>
            _api.PostAsync<ReservacionModel>("api/reservaciones", req);

        public Task<Result<ReservacionModel>> ModificarAsync(int id, ModificarReservacionRequestModel req) =>
            _api.PutAsync<ReservacionModel>(Invariant($"api/reservaciones/{id}"), req);

        public Task<Result<ReservacionModel>> ConfirmarAsync(int id) =>
            _api.PostAsync<ReservacionModel>(Invariant($"api/reservaciones/{id}/confirmar"));

        public Task<Result<ReservacionModel>> CancelarAsync(int id, string? motivo = null)
        {
            string url = string.IsNullOrWhiteSpace(motivo)
                ? Invariant($"api/reservaciones/{id}/cancelar")
                : Invariant($"api/reservaciones/{id}/cancelar?motivo={Uri.EscapeDataString(motivo.Trim())}");
            return _api.PostAsync<ReservacionModel>(url);
        }

        public Task<Result<ReservacionModel>> CheckInAsync(CheckInRequestModel req) =>
            _api.PostAsync<ReservacionModel>("api/reservaciones/checkin", req);

        public Task<Result<EstadoCuentaModel>> CheckOutAsync(CheckOutRequestModel req) =>
            _api.PostAsync<EstadoCuentaModel>("api/reservaciones/checkout", req);

        public Task<Result<EstadoCuentaModel>> ObtenerEstadoCuentaAsync(int id) =>
            _api.GetAsync<EstadoCuentaModel>(Invariant($"api/reservaciones/{id}/estado-cuenta"));

        public Task<Result<PagoModel>> RegistrarPagoAsync(PagoModel pago) =>
            _api.PostAsync<PagoModel>("api/pagos", pago);

        public Task<Result<ComprobantePagoModel>> ObtenerComprobanteAsync(int pagoId) =>
            _api.GetAsync<ComprobantePagoModel>(Invariant($"api/pagos/{pagoId}/comprobante"));

        public Task<Result<List<MatrizOcupacionHabitacionModel>>> ObtenerMatrizAsync(DateOnly inicio, DateOnly fin) =>
            _api.GetAsync<List<MatrizOcupacionHabitacionModel>>(
                Invariant($"api/reservaciones/matriz-ocupacion?fechaInicio={inicio:yyyy-MM-dd}&fechaFin={fin:yyyy-MM-dd}"));
    }

    public class RestauranteMvcController
    {
        private readonly HotelApiClient _api;
        public RestauranteMvcController(HotelApiClient api) => _api = api;

        public Task<Result<List<CategoriaPlatilloModel>>> ListarCategoriasAsync(bool soloActivas = false) =>
            _api.GetAsync<List<CategoriaPlatilloModel>>(Invariant($"api/restaurante/categorias?soloActivas={soloActivas}"));

        public Task<Result<CategoriaPlatilloModel>> GuardarCategoriaAsync(CategoriaPlatilloModel dto) =>
            _api.PostAsync<CategoriaPlatilloModel>("api/restaurante/categorias", dto);

        public Task<Result<CategoriaPlatilloModel>> ActualizarCategoriaAsync(CategoriaPlatilloModel dto) =>
            _api.PutAsync<CategoriaPlatilloModel>(Invariant($"api/restaurante/categorias/{dto.Id}"), dto);

        public Task<Result<bool>> DesactivarCategoriaAsync(int id) =>
            _api.DeleteAsync<bool>(Invariant($"api/restaurante/categorias/{id}"));

        public Task<Result<List<PlatilloModel>>> ListarPlatillosAsync(int? categoriaId = null, bool soloDisponibles = false)
        {
            string url = Invariant($"api/restaurante/platillos?soloDisponibles={soloDisponibles}");
            if (categoriaId.HasValue) url += Invariant($"&categoriaId={categoriaId.Value}");
            return _api.GetAsync<List<PlatilloModel>>(url);
        }

        public Task<Result<PlatilloModel>> GuardarPlatilloAsync(PlatilloModel dto) =>
            _api.PostAsync<PlatilloModel>("api/restaurante/platillos", dto);

        public Task<Result<PlatilloModel>> ActualizarPlatilloAsync(PlatilloModel dto) =>
            _api.PutAsync<PlatilloModel>(Invariant($"api/restaurante/platillos/{dto.Id}"), dto);

        public Task<Result<bool>> DesactivarPlatilloAsync(int id) =>
            _api.DeleteAsync<bool>(Invariant($"api/restaurante/platillos/{id}"));

        public Task<Result<List<PedidoRestauranteModel>>> ListarPedidosAsync(
            int? reservacionId = null,
            string? estado = null,
            DateOnly? fecha = null,
            int? clienteId = null,
            int? habitacionId = null,
            DateOnly? desde = null,
            DateOnly? hasta = null)
        {
            var qs = new List<string>();
            if (reservacionId.HasValue) qs.Add(Invariant($"reservacionId={reservacionId.Value}"));
            if (!string.IsNullOrWhiteSpace(estado)) qs.Add($"estado={Uri.EscapeDataString(estado.Trim())}");
            if (fecha.HasValue) qs.Add(Invariant($"fecha={fecha.Value:yyyy-MM-dd}"));
            if (clienteId.HasValue) qs.Add(Invariant($"clienteId={clienteId.Value}"));
            if (habitacionId.HasValue) qs.Add(Invariant($"habitacionId={habitacionId.Value}"));
            if (desde.HasValue) qs.Add(Invariant($"desde={desde.Value:yyyy-MM-dd}"));
            if (hasta.HasValue) qs.Add(Invariant($"hasta={hasta.Value:yyyy-MM-dd}"));
            string url = qs.Count > 0 ? $"api/restaurante/pedidos?{string.Join("&", qs)}" : "api/restaurante/pedidos";
            return _api.GetAsync<List<PedidoRestauranteModel>>(url);
        }

        public Task<Result<PedidoRestauranteModel>> CrearPedidoAsync(CrearPedidoRequestModel req) =>
            _api.PostAsync<PedidoRestauranteModel>("api/restaurante/pedidos", req);

        public Task<Result<PedidoRestauranteModel>> ModificarPedidoAsync(int id, ModificarPedidoRequestModel req) =>
            _api.PutAsync<PedidoRestauranteModel>(Invariant($"api/restaurante/pedidos/{id}"), req);

        public Task<Result<PedidoRestauranteModel>> CambiarEstadoPedidoAsync(int id, string estado) =>
            _api.PatchAsync<PedidoRestauranteModel>(Invariant($"api/restaurante/pedidos/{id}/estado?estado={Uri.EscapeDataString(estado.Trim())}"));

        public Task<Result<PedidoRestauranteModel>> CancelarPedidoAsync(int id) =>
            _api.PostAsync<PedidoRestauranteModel>(Invariant($"api/restaurante/pedidos/{id}/cancelar"));
    }

    public class ReportesMvcController
    {
        private readonly HotelApiClient _api;
        public ReportesMvcController(HotelApiClient api) => _api = api;

        public Task<Result<DashboardKpiModel>> ObtenerDashboardAsync() =>
            _api.GetAsync<DashboardKpiModel>("api/reportes/dashboard");

        public Task<Result<List<ResumenMensualOcupacionModel>>> ObtenerOcupacionMensualAsync(int anio) =>
            _api.GetAsync<List<ResumenMensualOcupacionModel>>(Invariant($"api/reportes/ocupacion-mensual/{anio}"));

        public Task<Result<ReporteOcupacionPeriodoModel>> ObtenerOcupacionPeriodoAsync(DateOnly inicio, DateOnly fin) =>
            _api.GetAsync<ReporteOcupacionPeriodoModel>(
                Invariant($"api/reportes/ocupacion-periodo?fechaInicio={inicio:yyyy-MM-dd}&fechaFin={fin:yyyy-MM-dd}"));

        public Task<Result<ReporteIngresosModel>> ObtenerIngresosAsync(DateOnly inicio, DateOnly fin) =>
            _api.GetAsync<ReporteIngresosModel>(
                Invariant($"api/reportes/ingresos?fechaInicio={inicio:yyyy-MM-dd}&fechaFin={fin:yyyy-MM-dd}"));

        public Task<Result<List<PlatilloMasSolicitadoModel>>> ObtenerPlatillosTopAsync(
            int top = 10,
            DateOnly? fechaInicio = null,
            DateOnly? fechaFin = null)
        {
            var qs = new List<string> { Invariant($"top={top}") };
            if (fechaInicio.HasValue) qs.Add(Invariant($"fechaInicio={fechaInicio.Value:yyyy-MM-dd}"));
            if (fechaFin.HasValue) qs.Add(Invariant($"fechaFin={fechaFin.Value:yyyy-MM-dd}"));
            return _api.GetAsync<List<PlatilloMasSolicitadoModel>>($"api/reportes/platillos-top?{string.Join("&", qs)}");
        }

        public Task<Result<ContextoOperativoModel>> ObtenerContextoOperativoAsync(int maxEventos = 25) =>
            _api.GetAsync<ContextoOperativoModel>(Invariant($"api/reportes/contexto-operativo?maxEventos={maxEventos}"));
    }
}
