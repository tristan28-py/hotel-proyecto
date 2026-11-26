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

        public FrmLogin()
        {
            InitializeComponent();
            cboRegTipoDoc.SelectedIndex = 0;
            _fotoHero = ImagenPlatilloHelper.ObtenerFotoHero();

            UiTheme.HabilitarDoubleBuffer(this);
            UiTheme.HabilitarDoubleBuffer(pnlMarca);
            pnlMarca.Tag = "NoAutoTheme";
            pnlMarca.Paint += PnlMarca_Paint;

            // Tabs limpios y modernos en el panel derecho (sin pestañas grises clásicas)
            UiTheme.EstilizarTabControl(tabAuth);
            tabAuth.ItemSize = new Size(220, 38);
            tabLogin.BackColor = Color.White;
            tabRegistro.BackColor = Color.White;

            UiTheme.EstilizarBotonPrimario(btnIngresar, IconKind.Key);
            UiTheme.EstilizarBotonPrimario(btnRegistrar, IconKind.CheckCircle);

            ConfigurarInputsModernos(tabLogin);
            ConfigurarInputsModernos(tabRegistro);

            EstilizarBotonSobreFoto(btnDemoAdmin, destacado: true);
            EstilizarBotonSobreFoto(btnDemoRecep, destacado: false);
            EstilizarBotonSobreFoto(btnDemoCliente, destacado: false);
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
                var rect = new RectangleF(0.5f, 0.5f, btn.Width - 2f, btn.Height - 2f);
                using var path = UiTheme.CrearRutaRedondeada(rect, 6f);
                using var bg = new SolidBrush(hovered ? Color.FromArgb(46, 72, 62) : Color.FromArgb(30, 48, 41));
                g.FillPath(bg, path);
                using var pen = new Pen(destacado ? Color.FromArgb(208, 174, 128) : Color.FromArgb(120, 145, 136), 1f);
                g.DrawPath(pen, path);

                TextRenderer.DrawText(g, btn.Text, btn.Font, btn.ClientRectangle, Color.FromArgb(247, 244, 238),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
        }

        private void PnlMarca_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = pnlMarca.ClientRectangle;

            if (_fotoHero != null)
            {
                UiTheme.DibujarImagenCover(g, _fotoHero, rect);

                var scrimRect = new Rectangle(0, rect.Height / 3, rect.Width, rect.Height - rect.Height / 3);
                using var scrim = new LinearGradientBrush(
                    scrimRect,
                    Color.FromArgb(0, 18, 28, 24),
                    Color.FromArgb(236, 18, 28, 24),
                    90f);
                scrim.WrapMode = WrapMode.TileFlipXY;
                g.FillRectangle(scrim, scrimRect);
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

            using var pen = new Pen(Color.FromArgb(65, 245, 242, 236), 1f);
            g.DrawLine(pen, 34, 538, rect.Width - 34, 538);
        }

        private void btnDemoAdmin_Click(object? sender, EventArgs e)
        {
            tabAuth.SelectedIndex = 0;
            txtUsuario.Text = "admin";
            txtPassword.Text = "admin123";
            lblEstadoApi.Text = "Credenciales de Administrador cargadas.";
        }

        private void btnDemoRecep_Click(object? sender, EventArgs e)
        {
            tabAuth.SelectedIndex = 0;
            txtUsuario.Text = "recepcion";
            txtPassword.Text = "recep123";
            lblEstadoApi.Text = "Credenciales de Recepción cargadas.";
        }

        private void btnDemoCliente_Click(object? sender, EventArgs e)
        {
            tabAuth.SelectedIndex = 0;
            txtUsuario.Text = "cliente";
            txtPassword.Text = "cliente123";
            lblEstadoApi.Text = "Credenciales de Huésped cargadas.";
        }

        private bool IntentarActualizarUrlApi()
        {
            if (_app == null) return false;
            if (_app.Api.ActualizarBaseUrl(txtApiUrl.Text.Trim()))
                return true;

            lblEstadoApi.Text = "URL de API inválida.";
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

            btnIngresar.Enabled = false;
            lblEstadoApi.Text = "Verificando acceso...";

            var res = await _authCtrl.LoginAsync(new LoginRequestModel
            {
                Username = txtUsuario.Text.Trim(),
                Password = txtPassword.Text
            });

            btnIngresar.Enabled = true;

            if (!res.Success || res.Data == null)
            {
                string error = string.IsNullOrWhiteSpace(res.Error)
                    ? "No se pudo validar el acceso con el servidor."
                    : res.Error;
                lblEstadoApi.Text = error;
                MessageBox.Show(error, "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AbrirPrincipal(res.Data);
        }

        private async void btnRegistrar_Click(object? sender, EventArgs e)
        {
            if (_app == null || _authCtrl == null) return;
            if (!IntentarActualizarUrlApi()) return;

            btnRegistrar.Enabled = false;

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

            btnRegistrar.Enabled = true;

            if (!res.Success || res.Data == null)
            {
                string error = string.IsNullOrWhiteSpace(res.Error)
                    ? "No se pudo completar el registro en el servidor."
                    : res.Error;
                MessageBox.Show(error, "No se pudo completar el registro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Cuenta creada correctamente. Bienvenido a Hotel Costa Dorada.", "Registro exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            AbrirPrincipal(res.Data);
        }

        private void AbrirPrincipal(LoginResponseModel sesion)
        {
            if (_app == null) return;
            _app.IniciarSesion(sesion);
            txtPassword.Clear();
            lblEstadoApi.Text = "Sesión iniciada.";

            Hide();
            try
            {
                using var frmPrincipal = new FrmPrincipal(_app);
                frmPrincipal.ShowDialog();
            }
            finally
            {
                _app.CerrarSesion();
                Show();
            }
        }
    }
}
