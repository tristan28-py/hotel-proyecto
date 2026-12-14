using Hotel.WindowsForms.Controllers;
using Hotel.WindowsForms.Helpers;
using Hotel.WindowsForms.Models;

namespace Hotel.WindowsForms.Views
{
    public partial class FrmTipoHabitacion : Form
    {
        private readonly HabitacionesMvcController? _ctrl;
        private int _idSeleccionado;

        public FrmTipoHabitacion()
        {
            InitializeComponent();
            UiTheme.ConfigurarColumnas(dgvTipos,
                ("Nombre", "Tipo de habitación", 26, 130, null),
                ("CapacidadAdultos", "Adultos", 12, 65, null),
                ("CapacidadNinos", "Niños", 12, 60, null),
                ("PrecioBasePorNoche", "Tarifa base", 18, 95, "C2"),
                ("Descripcion", "Descripción", 32, 160, null));

            UiTheme.AplicarEstiloFormulario(this);
            lblTitulo.ForeColor = UiTheme.AccionPrimaria;
            lblSubtitulo.Font = UiTheme.FuenteSeccion;
            lblSubtitulo.ForeColor = UiTheme.TextoPrimario;
            UiTheme.EstilizarBotonTerciario(btnNuevo);
            UiTheme.EstilizarBotonPrimario(btnGuardar, IconKind.CheckCircle);
            UiTheme.EstilizarBotonPeligro(btnEliminar);

            Resize += (_, _) => AjustarSplitPrincipal();
            splitPrincipal.SizeChanged += (_, _) => AjustarSplitPrincipal();
            AjustarSplitPrincipal();
        }

        public FrmTipoHabitacion(HotelAppContext app) : this()
        {
            _ctrl = new HabitacionesMvcController(app.Api);
        }

        private void AjustarSplitPrincipal()
        {
            if (IsDisposed || splitPrincipal.IsDisposed)
                return;

            int minPanel1 = LogicalToDeviceUnits(280);
            int minPanel2 = LogicalToDeviceUnits(320);
            int anchoFormulario = LogicalToDeviceUnits(384);
            int distanciaDeseada = Math.Max(LogicalToDeviceUnits(320), splitPrincipal.Width - anchoFormulario);
            UiTheme.AjustarSplitSeguro(splitPrincipal, distanciaDeseada, minPanel1, minPanel2);
        }

        private async void FrmTipoHabitacion_Load(object? sender, EventArgs e)
        {
            try
            {
                await CargarTiposAsync();
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"No se pudieron cargar los tipos de habitación: {ex.Message}");
            }
        }

        private async Task CargarTiposAsync()
        {
            if (_ctrl == null) return;
            var res = await _ctrl.ListarTiposAsync();
            if (IsDisposed) return;

            if (res.Success && res.Data != null)
            {
                dgvTipos.DataSource = res.Data;
            }
            else
            {
                MostrarErrorSiActivo(ObtenerMensajeError(res.Error, "No se pudieron cargar los tipos de habitación."));
            }
        }

        private void dgvTipos_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvTipos.Rows[e.RowIndex].DataBoundItem is TipoHabitacionModel t)
            {
                _idSeleccionado = t.Id;
                txtNombre.Text = t.Nombre;
                txtDescripcion.Text = t.Descripcion ?? string.Empty;
                numAdultos.Value = Math.Clamp((decimal)t.CapacidadAdultos, numAdultos.Minimum, numAdultos.Maximum);
                numNinos.Value = Math.Clamp((decimal)t.CapacidadNinos, numNinos.Minimum, numNinos.Maximum);
                numPrecio.Value = Math.Clamp(t.PrecioBasePorNoche, numPrecio.Minimum, numPrecio.Maximum);
            }
        }

        private void btnNuevo_Click(object? sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private async void btnGuardar_Click(object? sender, EventArgs e)
        {
            try
            {
                await GuardarAsync();
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al guardar el tipo de habitación: {ex.Message}");
            }
        }

        private async Task GuardarAsync()
        {
            if (_ctrl == null) return;

            var dto = new TipoHabitacionModel
            {
                Id = _idSeleccionado,
                Nombre = txtNombre.Text.Trim(),
                Descripcion = txtDescripcion.Text.Trim(),
                CapacidadAdultos = (int)numAdultos.Value,
                CapacidadNinos = (int)numNinos.Value,
                PrecioBasePorNoche = numPrecio.Value
            };

            var res = _idSeleccionado == 0
                ? await _ctrl.CrearTipoAsync(dto)
                : await _ctrl.ActualizarTipoAsync(dto);

            if (IsDisposed) return;

            if (!res.Success)
            {
                MessageBox.Show(ObtenerMensajeError(res.Error, "No se pudo guardar el tipo de habitación."),
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Tipo de habitación guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LimpiarCampos();
            await CargarTiposAsync();
        }

        private async void btnEliminar_Click(object? sender, EventArgs e)
        {
            try
            {
                await EliminarAsync();
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al eliminar el tipo de habitación: {ex.Message}");
            }
        }

        private async Task EliminarAsync()
        {
            if (_ctrl == null) return;
            if (_idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione primero un tipo de habitación para eliminar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("¿Desea eliminar este tipo de habitación?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            var res = await _ctrl.EliminarTipoAsync(_idSeleccionado);
            if (IsDisposed) return;

            if (!res.Success)
            {
                MessageBox.Show(ObtenerMensajeError(res.Error, "No se pudo eliminar el tipo de habitación."),
                    "No se pudo eliminar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LimpiarCampos();
            await CargarTiposAsync();
        }

        private void LimpiarCampos()
        {
            _idSeleccionado = 0;
            txtNombre.Clear();
            txtDescripcion.Clear();
            numAdultos.Value = Math.Clamp(2m, numAdultos.Minimum, numAdultos.Maximum);
            numNinos.Value = Math.Clamp(0m, numNinos.Minimum, numNinos.Maximum);
            numPrecio.Value = Math.Clamp(100m, numPrecio.Minimum, numPrecio.Maximum);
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
