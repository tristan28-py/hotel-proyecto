using Hotel.Dominio.EntidadesTipadas;

namespace Hotel.Api.Servicios
{
    public interface IRegistroActividadOperativa
    {
        void Registrar(EventoOperativoDTO evento);
        IReadOnlyList<EventoOperativoDTO> ObtenerRecientes(int cantidad = 25, int? clienteId = null);
    }

    public sealed class RegistroActividadOperativa : IRegistroActividadOperativa
    {
        public const int CapacidadPorDefecto = 100;

        private readonly object _sync = new();
        private readonly LinkedList<EventoOperativoDTO> _eventos = new();
        private readonly int _capacidadMaxima;

        public RegistroActividadOperativa(int capacidadMaxima = CapacidadPorDefecto)
        {
            _capacidadMaxima = capacidadMaxima > 0 ? capacidadMaxima : CapacidadPorDefecto;
        }

        public void Registrar(EventoOperativoDTO evento)
        {
            ArgumentNullException.ThrowIfNull(evento);

            if (string.IsNullOrWhiteSpace(evento.Id))
                evento.Id = Guid.NewGuid().ToString("N");

            if (evento.FechaUtc == default)
                evento.FechaUtc = DateTime.UtcNow;

            lock (_sync)
            {
                _eventos.AddFirst(evento);
                while (_eventos.Count > _capacidadMaxima)
                    _eventos.RemoveLast();
            }
        }

        public IReadOnlyList<EventoOperativoDTO> ObtenerRecientes(int cantidad = 25, int? clienteId = null)
        {
            int limite = cantidad <= 0 ? 25 : Math.Min(cantidad, _capacidadMaxima);

            lock (_sync)
            {
                IEnumerable<EventoOperativoDTO> query = _eventos;
                if (clienteId.HasValue)
                    query = query.Where(e => e.ClienteId == clienteId.Value);

                return query.Take(limite).ToList();
            }
        }
    }
}
