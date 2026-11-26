using Hotel.AccesoDatos.Contexto;
using Hotel.Dominio.Entidades;
using Hotel.Dominio.Enums;
using Hotel.Dominio.ReglasNegocio;
using Hotel.Utilitario;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Hotel.Tests.Infraestructura
{
    public sealed class HotelApiFactory : WebApplicationFactory<Program>
    {
        public const string TestJwtKey = "TestSuite_JwtSigningKey_HotelProyecto_2026_64Chars_AlphaNumeric1";
        public const string TestJwtIssuer = "Hotel.Api";
        public const string TestJwtAudience = "Hotel.WindowsForms";

        public const string LegacyAdminPasswordHash = "573A9E4FF687BC0104427E921407309A2DBE2FF5563A360056F0B8D45CBCE3C1";

        public const string AdminUsername = "admin";
        public const string AdminPassword = "admin123";
        public const string RecepcionUsername = "recepcion";
        public const string RecepcionPassword = "recep123";
        public const string Cliente1Username = "cliente1";
        public const string Cliente1Password = "cliente123";
        public const string Cliente2Username = "cliente2";
        public const string Cliente2Password = "cliente234";

        private readonly SqliteConnection _connection;
        private readonly DbContextOptions<HotelContext> _dbOptions;
        private bool _connectionDisposed;

        public RelojFalso Reloj { get; }
        public ApiSeedData Seed { get; private set; } = null!;

        public HotelApiFactory(DateTime? fechaUtcInicial = null)
        {
            Reloj = fechaUtcInicial.HasValue
                ? new RelojFalso(fechaUtcInicial.Value)
                : new RelojFalso(); // 2026-06-15 16:00 UTC = 2026-06-15 10:00 hora local del hotel

            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();

            _dbOptions = new DbContextOptionsBuilder<HotelContext>()
                .UseSqlite(_connection)
                .Options;

            InicializarYSembrarBaseDatos();
        }

        public SqliteHotelContext CrearContextoVerificacion() => new(_dbOptions);

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");

            var testConfig = new Dictionary<string, string?>
            {
                ["ConnectionStrings:HotelConnection"] = "DataSource=:memory:",
                ["JwtSettings:Key"] = TestJwtKey,
                ["JwtSettings:Issuer"] = TestJwtIssuer,
                ["JwtSettings:Audience"] = TestJwtAudience,
                ["JwtSettings:ExpirationMinutes"] = "480",
                ["HotelSettings:TimeZoneId"] = "Central America Standard Time",
                ["HotelSettings:PorcentajeIva"] = "0.16",
                ["HotelSettings:HoraAperturaRestaurante"] = "06:00:00",
                ["HotelSettings:HoraCierreRestaurante"] = "23:00:00",
                ["HotelSettings:MinutosLimiteModificacionPedido"] = "15"
            };

            // UseSetting aplica antes de que Program.cs lea builder.Configuration durante WebApplication.CreateBuilder
            foreach (var kvp in testConfig)
            {
                builder.UseSetting(kvp.Key, kvp.Value);
            }

            builder.ConfigureAppConfiguration((_, configBuilder) =>
            {
                configBuilder.AddInMemoryCollection(testConfig);
            });

            builder.ConfigureServices(services =>
            {
                var descriptorsToRemove = services
                    .Where(d =>
                        d.ServiceType == typeof(HotelContext) ||
                        d.ServiceType == typeof(DbContextOptions<HotelContext>) ||
                        d.ServiceType == typeof(DbContextOptions) ||
                        d.ServiceType == typeof(IDbContextOptionsConfiguration<HotelContext>) ||
                        (d.ServiceType.IsGenericType &&
                         d.ServiceType.GetGenericTypeDefinition().Name.StartsWith(
                             "IDbContextOptionsConfiguration",
                             StringComparison.Ordinal)))
                    .ToList();

                foreach (var descriptor in descriptorsToRemove)
                {
                    services.Remove(descriptor);
                }

                services.AddSingleton<DbContextOptions<HotelContext>>(_dbOptions);
                services.AddSingleton<DbContextOptions>(_dbOptions);
                services.AddScoped<HotelContext>(_ => new SqliteHotelContext(_dbOptions));

                services.RemoveAll<IRelojHotel>();
                services.AddSingleton<IRelojHotel>(Reloj);
            });
        }

        private void InicializarYSembrarBaseDatos()
        {
            using var ctx = new SqliteHotelContext(_dbOptions);
            ctx.Database.EnsureCreated();
            ctx.Database.ExecuteSqlRaw(SqliteHotelContext.TriggerRowVersionSql);

            DateOnly hoy = Reloj.HoyHotel;
            DateTime ahoraUtc = Reloj.UtcNow;

            var tipoSimple = new TiposHabitacion
            {
                Nombre = "Simple",
                Descripcion = "Habitación individual de pruebas API.",
                CapacidadAdultos = 1,
                CapacidadNinos = 1,
                PrecioBasePorNoche = 100.00m
            };
            var tipoDoble = new TiposHabitacion
            {
                Nombre = "Doble Estándar",
                Descripcion = "Habitación doble de pruebas API.",
                CapacidadAdultos = 2,
                CapacidadNinos = 2,
                PrecioBasePorNoche = 150.00m
            };
            var tipoSuite = new TiposHabitacion
            {
                Nombre = "Suite Ejecutiva",
                Descripcion = "Suite ejecutiva de pruebas API.",
                CapacidadAdultos = 2,
                CapacidadNinos = 2,
                PrecioBasePorNoche = 250.00m
            };
            ctx.TiposHabitacions.AddRange(tipoSimple, tipoDoble, tipoSuite);
            ctx.SaveChanges();

            var hab101 = new Habitacione
            {
                Numero = "101",
                Piso = 1,
                TipoHabitacionId = tipoSimple.Id,
                EstadoOperativo = EstadoHabitacion.Ocupada,
                TieneWifi6 = true,
                Activa = true
            };
            var hab201 = new Habitacione
            {
                Numero = "201",
                Piso = 2,
                TipoHabitacionId = tipoDoble.Id,
                EstadoOperativo = EstadoHabitacion.Reservada,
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
            var hab302 = new Habitacione
            {
                Numero = "302",
                Piso = 3,
                TipoHabitacionId = tipoSimple.Id,
                EstadoOperativo = EstadoHabitacion.EnLimpieza,
                TieneWifi6 = true,
                Activa = true
            };
            var hab303 = new Habitacione
            {
                Numero = "303",
                Piso = 3,
                TipoHabitacionId = tipoDoble.Id,
                EstadoOperativo = EstadoHabitacion.EnMantenimiento,
                TieneWifi6 = true,
                Activa = true
            };
            ctx.Habitaciones.AddRange(hab101, hab201, hab301, hab302, hab303);

            var cliente1 = new Cliente
            {
                TipoDocumento = TipoDocumentoConst.Cedula,
                NumeroDocumento = "1-1111-1111",
                Nombres = "Carlos",
                Apellidos = "Solís",
                Nacionalidad = "Costarricense",
                Email = "carlos.solis@test.com",
                Telefono = "+506 8888-1111",
                EsClienteFrecuente = true,
                FechaRegistro = ahoraUtc.AddDays(-30)
            };
            var cliente2 = new Cliente
            {
                TipoDocumento = TipoDocumentoConst.DNI,
                NumeroDocumento = "45891234",
                Nombres = "Valeria",
                Apellidos = "Mendoza",
                Nacionalidad = "Peruana",
                Email = "valeria.mendoza@test.com",
                Telefono = "+51 999-445-210",
                EsClienteFrecuente = false,
                FechaRegistro = ahoraUtc.AddDays(-15)
            };
            var cliente3 = new Cliente
            {
                TipoDocumento = TipoDocumentoConst.Pasaporte,
                NumeroDocumento = "P-998877",
                Nombres = "Diego",
                Apellidos = "Castro",
                Nacionalidad = "Costarricense",
                Email = "diego.castro@test.com",
                Telefono = "+506 8777-3333",
                EsClienteFrecuente = false,
                FechaRegistro = ahoraUtc.AddDays(-5)
            };
            ctx.Clientes.AddRange(cliente1, cliente2, cliente3);

            var catEntradas = new CategoriasPlatillo
            {
                Nombre = "Entradas",
                Descripcion = "Entradas frescas de cocina.",
                Activo = true
            };
            ctx.CategoriasPlatillos.Add(catEntradas);
            ctx.SaveChanges();

            var platilloCeviche = new Platillo
            {
                CategoriaId = catEntradas.Id,
                Nombre = "Ceviche de Corvina",
                Descripcion = "Entrada fresca con limón y culantro.",
                Precio = 15.00m,
                TiempoPreparacionMinutos = 10,
                Disponible = true,
                Activo = true
            };
            var platilloSalmon = new Platillo
            {
                CategoriaId = catEntradas.Id,
                Nombre = "Salmón a la Parrilla",
                Descripcion = "Filete de salmón con vegetales.",
                Precio = 28.00m,
                TiempoPreparacionMinutos = 20,
                Disponible = true,
                Activo = true
            };
            ctx.Platillos.AddRange(platilloCeviche, platilloSalmon);

            var usrAdmin = new Usuario
            {
                Username = AdminUsername,
                PasswordHash = LegacyAdminPasswordHash,
                NombreCompleto = "Administrador Sistema",
                Rol = RolUsuarioConst.Administrador,
                ClienteId = null,
                Activo = true,
                FechaCreacion = ahoraUtc.AddDays(-60)
            };
            var usrRecepcion = new Usuario
            {
                Username = RecepcionUsername,
                PasswordHash = SeguridadHelper.HashPassword(RecepcionPassword),
                NombreCompleto = "Recepcionista Turno",
                Rol = RolUsuarioConst.Recepcionista,
                ClienteId = null,
                Activo = true,
                FechaCreacion = ahoraUtc.AddDays(-45)
            };
            var usrCliente1 = new Usuario
            {
                Username = Cliente1Username,
                PasswordHash = SeguridadHelper.HashPassword(Cliente1Password),
                NombreCompleto = "Carlos Solís",
                Rol = RolUsuarioConst.Cliente,
                ClienteId = cliente1.Id,
                Activo = true,
                FechaCreacion = ahoraUtc.AddDays(-30)
            };
            var usrCliente2 = new Usuario
            {
                Username = Cliente2Username,
                PasswordHash = SeguridadHelper.HashPassword(Cliente2Password),
                NombreCompleto = "Valeria Mendoza",
                Rol = RolUsuarioConst.Cliente,
                ClienteId = cliente2.Id,
                Activo = true,
                FechaCreacion = ahoraUtc.AddDays(-15)
            };
            ctx.Usuarios.AddRange(usrAdmin, usrRecepcion, usrCliente1, usrCliente2);
            ctx.SaveChanges();

            var reserva1EnCurso = new Reservacione
            {
                Codigo = "RES-API-0001",
                ClienteId = cliente1.Id,
                HabitacionId = hab101.Id,
                FechaInicio = hoy.AddDays(-1),
                FechaFin = hoy.AddDays(2),
                Estado = EstadoReservacion.EnCurso,
                CantidadHuespedes = 1,
                SubtotalHospedaje = 300.00m,
                RecargoTemporada = 0m,
                RecargoPersonasExtra = 0m,
                DescuentoCliente = 0m,
                Impuestos = 48.00m,
                AjustesCheckOut = 0m,
                CostoTotal = 348.00m,
                MontoAnticipoRequerido = 104.40m,
                FechaCheckInReal = ahoraUtc.AddHours(-18),
                LlavesAsignadas = "LLAVE-101",
                Observaciones = "Estadía en curso de prueba.",
                FechaCreacion = ahoraUtc.AddDays(-5)
            };
            var reserva2Confirmada = new Reservacione
            {
                Codigo = "RES-API-0002",
                ClienteId = cliente2.Id,
                HabitacionId = hab201.Id,
                FechaInicio = hoy,
                FechaFin = hoy.AddDays(3),
                Estado = EstadoReservacion.Confirmada,
                CantidadHuespedes = 2,
                SubtotalHospedaje = 450.00m,
                RecargoTemporada = 0m,
                RecargoPersonasExtra = 0m,
                DescuentoCliente = 0m,
                Impuestos = 72.00m,
                AjustesCheckOut = 0m,
                CostoTotal = 522.00m,
                MontoAnticipoRequerido = 156.60m,
                Observaciones = "Llegada programada hoy.",
                FechaCreacion = ahoraUtc.AddDays(-3)
            };
            var reserva1Pendiente = new Reservacione
            {
                Codigo = "RES-API-0003",
                ClienteId = cliente1.Id,
                HabitacionId = hab301.Id,
                FechaInicio = hoy.AddDays(5),
                FechaFin = hoy.AddDays(7),
                Estado = EstadoReservacion.PendientePago,
                CantidadHuespedes = 2,
                SubtotalHospedaje = 500.00m,
                RecargoTemporada = 0m,
                RecargoPersonasExtra = 0m,
                DescuentoCliente = 0m,
                Impuestos = 80.00m,
                AjustesCheckOut = 0m,
                CostoTotal = 580.00m,
                MontoAnticipoRequerido = 174.00m,
                Observaciones = "Reserva futura pendiente de anticipo.",
                FechaCreacion = ahoraUtc.AddDays(-1)
            };
            ctx.Reservaciones.AddRange(reserva1EnCurso, reserva2Confirmada, reserva1Pendiente);
            ctx.SaveChanges();

            var pago1 = new Pago
            {
                ReservacionId = reserva1EnCurso.Id,
                Monto = 150.00m,
                MetodoPago = MetodoPagoConst.TarjetaCredito,
                FechaPago = ahoraUtc.AddHours(-20),
                ReferenciaTransaccion = "VISA-API-0001",
                TipoComprobante = TipoComprobanteConst.Recibo,
                NumeroComprobante = "REC-API-0001",
                Notas = "Anticipo inicial estadía en curso."
            };
            var pago2 = new Pago
            {
                ReservacionId = reserva2Confirmada.Id,
                Monto = 200.00m,
                MetodoPago = MetodoPagoConst.TransferenciaBancaria,
                FechaPago = ahoraUtc.AddHours(-2),
                ReferenciaTransaccion = "SINPE-API-0002",
                TipoComprobante = TipoComprobanteConst.Recibo,
                NumeroComprobante = "REC-API-0002",
                Notas = "Anticipo llegada de hoy."
            };
            ctx.Pagos.AddRange(pago1, pago2);

            var pedido1 = new PedidosRestaurante
            {
                ReservacionId = reserva1EnCurso.Id,
                FechaPedido = ahoraUtc.AddHours(-1),
                FechaHoraDeseada = ahoraUtc.AddHours(1),
                EstadoPedido = EstadoPedidoConst.EnCocina,
                Subtotal = 30.00m,
                RecargoServicio = 3.00m,
                Total = 33.00m,
                EsRoomService = true,
                NumeroMesa = null,
                InstruccionesEspeciales = "Sin picante."
            };
            ctx.PedidosRestaurantes.Add(pedido1);
            ctx.SaveChanges();

            ctx.DetallePedidos.Add(new DetallePedido
            {
                PedidoId = pedido1.Id,
                PlatilloId = platilloCeviche.Id,
                Cantidad = 2,
                PrecioUnitario = 15.00m,
                Subtotal = 30.00m
            });
            ctx.SaveChanges();

            Seed = new ApiSeedData
            {
                TipoSimpleId = tipoSimple.Id,
                TipoDobleId = tipoDoble.Id,
                TipoSuiteId = tipoSuite.Id,
                Hab101Id = hab101.Id,
                Hab201Id = hab201.Id,
                Hab301Id = hab301.Id,
                Hab302Id = hab302.Id,
                Hab303Id = hab303.Id,
                Cliente1Id = cliente1.Id,
                Cliente2Id = cliente2.Id,
                Cliente3SinUsuarioId = cliente3.Id,
                AdminUsuarioId = usrAdmin.Id,
                RecepcionUsuarioId = usrRecepcion.Id,
                Cliente1UsuarioId = usrCliente1.Id,
                Cliente2UsuarioId = usrCliente2.Id,
                CategoriaEntradasId = catEntradas.Id,
                PlatilloCevicheId = platilloCeviche.Id,
                PlatilloSalmonId = platilloSalmon.Id,
                ReservaCliente1EnCursoId = reserva1EnCurso.Id,
                ReservaCliente1EnCursoCodigo = reserva1EnCurso.Codigo,
                ReservaCliente2ConfirmadaId = reserva2Confirmada.Id,
                ReservaCliente2ConfirmadaCodigo = reserva2Confirmada.Codigo,
                ReservaCliente1PendienteId = reserva1Pendiente.Id,
                ReservaCliente1PendienteCodigo = reserva1Pendiente.Codigo,
                PagoReserva1Id = pago1.Id,
                PagoReserva2Id = pago2.Id,
                PedidoReserva1Id = pedido1.Id
            };
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);

            if (disposing && !_connectionDisposed)
            {
                _connectionDisposed = true;
                _connection.Dispose();
            }
        }

        public override async ValueTask DisposeAsync()
        {
            await base.DisposeAsync();

            if (!_connectionDisposed)
            {
                _connectionDisposed = true;
                await _connection.DisposeAsync();
            }
        }
    }

    public sealed class ApiSeedData
    {
        public int TipoSimpleId { get; init; }
        public int TipoDobleId { get; init; }
        public int TipoSuiteId { get; init; }

        public int Hab101Id { get; init; }
        public int Hab201Id { get; init; }
        public int Hab301Id { get; init; }
        public int Hab302Id { get; init; }
        public int Hab303Id { get; init; }

        public int Cliente1Id { get; init; }
        public int Cliente2Id { get; init; }
        public int Cliente3SinUsuarioId { get; init; }

        public int AdminUsuarioId { get; init; }
        public int RecepcionUsuarioId { get; init; }
        public int Cliente1UsuarioId { get; init; }
        public int Cliente2UsuarioId { get; init; }

        public int CategoriaEntradasId { get; init; }
        public int PlatilloCevicheId { get; init; }
        public int PlatilloSalmonId { get; init; }

        public int ReservaCliente1EnCursoId { get; init; }
        public string ReservaCliente1EnCursoCodigo { get; init; } = string.Empty;
        public int ReservaCliente2ConfirmadaId { get; init; }
        public string ReservaCliente2ConfirmadaCodigo { get; init; } = string.Empty;
        public int ReservaCliente1PendienteId { get; init; }
        public string ReservaCliente1PendienteCodigo { get; init; } = string.Empty;

        public int PagoReserva1Id { get; init; }
        public int PagoReserva2Id { get; init; }
        public int PedidoReserva1Id { get; init; }
    }
}
