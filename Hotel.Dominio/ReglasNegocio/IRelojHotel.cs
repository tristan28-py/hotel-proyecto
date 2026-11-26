namespace Hotel.Dominio.ReglasNegocio
{
    public interface IRelojHotel
    {
        DateTime UtcNow { get; }
        DateTime LocalNow { get; }
        DateOnly HoyHotel { get; }
        (DateTime InicioUtc, DateTime FinExclusivoUtc) RangoLocalAUtc(DateOnly desde, DateOnly hasta);
        DateTime ConvertirLocalAUtc(DateTime fechaHora);
        DateOnly ConvertirUtcAFechaHotel(DateTime fechaUtc);
        TimeOnly ConvertirUtcAHoraHotel(DateTime fechaUtc);
    }
}
