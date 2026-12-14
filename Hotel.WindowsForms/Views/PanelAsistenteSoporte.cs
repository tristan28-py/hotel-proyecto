using System.Drawing.Drawing2D;
using System.Globalization;
using Hotel.WindowsForms.Controllers;
using Hotel.WindowsForms.Helpers;
using Hotel.WindowsForms.Models;
using Hotel.WindowsForms.Services;

namespace Hotel.WindowsForms.Views
{
    public class PanelAsistenteSoporte : UserControl
    {
        private const int MaxMensajes = 40;
        private const int MaxEventosBuffer = 50;

        private HotelAppContext? _app;
        private ReportesMvcController? _reportesCtrl;
        private readonly AsistenteSoporteService _servicio = new();
        private readonly List<EventoOperativoModel> _eventosEnVivo = new();
        private readonly HashSet<string> _eventosIds = new(StringComparer.OrdinalIgnoreCase);

        // Fuentes en caché (todas liberadas en Dispose) — Segoe UI disciplinado sin serifas competidoras
        private readonly Font _fontTitulo = new("Segoe UI", 10f, FontStyle.Bold);
        private readonly Font _fontRol = new("Segoe UI", 7.75f, FontStyle.Bold);
        private readonly Font _fontHeaderBtn = new("Segoe UI", 9.5f, FontStyle.Bold);
        private readonly Font _fontVivo = new("Segoe UI", 8.25f, FontStyle.Regular);
        private readonly Font _fontMensaje = new("Segoe UI", 8.9f, FontStyle.Regular);
        private readonly Font _fontMensajeMeta = new("Segoe UI", 7.5f, FontStyle.Bold);
        private readonly Font _fontChip = new("Segoe UI", 8.0f, FontStyle.Regular);
        private readonly Font _fontAccion = new("Segoe UI", 8.25f, FontStyle.Bold);
        private readonly Font _fontInput = new("Segoe UI", 9.0f, FontStyle.Regular);

        private readonly Panel _pnlCabecera;
        private readonly Panel _pnlBadgeIcono;
        private readonly Label _lblTitulo;
        private readonly Label _lblRolPill;
        private readonly Button _btnRecargar;
        private readonly Button _btnCerrar;

        private readonly Panel _pnlVivo;
        private readonly Label _lblVivo;

        private readonly FlowLayoutPanel _flpMensajes;

        private readonly Panel _pnlSugerenciasWrap;
        private readonly FlowLayoutPanel _flpSugerencias;

        private readonly Panel _pnlEntrada;
        private readonly TextBox _txtPregunta;
        private readonly Button _btnEnviar;

        private readonly ToolTip _toolTip = new();

        private ContextoOperativoModel? _contexto;
        private Task<bool>? _tareaCargaActiva;
        private int _versionContexto;
        private bool _inicializado;
        private bool _drawerVisible;
        private bool _ajustandoMensajes;
        private Color _colorPuntoVivo = UiTheme.DoradoHotel;

        public event Action<ModuloDestinoAsistente>? NavegacionSolicitada;
        public event Action? CerrarSolicitado;
        public event Action<int>? EventosSinLeerCambiados;
        public event Action<EventoOperativoModel>? EventoAceptadoEnVivo;

        public int EventosSinLeer { get; private set; }

        public PanelAsistenteSoporte()
            : this(null)
        {
        }

        public PanelAsistenteSoporte(HotelAppContext? app)
        {
            _app = app;
            _reportesCtrl = app != null ? new ReportesMvcController(app.Api) : null;

            Name = "panelAsistenteSoporte";
            BackColor = UiTheme.BordeSuave;
            Padding = new Padding(1, 0, 0, 0);
            MinimumSize = new Size(LogicalToDeviceUnits(280), 0);
            UiTheme.HabilitarDoubleBuffer(this);

            // 1. Cabecera Ciprés (#1A2C26)
            _pnlCabecera = new Panel
            {
                Name = "pnlCabeceraAsistente",
                Dock = DockStyle.Top,
                Height = LogicalToDeviceUnits(54),
                BackColor = UiTheme.SidebarFondo
            };
            UiTheme.HabilitarDoubleBuffer(_pnlCabecera);

            _pnlBadgeIcono = new Panel
            {
                Size = new Size(LogicalToDeviceUnits(30), LogicalToDeviceUnits(30)),
                BackColor = UiTheme.SidebarFondo
            };
            UiTheme.HabilitarDoubleBuffer(_pnlBadgeIcono);
            _pnlBadgeIcono.Paint += (_, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new RectangleF(1, 1, _pnlBadgeIcono.Width - 2, _pnlBadgeIcono.Height - 2);
                using var brush = new SolidBrush(UiTheme.SidebarActivo);
                g.FillEllipse(brush, rect);
                float pad = LogicalToDeviceUnits(7);
                VectorIcons.Draw(g, IconKind.MessageCircle,
                    new RectangleF(pad, pad, _pnlBadgeIcono.Width - pad * 2, _pnlBadgeIcono.Height - pad * 2),
                    UiTheme.DoradoHotel, 1.6f);
            };

            _lblTitulo = new Label
            {
                Name = "lblTituloAsistente",
                Text = "Asistente Hotel",
                Font = _fontTitulo,
                ForeColor = UiTheme.TextoSobreOscuro,
                BackColor = Color.Transparent,
                AutoSize = false,
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft
            };

            _lblRolPill = new Label
            {
                Name = "lblRolAsistente",
                Text = EtiquetaRol(RolActual),
                Font = _fontRol,
                ForeColor = UiTheme.TextoSobreOscuro,
                BackColor = UiTheme.SidebarActivo,
                AutoSize = false,
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleCenter
            };

            _btnRecargar = CrearBotonCabecera("btnRecargarAsistente", "↻", "Actualizar contexto operativo");
            _btnRecargar.Click += async (_, _) =>
            {
                try
                {
                    await RecargarContextoAsync();
                }
                catch
                {
                    // Guarded async void
                }
            };

            _btnCerrar = CrearBotonCabecera("btnCerrarAsistente", "✕", "Cerrar asistente");
            _btnCerrar.Click += (_, _) => CerrarSolicitado?.Invoke();

            _pnlCabecera.Controls.Add(_pnlBadgeIcono);
            _pnlCabecera.Controls.Add(_lblTitulo);
            _pnlCabecera.Controls.Add(_lblRolPill);
            _pnlCabecera.Controls.Add(_btnRecargar);
            _pnlCabecera.Controls.Add(_btnCerrar);
            _pnlCabecera.Resize += (_, _) => AjustarCabecera();

            // 2. Franja de actividad en vivo (integrada en SuperficieBase)
            _pnlVivo = new Panel
            {
                Name = "pnlVivoAsistente",
                Dock = DockStyle.Top,
                Height = LogicalToDeviceUnits(32),
                BackColor = UiTheme.SuperficieBase
            };
            UiTheme.HabilitarDoubleBuffer(_pnlVivo);
            _pnlVivo.Paint += (_, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                int dot = LogicalToDeviceUnits(8);
                int x = LogicalToDeviceUnits(12);
                int y = (_pnlVivo.Height - dot) / 2;
                using var bDot = new SolidBrush(_colorPuntoVivo);
                g.FillEllipse(bDot, x, y, dot, dot);

                using var pen = new Pen(UiTheme.BordeSuave, 1f);
                g.DrawLine(pen, 0, _pnlVivo.Height - 1, _pnlVivo.Width, _pnlVivo.Height - 1);
            };

            _lblVivo = new Label
            {
                Name = "lblVivoAsistente",
                Text = "En espera de actividad en vivo...",
                Font = _fontVivo,
                ForeColor = UiTheme.TextoSuave,
                BackColor = Color.Transparent,
                Dock = DockStyle.Fill,
                Padding = new Padding(LogicalToDeviceUnits(28), 0, LogicalToDeviceUnits(10), 0),
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft
            };
            _pnlVivo.Controls.Add(_lblVivo);

            // 3. Feed de conversación scrollable
            _flpMensajes = new FlowLayoutPanel
            {
                Name = "flpMensajes",
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = UiTheme.FondoPrincipal,
                Padding = new Padding(LogicalToDeviceUnits(10), LogicalToDeviceUnits(10), LogicalToDeviceUnits(10), LogicalToDeviceUnits(10))
            };
            UiTheme.HabilitarDoubleBuffer(_flpMensajes);
            _flpMensajes.Resize += (_, _) => AjustarAnchoMensajes();

            // 4. Franja de sugerencias rápidas (silenciosa, sin competir con el área de mensajes)
            _pnlSugerenciasWrap = new Panel
            {
                Name = "pnlSugerenciasAsistente",
                Dock = DockStyle.Bottom,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = UiTheme.SuperficieBase,
                Padding = new Padding(LogicalToDeviceUnits(8), LogicalToDeviceUnits(6), LogicalToDeviceUnits(8), LogicalToDeviceUnits(6))
            };
            _pnlSugerenciasWrap.Paint += (_, e) =>
            {
                using var pen = new Pen(UiTheme.BordeSutil, 1f);
                e.Graphics.DrawLine(pen, 0, 0, _pnlSugerenciasWrap.Width, 0);
            };

            _flpSugerencias = new FlowLayoutPanel
            {
                Name = "flpSugerencias",
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                BackColor = UiTheme.SuperficieBase,
                Margin = Padding.Empty
            };
            UiTheme.HabilitarDoubleBuffer(_flpSugerencias);
            _pnlSugerenciasWrap.Controls.Add(_flpSugerencias);
            _pnlSugerenciasWrap.Resize += (_, _) => AjustarSugerencias();

            // 5. Barra de entrada inferior
            _pnlEntrada = new Panel
            {
                Name = "pnlEntradaAsistente",
                Dock = DockStyle.Bottom,
                Height = LogicalToDeviceUnits(54),
                BackColor = Color.White
            };
            _pnlEntrada.Paint += (_, e) =>
            {
                using var pen = new Pen(UiTheme.BordeSuave, 1f);
                e.Graphics.DrawLine(pen, 0, 0, _pnlEntrada.Width, 0);
            };

            _txtPregunta = new TextBox
            {
                Name = "txtPregunta",
                Font = _fontInput,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = UiTheme.FondoPrincipal,
                ForeColor = UiTheme.TextoOscuro,
                PlaceholderText = "Escribe tu consulta..."
            };
            _txtPregunta.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Enter && !e.Shift)
                {
                    e.SuppressKeyPress = true;
                    e.Handled = true;
                    EnviarDesdeInput();
                }
            };

            _btnEnviar = new Button
            {
                Name = "btnEnviarAsistente",
                Text = "Enviar",
                Size = new Size(LogicalToDeviceUnits(86), LogicalToDeviceUnits(34))
            };
            UiTheme.EstilizarBotonPrimario(_btnEnviar, IconKind.Send);
            _btnEnviar.Click += (_, _) => EnviarDesdeInput();

            _pnlEntrada.Controls.Add(_txtPregunta);
            _pnlEntrada.Controls.Add(_btnEnviar);
            _pnlEntrada.Resize += (_, _) => AjustarEntrada();

            // Orden de Dock: Fill primero (índice 0), Bottoms y Tops después (mayor índice se acopla primero)
            Controls.Add(_flpMensajes);
            Controls.Add(_pnlSugerenciasWrap);
            Controls.Add(_pnlEntrada);
            Controls.Add(_pnlVivo);
            Controls.Add(_pnlCabecera);

            ActualizarPerfilSesion();
            AjustarCabecera();
            AjustarSugerencias();
            AjustarEntrada();
        }

        private string RolActual => _app?.SesionActual?.Rol ?? string.Empty;
        private int? ClienteIdActual => _app?.SesionActual?.ClienteId;
        private string NombreUsuarioActual => _app?.SesionActual?.NombreCompleto ?? string.Empty;

        protected override void SetVisibleCore(bool value)
        {
            _drawerVisible = value;
            base.SetVisibleCore(value);
        }

        public void ConfigurarContexto(HotelAppContext app)
        {
            ArgumentNullException.ThrowIfNull(app);
            _versionContexto++;
            _app = app;
            _reportesCtrl = new ReportesMvcController(app.Api);
            _contexto = null;
            _tareaCargaActiva = null;
            _eventosEnVivo.Clear();
            _eventosIds.Clear();
            _inicializado = false;
            EventosSinLeer = 0;
            ActualizarPerfilSesion();
        }

        public void ActualizarPerfilSesion()
        {
            if (IsDisposed) return;

            _lblRolPill.Text = EtiquetaRol(RolActual);
            AjustarCabecera();
            CargarSugerenciasRapidas();
        }

        public async Task InicializarAsync()
        {
            if (IsDisposed) return;

            int version = _versionContexto;
            ActualizarPerfilSesion();
            await CargarContextoInternoAsync(notificarSiError: false);

            if (IsDisposed || version != _versionContexto) return;

            if (!_inicializado)
            {
                _inicializado = true;
                var bienvenida = _servicio.GenerarBienvenida(RolActual, NombreUsuarioActual, _contexto);
                AgregarBurbujaAsistente(bienvenida);
            }
        }

        public async Task RecargarContextoAsync()
        {
            if (IsDisposed) return;

            int version = _versionContexto;
            bool ok = await CargarContextoInternoAsync(notificarSiError: true);
            if (IsDisposed || version != _versionContexto) return;

            if (ok)
            {
                string hora = DateTime.Now.ToString("HH:mm", CultureInfo.InvariantCulture);
                ActualizarFranjaVivo($"[{hora}] Contexto actualizado.", UiTheme.ColoresEstado("Disponible").Punto);
            }
        }

        public void RegistrarEventoEnVivo(EventoOperativoModel evento)
        {
            if (IsDisposed || evento == null)
                return;

            // Defensa en profundidad: filtrar estrictamente antes de tocar buffer o UI
            if (!_servicio.EventoVisibleParaRol(RolActual, ClienteIdActual, evento))
                return;

            string clave = ObtenerClaveEvento(evento);
            if (!_eventosIds.Add(clave))
                return;

            _eventosEnVivo.Insert(0, evento);
            if (_eventosEnVivo.Count > MaxEventosBuffer)
            {
                var eliminado = _eventosEnVivo[_eventosEnVivo.Count - 1];
                _eventosEnVivo.RemoveAt(_eventosEnVivo.Count - 1);
                _eventosIds.Remove(ObtenerClaveEvento(eliminado));
            }

            string hora = evento.FechaUtc == default
                ? DateTime.Now.ToString("HH:mm", CultureInfo.InvariantCulture)
                : evento.FechaUtc.ToLocalTime().ToString("HH:mm", CultureInfo.InvariantCulture);
            string textoResumen = string.IsNullOrWhiteSpace(evento.Resumen)
                ? $"{evento.Modulo}: {evento.Accion}"
                : evento.Resumen;

            ActualizarFranjaVivo($"[{hora}] {textoResumen}", UiTheme.ColoresEstado("Disponible").Punto);

            bool abierto = Visible || _drawerVisible;
            if (!abierto)
            {
                EventosSinLeer++;
                EventosSinLeerCambiados?.Invoke(EventosSinLeer);
            }
            else
            {
                AgregarPillEventoVivo(hora, textoResumen);
                _ = RefrescarContextoSilenciosoAsync();
            }

            EventoAceptadoEnVivo?.Invoke(evento);
        }

        private static string ObtenerClaveEvento(EventoOperativoModel evento) =>
            !string.IsNullOrWhiteSpace(evento.Id)
                ? evento.Id.Trim()
                : $"{evento.Modulo}|{evento.Accion}|{evento.Resumen}|{evento.FechaUtc.Ticks}";

        private async Task RefrescarContextoSilenciosoAsync()
        {
            if (IsDisposed || _reportesCtrl == null)
                return;

            try
            {
                await CargarContextoInternoAsync(notificarSiError: false);
            }
            catch
            {
                // Refresco silencioso en segundo plano: no debe interrumpir al usuario
            }
        }

        public void MarcarComoLeido()
        {
            if (IsDisposed) return;
            EventosSinLeer = 0;
            EventosSinLeerCambiados?.Invoke(0);
        }

        public void EnviarPregunta(string pregunta)
        {
            if (IsDisposed) return;
            string limpia = (pregunta ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(limpia))
                return;

            AgregarBurbujaUsuario(limpia);
            var respuesta = _servicio.Responder(limpia, RolActual, ClienteIdActual, _contexto, _eventosEnVivo);
            AgregarBurbujaAsistente(respuesta);
        }

        private void EnviarDesdeInput()
        {
            string pregunta = _txtPregunta.Text.Trim();
            if (string.IsNullOrEmpty(pregunta))
                return;

            _txtPregunta.Clear();
            EnviarPregunta(pregunta);
            _txtPregunta.Focus();
        }

        private async Task<bool> CargarContextoInternoAsync(bool notificarSiError)
        {
            if (_reportesCtrl == null || IsDisposed)
                return false;

            if (_tareaCargaActiva is { IsCompleted: false } enVuelo)
                return await enVuelo;

            int version = _versionContexto;
            var ctrl = _reportesCtrl;
            Task<bool> tarea = EjecutarCargaContextoAsync(ctrl, version, notificarSiError);
            _tareaCargaActiva = tarea;
            try
            {
                return await tarea;
            }
            finally
            {
                if (ReferenceEquals(_tareaCargaActiva, tarea))
                    _tareaCargaActiva = null;
            }
        }

        private async Task<bool> EjecutarCargaContextoAsync(
            ReportesMvcController ctrl,
            int version,
            bool notificarSiError)
        {
            _btnRecargar.Enabled = false;
            try
            {
                var res = await ctrl.ObtenerContextoOperativoAsync(25);
                if (IsDisposed || version != _versionContexto)
                    return false;

                if (res.Success && res.Data != null)
                {
                    _contexto = res.Data;
                    var ultimoVisible = res.Data.EventosRecientes?
                        .Where(ev => _servicio.EventoVisibleParaRol(RolActual, ClienteIdActual, ev))
                        .OrderByDescending(ev => ev.FechaUtc)
                        .FirstOrDefault();

                    if (ultimoVisible != null)
                    {
                        string hora = ultimoVisible.FechaUtc == default
                            ? "--:--"
                            : ultimoVisible.FechaUtc.ToLocalTime().ToString("HH:mm", CultureInfo.InvariantCulture);
                        ActualizarFranjaVivo($"[{hora}] {ultimoVisible.Resumen}", UiTheme.ColoresEstado("Disponible").Punto);
                    }
                    else
                    {
                        ActualizarFranjaVivo("Conectado · en espera de actividad en vivo...", UiTheme.ColoresEstado("Disponible").Punto);
                    }
                    return true;
                }

                if (notificarSiError)
                {
                    ActualizarFranjaVivo("Sin conexión al contexto operativo.", UiTheme.ColoresEstado("Cancelada").Punto);
                }
                return false;
            }
            catch
            {
                if (!IsDisposed && version == _versionContexto && notificarSiError)
                {
                    ActualizarFranjaVivo("No se pudo sincronizar el contexto.", UiTheme.ColoresEstado("Cancelada").Punto);
                }
                return false;
            }
            finally
            {
                if (!IsDisposed && !_btnRecargar.IsDisposed)
                    _btnRecargar.Enabled = true;
            }
        }

        private void ActualizarFranjaVivo(string texto, Color colorPunto)
        {
            if (IsDisposed || _lblVivo.IsDisposed || _pnlVivo.IsDisposed)
                return;

            _colorPuntoVivo = colorPunto;
            _lblVivo.Text = texto;
            _pnlVivo.Invalidate();
        }

        private void CargarSugerenciasRapidas()
        {
            if (IsDisposed || _flpSugerencias.IsDisposed)
                return;

            UiTheme.LimpiarControlesConDispose(_flpSugerencias);

            var sugerencias = _servicio.ObtenerSugerenciasRapidas(RolActual);
            _pnlSugerenciasWrap.Visible = sugerencias.Count > 0;

            foreach (string texto in sugerencias)
            {
                var chip = CrearBotonChip(texto, _fontChip, UiTheme.SuperficieElevada, UiTheme.BordeSutil, UiTheme.TextoSecundario);
                chip.Click += (_, _) => EnviarPregunta(texto);
                _flpSugerencias.Controls.Add(chip);
            }

            AjustarSugerencias();
        }

        private Button CrearBotonCabecera(string nombre, string texto, string tooltip)
        {
            var btn = new Button
            {
                Name = nombre,
                Text = texto,
                Font = _fontHeaderBtn,
                ForeColor = UiTheme.TextoSobreOscuro,
                BackColor = UiTheme.SidebarFondo,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(LogicalToDeviceUnits(28), LogicalToDeviceUnits(28)),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false,
                TabStop = false
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = UiTheme.SidebarHover;
            btn.FlatAppearance.MouseDownBackColor = UiTheme.SidebarActivo;
            _toolTip.SetToolTip(btn, tooltip);
            return btn;
        }

        private Button CrearBotonChip(string texto, Font fuente, Color fondo, Color borde, Color textoColor)
        {
            Size medido = TextRenderer.MeasureText(texto, fuente);
            int padH = LogicalToDeviceUnits(16);
            int h = LogicalToDeviceUnits(26);

            var btn = new Button
            {
                Text = texto,
                Font = fuente,
                ForeColor = textoColor,
                BackColor = fondo,
                FlatStyle = FlatStyle.Flat,
                AutoSize = false,
                Size = new Size(Math.Max(LogicalToDeviceUnits(64), medido.Width + padH), h),
                Margin = new Padding(0, 0, LogicalToDeviceUnits(6), LogicalToDeviceUnits(6)),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = borde;
            btn.FlatAppearance.MouseOverBackColor = UiTheme.FondoPrincipal;
            return btn;
        }

        private void AgregarBurbujaUsuario(string texto)
        {
            var fila = CrearFilaMensaje();
            int anchoFila = ObtenerAnchoUtilFeed();
            int maxBurbuja = Math.Max(LogicalToDeviceUnits(160), (int)(anchoFila * 0.84));
            int pad = LogicalToDeviceUnits(10);

            var lbl = new Label
            {
                Text = texto,
                Font = _fontMensaje,
                ForeColor = UiTheme.TextoSobreOscuro,
                BackColor = Color.Transparent,
                AutoSize = false,
                UseMnemonic = false
            };

            var burbuja = CrearPanelBurbuja(UiTheme.Primario, UiTheme.Primario);
            burbuja.Tag = new BubbleLayoutMeta(EsUsuario: true, EsEventoVivo: false, EtiquetaTexto: lbl, EtiquetaMeta: null, PanelAcciones: null);
            burbuja.Controls.Add(lbl);

            PosicionarBurbujaEnFila(fila, burbuja, anchoFila, maxBurbuja, pad);
            InsertarFilaConLimite(fila);
        }

        private void AgregarBurbujaAsistente(RespuestaAsistente respuesta)
        {
            var fila = CrearFilaMensaje();
            int anchoFila = ObtenerAnchoUtilFeed();
            int maxBurbuja = Math.Max(LogicalToDeviceUnits(180), (int)(anchoFila * 0.90));
            int pad = LogicalToDeviceUnits(10);

            Color fondo = respuesta.BloqueadoPorSeguridad ? UiTheme.PeligroFondo : Color.White;
            Color borde = respuesta.BloqueadoPorSeguridad ? UiTheme.PeligroBorde : UiTheme.BordeSuave;
            Color textoColor = respuesta.BloqueadoPorSeguridad ? UiTheme.PeligroTexto : UiTheme.TextoOscuro;

            var burbuja = CrearPanelBurbuja(fondo, borde);

            Label? lblMeta = null;
            if (respuesta.BloqueadoPorSeguridad)
            {
                lblMeta = new Label
                {
                    Text = "Protección de datos",
                    Font = _fontMensajeMeta,
                    ForeColor = UiTheme.PeligroTexto,
                    BackColor = Color.Transparent,
                    AutoSize = false,
                    Height = LogicalToDeviceUnits(16)
                };
                burbuja.Controls.Add(lblMeta);
            }

            var lblTexto = new Label
            {
                Text = respuesta.Texto,
                Font = _fontMensaje,
                ForeColor = textoColor,
                BackColor = Color.Transparent,
                AutoSize = false,
                UseMnemonic = false
            };
            burbuja.Controls.Add(lblTexto);

            FlowLayoutPanel? flpAcciones = null;
            if (!respuesta.BloqueadoPorSeguridad && respuesta.Acciones.Count > 0)
            {
                flpAcciones = new FlowLayoutPanel
                {
                    AutoSize = true,
                    AutoSizeMode = AutoSizeMode.GrowAndShrink,
                    FlowDirection = FlowDirection.LeftToRight,
                    WrapContents = true,
                    BackColor = Color.Transparent,
                    Margin = Padding.Empty,
                    Padding = Padding.Empty
                };

                foreach (var accion in respuesta.Acciones)
                {
                    var moduloDestino = accion.Modulo;
                    var btnAccion = CrearBotonChip(
                        accion.Etiqueta,
                        _fontAccion,
                        UiTheme.SuperficieSuave,
                        UiTheme.BordeControl,
                        UiTheme.AccionPrimaria);
                    btnAccion.Click += (_, _) => NavegacionSolicitada?.Invoke(moduloDestino);
                    flpAcciones.Controls.Add(btnAccion);
                }

                burbuja.Controls.Add(flpAcciones);
            }

            burbuja.Tag = new BubbleLayoutMeta(EsUsuario: false, EsEventoVivo: false, EtiquetaTexto: lblTexto, EtiquetaMeta: lblMeta, PanelAcciones: flpAcciones);
            PosicionarBurbujaEnFila(fila, burbuja, anchoFila, maxBurbuja, pad);
            InsertarFilaConLimite(fila);
        }

        private void AgregarPillEventoVivo(string hora, string resumen)
        {
            var fila = CrearFilaMensaje();
            int anchoFila = ObtenerAnchoUtilFeed();
            int maxBurbuja = Math.Max(LogicalToDeviceUnits(180), (int)(anchoFila * 0.94));
            int pad = LogicalToDeviceUnits(8);

            var pill = CrearPanelBurbuja(UiTheme.SuperficieSuave, UiTheme.BordeSutil);
            var lbl = new Label
            {
                Text = $"En vivo [{hora}] · {resumen}",
                Font = _fontVivo,
                ForeColor = UiTheme.TextoSuave,
                BackColor = Color.Transparent,
                AutoSize = false,
                UseMnemonic = false
            };
            pill.Controls.Add(lbl);
            pill.Tag = new BubbleLayoutMeta(EsUsuario: false, EsEventoVivo: true, EtiquetaTexto: lbl, EtiquetaMeta: null, PanelAcciones: null);

            PosicionarBurbujaEnFila(fila, pill, anchoFila, maxBurbuja, pad);
            InsertarFilaConLimite(fila);
        }

        private Panel CrearFilaMensaje() => new()
        {
            BackColor = Color.Transparent,
            Margin = new Padding(0, 0, 0, LogicalToDeviceUnits(8))
        };

        private static Panel CrearPanelBurbuja(Color fondo, Color borde)
        {
            var panel = new Panel { BackColor = Color.Transparent };
            UiTheme.HabilitarDoubleBuffer(panel);
            panel.Paint += (_, e) =>
            {
                if (panel.Width <= 2 || panel.Height <= 2) return;
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new RectangleF(0.5f, 0.5f, panel.Width - 2f, panel.Height - 2f);
                using var path = UiTheme.CrearRutaRedondeada(rect, 10f);
                using var bFill = new SolidBrush(fondo);
                g.FillPath(bFill, path);
                using var pBorder = new Pen(borde, 1f);
                g.DrawPath(pBorder, path);
            };
            return panel;
        }

        private void PosicionarBurbujaEnFila(Panel fila, Panel burbuja, int anchoFila, int maxBurbuja, int pad)
        {
            if (burbuja.Tag is not BubbleLayoutMeta meta)
                return;

            int maxTextoW = Math.Max(LogicalToDeviceUnits(100), maxBurbuja - pad * 2);
            Size textoMedido = TextRenderer.MeasureText(
                meta.EtiquetaTexto.Text,
                meta.EtiquetaTexto.Font,
                new Size(maxTextoW, int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl);

            int contenidoW = Math.Min(maxTextoW, Math.Max(LogicalToDeviceUnits(48), textoMedido.Width + 4));
            if (meta.PanelAcciones != null)
                contenidoW = maxTextoW;

            int y = pad;
            if (meta.EtiquetaMeta != null)
            {
                meta.EtiquetaMeta.SetBounds(pad, y, contenidoW, LogicalToDeviceUnits(16));
                y += meta.EtiquetaMeta.Height + LogicalToDeviceUnits(2);
            }

            int textoH = Math.Max(LogicalToDeviceUnits(18), textoMedido.Height + 2);
            meta.EtiquetaTexto.SetBounds(pad, y, contenidoW, textoH);
            y += textoH;

            if (meta.PanelAcciones != null)
            {
                y += LogicalToDeviceUnits(8);
                meta.PanelAcciones.MaximumSize = new Size(contenidoW, 0);
                Size accSize = meta.PanelAcciones.GetPreferredSize(new Size(contenidoW, 0));
                meta.PanelAcciones.SetBounds(pad, y, contenidoW, accSize.Height);
                y += accSize.Height;
            }

            int burbujaW = Math.Min(maxBurbuja, contenidoW + pad * 2);
            int burbujaH = y + pad;
            int x = meta.EsUsuario ? Math.Max(0, anchoFila - burbujaW) : 0;

            burbuja.SetBounds(x, 0, burbujaW, burbujaH);
            fila.Size = new Size(anchoFila, burbujaH);
            if (!fila.Controls.Contains(burbuja))
                fila.Controls.Add(burbuja);
        }

        private void InsertarFilaConLimite(Panel fila)
        {
            if (IsDisposed || _flpMensajes.IsDisposed)
            {
                fila.Dispose();
                return;
            }

            _flpMensajes.SuspendLayout();
            try
            {
                _flpMensajes.Controls.Add(fila);

                while (_flpMensajes.Controls.Count > MaxMensajes)
                {
                    Control antiguo = _flpMensajes.Controls[0];
                    _flpMensajes.Controls.RemoveAt(0);
                    if (!antiguo.IsDisposed)
                        antiguo.Dispose();
                }
            }
            finally
            {
                _flpMensajes.ResumeLayout(true);
            }

            if (_flpMensajes.IsHandleCreated)
            {
                _flpMensajes.ScrollControlIntoView(fila);
            }
        }

        private int ObtenerAnchoUtilFeed()
        {
            int reservaScroll = _flpMensajes.VerticalScroll.Visible
                ? LogicalToDeviceUnits(6)
                : SystemInformation.VerticalScrollBarWidth + LogicalToDeviceUnits(6);
            int ancho = _flpMensajes.ClientSize.Width - _flpMensajes.Padding.Horizontal - reservaScroll;
            return Math.Max(LogicalToDeviceUnits(220), ancho);
        }

        private void AjustarAnchoMensajes()
        {
            if (_ajustandoMensajes || IsDisposed || _flpMensajes.IsDisposed || _flpMensajes.Controls.Count == 0)
                return;

            _ajustandoMensajes = true;
            _flpMensajes.SuspendLayout();
            try
            {
                int anchoFila = ObtenerAnchoUtilFeed();
                int padNormal = LogicalToDeviceUnits(10);
                int padVivo = LogicalToDeviceUnits(8);

                foreach (Control ctrl in _flpMensajes.Controls)
                {
                    if (ctrl is Panel fila && fila.Controls.Count > 0 && fila.Controls[0] is Panel burbuja &&
                        burbuja.Tag is BubbleLayoutMeta meta)
                    {
                        int pad = meta.EsEventoVivo ? padVivo : padNormal;
                        int maxBurbuja = meta.EsUsuario
                            ? Math.Max(LogicalToDeviceUnits(160), (int)(anchoFila * 0.84))
                            : meta.EsEventoVivo
                                ? Math.Max(LogicalToDeviceUnits(180), (int)(anchoFila * 0.94))
                                : Math.Max(LogicalToDeviceUnits(180), (int)(anchoFila * 0.90));
                        PosicionarBurbujaEnFila(fila, burbuja, anchoFila, maxBurbuja, pad);
                    }
                }
            }
            finally
            {
                _flpMensajes.ResumeLayout(true);
                _ajustandoMensajes = false;
            }
        }

        private void AjustarCabecera()
        {
            if (IsDisposed || _pnlCabecera.IsDisposed) return;

            int w = _pnlCabecera.ClientSize.Width;
            int h = _pnlCabecera.ClientSize.Height;
            if (w <= 0 || h <= 0) return;

            int pad = LogicalToDeviceUnits(10);
            int gap = LogicalToDeviceUnits(6);
            int btnS = LogicalToDeviceUnits(28);
            int btnY = (h - btnS) / 2;

            _btnCerrar.SetBounds(Math.Max(pad, w - pad - btnS), btnY, btnS, btnS);
            _btnRecargar.SetBounds(Math.Max(pad, _btnCerrar.Left - gap - btnS), btnY, btnS, btnS);

            int badgeS = LogicalToDeviceUnits(30);
            _pnlBadgeIcono.SetBounds(pad, (h - badgeS) / 2, badgeS, badgeS);

            int textX = _pnlBadgeIcono.Right + LogicalToDeviceUnits(8);
            int textW = Math.Max(LogicalToDeviceUnits(80), _btnRecargar.Left - gap - textX);

            _lblTitulo.SetBounds(textX, LogicalToDeviceUnits(6), textW, LogicalToDeviceUnits(21));

            int rolW = Math.Min(textW, Math.Max(LogicalToDeviceUnits(74), TextRenderer.MeasureText(_lblRolPill.Text, _fontRol).Width + LogicalToDeviceUnits(14)));
            _lblRolPill.SetBounds(textX, LogicalToDeviceUnits(29), rolW, LogicalToDeviceUnits(18));
        }

        private void AjustarSugerencias()
        {
            if (IsDisposed || _pnlSugerenciasWrap.IsDisposed || _flpSugerencias.IsDisposed) return;
            int anchoUtil = Math.Max(LogicalToDeviceUnits(200), _pnlSugerenciasWrap.ClientSize.Width - _pnlSugerenciasWrap.Padding.Horizontal);
            var max = new Size(anchoUtil, 0);
            if (_flpSugerencias.MaximumSize != max)
                _flpSugerencias.MaximumSize = max;
        }

        private void AjustarEntrada()
        {
            if (IsDisposed || _pnlEntrada.IsDisposed) return;

            int w = _pnlEntrada.ClientSize.Width;
            int h = _pnlEntrada.ClientSize.Height;
            if (w <= 0 || h <= 0) return;

            int pad = LogicalToDeviceUnits(10);
            int gap = LogicalToDeviceUnits(8);
            int btnW = LogicalToDeviceUnits(84);
            int ctrlH = LogicalToDeviceUnits(34);
            int y = Math.Max(2, (h - ctrlH) / 2);

            _btnEnviar.SetBounds(Math.Max(pad, w - pad - btnW), y, btnW, ctrlH);
            int txtW = Math.Max(LogicalToDeviceUnits(80), _btnEnviar.Left - gap - pad);
            int txtY = Math.Max(2, (h - _txtPregunta.PreferredHeight) / 2);
            _txtPregunta.SetBounds(pad, txtY, txtW, _txtPregunta.PreferredHeight);
        }

        private static string EtiquetaRol(string rol) => (rol ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "administrador" => "Administrador",
            "recepcionista" => "Recepción",
            "cliente" => "Huésped",
            _ => "Restringido"
        };

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _toolTip.Dispose();
                _fontTitulo.Dispose();
                _fontRol.Dispose();
                _fontHeaderBtn.Dispose();
                _fontVivo.Dispose();
                _fontMensaje.Dispose();
                _fontMensajeMeta.Dispose();
                _fontChip.Dispose();
                _fontAccion.Dispose();
                _fontInput.Dispose();
            }

            base.Dispose(disposing);
        }

        private sealed record BubbleLayoutMeta(
            bool EsUsuario,
            bool EsEventoVivo,
            Label EtiquetaTexto,
            Label? EtiquetaMeta,
            FlowLayoutPanel? PanelAcciones);
    }
}
