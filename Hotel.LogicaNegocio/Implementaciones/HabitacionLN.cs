using AutoMapper;
using Hotel.Dominio.Entidades;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Dominio.Enums;
using Hotel.Dominio.InterfazAD;
using Hotel.Dominio.InterfazLN;
using Hotel.Dominio.ReglasNegocio;
using Hotel.LogicaNegocio.Servicios;
using Hotel.Utilitario;

namespace Hotel.LogicaNegocio.Implementaciones
{
    public class HabitacionLN : IHabitacionLN
    {
        private const int MaxPiso = 100;

        private readonly IUnidadTrabajoEF _uow;
        private readonly IMapper _mapper;
        private readonly IRelojHotel _reloj;

        public HabitacionLN(IUnidadTrabajoEF uow, IMapper mapper, IRelojHotel reloj)
        {
            _uow = uow;
            _mapper = mapper;
            _reloj = reloj;
        }

        public async Task<Result<IEnumerable<ETHabitacion>>> ListarAsync(
            bool soloActivas = false,
            int? tipoHabitacionId = null,
            string? estado = null,
            int? capacidadMinima = null,
            decimal? tarifaMin = null,
            decimal? tarifaMax = null,
            string? ordenarPor = null)
        {
            if (tarifaMin.HasValue && tarifaMin.Value < 0m)
                return Result<IEnumerable<ETHabitacion>>.Fail("La tarifa mínima no puede ser negativa.", 400);
            if (tarifaMax.HasValue && tarifaMax.Value < 0m)
                return Result<IEnumerable<ETHabitacion>>.Fail("La tarifa máxima no puede ser negativa.", 400);
            if (tarifaMin.HasValue && tarifaMax.HasValue && tarifaMin.Value > tarifaMax.Value)
                return Result<IEnumerable<ETHabitacion>>.Fail("La tarifa mínima no puede ser mayor que la tarifa máxima.", 400);
            if (capacidadMinima.HasValue && capacidadMinima.Value <= 0)
                return Result<IEnumerable<ETHabitacion>>.Fail("La capacidad mínima debe ser mayor que cero.", 400);

            string? estadoNorm = null;
            if (!string.IsNullOrWhiteSpace(estado))
            {
                estadoNorm = EstadoHabitacion.Todos.FirstOrDefault(e =>
                    e.Equals(estado.Trim(), StringComparison.OrdinalIgnoreCase));
                if (estadoNorm == null)
                    return Result<IEnumerable<ETHabitacion>>.Fail($"Estado operativo inválido: '{estado}'.", 400);
            }

            string orden = string.IsNullOrWhiteSpace(ordenarPor)
                ? "numero"
                : ordenarPor.Trim().ToLowerInvariant();

            var res = await _uow.THabitacion.EjecutarConsultaAsync(q =>
            {
                if (soloActivas)
                    q = q.Where(h => h.Activa);
                if (tipoHabitacionId.HasValue)
                    q = q.Where(h => h.TipoHabitacionId == tipoHabitacionId.Value);
                if (estadoNorm != null)
                    q = q.Where(h => h.EstadoOperativo == estadoNorm);
                if (capacidadMinima.HasValue)
                    q = q.Where(h => (h.TipoHabitacion.CapacidadAdultos + h.TipoHabitacion.CapacidadNinos) >= capacidadMinima.Value);
                if (tarifaMin.HasValue)
                    q = q.Where(h => h.TipoHabitacion.PrecioBasePorNoche >= tarifaMin.Value);
                if (tarifaMax.HasValue)
                    q = q.Where(h => h.TipoHabitacion.PrecioBasePorNoche <= tarifaMax.Value);

                IQueryable<Habitacione> ordenada = orden switch
                {
                    "tarifa_asc" => q.OrderBy(h => h.TipoHabitacion.PrecioBasePorNoche).ThenBy(h => h.Numero),
                    "tarifa_desc" => q.OrderByDescending(h => h.TipoHabitacion.PrecioBasePorNoche).ThenBy(h => h.Numero),
                    "capacidad_asc" => q.OrderBy(h => h.TipoHabitacion.CapacidadAdultos + h.TipoHabitacion.CapacidadNinos).ThenBy(h => h.Numero),
                    "capacidad_desc" => q.OrderByDescending(h => h.TipoHabitacion.CapacidadAdultos + h.TipoHabitacion.CapacidadNinos).ThenBy(h => h.Numero),
                    _ => q.OrderBy(h => h.Piso).ThenBy(h => h.Numero)
                };

                return ordenada.Select(h => new ETHabitacion
                {
                    Id = h.Id,
                    Numero = h.Numero,
                    Piso = h.Piso,
                    TipoHabitacionId = h.TipoHabitacionId,
                    TipoHabitacionNombre = h.TipoHabitacion.Nombre,
                    CapacidadAdultos = h.TipoHabitacion.CapacidadAdultos,
                    CapacidadNinos = h.TipoHabitacion.CapacidadNinos,
                    PrecioBasePorNoche = h.TipoHabitacion.PrecioBasePorNoche,
                    EstadoOperativo = h.EstadoOperativo,
                    TieneJacuzzi = h.TieneJacuzzi,
                    TieneVistaMar = h.TieneVistaMar,
                    TieneWifi6 = h.TieneWifi6,
                    TieneFrigobar = h.TieneFrigobar,
                    AmenidadesAdicionales = h.AmenidadesAdicionales,
                    Activa = h.Activa
                });
            });

            if (!res.Success) return Result<IEnumerable<ETHabitacion>>.Fail(res.Error, res.StatusCode);
            return Result<IEnumerable<ETHabitacion>>.Ok(res.Data!);
        }

        public async Task<Result<ETHabitacion>> ObtenerPorIdAsync(int id)
        {
            var res = await _uow.THabitacion.ObtenerEntidadAsync(h => h.Id == id, ["TipoHabitacion"]);
            if (!res.Success) return Result<ETHabitacion>.Fail(res.Error, res.StatusCode);
            if (res.Data == null) return Result<ETHabitacion>.Fail("Habitación no encontrada.", 404);
            return Result<ETHabitacion>.Ok(_mapper.Map<ETHabitacion>(res.Data));
        }

        public async Task<Result<ETHabitacion>> InsertarAsync(ETHabitacion dto)
        {
            if (dto == null)
                return Result<ETHabitacion>.Fail("Los datos de la habitación son obligatorios.", 400);

            string estadoInicial = string.IsNullOrWhiteSpace(dto.EstadoOperativo)
                ? EstadoHabitacion.Disponible
                : dto.EstadoOperativo.Trim();

            var validacion = await ValidarAsync(dto, estadoInicial, esEdicion: false);
            if (validacion.Error != null)
                return Result<ETHabitacion>.Fail(validacion.Error.Value.msg, validacion.Error.Value.code);

            if (estadoInicial is EstadoHabitacion.Ocupada or EstadoHabitacion.Reservada)
                return Result<ETHabitacion>.Fail(
                    "No se puede registrar una habitación directamente en estado 'Ocupada' o 'Reservada'.",
                    400);

            var entidad = _mapper.Map<Habitacione>(dto);
            entidad.Id = 0;
            entidad.Numero = dto.Numero.Trim().ToUpperInvariant();
            entidad.EstadoOperativo = estadoInicial;
            entidad.AmenidadesAdicionales = string.IsNullOrWhiteSpace(dto.AmenidadesAdicionales)
                ? null
                : dto.AmenidadesAdicionales.Trim();

            var res = await _uow.THabitacion.InsertarAsync(entidad);
            if (!res.Success) return Result<ETHabitacion>.Fail(res.Error, res.StatusCode);

            var creada = await ObtenerPorIdAsync(res.Data!.Id);
            if (!creada.Success) return creada;

            return Result<ETHabitacion>.Ok(creada.Data!, 201);
        }

        public async Task<Result<ETHabitacion>> ModificarAsync(ETHabitacion dto)
        {
            if (dto == null)
                return Result<ETHabitacion>.Fail("Los datos de la habitación son obligatorios.", 400);

            var existenteRes = await _uow.THabitacion.ObtenerEntidadAsync(h => h.Id == dto.Id);
            if (!existenteRes.Success) return Result<ETHabitacion>.Fail(existenteRes.Error, existenteRes.StatusCode);
            if (existenteRes.Data == null) return Result<ETHabitacion>.Fail("Habitación no encontrada.", 404);

            string estadoDestino = dto.EstadoOperativo?.Trim() ?? string.Empty;
            var validacion = await ValidarAsync(dto, estadoDestino, esEdicion: true);
            if (validacion.Error != null)
                return Result<ETHabitacion>.Fail(validacion.Error.Value.msg, validacion.Error.Value.code);

            var entidad = existenteRes.Data;
            var tipoDestino = validacion.TipoHabitacion!;

            if (dto.TipoHabitacionId != entidad.TipoHabitacionId)
            {
                int nuevaCapacidad = tipoDestino.CapacidadAdultos + tipoDestino.CapacidadNinos;
                var reservasExcedidas = await _uow.TReservacion.ContarAsync(r =>
                    r.HabitacionId == entidad.Id &&
                    (r.Estado == EstadoReservacion.PendientePago ||
                     r.Estado == EstadoReservacion.Confirmada ||
                     r.Estado == EstadoReservacion.EnCurso) &&
                    r.CantidadHuespedes > nuevaCapacidad);

                if (!reservasExcedidas.Success)
                    return Result<ETHabitacion>.Fail(reservasExcedidas.Error, reservasExcedidas.StatusCode);

                if ((reservasExcedidas.Data ?? 0) > 0)
                    return Result<ETHabitacion>.Fail(
                        $"No se puede cambiar el tipo de habitación a '{tipoDestino.Nombre}' (capacidad {nuevaCapacidad}) porque existen {reservasExcedidas.Data} reservación(es) activa(s) que exceden esa capacidad.",
                        409);
            }

            if (entidad.Activa && !dto.Activa)
            {
                var bloqueoDesactivar = await VerificarSinReservacionesActivasAsync(entidad.Id);
                if (bloqueoDesactivar != null)
                    return Result<ETHabitacion>.Fail(bloqueoDesactivar.Value.msg, bloqueoDesactivar.Value.code);
            }

            if (!string.Equals(estadoDestino, entidad.EstadoOperativo, StringComparison.Ordinal))
            {
                var errEstado = await ValidarCambioEstadoOperativoAsync(entidad, estadoDestino, dto.Activa);
                if (errEstado != null)
                    return Result<ETHabitacion>.Fail(errEstado.Value.msg, errEstado.Value.code);
            }

            entidad.Numero = dto.Numero.Trim().ToUpperInvariant();
            entidad.Piso = dto.Piso;
            entidad.TipoHabitacionId = dto.TipoHabitacionId;
            entidad.EstadoOperativo = estadoDestino;
            entidad.TieneJacuzzi = dto.TieneJacuzzi;
            entidad.TieneVistaMar = dto.TieneVistaMar;
            entidad.TieneWifi6 = dto.TieneWifi6;
            entidad.TieneFrigobar = dto.TieneFrigobar;
            entidad.AmenidadesAdicionales = string.IsNullOrWhiteSpace(dto.AmenidadesAdicionales)
                ? null
                : dto.AmenidadesAdicionales.Trim();
            entidad.Activa = dto.Activa;

            var res = await _uow.THabitacion.ModificarAsync(entidad);
            if (!res.Success) return Result<ETHabitacion>.Fail(res.Error, res.StatusCode);

            return await ObtenerPorIdAsync(entidad.Id);
        }

        public async Task<Result<ETHabitacion>> CambiarEstadoOperativoAsync(int id, string nuevoEstado)
        {
            string estadoLimpio = nuevoEstado?.Trim() ?? string.Empty;
            if (!EstadoHabitacion.Todos.Contains(estadoLimpio))
                return Result<ETHabitacion>.Fail($"Estado operativo inválido: '{nuevoEstado}'.", 400);

            var res = await _uow.THabitacion.ObtenerEntidadAsync(h => h.Id == id);
            if (!res.Success) return Result<ETHabitacion>.Fail(res.Error, res.StatusCode);
            if (res.Data == null) return Result<ETHabitacion>.Fail("Habitación no encontrada.", 404);

            var errEstado = await ValidarCambioEstadoOperativoAsync(res.Data, estadoLimpio, res.Data.Activa);
            if (errEstado != null)
                return Result<ETHabitacion>.Fail(errEstado.Value.msg, errEstado.Value.code);

            res.Data.EstadoOperativo = estadoLimpio;
            var upd = await _uow.THabitacion.ModificarAsync(res.Data);
            if (!upd.Success) return Result<ETHabitacion>.Fail(upd.Error, upd.StatusCode);

            return await ObtenerPorIdAsync(id);
        }

        public async Task<Result<bool>> DesactivarAsync(int id)
        {
            var res = await _uow.THabitacion.ObtenerEntidadAsync(h => h.Id == id);
            if (!res.Success) return Result<bool>.Fail(res.Error, res.StatusCode);
            if (res.Data == null) return Result<bool>.Fail("Habitación no encontrada.", 404);

            var bloqueo = await VerificarSinReservacionesActivasAsync(id);
            if (bloqueo != null)
                return Result<bool>.Fail(bloqueo.Value.msg, bloqueo.Value.code);

            res.Data.Activa = false;
            res.Data.EstadoOperativo = EstadoHabitacion.Bloqueada;
            var upd = await _uow.THabitacion.ModificarAsync(res.Data);
            return upd.Success ? Result<bool>.Ok(true) : Result<bool>.Fail(upd.Error, upd.StatusCode);
        }

        public async Task<Result<IEnumerable<ETHabitacion>>> BuscarDisponiblesAsync(
            DateOnly fechaInicio,
            DateOnly fechaFin,
            int cantidadHuespedes,
            int? tipoHabitacionId = null,
            decimal? tarifaMin = null,
            decimal? tarifaMax = null)
        {
            if (fechaInicio < _reloj.HoyHotel)
                return Result<IEnumerable<ETHabitacion>>.Fail(
                    "La fecha de entrada no puede ser anterior a la fecha actual del hotel.",
                    400);

            try
            {
                _ = new RangoFechas(fechaInicio, fechaFin);
            }
            catch (ArgumentException ex)
            {
                return Result<IEnumerable<ETHabitacion>>.Fail(ex.Message, 400);
            }

            if (cantidadHuespedes <= 0)
                return Result<IEnumerable<ETHabitacion>>.Fail("La cantidad de huéspedes debe ser mayor que cero.", 400);
            if (tarifaMin.HasValue && tarifaMin.Value < 0m)
                return Result<IEnumerable<ETHabitacion>>.Fail("La tarifa mínima no puede ser negativa.", 400);
            if (tarifaMax.HasValue && tarifaMax.Value < 0m)
                return Result<IEnumerable<ETHabitacion>>.Fail("La tarifa máxima no puede ser negativa.", 400);
            if (tarifaMin.HasValue && tarifaMax.HasValue && tarifaMin.Value > tarifaMax.Value)
                return Result<IEnumerable<ETHabitacion>>.Fail("La tarifa mínima no puede ser mayor que la tarifa máxima.", 400);

            var res = await _uow.THabitacion.EjecutarConsultaAsync(q =>
            {
                var query = q.Where(h =>
                    h.Activa &&
                    h.EstadoOperativo != EstadoHabitacion.EnMantenimiento &&
                    h.EstadoOperativo != EstadoHabitacion.Bloqueada &&
                    (h.TipoHabitacion.CapacidadAdultos + h.TipoHabitacion.CapacidadNinos) >= cantidadHuespedes &&
                    !h.Reservaciones.Any(r =>
                        (r.Estado == EstadoReservacion.PendientePago ||
                         r.Estado == EstadoReservacion.Confirmada ||
                         r.Estado == EstadoReservacion.EnCurso) &&
                        r.FechaInicio < fechaFin &&
                        r.FechaFin > fechaInicio));

                if (tipoHabitacionId.HasValue)
                    query = query.Where(h => h.TipoHabitacionId == tipoHabitacionId.Value);
                if (tarifaMin.HasValue)
                    query = query.Where(h => h.TipoHabitacion.PrecioBasePorNoche >= tarifaMin.Value);
                if (tarifaMax.HasValue)
                    query = query.Where(h => h.TipoHabitacion.PrecioBasePorNoche <= tarifaMax.Value);

                return query
                    .OrderBy(h => h.TipoHabitacion.PrecioBasePorNoche)
                    .ThenBy(h => h.TipoHabitacion.CapacidadAdultos + h.TipoHabitacion.CapacidadNinos)
                    .ThenBy(h => h.Numero)
                    .Select(h => new ETHabitacion
                    {
                        Id = h.Id,
                        Numero = h.Numero,
                        Piso = h.Piso,
                        TipoHabitacionId = h.TipoHabitacionId,
                        TipoHabitacionNombre = h.TipoHabitacion.Nombre,
                        CapacidadAdultos = h.TipoHabitacion.CapacidadAdultos,
                        CapacidadNinos = h.TipoHabitacion.CapacidadNinos,
                        PrecioBasePorNoche = h.TipoHabitacion.PrecioBasePorNoche,
                        EstadoOperativo = h.EstadoOperativo,
                        TieneJacuzzi = h.TieneJacuzzi,
                        TieneVistaMar = h.TieneVistaMar,
                        TieneWifi6 = h.TieneWifi6,
                        TieneFrigobar = h.TieneFrigobar,
                        AmenidadesAdicionales = h.AmenidadesAdicionales,
                        Activa = h.Activa
                    });
            });

            if (!res.Success) return Result<IEnumerable<ETHabitacion>>.Fail(res.Error, res.StatusCode);
            return Result<IEnumerable<ETHabitacion>>.Ok(res.Data!);
        }

        private async Task<((string msg, int code)? Error, TiposHabitacion? TipoHabitacion)> ValidarAsync(
            ETHabitacion dto,
            string estadoOperativo,
            bool esEdicion)
        {
            if (string.IsNullOrWhiteSpace(dto.Numero))
                return (("El número de habitación es obligatorio.", 400), null);

            string? errNumero = ValidadorNegocio.ValidarLongitud(dto.Numero, 10, "Numero");
            if (errNumero != null)
                return ((errNumero, 400), null);

            if (dto.Piso < 1 || dto.Piso > MaxPiso)
                return (($"El piso debe estar entre 1 y {MaxPiso}.", 400), null);

            string? errAmenidades = ValidadorNegocio.ValidarLongitud(dto.AmenidadesAdicionales, 250, "AmenidadesAdicionales");
            if (errAmenidades != null)
                return ((errAmenidades, 400), null);

            if (!EstadoHabitacion.Todos.Contains(estadoOperativo))
                return (($"Estado operativo inválido: '{dto.EstadoOperativo}'.", 400), null);

            var tipoRes = await _uow.TTipoHabitacion.ObtenerEntidadAsync(t => t.Id == dto.TipoHabitacionId);
            if (!tipoRes.Success)
                return ((tipoRes.Error, tipoRes.StatusCode), null);
            if (tipoRes.Data == null)
                return (("El tipo de habitación seleccionado no existe.", 400), null);

            string numeroNorm = dto.Numero.Trim().ToUpperInvariant();
            var dup = await _uow.THabitacion.ContarAsync(h =>
                h.Numero.ToUpper() == numeroNorm && (!esEdicion || h.Id != dto.Id));
            if (!dup.Success)
                return ((dup.Error, dup.StatusCode), null);
            if ((dup.Data ?? 0) > 0)
                return (($"Ya existe una habitación registrada con el número '{numeroNorm}'.", 409), null);

            return (null, tipoRes.Data);
        }

        private async Task<(string msg, int code)?> ValidarCambioEstadoOperativoAsync(
            Habitacione habitacion,
            string nuevoEstado,
            bool destinoActiva)
        {
            if (!habitacion.Activa && !destinoActiva)
                return ("No se puede cambiar el estado operativo de una habitación inactiva.", 400);

            if (nuevoEstado == EstadoHabitacion.Ocupada)
                return ("No se puede asignar manualmente el estado 'Ocupada'; este estado solo se establece durante el Check-in.", 400);

            var enCursoRes = await _uow.TReservacion.ContarAsync(r =>
                r.HabitacionId == habitacion.Id &&
                r.Estado == EstadoReservacion.EnCurso);
            if (!enCursoRes.Success)
                return (enCursoRes.Error, enCursoRes.StatusCode);
            if ((enCursoRes.Data ?? 0) > 0)
                return ("No se puede cambiar el estado operativo mientras la habitación tiene una estadía en curso.", 409);

            if (nuevoEstado is EstadoHabitacion.EnMantenimiento or EstadoHabitacion.Bloqueada)
            {
                DateOnly hoy = _reloj.HoyHotel;
                var confirmadaHoyRes = await _uow.TReservacion.ContarAsync(r =>
                    r.HabitacionId == habitacion.Id &&
                    r.Estado == EstadoReservacion.Confirmada &&
                    r.FechaInicio <= hoy &&
                    r.FechaFin > hoy);
                if (!confirmadaHoyRes.Success)
                    return (confirmadaHoyRes.Error, confirmadaHoyRes.StatusCode);
                if ((confirmadaHoyRes.Data ?? 0) > 0)
                    return ("No se puede pasar la habitación a mantenimiento o bloqueada porque tiene una reservación confirmada vigente para hoy.", 409);
            }

            return null;
        }

        private async Task<(string msg, int code)?> VerificarSinReservacionesActivasAsync(int habitacionId)
        {
            var activas = await _uow.TReservacion.ContarAsync(r =>
                r.HabitacionId == habitacionId &&
                (r.Estado == EstadoReservacion.PendientePago ||
                 r.Estado == EstadoReservacion.Confirmada ||
                 r.Estado == EstadoReservacion.EnCurso));

            if (!activas.Success)
                return (activas.Error, activas.StatusCode);

            if ((activas.Data ?? 0) > 0)
                return ("No se puede desactivar la habitación porque tiene reservaciones pendientes de pago, confirmadas o estadías en curso.", 409);

            return null;
        }
    }
}
