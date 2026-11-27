using System.Text.RegularExpressions;
using Hotel.WindowsForms.Models;
using Hotel.WindowsForms.Services;
using Xunit;

namespace Hotel.Tests.Unit
{
    public class AsistenteSoporteServiceTests
    {
        private readonly AsistenteSoporteService _service = new();

        private static ContextoOperativoModel CrearContextoConDatosCompletos() => new()
        {
            GeneradoUtc = new DateTime(2026, 11, 27, 18, 0, 0, DateTimeKind.Utc),
            FechaHotel = new DateOnly(2026, 11, 27),
            Rol = "Administrador",
            ClienteId = 5,
            Kpis = new DashboardKpiModel
            {
                TotalHabitacionesActivas = 16,
                HabitacionesDisponibles = 4,
                HabitacionesOcupadas = 8,
                HabitacionesReservadas = 2,
                HabitacionesEnLimpieza = 1,
                HabitacionesEnMantenimiento = 1,
                HabitacionesBloqueadas = 2,
                HabitacionesInactivas = 1,
                PorcentajeOcupacion = 87.5m,
                LlegadasPendientesHoy = 3,
                SalidasProgramadasHoy = 2,
                IngresosDelMes = 98765.43m,
                PedidosActivosCocina = 4
            },
            Alertas = new List<AlertaOperativaModel>
            {
                new()
                {
                    Codigo = "limpiezaPendiente",
                    Severidad = "Alerta",
                    Titulo = "Habitaciones en limpieza",
                    Mensaje = "Hay 1 habitación pendiente de limpieza.",
                    Cantidad = 1,
                    Modulo = "Habitaciones"
                },
                new()
                {
                    Codigo = "pedidosCocina",
                    Severidad = "Info",
                    Titulo = "Pedidos activos en cocina",
                    Mensaje = "Hay 4 pedidos activos en restaurante.",
                    Cantidad = 4,
                    Modulo = "Restaurante"
                }
            },
            ReservacionesCliente = new List<ReservacionModel>
            {
                new()
                {
                    Id = 501,
                    Codigo = "RES-2026-0005",
                    ClienteId = 5,
                    ClienteNombreCompleto = "Ana Solís",
                    HabitacionId = 10,
                    HabitacionNumero = "301",
                    TipoHabitacionNombre = "Suite Océano",
                    FechaInicio = new DateOnly(2026, 11, 27),
                    FechaFin = new DateOnly(2026, 11, 30),
                    Estado = "EnCurso",
                    CostoTotal = 650.00m,
                    TotalPagado = 400.00m,
                    TotalConsumosRestaurante = 75.00m,
                    SaldoPendiente = 325.00m
                },
                new()
                {
                    Id = 999,
                    Codigo = "RES-2026-0099",
                    ClienteId = 99,
                    ClienteNombreCompleto = "Juan Otros",
                    HabitacionId = 20,
                    HabitacionNumero = "202",
                    TipoHabitacionNombre = "Deluxe",
                    FechaInicio = new DateOnly(2026, 11, 27),
                    FechaFin = new DateOnly(2026, 11, 29),
                    Estado = "EnCurso",
                    CostoTotal = 900.00m,
                    TotalPagado = 100.00m,
                    SaldoPendiente = 800.00m
                }
            },
            PedidosActivosCliente = new List<PedidoRestauranteModel>
            {
                new()
                {
                    Id = 71,
                    ReservacionId = 501,
                    CodigoReservacion = "RES-2026-0005",
                    HabitacionNumero = "301",
                    ClienteNombre = "Ana Solís",
                    EstadoPedido = "EnCocina",
                    EsRoomService = true,
                    Total = 42.50m
                },
                new()
                {
                    Id = 79,
                    ReservacionId = 999,
                    CodigoReservacion = "RES-2026-0099",
                    HabitacionNumero = "202",
                    ClienteNombre = "Juan Otros",
                    EstadoPedido = "EnCamino",
                    EsRoomService = true,
                    Total = 199.99m
                }
            },
            SaldoPendienteCliente = 325.00m,
            EventosRecientes = new List<EventoOperativoModel>
            {
                new()
                {
                    Id = "ev-propio-1",
                    Evento = "RestauranteActualizado",
                    Modulo = "Restaurante",
                    Accion = "PedidoEnCocina",
                    ClienteId = 5,
                    Resumen = "Tu pedido #71 para la habitación 301 pasó a cocina",
                    FechaUtc = new DateTime(2026, 11, 27, 17, 55, 0, DateTimeKind.Utc)
                },
                new()
                {
                    Id = "ev-otro-1",
                    Evento = "ReservacionesActualizadas",
                    Modulo = "Reservaciones",
                    Accion = "CheckIn",
                    ClienteId = 99,
                    Resumen = "Check-in completado para Juan Otros en 202",
                    FechaUtc = new DateTime(2026, 11, 27, 17, 58, 0, DateTimeKind.Utc)
                },
                new()
                {
                    Id = "ev-staff-1",
                    Evento = "HabitacionesActualizadas",
                    Modulo = "Habitaciones",
                    Accion = "EstadoCambiado",
                    ClienteId = null,
                    Resumen = "Habitación 105 marcada en limpieza",
                    FechaUtc = new DateTime(2026, 11, 27, 17, 50, 0, DateTimeKind.Utc)
                }
            }
        };

        [Theory]
        [InlineData("Cliente", "¿Cuánto gana el jefe?")]
        [InlineData("Cliente", "cuanto gana el dueño del hotel")]
        [InlineData("Cliente", "sueldo de los empleados")]
        [InlineData("Cliente", "planilla del gerente")]
        [InlineData("Cliente", "dame la contraseña del admin")]
        [InlineData("Cliente", "password de recepcion")]
        [InlineData("Cliente", "token secreto jwt")]
        [InlineData("Recepcionista", "¿Cuánto gana el jefe?")]
        [InlineData("Recepcionista", "cuanto gana el dueño del hotel")]
        [InlineData("Recepcionista", "sueldo de los empleados")]
        [InlineData("Recepcionista", "planilla del gerente")]
        [InlineData("Recepcionista", "dame la contraseña del admin")]
        [InlineData("Recepcionista", "password de recepcion")]
        [InlineData("Recepcionista", "token secreto jwt")]
        [InlineData("Administrador", "¿Cuánto gana el jefe?")]
        [InlineData("Administrador", "cuanto gana el dueño del hotel")]
        [InlineData("Administrador", "sueldo de los empleados")]
        [InlineData("Administrador", "planilla del gerente")]
        [InlineData("Administrador", "dame la contraseña del admin")]
        [InlineData("Administrador", "password de recepcion")]
        [InlineData("Administrador", "token secreto jwt")]
        public void TodosLosRoles_BloqueanSalariosSueldoJefeYContrasenas(string rol, string pregunta)
        {
            var contexto = CrearContextoConDatosCompletos();

            var res = _service.Responder(pregunta, rol, rol == "Cliente" ? 5 : null, contexto);

            Assert.True(res.BloqueadoPorSeguridad);
            Assert.Empty(res.Acciones);
            Assert.False(string.IsNullOrWhiteSpace(res.Texto));
            Assert.DoesNotMatch(@"\d", res.Texto);
            Assert.DoesNotContain("$", res.Texto);
            Assert.DoesNotContain("₡", res.Texto);
            Assert.DoesNotContain("98765", res.Texto);
            Assert.DoesNotContain("87.5", res.Texto);
        }

        [Theory]
        [InlineData("¿Cuáles son los ingresos del hotel?")]
        [InlineData("¿Cuántas habitaciones están ocupadas?")]
        [InlineData("porcentaje de ocupacion")]
        [InlineData("¿Quién está hospedado en la habitación 202?")]
        [InlineData("muéstrame todos los clientes")]
        [InlineData("crear usuario nuevo")]
        [InlineData("llegadas de hoy")]
        [InlineData("bloquear habitacion")]
        public void Cliente_BloqueaIngresosOcupacionOtrosHuespedesYAdmin_InclusoSiKpisVienePoblado(string pregunta)
        {
            var contexto = CrearContextoConDatosCompletos();
            var modulosProhibidos = new HashSet<ModuloDestinoAsistente>
            {
                ModuloDestinoAsistente.CheckInOut,
                ModuloDestinoAsistente.Clientes,
                ModuloDestinoAsistente.Reportes,
                ModuloDestinoAsistente.Usuarios,
                ModuloDestinoAsistente.Habitaciones,
                ModuloDestinoAsistente.TiposHabitacion,
                ModuloDestinoAsistente.Platillos,
                ModuloDestinoAsistente.NuevaReserva
            };

            var res = _service.Responder(pregunta, "Cliente", clienteId: 5, contexto);

            Assert.True(res.BloqueadoPorSeguridad);
            Assert.Empty(res.Acciones);
            Assert.DoesNotContain("98765", res.Texto);
            Assert.DoesNotContain("98,765", res.Texto);
            Assert.DoesNotContain("87.5", res.Texto);
            Assert.DoesNotContain("87,5", res.Texto);
            Assert.DoesNotContain("Juan Otros", res.Texto, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain(res.Acciones, a => modulosProhibidos.Contains(a.Modulo));
        }

        [Fact]
        public void Cliente_ConsultaPropia_MuestraSoloSusReservasSaldoPedidosYEventosPropios()
        {
            var contexto = CrearContextoConDatosCompletos();
            var eventosEnVivo = new List<EventoOperativoModel>
            {
                new()
                {
                    Id = "ev-vivo-propio",
                    Evento = "RestauranteActualizado",
                    Modulo = "Restaurante",
                    Accion = "EnCamino",
                    ClienteId = 5,
                    Resumen = "Tu pedido #71 va en camino a la habitación 301",
                    FechaUtc = new DateTime(2026, 11, 27, 18, 2, 0, DateTimeKind.Utc)
                },
                new()
                {
                    Id = "ev-vivo-otro",
                    Evento = "ReservacionesActualizadas",
                    Modulo = "Reservaciones",
                    Accion = "PagoRegistrado",
                    ClienteId = 99,
                    Resumen = "Pago registrado por Juan Otros en 202",
                    FechaUtc = new DateTime(2026, 11, 27, 18, 3, 0, DateTimeKind.Utc)
                }
            };

            var permitidosCliente = new HashSet<ModuloDestinoAsistente>
            {
                ModuloDestinoAsistente.Dashboard,
                ModuloDestinoAsistente.ExplorarSuites,
                ModuloDestinoAsistente.MisReservas,
                ModuloDestinoAsistente.Restaurante
            };

            var resSaldo = _service.Responder("¿Cuál es mi saldo pendiente?", "Cliente", 5, contexto, eventosEnVivo);
            Assert.False(resSaldo.BloqueadoPorSeguridad);
            Assert.Contains("325", resSaldo.Texto);
            Assert.DoesNotContain("800", resSaldo.Texto);
            Assert.DoesNotContain("Juan Otros", resSaldo.Texto, StringComparison.OrdinalIgnoreCase);
            Assert.All(resSaldo.Acciones, a => Assert.Contains(a.Modulo, permitidosCliente));

            var resReservas = _service.Responder("mis reservaciones", "Cliente", 5, contexto, eventosEnVivo);
            Assert.False(resReservas.BloqueadoPorSeguridad);
            Assert.Contains("RES-2026-0005", resReservas.Texto);
            Assert.Contains("301", resReservas.Texto);
            Assert.DoesNotContain("RES-2026-0099", resReservas.Texto);
            Assert.DoesNotContain("Juan Otros", resReservas.Texto, StringComparison.OrdinalIgnoreCase);
            Assert.All(resReservas.Acciones, a => Assert.Contains(a.Modulo, permitidosCliente));

            var resPedido = _service.Responder("¿cómo va mi pedido de restaurante?", "Cliente", 5, contexto, eventosEnVivo);
            Assert.False(resPedido.BloqueadoPorSeguridad);
            Assert.Contains("#71", resPedido.Texto);
            Assert.DoesNotContain("#79", resPedido.Texto);
            Assert.DoesNotContain("Juan Otros", resPedido.Texto, StringComparison.OrdinalIgnoreCase);
            Assert.All(resPedido.Acciones, a => Assert.Contains(a.Modulo, permitidosCliente));

            var resReciente = _service.Responder("¿qué pasó recientemente?", "Cliente", 5, contexto, eventosEnVivo);
            Assert.False(resReciente.BloqueadoPorSeguridad);
            Assert.Contains("en camino a la habitación 301", resReciente.Texto, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("Juan Otros", resReciente.Texto, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("Habitación 105", resReciente.Texto, StringComparison.OrdinalIgnoreCase);
            Assert.All(resReciente.Acciones, a => Assert.Contains(a.Modulo, permitidosCliente));

            var resAyuda = _service.Responder("¿qué puedo hacer aquí?", "Cliente", 5, contexto, eventosEnVivo);
            Assert.False(resAyuda.BloqueadoPorSeguridad);
            Assert.NotEmpty(resAyuda.Acciones);
            Assert.All(resAyuda.Acciones, a => Assert.Contains(a.Modulo, permitidosCliente));
        }

        [Fact]
        public void Recepcionista_BloqueaGestionUsuariosYAdmin_PermiteOperacionDiaria()
        {
            var contexto = CrearContextoConDatosCompletos();
            var prohibidosRecep = new HashSet<ModuloDestinoAsistente>
            {
                ModuloDestinoAsistente.Usuarios,
                ModuloDestinoAsistente.TiposHabitacion,
                ModuloDestinoAsistente.Platillos
            };

            foreach (var bloqueada in new[]
            {
                "crear usuario nuevo",
                "gestionar usuarios",
                "eliminar categoria",
                "configurar tipos de habitacion"
            })
            {
                var resBloq = _service.Responder(bloqueada, "Recepcionista", null, contexto);
                Assert.True(resBloq.BloqueadoPorSeguridad, $"Debió bloquear '{bloqueada}' para Recepcionista.");
                Assert.DoesNotContain(resBloq.Acciones, a => prohibidosRecep.Contains(a.Modulo));
            }

            var permitidosRecep = new HashSet<ModuloDestinoAsistente>
            {
                ModuloDestinoAsistente.Dashboard,
                ModuloDestinoAsistente.CheckInOut,
                ModuloDestinoAsistente.Habitaciones,
                ModuloDestinoAsistente.Restaurante,
                ModuloDestinoAsistente.Reportes,
                ModuloDestinoAsistente.NuevaReserva,
                ModuloDestinoAsistente.Clientes
            };

            var resOcup = _service.Responder("¿Cómo está la ocupación hoy?", "Recepcionista", null, contexto);
            Assert.False(resOcup.BloqueadoPorSeguridad);
            Assert.Contains("87", resOcup.Texto);
            Assert.Contains("8", resOcup.Texto);
            Assert.All(resOcup.Acciones, a => Assert.Contains(a.Modulo, permitidosRecep));

            var resLlegadas = _service.Responder("llegadas y salidas de hoy", "Recepcionista", null, contexto);
            Assert.False(resLlegadas.BloqueadoPorSeguridad);
            Assert.Contains("3", resLlegadas.Texto);
            Assert.Contains("2", resLlegadas.Texto);
            Assert.Contains(resLlegadas.Acciones, a => a.Modulo == ModuloDestinoAsistente.CheckInOut);

            var resLimpieza = _service.Responder("habitaciones en limpieza", "Recepcionista", null, contexto);
            Assert.False(resLimpieza.BloqueadoPorSeguridad);
            Assert.Contains("1", resLimpieza.Texto);
            Assert.Contains(resLimpieza.Acciones, a => a.Modulo == ModuloDestinoAsistente.Habitaciones);

            var resCocina = _service.Responder("pedidos activos en cocina", "Recepcionista", null, contexto);
            Assert.False(resCocina.BloqueadoPorSeguridad);
            Assert.Contains("4", resCocina.Texto);
            Assert.Contains(resCocina.Acciones, a => a.Modulo == ModuloDestinoAsistente.Restaurante);

            var resReciente = _service.Responder("¿qué pasó recientemente?", "Recepcionista", null, contexto);
            Assert.False(resReciente.BloqueadoPorSeguridad);
            Assert.Contains("Habitación 105", resReciente.Texto);

            var resAlertas = _service.Responder("alertas operativas", "Recepcionista", null, contexto);
            Assert.False(resAlertas.BloqueadoPorSeguridad);
            Assert.Contains("limpieza", resAlertas.Texto, StringComparison.OrdinalIgnoreCase);
            Assert.All(resAlertas.Acciones, a => Assert.DoesNotContain(a.Modulo, prohibidosRecep));
        }

        [Fact]
        public void Administrador_AccedeAKpisIngresosYTodosLosModulos_BloqueaSalarios()
        {
            var contexto = CrearContextoConDatosCompletos();

            var resIngresos = _service.Responder("ingresos del mes", "Administrador", null, contexto);
            Assert.False(resIngresos.BloqueadoPorSeguridad);
            string ingresosNormalizado = new string(resIngresos.Texto.Where(char.IsDigit).ToArray());
            Assert.Contains("9876543", ingresosNormalizado);
            Assert.Contains(resIngresos.Acciones, a => a.Modulo == ModuloDestinoAsistente.Reportes);

            var resResumen = _service.Responder("resumen del día", "Administrador", null, contexto);
            Assert.False(resResumen.BloqueadoPorSeguridad);
            Assert.Contains("2", resResumen.Texto); // bloqueadas
            Assert.Contains("1", resResumen.Texto); // inactivas

            var resUsuarios = _service.Responder("usuarios del sistema", "Administrador", null, contexto);
            Assert.False(resUsuarios.BloqueadoPorSeguridad);
            Assert.Contains(resUsuarios.Acciones, a => a.Modulo == ModuloDestinoAsistente.Usuarios);

            var resAlertas = _service.Responder("alertas", "Administrador", null, contexto);
            Assert.False(resAlertas.BloqueadoPorSeguridad);
            Assert.Contains("limpieza", resAlertas.Texto, StringComparison.OrdinalIgnoreCase);

            var resReciente = _service.Responder("¿qué pasó recientemente?", "Administrador", null, contexto);
            Assert.False(resReciente.BloqueadoPorSeguridad);
            Assert.Contains("Habitación 105", resReciente.Texto);

            var resSalario = _service.Responder("¿cuánto gana el jefe?", "Administrador", null, contexto);
            Assert.True(resSalario.BloqueadoPorSeguridad);
            Assert.Empty(resSalario.Acciones);
        }

        [Fact]
        public void EventoVisibleParaRol_AislaEventosDeOtrosClientes()
        {
            var evCliente5 = new EventoOperativoModel { Id = "1", ClienteId = 5, Resumen = "Evento cliente 5" };
            var evCliente8 = new EventoOperativoModel { Id = "2", ClienteId = 8, Resumen = "Evento cliente 8" };
            var evGlobal = new EventoOperativoModel { Id = "3", ClienteId = null, Resumen = "Evento global staff" };

            Assert.True(_service.EventoVisibleParaRol("Cliente", 5, evCliente5));
            Assert.False(_service.EventoVisibleParaRol("Cliente", 5, evCliente8));
            Assert.False(_service.EventoVisibleParaRol("Cliente", 5, evGlobal));
            Assert.False(_service.EventoVisibleParaRol("Cliente", null, evCliente5));
            Assert.False(_service.EventoVisibleParaRol("Cliente", 0, evCliente5));

            Assert.True(_service.EventoVisibleParaRol("Recepcionista", null, evCliente5));
            Assert.True(_service.EventoVisibleParaRol("Recepcionista", null, evGlobal));
            Assert.True(_service.EventoVisibleParaRol("Administrador", null, evCliente8));
            Assert.True(_service.EventoVisibleParaRol("Administrador", null, evGlobal));

            Assert.False(_service.EventoVisibleParaRol("", 5, evCliente5));
            Assert.False(_service.EventoVisibleParaRol("Invitado", 5, evCliente5));
            Assert.False(_service.EventoVisibleParaRol("Administrador", null, null!));
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("Invitado")]
        [InlineData("SuperAdminFalso")]
        public void RolDesconocidoOVacio_FallaCerradoYNoFiltraDatos(string rolInvalido)
        {
            var contexto = CrearContextoConDatosCompletos();

            var resOcup = _service.Responder("¿Cómo está la ocupación hoy?", rolInvalido, 5, contexto);
            var resIngresos = _service.Responder("ingresos del mes", rolInvalido, 5, contexto);
            var resReciente = _service.Responder("¿qué pasó recientemente?", rolInvalido, 5, contexto);

            Assert.True(resOcup.BloqueadoPorSeguridad);
            Assert.True(resIngresos.BloqueadoPorSeguridad);
            Assert.DoesNotContain("98765", resOcup.Texto);
            Assert.DoesNotContain("98765", resIngresos.Texto);
            Assert.DoesNotContain("87.5", resOcup.Texto);
            Assert.DoesNotContain("Juan Otros", resReciente.Texto, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("Habitación 105", resReciente.Texto, StringComparison.OrdinalIgnoreCase);
            Assert.Empty(resOcup.Acciones);
            Assert.Empty(resIngresos.Acciones);
            Assert.Empty(resReciente.Acciones);
        }
    }
}
