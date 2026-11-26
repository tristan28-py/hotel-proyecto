using AutoMapper;
using Hotel.AccesoDatos.Contexto;
using Hotel.AccesoDatos.Implementaciones;
using Hotel.Dominio.Entidades;
using Hotel.Dominio.Enums;
using Hotel.Dominio.ReglasNegocio;
using Hotel.LogicaNegocio.Mappers;
using Hotel.Utilitario;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace Hotel.Tests.Infraestructura
{
    public sealed class HotelTestFixture : IAsyncDisposable, IDisposable
    {
        private readonly SqliteConnection _connection;
        private bool _disposed;

        public DbContextOptions<HotelContext> DbOptions { get; }
        public SqliteHotelContext Context { get; }
        public UnidadTrabajoEF UnidadTrabajo { get; }
        public IMapper Mapper { get; }
        public RelojFalso Reloj { get; }
        public OpcionesHotel Opciones { get; }

        public HotelTestFixture(DateTime? fechaUtcInicial = null, OpcionesHotel? opciones = null)
        {
            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();

            DbOptions = new DbContextOptionsBuilder<HotelContext>()
                .UseSqlite(_connection)
                .Options;

            Context = new SqliteHotelContext(DbOptions);
            UnidadTrabajo = new UnidadTrabajoEF(Context);

            var mapperConfig = new MapperConfiguration(
                cfg => cfg.AddProfile<AutoMapperProfile>(),
                NullLoggerFactory.Instance);
            Mapper = mapperConfig.CreateMapper();

            Reloj = fechaUtcInicial.HasValue
                ? new RelojFalso(fechaUtcInicial.Value)
                : new RelojFalso();
            Opciones = opciones ?? new OpcionesHotel();
        }

        public static async Task<HotelTestFixture> CrearAsync(
            bool conDatosBase = false,
            DateTime? fechaUtcInicial = null,
            OpcionesHotel? opciones = null)
        {
            var fixture = new HotelTestFixture(fechaUtcInicial, opciones);
            try
            {
                await fixture.EnsureCreatedAsync();
                if (conDatosBase)
                {
                    await fixture.SeedBaseAsync();
                }

                return fixture;
            }
            catch
            {
                await fixture.DisposeAsync();
                throw;
            }
        }

        public async Task EnsureCreatedAsync()
        {
            await Context.Database.EnsureCreatedAsync();
            await Context.Database.ExecuteSqlRawAsync(SqliteHotelContext.TriggerRowVersionSql);
        }

        public SqliteHotelContext CrearContextoAdicional() => new(DbOptions);

        public UnidadTrabajoEF CrearUnidadTrabajoAdicional() => new(CrearContextoAdicional());

        public async Task SeedBaseAsync()
        {
            if (await Context.TiposHabitacions.AnyAsync())
            {
                return;
            }

            var tipoSimple = new TiposHabitacion
            {
                Nombre = "Simple",
                Descripcion = "Habitación individual de prueba.",
                CapacidadAdultos = 1,
                CapacidadNinos = 1,
                PrecioBasePorNoche = 100.00m
            };
            var tipoDoble = new TiposHabitacion
            {
                Nombre = "Doble Estándar",
                Descripcion = "Habitación doble de prueba.",
                CapacidadAdultos = 2,
                CapacidadNinos = 2,
                PrecioBasePorNoche = 150.00m
            };
            var tipoSuite = new TiposHabitacion
            {
                Nombre = "Suite Ejecutiva",
                Descripcion = "Suite ejecutiva de prueba.",
                CapacidadAdultos = 2,
                CapacidadNinos = 2,
                PrecioBasePorNoche = 250.00m
            };
            Context.TiposHabitacions.AddRange(tipoSimple, tipoDoble, tipoSuite);
            await Context.SaveChangesAsync();

            var hab101 = new Habitacione
            {
                Numero = "101",
                Piso = 1,
                TipoHabitacionId = tipoSimple.Id,
                EstadoOperativo = EstadoHabitacion.Disponible,
                TieneWifi6 = true,
                Activa = true
            };
            var hab201 = new Habitacione
            {
                Numero = "201",
                Piso = 2,
                TipoHabitacionId = tipoDoble.Id,
                EstadoOperativo = EstadoHabitacion.Disponible,
                TieneVistaMar = true,
                TieneWifi6 = true,
                TieneFrigobar = true,
                Activa = true
            };
            var hab301 = new Habitacione
            {
                Numero = "301",
                Piso = 3,
                TipoHabitacionId = tipoSuite.Id,
                EstadoOperativo = EstadoHabitacion.Disponible,
                TieneJacuzzi = true,
                TieneVistaMar = true,
                TieneWifi6 = true,
                TieneFrigobar = true,
                Activa = true
            };
            Context.Habitaciones.AddRange(hab101, hab201, hab301);

            var cliente1 = new Cliente
            {
                TipoDocumento = "Cedula",
                NumeroDocumento = "1-1111-1111",
                Nombres = "Carlos",
                Apellidos = "Solís",
                Nacionalidad = "Costarricense",
                Email = "carlos.solis@test.com",
                Telefono = "+506 8888-1111",
                EsClienteFrecuente = true,
                FechaRegistro = Reloj.UtcNow
            };
            var cliente2 = new Cliente
            {
                TipoDocumento = "DNI",
                NumeroDocumento = "45891234",
                Nombres = "Valeria",
                Apellidos = "Mendoza",
                Nacionalidad = "Peruana",
                Email = "valeria.mendoza@test.com",
                Telefono = "+51 999-445-210",
                EsClienteFrecuente = false,
                FechaRegistro = Reloj.UtcNow
            };
            Context.Clientes.AddRange(cliente1, cliente2);

            var catEntradas = new CategoriasPlatillo
            {
                Nombre = "Entradas",
                Descripcion = "Entradas de prueba.",
                Activo = true
            };
            var catFuertes = new CategoriasPlatillo
            {
                Nombre = "Platos Fuertes",
                Descripcion = "Platos fuertes de prueba.",
                Activo = true
            };
            Context.CategoriasPlatillos.AddRange(catEntradas, catFuertes);
            await Context.SaveChangesAsync();

            Context.Platillos.AddRange(
                new Platillo
                {
                    CategoriaId = catEntradas.Id,
                    Nombre = "Ceviche de Corvina",
                    Descripcion = "Entrada fresca.",
                    Precio = 15.00m,
                    TiempoPreparacionMinutos = 10,
                    Disponible = true,
                    Activo = true
                },
                new Platillo
                {
                    CategoriaId = catFuertes.Id,
                    Nombre = "Salmón a la Parrilla",
                    Descripcion = "Plato fuerte.",
                    Precio = 28.00m,
                    TiempoPreparacionMinutos = 20,
                    Disponible = true,
                    Activo = true
                });

            Context.Usuarios.AddRange(
                new Usuario
                {
                    Username = "admin",
                    PasswordHash = SeguridadHelper.HashPassword("admin123"),
                    NombreCompleto = "Administrador Test",
                    Rol = RolUsuarioConst.Administrador,
                    ClienteId = null,
                    Activo = true,
                    FechaCreacion = Reloj.UtcNow
                },
                new Usuario
                {
                    Username = "recepcion",
                    PasswordHash = SeguridadHelper.HashPassword("recep123"),
                    NombreCompleto = "Recepcionista Test",
                    Rol = RolUsuarioConst.Recepcionista,
                    ClienteId = null,
                    Activo = true,
                    FechaCreacion = Reloj.UtcNow
                },
                new Usuario
                {
                    Username = "cliente1",
                    PasswordHash = SeguridadHelper.HashPassword("cliente123"),
                    NombreCompleto = "Carlos Solís",
                    Rol = RolUsuarioConst.Cliente,
                    ClienteId = cliente1.Id,
                    Activo = true,
                    FechaCreacion = Reloj.UtcNow
                });

            await Context.SaveChangesAsync();
            Context.ChangeTracker.Clear();
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            UnidadTrabajo.Dispose();
            _connection.Dispose();
        }

        public async ValueTask DisposeAsync()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            await UnidadTrabajo.DisposeAsync();
            await _connection.DisposeAsync();
        }
    }
}
