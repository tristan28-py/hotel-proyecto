using AutoMapper;
using Hotel.Dominio.Entidades;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Dominio.Enums;
using Hotel.Dominio.InterfazAD;
using Hotel.Dominio.InterfazLN;
using Hotel.LogicaNegocio.Servicios;
using Hotel.Utilitario;

namespace Hotel.LogicaNegocio.Implementaciones
{
    public class TipoHabitacionLN : ITipoHabitacionLN
    {
        private const int MaxCapacidadAdultos = 20;
        private const int MaxCapacidadNinos = 20;
        private const decimal MaxPrecioBasePorNoche = 10_000_000m;

        private readonly IUnidadTrabajoEF _uow;
        private readonly IMapper _mapper;

        public TipoHabitacionLN(IUnidadTrabajoEF uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<Result<IEnumerable<ETTipoHabitacion>>> ListarAsync()
        {
            var res = await _uow.TTipoHabitacion.EjecutarConsultaAsync(q =>
                q.OrderBy(t => t.PrecioBasePorNoche));

            if (!res.Success) return Result<IEnumerable<ETTipoHabitacion>>.Fail(res.Error, res.StatusCode);
            return Result<IEnumerable<ETTipoHabitacion>>.Ok(_mapper.Map<IEnumerable<ETTipoHabitacion>>(res.Data));
        }

        public async Task<Result<ETTipoHabitacion>> ObtenerPorIdAsync(int id)
        {
            var res = await _uow.TTipoHabitacion.ObtenerEntidadAsync(t => t.Id == id);
            if (!res.Success) return Result<ETTipoHabitacion>.Fail(res.Error, res.StatusCode);
            if (res.Data == null) return Result<ETTipoHabitacion>.Fail("Tipo de habitación no encontrado.", 404);
            return Result<ETTipoHabitacion>.Ok(_mapper.Map<ETTipoHabitacion>(res.Data));
        }

        public async Task<Result<ETTipoHabitacion>> InsertarAsync(ETTipoHabitacion dto)
        {
            if (dto == null)
                return Result<ETTipoHabitacion>.Fail("Los datos del tipo de habitación son obligatorios.", 400);

            var validacion = Validar(dto, out decimal precioRedondeado);
            if (validacion != null) return Result<ETTipoHabitacion>.Fail(validacion, 400);

            string nombreNorm = dto.Nombre.Trim().ToLowerInvariant();
            var duplicado = await _uow.TTipoHabitacion.ContarAsync(t => t.Nombre.ToLower() == nombreNorm);
            if (!duplicado.Success)
                return Result<ETTipoHabitacion>.Fail(duplicado.Error, duplicado.StatusCode);
            if ((duplicado.Data ?? 0) > 0)
                return Result<ETTipoHabitacion>.Fail("Ya existe un tipo de habitación con ese nombre.", 409);

            var entidad = _mapper.Map<TiposHabitacion>(dto);
            entidad.Id = 0;
            entidad.Nombre = dto.Nombre.Trim();
            entidad.Descripcion = string.IsNullOrWhiteSpace(dto.Descripcion) ? null : dto.Descripcion.Trim();
            entidad.PrecioBasePorNoche = precioRedondeado;

            var res = await _uow.TTipoHabitacion.InsertarAsync(entidad);
            if (!res.Success) return Result<ETTipoHabitacion>.Fail(res.Error, res.StatusCode);

            return Result<ETTipoHabitacion>.Ok(_mapper.Map<ETTipoHabitacion>(res.Data), 201);
        }

        public async Task<Result<ETTipoHabitacion>> ModificarAsync(ETTipoHabitacion dto)
        {
            if (dto == null)
                return Result<ETTipoHabitacion>.Fail("Los datos del tipo de habitación son obligatorios.", 400);

            var validacion = Validar(dto, out decimal precioRedondeado);
            if (validacion != null) return Result<ETTipoHabitacion>.Fail(validacion, 400);

            var existenteRes = await _uow.TTipoHabitacion.ObtenerEntidadAsync(t => t.Id == dto.Id);
            if (!existenteRes.Success) return Result<ETTipoHabitacion>.Fail(existenteRes.Error, existenteRes.StatusCode);
            if (existenteRes.Data == null) return Result<ETTipoHabitacion>.Fail("Tipo de habitación no encontrado.", 404);

            string nombreNorm = dto.Nombre.Trim().ToLowerInvariant();
            var duplicado = await _uow.TTipoHabitacion.ContarAsync(t =>
                t.Id != dto.Id && t.Nombre.ToLower() == nombreNorm);
            if (!duplicado.Success)
                return Result<ETTipoHabitacion>.Fail(duplicado.Error, duplicado.StatusCode);
            if ((duplicado.Data ?? 0) > 0)
                return Result<ETTipoHabitacion>.Fail("Ya existe otro tipo de habitación con ese nombre.", 409);

            var entidad = existenteRes.Data;
            if (dto.CapacidadAdultos != entidad.CapacidadAdultos || dto.CapacidadNinos != entidad.CapacidadNinos)
            {
                int nuevaCapacidadTotal = dto.CapacidadAdultos + dto.CapacidadNinos;
                var reservasAfectadas = await _uow.TReservacion.ContarAsync(r =>
                    r.Habitacion.TipoHabitacionId == entidad.Id &&
                    (r.Estado == EstadoReservacion.PendientePago ||
                     r.Estado == EstadoReservacion.Confirmada ||
                     r.Estado == EstadoReservacion.EnCurso) &&
                    r.CantidadHuespedes > nuevaCapacidadTotal);

                if (!reservasAfectadas.Success)
                    return Result<ETTipoHabitacion>.Fail(reservasAfectadas.Error, reservasAfectadas.StatusCode);

                if ((reservasAfectadas.Data ?? 0) > 0)
                    return Result<ETTipoHabitacion>.Fail(
                        $"No se puede reducir la capacidad total a {nuevaCapacidadTotal} porque existen {reservasAfectadas.Data} reservación(es) activa(s) que superan esa capacidad.",
                        409);
            }

            entidad.Nombre = dto.Nombre.Trim();
            entidad.Descripcion = string.IsNullOrWhiteSpace(dto.Descripcion) ? null : dto.Descripcion.Trim();
            entidad.CapacidadAdultos = dto.CapacidadAdultos;
            entidad.CapacidadNinos = dto.CapacidadNinos;
            entidad.PrecioBasePorNoche = precioRedondeado;

            var res = await _uow.TTipoHabitacion.ModificarAsync(entidad);
            if (!res.Success) return Result<ETTipoHabitacion>.Fail(res.Error, res.StatusCode);

            return Result<ETTipoHabitacion>.Ok(_mapper.Map<ETTipoHabitacion>(res.Data));
        }

        public async Task<Result<bool>> EliminarAsync(int id)
        {
            var existenteRes = await _uow.TTipoHabitacion.ObtenerEntidadAsync(t => t.Id == id);
            if (!existenteRes.Success) return Result<bool>.Fail(existenteRes.Error, existenteRes.StatusCode);
            if (existenteRes.Data == null) return Result<bool>.Fail("Tipo de habitación no encontrado.", 404);

            var habitacionesAsociadas = await _uow.THabitacion.ContarAsync(h => h.TipoHabitacionId == id);
            if (!habitacionesAsociadas.Success)
                return Result<bool>.Fail(habitacionesAsociadas.Error, habitacionesAsociadas.StatusCode);
            if ((habitacionesAsociadas.Data ?? 0) > 0)
                return Result<bool>.Fail(
                    $"No se puede eliminar el tipo de habitación porque tiene {habitacionesAsociadas.Data} habitación(es) asociada(s).",
                    409);

            return await _uow.TTipoHabitacion.EliminarAsync(existenteRes.Data);
        }

        private static string? Validar(ETTipoHabitacion dto, out decimal precioRedondeado)
        {
            precioRedondeado = Math.Round(dto.PrecioBasePorNoche, 2, MidpointRounding.AwayFromZero);

            if (string.IsNullOrWhiteSpace(dto.Nombre))
                return "El nombre del tipo de habitación es obligatorio.";

            string? errNombre = ValidadorNegocio.ValidarLongitud(dto.Nombre, 80, "Nombre");
            if (errNombre != null) return errNombre;

            string? errDesc = ValidadorNegocio.ValidarLongitud(dto.Descripcion, 300, "Descripcion");
            if (errDesc != null) return errDesc;

            if (dto.CapacidadAdultos < 1 || dto.CapacidadAdultos > MaxCapacidadAdultos)
                return $"La capacidad de adultos debe estar entre 1 y {MaxCapacidadAdultos}.";

            if (dto.CapacidadNinos < 0 || dto.CapacidadNinos > MaxCapacidadNinos)
                return $"La capacidad de niños debe estar entre 0 y {MaxCapacidadNinos}.";

            if (precioRedondeado <= 0m || dto.PrecioBasePorNoche > MaxPrecioBasePorNoche || precioRedondeado > MaxPrecioBasePorNoche)
                return $"El precio base por noche debe ser mayor que cero y no exceder {MaxPrecioBasePorNoche:N2}.";

            return null;
        }
    }
}
