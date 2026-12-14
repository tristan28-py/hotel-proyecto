using Hotel.WindowsForms.Controllers;
using Hotel.WindowsForms.Helpers;
using Hotel.WindowsForms.Models;

namespace Hotel.WindowsForms.Views
{
    public partial class FrmHabitaciones : Form
    {
        private sealed record OpcionOrden(string Texto, string Clave)
        {
            public override string ToString() => Texto;
        }

        private readonly HotelAppContext? _app;
        private readonly HabitacionesMvcController? _ctrl;
        private readonly Dictionary<int, Panel> _tarjetasPorId = new();
        private readonly Font _fontCardNum = new("Segoe UI", 10.5f, FontStyle.Bold);
        private readonly Font _fontCardTipo = new("Segoe UI", 8.5f);
        private readonly Font _fontCardTarifa = new("Segoe UI", 9.5f, FontStyle.Bold);
        private readonly Font _fontCardExtras = new("Segoe UI", 8f);
        private readonly Font _fontCardBadge = new("Segoe UI", 7.75f, FontStyle.Bold);

        private int _idSeleccionado;
        private bool _suscritoTiempoReal;
        private bool _cargandoHabitaciones;
        private bool _refrescoPendiente;
        private bool _refrescoPendienteInteractivo;

        public FrmHabitaciones()
        {
            InitializeComponent();
            cboEstado.SelectedIndex = 0;
            cboFiltroEstado.SelectedIndex = 0;

            cboOrdenarPor.Items.AddRange(new object[]
            {
                new OpcionOrden("Piso y número", "numero"),
                new OpcionOrden("Tarifa ↑", "tarifa_asc"),
                new OpcionOrden("Tarifa ↓", "tarifa_desc"),
                new OpcionOrden("Capacidad ↑", "capacidad_asc"),
                new OpcionOrden("Capacidad ↓", "capacidad_desc")
            });
            cboOrdenarPor.SelectedIndex = 0;

            CargarTiposEnFiltro(new List<TipoHabitacionModel>());

            dtpDispInicio.Value = DateTime.Today;
            dtpDispFin.Value = DateTime.Today.AddDays(1);
            chkFiltrarFechas.Checked = false;
            dtpDispInicio.Enabled = false;
            dtpDispFin.Enabled = false;

            UiTheme.ConfigurarColumnas(dgvHabitaciones,
                ("Numero", "Hab.", 12, 65, null),
                ("Piso", "Piso", 10, 55, null),
                ("TipoHabitacionNombre", "Tipo de habitación", 28, 140, null),
                ("EstadoOperativo", "Estado", 22, 115, null),
                ("PrecioBasePorNoche", "Tarifa / noche", 18, 100, "C2"),
                ("Activa", "Activa", 10, 60, null));

            UiTheme.AplicarEstiloFormulario(this);

            lblTitulo.Text = "Habitaciones";
            lblTitulo.ForeColor = UiTheme.AccionPrimaria;
            tabMapa.Text = "Mapa visual";
            tabListado.Text = "Listado detallado";
            lblSeleccion.Font = UiTheme.FuenteSeccion;
            lblSeleccion.ForeColor = UiTheme.TextoPrimario;
            lblSeleccion.Text = "Nueva habitación";
            lblNumero.Text = "Número:";
            chkActiva.Text = "Habitación activa";

            // Leyenda discreta integrada con puntos de estado (sin pastillas brillantes compitiendo con las tarjetas)
            UiTheme.ConfigurarBarraFiltros(flpLeyenda);
            flpLeyenda.BackColor = UiTheme.SuperficieBase;
            flpLeyenda.Padding = new Padding(12, 4, 12, 4);
            UiTheme.ConfigurarBarraFiltros(flpFiltros);

            EstilizarLeyenda(lblLegDisponible, "Disponible");
            EstilizarLeyenda(lblLegOcupada, "Ocupada");
            EstilizarLeyenda(lblLegLimpieza, "EnLimpieza");
            EstilizarLeyenda(lblLegReservada, "Reservada");
            EstilizarLeyenda(lblLegMantenimiento, "EnMantenimiento");
            EstilizarLeyenda(lblLegBloqueada, "Bloqueada");

            // Jerarquía estricta: Guardar es el único CTA primario; filtros y refresco son secundarios/terciarios
            UiTheme.EstilizarBotonTerciario(btnActualizar);
            UiTheme.EstilizarBotonSecundario(btnAplicarFiltros);
            UiTheme.EstilizarBotonTerciario(btnLimpiarFiltros);
            UiTheme.EstilizarBotonTerciario(btnNuevo);
            UiTheme.EstilizarBotonPrimario(btnGuardar, IconKind.CheckCircle);
            UiTheme.EstilizarBotonSecundario(btnEstadoRapido);
            UiTheme.EstilizarBotonPeligro(btnDesactivar);

            Resize += (_, _) => AjustarSplitPrincipal();
            splitPrincipal.SizeChanged += (_, _) => AjustarSplitPrincipal();
            Disposed += (_, _) =>
            {
                DesuscribirTiempoReal();
                _tarjetasPorId.Clear();
                _fontCardNum.Dispose();
                _fontCardTipo.Dispose();
                _fontCardTarifa.Dispose();
                _fontCardExtras.Dispose();
                _fontCardBadge.Dispose();
            };

            AjustarSplitPrincipal();
        }

        public FrmHabitaciones(HotelAppContext app) : this()
        {
            _app = app;
            _ctrl = new HabitacionesMvcController(app.Api);
            _app.Realtime.HabitacionesActualizadas += OnTiempoRealHabitaciones;
            _suscritoTiempoReal = true;
        }

        private static void EstilizarLeyenda(Label lbl, string estado)
        {
            var (_, _, punto) = UiTheme.ColoresEstado(estado);
            lbl.BackColor = UiTheme.SuperficieBase;
            lbl.ForeColor = UiTheme.TextoSecundario;
            lbl.Font = UiTheme.FuenteMeta;
            lbl.Text = UiTheme.EtiquetaEstadoLegible(estado);
            lbl.Padding = new Padding(16, 3, 10, 3);
            lbl.Margin = new Padding(0, 1, 8, 1);
            lbl.Paint += (_, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using var brush = new SolidBrush(punto);
                e.Graphics.FillEllipse(brush, 4, (lbl.Height - 7) / 2f, 7f, 7f);
            };
        }

        private void AjustarSplitPrincipal()
        {
            if (IsDisposed || splitPrincipal.IsDisposed)
                return;

            int minPanel1 = LogicalToDeviceUnits(300);
            int minPanel2 = LogicalToDeviceUnits(320);
            int anchoFormulario = LogicalToDeviceUnits(384);
            int distanciaDeseada = Math.Max(LogicalToDeviceUnits(340), splitPrincipal.Width - anchoFormulario);
            UiTheme.AjustarSplitSeguro(splitPrincipal, distanciaDeseada, minPanel1, minPanel2);
        }

        private void DesuscribirTiempoReal()
        {
            if (!_suscritoTiempoReal || _app == null)
                return;

            _app.Realtime.HabitacionesActualizadas -= OnTiempoRealHabitaciones;
            _suscritoTiempoReal = false;
        }

        private async void FrmHabitaciones_Load(object? sender, EventArgs e)
        {
            try
            {
                await CargarDatosAsync();
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"No se pudieron cargar las habitaciones: {ex.Message}");
            }
        }

        private void FrmHabitaciones_FormClosed(object? sender, FormClosedEventArgs e)
        {
            DesuscribirTiempoReal();
        }

        private void OnTiempoRealHabitaciones()
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            try
            {
                BeginInvoke(new Action(async () =>
                {
                    if (IsDisposed || !IsHandleCreated)
                        return;

                    try
                    {
                        await CargarHabitacionesAsync(desdeTiempoReal: true);
                    }
                    catch (Exception)
                    {
                        // Evitar cuadros modales disruptivos por errores transitorios de sincronización en segundo plano.
                    }
                }));
            }
            catch (ObjectDisposedException)
            {
            }
            catch (InvalidOperationException)
            {
            }
        }

        private void chkFiltrarFechas_CheckedChanged(object? sender, EventArgs e)
        {
            bool habilitar = chkFiltrarFechas.Checked;
            dtpDispInicio.Enabled = habilitar;
            dtpDispFin.Enabled = habilitar;
            chkSoloActivas.Enabled = !habilitar;
            if (habilitar)
                chkSoloActivas.Checked = true;
        }

        private async void btnActualizar_Click(object? sender, EventArgs e)
        {
            try
            {
                await CargarDatosAsync();
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al actualizar habitaciones: {ex.Message}");
            }
        }

        private async void btnAplicarFiltros_Click(object? sender, EventArgs e)
        {
            try
            {
                await CargarHabitacionesAsync();
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al aplicar filtros: {ex.Message}");
            }
        }

        private async void btnLimpiarFiltros_Click(object? sender, EventArgs e)
        {
            try
            {
                RestablecerFiltros();
                await CargarHabitacionesAsync();
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al restablecer filtros: {ex.Message}");
            }
        }

        private void dgvHabitaciones_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvHabitaciones.Rows[e.RowIndex].DataBoundItem is HabitacionModel h)
                CargarEnFormulario(h);
        }

        private void btnNuevo_Click(object? sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private async void btnGuardar_Click(object? sender, EventArgs e)
        {
            try
            {
                await GuardarAsync();
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al guardar la habitación: {ex.Message}");
            }
        }

        private async void btnEstadoRapido_Click(object? sender, EventArgs e)
        {
            try
            {
                await CambiarEstadoRapidoAsync();
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al cambiar el estado de la habitación: {ex.Message}");
            }
        }

        private async void btnDesactivar_Click(object? sender, EventArgs e)
        {
            try
            {
                await DesactivarAsync();
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al desactivar la habitación: {ex.Message}");
            }
        }

        private void RestablecerFiltros()
        {
            if (cboFiltroTipo.Items.Count > 0) cboFiltroTipo.SelectedIndex = 0;
            if (cboFiltroEstado.Items.Count > 0) cboFiltroEstado.SelectedIndex = 0;
            numFiltroCapacidad.Value = numFiltroCapacidad.Minimum;
            numTarifaMin.Value = numTarifaMin.Minimum;
            numTarifaMax.Value = numTarifaMax.Minimum;
            chkFiltrarFechas.Checked = false;
            chkSoloActivas.Enabled = true;
            chkSoloActivas.Checked = false;
            if (cboOrdenarPor.Items.Count > 0) cboOrdenarPor.SelectedIndex = 0;
            dtpDispInicio.Value = DateTime.Today;
            dtpDispFin.Value = DateTime.Today.AddDays(1);
        }

        private void CargarTiposEnFiltro(List<TipoHabitacionModel> tipos)
        {
            int tipoPrevio = (cboFiltroTipo.SelectedItem as TipoHabitacionModel)?.Id ?? 0;
            var opciones = new List<TipoHabitacionModel>
            {
                new() { Id = 0, Nombre = "Todos los tipos" }
            };
            opciones.AddRange(tipos);

            cboFiltroTipo.DataSource = null;
            cboFiltroTipo.DisplayMember = nameof(TipoHabitacionModel.Nombre);
            cboFiltroTipo.ValueMember = nameof(TipoHabitacionModel.Id);
            cboFiltroTipo.DataSource = opciones;

            int idx = opciones.FindIndex(t => t.Id == tipoPrevio);
            cboFiltroTipo.SelectedIndex = idx >= 0 ? idx : 0;
        }

        private async Task CargarDatosAsync()
        {
            if (_ctrl == null) return;

            var tiposRes = await _ctrl.ListarTiposAsync();
            if (IsDisposed) return;

            if (tiposRes.Success && tiposRes.Data != null)
            {
                int tipoEditPrevio = cboTipo.SelectedValue is int id ? id : 0;
                cboTipo.DataSource = null;
                cboTipo.DisplayMember = nameof(TipoHabitacionModel.Nombre);
                cboTipo.ValueMember = nameof(TipoHabitacionModel.Id);
                cboTipo.DataSource = new List<TipoHabitacionModel>(tiposRes.Data);
                if (tipoEditPrevio > 0 && tiposRes.Data.Any(t => t.Id == tipoEditPrevio))
                    cboTipo.SelectedValue = tipoEditPrevio;

                CargarTiposEnFiltro(tiposRes.Data);
            }
            else
            {
                MostrarErrorSiActivo(ObtenerMensajeError(tiposRes.Error, "No se pudieron cargar los tipos de habitación."));
            }

            await CargarHabitacionesAsync();
        }

        private static List<HabitacionModel> OrdenarHabitaciones(IEnumerable<HabitacionModel> habitaciones, string clave) => clave switch
        {
            "tarifa_asc" => habitaciones
                .OrderBy(h => h.PrecioBasePorNoche)
                .ThenBy(h => h.Piso)
                .ThenBy(h => h.Numero, StringComparer.OrdinalIgnoreCase)
                .ToList(),
            "tarifa_desc" => habitaciones
                .OrderByDescending(h => h.PrecioBasePorNoche)
                .ThenBy(h => h.Piso)
                .ThenBy(h => h.Numero, StringComparer.OrdinalIgnoreCase)
                .ToList(),
            "capacidad_asc" => habitaciones
                .OrderBy(h => h.CapacidadAdultos + h.CapacidadNinos)
                .ThenBy(h => h.Piso)
                .ThenBy(h => h.Numero, StringComparer.OrdinalIgnoreCase)
                .ToList(),
            "capacidad_desc" => habitaciones
                .OrderByDescending(h => h.CapacidadAdultos + h.CapacidadNinos)
                .ThenBy(h => h.Piso)
                .ThenBy(h => h.Numero, StringComparer.OrdinalIgnoreCase)
                .ToList(),
            _ => habitaciones
                .OrderBy(h => h.Piso)
                .ThenBy(h => h.Numero, StringComparer.OrdinalIgnoreCase)
                .ToList()
        };

        private async Task CargarHabitacionesAsync(bool desdeTiempoReal = false)
        {
            if (_ctrl == null || IsDisposed) return;

            if (_cargandoHabitaciones)
            {
                _refrescoPendiente = true;
                _refrescoPendienteInteractivo |= !desdeTiempoReal;
                return;
            }

            decimal? tarifaMin = numTarifaMin.Value > 0 ? numTarifaMin.Value : null;
            decimal? tarifaMax = numTarifaMax.Value > 0 ? numTarifaMax.Value : null;
            if (tarifaMin.HasValue && tarifaMax.HasValue && tarifaMax.Value < tarifaMin.Value)
            {
                if (!desdeTiempoReal)
                {
                    MessageBox.Show(
                        "La tarifa máxima no puede ser menor que la tarifa mínima.",
                        "Validación de filtros",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                return;
            }

            DateOnly? fechaInicio = null;
            DateOnly? fechaFin = null;
            if (chkFiltrarFechas.Checked)
            {
                fechaInicio = DateOnly.FromDateTime(dtpDispInicio.Value);
                fechaFin = DateOnly.FromDateTime(dtpDispFin.Value);
                if (fechaFin.Value <= fechaInicio.Value)
                {
                    if (!desdeTiempoReal)
                    {
                        MessageBox.Show(
                            "La fecha de salida debe ser posterior a la fecha de entrada.",
                            "Validación de fechas",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }
                    return;
                }
            }

            int? tipoId = cboFiltroTipo.SelectedItem is TipoHabitacionModel tipoSel && tipoSel.Id > 0
                ? tipoSel.Id
                : null;
            string? estadoSel = cboFiltroEstado.SelectedItem?.ToString();
            string? estado = !string.IsNullOrWhiteSpace(estadoSel) && !string.Equals(estadoSel, "Todos", StringComparison.OrdinalIgnoreCase)
                ? estadoSel
                : null;
            int? capacidadMin = numFiltroCapacidad.Value > 0 ? (int)numFiltroCapacidad.Value : null;
            string ordenClave = (cboOrdenarPor.SelectedItem as OpcionOrden)?.Clave ?? "numero";

            string? errorApi = null;
            _cargandoHabitaciones = true;
            try
            {
                Utilitario.Result<List<HabitacionModel>> res;
                if (fechaInicio.HasValue && fechaFin.HasValue)
                {
                    int huespedes = Math.Max(1, capacidadMin ?? 1);
                    res = await _ctrl.BuscarDisponiblesAsync(
                        fechaInicio.Value,
                        fechaFin.Value,
                        huespedes,
                        tipoId,
                        tarifaMin,
                        tarifaMax);
                }
                else
                {
                    res = await _ctrl.ListarHabitacionesAsync(
                        chkSoloActivas.Checked,
                        tipoId,
                        estado,
                        capacidadMin,
                        tarifaMin,
                        tarifaMax,
                        ordenClave);
                }

                if (IsDisposed) return;

                if (!res.Success || res.Data == null)
                {
                    errorApi = ObtenerMensajeError(res.Error, "No se pudieron cargar las habitaciones.");
                }
                else
                {
                    List<HabitacionModel> listaFinal;
                    if (fechaInicio.HasValue)
                    {
                        IEnumerable<HabitacionModel> datos = res.Data;
                        if (!string.IsNullOrWhiteSpace(estado))
                        {
                            datos = datos.Where(h => string.Equals(h.EstadoOperativo, estado, StringComparison.OrdinalIgnoreCase));
                        }

                        listaFinal = OrdenarHabitaciones(datos, ordenClave);
                    }
                    else
                    {
                        listaFinal = res.Data;
                    }

                    RenderizarHabitaciones(listaFinal);
                }
            }
            finally
            {
                _cargandoHabitaciones = false;
            }

            if (errorApi != null && !desdeTiempoReal && !IsDisposed)
            {
                MostrarErrorSiActivo(errorApi);
            }

            if (_refrescoPendiente && !IsDisposed)
            {
                bool esInteractivo = _refrescoPendienteInteractivo;
                _refrescoPendiente = false;
                _refrescoPendienteInteractivo = false;
                _ = RefrescarPendienteAsync(desdeTiempoReal: !esInteractivo);
            }
        }

        private async Task RefrescarPendienteAsync(bool desdeTiempoReal)
        {
            try
            {
                await CargarHabitacionesAsync(desdeTiempoReal: desdeTiempoReal);
            }
            catch (Exception ex)
            {
                if (!desdeTiempoReal)
                    MostrarErrorSiActivo($"Error al refrescar habitaciones: {ex.Message}");
            }
        }

        private void RenderizarHabitaciones(List<HabitacionModel> habitaciones)
        {
            dgvHabitaciones.DataSource = habitaciones;

            _tarjetasPorId.Clear();
            UiTheme.LimpiarControlesConDispose(flpMapa);
            flpMapa.SuspendLayout();
            try
            {
                if (habitaciones.Count == 0)
                {
                    flpMapa.Controls.Add(new Label
                    {
                        AutoSize = true,
                        Text = "No se encontraron habitaciones con los filtros aplicados.",
                        Font = _fontCardTipo,
                        ForeColor = UiTheme.TextoSuave,
                        Margin = new Padding(12)
                    });
                    return;
                }

                foreach (var h in habitaciones)
                {
                    var (badgeBg, badgeFg, badgeDot) = h.Activa
                        ? UiTheme.ColoresEstado(h.EstadoOperativo)
                        : (UiTheme.SuperficieLino, UiTheme.TextoSuave, UiTheme.TextoSuave);
                    Image fotoHab = ImagenPlatilloHelper.ObtenerFotoSuite(
                        h.TipoHabitacionNombre, h.Numero, h.TieneVistaMar, h.TieneJacuzzi);

                    bool sel = h.Id == _idSeleccionado;
                    var card = new Panel
                    {
                        Width = 220,
                        Height = 196,
                        Margin = new Padding(8),
                        BackColor = sel ? UiTheme.SuperficieSeleccion : UiTheme.SuperficieElevada,
                        Cursor = Cursors.Hand
                    };
                    UiTheme.EstilizarPanelTarjeta(card, sel);
                    card.BackColor = sel ? UiTheme.SuperficieSeleccion : UiTheme.SuperficieElevada;

                    var pnlHeaderFoto = new Panel
                    {
                        Location = new Point(1, 1),
                        Size = new Size(218, 76),
                        BackColor = UiTheme.SuperficieLino,
                        Cursor = Cursors.Hand
                    };
                    UiTheme.HabilitarDoubleBuffer(pnlHeaderFoto);
                    pnlHeaderFoto.Paint += (_, pe) =>
                    {
                        var g = pe.Graphics;
                        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                        UiTheme.DibujarImagenCover(g, fotoHab, new Rectangle(0, 0, pnlHeaderFoto.Width, pnlHeaderFoto.Height), radioSuperior: 9f);

                        string estadoTxt = h.Activa ? UiTheme.EtiquetaEstadoLegible(h.EstadoOperativo) : "Inactiva";
                        var sz = TextRenderer.MeasureText(estadoTxt, _fontCardBadge);
                        var pill = new RectangleF(10, 10, sz.Width + 22, 22);
                        using var pPath = UiTheme.CrearRutaRedondeada(pill, 11f);
                        using var pBg = new SolidBrush(Color.FromArgb(242, badgeBg));
                        g.FillPath(pBg, pPath);
                        using var dotB = new SolidBrush(badgeDot);
                        g.FillEllipse(dotB, pill.X + 8, pill.Y + 8, 6, 6);
                        TextRenderer.DrawText(g, estadoTxt, _fontCardBadge,
                            new Rectangle((int)pill.X + 16, (int)pill.Y, (int)pill.Width - 18, (int)pill.Height),
                            badgeFg, TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
                    };

                    var lblNum = new Label
                    {
                        Text = $"Habitación {h.Numero}",
                        Font = _fontCardNum,
                        ForeColor = UiTheme.TextoOscuro,
                        Location = new Point(14, 86),
                        Size = new Size(192, 24),
                        AutoEllipsis = true
                    };
                    var lblTipo = new Label
                    {
                        Text = $"{h.TipoHabitacionNombre} · Piso {h.Piso}",
                        Font = _fontCardTipo,
                        ForeColor = UiTheme.TextoSuave,
                        Location = new Point(14, 112),
                        Size = new Size(192, 20),
                        AutoEllipsis = true
                    };
                    var lblTarifa = new Label
                    {
                        Text = $"{h.PrecioBasePorNoche:C2} / noche",
                        Font = _fontCardTarifa,
                        ForeColor = UiTheme.TextoOscuro,
                        Location = new Point(14, 138),
                        Size = new Size(192, 22)
                    };
                    var extras = new List<string>();
                    if (h.TieneVistaMar) extras.Add("Vista al mar");
                    if (h.TieneJacuzzi) extras.Add("Jacuzzi");
                    if (h.TieneFrigobar) extras.Add("Frigobar");
                    var lblExtras = new Label
                    {
                        Text = extras.Count > 0 ? string.Join(" · ", extras) : "Estándar",
                        Font = _fontCardExtras,
                        ForeColor = UiTheme.TextoSuave,
                        Location = new Point(14, 164),
                        Size = new Size(192, 20),
                        AutoEllipsis = true
                    };

                    EventHandler onSelect = (_, _) => CargarEnFormulario(h);
                    card.Click += onSelect;
                    foreach (Control child in new Control[] { pnlHeaderFoto, lblNum, lblTipo, lblTarifa, lblExtras })
                    {
                        child.Click += onSelect;
                        card.Controls.Add(child);
                    }

                    _tarjetasPorId[h.Id] = card;
                    flpMapa.Controls.Add(card);
                }
            }
            finally
            {
                flpMapa.ResumeLayout(true);
            }
        }

        private void ActualizarSeleccionTarjetas()
        {
            foreach (var (id, card) in _tarjetasPorId)
            {
                if (!card.IsDisposed)
                {
                    bool sel = id == _idSeleccionado;
                    UiTheme.EstilizarPanelTarjeta(card, sel);
                    card.BackColor = sel ? UiTheme.SuperficieSeleccion : UiTheme.SuperficieElevada;
                }
            }
        }

        private void CargarEnFormulario(HabitacionModel h)
        {
            _idSeleccionado = h.Id;
            lblSeleccion.Text = $"Editando habitación {h.Numero}";
            txtNumero.Text = h.Numero;
            numPiso.Value = Math.Clamp((decimal)h.Piso, numPiso.Minimum, numPiso.Maximum);
            if (cboTipo.Items.Count > 0)
                cboTipo.SelectedValue = h.TipoHabitacionId;
            cboEstado.SelectedItem = h.EstadoOperativo;
            if (cboEstado.SelectedIndex < 0 && cboEstado.Items.Count > 0)
                cboEstado.SelectedIndex = 0;
            chkJacuzzi.Checked = h.TieneJacuzzi;
            chkVistaMar.Checked = h.TieneVistaMar;
            chkWifi6.Checked = h.TieneWifi6;
            chkFrigobar.Checked = h.TieneFrigobar;
            txtAmenidades.Text = h.AmenidadesAdicionales ?? string.Empty;
            chkActiva.Checked = h.Activa;
            ActualizarSeleccionTarjetas();
        }

        private void LimpiarFormulario()
        {
            _idSeleccionado = 0;
            lblSeleccion.Text = "Nueva habitación";
            txtNumero.Clear();
            numPiso.Value = numPiso.Minimum;
            if (cboTipo.Items.Count > 0) cboTipo.SelectedIndex = 0;
            cboEstado.SelectedItem = "Disponible";
            chkJacuzzi.Checked = false;
            chkVistaMar.Checked = false;
            chkWifi6.Checked = true;
            chkFrigobar.Checked = false;
            txtAmenidades.Clear();
            chkActiva.Checked = true;
            ActualizarSeleccionTarjetas();
        }

        private async Task GuardarAsync()
        {
            if (_ctrl == null) return;
            if (cboTipo.SelectedValue is not int tipoId || tipoId <= 0)
            {
                MessageBox.Show("Seleccione un tipo de habitación.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var dto = new HabitacionModel
            {
                Id = _idSeleccionado,
                Numero = txtNumero.Text.Trim(),
                Piso = (int)numPiso.Value,
                TipoHabitacionId = tipoId,
                EstadoOperativo = cboEstado.SelectedItem?.ToString() ?? "Disponible",
                TieneJacuzzi = chkJacuzzi.Checked,
                TieneVistaMar = chkVistaMar.Checked,
                TieneWifi6 = chkWifi6.Checked,
                TieneFrigobar = chkFrigobar.Checked,
                AmenidadesAdicionales = txtAmenidades.Text.Trim(),
                Activa = chkActiva.Checked
            };

            var res = _idSeleccionado == 0
                ? await _ctrl.CrearHabitacionAsync(dto)
                : await _ctrl.ActualizarHabitacionAsync(dto);

            if (IsDisposed) return;

            if (!res.Success)
            {
                MessageBox.Show(ObtenerMensajeError(res.Error, "No se pudo guardar la habitación."),
                    "Error al guardar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Habitación guardada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LimpiarFormulario();
            await CargarHabitacionesAsync();
        }

        private async Task CambiarEstadoRapidoAsync()
        {
            if (_ctrl == null) return;
            if (_idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione primero una habitación del mapa o listado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string estado = cboEstado.SelectedItem?.ToString() ?? "Disponible";
            var res = await _ctrl.CambiarEstadoAsync(_idSeleccionado, estado);
            if (IsDisposed) return;

            if (!res.Success)
            {
                MessageBox.Show(ObtenerMensajeError(res.Error, "No se pudo cambiar el estado de la habitación."),
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await CargarHabitacionesAsync();
        }

        private async Task DesactivarAsync()
        {
            if (_ctrl == null) return;
            if (_idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione primero una habitación para desactivar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("¿Desea desactivar esta habitación?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            var res = await _ctrl.DesactivarHabitacionAsync(_idSeleccionado);
            if (IsDisposed) return;

            if (!res.Success)
            {
                MessageBox.Show(ObtenerMensajeError(res.Error, "No se pudo desactivar la habitación."),
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LimpiarFormulario();
            await CargarHabitacionesAsync();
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
