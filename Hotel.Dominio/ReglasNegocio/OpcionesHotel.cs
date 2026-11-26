namespace Hotel.Dominio.ReglasNegocio
{
    public class OpcionesHotel
    {
        public string TimeZoneId { get; set; } = "Central America Standard Time";
        public decimal PorcentajeIva { get; set; } = 0.16m;
        public TimeOnly HoraAperturaRestaurante { get; set; } = new(6, 0);
        public TimeOnly HoraCierreRestaurante { get; set; } = new(23, 0);
        public int MinutosLimiteModificacionPedido { get; set; } = 15;
    }
}
