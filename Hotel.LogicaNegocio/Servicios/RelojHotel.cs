using Hotel.Dominio.ReglasNegocio;

namespace Hotel.LogicaNegocio.Servicios
{
    public sealed class RelojHotel : IRelojHotel
    {
        private readonly TimeZoneInfo _zonaHoraria;

        public RelojHotel(OpcionesHotel? opciones = null)
        {
            _zonaHoraria = ResolverZonaHoraria(opciones?.TimeZoneId);
        }

        public DateTime UtcNow => DateTime.UtcNow;

        public DateTime LocalNow => TimeZoneInfo.ConvertTimeFromUtc(UtcNow, _zonaHoraria);

        public DateOnly HoyHotel => DateOnly.FromDateTime(LocalNow);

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

            if (fechaHora.Kind == DateTimeKind.Local && _zonaHoraria.Equals(TimeZoneInfo.Local))
                return fechaHora.ToUniversalTime();

            DateTime sinTipo = DateTime.SpecifyKind(fechaHora, DateTimeKind.Unspecified);
            if (_zonaHoraria.IsInvalidTime(sinTipo))
                sinTipo = sinTipo.AddHours(1);

            return TimeZoneInfo.ConvertTimeToUtc(sinTipo, _zonaHoraria);
        }

        public DateOnly ConvertirUtcAFechaHotel(DateTime fechaUtc) =>
            DateOnly.FromDateTime(ConvertirUtcALocal(fechaUtc));

        public TimeOnly ConvertirUtcAHoraHotel(DateTime fechaUtc) =>
            TimeOnly.FromDateTime(ConvertirUtcALocal(fechaUtc));

        private DateTime ConvertirUtcALocal(DateTime fechaUtc)
        {
            DateTime normalizadaUtc = fechaUtc.Kind switch
            {
                DateTimeKind.Utc => fechaUtc,
                DateTimeKind.Local => fechaUtc.ToUniversalTime(),
                _ => DateTime.SpecifyKind(fechaUtc, DateTimeKind.Utc)
            };

            return TimeZoneInfo.ConvertTimeFromUtc(normalizadaUtc, _zonaHoraria);
        }

        private static TimeZoneInfo ResolverZonaHoraria(string? timeZoneId)
        {
            string[] candidatos =
            [
                timeZoneId?.Trim() ?? string.Empty,
                "Central America Standard Time",
                "America/Costa_Rica"
            ];

            foreach (string candidato in candidatos)
            {
                if (string.IsNullOrWhiteSpace(candidato))
                    continue;

                try
                {
                    return TimeZoneInfo.FindSystemTimeZoneById(candidato);
                }
                catch (TimeZoneNotFoundException)
                {
                }
                catch (InvalidTimeZoneException)
                {
                }
            }

            return TimeZoneInfo.Local;
        }
    }
}
