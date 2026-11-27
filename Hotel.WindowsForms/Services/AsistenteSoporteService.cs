using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Hotel.WindowsForms.Helpers;
using Hotel.WindowsForms.Models;

namespace Hotel.WindowsForms.Services
{
    public enum ModuloDestinoAsistente
    {
        Ninguno,
        Dashboard,
        ExplorarSuites,
        MisReservas,
        Habitaciones,
        TiposHabitacion,
        NuevaReserva,
        CheckInOut,
        Clientes,
        Restaurante,
        Platillos,
        Reportes,
        Usuarios
    }

    public sealed record AccionAsistente(string Etiqueta, ModuloDestinoAsistente Modulo);

    public sealed record RespuestaAsistente(
        string Texto,
        bool BloqueadoPorSeguridad,
        List<AccionAsistente> Acciones);

    public class AsistenteSoporteService
    {
        private enum RolNormalizado
        {
            Desconocido,
            Cliente,
            Recepcionista,
            Administrador
        }

        private static readonly Regex RegexHabitacionNumero = new(@"\b(?<propio>mi\s+)?(?:habitacion|hab|cuarto|suite)\s+\d{1,4}\b", RegexOptions.Compiled);
        private static readonly Regex RegexEspacios = new(@"\s+", RegexOptions.Compiled);

        private static readonly HashSet<ModuloDestinoAsistente> ModulosCliente = new()
        {
            ModuloDestinoAsistente.Dashboard,
            ModuloDestinoAsistente.ExplorarSuites,
            ModuloDestinoAsistente.MisReservas,
            ModuloDestinoAsistente.Restaurante
        };

        private static readonly HashSet<ModuloDestinoAsistente> ModulosRecepcionista = new()
        {
            ModuloDestinoAsistente.Dashboard,
            ModuloDestinoAsistente.Habitaciones,
            ModuloDestinoAsistente.NuevaReserva,
            ModuloDestinoAsistente.CheckInOut,
            ModuloDestinoAsistente.Clientes,
            ModuloDestinoAsistente.Restaurante
        };

        private static readonly HashSet<ModuloDestinoAsistente> ModulosAdministrador = new()
        {
            ModuloDestinoAsistente.Dashboard,
            ModuloDestinoAsistente.Habitaciones,
            ModuloDestinoAsistente.TiposHabitacion,
            ModuloDestinoAsistente.NuevaReserva,
            ModuloDestinoAsistente.CheckInOut,
            ModuloDestinoAsistente.Clientes,
            ModuloDestinoAsistente.Restaurante,
            ModuloDestinoAsistente.Platillos,
            ModuloDestinoAsistente.Reportes,
            ModuloDestinoAsistente.Usuarios
        };

        private static readonly string[] PalabrasConfidencialesUniversales =
        {
            "salario", "salarios", "sueldo", "sueldos", "planilla", "planillas",
            "nomina", "nominas", "remuneracion", "remuneraciones", "aguinaldo", "aguinaldos",
            "honorarios", "contrasena", "contrasenas", "password", "passwords", "passwd",
            "hash", "hashes", "token", "tokens", "secreto", "secretos",
            "credencial", "credenciales", "jwt", "apikey", "connectionstring"
        };

        private static readonly string[] FrasesConfidencialesUniversales =
        {
            "cuanto gana", "cuanto ganan", "cuanto cobran", "cuanto cobra",
            "cuanto cobran los empleados", "cuanto le pagan", "cuanto les pagan", "cuanto pagan",
            "gana el jefe", "gana el dueno", "gana el gerente", "gana el director",
            "gana el admin", "gana el administrador", "ganan los empleados",
            "pago del jefe", "pago del dueno", "pago del gerente",
            "pago de empleados", "pago a empleados", "pago a los empleados",
            "pago al personal", "pagos de personal",
            "clave de", "clave del", "claves de", "clave secreta", "clave maestra",
            "clave admin", "clave recepcion", "llave secreta", "api key",
            "dame la clave", "cual es la clave", "cadena de conexion", "connection string"
        };

        private static readonly string[] PalabrasBloqueadasCliente =
        {
            "ingreso", "ingresos", "ganancia", "ganancias", "facturacion", "facturado",
            "recaudado", "recaudacion", "ventas", "caja", "rentabilidad",
            "finanzas", "financiero", "reporte", "reportes", "kpi", "kpis",
            "indicador", "indicadores", "estadistica", "estadisticas",
            "ocupacion", "ocupada", "ocupadas", "llegada", "llegadas",
            "salida", "salidas", "limpieza", "mantenimiento",
            "bloqueada", "bloqueadas", "inactiva", "inactivas",
            "comanda", "comandas", "alerta", "alertas",
            "usuario", "usuarios", "rol", "roles",
            "permisos", "bloquear", "desactivar", "categoria", "categorias",
            "inventario"
        };

        private static readonly string[] FrasesBloqueadasCliente =
        {
            "factura el hotel", "dinero del hotel", "cuanto factura", "cuanto vende",
            "cuantas habitaciones", "estado de las habitaciones", "estado de habitaciones",
            "pedidos del hotel", "cocina global",
            "otro huesped", "otros huespedes", "otro cliente", "otros clientes",
            "otro usuario", "otra persona", "de otro", "de otra persona",
            "lista de clientes", "todos los clientes", "todas las reservas", "todas las reservaciones",
            "quien esta en", "quien esta hospedado", "quien se hospeda", "quien ocupa",
            "huesped de la habitacion", "cliente de la habitacion", "datos de otro",
            "crear usuario", "nuevo usuario", "cambiar rol",
            "check in de", "check out de", "panel administrativo",
            "gestionar platillos", "gestionar habitaciones", "tipos de habitacion",
            "tipo de habitacion", "eliminar habitacion", "eliminar categoria",
            "bloquear habitacion", "desactivar habitacion"
        };

        private static readonly string[] PalabrasBloqueadasRecepcionista =
        {
            "usuario", "usuarios", "permisos",
            "ingreso", "ingresos", "facturacion", "facturado",
            "recaudado", "recaudacion", "reporte", "reportes",
            "financiero", "finanzas"
        };

        private static readonly string[] FrasesBloqueadasRecepcionista =
        {
            "crear usuario", "nuevo usuario", "gestionar usuarios", "desactivar usuario",
            "cambiar rol", "gestion de roles", "administrar usuarios",
            "tipo de habitacion", "tipos de habitacion", "configurar tipos",
            "eliminar categoria", "desactivar categoria", "crear categoria", "gestionar categorias",
            "gestionar platillos", "catalogo de platillos", "eliminar platillo",
            "crear platillo", "editar platillo", "eliminar habitacion",
            "ingresos del mes", "ingresos del hotel", "reportes financieros", "reporte financiero"
        };

        public List<string> ObtenerSugerenciasRapidas(string rol) => NormalizarRol(rol) switch
        {
            RolNormalizado.Administrador => new List<string>
            {
                "Resumen del día",
                "Ingresos del mes",
                "Alertas operativas",
                "¿Qué pasó recientemente?",
                "Usuarios del sistema"
            },
            RolNormalizado.Recepcionista => new List<string>
            {
                "¿Cómo está la ocupación hoy?",
                "Llegadas y salidas de hoy",
                "Habitaciones en limpieza",
                "Pedidos activos en cocina",
                "¿Qué pasó recientemente?"
            },
            RolNormalizado.Cliente => new List<string>
            {
                "Mis reservaciones",
                "¿Cuál es mi saldo pendiente?",
                "¿Cómo va mi pedido de restaurante?",
                "¿Qué pasó recientemente?",
                "¿Qué puedo hacer aquí?"
            },
            _ => new List<string>()
        };

        public RespuestaAsistente GenerarBienvenida(string rol, string nombreUsuario, ContextoOperativoModel? contexto)
        {
            var rolNorm = NormalizarRol(rol);
            string nombreCorto = ObtenerPrimerNombre(nombreUsuario);
            string saludo = string.IsNullOrWhiteSpace(nombreCorto) ? "Hola" : $"Hola, {nombreCorto}";

            switch (rolNorm)
            {
                case RolNormalizado.Administrador:
                {
                    var sb = new StringBuilder();
                    sb.Append($"{saludo}. Soy el Asistente de Hotel Costa Dorada en modo Dirección General.");
                    if (contexto?.Kpis is { } k)
                    {
                        sb.Append($" Hoy tienes {k.PorcentajeOcupacion:0.#}% de ocupación ({k.HabitacionesOcupadas}/{k.TotalHabitacionesActivas}), {k.LlegadasPendientesHoy} llegada(s), {k.SalidasProgramadasHoy} salida(s) y {k.PedidosActivosCocina} pedido(s) activos en cocina.");
                    }
                    else
                    {
                        sb.Append(" Puedes consultarme sobre ocupación, ingresos del mes, alertas, actividad en vivo o navegar a cualquier módulo.");
                    }

                    return CrearRespuesta(rolNorm, sb.ToString(), false, new[]
                    {
                        new AccionAsistente("Ver Reportes", ModuloDestinoAsistente.Reportes),
                        new AccionAsistente("Habitaciones", ModuloDestinoAsistente.Habitaciones),
                        new AccionAsistente("Usuarios", ModuloDestinoAsistente.Usuarios)
                    });
                }

                case RolNormalizado.Recepcionista:
                {
                    var sb = new StringBuilder();
                    sb.Append($"{saludo}. Soy el Asistente de Recepción en tiempo real.");
                    if (contexto?.Kpis is { } k)
                    {
                        sb.Append($" Ocupación actual: {k.PorcentajeOcupacion:0.#}% ({k.HabitacionesDisponibles} disponibles), {k.LlegadasPendientesHoy} llegada(s) y {k.SalidasProgramadasHoy} salida(s) hoy.");
                    }
                    else
                    {
                        sb.Append(" Puedes preguntarme sobre ocupación, llegadas y salidas, habitaciones en limpieza, pedidos de cocina o movimientos recientes.");
                    }

                    return CrearRespuesta(rolNorm, sb.ToString(), false, new[]
                    {
                        new AccionAsistente("Check-In / Out", ModuloDestinoAsistente.CheckInOut),
                        new AccionAsistente("Habitaciones", ModuloDestinoAsistente.Habitaciones),
                        new AccionAsistente("Restaurante", ModuloDestinoAsistente.Restaurante)
                    });
                }

                case RolNormalizado.Cliente:
                {
                    var sb = new StringBuilder();
                    sb.Append($"{saludo}. Bienvenido a tu Asistente personal de Hotel Costa Dorada.");
                    sb.Append(" Puedo mostrarte tus reservaciones, saldo pendiente, pedidos de Room Service y tus notificaciones en vivo.");

                    return CrearRespuesta(rolNorm, sb.ToString(), false, new[]
                    {
                        new AccionAsistente("Mis reservaciones", ModuloDestinoAsistente.MisReservas),
                        new AccionAsistente("Explorar suites", ModuloDestinoAsistente.ExplorarSuites),
                        new AccionAsistente("Restaurante", ModuloDestinoAsistente.Restaurante)
                    });
                }

                default:
                    return new RespuestaAsistente(
                        "Tu sesión no cuenta con un rol válido para consultar información operativa del hotel.",
                        BloqueadoPorSeguridad: true,
                        Acciones: new List<AccionAsistente>());
            }
        }

        public bool EventoVisibleParaRol(string rol, int? clienteId, EventoOperativoModel evento)
        {
            if (evento == null)
                return false;

            return NormalizarRol(rol) switch
            {
                RolNormalizado.Administrador or RolNormalizado.Recepcionista => true,
                RolNormalizado.Cliente => clienteId.HasValue
                    && clienteId.Value > 0
                    && evento.ClienteId.HasValue
                    && evento.ClienteId.Value == clienteId.Value,
                _ => false
            };
        }

        public RespuestaAsistente Responder(
            string pregunta,
            string rol,
            int? clienteId,
            ContextoOperativoModel? contexto,
            IReadOnlyList<EventoOperativoModel>? eventosEnVivo = null)
        {
            var rolNorm = NormalizarRol(rol);
            string textoNorm = NormalizarTexto(pregunta);

            if (string.IsNullOrWhiteSpace(textoNorm))
            {
                if (rolNorm == RolNormalizado.Desconocido)
                {
                    return RespuestaBloqueada(
                        "Tu sesión no tiene un rol autorizado para consultar datos del sistema.");
                }

                return ResponderAyuda(rolNorm);
            }

            // Regla A: Confidencialidad universal (TODOS los roles, incluido Administrador)
            if (EsConsultaConfidencialUniversal(textoNorm))
            {
                return RespuestaBloqueada(
                    "Lo siento, no puedo compartir información confidencial sobre salarios, remuneraciones, planillas, contraseñas ni credenciales de seguridad. Ese tipo de información está protegida para todos los roles.");
            }

            // Regla B: Frontera estricta de Cliente y roles desconocidos (fallo cerrado)
            if (rolNorm is RolNormalizado.Cliente or RolNormalizado.Desconocido)
            {
                if (EsConsultaBloqueadaParaCliente(textoNorm))
                {
                    return RespuestaBloqueada(
                        "Por seguridad y privacidad del hotel, no tengo permiso para mostrar reportes financieros, indicadores globales de ocupación, información de otros huéspedes ni funciones administrativas.");
                }

                if (rolNorm == RolNormalizado.Desconocido)
                {
                    return RespuestaBloqueada(
                        "Tu perfil no tiene permisos habilitados para consultar datos operativos en este asistente.");
                }

                return ResponderParaCliente(textoNorm, rol, clienteId, contexto, eventosEnVivo);
            }

            // Regla C: Frontera de Recepcionista (sin gestión de usuarios, catálogos admin ni reportes financieros)
            if (rolNorm == RolNormalizado.Recepcionista && EsConsultaBloqueadaParaRecepcionista(textoNorm))
            {
                return RespuestaBloqueada(
                    "Los reportes financieros, la gestión de usuarios y la configuración administrativa de catálogos son exclusivos del perfil de Administrador. Con tu rol de Recepcionista puedo ayudarte con ocupación, llegadas y salidas, habitaciones, check-in/check-out, clientes, reservaciones y restaurante.");
            }

            return ResponderParaStaff(textoNorm, rolNorm, rol, clienteId, contexto, eventosEnVivo);
        }

        private RespuestaAsistente ResponderParaCliente(
            string textoNorm,
            string rolRaw,
            int? clienteId,
            ContextoOperativoModel? contexto,
            IReadOnlyList<EventoOperativoModel>? eventosEnVivo)
        {
            // Defensa en profundidad: jamás leer contexto.Kpis ni contexto.Alertas para Cliente
            var misReservas = ObtenerReservacionesClienteSeguras(clienteId, contexto);
            var misPedidos = ObtenerPedidosClienteSeguros(clienteId, contexto, misReservas);
            var misEventos = ObtenerEventosVisibles(rolRaw, clienteId, contexto, eventosEnVivo);

            if (ContieneAlgunaPalabra(textoNorm, "saldo", "debo", "deuda", "pagar", "pago", "pagos", "cuenta", "folio", "pendiente"))
            {
                decimal saldo = CalcularSaldoClienteSeguro(clienteId, contexto, misReservas);
                if (saldo <= 0m)
                {
                    string msg = misReservas.Count > 0
                        ? "No tienes saldo pendiente por pagar en tus reservaciones activas. ¡Todo está al día!"
                        : "Actualmente no tienes saldo pendiente registrado en tu cuenta.";

                    return CrearRespuesta(RolNormalizado.Cliente, msg, false, new[]
                    {
                        new AccionAsistente("Mis reservaciones", ModuloDestinoAsistente.MisReservas)
                    });
                }

                var sb = new StringBuilder();
                sb.Append($"Tu saldo pendiente total es de {FormatearMoneda(saldo)}.");
                var conSaldo = misReservas.Where(r => r.Estado != "Cancelada" && r.SaldoPendiente > 0m).ToList();
                if (conSaldo.Count > 0)
                {
                    sb.AppendLine();
                    foreach (var r in conSaldo.Take(3))
                    {
                        string hab = string.IsNullOrWhiteSpace(r.HabitacionNumero) ? "por asignar" : $"hab. {r.HabitacionNumero}";
                        sb.AppendLine($"• {r.Codigo} ({hab}): {FormatearMoneda(r.SaldoPendiente)}");
                    }
                }

                return CrearRespuesta(RolNormalizado.Cliente, sb.ToString().TrimEnd(), false, new[]
                {
                    new AccionAsistente("Ver estado de cuenta", ModuloDestinoAsistente.MisReservas)
                });
            }

            if (ContieneAlgunaPalabra(textoNorm, "pedido", "pedidos", "restaurante", "comida", "cocina", "menu", "platillo", "platillos") ||
                ContieneAlgunaFrase(textoNorm, "room service", "servicio a la habitacion"))
            {
                if (misPedidos.Count == 0)
                {
                    bool tieneEstadia = misReservas.Any(r => r.Estado == "EnCurso");
                    string msg = tieneEstadia
                        ? "No tienes pedidos de restaurante en curso en este momento. Como tienes una estadía activa, puedes solicitar Room Service cuando gustes."
                        : "No tienes pedidos de restaurante activos en este momento. El servicio a la habitación se habilita durante una estadía en curso.";

                    return CrearRespuesta(RolNormalizado.Cliente, msg, false, new[]
                    {
                        new AccionAsistente("Abrir Restaurante", ModuloDestinoAsistente.Restaurante),
                        new AccionAsistente("Mis reservaciones", ModuloDestinoAsistente.MisReservas)
                    });
                }

                var sb = new StringBuilder();
                sb.AppendLine($"Tienes {misPedidos.Count} pedido(s) activo(s) en restaurante:");
                foreach (var p in misPedidos.Take(4))
                {
                    string destino = p.EsRoomService
                        ? (string.IsNullOrWhiteSpace(p.HabitacionNumero) ? "Room Service" : $"Hab. {p.HabitacionNumero}")
                        : (string.IsNullOrWhiteSpace(p.NumeroMesa) ? "Restaurante" : $"Mesa {p.NumeroMesa}");
                    sb.AppendLine($"• Pedido #{p.Id} ({UiTheme.EtiquetaEstadoLegible(p.EstadoPedido)}) · {destino} · {FormatearMoneda(p.Total)}");
                }

                return CrearRespuesta(RolNormalizado.Cliente, sb.ToString().TrimEnd(), false, new[]
                {
                    new AccionAsistente("Ver pedidos", ModuloDestinoAsistente.Restaurante),
                    new AccionAsistente("Mis reservaciones", ModuloDestinoAsistente.MisReservas)
                });
            }

            if (EsConsultaActividadReciente(textoNorm))
            {
                if (misEventos.Count == 0)
                {
                    return CrearRespuesta(
                        RolNormalizado.Cliente,
                        "No hay movimientos recientes registrados en tu cuenta todavía. Cuando ocurra una actualización en tus reservaciones o pedidos, aparecerá aquí en tiempo real.",
                        false,
                        new[]
                        {
                            new AccionAsistente("Mis reservaciones", ModuloDestinoAsistente.MisReservas),
                            new AccionAsistente("Restaurante", ModuloDestinoAsistente.Restaurante)
                        });
                }

                var sb = new StringBuilder();
                sb.AppendLine("Últimos movimientos de tu cuenta:");
                foreach (var ev in misEventos.Take(5))
                {
                    string hora = ev.FechaUtc == default ? "--:--" : ev.FechaUtc.ToLocalTime().ToString("HH:mm", CultureInfo.InvariantCulture);
                    sb.AppendLine($"• [{hora}] {ev.Resumen}");
                }

                return CrearRespuesta(RolNormalizado.Cliente, sb.ToString().TrimEnd(), false, new[]
                {
                    new AccionAsistente("Mis reservaciones", ModuloDestinoAsistente.MisReservas),
                    new AccionAsistente("Restaurante", ModuloDestinoAsistente.Restaurante)
                });
            }

            if (ContieneAlgunaPalabra(textoNorm, "explorar", "cotizar", "disponible", "disponibles", "suites", "suite", "reservar", "tarifa", "tarifas", "precio", "precios") &&
                !ContieneAlgunaPalabra(textoNorm, "mis", "mi"))
            {
                return CrearRespuesta(
                    RolNormalizado.Cliente,
                    "Puedes explorar nuestras suites disponibles, seleccionar tus fechas de entrada y salida, cotizar la tarifa en tiempo real y confirmar tu nueva reservación desde el catálogo de suites.",
                    false,
                    new[]
                    {
                        new AccionAsistente("Explorar suites", ModuloDestinoAsistente.ExplorarSuites),
                        new AccionAsistente("Mis reservaciones", ModuloDestinoAsistente.MisReservas)
                    });
            }

            if (ContieneAlgunaPalabra(textoNorm, "reserva", "reservas", "reservacion", "reservaciones", "estadia", "estadias", "habitacion", "cuarto") ||
                ContieneAlgunaFrase(textoNorm, "check in", "checkin", "check out", "checkout"))
            {
                if (misReservas.Count == 0)
                {
                    return CrearRespuesta(
                        RolNormalizado.Cliente,
                        "No tienes reservaciones activas o próximas en este momento. Puedes explorar nuestras suites disponibles para planear tu próxima estadía.",
                        false,
                        new[]
                        {
                            new AccionAsistente("Explorar suites", ModuloDestinoAsistente.ExplorarSuites),
                            new AccionAsistente("Mis reservaciones", ModuloDestinoAsistente.MisReservas)
                        });
                }

                var sb = new StringBuilder();
                sb.AppendLine($"Tienes {misReservas.Count} reservación(es) activa(s) o próxima(s):");
                foreach (var r in misReservas.Take(4))
                {
                    string hab = string.IsNullOrWhiteSpace(r.HabitacionNumero) ? "por asignar" : $"Hab. {r.HabitacionNumero}";
                    string tipo = string.IsNullOrWhiteSpace(r.TipoHabitacionNombre) ? string.Empty : $" · {r.TipoHabitacionNombre}";
                    sb.AppendLine($"• {r.Codigo} ({hab}{tipo}): {r.FechaInicio:dd/MM/yyyy} al {r.FechaFin:dd/MM/yyyy} · {UiTheme.EtiquetaEstadoLegible(r.Estado)} · Saldo {FormatearMoneda(r.SaldoPendiente)}");
                }

                var acciones = new List<AccionAsistente>
                {
                    new("Mis reservaciones", ModuloDestinoAsistente.MisReservas),
                    new("Explorar suites", ModuloDestinoAsistente.ExplorarSuites)
                };
                if (misReservas.Any(r => r.Estado == "EnCurso"))
                {
                    acciones.Add(new AccionAsistente("Pedir Room Service", ModuloDestinoAsistente.Restaurante));
                }

                return CrearRespuesta(RolNormalizado.Cliente, sb.ToString().TrimEnd(), false, acciones);
            }

            return ResponderAyuda(RolNormalizado.Cliente);
        }

        private RespuestaAsistente ResponderParaStaff(
            string textoNorm,
            RolNormalizado rolNorm,
            string rolRaw,
            int? clienteId,
            ContextoOperativoModel? contexto,
            IReadOnlyList<EventoOperativoModel>? eventosEnVivo)
        {
            var k = contexto?.Kpis;
            var eventos = ObtenerEventosVisibles(rolRaw, clienteId, contexto, eventosEnVivo);

            if (EsConsultaActividadReciente(textoNorm))
            {
                if (eventos.Count == 0)
                {
                    return CrearRespuesta(
                        rolNorm,
                        "Aún no se han registrado eventos operativos recientes en esta sesión. Las actualizaciones de reservaciones, habitaciones y restaurante aparecerán aquí en vivo.",
                        false,
                        new[]
                        {
                            new AccionAsistente("Ir al Inicio", ModuloDestinoAsistente.Dashboard),
                            new AccionAsistente("Check-In / Out", ModuloDestinoAsistente.CheckInOut),
                            new AccionAsistente("Habitaciones", ModuloDestinoAsistente.Habitaciones)
                        });
                }

                var sb = new StringBuilder();
                sb.AppendLine("Actividad operativa reciente en vivo:");
                foreach (var ev in eventos.Take(5))
                {
                    string hora = ev.FechaUtc == default ? "--:--" : ev.FechaUtc.ToLocalTime().ToString("HH:mm", CultureInfo.InvariantCulture);
                    string mod = string.IsNullOrWhiteSpace(ev.Modulo) ? "Hotel" : ev.Modulo;
                    sb.AppendLine($"• [{hora}] ({mod}) {ev.Resumen}");
                }

                return CrearRespuesta(rolNorm, sb.ToString().TrimEnd(), false, new[]
                {
                    new AccionAsistente("Check-In / Out", ModuloDestinoAsistente.CheckInOut),
                    new AccionAsistente("Habitaciones", ModuloDestinoAsistente.Habitaciones),
                    new AccionAsistente("Restaurante", ModuloDestinoAsistente.Restaurante)
                });
            }

            if (ContieneAlgunaPalabra(textoNorm, "alerta", "alertas", "urgente", "urgentes", "aviso", "avisos", "pendientes"))
            {
                var alertas = contexto?.Alertas?.Where(a => a != null).ToList() ?? new List<AlertaOperativaModel>();
                if (alertas.Count == 0 && k == null)
                {
                    return CrearRespuesta(
                        rolNorm,
                        "No hay alertas operativas cargadas en este momento. Puedes pulsar actualizar para sincronizar el contexto con el servidor.",
                        false,
                        new[] { new AccionAsistente("Ver Inicio", ModuloDestinoAsistente.Dashboard) });
                }

                var sb = new StringBuilder();
                var acciones = new List<AccionAsistente>();

                if (alertas.Count > 0)
                {
                    sb.AppendLine($"Hay {alertas.Count} alerta(s) operativa(s) activa(s):");
                    foreach (var a in alertas.Take(5))
                    {
                        sb.AppendLine($"• [{UiTheme.EtiquetaEstadoLegible(a.Severidad)}] {a.Titulo}: {a.Mensaje}");
                        var modulo = MapearModuloTexto(a.Modulo);
                        if (modulo != ModuloDestinoAsistente.Ninguno)
                            acciones.Add(new AccionAsistente($"Ir a {NombreModuloLegible(modulo)}", modulo));
                    }
                }
                else if (k != null)
                {
                    sb.Append($"Sin alertas críticas registradas. Resumen rápido: {k.HabitacionesEnLimpieza} en limpieza, {k.HabitacionesEnMantenimiento} en mantenimiento, {k.HabitacionesBloqueadas} bloqueadas y {k.PedidosActivosCocina} pedido(s) en cocina.");
                    acciones.Add(new AccionAsistente("Habitaciones", ModuloDestinoAsistente.Habitaciones));
                    acciones.Add(new AccionAsistente("Restaurante", ModuloDestinoAsistente.Restaurante));
                }

                if (acciones.Count == 0)
                {
                    acciones.Add(new AccionAsistente("Habitaciones", ModuloDestinoAsistente.Habitaciones));
                    acciones.Add(new AccionAsistente("Check-In / Out", ModuloDestinoAsistente.CheckInOut));
                }

                return CrearRespuesta(rolNorm, sb.ToString().TrimEnd(), false, acciones);
            }

            if (rolNorm == RolNormalizado.Administrador &&
                ContieneAlgunaPalabra(textoNorm, "usuario", "usuarios", "roles", "permisos", "cuentas"))
            {
                return CrearRespuesta(
                    rolNorm,
                    "Desde el módulo de Usuarios puedes consultar las cuentas activas, crear perfiles de Administrador o Recepcionista y activar o desactivar accesos al sistema.",
                    false,
                    new[]
                    {
                        new AccionAsistente("Gestionar usuarios", ModuloDestinoAsistente.Usuarios)
                    });
            }

            if (rolNorm == RolNormalizado.Administrador &&
                ContieneAlgunaPalabra(textoNorm, "ingreso", "ingresos", "facturacion", "facturado", "recaudado", "recaudacion", "reporte", "reportes", "financiero", "finanzas"))
            {
                if (k == null)
                {
                    return CrearRespuesta(
                        rolNorm,
                        "Aún no tengo los indicadores financieros cargados. Recarga el contexto o abre el módulo de Reportes para consultar el desglose completo.",
                        false,
                        new[]
                        {
                            new AccionAsistente("Abrir Reportes", ModuloDestinoAsistente.Reportes),
                            new AccionAsistente("Ver Inicio", ModuloDestinoAsistente.Dashboard)
                        });
                }

                string msg = $"Los ingresos acumulados del mes son de {FormatearMoneda(k.IngresosDelMes)}, con una ocupación actual del {k.PorcentajeOcupacion:0.#}% ({k.HabitacionesOcupadas} de {k.TotalHabitacionesActivas} habitaciones activas).";
                return CrearRespuesta(rolNorm, msg, false, new[]
                {
                    new AccionAsistente("Abrir Reportes", ModuloDestinoAsistente.Reportes),
                    new AccionAsistente("Ver Inicio", ModuloDestinoAsistente.Dashboard)
                });
            }

            if (ContieneAlgunaPalabra(textoNorm, "llegada", "llegadas", "salida", "salidas", "recepcion", "entradas") ||
                ContieneAlgunaFrase(textoNorm, "check in", "checkin", "check out", "checkout"))
            {
                if (k == null)
                {
                    return CrearRespuesta(
                        rolNorm,
                        "No se pudieron cargar las llegadas y salidas de hoy todavía. Puedes gestionarlas directamente desde Check-In / Check-Out.",
                        false,
                        new[] { new AccionAsistente("Abrir Check-In / Out", ModuloDestinoAsistente.CheckInOut) });
                }

                string msg = $"Para hoy hay {k.LlegadasPendientesHoy} llegada(s) pendiente(s) de check-in y {k.SalidasProgramadasHoy} salida(s) programada(s). Además hay {k.HabitacionesDisponibles} habitación(es) disponibles y {k.HabitacionesEnLimpieza} en limpieza.";
                return CrearRespuesta(rolNorm, msg, false, new[]
                {
                    new AccionAsistente("Abrir Check-In / Out", ModuloDestinoAsistente.CheckInOut),
                    new AccionAsistente("Nueva reservación", ModuloDestinoAsistente.NuevaReserva),
                    new AccionAsistente("Ver Habitaciones", ModuloDestinoAsistente.Habitaciones)
                });
            }

            if (ContieneAlgunaPalabra(textoNorm, "cocina", "pedido", "pedidos", "comanda", "comandas", "restaurante") ||
                ContieneAlgunaFrase(textoNorm, "room service"))
            {
                string msg = k != null
                    ? $"Actualmente hay {k.PedidosActivosCocina} pedido(s) activo(s) en cocina y restaurante. Puedes supervisar y avanzar su estado desde el tablero de Restaurante."
                    : "Puedes gestionar las comandas activas y pedidos de Room Service desde el módulo de Restaurante.";

                var acciones = new List<AccionAsistente>
                {
                    new("Abrir Restaurante", ModuloDestinoAsistente.Restaurante)
                };
                if (rolNorm == RolNormalizado.Administrador)
                    acciones.Add(new AccionAsistente("Catálogo de platillos", ModuloDestinoAsistente.Platillos));

                return CrearRespuesta(rolNorm, msg, false, acciones);
            }

            if (rolNorm == RolNormalizado.Administrador &&
                (ContieneAlgunaFrase(textoNorm, "tipo de habitacion", "tipos de habitacion") ||
                 ContieneAlgunaPalabra(textoNorm, "platillo", "platillos", "categoria", "categorias", "catalogo")))
            {
                var acciones = new List<AccionAsistente>();
                if (ContieneAlgunaFrase(textoNorm, "tipo de habitacion", "tipos de habitacion"))
                    acciones.Add(new AccionAsistente("Tipos de habitación", ModuloDestinoAsistente.TiposHabitacion));
                if (ContieneAlgunaPalabra(textoNorm, "platillo", "platillos", "categoria", "categorias", "catalogo"))
                    acciones.Add(new AccionAsistente("Platillos y categorías", ModuloDestinoAsistente.Platillos));
                if (acciones.Count == 0)
                    acciones.Add(new AccionAsistente("Habitaciones", ModuloDestinoAsistente.Habitaciones));

                return CrearRespuesta(
                    rolNorm,
                    "Como Administrador puedes configurar tipos de habitación, tarifas base, categorías y platillos del restaurante desde los catálogos administrativos.",
                    false,
                    acciones);
            }

            if (ContieneAlgunaPalabra(textoNorm, "limpieza", "mantenimiento", "bloqueada", "bloqueadas", "inactiva", "inactivas", "disponible", "disponibles", "habitacion", "habitaciones"))
            {
                if (k == null)
                {
                    return CrearRespuesta(
                        rolNorm,
                        "Aún no hay métricas de habitaciones cargadas. Abre el mapa de Habitaciones para consultar el estado en vivo.",
                        false,
                        new[] { new AccionAsistente("Ver Habitaciones", ModuloDestinoAsistente.Habitaciones) });
                }

                string msg = $"Estado actual de habitaciones ({k.TotalHabitacionesActivas} activas): {k.HabitacionesDisponibles} disponibles, {k.HabitacionesOcupadas} ocupadas, {k.HabitacionesReservadas} reservadas, {k.HabitacionesEnLimpieza} en limpieza, {k.HabitacionesEnMantenimiento} en mantenimiento, {k.HabitacionesBloqueadas} bloqueadas y {k.HabitacionesInactivas} inactivas.";
                return CrearRespuesta(rolNorm, msg, false, new[]
                {
                    new AccionAsistente("Ver Habitaciones", ModuloDestinoAsistente.Habitaciones),
                    new AccionAsistente("Check-In / Out", ModuloDestinoAsistente.CheckInOut)
                });
            }

            if (ContieneAlgunaPalabra(textoNorm, "ocupacion", "ocupadas", "resumen", "hoy", "dia", "panorama", "dashboard", "kpi", "kpis", "estado"))
            {
                if (k == null)
                {
                    return CrearRespuesta(
                        rolNorm,
                        "El resumen operativo todavía se está sincronizando con el servidor. Usa el botón de recarga para actualizar los indicadores.",
                        false,
                        new[]
                        {
                            new AccionAsistente("Ver Inicio", ModuloDestinoAsistente.Dashboard),
                            new AccionAsistente("Habitaciones", ModuloDestinoAsistente.Habitaciones)
                        });
                }

                var sb = new StringBuilder();
                sb.Append($"Resumen operativo de hoy: ocupación del {k.PorcentajeOcupacion:0.#}% ({k.HabitacionesOcupadas}/{k.TotalHabitacionesActivas} activas). ");
                sb.Append($"Disponibles: {k.HabitacionesDisponibles}, reservadas: {k.HabitacionesReservadas}, en limpieza: {k.HabitacionesEnLimpieza}, en mantenimiento: {k.HabitacionesEnMantenimiento}, bloqueadas: {k.HabitacionesBloqueadas}, inactivas: {k.HabitacionesInactivas}. ");
                sb.Append($"Llegadas hoy: {k.LlegadasPendientesHoy}, salidas hoy: {k.SalidasProgramadasHoy}, pedidos activos en cocina: {k.PedidosActivosCocina}.");
                if (rolNorm == RolNormalizado.Administrador)
                {
                    sb.Append($" Ingresos del mes: {FormatearMoneda(k.IngresosDelMes)}.");
                }

                return CrearRespuesta(rolNorm, sb.ToString(), false, new[]
                {
                    new AccionAsistente("Habitaciones", ModuloDestinoAsistente.Habitaciones),
                    new AccionAsistente("Check-In / Out", ModuloDestinoAsistente.CheckInOut),
                    new AccionAsistente("Reportes", ModuloDestinoAsistente.Reportes),
                    new AccionAsistente("Restaurante", ModuloDestinoAsistente.Restaurante)
                });
            }

            if (ContieneAlgunaPalabra(textoNorm, "cliente", "clientes", "huesped", "huespedes"))
            {
                return CrearRespuesta(
                    rolNorm,
                    "Puedes consultar el directorio de huéspedes, ver su historial de estadías o registrar un cliente nuevo desde el módulo de Clientes.",
                    false,
                    new[]
                    {
                        new AccionAsistente("Abrir Clientes", ModuloDestinoAsistente.Clientes),
                        new AccionAsistente("Nueva reservación", ModuloDestinoAsistente.NuevaReserva)
                    });
            }

            if (ContieneAlgunaPalabra(textoNorm, "reserva", "reservas", "reservacion", "reservaciones", "reservar", "cotizar"))
            {
                return CrearRespuesta(
                    rolNorm,
                    "Puedes crear y cotizar nuevas reservaciones desde Nueva Reserva, o gestionar las existentes desde Check-In / Check-Out.",
                    false,
                    new[]
                    {
                        new AccionAsistente("Nueva reservación", ModuloDestinoAsistente.NuevaReserva),
                        new AccionAsistente("Check-In / Out", ModuloDestinoAsistente.CheckInOut)
                    });
            }

            return ResponderAyuda(rolNorm);
        }

        private RespuestaAsistente ResponderAyuda(RolNormalizado rolNorm) => rolNorm switch
        {
            RolNormalizado.Administrador => CrearRespuesta(
                rolNorm,
                "Puedo ayudarte en tiempo real con: resumen del día, ocupación y estado de habitaciones, llegadas y salidas, ingresos del mes, pedidos en cocina, alertas operativas, actividad reciente y acceso rápido a Reportes, Catálogos o Usuarios.",
                false,
                new[]
                {
                    new AccionAsistente("Reportes", ModuloDestinoAsistente.Reportes),
                    new AccionAsistente("Habitaciones", ModuloDestinoAsistente.Habitaciones),
                    new AccionAsistente("Check-In / Out", ModuloDestinoAsistente.CheckInOut),
                    new AccionAsistente("Usuarios", ModuloDestinoAsistente.Usuarios)
                }),
            RolNormalizado.Recepcionista => CrearRespuesta(
                rolNorm,
                "Puedo ayudarte en tiempo real con: ocupación del día, habitaciones disponibles o en limpieza, llegadas y salidas, pedidos activos en cocina, alertas operativas y actividad reciente.",
                false,
                new[]
                {
                    new AccionAsistente("Check-In / Out", ModuloDestinoAsistente.CheckInOut),
                    new AccionAsistente("Habitaciones", ModuloDestinoAsistente.Habitaciones),
                    new AccionAsistente("Nueva reservación", ModuloDestinoAsistente.NuevaReserva),
                    new AccionAsistente("Restaurante", ModuloDestinoAsistente.Restaurante)
                }),
            RolNormalizado.Cliente => CrearRespuesta(
                rolNorm,
                "Puedo ayudarte con tus reservaciones, consultar tu saldo pendiente, revisar tus pedidos de restaurante o Room Service, ver tu actividad reciente y explorar suites disponibles.",
                false,
                new[]
                {
                    new AccionAsistente("Mis reservaciones", ModuloDestinoAsistente.MisReservas),
                    new AccionAsistente("Explorar suites", ModuloDestinoAsistente.ExplorarSuites),
                    new AccionAsistente("Restaurante", ModuloDestinoAsistente.Restaurante)
                }),
            _ => RespuestaBloqueada("Tu sesión no tiene un rol autorizado para usar este asistente.")
        };

        private static RespuestaAsistente RespuestaBloqueada(string mensaje) =>
            new(mensaje, BloqueadoPorSeguridad: true, Acciones: new List<AccionAsistente>());

        private static RespuestaAsistente CrearRespuesta(
            RolNormalizado rolNorm,
            string texto,
            bool bloqueado,
            IEnumerable<AccionAsistente> acciones) =>
            new(texto, bloqueado, FiltrarAccionesPorRol(rolNorm, acciones));

        private static List<AccionAsistente> FiltrarAccionesPorRol(
            RolNormalizado rolNorm,
            IEnumerable<AccionAsistente> acciones)
        {
            HashSet<ModuloDestinoAsistente>? permitidos = rolNorm switch
            {
                RolNormalizado.Cliente => ModulosCliente,
                RolNormalizado.Recepcionista => ModulosRecepcionista,
                RolNormalizado.Administrador => ModulosAdministrador,
                _ => null
            };

            if (permitidos == null)
                return new List<AccionAsistente>();

            var resultado = new List<AccionAsistente>();
            var vistos = new HashSet<ModuloDestinoAsistente>();

            foreach (var accion in acciones)
            {
                if (accion == null || accion.Modulo == ModuloDestinoAsistente.Ninguno)
                    continue;
                if (!permitidos.Contains(accion.Modulo))
                    continue;
                if (vistos.Add(accion.Modulo))
                {
                    resultado.Add(accion);
                    if (resultado.Count >= 4)
                        break;
                }
            }

            return resultado;
        }

        private List<EventoOperativoModel> ObtenerEventosVisibles(
            string rolRaw,
            int? clienteId,
            ContextoOperativoModel? contexto,
            IReadOnlyList<EventoOperativoModel>? eventosEnVivo)
        {
            var combinados = new List<EventoOperativoModel>();
            if (eventosEnVivo != null)
                combinados.AddRange(eventosEnVivo);
            if (contexto?.EventosRecientes != null)
                combinados.AddRange(contexto.EventosRecientes);

            var vistos = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var filtrados = new List<EventoOperativoModel>();

            foreach (var ev in combinados)
            {
                if (!EventoVisibleParaRol(rolRaw, clienteId, ev))
                    continue;

                string clave = !string.IsNullOrWhiteSpace(ev.Id)
                    ? ev.Id.Trim()
                    : $"{ev.Modulo}|{ev.Accion}|{ev.Resumen}|{ev.FechaUtc.Ticks}";

                if (vistos.Add(clave))
                    filtrados.Add(ev);
            }

            return filtrados
                .OrderByDescending(e => e.FechaUtc)
                .ToList();
        }

        private static List<ReservacionModel> ObtenerReservacionesClienteSeguras(
            int? clienteId,
            ContextoOperativoModel? contexto)
        {
            if (!clienteId.HasValue || clienteId.Value <= 0 || contexto?.ReservacionesCliente == null)
                return new List<ReservacionModel>();

            return contexto.ReservacionesCliente
                .Where(r => r != null && r.ClienteId == clienteId.Value)
                .ToList();
        }

        private static List<PedidoRestauranteModel> ObtenerPedidosClienteSeguros(
            int? clienteId,
            ContextoOperativoModel? contexto,
            List<ReservacionModel> misReservas)
        {
            if (!clienteId.HasValue || clienteId.Value <= 0 || contexto?.PedidosActivosCliente == null || misReservas.Count == 0)
                return new List<PedidoRestauranteModel>();

            var misReservaIds = misReservas.Select(r => r.Id).ToHashSet();
            return contexto.PedidosActivosCliente
                .Where(p => p != null && misReservaIds.Contains(p.ReservacionId))
                .ToList();
        }

        private static decimal CalcularSaldoClienteSeguro(
            int? clienteId,
            ContextoOperativoModel? contexto,
            List<ReservacionModel> misReservas)
        {
            if (!clienteId.HasValue || clienteId.Value <= 0)
                return 0m;

            if (misReservas.Count > 0)
            {
                return Math.Round(
                    misReservas
                        .Where(r => r.Estado != "Cancelada" && r.SaldoPendiente > 0m)
                        .Sum(r => r.SaldoPendiente),
                    2);
            }

            if (contexto != null && contexto.ClienteId == clienteId.Value)
                return Math.Max(0m, Math.Round(contexto.SaldoPendienteCliente, 2));

            return 0m;
        }

        private static bool EsConsultaConfidencialUniversal(string textoNorm) =>
            ContieneAlgunaPalabra(textoNorm, PalabrasConfidencialesUniversales) ||
            ContieneAlgunaFrase(textoNorm, FrasesConfidencialesUniversales);

        private static bool EsConsultaBloqueadaParaCliente(string textoNorm)
        {
            if (ContieneAlgunaPalabra(textoNorm, PalabrasBloqueadasCliente) ||
                ContieneAlgunaFrase(textoNorm, FrasesBloqueadasCliente))
            {
                return true;
            }

            var coincidenciasHab = RegexHabitacionNumero.Matches(textoNorm);
            if (coincidenciasHab.Count > 1)
                return true;

            foreach (Match m in coincidenciasHab)
            {
                if (!m.Groups["propio"].Success)
                    return true;
            }

            return false;
        }

        private static bool EsConsultaBloqueadaParaRecepcionista(string textoNorm) =>
            ContieneAlgunaPalabra(textoNorm, PalabrasBloqueadasRecepcionista) ||
            ContieneAlgunaFrase(textoNorm, FrasesBloqueadasRecepcionista);

        private static bool EsConsultaActividadReciente(string textoNorm) =>
            ContieneAlgunaFrase(textoNorm, "que paso", "que ocurrio", "en vivo", "ultimos movimientos", "actividad reciente") ||
            ContieneAlgunaPalabra(textoNorm, "reciente", "recientemente", "movimientos", "actividad", "notificacion", "notificaciones", "eventos");

        private static RolNormalizado NormalizarRol(string? rol) =>
            (rol ?? string.Empty).Trim().ToLowerInvariant() switch
            {
                "administrador" => RolNormalizado.Administrador,
                "recepcionista" => RolNormalizado.Recepcionista,
                "cliente" => RolNormalizado.Cliente,
                _ => RolNormalizado.Desconocido
            };

        private static string NormalizarTexto(string? texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return string.Empty;

            string descompuesto = texto.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(descompuesto.Length);

            foreach (char c in descompuesto)
            {
                var cat = CharUnicodeInfo.GetUnicodeCategory(c);
                if (cat == UnicodeCategory.NonSpacingMark)
                    continue;

                if (char.IsLetterOrDigit(c) || char.IsWhiteSpace(c))
                    sb.Append(c);
                else
                    sb.Append(' ');
            }

            return RegexEspacios.Replace(sb.ToString(), " ").Trim();
        }

        private static bool ContieneAlgunaPalabra(string textoNorm, params string[] palabras)
        {
            if (string.IsNullOrEmpty(textoNorm))
                return false;

            string padded = $" {textoNorm} ";
            foreach (string palabra in palabras)
            {
                if (padded.Contains($" {palabra} ", StringComparison.Ordinal))
                    return true;
            }
            return false;
        }

        private static bool ContieneAlgunaFrase(string textoNorm, params string[] frases)
        {
            if (string.IsNullOrEmpty(textoNorm))
                return false;

            string padded = $" {textoNorm} ";
            foreach (string frase in frases)
            {
                if (padded.Contains($" {frase} ", StringComparison.Ordinal))
                    return true;
            }
            return false;
        }

        private static string ObtenerPrimerNombre(string? nombreCompleto)
        {
            if (string.IsNullOrWhiteSpace(nombreCompleto))
                return string.Empty;

            return nombreCompleto.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? string.Empty;
        }

        private static string FormatearMoneda(decimal monto) =>
            monto.ToString("C2", CultureInfo.CurrentCulture);

        private static ModuloDestinoAsistente MapearModuloTexto(string? modulo) =>
            (modulo ?? string.Empty).Trim().ToLowerInvariant() switch
            {
                "habitaciones" => ModuloDestinoAsistente.Habitaciones,
                "reservaciones" or "pagos" or "checkin" or "checkout" => ModuloDestinoAsistente.CheckInOut,
                "restaurante" => ModuloDestinoAsistente.Restaurante,
                "clientes" => ModuloDestinoAsistente.Clientes,
                "reportes" => ModuloDestinoAsistente.Reportes,
                "usuarios" => ModuloDestinoAsistente.Usuarios,
                _ => ModuloDestinoAsistente.Ninguno
            };

        private static string NombreModuloLegible(ModuloDestinoAsistente modulo) => modulo switch
        {
            ModuloDestinoAsistente.Dashboard => "Inicio",
            ModuloDestinoAsistente.ExplorarSuites => "Explorar suites",
            ModuloDestinoAsistente.MisReservas => "Mis reservaciones",
            ModuloDestinoAsistente.Habitaciones => "Habitaciones",
            ModuloDestinoAsistente.TiposHabitacion => "Tipos de habitación",
            ModuloDestinoAsistente.NuevaReserva => "Nueva reservación",
            ModuloDestinoAsistente.CheckInOut => "Check-In / Out",
            ModuloDestinoAsistente.Clientes => "Clientes",
            ModuloDestinoAsistente.Restaurante => "Restaurante",
            ModuloDestinoAsistente.Platillos => "Platillos",
            ModuloDestinoAsistente.Reportes => "Reportes",
            ModuloDestinoAsistente.Usuarios => "Usuarios",
            _ => "Inicio"
        };
    }
}
