using System.Linq.Expressions;
using Hotel.Dominio.InterfazAD;
using Hotel.Utilitario;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Logging;

namespace Hotel.AccesoDatos.Implementaciones
{
    public class RepositorioAD<TEntity> : IRepositorioAD<TEntity> where TEntity : class
    {
        private const string MensajeErrorInterno = "Error interno de persistencia.";
        private const string MensajeConcurrencia = "El registro fue modificado por otro usuario. Recargue e intente nuevamente.";
        private const string MensajeDeadlock = "Conflicto temporal de concurrencia en la base de datos. Intente nuevamente.";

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
                entry.State = EntityState.Modified;
            }

            var rowVersionProperty = entry.Property("RowVersion");
            rowVersionProperty.OriginalValue = rowVersion;
            rowVersionProperty.IsModified = false;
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
                return ManejarErrorDbUpdate<TEntity>(ex, "insertar");
            }
            catch (Exception ex)
            {
                return ManejarErrorInesperado<TEntity>(ex, "insertar");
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
                    bool tieneCambiosEscribibles = entry.Properties.Any(p =>
                        p.IsModified &&
                        !p.Metadata.IsPrimaryKey() &&
                        p.Metadata.GetAfterSaveBehavior() == PropertySaveBehavior.Save);

                    if (entry.State == EntityState.Unchanged || !tieneCambiosEscribibles)
                    {
                        foreach (var prop in entry.Properties)
                        {
                            if (!prop.Metadata.IsPrimaryKey() &&
                                prop.Metadata.GetAfterSaveBehavior() == PropertySaveBehavior.Save)
                            {
                                prop.IsModified = true;
                            }
                        }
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
                return ManejarErrorDbUpdate<TEntity>(ex, "modificar");
            }
            catch (Exception ex)
            {
                return ManejarErrorInesperado<TEntity>(ex, "modificar");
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
                return ManejarErrorDbUpdate<bool>(ex, "eliminar");
            }
            catch (Exception ex)
            {
                return ManejarErrorInesperado<bool>(ex, "eliminar");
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
                return ManejarErrorInesperado<IEnumerable<TEntity>>(ex, "listar");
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
                return ManejarErrorInesperado<IEnumerable<TEntity>>(ex, "buscar");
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
                return ManejarErrorInesperado<TEntity?>(ex, "obtener");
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
                return ManejarErrorInesperado<int?>(ex, "contar");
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
                return ManejarErrorInesperado<List<TResult>>(ex, "ejecutar consulta sobre");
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
                return ManejarErrorInesperado<TResult?>(ex, "ejecutar consulta individual sobre");
            }
        }

        private Result<T> ManejarErrorDbUpdate<T>(DbUpdateException ex, string operacion)
        {
            var (statusCode, mensaje) = TraducirErrorDb(ex);
            if (statusCode >= 500)
            {
                _logger?.LogError(ex, "Error de infraestructura al {Operacion} {Entidad}.", operacion, typeof(TEntity).Name);
            }
            else
            {
                _logger?.LogWarning(ex, "Error de persistencia ({StatusCode}) al {Operacion} {Entidad}.", statusCode, operacion, typeof(TEntity).Name);
            }

            return Result<T>.Fail(mensaje, statusCode);
        }

        private Result<T> ManejarErrorInesperado<T>(Exception ex, string operacion)
        {
            if (EsDeadlockSql(ex))
            {
                _logger?.LogWarning(ex, "Deadlock SQL (1205) al {Operacion} {Entidad}.", operacion, typeof(TEntity).Name);
                return Result<T>.Fail(MensajeDeadlock, 409);
            }

            _logger?.LogError(ex, "Error inesperado al {Operacion} {Entidad}.", operacion, typeof(TEntity).Name);
            return Result<T>.Fail(MensajeErrorInterno, 500);
        }

        private static bool EsDeadlockSql(Exception ex)
        {
            for (Exception? current = ex; current != null; current = current.InnerException)
            {
                if (current is SqlException { Number: 1205 })
                {
                    return true;
                }
            }

            return false;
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
                        1205 => (409, MensajeDeadlock),
                        2628 or 8152 => (400, "Uno de los campos excede la longitud máxima permitida."),
                        515 => (400, "Falta un campo obligatorio para completar la operación."),
                        8115 => (400, "Uno de los valores numéricos excede el rango permitido."),
                        _ => (500, MensajeErrorInterno)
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

            if (detalle.Contains("CONSTRAINT", StringComparison.OrdinalIgnoreCase))
            {
                return (400, "No se pudo completar la operación por una restricción de la base de datos.");
            }

            return (500, MensajeErrorInterno);
        }
    }
}
