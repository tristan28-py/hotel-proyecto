using Hotel.WindowsForms.Controllers;
using Hotel.WindowsForms.Helpers;
using Hotel.WindowsForms.Models;

namespace Hotel.WindowsForms.Views
{
    public partial class FrmUsuarios : Form
    {
        private readonly AuthMvcController? _ctrl;
        private readonly ClientesMvcController? _clientesCtrl;
        private int _usuarioSelId;

        public FrmUsuarios()
        {
            InitializeComponent();
            cboRol.SelectedIndex = 0;

            UiTheme.ConfigurarColumnas(dgvUsuarios,
                ("Username", "Usuario", 19, 95, null),
                ("NombreCompleto", "Nombre completo", 30, 145, null),
                ("Rol", "Rol", 17, 95, null),
                ("ClienteId", "ID Cliente", 12, 75, null),
                ("Activo", "Activo", 9, 58, null),
                ("FechaCreacion", "Creado", 13, 90, "dd/MM/yyyy"));

            UiTheme.AplicarEstiloFormulario(this);
            UiTheme.EstilizarBotonPrimario(btnCrear);
            UiTheme.EstilizarBotonSecundario(btnActivar);
            UiTheme.EstilizarBotonPeligro(btnDesactivar);

            ActualizarVisibilidadCliente();

            Resize += (_, _) => AjustarSplitPrincipal();
            splitPrincipal.SizeChanged += (_, _) => AjustarSplitPrincipal();
            AjustarSplitPrincipal();
        }

        public FrmUsuarios(HotelAppContext app) : this()
        {
            _ctrl = new AuthMvcController(app.Api);
            _clientesCtrl = new ClientesMvcController(app.Api);
        }

        private void AjustarSplitPrincipal()
        {
            if (IsDisposed || splitPrincipal.IsDisposed)
                return;

            int distanciaDeseada = Math.Max(320, splitPrincipal.Width - 384);
            UiTheme.AjustarSplitSeguro(splitPrincipal, distanciaDeseada, 280, 320);
        }

        private void ActualizarVisibilidadCliente()
        {
            bool esCliente = string.Equals(cboRol.SelectedItem?.ToString(), "Cliente", StringComparison.OrdinalIgnoreCase);
            lblCliente.Visible = esCliente;
            cboCliente.Visible = esCliente;

            int topCrear = esCliente ? 274 : 236;
            int topEstado = topCrear + 50;
            btnCrear.Top = topCrear;
            btnActivar.Top = topEstado;
            btnDesactivar.Top = topEstado;
        }

        private void cboRol_SelectedIndexChanged(object? sender, EventArgs e)
        {
            ActualizarVisibilidadCliente();
        }

        private void cboCliente_SelectionChangeCommitted(object? sender, EventArgs e)
        {
            if (cboCliente.Visible &&
                string.IsNullOrWhiteSpace(txtNombreCompleto.Text) &&
                cboCliente.SelectedItem is ClienteModel cli)
            {
                txtNombreCompleto.Text = cli.NombreCompleto;
            }
        }

        private async void FrmUsuarios_Load(object? sender, EventArgs e)
        {
            try
            {
                await CargarAsync();
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"No se pudieron cargar los usuarios: {ex.Message}");
            }
        }

        private void dgvUsuarios_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvUsuarios.Rows[e.RowIndex].DataBoundItem is UsuarioModel u)
                _usuarioSelId = u.Id;
        }

        private async void btnCrear_Click(object? sender, EventArgs e)
        {
            try
            {
                await CrearUsuarioAsync();
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al crear el usuario: {ex.Message}");
            }
        }

        private async Task CrearUsuarioAsync()
        {
            if (_ctrl == null) return;

            string rol = cboRol.SelectedItem?.ToString() ?? "Recepcionista";
            int? clienteId = null;

            if (string.Equals(rol, "Cliente", StringComparison.OrdinalIgnoreCase))
            {
                if (cboCliente.SelectedItem is not ClienteModel cliente || cliente.Id <= 0)
                {
                    MessageBox.Show(
                        "Seleccione un cliente disponible sin usuario activo vinculado para crear una cuenta con rol Cliente.",
                        "Validación",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                clienteId = cliente.Id;
            }

            var res = await _ctrl.CrearUsuarioAsync(new CrearUsuarioRequestModel
            {
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text,
                NombreCompleto = txtNombreCompleto.Text.Trim(),
                Rol = rol,
                ClienteId = clienteId
            });

            if (IsDisposed) return;

            if (!res.Success)
            {
                MessageBox.Show(ObtenerMensajeError(res.Error, "No se pudo crear el usuario."),
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Usuario creado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtUsername.Clear();
            txtPassword.Clear();
            txtNombreCompleto.Clear();
            await CargarAsync();
        }

        private async void btnActivar_Click(object? sender, EventArgs e)
        {
            try
            {
                await CambiarEstadoAsync(true);
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al activar el usuario: {ex.Message}");
            }
        }

        private async void btnDesactivar_Click(object? sender, EventArgs e)
        {
            try
            {
                await CambiarEstadoAsync(false);
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al desactivar el usuario: {ex.Message}");
            }
        }

        private async Task CambiarEstadoAsync(bool activo)
        {
            if (_ctrl == null) return;
            int usuarioId = _usuarioSelId > 0
                ? _usuarioSelId
                : (dgvUsuarios.CurrentRow?.DataBoundItem is UsuarioModel uActual ? uActual.Id : 0);
            if (usuarioId == 0)
            {
                MessageBox.Show("Seleccione primero un usuario de la tabla.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var res = await _ctrl.CambiarEstadoAsync(usuarioId, activo);
            if (IsDisposed) return;

            if (!res.Success)
            {
                MessageBox.Show(ObtenerMensajeError(res.Error, "No se pudo actualizar el estado del usuario."),
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await CargarAsync();
        }

        private async Task CargarAsync()
        {
            if (_ctrl == null) return;

            var usuariosRes = await _ctrl.ListarUsuariosAsync();
            if (IsDisposed) return;

            var usuarios = new List<UsuarioModel>();
            if (usuariosRes.Success && usuariosRes.Data != null)
            {
                usuarios = usuariosRes.Data;
                dgvUsuarios.DataSource = usuarios;
                if (!usuarios.Any(u => u.Id == _usuarioSelId))
                    _usuarioSelId = 0;
            }
            else
            {
                MostrarErrorSiActivo(ObtenerMensajeError(usuariosRes.Error, "No se pudo cargar el listado de usuarios."));
            }

            if (_clientesCtrl == null)
                return;

            var clientesRes = await _clientesCtrl.ListarAsync();
            if (IsDisposed) return;

            if (clientesRes.Success && clientesRes.Data != null)
            {
                var vinculadosActivos = usuarios
                    .Where(u => u.Activo && u.ClienteId.HasValue)
                    .Select(u => u.ClienteId!.Value)
                    .ToHashSet();

                var disponibles = clientesRes.Data
                    .Where(c => !vinculadosActivos.Contains(c.Id))
                    .OrderBy(c => c.Apellidos)
                    .ThenBy(c => c.Nombres)
                    .ToList();

                cboCliente.DataSource = null;
                cboCliente.DataSource = disponibles;
                if (disponibles.Count > 0)
                    cboCliente.SelectedIndex = 0;
            }
            else
            {
                cboCliente.DataSource = null;
                MostrarErrorSiActivo(ObtenerMensajeError(clientesRes.Error, "No se pudo cargar el catálogo de clientes para vincular."));
            }
        }

        private void MostrarErrorSiActivo(string mensaje)
        {
            if (!IsDisposed)
                MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static string ObtenerMensajeError(string? error, string respaldo) =>
            string.IsNullOrWhiteSpace(error) ? respaldo : error;
    }
}
