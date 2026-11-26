using System.Linq.Expressions;
using Hotel.Dominio.InterfazAD;
using Hotel.Utilitario;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hotel.AccesoDatos.Implementaciones
{
    public class RepositorioAD<TEntity> : IRepositorioAD<TEntity> where TEntity : class
    {
        private const string MensajeErrorInterno = "Error interno de persistencia.";
        private const string MensajeConcurrencia = "El registro fue modificado por otro usuario. Recargue e intente nuevamente.";

        protected readonly DbContext _context;
        private readonly ILogger? _logger;

        public RepositorioAD(DbContext context, ILogger? logger = null)
        {
            _context = context;
            _logger = logger;
        }

        public void AplicarRowVersionOriginal(TEntity objEntidad, byte[] rowVersion)
        {
            ArgumentNullException.ThrowIfNull(objEntidad);
            ArgumentNullException.ThrowIfNull(rowVersion);

            var entry = _context.Entry(objEntidad);
            if (entry.State == EntityState.Detached)
            {
                _context.Attach(objEntidad);
            }

            entry.Property("RowVersion").OriginalValue = rowVersion;
        }

        public async Task<Result<TEntity>> InsertarAsync(TEntity objEntidad)
        {
            try
            {
                await _context.Set<TEntity>().AddAsync(objEntidad);
                await _context.SaveChangesAsync();
                return Result<TEntity>.Ok(objEntidad, 201);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                _logger?.LogWarning(ex, "Conflicto de concurrencia al insertar {Entidad}.", typeof(TEntity).Name);
                return Result<TEntity>.Fail(MensajeConcurrencia, 409);
            }
            catch (DbUpdateException ex)
            {
                _logger?.LogWarning(ex, "Error de persistencia al insertar {Entidad}.", typeof(TEntity).Name);
                var (statusCode, mensaje) = TraducirErrorDb(ex);
                return Result<TEntity>.Fail(mensaje, statusCode);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error inesperado al insertar {Entidad}.", typeof(TEntity).Name);
                return Result<TEntity>.Fail(MensajeErrorInterno, 500);
            }
        }

        public async Task<Result<TEntity>> ModificarAsync(TEntity objEntidad)
        {
            try
            {
                var entry = _context.Entry(objEntidad);
                if (entry.State == EntityState.Detached)
                {
                    _context.Set<TEntity>().Update(objEntidad);
                }
                else
                {
                    _context.ChangeTracker.DetectChanges();
                    if (entry.State == EntityState.Unchanged)
                    {
                        entry.State = EntityState.Modified;
                    }
                }

                await _context.SaveChangesAsync();
                return Result<TEntity>.Ok(objEntidad);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                _logger?.LogWarning(ex, "Conflicto de concurrencia al modificar {Entidad}.", typeof(TEntity).Name);
                return Result<TEntity>.Fail(MensajeConcurrencia, 409);
            }
            catch (DbUpdateException ex)
            {
                _logger?.LogWarning(ex, "Error de persistencia al modificar {Entidad}.", typeof(TEntity).Name);
                var (statusCode, mensaje) = TraducirErrorDb(ex);
                return Result<TEntity>.Fail(mensaje, statusCode);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error inesperado al modificar {Entidad}.", typeof(TEntity).Name);
                return Result<TEntity>.Fail(MensajeErrorInterno, 500);
            }
        }

        public async Task<Result<bool>> EliminarAsync(TEntity objEntidad)
        {
            try
            {
                _context.Entry(objEntidad).State = EntityState.Deleted;
                await _context.SaveChangesAsync();
                return Result<bool>.Ok(true);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                _logger?.LogWarning(ex, "Conflicto de concurrencia al eliminar {Entidad}.", typeof(TEntity).Name);
                return Result<bool>.Fail(MensajeConcurrencia, 409);
            }
            catch (DbUpdateException ex)
            {
                _logger?.LogWarning(ex, "Error de persistencia al eliminar {Entidad}.", typeof(TEntity).Name);
                var (statusCode, mensaje) = TraducirErrorDb(ex);
                return Result<bool>.Fail(mensaje, statusCode);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error inesperado al eliminar {Entidad}.", typeof(TEntity).Name);
                return Result<bool>.Fail(MensajeErrorInterno, 500);
            }
        }

        public async Task<Result<IEnumerable<TEntity>>> ListarAsync(List<string>? objIncludes = null)
        {
            try
            {
                IQueryable<TEntity> objPreconsulta = _context.Set<TEntity>().AsNoTracking();
                if (objIncludes != null)
                {
                    foreach (var include in objIncludes)
                        objPreconsulta = objPreconsulta.Include(include);
                }
                var lista = await objPreconsulta.ToListAsync();
                return Result<IEnumerable<TEntity>>.Ok(lista);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error inesperado al listar {Entidad}.", typeof(TEntity).Name);
                return Result<IEnumerable<TEntity>>.Fail(MensajeErrorInterno, 500);
            }
        }

        public async Task<Result<IEnumerable<TEntity>>> BuscarAsync(
            Expression<Func<TEntity, bool>> objPredicado,
            List<string>? objIncludes = null)
        {
            try
            {
                IQueryable<TEntity> objPreconsulta = _context.Set<TEntity>().AsNoTracking();
                if (objIncludes != null)
                {
                    foreach (var include in objIncludes)
                        objPreconsulta = objPreconsulta.Include(include);
                }
                var lista = await objPreconsulta.Where(objPredicado).ToListAsync();
                return Result<IEnumerable<TEntity>>.Ok(lista);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error inesperado al buscar {Entidad}.", typeof(TEntity).Name);
                return Result<IEnumerable<TEntity>>.Fail(MensajeErrorInterno, 500);
            }
        }

        public async Task<Result<TEntity?>> ObtenerEntidadAsync(
            Expression<Func<TEntity, bool>> objPredicado,
            List<string>? objIncludes = null)
        {
            try
            {
                IQueryable<TEntity> objPreconsulta = _context.Set<TEntity>();
                if (objIncludes != null)
                {
                    foreach (var include in objIncludes)
                        objPreconsulta = objPreconsulta.Include(include);
                }
                var entidad = await objPreconsulta.Where(objPredicado).FirstOrDefaultAsync();
                return Result<TEntity?>.Ok(entidad);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error inesperado al obtener {Entidad}.", typeof(TEntity).Name);
                return Result<TEntity?>.Fail(MensajeErrorInterno, 500);
            }
        }

        public async Task<Result<int?>> ContarAsync(
            Expression<Func<TEntity, bool>> objPredicado,
            List<string>? objIncludes = null)
        {
            try
            {
                IQueryable<TEntity> objPreconsulta = _context.Set<TEntity>().AsNoTracking();
                if (objIncludes != null)
                {
                    foreach (var include in objIncludes)
                        objPreconsulta = objPreconsulta.Include(include);
                }
                int cantidad = await objPreconsulta.Where(objPredicado).CountAsync();
                return Result<int?>.Ok(cantidad);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error inesperado al contar {Entidad}.", typeof(TEntity).Name);
                return Result<int?>.Fail(MensajeErrorInterno, 500);
            }
        }

        public IQueryable<TEntity> ObtenerQueryable(bool tracking = false)
        {
            return tracking
                ? _context.Set<TEntity>()
                : _context.Set<TEntity>().AsNoTracking();
        }

        public async Task<Result<List<TResult>>> EjecutarConsultaAsync<TResult>(
            Func<IQueryable<TEntity>, IQueryable<TResult>> consulta,
            bool tracking = false)
        {
            try
            {
                IQueryable<TEntity> baseQuery = ObtenerQueryable(tracking);
                var lista = await consulta(baseQuery).ToListAsync();
                return Result<List<TResult>>.Ok(lista);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error inesperado al ejecutar consulta sobre {Entidad}.", typeof(TEntity).Name);
                return Result<List<TResult>>.Fail(MensajeErrorInterno, 500);
            }
        }

        public async Task<Result<TResult?>> EjecutarPrimeroAsync<TResult>(
            Func<IQueryable<TEntity>, IQueryable<TResult>> consulta,
            bool tracking = false)
        {
            try
            {
                IQueryable<TEntity> baseQuery = ObtenerQueryable(tracking);
                var item = await consulta(baseQuery).FirstOrDefaultAsync();
                return Result<TResult?>.Ok(item);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error inesperado al ejecutar consulta individual sobre {Entidad}.", typeof(TEntity).Name);
                return Result<TResult?>.Fail(MensajeErrorInterno, 500);
            }
        }

        private static (int StatusCode, string Mensaje) TraducirErrorDb(DbUpdateException ex)
        {
            for (Exception? current = ex.InnerException; current != null; current = current.InnerException)
            {
                if (current is SqlException sqlEx)
                {
                    return sqlEx.Number switch
                    {
                        2601 or 2627 => (409, "Ya existe un registro con los mismos datos únicos."),
                        547 => (409, "La operación viola una restricción de integridad o relación de datos."),
                        1205 => (409, "Conflicto temporal de concurrencia en la base de datos. Intente nuevamente."),
                        2628 or 8152 => (400, "Uno de los campos excede la longitud máxima permitida."),
                        515 => (400, "Falta un campo obligatorio para completar la operación."),
                        _ => (400, "No se pudo completar la operación por una restricción de la base de datos.")
                    };
                }
            }

            string detalle = ex.InnerException?.Message ?? ex.Message;

            if (detalle.Contains("UNIQUE", StringComparison.OrdinalIgnoreCase) ||
                detalle.Contains("PRIMARY KEY", StringComparison.OrdinalIgnoreCase))
            {
                return (409, "Ya existe un registro con los mismos datos únicos.");
            }

            if (detalle.Contains("FOREIGN KEY", StringComparison.OrdinalIgnoreCase))
            {
                return (409, "La operación viola una restricción de integridad o relación de datos.");
            }

            if (detalle.Contains("CHECK", StringComparison.OrdinalIgnoreCase))
            {
                return (400, "Uno o más valores no cumplen las restricciones de integridad de datos.");
            }

            if (detalle.Contains("NOT NULL", StringComparison.OrdinalIgnoreCase))
            {
                return (400, "Falta un campo obligatorio para completar la operación.");
            }

            return (400, "No se pudo completar la operación por una restricción de la base de datos.");
        }
    }
}
