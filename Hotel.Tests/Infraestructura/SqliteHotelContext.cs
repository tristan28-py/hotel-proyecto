using Hotel.AccesoDatos.Contexto;
using Hotel.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Tests.Infraestructura
{
    public class SqliteHotelContext : HotelContext
    {
        public const string TriggerRowVersionSql = @"
CREATE TRIGGER IF NOT EXISTS TR_Reservaciones_RowVersion_Update
AFTER UPDATE ON Reservaciones
BEGIN
    UPDATE Reservaciones SET RowVersion = randomblob(8) WHERE Id = NEW.Id;
END;";

        public SqliteHotelContext(DbContextOptions<HotelContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties())
                {
                    string? defaultSql = property.GetDefaultValueSql();
                    if (!string.IsNullOrWhiteSpace(defaultSql) &&
                        defaultSql.Contains("sysutcdatetime", StringComparison.OrdinalIgnoreCase))
                    {
                        property.SetDefaultValueSql("CURRENT_TIMESTAMP");
                    }
                }
            }

            modelBuilder.Entity<Reservacione>(entity =>
            {
                entity.ToTable("Reservaciones", tb => tb.UseSqlReturningClause(false));
                entity.Property(e => e.RowVersion)
                    .IsRowVersion()
                    .IsConcurrencyToken()
                    .HasDefaultValueSql("(randomblob(8))");
            });
        }
    }
}
