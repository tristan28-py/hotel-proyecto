using System.Drawing.Drawing2D;
using System.Net.Mail;
using System.Text.RegularExpressions;
using Hotel.WindowsForms.Controllers;
using Hotel.WindowsForms.Helpers;
using Hotel.WindowsForms.Models;
using Hotel.WindowsForms.Services;

namespace Hotel.WindowsForms.Views
{
    public partial class FrmLogin : Form
    {
        private static readonly Regex RegexUsernameRegistro = new(
            "^[a-zA-Z0-9._-]+$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant,
            TimeSpan.FromMilliseconds(250));
        private static readonly Color ColorInputNormal = Color.FromArgb(250, 249, 246);
        private static readonly Color ColorInputError = Color.FromArgb(254, 242, 242);

        private readonly HotelAppContext? _app;
        private readonly AuthMvcController? _authCtrl;
        private readonly Image? _fotoHero;
        private readonly int _baseAnchoLogin;
        private readonly int _baseAltoLogin;
        private readonly int _baseAnchoRegistro;
        private readonly int _baseAltoRegistro;
        private readonly ErrorProvider _errorProvider;
        private readonly Font _fontLoginTitulo = new("Segoe UI", 15f, FontStyle.Bold);
        private readonly Font _fontSeccionRegistro = new("Segoe UI", 8.75f, FontStyle.Bold);
        private readonly Font _fontRegSubtitulo = new("Segoe UI", 8.5f);
        private readonly Font _fontErrorRegistro = new("Segoe UI", 8.5f);
        private readonly Label _lblLoginSubtitulo;
        private readonly Label _lblRegSubtitulo;
        private readonly Label _lblSeccionPersonal;
        private readonly Label _lblSeccionCredenciales;
        private readonly Panel _pnlDivisorRegistro;
        private readonly Label _lblErrorRegistro;
        private bool _ajustandoLayout;
        private bool _autenticando;
        private bool _mostrarConfigServidor;
        private int _apiCheckVersion;

        public FrmLogin()
        {
            InitializeComponent();
            _baseAnchoLogin = pnlLoginContenedor.Width;
            _baseAltoLogin = pnlLoginContenedor.Height;
            _baseAnchoRegistro = pnlRegistroContenedor.Width;
            _baseAltoRegistro = pnlRegistroContenedor.Height;

            _errorProvider = new ErrorProvider
            {
                BlinkStyle = ErrorBlinkStyle.NeverBlink,
                ContainerControl = this
            };

            cboRegTipoDoc.Format += (_, e) =>
            {
                if (string.Equals(e.Value?.ToString(), "Cedula", StringComparison.OrdinalIgnoreCase))
                    e.Value = "Cédula";
            };
            cboRegTipoDoc.SelectedIndex = 0;
            _fotoHero = ImagenPlatilloHelper.ObtenerFotoHero();

            UiTheme.HabilitarDoubleBuffer(this);
            UiTheme.HabilitarDoubleBuffer(pnlMarca);
            UiTheme.HabilitarDoubleBuffer(pnlLoginContenedor);
            UiTheme.HabilitarDoubleBuffer(pnlRegistroContenedor);
            pnlMarca.Tag = "NoAutoTheme";
            pnlMarca.Paint += PnlMarca_Paint;

            // Tabs limpios y modernos en el panel derecho (sin pestañas grises clásicas)
            UiTheme.EstilizarTabControl(tabAuth);
            tabAuth.ItemSize = new Size(LogicalToDeviceUnits(210), LogicalToDeviceUnits(38));
            tabLogin.BackColor = Color.White;
            tabRegistro.BackColor = Color.White;
            tabLogin.AutoScroll = true;
            tabRegistro.AutoScroll = true;

            UiTheme.EstilizarBotonPrimario(btnIngresar, IconKind.Key);
            UiTheme.EstilizarBotonPrimario(btnRegistrar, IconKind.CheckCircle);

            ConfigurarInputsModernos(tabLogin);
            ConfigurarInputsModernos(tabRegistro);

            // Un solo encabezado Georgia ancla en toda la pantalla (lblNombreHotel en pnlMarca)
            lblBienvenida.Font = _fontLoginTitulo;
            lblBienvenida.ForeColor = UiTheme.TextoPrimario;
            lblBienvenida.Location = new Point(LogicalToDeviceUnits(16), LogicalToDeviceUnits(14));

            _lblLoginSubtitulo = new Label
            {
                Name = "lblLoginSubtitulo",
                Text = "Acceda a su estadía o al panel operativo del hotel.",
                Font = _fontRegSubtitulo,
                ForeColor = UiTheme.TextoSecundario,
                Location = new Point(LogicalToDeviceUnits(16), LogicalToDeviceUnits(44)),
                AutoSize = true
            };
            pnlLoginContenedor.Controls.Add(_lblLoginSubtitulo);

            lblUsuario.Location = new Point(LogicalToDeviceUnits(16), LogicalToDeviceUnits(78));
            txtUsuario.Location = new Point(LogicalToDeviceUnits(16), LogicalToDeviceUnits(100));
            lblPassword.Location = new Point(LogicalToDeviceUnits(16), LogicalToDeviceUnits(148));
            txtPassword.Location = new Point(LogicalToDeviceUnits(16), LogicalToDeviceUnits(170));
            btnIngresar.Location = new Point(LogicalToDeviceUnits(16), LogicalToDeviceUnits(224));

            _lblRegSubtitulo = new Label
            {
                Name = "lblRegSubtitulo",
                Text = "Complete sus datos para reservar y gestionar su estadía.",
                Font = _fontRegSubtitulo,
                ForeColor = UiTheme.TextoSecundario,
                Location = new Point(LogicalToDeviceUnits(16), LogicalToDeviceUnits(8)),
                Size = new Size(Math.Max(LogicalToDeviceUnits(240), pnlRegistroContenedor.Width - LogicalToDeviceUnits(32)), LogicalToDeviceUnits(18)),
                AutoEllipsis = true
            };
            _lblSeccionPersonal = new Label
            {
                Name = "lblSeccionPersonal",
                Text = "1. Datos personales",
                Font = _fontSeccionRegistro,
                ForeColor = UiTheme.AccionPrimaria,
                Location = new Point(LogicalToDeviceUnits(16), LogicalToDeviceUnits(34)),
                AutoSize = true
            };
            _pnlDivisorRegistro = new Panel
            {
                Name = "pnlDivisorRegistro",
                BackColor = UiTheme.BordeSutil,
                Location = new Point(LogicalToDeviceUnits(16), LogicalToDeviceUnits(248)),
                Size = new Size(Math.Max(LogicalToDeviceUnits(240), pnlRegistroContenedor.Width - LogicalToDeviceUnits(32)), 1),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            _lblSeccionCredenciales = new Label
            {
                Name = "lblSeccionCredenciales",
                Text = "2. Credenciales de acceso",
                Font = _fontSeccionRegistro,
                ForeColor = UiTheme.AccionPrimaria,
                Location = new Point(LogicalToDeviceUnits(16), LogicalToDeviceUnits(260)),
                AutoSize = true
            };
            _lblErrorRegistro = new Label
            {
                Name = "lblErrorRegistro",
                AutoSize = true,
                BackColor = UiTheme.PeligroFondo,
                ForeColor = UiTheme.PeligroTexto,
                Font = _fontErrorRegistro,
                Padding = new Padding(LogicalToDeviceUnits(10), LogicalToDeviceUnits(8), LogicalToDeviceUnits(10), LogicalToDeviceUnits(8)),
                Visible = false
            };
            pnlRegistroContenedor.Controls.Add(_lblRegSubtitulo);
            pnlRegistroContenedor.Controls.Add(_lblSeccionPersonal);
            pnlRegistroContenedor.Controls.Add(_pnlDivisorRegistro);
            pnlRegistroContenedor.Controls.Add(_lblSeccionCredenciales);
            pnlRegistroContenedor.Controls.Add(_lblErrorRegistro);

            // Agrupación visual con respiración entre datos personales y credenciales
            int yDoc = LogicalToDeviceUnits(58);
            int pasoFila = LogicalToDeviceUnits(38);
            lblRegDoc.Location = new Point(LogicalToDeviceUnits(16), yDoc + LogicalToDeviceUnits(3));
            cboRegTipoDoc.Location = new Point(cboRegTipoDoc.Left, yDoc);
            txtRegNumDoc.Location = new Point(txtRegNumDoc.Left, yDoc);

            lblRegNombres.Location = new Point(LogicalToDeviceUnits(16), yDoc + pasoFila + LogicalToDeviceUnits(3));
            txtRegNombres.Location = new Point(txtRegNombres.Left, yDoc + pasoFila);

            lblRegApellidos.Location = new Point(LogicalToDeviceUnits(16), yDoc + pasoFila * 2 + LogicalToDeviceUnits(3));
            txtRegApellidos.Location = new Point(txtRegApellidos.Left, yDoc + pasoFila * 2);

            lblRegEmail.Location = new Point(LogicalToDeviceUnits(16), yDoc + pasoFila * 3 + LogicalToDeviceUnits(3));
            txtRegEmail.Location = new Point(txtRegEmail.Left, yDoc + pasoFila * 3);

            lblRegTel.Location = new Point(LogicalToDeviceUnits(16), yDoc + pasoFila * 4 + LogicalToDeviceUnits(3));
            txtRegTel.Location = new Point(txtRegTel.Left, yDoc + pasoFila * 4);

            int yUser = LogicalToDeviceUnits(286);
            lblRegUser.Location = new Point(LogicalToDeviceUnits(16), yUser + LogicalToDeviceUnits(3));
            txtRegUser.Location = new Point(txtRegUser.Left, yUser);

            lblRegPass.Location = new Point(LogicalToDeviceUnits(16), yUser + pasoFila + LogicalToDeviceUnits(3));
            txtRegPass.Location = new Point(txtRegPass.Left, yUser + pasoFila);

            foreach (var tb in ObtenerCamposRegistro())
                tb.TextChanged += (_, _) => LimpiarErrorCampoRegistro(tb);

            txtUsuario.TextChanged += (_, _) => LimpiarErrorCampoSimple(txtUsuario);
            txtPassword.TextChanged += (_, _) => LimpiarErrorCampoSimple(txtPassword);

            Resize += (_, _) => AjustarLayoutResponsive();
            pnlMarca.Resize += (_, _) =>
            {
                if (!_ajustandoLayout) AjustarLayoutMarca();
            };
            tabAuth.Resize += (_, _) =>
            {
                if (!_ajustandoLayout) AjustarPestanasYContenedores();
            };
            tabAuth.SelectedIndexChanged += (_, _) =>
            {
                AcceptButton = tabAuth.SelectedIndex == 0 ? btnIngresar : btnRegistrar;
                if (!_ajustandoLayout) CentrarContenedoresAuth();
            };
            tabLogin.Resize += (_, _) =>
            {
                if (!_ajustandoLayout) CentrarPanelEnTab(tabLogin, pnlLoginContenedor);
            };
            tabRegistro.Resize += (_, _) =>
            {
                if (!_ajustandoLayout) CentrarPanelEnTab(tabRegistro, pnlRegistroContenedor);
            };
            lblEstadoApi.SizeChanged += (_, _) => AjustarAlturaContenedorLogin();
            Load += (_, _) =>
            {
                AjustarLayoutResponsive();
                _ = VerificarEstadoApiAsync();
            };

            Disposed += (_, _) =>
            {
                _errorProvider.Dispose();
                _fontLoginTitulo.Dispose();
                _fontSeccionRegistro.Dispose();
                _fontRegSubtitulo.Dispose();
                _fontErrorRegistro.Dispose();
            };

            KeyPreview = true;
            AlternarConfiguracionServidor(false);
            AjustarLayoutResponsive();
        }

        public FrmLogin(HotelAppContext app) : this()
        {
            _app = app;
            _authCtrl = new AuthMvcController(app.Api);
            txtApiUrl.Text = app.Api.BaseUrl;
        }

        private static void ConfigurarInputsModernos(Control contenedor)
        {
            foreach (Control c in contenedor.Controls)
            {
                if (c is TextBox tb)
                {
                    tb.BorderStyle = BorderStyle.FixedSingle;
                    tb.BackColor = Color.FromArgb(250, 249, 246);
                    tb.ForeColor = UiTheme.TextoOscuro;
                }
                else if (c is ComboBox cb)
                {
                    cb.FlatStyle = FlatStyle.Standard;
                    cb.BackColor = Color.White;
                    cb.ForeColor = UiTheme.TextoOscuro;
                }

                if (c.HasChildren)
                {
                    ConfigurarInputsModernos(c);
                }
            }
        }

        private void AjustarLayoutResponsive()
        {
            if (_ajustandoLayout || IsDisposed || WindowState == FormWindowState.Minimized)
                return;

            if (ClientSize.Width <= 0 || ClientSize.Height <= 0)
                return;

            _ajustandoLayout = true;
            try
            {
                int minMarca = LogicalToDeviceUnits(340);
                int maxMarca = LogicalToDeviceUnits(560);
                int anchoMarca = Math.Clamp((int)(ClientSize.Width * 0.43), minMarca, maxMarca);
                if (pnlMarca.Width != anchoMarca)
                {
                    pnlMarca.Width = anchoMarca;
                }

                AjustarLayoutMarca();
                AjustarPestanasYContenedores();
            }
            finally
            {
                _ajustandoLayout = false;
            }
        }

        private void AjustarLayoutMarca()
        {
            if (IsDisposed || pnlMarca.IsDisposed)
                return;

            int w = pnlMarca.ClientSize.Width;
            int h = pnlMarca.ClientSize.Height;
            if (w <= 0 || h <= 0)
                return;

            int padX = Math.Clamp(w / 14, LogicalToDeviceUnits(24), LogicalToDeviceUnits(34));
            int contentW = Math.Max(LogicalToDeviceUnits(220), w - padX * 2);
            int bottomMargin = Math.Clamp(h / 18, LogicalToDeviceUnits(28), LogicalToDeviceUnits(48));

            pnlMarca.SuspendLayout();
            try
            {
                lblDescripcionMarca.MaximumSize = new Size(contentW, 0);
                lblSubtituloMarca.MaximumSize = new Size(contentW, 0);
                lblNombreHotel.MaximumSize = new Size(contentW, 0);

                int descH = lblDescripcionMarca.GetPreferredSize(new Size(contentW, 0)).Height;
                int descY = Math.Max(LogicalToDeviceUnits(120), h - bottomMargin - descH);
                int lineaY = Math.Max(LogicalToDeviceUnits(104), descY - LogicalToDeviceUnits(14));

                int subH = lblSubtituloMarca.GetPreferredSize(new Size(contentW, 0)).Height;
                int subY = Math.Max(LogicalToDeviceUnits(78), lineaY - LogicalToDeviceUnits(10) - subH);

                int titH = lblNombreHotel.GetPreferredSize(new Size(contentW, 0)).Height;
                int titY = Math.Max(LogicalToDeviceUnits(24), subY - LogicalToDeviceUnits(6) - titH);

                lblNombreHotel.Location = new Point(Math.Max(0, padX - LogicalToDeviceUnits(2)), titY);
                lblSubtituloMarca.Location = new Point(padX, subY);
                pnlLineaDorada.Location = new Point(padX, lineaY);
                lblDescripcionMarca.Location = new Point(padX, descY);
            }
            finally
            {
                pnlMarca.ResumeLayout(true);
            }

            pnlMarca.Invalidate();
        }

        private void AjustarPestanasYContenedores()
        {
            if (IsDisposed || tabAuth.IsDisposed)
                return;

            int anchoTabArea = tabAuth.ClientSize.Width;
            if (anchoTabArea > 0)
            {
                int anchoPestana = Math.Clamp(
                    (anchoTabArea - LogicalToDeviceUnits(12)) / 2,
                    LogicalToDeviceUnits(140),
                    LogicalToDeviceUnits(220));
                int altoPestana = LogicalToDeviceUnits(38);
                if (tabAuth.ItemSize.Width != anchoPestana || tabAuth.ItemSize.Height != altoPestana)
                {
                    tabAuth.ItemSize = new Size(anchoPestana, altoPestana);
                }
            }

            CentrarContenedoresAuth();
        }

        private void CentrarContenedoresAuth()
        {
            CentrarPanelEnTab(tabLogin, pnlLoginContenedor);
            CentrarPanelEnTab(tabRegistro, pnlRegistroContenedor);
        }

        private int ObtenerAltoBaseLogin() =>
            _mostrarConfigServidor
                ? Math.Max(_baseAltoLogin, LogicalToDeviceUnits(430))
                : LogicalToDeviceUnits(320);

        internal void AlternarConfiguracionServidor(bool mostrar)
        {
            if (IsDisposed || pnlLoginContenedor.IsDisposed)
                return;

            _mostrarConfigServidor = mostrar;
            lblApiUrl.Visible = mostrar;
            txtApiUrl.Visible = mostrar;

            if (!mostrar)
            {
                lblEstadoApi.Location = new Point(lblEstadoApi.Left, btnIngresar.Bottom + LogicalToDeviceUnits(16));
            }
            else
            {
                lblApiUrl.Location = new Point(lblApiUrl.Left, btnIngresar.Bottom + LogicalToDeviceUnits(18));
                txtApiUrl.Location = new Point(txtApiUrl.Left, lblApiUrl.Bottom + LogicalToDeviceUnits(5));
                lblEstadoApi.Location = new Point(lblEstadoApi.Left, txtApiUrl.Bottom + LogicalToDeviceUnits(14));
            }

            AjustarAlturaContenedorLogin();
            CentrarPanelEnTab(tabLogin, pnlLoginContenedor);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.Control && e.Shift && e.KeyCode == Keys.S)
            {
                AlternarConfiguracionServidor(!_mostrarConfigServidor);
                e.SuppressKeyPress = true;
                return;
            }

            base.OnKeyDown(e);
        }

        private void AjustarAlturaContenedorLogin()
        {
            if (IsDisposed || pnlLoginContenedor.IsDisposed)
                return;

            int altoBase = ObtenerAltoBaseLogin();
            int altoDeseado = Math.Max(altoBase, lblEstadoApi.Bottom + LogicalToDeviceUnits(20));
            if (pnlLoginContenedor.Height != altoDeseado)
            {
                pnlLoginContenedor.Height = altoDeseado;
                CentrarPanelEnTab(tabLogin, pnlLoginContenedor);
            }
        }

        private void AjustarAlturaContenedorRegistro()
        {
            ActualizarGeometriaRegistro();
            CentrarPanelEnTab(tabRegistro, pnlRegistroContenedor);
        }

        private void ActualizarGeometriaRegistro()
        {
            if (IsDisposed || pnlRegistroContenedor.IsDisposed || _lblErrorRegistro == null)
                return;

            int margenHorizontal = LogicalToDeviceUnits(44);
            int anchoContenido = Math.Max(LogicalToDeviceUnits(200), pnlRegistroContenedor.Width - margenHorizontal);
            _lblRegSubtitulo.Width = anchoContenido;

            if (_lblErrorRegistro.Visible)
            {
                _lblErrorRegistro.MaximumSize = new Size(anchoContenido, 0);
                _lblErrorRegistro.Location = new Point(LogicalToDeviceUnits(16), txtRegPass.Bottom + LogicalToDeviceUnits(12));
                var pref = _lblErrorRegistro.GetPreferredSize(new Size(anchoContenido, 0));
                _lblErrorRegistro.Size = new Size(anchoContenido, pref.Height);
                btnRegistrar.Location = new Point(LogicalToDeviceUnits(16), _lblErrorRegistro.Bottom + LogicalToDeviceUnits(12));
            }
            else
            {
                btnRegistrar.Location = new Point(LogicalToDeviceUnits(16), txtRegPass.Bottom + LogicalToDeviceUnits(20));
            }

            btnRegistrar.Width = anchoContenido;
            int altoDeseado = Math.Max(_baseAltoRegistro, btnRegistrar.Bottom + LogicalToDeviceUnits(20));
            if (pnlRegistroContenedor.Height != altoDeseado)
                pnlRegistroContenedor.Height = altoDeseado;
        }

        private void CentrarPanelEnTab(TabPage tab, Panel contenedor)
        {
            if (IsDisposed || tab.IsDisposed || contenedor.IsDisposed)
                return;

            int availW = tab.ClientSize.Width > 0 ? tab.ClientSize.Width : tabAuth.DisplayRectangle.Width;
            int availH = tab.ClientSize.Height > 0 ? tab.ClientSize.Height : tabAuth.DisplayRectangle.Height;
            if (availW <= 0 || availH <= 0)
                return;

            int margen = LogicalToDeviceUnits(12);
            bool esLogin = ReferenceEquals(contenedor, pnlLoginContenedor);
            int anchoBase = esLogin ? _baseAnchoLogin : _baseAnchoRegistro;
            int maxCardW = Math.Max(anchoBase, LogicalToDeviceUnits(460));
            int minCardW = Math.Min(maxCardW, Math.Max(LogicalToDeviceUnits(300), (int)(anchoBase * 0.80)));
            int cardW = Math.Clamp(availW - margen * 2, minCardW, maxCardW);

            if (contenedor.Width != cardW)
            {
                contenedor.Width = cardW;
            }

            if (esLogin)
            {
                int maxEstadoW = Math.Max(LogicalToDeviceUnits(200), contenedor.Width - LogicalToDeviceUnits(32));
                if (lblEstadoApi.MaximumSize.Width != maxEstadoW)
                {
                    lblEstadoApi.MaximumSize = new Size(maxEstadoW, 0);
                }

                int altoBase = ObtenerAltoBaseLogin();
                int altoDeseado = Math.Max(altoBase, lblEstadoApi.Bottom + LogicalToDeviceUnits(20));
                if (contenedor.Height != altoDeseado)
                {
                    contenedor.Height = altoDeseado;
                }
            }
            else
            {
                ActualizarGeometriaRegistro();
            }

            bool cabeHorizontal = availW >= contenedor.Width + margen * 2;
            bool cabeVertical = availH >= contenedor.Height + margen * 2;
            if (cabeHorizontal && cabeVertical && tab.AutoScrollPosition != Point.Empty)
            {
                tab.AutoScrollPosition = Point.Empty;
            }

            int x = cabeHorizontal
                ? (availW - contenedor.Width) / 2
                : margen + tab.AutoScrollPosition.X;
            int y = cabeVertical
                ? (availH - contenedor.Height) / 2
                : margen + tab.AutoScrollPosition.Y;

            var nuevaUbicacion = new Point(x, y);
            if (contenedor.Location != nuevaUbicacion)
            {
                contenedor.Location = nuevaUbicacion;
            }
        }

        private void PnlMarca_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = pnlMarca.ClientRectangle;
            if (rect.Width <= 0 || rect.Height <= 0)
                return;

            if (_fotoHero != null)
            {
                UiTheme.DibujarImagenCover(g, _fotoHero, rect);

                int scrimTop = rect.Height / 3;
                int scrimH = rect.Height - scrimTop;
                if (scrimH > 0)
                {
                    var scrimRect = new Rectangle(0, scrimTop, rect.Width, scrimH);
                    using var scrim = new LinearGradientBrush(
                        scrimRect,
                        Color.FromArgb(0, 18, 28, 24),
                        Color.FromArgb(236, 18, 28, 24),
                        90f);
                    scrim.WrapMode = WrapMode.TileFlipXY;
                    g.FillRectangle(scrim, scrimRect);
                }
            }
            else
            {
                using var grad = new LinearGradientBrush(
                    rect,
                    Color.FromArgb(31, 53, 46),
                    Color.FromArgb(20, 35, 30),
                    90f);
                grad.WrapMode = WrapMode.TileFlipXY;
                g.FillRectangle(grad, rect);
            }
        }

        private void EstablecerEstadoApi(string mensaje, Color color)
        {
            if (IsDisposed || lblEstadoApi.IsDisposed)
                return;

            lblEstadoApi.ForeColor = color;
            lblEstadoApi.Text = mensaje;
            AjustarAlturaContenedorLogin();
        }

        private void EstablecerAutenticando(bool enCurso)
        {
            _autenticando = enCurso;
            if (!IsDisposed)
            {
                btnIngresar.Enabled = !enCurso;
                btnRegistrar.Enabled = !enCurso;
            }
        }

        private IEnumerable<TextBox> ObtenerCamposRegistro() =>
        [
            txtRegNumDoc,
            txtRegNombres,
            txtRegApellidos,
            txtRegEmail,
            txtRegTel,
            txtRegUser,
            txtRegPass
        ];

        private void LimpiarErrorCampoSimple(TextBox campo)
        {
            if (IsDisposed || campo.IsDisposed)
                return;

            _errorProvider.SetError(campo, string.Empty);
            campo.BackColor = ColorInputNormal;
        }

        private void LimpiarErrorCampoRegistro(TextBox campo)
        {
            LimpiarErrorCampoSimple(campo);
            if (_lblErrorRegistro != null &&
                _lblErrorRegistro.Visible &&
                ObtenerCamposRegistro().All(tb => string.IsNullOrEmpty(_errorProvider.GetError(tb))))
            {
                OcultarErrorRegistro();
            }
        }

        private void LimpiarErroresRegistro()
        {
            foreach (var tb in ObtenerCamposRegistro())
                LimpiarErrorCampoSimple(tb);
            OcultarErrorRegistro();
        }

        private void OcultarErrorRegistro()
        {
            if (_lblErrorRegistro == null || _lblErrorRegistro.IsDisposed)
                return;

            _lblErrorRegistro.Text = string.Empty;
            _lblErrorRegistro.Visible = false;
            AjustarAlturaContenedorRegistro();
        }

        private void MostrarErroresRegistro(IReadOnlyList<(Control Campo, string Mensaje)> errores, string encabezado)
        {
            if (errores.Count == 0 || _lblErrorRegistro == null)
                return;

            int padIcono = LogicalToDeviceUnits(4);
            foreach (var (campo, mensaje) in errores)
            {
                _errorProvider.SetIconPadding(campo, padIcono);
                _errorProvider.SetError(campo, mensaje);
                if (campo is TextBox tb)
                    tb.BackColor = ColorInputError;
            }

            _lblErrorRegistro.Text = errores.Count == 1
                ? errores[0].Mensaje
                : encabezado + Environment.NewLine + string.Join(Environment.NewLine, errores.Select(e => $"• {e.Mensaje}"));
            _lblErrorRegistro.Visible = true;
            AjustarAlturaContenedorRegistro();

            if (errores[0].Campo.CanFocus)
                errores[0].Campo.Focus();
        }

        private void LimpiarCamposRegistro()
        {
            txtRegUser.Clear();
            txtRegPass.Clear();
            txtRegNumDoc.Clear();
            txtRegNombres.Clear();
            txtRegApellidos.Clear();
            txtRegEmail.Clear();
            txtRegTel.Clear();
            if (cboRegTipoDoc.Items.Count > 0)
            {
                cboRegTipoDoc.SelectedIndex = 0;
            }
            LimpiarErroresRegistro();
        }

        internal List<(Control Campo, string Mensaje)> ValidarFormularioRegistro()
        {
            var errores = new List<(Control Campo, string Mensaje)>();

            string numDoc = txtRegNumDoc.Text.Trim();
            if (string.IsNullOrWhiteSpace(numDoc))
                errores.Add((txtRegNumDoc, "Documento: ingrese su número de documento."));
            else if (numDoc.Length > 30)
                errores.Add((txtRegNumDoc, "Documento: no puede exceder 30 caracteres."));

            string nombres = txtRegNombres.Text.Trim();
            if (string.IsNullOrWhiteSpace(nombres))
                errores.Add((txtRegNombres, "Nombres: ingrese sus nombres."));
            else if (nombres.Length > 100)
                errores.Add((txtRegNombres, "Nombres: no puede exceder 100 caracteres."));

            string apellidos = txtRegApellidos.Text.Trim();
            if (string.IsNullOrWhiteSpace(apellidos))
                errores.Add((txtRegApellidos, "Apellidos: ingrese sus apellidos."));
            else if (apellidos.Length > 100)
                errores.Add((txtRegApellidos, "Apellidos: no puede exceder 100 caracteres."));
            else if (!string.IsNullOrWhiteSpace(nombres) && (nombres.Length + 1 + apellidos.Length) > 120)
                errores.Add((txtRegApellidos, "Nombre completo: entre nombres y apellidos no deben exceder 120 caracteres."));

            string email = txtRegEmail.Text.Trim();
            if (string.IsNullOrWhiteSpace(email))
                errores.Add((txtRegEmail, "Correo: ingrese un correo electrónico."));
            else if (email.Length > 150)
                errores.Add((txtRegEmail, "Correo: no puede exceder 150 caracteres."));
            else if (!EsEmailValidoCliente(email))
                errores.Add((txtRegEmail, "Correo: ingrese un correo electrónico válido (ej. nombre@dominio.com)."));

            string telefono = txtRegTel.Text.Trim();
            if (string.IsNullOrWhiteSpace(telefono))
                errores.Add((txtRegTel, "Teléfono: ingrese su número de teléfono."));
            else if (telefono.Length > 30)
                errores.Add((txtRegTel, "Teléfono: no puede exceder 30 caracteres."));

            string usuario = txtRegUser.Text.Trim();
            if (string.IsNullOrWhiteSpace(usuario))
                errores.Add((txtRegUser, "Usuario: elija un nombre de usuario."));
            else if (usuario.Length < 3 || usuario.Length > 50)
                errores.Add((txtRegUser, "Usuario: debe tener entre 3 y 50 caracteres."));
            else if (!RegexUsernameRegistro.IsMatch(usuario))
                errores.Add((txtRegUser, "Usuario: solo puede usar letras, números, punto, guion y guion bajo (sin espacios)."));

            string pass = txtRegPass.Text;
            if (string.IsNullOrWhiteSpace(pass))
                errores.Add((txtRegPass, "Contraseña: ingrese una contraseña."));
            else if (pass.Length < 6 || pass.Length > 100)
                errores.Add((txtRegPass, "Contraseña: debe tener entre 6 y 100 caracteres."));

            return errores;
        }

        private static bool EsEmailValidoCliente(string email)
        {
            if (string.IsNullOrWhiteSpace(email) || email.Any(char.IsWhiteSpace))
                return false;

            if (!MailAddress.TryCreate(email, out MailAddress? mail))
                return false;

            if (!string.Equals(mail.Address, email, StringComparison.Ordinal))
                return false;

            string host = mail.Host;
            if (string.IsNullOrWhiteSpace(host) || host.StartsWith('.') || host.EndsWith('.') || host.Contains("..", StringComparison.Ordinal))
                return false;

            int ultimoPunto = host.LastIndexOf('.');
            if (ultimoPunto <= 0 || ultimoPunto >= host.Length - 2)
                return false;

            string usuario = mail.User;
            return !string.IsNullOrWhiteSpace(usuario) &&
                   !usuario.StartsWith('.') &&
                   !usuario.EndsWith('.') &&
                   !usuario.Contains("..", StringComparison.Ordinal);
        }

        private async Task VerificarEstadoApiAsync()
        {
            if (_app == null || IsDisposed)
                return;

            int version = ++_apiCheckVersion;
            try
            {
                bool disponible = await _app.Api.VerificarSaludAsync();
                if (IsDisposed || version != _apiCheckVersion)
                    return;

                if (disponible)
                {
                    string mensaje = _mostrarConfigServidor
                        ? $"Servidor disponible ({_app.Api.BaseUrl}). Ingrese sus credenciales."
                        : "Servicio en línea. Ingrese sus credenciales para continuar.";
                    EstablecerEstadoApi(mensaje, UiTheme.ColoresEstado("Disponible").Texto);
                }
                else
                {
                    string mensaje = _mostrarConfigServidor
                        ? $"No se detectó respuesta en {_app.Api.BaseUrl}. Verifique la dirección del servidor."
                        : "Servicio temporalmente no disponible. Intente nuevamente en unos instantes.";
                    EstablecerEstadoApi(mensaje, UiTheme.TextoSuave);
                }
            }
            catch
            {
                if (!IsDisposed && version == _apiCheckVersion)
                {
                    string mensaje = _mostrarConfigServidor
                        ? $"No se pudo verificar el servidor en {_app.Api.BaseUrl}."
                        : "Servicio temporalmente no disponible. Intente nuevamente en unos instantes.";
                    EstablecerEstadoApi(mensaje, UiTheme.TextoSuave);
                }
            }
        }

        private void RestablecerEstadoTrasCierreSesion()
        {
            _apiCheckVersion++;
            _autenticando = false;
            txtPassword.Clear();
            LimpiarCamposRegistro();
            if (_app != null)
            {
                txtApiUrl.Text = _app.Api.BaseUrl;
            }
            tabAuth.SelectedIndex = 0;
            AcceptButton = btnIngresar;
            EstablecerAutenticando(false);
            EstablecerEstadoApi("Sesión cerrada. Verificando disponibilidad del servicio...", UiTheme.TextoSuave);
        }

        private bool IntentarActualizarUrlApi()
        {
            if (_app == null) return false;
            if (!_mostrarConfigServidor) return true;
            if (_app.Api.ActualizarBaseUrl(txtApiUrl.Text.Trim()))
                return true;

            _apiCheckVersion++;
            EstablecerEstadoApi("URL de API inválida.", UiTheme.PeligroTexto);
            MessageBox.Show(
                "La URL de la API no es válida. Use una dirección completa http:// o https:// (por ejemplo, http://localhost:5295).",
                "URL de servidor inválida",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return false;
        }

        private async void btnIngresar_Click(object? sender, EventArgs e)
        {
            if (_app == null || _authCtrl == null || _autenticando) return;
            if (!IntentarActualizarUrlApi()) return;

            LimpiarErrorCampoSimple(txtUsuario);
            LimpiarErrorCampoSimple(txtPassword);

            var erroresLogin = new List<(Control Campo, string Mensaje)>();
            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
                erroresLogin.Add((txtUsuario, "Ingrese su nombre de usuario."));
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
                erroresLogin.Add((txtPassword, "Ingrese su contraseña."));

            if (erroresLogin.Count > 0)
            {
                int padIcono = LogicalToDeviceUnits(4);
                foreach (var (campo, msg) in erroresLogin)
                {
                    _errorProvider.SetIconPadding(campo, padIcono);
                    _errorProvider.SetError(campo, msg);
                    if (campo is TextBox tb)
                        tb.BackColor = ColorInputError;
                }
                _apiCheckVersion++;
                EstablecerEstadoApi(string.Join(" ", erroresLogin.Select(x => x.Mensaje)), UiTheme.PeligroTexto);
                if (erroresLogin[0].Campo.CanFocus)
                    erroresLogin[0].Campo.Focus();
                return;
            }

            _apiCheckVersion++;
            EstablecerAutenticando(true);
            EstablecerEstadoApi("Verificando acceso...", UiTheme.TextoSuave);

            LoginResponseModel? sesionAutenticada = null;
            try
            {
                var res = await _authCtrl.LoginAsync(new LoginRequestModel
                {
                    Username = txtUsuario.Text.Trim(),
                    Password = txtPassword.Text
                });

                if (IsDisposed) return;

                if (!res.Success || res.Data == null)
                {
                    string error = string.IsNullOrWhiteSpace(res.Error)
                        ? "No se pudo validar el acceso con el servidor."
                        : res.Error;
                    EstablecerEstadoApi(error, UiTheme.PeligroTexto);
                    MessageBox.Show(error, "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!HotelApiClient.EsTokenValidoParaHeader(res.Data.Token))
                {
                    const string errorToken = "El servidor respondió sin un token de autenticación válido. Intente nuevamente.";
                    EstablecerEstadoApi(errorToken, UiTheme.PeligroTexto);
                    MessageBox.Show(errorToken, "Sesión inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                sesionAutenticada = res.Data;
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                {
                    string error = $"Error inesperado al iniciar sesión: {ex.Message}";
                    EstablecerEstadoApi(error, UiTheme.PeligroTexto);
                    MessageBox.Show(error, "Error de acceso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            finally
            {
                EstablecerAutenticando(false);
            }

            if (sesionAutenticada != null && !IsDisposed)
            {
                AbrirPrincipal(sesionAutenticada);
            }
        }

        private async void btnRegistrar_Click(object? sender, EventArgs e)
        {
            await RegistrarCuentaAsync();
        }

        internal async Task RegistrarCuentaAsync()
        {
            if (_app == null || _authCtrl == null || _autenticando) return;
            if (!IntentarActualizarUrlApi()) return;

            LimpiarErroresRegistro();
            var errores = ValidarFormularioRegistro();
            if (errores.Count > 0)
            {
                MostrarErroresRegistro(errores, "Complete los siguientes campos obligatorios:");
                return;
            }

            _apiCheckVersion++;
            EstablecerAutenticando(true);

            LoginResponseModel? sesionRegistrada = null;
            try
            {
                var res = await _authCtrl.RegistrarHuespedAsync(new RegistroHuespedRequestModel
                {
                    Username = txtRegUser.Text.Trim(),
                    Password = txtRegPass.Text,
                    TipoDocumento = cboRegTipoDoc.SelectedItem?.ToString() ?? "Cedula",
                    NumeroDocumento = txtRegNumDoc.Text.Trim(),
                    Nombres = txtRegNombres.Text.Trim(),
                    Apellidos = txtRegApellidos.Text.Trim(),
                    Email = txtRegEmail.Text.Trim(),
                    Telefono = txtRegTel.Text.Trim()
                });

                if (IsDisposed) return;

                if (!res.Success || res.Data == null)
                {
                    string error = string.IsNullOrWhiteSpace(res.Error)
                        ? "No se pudo completar el registro en el servidor."
                        : res.Error;
                    Control campoAsociado = ResolverCampoErrorRegistro(error);
                    MostrarErroresRegistro([(campoAsociado, error)], "No se pudo completar el registro:");
                    return;
                }

                if (!HotelApiClient.EsTokenValidoParaHeader(res.Data.Token))
                {
                    const string errorToken = "La cuenta se registró sin un token de sesión válido. Inicie sesión desde la pestaña de acceso.";
                    MostrarErroresRegistro([(txtRegUser, errorToken)], "Sesión inválida:");
                    return;
                }

                MessageBox.Show("Cuenta creada correctamente. Bienvenido a Hotel Costa Dorada.", "Registro exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCamposRegistro();
                sesionRegistrada = res.Data;
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                {
                    MostrarErroresRegistro([(txtRegUser, $"Error inesperado al registrar la cuenta: {ex.Message}")], "Error de registro:");
                }
            }
            finally
            {
                EstablecerAutenticando(false);
            }

            if (sesionRegistrada != null && !IsDisposed)
            {
                AbrirPrincipal(sesionRegistrada);
            }
        }

        private Control ResolverCampoErrorRegistro(string error)
        {
            if (error.Contains("documento", StringComparison.OrdinalIgnoreCase))
                return txtRegNumDoc;
            if (error.Contains("correo", StringComparison.OrdinalIgnoreCase) || error.Contains("email", StringComparison.OrdinalIgnoreCase))
                return txtRegEmail;
            if (error.Contains("usuario", StringComparison.OrdinalIgnoreCase))
                return txtRegUser;
            if (error.Contains("contraseña", StringComparison.OrdinalIgnoreCase))
                return txtRegPass;
            if (error.Contains("teléfono", StringComparison.OrdinalIgnoreCase))
                return txtRegTel;
            if (error.Contains("apellido", StringComparison.OrdinalIgnoreCase))
                return txtRegApellidos;
            if (error.Contains("nombre", StringComparison.OrdinalIgnoreCase))
                return txtRegNombres;

            return txtRegUser;
        }

        private void AbrirPrincipal(LoginResponseModel sesion)
        {
            if (_app == null || !HotelApiClient.EsTokenValidoParaHeader(sesion.Token)) return;
            _app.IniciarSesion(sesion);
            txtPassword.Clear();
            txtRegPass.Clear();
            EstablecerEstadoApi("Sesión iniciada.", UiTheme.TextoSuave);

            Hide();
            try
            {
                using var frmPrincipal = new FrmPrincipal(_app);
                frmPrincipal.ShowDialog();
            }
            finally
            {
                _app.CerrarSesion();
                if (!IsDisposed)
                {
                    RestablecerEstadoTrasCierreSesion();
                    Show();
                    Activate();
                    txtUsuario.Focus();
                    txtUsuario.SelectAll();
                    _ = VerificarEstadoApiAsync();
                }
            }
        }
    }
}
