using Hotel.WindowsForms.Controllers;
using Hotel.WindowsForms.Models;

namespace Hotel.WindowsForms.Views
{
    public partial class FrmLogin : Form
    {
        private readonly HotelAppContext? _app;
        private readonly AuthMvcController? _authCtrl;

        public FrmLogin()
        {
            InitializeComponent();
            cboRegTipoDoc.SelectedIndex = 0;
        }

        public FrmLogin(HotelAppContext app) : this()
        {
            _app = app;
            _authCtrl = new AuthMvcController(app.Api);
            txtApiUrl.Text = app.Api.BaseUrl;
        }

        private void btnDemoAdmin_Click(object? sender, EventArgs e)
        {
            tabAuth.SelectedIndex = 0;
            txtUsuario.Text = "admin";
            txtPassword.Text = "admin123";
        }

        private void btnDemoRecep_Click(object? sender, EventArgs e)
        {
            tabAuth.SelectedIndex = 0;
            txtUsuario.Text = "recepcion";
            txtPassword.Text = "recep123";
        }

        private void btnDemoCliente_Click(object? sender, EventArgs e)
        {
            tabAuth.SelectedIndex = 0;
            txtUsuario.Text = "cliente";
            txtPassword.Text = "cliente123";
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
            lblEstadoApi.Text = "Validando credenciales en el servidor...";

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

            MessageBox.Show("Cuenta creada correctamente. Bienvenido al hotel.", "Registro Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            AbrirPrincipal(res.Data);
        }

        private void AbrirPrincipal(LoginResponseModel sesion)
        {
            if (_app == null) return;
            _app.IniciarSesion(sesion);
            txtPassword.Clear();
            lblEstadoApi.Text = "Sesion iniciada.";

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
