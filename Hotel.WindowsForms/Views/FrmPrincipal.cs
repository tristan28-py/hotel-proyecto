using System.Drawing.Drawing2D;
using System.Globalization;
using Hotel.WindowsForms.Controllers;
using Hotel.WindowsForms.Helpers;
using Hotel.WindowsForms.Models;
using Hotel.WindowsForms.Services;

namespace Hotel.WindowsForms.Views
{
    public partial class FrmPrincipal : Form
    {
        private readonly HotelAppContext? _app;
        private readonly ReportesMvcController? _reportesCtrl;
        private readonly ReservacionesMvcController? _resCtrl;
        private readonly Image? _fotoHero;
        private readonly Image? _fotoSuiteDestacada;
        private readonly Font _fontNavActivo = new("Segoe UI", 9.25f, FontStyle.Bold);
        private readonly Font _fontNavNormal = new("Segoe UI", 9.25f, FontStyle.Regular);
        private readonly Font _fontNavSeccion = new("Segoe UI", 7.5f, FontStyle.Bold);
        private readonly Font _fontKpiOcupacion = new("Segoe UI", 16.5f, FontStyle.Bold);
        private readonly ToolTip _toolTipNav = new();
        private readonly List<(Panel Separador, Func<string> ObtenerTitulo, Button[] Botones)> _gruposNav = new();

        private Form? _formularioActivo;
        private Button? _botonNavActivo;
        private bool _menuExpandido = true;
        private bool _ajustandoDashboard;
        private bool _cerrando;
        private bool _cargandoDashboard;
        private bool _refrescoPendiente;
        private Color _colorPuntoAviso = UiTheme.ColoresEstado("Disponible").Punto;
        private DashboardKpiModel? _ultimoKpi;

        // Workspace operativo inferior (reemplaza el espacio vacío con datos reales en vivo)
        private TableLayoutPanel? _tlpInferior;
        private Panel? _pnlReservasRecientes;
        private Label? _lblTitReservasRecientes;
        private Button? _btnVerTodas;
        private DataGridView? _dgvRecientes;
        private Panel? _pnlEstadoDerecho;
        private Label? _lblTitEstadoDerecho;
        private Panel? _pnlGraficoDonut;
        private Panel? _pnlSuiteDestacada;

        // Notificación flotante en tiempo real (toast)
        private Panel? _pnlToastRealtime;
        private Label? _lblToastTitulo;
        private Label? _lblToastResumen;
        private System.Windows.Forms.Timer? _timerToast;
        private readonly Font _fontToastTitulo = new("Segoe UI", 8.5f, FontStyle.Bold);
        private readonly Font _fontToastResumen = new("Segoe UI", 9f, FontStyle.Regular);
        private readonly Font _fontToastCerrar = new("Segoe UI", 10f, FontStyle.Bold);

        private Dictionary<Button, IconKind> _iconosNav = new();
        private readonly HashSet<Button> _botonesNavPermitidos = new();
        private readonly PanelAsistenteSoporte _panelAsistente;
        private bool _asistenteAbierto;

        public FrmPrincipal()
        {
            InitializeComponent();
            _fotoHero = ImagenPlatilloHelper.ObtenerFotoHero();
            _fotoSuiteDestacada = ImagenPlatilloHelper.ObtenerFotoSuite("Suite Presidencial", "303", true, true);
            AplicarEstilosVisuales();
            ConstruirWorkspaceInferior();
            ConstruirToastRealtime();

            _panelAsistente = new PanelAsistenteSoporte
            {
                Dock = DockStyle.Right,
                Visible = false,
                Width = LogicalToDeviceUnits(340)
            };
            _panelAsistente.CerrarSolicitado += () => AlternarPanelAsistente(false);
            _panelAsistente.NavegacionSolicitada += NavegarDesdeAsistente;
            _panelAsistente.EventosSinLeerCambiados += ActualizarBadgeAsistente;
            _panelAsistente.EventoAceptadoEnVivo += MostrarToastRealtime;
            Controls.Add(_panelAsistente);
            Controls.SetChildIndex(_panelAsistente, 1);

            Resize += (_, _) => AjustarPanelAsistente();
            pnlSuperior.Resize += (_, _) => AjustarBarraSuperior();
            pnlContenedor.Resize += (_, _) => PosicionarToastRealtime();
            pnlDashboard.Resize += (_, _) => AjustarLayoutDashboard();
            flpAccesos.SizeChanged += (_, _) => AjustarLayoutDashboard();
            Disposed += (_, _) =>
            {
                _cerrando = true;
                DesuscribirEventosRealtime();
                if (_timerToast != null)
                {
                    _timerToast.Stop();
                    _timerToast.Dispose();
                    _timerToast = null;
                }
                CerrarFormularioActivo();
                _toolTipNav.Dispose();
                _fontNavActivo.Dispose();
                _fontNavNormal.Dispose();
                _fontNavSeccion.Dispose();
                _fontKpiOcupacion.Dispose();
                _fontToastTitulo.Dispose();
                _fontToastResumen.Dispose();
                _fontToastCerrar.Dispose();
            };

            AjustarBarraSuperior();
            AjustarLayoutDashboard();
        }

        public FrmPrincipal(HotelAppContext app) : this()
        {
            _app = app;
            _reportesCtrl = new ReportesMvcController(app.Api);
            _resCtrl = new ReservacionesMvcController(app.Api);
            _panelAsistente.ConfigurarContexto(app);

            ConfigurarPorRol();
            AjustarBarraSuperior();
            AjustarLayoutDashboard();

            _app.Realtime.EstadoConexionCambiado += OnEstadoRealtime;
            _app.Realtime.DashboardActualizado += OnDashboardRealtime;
            _app.Realtime.ReservacionesActualizadas += OnDashboardRealtime;
            _app.Realtime.HabitacionesActualizadas += OnDashboardRealtime;
            _app.Realtime.RestauranteActualizado += OnDashboardRealtime;
            _app.Realtime.EventoOperativoRegistrado += OnEventoOperativoRealtime;
        }

        private string RolActual => _app?.SesionActual?.Rol ?? "Administrador";

        private void AplicarEstilosVisuales()
        {
            UiTheme.HabilitarDoubleBuffer(this);
            UiTheme.HabilitarDoubleBuffer(pnlDashboard);
            UiTheme.HabilitarDoubleBuffer(pnlHero);
            UiTheme.HabilitarDoubleBuffer(pnlMenuLateral);

            pnlMenuLateral.BackColor = UiTheme.SidebarFondo;
            pnlMenuLateral.AutoScroll = true;

            pnlSuperior.Paint += (_, e) =>
            {
                using var pen = new Pen(UiTheme.BordeSuave, 1f);
                e.Graphics.DrawLine(pen, 0, pnlSuperior.Height - 1, pnlSuperior.Width, pnlSuperior.Height - 1);
            };

            UiTheme.EstilizarBotonTerciario(btnMenuToggle, IconKind.Menu);
            btnMenuToggle.Text = string.Empty;
            btnMenuToggle.Size = new Size(38, 34);

            lblTituloApp.Font = new Font("Segoe UI", 11.25f, FontStyle.Bold);
            lblTituloApp.ForeColor = UiTheme.AccionPrimaria;
            lblTituloApp.AutoSize = false;
            lblTituloApp.AutoEllipsis = true;
            lblTituloApp.TextAlign = ContentAlignment.MiddleLeft;
            lblUsuarioRol.BackColor = UiTheme.SuperficieBase;
            lblUsuarioRol.ForeColor = UiTheme.TextoSecundario;
            lblUsuarioRol.AutoSize = false;
            lblUsuarioRol.AutoEllipsis = true;
            lblEstadoRealtime.AutoSize = false;
            lblEstadoRealtime.AutoEllipsis = true;

            UiTheme.EstilizarBotonPeligro(btnCerrarSesion, IconKind.LogOut);
            btnCerrarSesion.Size = new Size(LogicalToDeviceUnits(92), LogicalToDeviceUnits(32));

            UiTheme.EstilizarBotonTerciario(btnAsistente, IconKind.MessageCircle);
            btnAsistente.Text = "Asistente";
            btnAsistente.Size = new Size(LogicalToDeviceUnits(108), btnCerrarSesion.Height);

            // Cabecera Hero compacta y serena: único encabezado Georgia ancla de la vista
            pnlHero.Height = 134;
            pnlHero.BackColor = UiTheme.SuperficieBase;
            pnlHero.Padding = new Padding(0, 0, 0, 10);
            pnlLineaHero.Visible = false;
            lblHeroTitulo.BackColor = Color.Transparent;
            lblHeroTitulo.ForeColor = Color.White;
            lblHeroTitulo.Font = UiTheme.FuenteAnclaVista;
            lblHeroTitulo.Location = new Point(24, 20);
            lblHeroSubtitulo.BackColor = Color.Transparent;
            lblHeroSubtitulo.ForeColor = Color.FromArgb(232, 227, 218);
            lblHeroSubtitulo.Font = new Font("Segoe UI", 9.25f);
            lblHeroSubtitulo.Location = new Point(26, 56);
            pnlHero.Paint += PnlHero_Paint;
            pnlHero.Resize += (_, _) =>
            {
                lblHeroSubtitulo.MaximumSize = new Size(Math.Max(220, pnlHero.ClientSize.Width - 52), 0);
                pnlHero.Invalidate();
            };

            // Tarjetas KPI limpias: dato numérico en Segoe UI Bold como protagonista, sin ruido decorativo
            tlpKpis.Height = 114;
            tlpKpis.Padding = new Padding(0, 10, 0, 0);
            lblKpiOcupacion.Font = _fontKpiOcupacion;
            lblKpiOcupacion.ForeColor = UiTheme.TextoPrimario;
            lblKpiLlegadas.Font = UiTheme.FuenteKpiValor;
            lblKpiLlegadas.ForeColor = UiTheme.TextoPrimario;
            lblKpiSalidas.Font = UiTheme.FuenteKpiValor;
            lblKpiSalidas.ForeColor = UiTheme.TextoPrimario;
            lblKpiIngresos.Font = UiTheme.FuenteKpiValor;
            lblKpiIngresos.ForeColor = UiTheme.AccionPrimaria;
            ConfigurarKpiCard(pnlCardOcupacion, lblTitOcupacion, IconKind.Bed, UiTheme.ColoresEstado("Reservada"));
            ConfigurarKpiCard(pnlCardLlegadas, lblTitLlegadas, IconKind.Calendar, UiTheme.ColoresEstado("Disponible"));
            ConfigurarKpiCard(pnlCardSalidas, lblTitSalidas, IconKind.Key, UiTheme.ColoresEstado("EnLimpieza"));
            ConfigurarKpiCard(pnlCardIngresos, lblTitIngresos, IconKind.TrendingUp, (UiTheme.SuperficieSuave, UiTheme.AcentoMarca, UiTheme.AcentoMarca));

            // Franja operativa integrada en la superficie base (sin parecer otra tarjeta blanca pesada)
            pnlAlertaLimpieza.Height = 36;
            pnlAlertaLimpieza.Padding = new Padding(0, 0, 0, 2);
            pnlAlertaLimpieza.BackColor = UiTheme.SuperficieBase;
            lblAlertaLimpieza.BackColor = UiTheme.SuperficieBase;
            lblAlertaLimpieza.ForeColor = UiTheme.TextoSecundario;
            lblAlertaLimpieza.Font = UiTheme.FuenteCuerpo;
            lblAlertaLimpieza.Padding = new Padding(22, 2, 12, 2);
            lblAlertaLimpieza.Paint += (_, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var brush = new SolidBrush(_colorPuntoAviso);
                e.Graphics.FillEllipse(brush, 4, (lblAlertaLimpieza.Height - 8) / 2, 8, 8);
                using var pen = new Pen(UiTheme.BordeSutil, 1f);
                e.Graphics.DrawLine(pen, 0, lblAlertaLimpieza.Height - 1, lblAlertaLimpieza.Width, lblAlertaLimpieza.Height - 1);
            };

            // Accesos rápidos: 1 solo CTA primario por rol y el resto acciones secundarias/terciarias ligeras
            flpAccesos.AutoSize = true;
            flpAccesos.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpAccesos.WrapContents = true;
            flpAccesos.Padding = new Padding(0, 12, 0, 4);
            AplicarJerarquiaAccesosPorRol("Administrador");

            // Mapa de íconos vectoriales del menú lateral
            _iconosNav = new Dictionary<Button, IconKind>
            {
                [btnInicio] = IconKind.Home,
                [btnExplorarSuites] = IconKind.Compass,
                [btnMisReservas] = IconKind.Calendar,
                [btnHabitaciones] = IconKind.Bed,
                [btnTiposHabitacion] = IconKind.Layers,
                [btnNuevaReserva] = IconKind.PlusCircle,
                [btnCheckInOut] = IconKind.Key,
                [btnClientes] = IconKind.Users,
                [btnRestaurante] = IconKind.Utensils,
                [btnPlatillos] = IconKind.BookOpen,
                [btnReportes] = IconKind.BarChart,
                [btnAuditoria] = IconKind.Clock,
                [btnUsuarios] = IconKind.Shield
            };

            foreach (var btn in _iconosNav.Keys)
            {
                btn.Cursor = Cursors.Hand;
                btn.Height = 40;
                btn.Padding = new Padding(44, 0, 10, 0);
                btn.FlatAppearance.MouseOverBackColor = UiTheme.SidebarHover;
                btn.Paint += NavButton_Paint;
                _toolTipNav.SetToolTip(btn, btn.Text);
                _botonesNavPermitidos.Add(btn);
            }

            InicializarAgrupacionMenuLateral();
            MarcarBotonActivo(btnInicio);
        }

        private void InicializarAgrupacionMenuLateral()
        {
            _gruposNav.Clear();

            Panel CrearSeparadorSeccion(Func<string> obtenerTitulo, bool esPrimero)
            {
                var sep = new Panel
                {
                    Dock = DockStyle.Top,
                    Height = _menuExpandido ? 28 : 14,
                    BackColor = UiTheme.SidebarFondo,
                    Tag = "NoAutoTheme"
                };
                UiTheme.HabilitarDoubleBuffer(sep);
                sep.Paint += (_, e) =>
                {
                    var g = e.Graphics;
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                    if (!_menuExpandido)
                    {
                        if (!esPrimero)
                        {
                            using var penColapsado = new Pen(Color.FromArgb(52, 255, 255, 255), 1f);
                            int midY = sep.Height / 2;
                            g.DrawLine(penColapsado, 14, midY, Math.Max(16, sep.Width - 14), midY);
                        }
                        return;
                    }

                    if (!esPrimero)
                    {
                        using var penDiv = new Pen(Color.FromArgb(32, 255, 255, 255), 1f);
                        g.DrawLine(penDiv, 18, 3, Math.Max(20, sep.Width - 18), 3);
                    }

                    TextRenderer.DrawText(
                        g,
                        obtenerTitulo(),
                        _fontNavSeccion,
                        new Rectangle(18, esPrimero ? 6 : 8, Math.Max(40, sep.Width - 26), 18),
                        Color.FromArgb(144, 166, 157),
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                };
                pnlMenuLateral.Controls.Add(sep);
                return sep;
            }

            var botonesOperacion = new[] { btnInicio, btnExplorarSuites, btnMisReservas, btnCheckInOut, btnNuevaReserva, btnHabitaciones };
            var botonesRestaurante = new[] { btnRestaurante, btnPlatillos };
            var botonesAdministracion = new[] { btnClientes, btnTiposHabitacion, btnReportes, btnAuditoria, btnUsuarios };

            var sepOperacion = CrearSeparadorSeccion(() => RolActual == "Cliente" ? "MI ESTADÍA" : "OPERACIÓN", esPrimero: true);
            var sepRestaurante = CrearSeparadorSeccion(() => "RESTAURANTE", esPrimero: false);
            var sepAdmin = CrearSeparadorSeccion(() => "ADMINISTRACIÓN", esPrimero: false);

            _gruposNav.Add((sepOperacion, () => RolActual == "Cliente" ? "MI ESTADÍA" : "OPERACIÓN", botonesOperacion));
            _gruposNav.Add((sepRestaurante, () => "RESTAURANTE", botonesRestaurante));
            _gruposNav.Add((sepAdmin, () => "ADMINISTRACIÓN", botonesAdministracion));

            ActualizarAgrupacionMenuLateral();
        }

        private void ActualizarAgrupacionMenuLateral()
        {
            if (pnlMenuLateral.IsDisposed || _gruposNav.Count == 0)
                return;

            pnlMenuLateral.SuspendLayout();
            try
            {
                var ordenVisual = new List<Control>();
                foreach (var grupo in _gruposNav)
                {
                    bool tieneVisibles = grupo.Botones.Any(b => _botonesNavPermitidos.Contains(b));
                    grupo.Separador.Visible = tieneVisibles;
                    grupo.Separador.Height = _menuExpandido ? 28 : 14;
                    ordenVisual.Add(grupo.Separador);
                    foreach (var btn in grupo.Botones)
                        ordenVisual.Add(btn);
                }

                int total = ordenVisual.Count;
                for (int i = 0; i < total; i++)
                {
                    pnlMenuLateral.Controls.SetChildIndex(ordenVisual[i], total - 1 - i);
                }

                foreach (var grupo in _gruposNav)
                    grupo.Separador.Invalidate();
            }
            finally
            {
                pnlMenuLateral.ResumeLayout(true);
            }
        }

        private void AplicarJerarquiaAccesosPorRol(string rol)
        {
            flpAccesos.SuspendLayout();
            try
            {
                if (rol == "Cliente")
                {
                    UiTheme.EstilizarBotonPrimario(btnAccesoReserva, IconKind.Compass);
                    UiTheme.EstilizarBotonSecundario(btnAccesoMapa, IconKind.Calendar);
                    UiTheme.EstilizarBotonTerciario(btnAccesoRestaurante, IconKind.Utensils);
                    flpAccesos.Controls.SetChildIndex(btnAccesoReserva, 0);
                    flpAccesos.Controls.SetChildIndex(btnAccesoMapa, 1);
                    flpAccesos.Controls.SetChildIndex(btnAccesoRestaurante, 2);
                    flpAccesos.Controls.SetChildIndex(btnAccesoCheckIn, 3);
                }
                else if (rol == "Recepcionista")
                {
                    // Recepción tiene como tarea primaria las llegadas, salidas y cobros del día
                    UiTheme.EstilizarBotonPrimario(btnAccesoCheckIn, IconKind.Key);
                    UiTheme.EstilizarBotonSecundario(btnAccesoReserva, IconKind.PlusCircle);
                    UiTheme.EstilizarBotonSecundario(btnAccesoMapa, IconKind.Bed);
                    UiTheme.EstilizarBotonTerciario(btnAccesoRestaurante, IconKind.Utensils);
                    flpAccesos.Controls.SetChildIndex(btnAccesoCheckIn, 0);
                    flpAccesos.Controls.SetChildIndex(btnAccesoReserva, 1);
                    flpAccesos.Controls.SetChildIndex(btnAccesoMapa, 2);
                    flpAccesos.Controls.SetChildIndex(btnAccesoRestaurante, 3);
                }
                else
                {
                    UiTheme.EstilizarBotonPrimario(btnAccesoReserva, IconKind.PlusCircle);
                    UiTheme.EstilizarBotonSecundario(btnAccesoCheckIn, IconKind.Key);
                    UiTheme.EstilizarBotonSecundario(btnAccesoMapa, IconKind.Bed);
                    UiTheme.EstilizarBotonTerciario(btnAccesoRestaurante, IconKind.Utensils);
                    flpAccesos.Controls.SetChildIndex(btnAccesoReserva, 0);
                    flpAccesos.Controls.SetChildIndex(btnAccesoCheckIn, 1);
                    flpAccesos.Controls.SetChildIndex(btnAccesoMapa, 2);
                    flpAccesos.Controls.SetChildIndex(btnAccesoRestaurante, 3);
                }
            }
            finally
            {
                flpAccesos.ResumeLayout(true);
            }
        }

        private static void ConfigurarKpiCard(Panel card, Label lblTitulo, IconKind icon, (Color Fondo, Color Texto, Color Punto) tonos)
        {
            card.Padding = new Padding(4, 4, 4, 4);
            UiTheme.EstilizarPanelTarjeta(card);
            lblTitulo.Height = 34;
            lblTitulo.ForeColor = UiTheme.TextoSecundario;
            lblTitulo.Padding = new Padding(14, 10, 36, 0);
            lblTitulo.Paint += (_, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                VectorIcons.Draw(g, icon, new RectangleF(lblTitulo.Width - 28, 11, 14, 14), Color.FromArgb(165, tonos.Texto), 1.45f);
            };
        }

        private void ConstruirWorkspaceInferior()
        {
            _tlpInferior = new TableLayoutPanel
            {
                Name = "tlpInferior",
                Dock = DockStyle.Top,
                Height = 300,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = UiTheme.FondoPrincipal,
                Padding = new Padding(0, 12, 0, 8)
            };
            _tlpInferior.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 63f));
            _tlpInferior.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 37f));
            _tlpInferior.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            // Panel izquierdo: Actividad y reservaciones recientes
            _pnlReservasRecientes = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 14, 0),
                Padding = new Padding(16, 14, 16, 14)
            };
            UiTheme.EstilizarPanelTarjeta(_pnlReservasRecientes);

            var pnlHeaderIzq = new Panel { Dock = DockStyle.Top, Height = 32, BackColor = Color.White };
            _lblTitReservasRecientes = new Label
            {
                Text = "Reservaciones recientes",
                Font = UiTheme.FuenteSeccion,
                ForeColor = UiTheme.TextoPrimario,
                AutoSize = true,
                Location = new Point(0, 5)
            };
            _btnVerTodas = new Button
            {
                Name = "btnVerTodas",
                Text = "Abrir recepción",
                Size = new Size(138, 28),
                Dock = DockStyle.Right
            };
            UiTheme.EstilizarBotonTerciario(_btnVerTodas);
            _btnVerTodas.Click += (_, _) =>
            {
                if (_app == null) return;
                if (RolActual == "Cliente") AbrirFormulario(new FrmPortalHuesped(_app, 1), btnMisReservas);
                else AbrirFormulario(new FrmCheckInOut(_app), btnCheckInOut);
            };
            pnlHeaderIzq.Controls.Add(_lblTitReservasRecientes);
            pnlHeaderIzq.Controls.Add(_btnVerTodas);

            _dgvRecientes = new DataGridView { Dock = DockStyle.Fill };
            UiTheme.ConfigurarColumnas(_dgvRecientes,
                ("Codigo", "Código", 20, 114, null),
                ("ClienteNombreCompleto", "Huésped", 24, 118, null),
                ("HabitacionNumero", "Hab.", 9, 46, null),
                ("FechaInicio", "Entrada", 11, 68, "dd/MM"),
                ("Estado", "Estado", 18, 102, null),
                ("SaldoPendiente", "Saldo", 18, 102, "C2"));
            _dgvRecientes.CellDoubleClick += (_, e) =>
            {
                if (e.RowIndex < 0 || _app == null) return;
                if (RolActual == "Cliente") AbrirFormulario(new FrmPortalHuesped(_app, 1), btnMisReservas);
                else AbrirFormulario(new FrmCheckInOut(_app), btnCheckInOut);
            };

            _pnlReservasRecientes.Controls.Add(_dgvRecientes);
            _pnlReservasRecientes.Controls.Add(pnlHeaderIzq);

            // Panel derecho: Donut de ocupación (personal) o Suite destacada (huésped)
            _pnlEstadoDerecho = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                Padding = new Padding(16, 14, 16, 14)
            };
            UiTheme.EstilizarPanelTarjeta(_pnlEstadoDerecho);

            _lblTitEstadoDerecho = new Label
            {
                Text = "Estado de habitaciones",
                Font = UiTheme.FuenteSeccion,
                ForeColor = UiTheme.TextoPrimario,
                Dock = DockStyle.Top,
                Height = 30
            };

            _pnlGraficoDonut = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };
            UiTheme.HabilitarDoubleBuffer(_pnlGraficoDonut);
            _pnlGraficoDonut.Paint += PnlGraficoDonut_Paint;
            _pnlGraficoDonut.Resize += (_, _) => _pnlGraficoDonut.Invalidate();

            _pnlSuiteDestacada = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Visible = false
            };
            UiTheme.HabilitarDoubleBuffer(_pnlSuiteDestacada);
            _pnlSuiteDestacada.Paint += PnlSuiteDestacada_Paint;
            _pnlSuiteDestacada.Resize += (_, _) => _pnlSuiteDestacada.Invalidate();
            _pnlSuiteDestacada.Click += (_, _) =>
            {
                if (_app != null) AbrirFormulario(new FrmPortalHuesped(_app, 0), btnExplorarSuites);
            };
            _pnlSuiteDestacada.Cursor = Cursors.Hand;

            _pnlEstadoDerecho.Controls.Add(_pnlGraficoDonut);
            _pnlEstadoDerecho.Controls.Add(_pnlSuiteDestacada);
            _pnlEstadoDerecho.Controls.Add(_lblTitEstadoDerecho);

            _tlpInferior.Controls.Add(_pnlReservasRecientes, 0, 0);
            _tlpInferior.Controls.Add(_pnlEstadoDerecho, 1, 0);

            // Insertar al final visual del Dock.Top (índice 0 en Controls = último en Dock.Top)
            pnlDashboard.Controls.Add(_tlpInferior);
            pnlDashboard.Controls.SetChildIndex(_tlpInferior, 0);
        }

        private void AjustarBarraSuperior()
        {
            if (IsDisposed || pnlSuperior.IsDisposed)
                return;

            int ancho = pnlSuperior.ClientSize.Width;
            int alto = pnlSuperior.ClientSize.Height;
            if (ancho <= 0 || alto <= 0)
                return;

            const int rightPad = 14;
            const int gap = 10;
            int controlHeight = Math.Max(LogicalToDeviceUnits(32), btnCerrarSesion.Height);
            int y = Math.Max(0, (alto - controlHeight) / 2);

            btnMenuToggle.Location = new Point(14, Math.Max(0, (alto - btnMenuToggle.Height) / 2));
            int tituloX = btnMenuToggle.Right + 12;

            int salirW = btnCerrarSesion.Width;
            int salirX = Math.Max(tituloX, ancho - rightPad - salirW);
            btnCerrarSesion.SetBounds(salirX, y, salirW, controlHeight);

            int asistenteNatural = TextRenderer.MeasureText(btnAsistente.Text, btnAsistente.Font).Width
                + LogicalToDeviceUnits(38);
            int asistenteW = Math.Clamp(asistenteNatural, LogicalToDeviceUnits(104), LogicalToDeviceUnits(146));
            int asistenteX = Math.Max(tituloX, salirX - gap - asistenteW);
            asistenteW = Math.Max(0, Math.Min(asistenteW, salirX - gap - asistenteX));
            btnAsistente.SetBounds(asistenteX, y, asistenteW, controlHeight);

            int estadoNatural = TextRenderer.MeasureText(lblEstadoRealtime.Text, lblEstadoRealtime.Font).Width
                + lblEstadoRealtime.Padding.Horizontal + 8;
            int estadoW = Math.Clamp(estadoNatural, 104, 150);

            const int minTituloW = 130;
            int espacioParaUsuario = asistenteX - gap - (tituloX + minTituloW + gap + estadoW + gap);
            int usuarioNatural = TextRenderer.MeasureText(lblUsuarioRol.Text, lblUsuarioRol.Font).Width
                + lblUsuarioRol.Padding.Horizontal + 8;

            int usuarioW;
            if (espacioParaUsuario >= 120)
            {
                int minUsuarioW = Math.Min(190, espacioParaUsuario);
                usuarioW = Math.Clamp(usuarioNatural, minUsuarioW, espacioParaUsuario);
            }
            else
            {
                int maxUsuarioFallback = Math.Max(60, asistenteX - gap - tituloX - gap - estadoW - gap);
                usuarioW = Math.Max(60, Math.Min(usuarioNatural, maxUsuarioFallback));
            }

            int usuarioX = Math.Max(tituloX, asistenteX - gap - usuarioW);
            usuarioW = Math.Max(0, Math.Min(usuarioW, asistenteX - gap - usuarioX));
            lblUsuarioRol.SetBounds(usuarioX, y, usuarioW, controlHeight);

            int estadoMaxW = Math.Max(0, usuarioX - gap - tituloX);
            estadoW = Math.Min(estadoW, estadoMaxW);
            int estadoX = Math.Max(tituloX, usuarioX - gap - estadoW);
            lblEstadoRealtime.SetBounds(estadoX, y, estadoW, controlHeight);

            int tituloW = Math.Max(0, estadoX - gap - tituloX);
            lblTituloApp.SetBounds(tituloX, y, tituloW, controlHeight);
        }

        private void AjustarLayoutDashboard()
        {
            if (_ajustandoDashboard || _cerrando || IsDisposed || pnlDashboard.IsDisposed)
                return;

            if (pnlDashboard.ClientSize.Width <= 0 || pnlDashboard.ClientSize.Height <= 0)
                return;

            _ajustandoDashboard = true;
            try
            {
                for (int paso = 0; paso < 2; paso++)
                {
                    Size clienteAntes = pnlDashboard.ClientSize;
                    int anchoCliente = clienteAntes.Width;
                    int altoCliente = clienteAntes.Height;
                    if (anchoCliente <= 0 || altoCliente <= 0)
                        break;

                    pnlDashboard.SuspendLayout();
                    try
                    {
                        int anchoUtil = Math.Max(300, anchoCliente - pnlDashboard.Padding.Horizontal);
                        var maxAccesos = new Size(anchoUtil, 0);
                        if (flpAccesos.MaximumSize != maxAccesos)
                        {
                            flpAccesos.MaximumSize = maxAccesos;
                        }

                        if (_tlpInferior != null && !_tlpInferior.IsDisposed)
                        {
                            int altoAccesos = flpAccesos.GetPreferredSize(maxAccesos).Height;
                            int altoSuperior = pnlDashboard.Padding.Vertical
                                + pnlHero.Height
                                + pnlAlertaLimpieza.Height
                                + tlpKpis.Height
                                + altoAccesos;

                            int altoDisponible = altoCliente - altoSuperior - 2;
                            int nuevoAlto = Math.Max(300, altoDisponible);
                            if (_tlpInferior.Height != nuevoAlto)
                            {
                                _tlpInferior.Height = nuevoAlto;
                            }
                        }
                    }
                    finally
                    {
                        pnlDashboard.ResumeLayout(true);
                    }

                    if (pnlDashboard.ClientSize == clienteAntes)
                        break;
                }
            }
            finally
            {
                _ajustandoDashboard = false;
            }
        }

        private void PnlHero_Paint(object? sender, PaintEventArgs e)
        {
            if (pnlHero.Width <= 0 || pnlHero.Height <= 0)
                return;

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            int bannerH = Math.Max(76, pnlHero.Height - 10);
            var rect = new Rectangle(0, 0, pnlHero.Width, bannerH);
            using var path = UiTheme.CrearRutaRedondeada(new RectangleF(0, 0, rect.Width - 1, rect.Height - 1), 10f);

            var state = g.Save();
            g.SetClip(path);

            if (_fotoHero != null)
            {
                UiTheme.DibujarImagenCover(g, _fotoHero, rect);
                using var scrim = new LinearGradientBrush(
                    rect,
                    Color.FromArgb(228, 22, 37, 32),
                    Color.FromArgb(52, 22, 37, 32),
                    0f);
                scrim.WrapMode = WrapMode.TileFlipXY;
                g.FillRectangle(scrim, rect);
            }
            else
            {
                using var bg = new LinearGradientBrush(rect, UiTheme.SidebarFondo, UiTheme.PrimarioHover, 0f);
                bg.WrapMode = WrapMode.TileFlipXY;
                g.FillRectangle(bg, rect);
            }

            if (bannerH >= 108)
            {
                using var penAccent = new Pen(UiTheme.DoradoHotel, 1.5f);
                g.DrawLine(penAccent, 26, 86, 56, 86);
                using var fUbic = new Font("Segoe UI", 8.25f);
                using var bUbic = new SolidBrush(Color.FromArgb(218, 214, 204));
                g.DrawString("Playa Conchal · Guanacaste, Costa Rica", fUbic, bUbic, 26, 94);
            }

            g.Restore(state);
        }

        private void PnlGraficoDonut_Paint(object? sender, PaintEventArgs e)
        {
            if (_pnlGraficoDonut == null) return;
            int w = _pnlGraficoDonut.ClientSize.Width;
            int h = _pnlGraficoDonut.ClientSize.Height;
            if (w <= 20 || h <= 20) return;

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            g.Clear(Color.White);

            var k = _ultimoKpi;
            if (k == null || (k.TotalHabitacionesActivas <= 0 && k.HabitacionesInactivas <= 0))
            {
                using var fEmpty = new Font("Segoe UI", 9f);
                using var bEmpty = new SolidBrush(UiTheme.TextoSuave);
                g.DrawString("Cargando distribución de habitaciones...", fEmpty, bEmpty, 6, 16);
                return;
            }

            var segmentos = new List<(string Etiqueta, int Valor, Color Color)>
            {
                ("Ocupadas", k.HabitacionesOcupadas, UiTheme.ColoresEstado("Ocupada").Punto),
                ("Disponibles", k.HabitacionesDisponibles, UiTheme.ColoresEstado("Disponible").Punto),
                ("Reservadas", k.HabitacionesReservadas, UiTheme.ColoresEstado("Reservada").Punto),
                ("En limpieza", k.HabitacionesEnLimpieza, UiTheme.ColoresEstado("EnLimpieza").Punto),
                ("Mantenimiento", k.HabitacionesEnMantenimiento, UiTheme.ColoresEstado("EnMantenimiento").Punto)
            };

            if (k.HabitacionesBloqueadas > 0)
            {
                segmentos.Add(("Bloqueadas", k.HabitacionesBloqueadas, UiTheme.ColoresEstado("Bloqueada").Punto));
            }

            if (k.HabitacionesInactivas > 0)
            {
                segmentos.Add(("Inactivas", k.HabitacionesInactivas, UiTheme.ColoresEstado("Inactiva").Punto));
            }

            int total = Math.Max(1, segmentos.Sum(s => s.Valor));
            bool modoCompactoApilado = w < 250;

            Rectangle donutRect;
            float grosorAnillo;
            int legX;
            int legY;
            int legW;
            int rowH;

            if (modoCompactoApilado)
            {
                rowH = Math.Clamp((h - 92) / Math.Max(1, segmentos.Count), 17, 22);
                int altoLeyenda = segmentos.Count * rowH;
                int altoParaDonut = Math.Max(64, h - altoLeyenda - 16);
                int size = Math.Clamp(Math.Min(w - 32, altoParaDonut - 12), 58, 96);
                grosorAnillo = size >= 84 ? 12f : 10f;
                donutRect = new Rectangle((w - size) / 2, 8, size, size);
                legX = 6;
                legW = Math.Max(60, w - 12);
                legY = donutRect.Bottom + 10;
            }
            else
            {
                int gap = w >= 330 ? 22 : 12;
                int minLeyendaW = w >= 330 ? 156 : 132;
                int maxDonutPorAncho = w - minLeyendaW - gap - 18;
                grosorAnillo = maxDonutPorAncho >= 110 ? 16f : 12f;
                int pad = (int)Math.Ceiling(grosorAnillo / 2f) + 4;
                int size = Math.Clamp(Math.Min(148, Math.Min(h - pad * 2, maxDonutPorAncho)), 64, 148);
                donutRect = new Rectangle(pad, Math.Max(pad, (h - size) / 2), size, size);
                legX = donutRect.Right + gap;
                legW = Math.Max(80, w - legX - 6);
                rowH = Math.Clamp((h - 16) / Math.Max(1, segmentos.Count), 20, 32);
                legY = Math.Max(8, (h - segmentos.Count * rowH) / 2);
            }

            float startAngle = -90f;
            using var penTrack = new Pen(UiTheme.SuperficieLino, grosorAnillo);
            g.DrawEllipse(penTrack, donutRect);

            foreach (var seg in segmentos)
            {
                if (seg.Valor <= 0) continue;
                float sweep = (seg.Valor / (float)total) * 360f;
                using var penSeg = new Pen(seg.Color, grosorAnillo);
                g.DrawArc(penSeg, donutRect, startAngle, Math.Max(2f, sweep - 1.5f));
                startAngle += sweep;
            }

            // Texto central de ocupación en Segoe UI Bold (sin sobrecargar de serifas)
            float pctFontSize = donutRect.Width >= 100 ? 15f : donutRect.Width >= 78 ? 12f : 10f;
            float capFontSize = donutRect.Width >= 100 ? 7.75f : 6.75f;
            using var fPct = new Font("Segoe UI", pctFontSize, FontStyle.Bold);
            using var fCap = new Font("Segoe UI", capFontSize);
            using var bDark = new SolidBrush(UiTheme.TextoOscuro);
            using var bMute = new SolidBrush(UiTheme.TextoSuave);
            using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

            int offsetPct = donutRect.Width >= 100 ? 8 : donutRect.Width >= 72 ? 6 : 0;
            int offsetCap = donutRect.Width >= 100 ? 18 : 13;
            g.DrawString($"{k.PorcentajeOcupacion:0}%", fPct, bDark, new RectangleF(donutRect.X, donutRect.Y - offsetPct, donutRect.Width, donutRect.Height), sf);
            if (donutRect.Width >= 72)
            {
                g.DrawString("ocupación", fCap, bMute, new RectangleF(donutRect.X, donutRect.Y + offsetCap, donutRect.Width, donutRect.Height), sf);
            }

            // Leyenda sin colisiones entre etiquetas y valores numéricos
            using var fLeg = new Font("Segoe UI", modoCompactoApilado ? 8.25f : 8.75f);
            using var fNum = new Font("Segoe UI", modoCompactoApilado ? 8.25f : 8.75f, FontStyle.Bold);

            int maxNumW = 26;
            foreach (var seg in segmentos)
            {
                int measured = TextRenderer.MeasureText(seg.Valor.ToString(), fNum).Width + 4;
                if (measured > maxNumW) maxNumW = measured;
            }

            foreach (var seg in segmentos)
            {
                if (legY + rowH > h + 2) break;

                using var bDot = new SolidBrush(seg.Color);
                g.FillEllipse(bDot, legX, legY + (rowH - 8) / 2f, 8, 8);

                var numRect = new Rectangle(legX + legW - maxNumW, legY, maxNumW, rowH);
                var labelRect = new Rectangle(legX + 14, legY, Math.Max(20, legW - 14 - maxNumW - 4), rowH);

                TextRenderer.DrawText(
                    g,
                    seg.Etiqueta,
                    fLeg,
                    labelRect,
                    UiTheme.TextoSuave,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);

                TextRenderer.DrawText(
                    g,
                    seg.Valor.ToString(),
                    fNum,
                    numRect,
                    UiTheme.TextoOscuro,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Right);

                legY += rowH;
            }
        }

        private void PnlSuiteDestacada_Paint(object? sender, PaintEventArgs e)
        {
            if (_pnlSuiteDestacada == null || _pnlSuiteDestacada.Width <= 0 || _pnlSuiteDestacada.Height <= 0)
                return;

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            g.Clear(Color.White);

            int w = _pnlSuiteDestacada.Width;
            int h = _pnlSuiteDestacada.Height;
            var imgRect = new Rectangle(0, 4, w, Math.Max(90, h - 76));
            if (_fotoSuiteDestacada != null)
            {
                using var clip = UiTheme.CrearRutaRedondeada(imgRect, 8f);
                var st = g.Save();
                g.SetClip(clip);
                UiTheme.DibujarImagenCover(g, _fotoSuiteDestacada, imgRect);
                g.Restore(st);
            }

            int ty = imgRect.Bottom + 8;
            using var fTitle = new Font("Segoe UI", 10.25f, FontStyle.Bold);
            using var fDesc = new Font("Segoe UI", 8.5f);
            using var fLink = new Font("Segoe UI", 8.5f, FontStyle.Bold);

            TextRenderer.DrawText(
                g,
                "Suite Presidencial · Vista al mar",
                fTitle,
                new Rectangle(0, ty, w, 22),
                UiTheme.TextoOscuro,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

            TextRenderer.DrawText(
                g,
                "Jacuzzi privado en terraza y servicio de habitación 24h.",
                fDesc,
                new Rectangle(0, ty + 22, w, 18),
                UiTheme.TextoSuave,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

            TextRenderer.DrawText(
                g,
                "Explorar catálogo de suites →",
                fLink,
                new Rectangle(0, ty + 42, w, 18),
                UiTheme.Primario,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        private void NavButton_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Button btn) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            bool esActivo = btn == _botonNavActivo;
            if (esActivo)
            {
                using var brush = new SolidBrush(UiTheme.DoradoHotel);
                g.FillRectangle(brush, 0, 8, 3, btn.Height - 16);
            }

            if (_iconosNav.TryGetValue(btn, out var kind))
            {
                float iconX = _menuExpandido ? 18f : (btn.Width - 16f) / 2f;
                var iconRect = new RectangleF(iconX, (btn.Height - 16f) / 2f, 16f, 16f);
                Color iconColor = esActivo ? UiTheme.DoradoHotel : UiTheme.TextoSuaveOscuro;
                VectorIcons.Draw(g, kind, iconRect, iconColor, 1.55f);
            }
        }

        private void MarcarBotonActivo(Button activo)
        {
            _botonNavActivo = activo;
            foreach (var btn in _iconosNav.Keys)
            {
                bool esActivo = btn == activo;
                btn.BackColor = esActivo ? UiTheme.SidebarActivo : UiTheme.SidebarFondo;
                btn.ForeColor = esActivo ? UiTheme.TextoSobreOscuro : UiTheme.TextoSuaveOscuro;
                btn.Font = esActivo ? _fontNavActivo : _fontNavNormal;
                btn.Invalidate();
            }
        }

        private static string SaludoSegunHora() => DateTime.Now.Hour switch
        {
            < 12 => "Buenos días",
            < 19 => "Buenas tardes",
            _ => "Buenas noches"
        };

        private static string FormatearFechaHoy()
        {
            var cultura = new CultureInfo("es-CR");
            string texto = DateTime.Now.ToString("dddd, d 'de' MMMM 'de' yyyy", cultura);
            return char.ToUpper(texto[0], cultura) + texto[1..];
        }

        private void ConfigurarPorRol()
        {
            var sesion = _app?.SesionActual;
            if (sesion == null) return;

            lblUsuarioRol.Text = $"{sesion.NombreCompleto} · {sesion.Rol}";

            bool esAdmin = sesion.Rol == "Administrador";
            bool esRecep = sesion.Rol == "Recepcionista";
            bool esCliente = sesion.Rol == "Cliente";

            ConfigurarVisibilidadNav(btnInicio, esAdmin || esRecep || esCliente);
            ConfigurarVisibilidadNav(btnExplorarSuites, esCliente);
            ConfigurarVisibilidadNav(btnMisReservas, esCliente);

            ConfigurarVisibilidadNav(btnHabitaciones, esAdmin || esRecep);
            ConfigurarVisibilidadNav(btnTiposHabitacion, esAdmin);
            ConfigurarVisibilidadNav(btnNuevaReserva, esAdmin || esRecep);
            ConfigurarVisibilidadNav(btnCheckInOut, esAdmin || esRecep);
            ConfigurarVisibilidadNav(btnClientes, esAdmin || esRecep);
            ConfigurarVisibilidadNav(btnRestaurante, esAdmin || esRecep || esCliente);
            ConfigurarVisibilidadNav(btnPlatillos, esAdmin);
            ConfigurarVisibilidadNav(btnReportes, esAdmin);
            ConfigurarVisibilidadNav(btnAuditoria, esAdmin || esRecep);
            ConfigurarVisibilidadNav(btnUsuarios, esAdmin);

            ActualizarAgrupacionMenuLateral();
            _panelAsistente.ActualizarPerfilSesion();

            string primerNombre = sesion.NombreCompleto.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? sesion.NombreCompleto;
            string fechaHoy = FormatearFechaHoy();

            if (esCliente)
            {
                lblHeroTitulo.Text = $"{SaludoSegunHora()}, {primerNombre}";
                lblHeroSubtitulo.Text = $"{fechaHoy} · Su estadía en Hotel Costa Dorada";

                lblTitOcupacion.Text = "Reservaciones";
                lblTitLlegadas.Text = "Estadías activas";
                lblTitSalidas.Text = "Consumos restaurante";
                lblTitIngresos.Text = "Saldo pendiente";

                btnAccesoReserva.Text = "Explorar suites";
                btnAccesoMapa.Text = "Mis reservaciones";
                btnAccesoCheckIn.Visible = false;
                btnAccesoRestaurante.Text = "Servicio a la habitación";
                AplicarJerarquiaAccesosPorRol("Cliente");

                if (_lblTitReservasRecientes != null) _lblTitReservasRecientes.Text = "Mis reservaciones recientes";
                if (_btnVerTodas != null) _btnVerTodas.Text = "Mis reservaciones";
                if (_lblTitEstadoDerecho != null) _lblTitEstadoDerecho.Text = "Suite destacada";
                if (_pnlGraficoDonut != null) _pnlGraficoDonut.Visible = false;
                if (_pnlSuiteDestacada != null) _pnlSuiteDestacada.Visible = true;
            }
            else if (esRecep)
            {
                if (_btnVerTodas != null) _btnVerTodas.Text = "Abrir recepción";
                lblHeroTitulo.Text = $"{SaludoSegunHora()}, {primerNombre}";
                lblHeroSubtitulo.Text = $"{fechaHoy} · Recepción y habitaciones";
                lblTitIngresos.Text = "Comandas en cocina";
                btnAccesoCheckIn.Visible = true;
                AplicarJerarquiaAccesosPorRol("Recepcionista");
            }
            else
            {
                if (_btnVerTodas != null) _btnVerTodas.Text = "Abrir recepción";
                lblHeroTitulo.Text = $"{SaludoSegunHora()}, {primerNombre}";
                lblHeroSubtitulo.Text = $"{fechaHoy} · Dirección general";
                btnAccesoCheckIn.Visible = true;
                AplicarJerarquiaAccesosPorRol("Administrador");
            }
        }

        private async void FrmPrincipal_Load(object? sender, EventArgs e)
        {
            if (_app == null || _cerrando || IsDisposed) return;
            try
            {
                await ConectarYRefrescarAsync();
            }
            catch (Exception ex)
            {
                MostrarErrorDashboard($"No se pudo inicializar el panel principal: {ex.Message}");
            }
        }

        private void DesuscribirEventosRealtime()
        {
            if (!_panelAsistente.IsDisposed)
                _panelAsistente.EventoAceptadoEnVivo -= MostrarToastRealtime;
            if (_app == null) return;
            _app.Realtime.EstadoConexionCambiado -= OnEstadoRealtime;
            _app.Realtime.DashboardActualizado -= OnDashboardRealtime;
            _app.Realtime.ReservacionesActualizadas -= OnDashboardRealtime;
            _app.Realtime.HabitacionesActualizadas -= OnDashboardRealtime;
            _app.Realtime.RestauranteActualizado -= OnDashboardRealtime;
            _app.Realtime.EventoOperativoRegistrado -= OnEventoOperativoRealtime;
        }

        private void CerrarFormularioActivo()
        {
            if (_formularioActivo == null) return;

            Form activo = _formularioActivo;
            _formularioActivo = null;

            if (!pnlContenedor.IsDisposed && pnlContenedor.Controls.Contains(activo))
            {
                pnlContenedor.Controls.Remove(activo);
            }

            if (!activo.IsDisposed)
            {
                activo.Close();
                activo.Dispose();
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _cerrando = true;
            DesuscribirEventosRealtime();
            CerrarFormularioActivo();
            base.OnFormClosed(e);
        }

        private async void FrmPrincipal_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (e.Cancel) return;
            _cerrando = true;
            DesuscribirEventosRealtime();
            if (_app == null) return;
            try
            {
                await _app.Realtime.DesconectarAsync();
            }
            catch
            {
                // Evitar excepciones no controladas al desconectar SignalR durante el cierre
            }
        }

        private void OnEstadoRealtime(bool conectado)
        {
            if (_cerrando || IsDisposed || !IsHandleCreated) return;
            try
            {
                BeginInvoke(() =>
                {
                    if (_cerrando || IsDisposed) return;
                    ActualizarBadgeConexion(conectado);
                });
            }
            catch (ObjectDisposedException) { }
            catch (InvalidOperationException) { }
        }

        private void OnDashboardRealtime()
        {
            if (_cerrando || IsDisposed || !IsHandleCreated) return;
            try
            {
                BeginInvoke(async () =>
                {
                    if (_cerrando || IsDisposed || !pnlDashboard.Visible) return;
                    try
                    {
                        await CargarDashboardAsync();
                    }
                    catch (Exception ex)
                    {
                        MostrarErrorDashboard($"No se pudo actualizar el panel en tiempo real: {ex.Message}");
                    }
                });
            }
            catch (ObjectDisposedException) { }
            catch (InvalidOperationException) { }
        }

        private void OnEventoOperativoRealtime(EventoOperativoModel evento)
        {
            if (_cerrando || IsDisposed || !IsHandleCreated || evento == null) return;
            try
            {
                BeginInvoke(() =>
                {
                    if (_cerrando || IsDisposed || _panelAsistente.IsDisposed) return;
                    _panelAsistente.RegistrarEventoEnVivo(evento);
                });
            }
            catch (ObjectDisposedException) { }
            catch (InvalidOperationException) { }
        }

        private void ConfigurarVisibilidadNav(Button btn, bool permitido)
        {
            btn.Visible = permitido;
            if (permitido)
                _botonesNavPermitidos.Add(btn);
            else
                _botonesNavPermitidos.Remove(btn);
        }

        private bool EsBotonNavDisponible(Button btn) =>
            _botonesNavPermitidos.Contains(btn) && (!Visible || btn.Visible);

        private void EstablecerMenuLateralExpandido(bool expandido)
        {
            if (_menuExpandido == expandido) return;
            _menuExpandido = expandido;
            pnlMenuLateral.Width = _menuExpandido ? 236 : 56;
            foreach (var btn in _iconosNav.Keys)
            {
                btn.Padding = _menuExpandido ? new Padding(44, 0, 10, 0) : new Padding(56, 0, 0, 0);
                btn.Invalidate();
            }
            foreach (var grupo in _gruposNav)
            {
                grupo.Separador.Height = _menuExpandido ? 28 : 14;
                grupo.Separador.Invalidate();
            }
            AjustarLayoutDashboard();
        }

        private void btnMenuToggle_Click(object? sender, EventArgs e)
        {
            bool expandir = !_menuExpandido;
            if (expandir && _asistenteAbierto && ClientSize.Width < LogicalToDeviceUnits(1180))
            {
                AlternarPanelAsistente(false);
            }

            EstablecerMenuLateralExpandido(expandir);
            AjustarPanelAsistente();
        }

        private void btnAsistente_Click(object? sender, EventArgs e)
        {
            AlternarPanelAsistente(!_asistenteAbierto);
        }

        private void AlternarPanelAsistente(bool abrir)
        {
            if (_cerrando || IsDisposed || _panelAsistente.IsDisposed) return;

            _asistenteAbierto = abrir;

            if (abrir && ClientSize.Width < LogicalToDeviceUnits(1180) && _menuExpandido)
            {
                EstablecerMenuLateralExpandido(false);
            }

            _panelAsistente.Visible = abrir;

            if (abrir)
            {
                _panelAsistente.MarcarComoLeido();
                AjustarPanelAsistente();
                _ = InicializarAsistenteSeguroAsync();
            }
            else
            {
                AjustarLayoutDashboard();
            }
        }

        private async Task InicializarAsistenteSeguroAsync()
        {
            if (_cerrando || IsDisposed || _panelAsistente.IsDisposed) return;
            try
            {
                await _panelAsistente.InicializarAsync();
            }
            catch
            {
                // El asistente degrada limpiamente sin afectar el shell principal
            }
        }

        private void AjustarPanelAsistente()
        {
            if (_cerrando || IsDisposed || _panelAsistente.IsDisposed) return;

            int anchoCliente = ClientSize.Width;
            if (anchoCliente <= 0) return;

            if (_asistenteAbierto && anchoCliente < LogicalToDeviceUnits(1180) && _menuExpandido)
            {
                EstablecerMenuLateralExpandido(false);
            }

            int minDrawer = LogicalToDeviceUnits(300);
            int maxDrawer = LogicalToDeviceUnits(410);
            int minContenedor = LogicalToDeviceUnits(420);
            int anchoMenu = pnlMenuLateral.Width;

            int deseado = Math.Clamp((int)(anchoCliente * 0.27), minDrawer, maxDrawer);
            int maxDisponible = Math.Max(minDrawer, anchoCliente - anchoMenu - minContenedor);
            int anchoFinal = Math.Clamp(Math.Min(deseado, maxDisponible), minDrawer, maxDrawer);

            if (_panelAsistente.Width != anchoFinal)
            {
                _panelAsistente.Width = anchoFinal;
            }

            if (_asistenteAbierto)
            {
                AjustarLayoutDashboard();
            }
        }

        private void ActualizarBadgeAsistente(int sinLeer)
        {
            if (_cerrando || IsDisposed || btnAsistente.IsDisposed) return;
            btnAsistente.Text = sinLeer > 0 ? $"Asistente ({sinLeer})" : "Asistente";
            if (sinLeer > 0)
                UiTheme.EstilizarBotonSecundario(btnAsistente, IconKind.MessageCircle);
            else
                UiTheme.EstilizarBotonTerciario(btnAsistente, IconKind.MessageCircle);
            AjustarBarraSuperior();
            btnAsistente.Invalidate();
        }

        private void NavegarDesdeAsistente(ModuloDestinoAsistente modulo)
        {
            if (_cerrando || IsDisposed) return;

            switch (modulo)
            {
                case ModuloDestinoAsistente.Dashboard:
                    if (EsBotonNavDisponible(btnInicio)) btnInicio_Click(this, EventArgs.Empty);
                    break;
                case ModuloDestinoAsistente.ExplorarSuites:
                    if (EsBotonNavDisponible(btnExplorarSuites)) btnExplorarSuites_Click(this, EventArgs.Empty);
                    break;
                case ModuloDestinoAsistente.MisReservas:
                    if (EsBotonNavDisponible(btnMisReservas)) btnMisReservas_Click(this, EventArgs.Empty);
                    break;
                case ModuloDestinoAsistente.Habitaciones:
                    if (EsBotonNavDisponible(btnHabitaciones)) btnHabitaciones_Click(this, EventArgs.Empty);
                    break;
                case ModuloDestinoAsistente.TiposHabitacion:
                    if (EsBotonNavDisponible(btnTiposHabitacion)) btnTiposHabitacion_Click(this, EventArgs.Empty);
                    break;
                case ModuloDestinoAsistente.NuevaReserva:
                    if (EsBotonNavDisponible(btnNuevaReserva)) btnNuevaReserva_Click(this, EventArgs.Empty);
                    break;
                case ModuloDestinoAsistente.CheckInOut:
                    if (EsBotonNavDisponible(btnCheckInOut)) btnCheckInOut_Click(this, EventArgs.Empty);
                    break;
                case ModuloDestinoAsistente.Clientes:
                    if (EsBotonNavDisponible(btnClientes)) btnClientes_Click(this, EventArgs.Empty);
                    break;
                case ModuloDestinoAsistente.Restaurante:
                    if (EsBotonNavDisponible(btnRestaurante)) btnRestaurante_Click(this, EventArgs.Empty);
                    break;
                case ModuloDestinoAsistente.Platillos:
                    if (EsBotonNavDisponible(btnPlatillos)) btnPlatillos_Click(this, EventArgs.Empty);
                    break;
                case ModuloDestinoAsistente.Reportes:
                    if (EsBotonNavDisponible(btnReportes)) btnReportes_Click(this, EventArgs.Empty);
                    break;
                case ModuloDestinoAsistente.Usuarios:
                    if (EsBotonNavDisponible(btnUsuarios)) btnUsuarios_Click(this, EventArgs.Empty);
                    break;
            }
        }

        private void btnCerrarSesion_Click(object? sender, EventArgs e) => Close();

        private void btnInicio_Click(object? sender, EventArgs e)
        {
            MarcarBotonActivo(btnInicio);
            CerrarFormularioActivo();
            pnlDashboard.Visible = true;
            AjustarLayoutDashboard();
            pnlDashboard.PerformLayout();
            _ = CargarDashboardAsync();
        }

        private void btnExplorarSuites_Click(object? sender, EventArgs e)
        {
            if (_app != null) AbrirFormulario(new FrmPortalHuesped(_app, 0), btnExplorarSuites);
        }

        private void btnMisReservas_Click(object? sender, EventArgs e)
        {
            if (_app != null) AbrirFormulario(new FrmPortalHuesped(_app, 1), btnMisReservas);
        }

        private void btnHabitaciones_Click(object? sender, EventArgs e)
        {
            if (_app != null) AbrirFormulario(new FrmHabitaciones(_app), btnHabitaciones);
        }

        private void btnTiposHabitacion_Click(object? sender, EventArgs e)
        {
            if (_app != null) AbrirFormulario(new FrmTipoHabitacion(_app), btnTiposHabitacion);
        }

        private void btnNuevaReserva_Click(object? sender, EventArgs e)
        {
            if (_app != null) AbrirFormulario(new FrmNuevaReservacion(_app), btnNuevaReserva);
        }

        private void btnCheckInOut_Click(object? sender, EventArgs e)
        {
            if (_app != null) AbrirFormulario(new FrmCheckInOut(_app), btnCheckInOut);
        }

        private void btnClientes_Click(object? sender, EventArgs e)
        {
            if (_app != null) AbrirFormulario(new FrmClientes(_app), btnClientes);
        }

        private void btnRestaurante_Click(object? sender, EventArgs e)
        {
            if (_app != null) AbrirFormulario(new FrmRestauranteHuespedes(_app), btnRestaurante);
        }

        private void btnPlatillos_Click(object? sender, EventArgs e)
        {
            if (_app != null) AbrirFormulario(new FrmPlatillos(_app), btnPlatillos);
        }

        private void btnReportes_Click(object? sender, EventArgs e)
        {
            if (_app != null) AbrirFormulario(new FrmReportesOcupacion(_app), btnReportes);
        }

        private void btnAuditoria_Click(object? sender, EventArgs e)
        {
            if (_app != null) AbrirFormulario(new FrmAuditoriaOperativa(_app), btnAuditoria);
        }

        private void btnUsuarios_Click(object? sender, EventArgs e)
        {
            if (_app != null) AbrirFormulario(new FrmUsuarios(_app), btnUsuarios);
        }

        private void btnAccesoMapa_Click(object? sender, EventArgs e)
        {
            if (_app == null) return;
            if (RolActual == "Cliente") AbrirFormulario(new FrmPortalHuesped(_app, 1), btnMisReservas);
            else AbrirFormulario(new FrmHabitaciones(_app), btnHabitaciones);
        }

        private void btnAccesoReserva_Click(object? sender, EventArgs e)
        {
            if (_app == null) return;
            if (RolActual == "Cliente") AbrirFormulario(new FrmPortalHuesped(_app, 0), btnExplorarSuites);
            else AbrirFormulario(new FrmNuevaReservacion(_app), btnNuevaReserva);
        }

        private void btnAccesoCheckIn_Click(object? sender, EventArgs e)
        {
            if (_app != null) AbrirFormulario(new FrmCheckInOut(_app), btnCheckInOut);
        }

        private void btnAccesoRestaurante_Click(object? sender, EventArgs e)
        {
            if (_app != null) AbrirFormulario(new FrmRestauranteHuespedes(_app), btnRestaurante);
        }

        private void AbrirFormulario(Form hijo, Button botonActivo)
        {
            MarcarBotonActivo(botonActivo);
            pnlContenedor.SuspendLayout();
            try
            {
                pnlDashboard.Visible = false;
                CerrarFormularioActivo();

                _formularioActivo = hijo;
                hijo.TopLevel = false;
                hijo.WindowState = FormWindowState.Normal;
                hijo.FormBorderStyle = FormBorderStyle.None;
                hijo.Dock = DockStyle.Fill;
                pnlContenedor.Controls.Add(hijo);
                hijo.BringToFront();
                hijo.Show();
            }
            finally
            {
                pnlContenedor.ResumeLayout(true);
            }

            pnlContenedor.PerformLayout();
            hijo.PerformLayout();
            if (_pnlToastRealtime is { IsDisposed: false, Visible: true })
            {
                PosicionarToastRealtime();
                _pnlToastRealtime.BringToFront();
            }
        }

        private void ConstruirToastRealtime()
        {
            int anchoToast = LogicalToDeviceUnits(340);
            int altoToast = LogicalToDeviceUnits(72);

            _pnlToastRealtime = new Panel
            {
                Name = "pnlToastRealtime",
                Visible = false,
                Dock = DockStyle.None,
                Size = new Size(anchoToast, altoToast),
                BackColor = Color.FromArgb(24, 42, 36),
                Cursor = Cursors.Hand
            };
            UiTheme.HabilitarDoubleBuffer(_pnlToastRealtime);
            _pnlToastRealtime.Paint += (_, e) =>
            {
                using var pen = new Pen(Color.FromArgb(62, 92, 82), 1f);
                e.Graphics.DrawRectangle(pen, 0, 0, _pnlToastRealtime.Width - 1, _pnlToastRealtime.Height - 1);
            };

            var pnlFranja = new Panel
            {
                Dock = DockStyle.Left,
                Width = LogicalToDeviceUnits(4),
                BackColor = UiTheme.DoradoHotel,
                Cursor = Cursors.Hand
            };

            _lblToastTitulo = new Label
            {
                Name = "lblToastTitulo",
                Text = "Actividad en tiempo real",
                ForeColor = Color.FromArgb(218, 190, 130),
                Font = _fontToastTitulo,
                AutoSize = true,
                Location = new Point(LogicalToDeviceUnits(14), LogicalToDeviceUnits(10)),
                Cursor = Cursors.Hand
            };

            var btnCerrarToast = new Button
            {
                Name = "btnCerrarToastRealtime",
                Text = "×",
                Size = new Size(LogicalToDeviceUnits(24), LogicalToDeviceUnits(22)),
                Location = new Point(anchoToast - LogicalToDeviceUnits(30), LogicalToDeviceUnits(6)),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(24, 42, 36),
                ForeColor = Color.FromArgb(200, 210, 204),
                Font = _fontToastCerrar,
                Cursor = Cursors.Hand,
                TabStop = false
            };
            btnCerrarToast.FlatAppearance.BorderSize = 0;
            btnCerrarToast.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 70, 61);
            btnCerrarToast.Click += (_, _) => OcultarToastRealtime();

            _lblToastResumen = new Label
            {
                Name = "lblToastResumen",
                AutoSize = false,
                AutoEllipsis = true,
                ForeColor = Color.White,
                Font = _fontToastResumen,
                Location = new Point(LogicalToDeviceUnits(14), LogicalToDeviceUnits(30)),
                Size = new Size(anchoToast - LogicalToDeviceUnits(26), LogicalToDeviceUnits(34)),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Cursor = Cursors.Hand
            };

            EventHandler alHacerClicToast = (_, _) =>
            {
                OcultarToastRealtime();
                AlternarPanelAsistente(true);
            };
            _pnlToastRealtime.Click += alHacerClicToast;
            pnlFranja.Click += alHacerClicToast;
            _lblToastTitulo.Click += alHacerClicToast;
            _lblToastResumen.Click += alHacerClicToast;

            _pnlToastRealtime.Controls.Add(_lblToastResumen);
            _pnlToastRealtime.Controls.Add(btnCerrarToast);
            _pnlToastRealtime.Controls.Add(_lblToastTitulo);
            _pnlToastRealtime.Controls.Add(pnlFranja);

            pnlContenedor.Controls.Add(_pnlToastRealtime);
            PosicionarToastRealtime();

            _timerToast = new System.Windows.Forms.Timer { Interval = 5000 };
            _timerToast.Tick += (_, _) => OcultarToastRealtime();
        }

        private void PosicionarToastRealtime()
        {
            if (_cerrando || IsDisposed || _pnlToastRealtime == null || _pnlToastRealtime.IsDisposed || pnlContenedor.IsDisposed)
                return;

            int anchoDisponible = pnlContenedor.ClientSize.Width;
            if (anchoDisponible <= 0)
                return;

            int x = Math.Max(
                LogicalToDeviceUnits(12),
                anchoDisponible - _pnlToastRealtime.Width - LogicalToDeviceUnits(20));
            int y = LogicalToDeviceUnits(14);
            _pnlToastRealtime.Location = new Point(x, y);
        }

        private void MostrarToastRealtime(EventoOperativoModel evento)
        {
            if (_cerrando || IsDisposed || _pnlToastRealtime == null || _pnlToastRealtime.IsDisposed || _lblToastResumen == null)
                return;

            _lblToastResumen.Text = string.IsNullOrWhiteSpace(evento.Resumen)
                ? $"{evento.Modulo}: {evento.Accion}"
                : evento.Resumen;

            PosicionarToastRealtime();
            _pnlToastRealtime.Visible = true;
            _pnlToastRealtime.BringToFront();

            if (_timerToast != null)
            {
                _timerToast.Stop();
                _timerToast.Start();
            }
        }

        private void OcultarToastRealtime()
        {
            _timerToast?.Stop();
            if (_pnlToastRealtime != null && !_pnlToastRealtime.IsDisposed)
            {
                _pnlToastRealtime.Visible = false;
            }
        }

        private async Task ConectarYRefrescarAsync()
        {
            if (_app == null || _cerrando || IsDisposed) return;
            bool saludOk = await _app.Api.VerificarSaludAsync();
            if (_cerrando || IsDisposed) return;

            if (saludOk)
            {
                if (_cerrando || IsDisposed) return;
                await _app.Realtime.ConectarAsync(_app.Api.BaseUrl, _app.SesionActual?.Token);
                if (_cerrando || IsDisposed) return;
                await CargarDashboardAsync();
                if (_cerrando || IsDisposed) return;
                await InicializarAsistenteSeguroAsync();
            }
            else
            {
                ActualizarBadgeConexion(false);
                MostrarErrorDashboard("No se pudo establecer conexión con el servicio del hotel.");
            }
        }

        private void MostrarErrorDashboard(string mensaje)
        {
            if (_cerrando || IsDisposed || pnlAlertaLimpieza.IsDisposed || lblAlertaLimpieza.IsDisposed)
                return;

            _colorPuntoAviso = UiTheme.ColoresEstado("Cancelada").Punto;
            lblAlertaLimpieza.Text = mensaje;
            pnlAlertaLimpieza.Invalidate();
        }

        private void ActualizarBadgeConexion(bool conectado)
        {
            if (_cerrando || IsDisposed) return;
            var (fondo, texto, _) = UiTheme.ColoresEstado(conectado ? "Disponible" : "Cancelada");
            lblEstadoRealtime.Text = conectado ? "En línea" : "Sin conexión";
            lblEstadoRealtime.BackColor = fondo;
            lblEstadoRealtime.ForeColor = texto;
            AjustarBarraSuperior();
        }

        private async Task CargarDashboardAsync()
        {
            if (_cerrando || IsDisposed) return;

            if (_cargandoDashboard)
            {
                _refrescoPendiente = true;
                return;
            }

            _cargandoDashboard = true;
            try
            {
                do
                {
                    _refrescoPendiente = false;
                    await CargarDashboardInternoAsync();
                }
                while (_refrescoPendiente && !_cerrando && !IsDisposed && pnlDashboard.Visible);
            }
            finally
            {
                _cargandoDashboard = false;
            }
        }

        private async Task CargarDashboardInternoAsync()
        {
            if (_cerrando || IsDisposed) return;

            try
            {
                if (RolActual == "Cliente")
                {
                    if (_resCtrl == null || _app?.SesionActual?.ClienteId is not int clienteId) return;
                    var resMis = await _resCtrl.BuscarAsync(clienteId: clienteId);
                    if (_cerrando || IsDisposed) return;

                    if (!resMis.Success || resMis.Data == null)
                    {
                        string error = string.IsNullOrWhiteSpace(resMis.Error)
                            ? "No se pudieron cargar sus reservaciones desde el servidor."
                            : $"No se pudieron cargar sus reservaciones: {resMis.Error}";
                        MostrarErrorDashboard(error);
                        return;
                    }

                    var lista = resMis.Data;
                    var activas = lista.Count(r => r.Estado == "EnCurso");
                    var restTotal = lista.Where(r => r.Estado != "Cancelada").Sum(r => r.TotalConsumosRestaurante);
                    var saldoTotal = lista.Where(r => r.Estado != "Cancelada").Sum(r => r.SaldoPendiente);

                    lblKpiOcupacion.Text = lista.Count.ToString();
                    lblKpiLlegadas.Text = activas.ToString();
                    lblKpiSalidas.Text = restTotal.ToString("C2");
                    lblKpiIngresos.Text = saldoTotal.ToString("C2");

                    if (_dgvRecientes != null)
                        _dgvRecientes.DataSource = lista.Take(6).ToList();

                    var enCurso = lista.FirstOrDefault(r => r.Estado == "EnCurso");
                    _colorPuntoAviso = UiTheme.ColoresEstado(enCurso != null ? "Disponible" : "Reservada").Punto;
                    lblAlertaLimpieza.Text = enCurso != null
                        ? $"Estadía activa en habitación {enCurso.HabitacionNumero} ({enCurso.Codigo}). Puede solicitar servicio a la habitación con cargo a su folio."
                        : "No tiene una estadía activa en este momento. Explore nuestras suites disponibles para planear su próxima visita.";
                    pnlAlertaLimpieza.Invalidate();
                    return;
                }

                if (_reportesCtrl == null) return;
                var res = await _reportesCtrl.ObtenerDashboardAsync();
                if (_cerrando || IsDisposed) return;

                if (res.Success && res.Data != null)
                {
                    var k = res.Data;
                    _ultimoKpi = k;
                    lblKpiOcupacion.Text = $"{k.PorcentajeOcupacion}% ({k.HabitacionesOcupadas}/{k.TotalHabitacionesActivas})";
                    lblKpiLlegadas.Text = k.LlegadasPendientesHoy.ToString();
                    lblKpiSalidas.Text = k.SalidasProgramadasHoy.ToString();
                    lblKpiIngresos.Text = RolActual == "Administrador"
                        ? k.IngresosDelMes.ToString("C2")
                        : k.PedidosActivosCocina.ToString();

                    _colorPuntoAviso = UiTheme.ColoresEstado(k.HabitacionesEnLimpieza > 0 ? "EnLimpieza" : "Disponible").Punto;
                    lblAlertaLimpieza.Text = k.HabitacionesEnLimpieza > 0
                        ? $"{k.HabitacionesEnLimpieza} habitación(es) pendiente(s) de limpieza · {k.HabitacionesDisponibles} disponibles · {k.PedidosActivosCocina} comanda(s) activas en cocina."
                        : $"Todas las habitaciones están listas · {k.HabitacionesDisponibles} disponibles · {k.PedidosActivosCocina} comanda(s) activas en cocina.";
                    pnlAlertaLimpieza.Invalidate();
                    _pnlGraficoDonut?.Invalidate();
                }
                else
                {
                    string error = string.IsNullOrWhiteSpace(res.Error)
                        ? "No se pudieron obtener los indicadores operativos del servidor."
                        : $"No se pudieron obtener los indicadores del hotel: {res.Error}";
                    MostrarErrorDashboard(error);
                }

                if (_resCtrl != null && _dgvRecientes != null)
                {
                    var resRecientes = await _resCtrl.BuscarAsync();
                    if (_cerrando || IsDisposed) return;
                    if (resRecientes.Success && resRecientes.Data != null)
                    {
                        _dgvRecientes.DataSource = resRecientes.Data.Take(8).ToList();
                    }
                    else if (res.Success)
                    {
                        string errorRec = string.IsNullOrWhiteSpace(resRecientes.Error)
                            ? "No se pudieron actualizar las reservaciones recientes."
                            : $"No se pudieron actualizar las reservaciones recientes: {resRecientes.Error}";
                        MostrarErrorDashboard(errorRec);
                    }
                }
            }
            catch (Exception ex)
            {
                MostrarErrorDashboard($"Ocurrió un error al actualizar el resumen operativo: {ex.Message}");
            }
        }
    }
}
