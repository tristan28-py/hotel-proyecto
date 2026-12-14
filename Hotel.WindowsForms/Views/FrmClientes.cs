using Hotel.WindowsForms.Controllers;
using Hotel.WindowsForms.Helpers;
using Hotel.WindowsForms.Models;

namespace Hotel.WindowsForms.Views
{
    public partial class FrmClientes : Form
    {
        private const string ResumenHistorialDefault = "Historial de estadías del huésped";

        private readonly ClientesMvcController? _ctrl;
        private readonly Font _fontAnclaClientes = new("Georgia", 13.75f, FontStyle.Regular);
        private readonly Label _lblAnclaClientes;
        private int _idSeleccionado;

        public FrmClientes()
        {
            InitializeComponent();
            cboTipoDoc.SelectedIndex = 0;
            dtpFechaNacimiento.Value = DateTime.Today.AddYears(-25);
            dtpFechaNacimiento.Checked = false;

            UiTheme.ConfigurarColumnas(dgvClientes,
                ("TipoDocumento", "Tipo", 10, 65, null),
                ("NumeroDocumento", "Documento", 15, 95, null),
                ("Nombres", "Nombres", 17, 100, null),
                ("Apellidos", "Apellidos", 17, 100, null),
                ("Email", "Correo", 20, 130, null),
                ("Telefono", "Teléfono", 13, 90, null),
                ("EsClienteFrecuente", "VIP", 8, 48, null));

            UiTheme.ConfigurarColumnas(dgvHistorial,
                ("Codigo", "Código", 20, 105, null),
                ("HabitacionNumero", "Hab.", 12, 60, null),
                ("FechaInicio", "Entrada", 18, 90, "dd/MM/yyyy"),
                ("FechaFin", "Salida", 18, 90, "dd/MM/yyyy"),
                ("Estado", "Estado", 16, 90, null),
                ("CostoTotal", "Total", 16, 102, "C2"));

            UiTheme.AplicarEstiloFormulario(this);
            UiTheme.ConfigurarBarraFiltros(flpBusqueda);

            // Único encabezado Georgia ancla de la vista; título interno del formulario en Segoe UI Bold
            _lblAnclaClientes = new Label
            {
                Name = "lblAnclaClientes",
                Text = "Clientes e historial de estadías",
                Font = _fontAnclaClientes,
                ForeColor = UiTheme.AccionPrimaria,
                BackColor = UiTheme.SuperficieBase,
                Dock = DockStyle.Top,
                Height = LogicalToDeviceUnits(32),
                Padding = new Padding(LogicalToDeviceUnits(10), LogicalToDeviceUnits(4), 0, LogicalToDeviceUnits(2)),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };
            Controls.Add(_lblAnclaClientes);
            Controls.SetChildIndex(splitPrincipal, 0);
            Controls.SetChildIndex(flpBusqueda, 1);
            Controls.SetChildIndex(_lblAnclaClientes, 2);

            lblTituloForm.Font = UiTheme.FuenteSeccion;
            lblTituloForm.ForeColor = UiTheme.TextoPrimario;
            lblResumenHist.Text = ResumenHistorialDefault;

            // Jerarquía estricta: Guardar es el único CTA primario; búsqueda y limpieza son secundarios/terciarios
            UiTheme.EstilizarBotonSecundario(btnBuscar);
            UiTheme.EstilizarBotonTerciario(btnLimpiarBusqueda);
            UiTheme.EstilizarBotonTerciario(btnNuevo);
            UiTheme.EstilizarBotonPrimario(btnGuardar, IconKind.CheckCircle);

            Disposed += (_, _) => _fontAnclaClientes.Dispose();

            Resize += (_, _) => AjustarSplits();
            splitPrincipal.SizeChanged += (_, _) => AjustarSplits();
            splitIzquierdo.SizeChanged += (_, _) => AjustarSplitIzquierdo();
            AjustarSplits();
        }

        public FrmClientes(HotelAppContext app) : this()
        {
            _ctrl = new ClientesMvcController(app.Api);
        }

        private void AjustarSplits()
        {
            if (IsDisposed || splitPrincipal.IsDisposed)
                return;

            int minPanel1 = LogicalToDeviceUnits(300);
            int minPanel2 = LogicalToDeviceUnits(320);
            int anchoFormulario = LogicalToDeviceUnits(392);
            int distanciaPrincipal = Math.Max(LogicalToDeviceUnits(340), splitPrincipal.Width - anchoFormulario);
            UiTheme.AjustarSplitSeguro(splitPrincipal, distanciaPrincipal, minPanel1, minPanel2);
            AjustarSplitIzquierdo();
        }

        private void AjustarSplitIzquierdo()
        {
            if (IsDisposed || splitIzquierdo.IsDisposed)
                return;

            int minTop = LogicalToDeviceUnits(140);
            int minBottom = LogicalToDeviceUnits(130);
            int distanciaIzquierda = Math.Max(minTop, (int)(splitIzquierdo.Height * 0.56));
            UiTheme.AjustarSplitSeguro(splitIzquierdo, distanciaIzquierda, minTop, minBottom);
        }

        private async void FrmClientes_Load(object? sender, EventArgs e)
        {
            try
            {
                await BuscarAsync();
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"No se pudieron cargar los clientes: {ex.Message}");
            }
        }

        private async void btnBuscar_Click(object? sender, EventArgs e)
        {
            try
            {
                await BuscarAsync();
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al buscar clientes: {ex.Message}");
            }
        }

        private async void btnLimpiarBusqueda_Click(object? sender, EventArgs e)
        {
            try
            {
                txtBuscar.Clear();
                await BuscarAsync();
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al cargar clientes: {ex.Message}");
            }
        }

        private async void txtBuscar_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;

            e.SuppressKeyPress = true;
            try
            {
                await BuscarAsync();
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al buscar clientes: {ex.Message}");
            }
        }

        private async void dgvClientes_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0 && dgvClientes.Rows[e.RowIndex].DataBoundItem is ClienteModel c)
                {
                    CargarFormulario(c);
                    await CargarHistorialAsync(c.Id);
                }
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al cargar el historial del cliente: {ex.Message}");
            }
        }

        private void btnNuevo_Click(object? sender, EventArgs e)
        {
            Limpiar();
        }

        private async void btnGuardar_Click(object? sender, EventArgs e)
        {
            try
            {
                await GuardarAsync();
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al guardar el cliente: {ex.Message}");
            }
        }

        private async Task BuscarAsync()
        {
            if (_ctrl == null) return;
            var res = await _ctrl.ListarAsync(txtBuscar.Text.Trim());
            if (IsDisposed) return;

            if (res.Success && res.Data != null)
            {
                dgvClientes.DataSource = res.Data;
            }
            else
            {
                MostrarErrorSiActivo(ObtenerMensajeError(res.Error, "No se pudo consultar el listado de clientes."));
            }
        }

        private async Task CargarHistorialAsync(int clienteId)
        {
            if (_ctrl == null) return;
            dgvHistorial.DataSource = null;
            lblResumenHist.Text = "Cargando historial de estadías...";

            var res = await _ctrl.ObtenerHistorialAsync(clienteId);
            if (IsDisposed || _idSeleccionado != clienteId) return;

            if (res.Success && res.Data != null)
            {
                lblResumenHist.Text = $"Estadías completadas: {res.Data.TotalEstadias} | Total facturado: {res.Data.TotalFacturadoAcumulado:C2}";
                dgvHistorial.DataSource = res.Data.Reservaciones;
            }
            else
            {
                dgvHistorial.DataSource = null;
                lblResumenHist.Text = ResumenHistorialDefault;
                MostrarErrorSiActivo(ObtenerMensajeError(res.Error, "No se pudo cargar el historial del cliente."));
            }
        }

        private void CargarFormulario(ClienteModel c)
        {
            _idSeleccionado = c.Id;
            string tipoNorm = (c.TipoDocumento ?? string.Empty).Replace("é", "e", StringComparison.OrdinalIgnoreCase);
            int idxTipo = -1;
            for (int i = 0; i < cboTipoDoc.Items.Count; i++)
            {
                if (string.Equals(cboTipoDoc.Items[i]?.ToString(), tipoNorm, StringComparison.OrdinalIgnoreCase))
                {
                    idxTipo = i;
                    break;
                }
            }
            cboTipoDoc.SelectedIndex = idxTipo >= 0 ? idxTipo : 0;

            txtDoc.Text = c.NumeroDocumento;
            txtNombres.Text = c.Nombres;
            txtApellidos.Text = c.Apellidos;
            txtNacionalidad.Text = c.Nacionalidad;
            txtEmail.Text = c.Email;
            txtTelefono.Text = c.Telefono;
            txtTelEmergencia.Text = c.TelefonoEmergencia ?? string.Empty;
            txtDireccion.Text = c.Direccion ?? string.Empty;
            if (c.FechaNacimiento.HasValue)
            {
                DateTime fecha = c.FechaNacimiento.Value.ToDateTime(TimeOnly.MinValue);
                if (fecha < dtpFechaNacimiento.MinDate) fecha = dtpFechaNacimiento.MinDate;
                if (fecha > dtpFechaNacimiento.MaxDate) fecha = dtpFechaNacimiento.MaxDate;
                dtpFechaNacimiento.Value = fecha;
                dtpFechaNacimiento.Checked = true;
            }
            else
            {
                dtpFechaNacimiento.Value = DateTime.Today.AddYears(-25);
                dtpFechaNacimiento.Checked = false;
            }
            txtPreferencias.Text = c.Preferencias ?? string.Empty;
            chkFrecuente.Checked = c.EsClienteFrecuente;
        }

        private void Limpiar()
        {
            _idSeleccionado = 0;
            cboTipoDoc.SelectedIndex = 0;
            txtDoc.Clear();
            txtNombres.Clear();
            txtApellidos.Clear();
            txtNacionalidad.Text = "Costarricense";
            txtEmail.Clear();
            txtTelefono.Clear();
            txtTelEmergencia.Clear();
            txtDireccion.Clear();
            dtpFechaNacimiento.Value = DateTime.Today.AddYears(-25);
            dtpFechaNacimiento.Checked = false;
            txtPreferencias.Clear();
            chkFrecuente.Checked = false;
            dgvHistorial.DataSource = null;
            lblResumenHist.Text = ResumenHistorialDefault;
        }

        private async Task GuardarAsync()
        {
            if (_ctrl == null) return;
            var dto = new ClienteModel
            {
                Id = _idSeleccionado,
                TipoDocumento = cboTipoDoc.SelectedItem?.ToString() ?? "Cedula",
                NumeroDocumento = txtDoc.Text.Trim(),
                Nombres = txtNombres.Text.Trim(),
                Apellidos = txtApellidos.Text.Trim(),
                Nacionalidad = txtNacionalidad.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Telefono = txtTelefono.Text.Trim(),
                TelefonoEmergencia = txtTelEmergencia.Text.Trim(),
                Direccion = txtDireccion.Text.Trim(),
                FechaNacimiento = dtpFechaNacimiento.Checked ? DateOnly.FromDateTime(dtpFechaNacimiento.Value) : null,
                Preferencias = txtPreferencias.Text.Trim(),
                EsClienteFrecuente = chkFrecuente.Checked
            };

            var res = _idSeleccionado == 0 ? await _ctrl.CrearAsync(dto) : await _ctrl.ActualizarAsync(dto);
            if (IsDisposed) return;

            if (!res.Success)
            {
                MessageBox.Show(ObtenerMensajeError(res.Error, "No se pudo guardar el cliente."),
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Cliente guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Limpiar();
            await BuscarAsync();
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
