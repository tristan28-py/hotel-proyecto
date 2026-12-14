using Hotel.WindowsForms.Controllers;
using Hotel.WindowsForms.Helpers;
using Hotel.WindowsForms.Models;

namespace Hotel.WindowsForms.Views
{
    public partial class FrmPlatillos : Form
    {
        private readonly RestauranteMvcController? _ctrl;
        private readonly List<CategoriaPlatilloModel> _categoriasCache = new();
        private readonly Font _fontAnclaCatalogo = new("Georgia", 13.75f, FontStyle.Regular);
        private readonly Label _lblAnclaCatalogo;
        private int _platilloId;
        private int _categoriaId;
        private int _versionCarga;
        private bool _actualizandoPlatillos;
        private bool _actualizandoCategorias;
        private bool _operacionEnCurso;

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        internal Action<string, string, MessageBoxIcon>? NotificarUsuarioOverride { get; set; }

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        internal Func<string, string, DialogResult>? ConfirmarUsuarioOverride { get; set; }

        public FrmPlatillos()
        {
            InitializeComponent();

            UiTheme.ConfigurarColumnas(dgvPlatillos,
                ("Nombre", "Platillo", 28, 130, null),
                ("CategoriaNombre", "Categoría", 20, 100, null),
                ("Precio", "Precio", 16, 96, "C2"),
                ("TiempoPreparacionMinutos", "Prep. (min)", 14, 75, null),
                ("Disponible", "Disponible", 12, 72, null),
                ("Activo", "Activo", 12, 60, null));

            UiTheme.ConfigurarColumnas(dgvCategorias,
                ("Id", "#", 12, 48, null),
                ("Nombre", "Categoría", 30, 120, null),
                ("Descripcion", "Descripción", 44, 150, null),
                ("Activo", "Activo", 14, 65, null));

            UiTheme.AplicarEstiloFormulario(this);
            UiTheme.EstilizarTabControl(tabCatalogo, 180);

            // Único encabezado Georgia ancla de la vista; títulos internos de formulario en Segoe UI Bold
            _lblAnclaCatalogo = new Label
            {
                Name = "lblAnclaCatalogo",
                Text = "Catálogo gastronómico y tiempos de cocina",
                Font = _fontAnclaCatalogo,
                ForeColor = UiTheme.AccionPrimaria,
                BackColor = UiTheme.SuperficieBase,
                Dock = DockStyle.Top,
                Height = LogicalToDeviceUnits(34),
                Padding = new Padding(LogicalToDeviceUnits(14), LogicalToDeviceUnits(4), 0, LogicalToDeviceUnits(4)),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };
            Controls.Add(_lblAnclaCatalogo);
            Controls.SetChildIndex(tabCatalogo, 0);
            Controls.SetChildIndex(_lblAnclaCatalogo, 1);

            lblTituloPlatillo.Font = UiTheme.FuenteSeccion;
            lblTituloPlatillo.ForeColor = UiTheme.TextoPrimario;
            lblTituloCategoria.Font = UiTheme.FuenteSeccion;
            lblTituloCategoria.ForeColor = UiTheme.TextoPrimario;

            // Jerarquía estricta: Guardar (1 CTA primario primero), Nuevo/Limpiar (terciario), Desactivar (peligro discreto)
            UiTheme.EstilizarBotonPrimario(btnGuardar, IconKind.CheckCircle);
            UiTheme.EstilizarBotonTerciario(btnNuevo);
            UiTheme.EstilizarBotonPeligro(btnDesactivar);
            flpAccionesPlatillo.Controls.SetChildIndex(btnGuardar, 0);
            flpAccionesPlatillo.Controls.SetChildIndex(btnNuevo, 1);
            flpAccionesPlatillo.Controls.SetChildIndex(btnDesactivar, 2);

            UiTheme.EstilizarBotonPrimario(btnGuardarCategoria, IconKind.CheckCircle);
            UiTheme.EstilizarBotonTerciario(btnNuevaCategoria);
            UiTheme.EstilizarBotonPeligro(btnDesactivarCategoria);
            flpAccionesCategoria.Controls.SetChildIndex(btnGuardarCategoria, 0);
            flpAccionesCategoria.Controls.SetChildIndex(btnNuevaCategoria, 1);
            flpAccionesCategoria.Controls.SetChildIndex(btnDesactivarCategoria, 2);

            Disposed += (_, _) => _fontAnclaCatalogo.Dispose();

            Resize += (_, _) => AjustarSplits();
            splitPlatillos.SizeChanged += (_, _) => AjustarSplit(splitPlatillos);
            splitCategorias.SizeChanged += (_, _) => AjustarSplit(splitCategorias);
            tabCatalogo.SelectedIndexChanged += (_, _) => AjustarSplits();
            pnlFormPlatillo.SizeChanged += (_, _) => ActualizarAnchoAcciones(pnlFormPlatillo, flpAccionesPlatillo);
            pnlFormCategoria.SizeChanged += (_, _) => ActualizarAnchoAcciones(pnlFormCategoria, flpAccionesCategoria);

            AjustarSplits();
            ActualizarAnchoAcciones(pnlFormPlatillo, flpAccionesPlatillo);
            ActualizarAnchoAcciones(pnlFormCategoria, flpAccionesCategoria);
        }

        public FrmPlatillos(HotelAppContext app) : this()
        {
            ArgumentNullException.ThrowIfNull(app);
            _ctrl = new RestauranteMvcController(app.Api);
        }

        private void AjustarSplits()
        {
            AjustarSplit(splitPlatillos);
            AjustarSplit(splitCategorias);
        }

        private void AjustarSplit(SplitContainer split)
        {
            if (IsDisposed || split.IsDisposed)
                return;

            int minPanel1 = LogicalToDeviceUnits(260);
            int minPanel2 = LogicalToDeviceUnits(280);
            int anchoFormulario = LogicalToDeviceUnits(380);
            int distanciaDeseada = Math.Max(LogicalToDeviceUnits(300), split.Width - anchoFormulario);
            UiTheme.AjustarSplitSeguro(split, distanciaDeseada, minPanel1, minPanel2);
        }

        private void ActualizarAnchoAcciones(Panel contenedor, FlowLayoutPanel acciones)
        {
            if (IsDisposed || contenedor.IsDisposed || acciones.IsDisposed)
                return;

            int ancho = Math.Max(LogicalToDeviceUnits(220), contenedor.ClientSize.Width - LogicalToDeviceUnits(28));
            var nuevoMax = new Size(ancho, 0);
            if (acciones.MaximumSize != nuevoMax)
                acciones.MaximumSize = nuevoMax;
        }

        private async void FrmPlatillos_Load(object? sender, EventArgs e)
        {
            try
            {
                await CargarTodoAsync(mostrarErrores: true);
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"No se pudo cargar el catálogo del restaurante: {ex.Message}");
            }
        }

        private void dgvPlatillos_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvPlatillos.Rows[e.RowIndex].DataBoundItem is PlatilloModel p)
                CargarPlatilloEnFormulario(p);
        }

        private void dgvPlatillos_SelectionChanged(object? sender, EventArgs e)
        {
            if (_actualizandoPlatillos)
                return;

            if (dgvPlatillos.SelectedRows.Count > 0 &&
                dgvPlatillos.SelectedRows[0].DataBoundItem is PlatilloModel p)
            {
                CargarPlatilloEnFormulario(p);
            }
        }

        private void dgvCategorias_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvCategorias.Rows[e.RowIndex].DataBoundItem is CategoriaPlatilloModel c)
                CargarCategoriaEnFormulario(c);
        }

        private void dgvCategorias_SelectionChanged(object? sender, EventArgs e)
        {
            if (_actualizandoCategorias)
                return;

            if (dgvCategorias.SelectedRows.Count > 0 &&
                dgvCategorias.SelectedRows[0].DataBoundItem is CategoriaPlatilloModel c)
            {
                CargarCategoriaEnFormulario(c);
            }
        }

        private void btnNuevo_Click(object? sender, EventArgs e)
        {
            LimpiarPlatillo();
        }

        private async void btnGuardar_Click(object? sender, EventArgs e)
        {
            try
            {
                await GuardarPlatilloAsync();
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al guardar el platillo: {ex.Message}");
            }
        }

        private async void btnDesactivar_Click(object? sender, EventArgs e)
        {
            try
            {
                await DesactivarPlatilloAsync();
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al desactivar el platillo: {ex.Message}");
            }
        }

        private void btnNuevaCategoria_Click(object? sender, EventArgs e)
        {
            LimpiarCategoria();
        }

        private async void btnGuardarCategoria_Click(object? sender, EventArgs e)
        {
            try
            {
                await GuardarCategoriaAsync();
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al guardar la categoría: {ex.Message}");
            }
        }

        private async void btnDesactivarCategoria_Click(object? sender, EventArgs e)
        {
            try
            {
                await DesactivarCategoriaAsync();
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al desactivar la categoría: {ex.Message}");
            }
        }

        internal void CargarPlatilloEnFormulario(PlatilloModel p)
        {
            ArgumentNullException.ThrowIfNull(p);

            _platilloId = p.Id;
            lblTituloPlatillo.Text = p.Id > 0 ? $"Editar platillo #{p.Id}" : "Nuevo platillo";

            if (_categoriasCache.Count > 0)
            {
                PoblarComboCategorias(categoriaIncluidaId: p.CategoriaId, seleccionarId: p.CategoriaId);
            }
            else if (cboCategoria.DataSource is IEnumerable<CategoriaPlatilloModel> cats &&
                     cats.Any(c => c.Id == p.CategoriaId))
            {
                cboCategoria.SelectedValue = p.CategoriaId;
            }
            else
            {
                cboCategoria.SelectedIndex = -1;
            }

            txtNombre.Text = p.Nombre ?? string.Empty;
            txtDescripcion.Text = p.Descripcion ?? string.Empty;
            numPrecio.Value = Math.Clamp(p.Precio, numPrecio.Minimum, numPrecio.Maximum);
            numTiempo.Value = Math.Clamp((decimal)p.TiempoPreparacionMinutos, numTiempo.Minimum, numTiempo.Maximum);
            txtImagenUrl.Text = p.ImagenUrl ?? string.Empty;
            chkDisponible.Checked = p.Disponible;
            chkActivo.Checked = p.Activo;
        }

        internal void CargarCategoriaEnFormulario(CategoriaPlatilloModel c)
        {
            ArgumentNullException.ThrowIfNull(c);

            _categoriaId = c.Id;
            lblTituloCategoria.Text = c.Id > 0 ? $"Editar categoría #{c.Id}" : "Nueva categoría";
            txtCatNombre.Text = c.Nombre ?? string.Empty;
            txtCatDesc.Text = c.Descripcion ?? string.Empty;
            chkCatActivo.Checked = c.Activo;
        }

        internal async Task CargarTodoAsync(bool mostrarErrores = true)
        {
            if (_ctrl == null)
                return;

            int version = ++_versionCarga;

            var catsRes = await _ctrl.ListarCategoriasAsync(soloActivas: false);
            if (IsDisposed || version != _versionCarga)
                return;

            if (catsRes.Success && catsRes.Data != null)
            {
                EnlazarCategorias(catsRes.Data);
            }
            else if (mostrarErrores)
            {
                NotificarUsuario(
                    ObtenerMensajeError(catsRes.Error, "No se pudieron cargar las categorías del menú."),
                    "Categorías",
                    MessageBoxIcon.Warning);
            }

            var platsRes = await _ctrl.ListarPlatillosAsync();
            if (IsDisposed || version != _versionCarga)
                return;

            if (platsRes.Success && platsRes.Data != null)
            {
                EnlazarPlatillos(platsRes.Data);
            }
            else if (mostrarErrores)
            {
                NotificarUsuario(
                    ObtenerMensajeError(platsRes.Error, "No se pudieron cargar los platillos del menú."),
                    "Platillos",
                    MessageBoxIcon.Warning);
            }
        }

        private void EnlazarCategorias(List<CategoriaPlatilloModel> categorias)
        {
            int? categoriaComboPrevia = cboCategoria.SelectedValue is int idCombo ? idCombo : null;
            int? categoriaIncluida = _platilloId > 0 ? categoriaComboPrevia : null;

            _categoriasCache.Clear();
            _categoriasCache.AddRange(categorias);

            PoblarComboCategorias(categoriaIncluidaId: categoriaIncluida, seleccionarId: categoriaComboPrevia);

            _actualizandoCategorias = true;
            try
            {
                dgvCategorias.DataSource = categorias.ToList();
                if (_categoriaId > 0)
                {
                    DataGridViewRow? fila = dgvCategorias.Rows
                        .Cast<DataGridViewRow>()
                        .FirstOrDefault(r => r.DataBoundItem is CategoriaPlatilloModel c && c.Id == _categoriaId);

                    if (fila != null && fila.DataBoundItem is CategoriaPlatilloModel catActual)
                    {
                        fila.Selected = true;
                        dgvCategorias.CurrentCell = fila.Cells[0];
                        CargarCategoriaEnFormulario(catActual);
                    }
                    else
                    {
                        LimpiarCategoriaInterno();
                    }
                }
                else
                {
                    dgvCategorias.ClearSelection();
                }
            }
            finally
            {
                _actualizandoCategorias = false;
            }
        }

        private void PoblarComboCategorias(int? categoriaIncluidaId = null, int? seleccionarId = null)
        {
            var opciones = _categoriasCache
                .Where(c => c.Activo)
                .Select(c => new CategoriaPlatilloModel
                {
                    Id = c.Id,
                    Nombre = c.Nombre,
                    Descripcion = c.Descripcion,
                    Activo = c.Activo
                })
                .ToList();

            if (categoriaIncluidaId.HasValue && !opciones.Any(c => c.Id == categoriaIncluidaId.Value))
            {
                var inactiva = _categoriasCache.FirstOrDefault(c => c.Id == categoriaIncluidaId.Value);
                if (inactiva != null)
                {
                    opciones.Add(new CategoriaPlatilloModel
                    {
                        Id = inactiva.Id,
                        Nombre = $"{inactiva.Nombre} (Inactiva)",
                        Descripcion = inactiva.Descripcion,
                        Activo = inactiva.Activo
                    });
                }
            }

            cboCategoria.DataSource = null;
            cboCategoria.DisplayMember = nameof(CategoriaPlatilloModel.Nombre);
            cboCategoria.ValueMember = nameof(CategoriaPlatilloModel.Id);
            cboCategoria.DataSource = opciones;

            if (seleccionarId.HasValue && opciones.Any(c => c.Id == seleccionarId.Value))
                cboCategoria.SelectedValue = seleccionarId.Value;
            else if (seleccionarId.HasValue)
                cboCategoria.SelectedIndex = -1;
            else if (opciones.Count > 0)
                cboCategoria.SelectedIndex = 0;
            else
                cboCategoria.SelectedIndex = -1;
        }

        private void EnlazarPlatillos(List<PlatilloModel> platillos)
        {
            _actualizandoPlatillos = true;
            try
            {
                dgvPlatillos.DataSource = platillos.ToList();
                if (_platilloId > 0)
                {
                    DataGridViewRow? fila = dgvPlatillos.Rows
                        .Cast<DataGridViewRow>()
                        .FirstOrDefault(r => r.DataBoundItem is PlatilloModel p && p.Id == _platilloId);

                    if (fila != null && fila.DataBoundItem is PlatilloModel platActual)
                    {
                        fila.Selected = true;
                        dgvPlatillos.CurrentCell = fila.Cells[0];
                        CargarPlatilloEnFormulario(platActual);
                    }
                    else
                    {
                        LimpiarPlatilloInterno();
                    }
                }
                else
                {
                    dgvPlatillos.ClearSelection();
                }
            }
            finally
            {
                _actualizandoPlatillos = false;
            }
        }

        internal async Task GuardarPlatilloAsync()
        {
            if (_operacionEnCurso || _ctrl == null)
                return;

            if (cboCategoria.SelectedValue is not int catId || catId <= 0)
            {
                NotificarUsuario("Seleccione una categoría válida para el platillo.", "Validación", MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                NotificarUsuario("El nombre del platillo es obligatorio.", "Validación", MessageBoxIcon.Warning);
                return;
            }

            int platilloId = _platilloId;
            var dto = new PlatilloModel
            {
                Id = platilloId,
                CategoriaId = catId,
                Nombre = txtNombre.Text.Trim(),
                Descripcion = string.IsNullOrWhiteSpace(txtDescripcion.Text) ? null : txtDescripcion.Text.Trim(),
                Precio = numPrecio.Value,
                TiempoPreparacionMinutos = (int)numTiempo.Value,
                ImagenUrl = string.IsNullOrWhiteSpace(txtImagenUrl.Text) ? null : txtImagenUrl.Text.Trim(),
                Disponible = chkDisponible.Checked,
                Activo = chkActivo.Checked
            };

            EstablecerOperacionEnCurso(true);
            try
            {
                var res = platilloId > 0
                    ? await _ctrl.ActualizarPlatilloAsync(dto)
                    : await _ctrl.GuardarPlatilloAsync(dto);

                if (IsDisposed)
                    return;

                if (!res.Success)
                {
                    NotificarUsuario(
                        ObtenerMensajeError(res.Error, "No se pudo guardar el platillo."),
                        "Validación",
                        MessageBoxIcon.Warning);
                    return;
                }

                LimpiarPlatillo();
                await CargarTodoAsync(mostrarErrores: true);
                NotificarUsuario("Platillo guardado correctamente.", "Éxito", MessageBoxIcon.Information);
            }
            finally
            {
                EstablecerOperacionEnCurso(false);
            }
        }

        internal async Task DesactivarPlatilloAsync()
        {
            if (_operacionEnCurso || _ctrl == null)
                return;

            int platilloId = _platilloId;
            if (platilloId <= 0)
            {
                NotificarUsuario("Seleccione primero un platillo para desactivar.", "Información", MessageBoxIcon.Information);
                return;
            }

            string nombrePlatillo = string.IsNullOrWhiteSpace(txtNombre.Text)
                ? $"#{platilloId}"
                : $"'{txtNombre.Text.Trim()}' (#{platilloId})";

            if (ConfirmarUsuario($"¿Desea desactivar el platillo {nombrePlatillo} del catálogo?", "Confirmar desactivación") != DialogResult.Yes)
                return;

            EstablecerOperacionEnCurso(true);
            try
            {
                var res = await _ctrl.DesactivarPlatilloAsync(platilloId);
                if (IsDisposed)
                    return;

                if (!res.Success)
                {
                    NotificarUsuario(
                        ObtenerMensajeError(res.Error, "No se pudo desactivar el platillo."),
                        "No se puede desactivar",
                        MessageBoxIcon.Warning);
                    return;
                }

                LimpiarPlatillo();
                await CargarTodoAsync(mostrarErrores: true);
                NotificarUsuario("Platillo desactivado correctamente.", "Éxito", MessageBoxIcon.Information);
            }
            finally
            {
                EstablecerOperacionEnCurso(false);
            }
        }

        internal async Task GuardarCategoriaAsync()
        {
            if (_operacionEnCurso || _ctrl == null)
                return;

            if (string.IsNullOrWhiteSpace(txtCatNombre.Text))
            {
                NotificarUsuario("El nombre de la categoría es obligatorio.", "Validación", MessageBoxIcon.Warning);
                return;
            }

            int categoriaId = _categoriaId;
            var dto = new CategoriaPlatilloModel
            {
                Id = categoriaId,
                Nombre = txtCatNombre.Text.Trim(),
                Descripcion = string.IsNullOrWhiteSpace(txtCatDesc.Text) ? null : txtCatDesc.Text.Trim(),
                Activo = chkCatActivo.Checked
            };

            EstablecerOperacionEnCurso(true);
            try
            {
                var res = categoriaId > 0
                    ? await _ctrl.ActualizarCategoriaAsync(dto)
                    : await _ctrl.GuardarCategoriaAsync(dto);

                if (IsDisposed)
                    return;

                if (!res.Success)
                {
                    NotificarUsuario(
                        ObtenerMensajeError(res.Error, "No se pudo guardar la categoría."),
                        "Validación",
                        MessageBoxIcon.Warning);
                    return;
                }

                LimpiarCategoria();
                await CargarTodoAsync(mostrarErrores: true);
                NotificarUsuario("Categoría guardada correctamente.", "Éxito", MessageBoxIcon.Information);
            }
            finally
            {
                EstablecerOperacionEnCurso(false);
            }
        }

        internal async Task DesactivarCategoriaAsync()
        {
            if (_operacionEnCurso || _ctrl == null)
                return;

            int categoriaId = _categoriaId;
            if (categoriaId <= 0)
            {
                NotificarUsuario("Seleccione primero una categoría para desactivar.", "Información", MessageBoxIcon.Information);
                return;
            }

            string nombreCategoria = string.IsNullOrWhiteSpace(txtCatNombre.Text)
                ? $"#{categoriaId}"
                : $"'{txtCatNombre.Text.Trim()}' (#{categoriaId})";

            if (ConfirmarUsuario($"¿Desea desactivar la categoría {nombreCategoria} del menú?", "Confirmar desactivación") != DialogResult.Yes)
                return;

            EstablecerOperacionEnCurso(true);
            try
            {
                var res = await _ctrl.DesactivarCategoriaAsync(categoriaId);
                if (IsDisposed)
                    return;

                if (!res.Success)
                {
                    NotificarUsuario(
                        ObtenerMensajeError(res.Error, "No se pudo desactivar la categoría."),
                        "No se puede desactivar",
                        MessageBoxIcon.Warning);
                    return;
                }

                LimpiarCategoria();
                await CargarTodoAsync(mostrarErrores: true);
                NotificarUsuario("Categoría desactivada correctamente.", "Éxito", MessageBoxIcon.Information);
            }
            finally
            {
                EstablecerOperacionEnCurso(false);
            }
        }

        private void LimpiarPlatillo()
        {
            _actualizandoPlatillos = true;
            try
            {
                LimpiarPlatilloInterno();
                dgvPlatillos.ClearSelection();
            }
            finally
            {
                _actualizandoPlatillos = false;
            }
        }

        private void LimpiarPlatilloInterno()
        {
            _platilloId = 0;
            lblTituloPlatillo.Text = "Nuevo platillo";
            if (_categoriasCache.Count > 0)
                PoblarComboCategorias();
            txtNombre.Clear();
            txtDescripcion.Clear();
            numPrecio.Value = Math.Clamp(12m, numPrecio.Minimum, numPrecio.Maximum);
            numTiempo.Value = Math.Clamp(15m, numTiempo.Minimum, numTiempo.Maximum);
            txtImagenUrl.Clear();
            chkDisponible.Checked = true;
            chkActivo.Checked = true;
        }

        private void LimpiarCategoria()
        {
            _actualizandoCategorias = true;
            try
            {
                LimpiarCategoriaInterno();
                dgvCategorias.ClearSelection();
            }
            finally
            {
                _actualizandoCategorias = false;
            }
        }

        private void LimpiarCategoriaInterno()
        {
            _categoriaId = 0;
            lblTituloCategoria.Text = "Nueva categoría";
            txtCatNombre.Clear();
            txtCatDesc.Clear();
            chkCatActivo.Checked = true;
        }

        private void EstablecerOperacionEnCurso(bool enCurso)
        {
            _operacionEnCurso = enCurso;
            if (IsDisposed)
                return;

            bool habilitado = !enCurso;
            btnNuevo.Enabled = habilitado;
            btnGuardar.Enabled = habilitado;
            btnDesactivar.Enabled = habilitado;
            btnNuevaCategoria.Enabled = habilitado;
            btnGuardarCategoria.Enabled = habilitado;
            btnDesactivarCategoria.Enabled = habilitado;
        }

        private static string ObtenerMensajeError(string? error, string respaldo) =>
            string.IsNullOrWhiteSpace(error) ? respaldo : error;

        private void MostrarErrorSiActivo(string mensaje, string titulo = "Catálogo del restaurante")
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            NotificarUsuario(mensaje, titulo, MessageBoxIcon.Warning);
        }

        private void NotificarUsuario(string mensaje, string titulo, MessageBoxIcon icono)
        {
            if (NotificarUsuarioOverride != null)
            {
                NotificarUsuarioOverride(mensaje, titulo, icono);
                return;
            }

            if (IsDisposed || !IsHandleCreated)
                return;

            MessageBox.Show(this, mensaje, titulo, MessageBoxButtons.OK, icono);
        }

        private DialogResult ConfirmarUsuario(string mensaje, string titulo)
        {
            if (ConfirmarUsuarioOverride != null)
                return ConfirmarUsuarioOverride(mensaje, titulo);

            if (IsDisposed || !IsHandleCreated)
                return DialogResult.No;

            return MessageBox.Show(
                this,
                mensaje,
                titulo,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);
        }
    }
}
