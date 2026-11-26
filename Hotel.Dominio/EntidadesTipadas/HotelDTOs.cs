namespace Hotel.Dominio.EntidadesTipadas
{
    public class CotizacionRequestDTO
    {
        public int HabitacionId { get; set; }
        public int? ClienteId { get; set; }
        public DateOnly FechaInicio { get; set; }
        public DateOnly FechaFin { get; set; }
        public int CantidadHuespedes { get; set; }
    }

    public class CotizacionResponseDTO
    {
        public int HabitacionId { get; set; }
        public string HabitacionNumero { get; set; } = string.Empty;
        public string TipoHabitacion { get; set; } = string.Empty;
        public bool Disponible { get; set; }
        public string? MensajeDisponibilidad { get; set; }
        public int Noches { get; set; }
        public decimal TarifaBasePorNoche { get; set; }
        public decimal SubtotalHospedaje { get; set; }
        public decimal RecargoTemporada { get; set; }
        public decimal RecargoPersonasExtra { get; set; }
        public decimal DescuentoCliente { get; set; }
        public decimal PorcentajeIva { get; set; }
        public decimal Impuestos { get; set; }
        public decimal CostoTotal { get; set; }
        public decimal MontoAnticipoRequerido { get; set; }
        public string DetalleTemporada { get; set; } = string.Empty;
    }

    public class CrearReservacionRequestDTO
    {
        public int ClienteId { get; set; }
        public int HabitacionId { get; set; }
        public DateOnly FechaInicio { get; set; }
        public DateOnly FechaFin { get; set; }
        public TimeOnly? HoraLlegadaPactada { get; set; }
        public int CantidadHuespedes { get; set; }
        public string? Acompanantes { get; set; }
        public string? Observaciones { get; set; }
        public bool ConfirmarConAnticipo { get; set; }
        public decimal? MontoAnticipoPagado { get; set; }
        public string? MetodoPagoAnticipo { get; set; }
        public string? ReferenciaPagoAnticipo { get; set; }
    }

    public class ModificarReservacionRequestDTO
    {
        public int HabitacionId { get; set; }
        public DateOnly FechaInicio { get; set; }
        public DateOnly FechaFin { get; set; }
        public TimeOnly? HoraLlegadaPactada { get; set; }
        public int CantidadHuespedes { get; set; }
        public string? Acompanantes { get; set; }
        public string? Observaciones { get; set; }
        public byte[]? RowVersion { get; set; }
    }

    public class CheckInRequestDTO
    {
        public int ReservacionId { get; set; }
        public string? Acompanantes { get; set; }
        public string LlavesAsignadas { get; set; } = string.Empty;
        public string? Observaciones { get; set; }
        public byte[]? RowVersion { get; set; }
    }

    public class CheckOutRequestDTO
    {
        public int ReservacionId { get; set; }
        public decimal AjustesCheckOut { get; set; }
        public string? Observaciones { get; set; }
        public decimal? MontoPagoFinal { get; set; }
        public string? MetodoPagoFinal { get; set; }
        public string? ReferenciaPagoFinal { get; set; }
        public string TipoComprobante { get; set; } = "Factura";
        public byte[]? RowVersion { get; set; }
    }

    public class EstadoCuentaReservacionDTO
    {
        public int ReservacionId { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string ClienteNombre { get; set; } = string.Empty;
        public string HabitacionNumero { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public decimal CostoHospedaje { get; set; }
        public decimal TotalRestaurante { get; set; }
        public decimal AjustesCheckOut { get; set; }
        public decimal TotalGeneral { get; set; }
        public decimal TotalPagado { get; set; }
        public decimal SaldoPendiente { get; set; }
        public string? NumeroFacturaFinal { get; set; }
        public List<ETPago> Pagos { get; set; } = new();
        public List<ETPedidoRestaurante> Pedidos { get; set; } = new();
    }

    public class ComprobantePagoDTO
    {
        public ETPago Pago { get; set; } = new();
        public int ReservacionId { get; set; }
        public string CodigoReservacion { get; set; } = string.Empty;
        public string ClienteNombre { get; set; } = string.Empty;
        public string ClienteDocumento { get; set; } = string.Empty;
        public string HabitacionNumero { get; set; } = string.Empty;
        public decimal CostoHospedaje { get; set; }
        public decimal TotalRestaurante { get; set; }
        public decimal AjustesCheckOut { get; set; }
        public decimal TotalGeneral { get; set; }
        public decimal TotalPagadoAcumulado { get; set; }
        public decimal SaldoRestante { get; set; }
        public List<ETPedidoRestaurante> ConsumosRestaurante { get; set; } = new();
    }

    public class CrearPedidoItemDTO
    {
        public int PlatilloId { get; set; }
        public int Cantidad { get; set; }
    }

    public class CrearPedidoRestauranteRequestDTO
    {
        public int ReservacionId { get; set; }
        public DateTime FechaHoraDeseada { get; set; }
        public bool EsRoomService { get; set; } = true;
        public string? NumeroMesa { get; set; }
        public string? InstruccionesEspeciales { get; set; }
        public List<CrearPedidoItemDTO> Items { get; set; } = new();
    }

    public class ModificarPedidoRestauranteRequestDTO
    {
        public DateTime FechaHoraDeseada { get; set; }
        public bool EsRoomService { get; set; } = true;
        public string? NumeroMesa { get; set; }
        public string? InstruccionesEspeciales { get; set; }
        public List<CrearPedidoItemDTO> Items { get; set; } = new();
    }

    public class DashboardKpiDTO
    {
        public int TotalHabitacionesActivas { get; set; }
        public int HabitacionesDisponibles { get; set; }
        public int HabitacionesOcupadas { get; set; }
        public int HabitacionesReservadas { get; set; }
        public int HabitacionesEnLimpieza { get; set; }
        public int HabitacionesEnMantenimiento { get; set; }
        public int HabitacionesBloqueadas { get; set; }
        public int HabitacionesInactivas { get; set; }
        public decimal PorcentajeOcupacion { get; set; }
        public int LlegadasPendientesHoy { get; set; }
        public int SalidasProgramadasHoy { get; set; }
        public decimal IngresosDelMes { get; set; }
        public int PedidosActivosCocina { get; set; }
    }

    public class OcupacionDiaResumenDTO
    {
        public DateOnly Fecha { get; set; }
        public int Ocupadas { get; set; }
        public int Reservadas { get; set; }
        public int Disponibles { get; set; }
        public int FueraDeServicio { get; set; }
    }

    public class OcupacionHabitacionResumenDTO
    {
        public int HabitacionId { get; set; }
        public string Numero { get; set; } = string.Empty;
        public int Piso { get; set; }
        public string TipoHabitacion { get; set; } = string.Empty;
        public string EstadoOperativoActual { get; set; } = string.Empty;
        public bool Activa { get; set; }
        public int NochesOcupadas { get; set; }
        public int NochesReservadas { get; set; }
        public int NochesDisponibles { get; set; }
        public int NochesFueraDeServicio { get; set; }
        public decimal PorcentajeOcupacion { get; set; }
    }

    public class ReporteOcupacionPeriodoDTO
    {
        public DateOnly FechaInicio { get; set; }
        public DateOnly FechaFin { get; set; }
        public int DiasPeriodo { get; set; }
        public int TotalHabitaciones { get; set; }
        public int HabitacionesActivas { get; set; }
        public int HabitacionesFueraDeServicio { get; set; }
        public int HabitacionesOperativas { get; set; }
        public int NochesOcupadas { get; set; }
        public int NochesReservadas { get; set; }
        public int NochesLibres { get; set; }
        public int NochesFueraDeServicio { get; set; }
        public int NochesDisponiblesTotales { get; set; }
        public decimal PorcentajeOcupacionPeriodo { get; set; }
        public decimal PorcentajeCompromisoPeriodo { get; set; }
        public List<OcupacionDiaResumenDTO> ResumenPorDia { get; set; } = new();
        public List<OcupacionHabitacionResumenDTO> DetallePorHabitacion { get; set; } = new();
    }

    public class EventoOperativoDTO
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N");
        public string Evento { get; set; } = string.Empty;
        public string Modulo { get; set; } = string.Empty;
        public string Accion { get; set; } = string.Empty;
        public int? EntidadId { get; set; }
        public int? ClienteId { get; set; }
        public string Resumen { get; set; } = string.Empty;
        public string? Usuario { get; set; }
        public string? Rol { get; set; }
        public DateTime FechaUtc { get; set; }
        public object? Datos { get; set; }
    }

    public class AlertaOperativaDTO
    {
        public string Codigo { get; set; } = string.Empty;
        public string Severidad { get; set; } = "Info";
        public string Titulo { get; set; } = string.Empty;
        public string Mensaje { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public string? Modulo { get; set; }
    }

    public class ContextoOperativoDTO
    {
        public DateTime GeneradoUtc { get; set; }
        public DateOnly FechaHotel { get; set; }
        public string Rol { get; set; } = string.Empty;
        public int? ClienteId { get; set; }
        public DashboardKpiDTO? Kpis { get; set; }
        public List<AlertaOperativaDTO> Alertas { get; set; } = new();
        public List<ETReservacion> ReservacionesCliente { get; set; } = new();
        public List<ETPedidoRestaurante> PedidosActivosCliente { get; set; } = new();
        public decimal SaldoPendienteCliente { get; set; }
        public List<EventoOperativoDTO> EventosRecientes { get; set; } = new();
        public List<string> AccionesSugeridas { get; set; } = new();
    }

    public class MatrizOcupacionDiaDTO
    {
        public DateOnly Fecha { get; set; }
        public string Estado { get; set; } = "Disponible";
        public string? CodigoReservacion { get; set; }
        public string? HuespedNombre { get; set; }
    }

    public class MatrizOcupacionHabitacionDTO
    {
        public int HabitacionId { get; set; }
        public string Numero { get; set; } = string.Empty;
        public int Piso { get; set; }
        public string TipoHabitacion { get; set; } = string.Empty;
        public string EstadoOperativoActual { get; set; } = string.Empty;
        public List<MatrizOcupacionDiaDTO> Dias { get; set; } = new();
    }

    public class ResumenMensualOcupacionDTO
    {
        public int Anio { get; set; }
        public int Mes { get; set; }
        public string MesNombre { get; set; } = string.Empty;
        public int CantidadReservaciones { get; set; }
        public decimal TotalFacturado { get; set; }
    }

    public class ReporteIngresosDTO
    {
        public DateOnly FechaInicio { get; set; }
        public DateOnly FechaFin { get; set; }
        public decimal TotalPagosRecibidos { get; set; }
        public decimal TotalHospedajeProyectado { get; set; }
        public decimal TotalConsumosRestaurante { get; set; }
        public int CantidadTransacciones { get; set; }
        public List<ETPago> DetallePagos { get; set; } = new();
    }

    public class PlatilloMasSolicitadoDTO
    {
        public int PlatilloId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public int CantidadTotalSolicitada { get; set; }
        public decimal MontoTotalGenerado { get; set; }
    }

    public class ClienteHistorialDTO
    {
        public ETCliente Cliente { get; set; } = new();
        public int TotalEstadias { get; set; }
        public decimal TotalFacturadoAcumulado { get; set; }
        public List<ETReservacion> Reservaciones { get; set; } = new();
    }

    public class ETUsuario
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string NombreCompleto { get; set; } = string.Empty;
        public string Rol { get; set; } = "Cliente";
        public int? ClienteId { get; set; }
        public bool Activo { get; set; }
        public DateTime FechaCreacion { get; set; }
    }

    public class LoginRequestDTO
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class LoginResponseDTO
    {
        public int UsuarioId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string NombreCompleto { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
        public int? ClienteId { get; set; }
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiraUtc { get; set; }
    }

    public class RegistroHuespedRequestDTO
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string TipoDocumento { get; set; } = "Cedula";
        public string NumeroDocumento { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string Nacionalidad { get; set; } = "Costarricense";
        public string Email { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
    }

    public class CrearUsuarioRequestDTO
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string NombreCompleto { get; set; } = string.Empty;
        public string Rol { get; set; } = "Recepcionista";
        public int? ClienteId { get; set; }
    }
}
