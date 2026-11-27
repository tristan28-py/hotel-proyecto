using System.Drawing.Drawing2D;
using Hotel.WindowsForms.Controllers;
using Hotel.WindowsForms.Helpers;
using Hotel.WindowsForms.Models;
using Hotel.WindowsForms.Services;

namespace Hotel.WindowsForms.Views
{
    public partial class FrmLogin : Form
    {
        private readonly HotelAppContext? _app;
        private readonly AuthMvcController? _authCtrl;
        private readonly Image? _fotoHero;
        private readonly int _baseAnchoLogin;
        private readonly int _baseAltoLogin;
        private readonly int _baseAnchoRegistro;
        private readonly int _baseAltoRegistro;
        private readonly int _baseBtnDemoAlto;
        private bool _ajustandoLayout;
        private bool _autenticando;
        private int _marcaSeparatorY;
        private int _apiCheckVersion;

        public FrmLogin()
        {
            InitializeComponent();
            _baseAnchoLogin = pnlLoginContenedor.Width;
            _baseAltoLogin = pnlLoginContenedor.Height;
            _baseAnchoRegistro = pnlRegistroContenedor.Width;
            _baseAltoRegistro = pnlRegistroContenedor.Height;
            _baseBtnDemoAlto = btnDemoAdmin.Height;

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

            EstilizarBotonSobreFoto(btnDemoAdmin, destacado: true);
            EstilizarBotonSobreFoto(btnDemoRecep, destacado: false);
            EstilizarBotonSobreFoto(btnDemoCliente, destacado: false);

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

            int btnH = Math.Max(_baseBtnDemoAlto, LogicalToDeviceUnits(32));
            int bottomMargin = Math.Clamp(h / 24, LogicalToDeviceUnits(20), LogicalToDeviceUnits(32));
            int btnY = Math.Max(LogicalToDeviceUnits(220), h - bottomMargin - btnH);
            int lblDemoH = Math.Max(LogicalToDeviceUnits(15), lblAccesosDemo.GetPreferredSize(new Size(contentW, 0)).Height);
            int lblDemoY = Math.Max(LogicalToDeviceUnits(195), btnY - lblDemoH - LogicalToDeviceUnits(8));
            int lineY = Math.Max(LogicalToDeviceUnits(180), lblDemoY - LogicalToDeviceUnits(14));
            _marcaSeparatorY = lineY;

            // Distribución horizontal de botones demo sin recorte lateral
            int gap = w >= LogicalToDeviceUnits(420) ? LogicalToDeviceUnits(10) : LogicalToDeviceUnits(8);
            int anchoBotones = contentW - gap * 2;
            int baseW = anchoBotones / 3;
            int adminW = baseW + LogicalToDeviceUnits(8);
            int recepW = baseW - LogicalToDeviceUnits(2);
            int clienteW = Math.Max(LogicalToDeviceUnits(70), anchoBotones - adminW - recepW);

            pnlMarca.SuspendLayout();
            try
            {
                lblAccesosDemo.MaximumSize = new Size(contentW, 0);
                lblAccesosDemo.Location = new Point(padX, lblDemoY);

                btnDemoAdmin.SetBounds(padX, btnY, adminW, btnH);
                btnDemoRecep.SetBounds(btnDemoAdmin.Right + gap, btnY, recepW, btnH);
                btnDemoCliente.SetBounds(btnDemoRecep.Right + gap, btnY, clienteW, btnH);

                lblDescripcionMarca.MaximumSize = new Size(contentW, 0);
                lblSubtituloMarca.MaximumSize = new Size(contentW, 0);
                lblNombreHotel.MaximumSize = new Size(contentW, 0);

                int descH = lblDescripcionMarca.GetPreferredSize(new Size(contentW, 0)).Height;
                int descY = Math.Max(LogicalToDeviceUnits(120), lineY - LogicalToDeviceUnits(18) - descH);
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

        private void AjustarAlturaContenedorLogin()
        {
            if (IsDisposed || pnlLoginContenedor.IsDisposed)
                return;

            int altoBase = Math.Max(_baseAltoLogin, LogicalToDeviceUnits(430));
            int altoDeseado = Math.Max(altoBase, lblEstadoApi.Bottom + LogicalToDeviceUnits(20));
            if (pnlLoginContenedor.Height != altoDeseado)
            {
                pnlLoginContenedor.Height = altoDeseado;
                CentrarPanelEnTab(tabLogin, pnlLoginContenedor);
            }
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

                int altoBase = Math.Max(_baseAltoLogin, LogicalToDeviceUnits(430));
                int altoDeseado = Math.Max(altoBase, lblEstadoApi.Bottom + LogicalToDeviceUnits(20));
                if (contenedor.Height != altoDeseado)
                {
                    contenedor.Height = altoDeseado;
                }
            }
            else if (contenedor.Height < _baseAltoRegistro)
            {
                contenedor.Height = _baseAltoRegistro;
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

        private static void EstilizarBotonSobreFoto(Button btn, bool destacado)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
            UiTheme.HabilitarDoubleBuffer(btn);

            bool hovered = false;
            btn.MouseEnter += (_, _) => { hovered = true; btn.Invalidate(); };
            btn.MouseLeave += (_, _) => { hovered = false; btn.Invalidate(); };
            btn.Paint += (_, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                g.Clear(Color.FromArgb(20, 31, 27));
                var rect = new RectangleF(0.5f, 0.5f, Math.Max(1f, btn.Width - 2f), Math.Max(1f, btn.Height - 2f));
                using var path = UiTheme.CrearRutaRedondeada(rect, 6f);
                using var bg = new SolidBrush(hovered ? Color.FromArgb(46, 72, 62) : Color.FromArgb(30, 48, 41));
                g.FillPath(bg, path);
                using var pen = new Pen(destacado ? Color.FromArgb(208, 174, 128) : Color.FromArgb(120, 145, 136), 1f);
                g.DrawPath(pen, path);

                TextRenderer.DrawText(g, btn.Text, btn.Font, btn.ClientRectangle, Color.FromArgb(247, 244, 238),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            };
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

            int padX = Math.Clamp(rect.Width / 14, LogicalToDeviceUnits(24), LogicalToDeviceUnits(34));
            int minLineY = LogicalToDeviceUnits(180);
            int lineY = _marcaSeparatorY > 0
                ? Math.Clamp(_marcaSeparatorY, minLineY, Math.Max(minLineY, rect.Height - LogicalToDeviceUnits(72)))
                : Math.Max(minLineY, rect.Height - LogicalToDeviceUnits(104));

            using var pen = new Pen(Color.FromArgb(65, 245, 242, 236), 1f);
            g.DrawLine(pen, padX, lineY, rect.Width - padX, lineY);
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
                    EstablecerEstadoApi(
                        $"Servidor disponible ({_app.Api.BaseUrl}). Ingrese sus credenciales.",
                        UiTheme.ColoresEstado("Disponible").Texto);
                }
                else
                {
                    EstablecerEstadoApi(
                        $"No se detectó respuesta en {_app.Api.BaseUrl}. Verifique la dirección del servidor.",
                        UiTheme.TextoSuave);
                }
            }
            catch
            {
                if (!IsDisposed && version == _apiCheckVersion)
                {
                    EstablecerEstadoApi(
                        $"No se pudo verificar el servidor en {_app.Api.BaseUrl}.",
                        UiTheme.TextoSuave);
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
            EstablecerEstadoApi("Sesión cerrada. Verificando disponibilidad del servidor...", UiTheme.TextoSuave);
        }

        private void btnDemoAdmin_Click(object? sender, EventArgs e)
        {
            _apiCheckVersion++;
            tabAuth.SelectedIndex = 0;
            txtUsuario.Text = "admin";
            txtPassword.Text = "admin123";
            EstablecerEstadoApi("Credenciales de Administrador cargadas.", UiTheme.TextoSuave);
        }

        private void btnDemoRecep_Click(object? sender, EventArgs e)
        {
            _apiCheckVersion++;
            tabAuth.SelectedIndex = 0;
            txtUsuario.Text = "recepcion";
            txtPassword.Text = "recep123";
            EstablecerEstadoApi("Credenciales de Recepción cargadas.", UiTheme.TextoSuave);
        }

        private void btnDemoCliente_Click(object? sender, EventArgs e)
        {
            _apiCheckVersion++;
            tabAuth.SelectedIndex = 0;
            txtUsuario.Text = "cliente";
            txtPassword.Text = "cliente123";
            EstablecerEstadoApi("Credenciales de Huésped cargadas.", UiTheme.TextoSuave);
        }

        private bool IntentarActualizarUrlApi()
        {
            if (_app == null) return false;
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
            if (_app == null || _authCtrl == null || _autenticando) return;
            if (!IntentarActualizarUrlApi()) return;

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
                    EstablecerEstadoApi(error, UiTheme.PeligroTexto);
                    MessageBox.Show(error, "No se pudo completar el registro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!HotelApiClient.EsTokenValidoParaHeader(res.Data.Token))
                {
                    const string errorToken = "La cuenta se registró sin un token de sesión válido. Inicie sesión desde la pestaña de acceso.";
                    EstablecerEstadoApi(errorToken, UiTheme.PeligroTexto);
                    MessageBox.Show(errorToken, "Sesión inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                    string error = $"Error inesperado al registrar la cuenta: {ex.Message}";
                    EstablecerEstadoApi(error, UiTheme.PeligroTexto);
                    MessageBox.Show(error, "Error de registro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
