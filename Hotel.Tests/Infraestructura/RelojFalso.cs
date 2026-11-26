using Hotel.Dominio.ReglasNegocio;

namespace Hotel.Tests.Infraestructura
{
    public sealed class RelojFalso : IRelojHotel
    {
        private static readonly TimeZoneInfo ZonaCostaRica = TimeZoneInfo.CreateCustomTimeZone(
            id: "HotelTest-CR-UTC-6",
            baseUtcOffset: TimeSpan.FromHours(-6),
            displayName: "(UTC-06:00) Costa Rica (Test)",
            standardDisplayName: "Hora Estándar de Costa Rica");

        private DateTime _utcNow;

        public RelojFalso()
            : this(new DateTime(2026, 6, 15, 16, 0, 0, DateTimeKind.Utc))
        {
        }

        public RelojFalso(DateTime utcNow)
        {
            _utcNow = NormalizarAUtc(utcNow);
        }

        public DateTime UtcNow
        {
            get => _utcNow;
            set => _utcNow = NormalizarAUtc(value);
        }

        public DateTime LocalNow => TimeZoneInfo.ConvertTimeFromUtc(_utcNow, ZonaCostaRica);

        public DateOnly HoyHotel => DateOnly.FromDateTime(LocalNow);

        public void FijarUtc(DateTime fechaUtc) => _utcNow = NormalizarAUtc(fechaUtc);

        public void FijarLocal(DateTime fechaLocal) => _utcNow = ConvertirLocalAUtc(fechaLocal);

        public void Avanzar(TimeSpan duracion) => _utcNow = _utcNow.Add(duracion);

        public (DateTime InicioUtc, DateTime FinExclusivoUtc) RangoLocalAUtc(DateOnly desde, DateOnly hasta)
        {
            if (hasta < desde)
                throw new ArgumentException("La fecha final no puede ser anterior a la fecha inicial.", nameof(hasta));

            DateTime inicioUtc = ConvertirLocalAUtc(desde.ToDateTime(TimeOnly.MinValue));
            DateTime finExclusivoUtc = ConvertirLocalAUtc(hasta.AddDays(1).ToDateTime(TimeOnly.MinValue));
            return (inicioUtc, finExclusivoUtc);
        }

        public DateTime ConvertirLocalAUtc(DateTime fechaHora)
        {
            if (fechaHora.Kind == DateTimeKind.Utc)
                return fechaHora;

            if (fechaHora.Kind == DateTimeKind.Local)
                return fechaHora.ToUniversalTime();

            return TimeZoneInfo.ConvertTimeToUtc(fechaHora, ZonaCostaRica);
        }

        public DateOnly ConvertirUtcAFechaHotel(DateTime fechaUtc) =>
            DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(NormalizarAUtc(fechaUtc), ZonaCostaRica));

        public TimeOnly ConvertirUtcAHoraHotel(DateTime fechaUtc) =>
            TimeOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(NormalizarAUtc(fechaUtc), ZonaCostaRica));

        private static DateTime NormalizarAUtc(DateTime fechaUtc) => fechaUtc.Kind switch
        {
            DateTimeKind.Utc => fechaUtc,
            DateTimeKind.Local => fechaUtc.ToUniversalTime(),
            _ => DateTime.SpecifyKind(fechaUtc, DateTimeKind.Utc)
        };
    }
}
