using System.Drawing.Drawing2D;
using Hotel.WindowsForms.Controllers;
using Hotel.WindowsForms.Helpers;
using Hotel.WindowsForms.Models;

namespace Hotel.WindowsForms.Views
{
    public partial class FrmLogin : Form
    {
        private readonly HotelAppContext? _app;
        private readonly AuthMvcController? _authCtrl;
        private readonly Image? _fotoHero;
        private bool _ajustandoLayout;
        private int _marcaSeparatorY = 538;
        private int _apiCheckVersion;

        public FrmLogin()
        {
            InitializeComponent();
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
            tabAuth.ItemSize = new Size(210, 38);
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
            pnlMarca.Resize += (_, _) => AjustarLayoutMarca();
            tabAuth.Resize += (_, _) => AjustarPestanasYContenedores();
            tabAuth.SelectedIndexChanged += (_, _) =>
            {
                AcceptButton = tabAuth.SelectedIndex == 0 ? btnIngresar : btnRegistrar;
                CentrarContenedoresAuth();
            };
            tabLogin.Resize += (_, _) => CentrarPanelEnTab(tabLogin, pnlLoginContenedor);
            tabRegistro.Resize += (_, _) => CentrarPanelEnTab(tabRegistro, pnlRegistroContenedor);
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
                int anchoMarca = Math.Clamp((int)(ClientSize.Width * 0.43), 340, 560);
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

            int padX = Math.Clamp(w / 14, 24, 34);
            int contentW = Math.Max(220, w - padX * 2);

            const int btnH = 32;
            int bottomMargin = Math.Clamp(h / 24, 20, 32);
            int btnY = Math.Max(220, h - bottomMargin - btnH);
            int lblDemoH = Math.Max(15, lblAccesosDemo.GetPreferredSize(new Size(contentW, 0)).Height);
            int lblDemoY = Math.Max(195, btnY - lblDemoH - 8);
            int lineY = Math.Max(180, lblDemoY - 14);
            _marcaSeparatorY = lineY;

            // Distribución horizontal de botones demo sin recorte lateral
            int gap = w >= 420 ? 10 : 8;
            int anchoBotones = contentW - gap * 2;
            int baseW = anchoBotones / 3;
            int adminW = baseW + 8;
            int recepW = baseW - 2;
            int clienteW = Math.Max(70, anchoBotones - adminW - recepW);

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
                int descY = Math.Max(120, lineY - 18 - descH);
                int lineaY = Math.Max(104, descY - 14);

                int subH = lblSubtituloMarca.GetPreferredSize(new Size(contentW, 0)).Height;
                int subY = Math.Max(78, lineaY - 10 - subH);

                int titH = lblNombreHotel.GetPreferredSize(new Size(contentW, 0)).Height;
                int titY = Math.Max(24, subY - 6 - titH);

                lblNombreHotel.Location = new Point(padX - 2, titY);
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
                int anchoPestana = Math.Clamp((anchoTabArea - 12) / 2, 140, 220);
                if (tabAuth.ItemSize.Width != anchoPestana)
                {
                    tabAuth.ItemSize = new Size(anchoPestana, 38);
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

            int altoDeseado = Math.Max(430, lblEstadoApi.Bottom + 20);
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

            int cardW = Math.Clamp(availW - 24, 300, 460);
            if (contenedor.Width != cardW)
            {
                contenedor.Width = cardW;
            }

            if (ReferenceEquals(contenedor, pnlLoginContenedor))
            {
                int maxEstadoW = Math.Max(200, contenedor.Width - 32);
                if (lblEstadoApi.MaximumSize.Width != maxEstadoW)
                {
                    lblEstadoApi.MaximumSize = new Size(maxEstadoW, 0);
                }

                int altoDeseado = Math.Max(430, lblEstadoApi.Bottom + 20);
                if (contenedor.Height != altoDeseado)
                {
                    contenedor.Height = altoDeseado;
                }
            }

            int x = availW > contenedor.Width + 24
                ? (availW - contenedor.Width) / 2
                : 12 + tab.AutoScrollPosition.X;
            int y = availH > contenedor.Height + 24
                ? (availH - contenedor.Height) / 2
                : 12 + tab.AutoScrollPosition.Y;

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

            int padX = Math.Clamp(rect.Width / 14, 24, 34);
            int lineY = _marcaSeparatorY > 0
                ? Math.Clamp(_marcaSeparatorY, 180, Math.Max(180, rect.Height - 72))
                : Math.Max(180, rect.Height - 104);

            using var pen = new Pen(Color.FromArgb(65, 245, 242, 236), 1f);
            g.DrawLine(pen, padX, lineY, rect.Width - padX, lineY);
        }

        private void EstablecerEstadoApi(string mensaje, Color color)
        {
            lblEstadoApi.ForeColor = color;
            lblEstadoApi.Text = mensaje;
            AjustarAlturaContenedorLogin();
        }

        private async Task VerificarEstadoApiAsync()
        {
            if (_app == null || IsDisposed)
                return;

            int version = ++_apiCheckVersion;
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

        private void RestablecerEstadoTrasCierreSesion()
        {
            _apiCheckVersion++;
            txtPassword.Clear();
            txtRegPass.Clear();
            if (_app != null)
            {
                txtApiUrl.Text = _app.Api.BaseUrl;
            }
            tabAuth.SelectedIndex = 0;
            AcceptButton = btnIngresar;
            btnIngresar.Enabled = true;
            btnRegistrar.Enabled = true;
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
            if (_app == null || _authCtrl == null) return;
            if (!IntentarActualizarUrlApi()) return;

            _apiCheckVersion++;
            btnIngresar.Enabled = false;
            EstablecerEstadoApi("Verificando acceso...", UiTheme.TextoSuave);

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

                if (string.IsNullOrWhiteSpace(res.Data.Token))
                {
                    const string errorToken = "El servidor respondió sin un token de autenticación válido. Intente nuevamente.";
                    EstablecerEstadoApi(errorToken, UiTheme.PeligroTexto);
                    MessageBox.Show(errorToken, "Sesión inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                AbrirPrincipal(res.Data);
            }
            finally
            {
                if (!IsDisposed)
                    btnIngresar.Enabled = true;
            }
        }

        private async void btnRegistrar_Click(object? sender, EventArgs e)
        {
            if (_app == null || _authCtrl == null) return;
            if (!IntentarActualizarUrlApi()) return;

            _apiCheckVersion++;
            btnRegistrar.Enabled = false;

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

                if (string.IsNullOrWhiteSpace(res.Data.Token))
                {
                    const string errorToken = "La cuenta se registró sin un token de sesión válido. Inicie sesión desde la pestaña de acceso.";
                    EstablecerEstadoApi(errorToken, UiTheme.PeligroTexto);
                    MessageBox.Show(errorToken, "Sesión inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Cuenta creada correctamente. Bienvenido a Hotel Costa Dorada.", "Registro exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AbrirPrincipal(res.Data);
            }
            finally
            {
                if (!IsDisposed)
                    btnRegistrar.Enabled = true;
            }
        }

        private void AbrirPrincipal(LoginResponseModel sesion)
        {
            if (_app == null || string.IsNullOrWhiteSpace(sesion.Token)) return;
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
