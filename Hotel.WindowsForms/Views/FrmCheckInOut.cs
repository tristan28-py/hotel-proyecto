using Hotel.WindowsForms.Controllers;
using Hotel.WindowsForms.Helpers;
using Hotel.WindowsForms.Models;

namespace Hotel.WindowsForms.Views
{
    public partial class FrmCheckInOut : Form
    {
        private const string ResumenFolioDefault =
            "Estado de cuenta del huésped\r\n" +
            "Seleccione una reservación en la tabla izquierda para gestionar llegada, cobros o salida.";

        private sealed record OpcionHabitacion(int Id, string Texto)
        {
            public override string ToString() => Texto;
        }

        private sealed record ConsumoRestauranteFila(
            int Id,
            string Fecha,
            string Servicio,
            string EstadoPedido,
            decimal Subtotal,
            decimal RecargoServicio,
            decimal Total,
            string Detalle);

        private readonly HotelAppContext? _app;
        private readonly ReservacionesMvcController? _ctrl;
        private readonly HabitacionesMvcController? _habCtrl;

        private ReservacionModel? _reservaSel;
        private readonly Font _fontAnclaRecepcion = new("Georgia", 13.75f, FontStyle.Regular);
        private readonly Font _fontPasoRecepcion = new("Segoe UI", 8.75f, FontStyle.Bold);
        private readonly Label _lblAnclaRecepcion;
        private readonly Label _lblPasoRecepcion;
        private readonly Rectangle _boundsGrpCheckIn;
        private readonly Rectangle _boundsBtnConfirmar;
        private readonly Rectangle _boundsBtnCheckIn;
        private readonly Rectangle _boundsBtnCancelar;
        private readonly Rectangle _boundsBtnEditarReserva;
        private readonly Rectangle _boundsGrpPago;
        private readonly Rectangle _boundsGrpCheckOut;
        private bool _suscritoTiempoReal;
        private bool _actualizandoReservas;
        private bool _operacionEnCurso;
        private int _versionBusqueda;
        private int _versionFolio;
        private bool _refrescoEnCurso;
        private bool _refrescoPendiente;

        internal ReservacionModel? ReservaSeleccionadaActual => _reservaSel;
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        internal Action<string, string, MessageBoxIcon>? NotificarUsuarioOverride { get; set; }

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        internal Func<string, string?>? SeleccionarRutaPdfOverride { get; set; }

        public FrmCheckInOut()
        {
            InitializeComponent();

            cboFiltroEstado.SelectedIndex = 0;
            cboMetodo.SelectedIndex = 0;
            cboComprobante.SelectedItem = "Factura";
            dtpDesde.Value = DateTime.Today;
            dtpDesde.Checked = false;
            dtpHasta.Value = DateTime.Today.AddDays(7);
            dtpHasta.Checked = false;

            PoblarFiltroHabitaciones(new List<HabitacionModel>());

            UiTheme.ConfigurarColumnas(dgvReservas,
                ("Codigo", "Código", 18, 105, null),
                ("ClienteNombreCompleto", "Huésped", 24, 130, null),
                ("HabitacionNumero", "Hab.", 10, 55, null),
                ("FechaInicio", "Entrada", 14, 85, "dd/MM/yyyy"),
                ("FechaFin", "Salida", 14, 85, "dd/MM/yyyy"),
                ("Estado", "Estado", 15, 95, null),
                ("SaldoPendiente", "Saldo", 15, 102, "C2"));

            UiTheme.ConfigurarColumnas(dgvPagos,
                ("FechaPago", "Fecha", 24, 115, null),
                ("Monto", "Monto", 18, 102, "C2"),
                ("MetodoPago", "Método", 24, 110, null),
                ("TipoComprobante", "Tipo", 14, 70, null),
                ("NumeroComprobante", "Comprobante", 20, 100, null));
            dgvPagos.CellFormatting += GridPagos_CellFormatting;

            UiTheme.ConfigurarColumnas(dgvConsumos,
                ("Id", "#", 8, 45, null),
                ("Fecha", "Fecha", 16, 108, null),
                ("Servicio", "Servicio", 14, 92, null),
                ("EstadoPedido", "Estado", 14, 92, null),
                ("Subtotal", "Subtotal", 11, 96, "C2"),
                ("RecargoServicio", "Recargo", 10, 92, "C2"),
                ("Total", "Total", 11, 96, "C2"),
                ("Detalle", "Detalle", 26, 140, null));

            UiTheme.AplicarEstiloFormulario(this);
            UiTheme.ConfigurarFormatoMetodoPago(cboMetodo);
            UiTheme.ConfigurarFormatoEstado(cboFiltroEstado);
            UiTheme.ConfigurarBarraFiltros(pnlBusqueda);
            UiTheme.EstilizarTabControl(tabDetalleCuenta, 190);
            tabPagos.BackColor = UiTheme.Blanco;
            tabConsumos.BackColor = UiTheme.Blanco;

            // Único encabezado Georgia ancla de la vista
            _lblAnclaRecepcion = new Label
            {
                Name = "lblAnclaRecepcion",
                Text = "Recepción, llegadas, salidas y folio",
                Font = _fontAnclaRecepcion,
                ForeColor = UiTheme.AccionPrimaria,
                BackColor = UiTheme.SuperficieBase,
                Dock = DockStyle.Top,
                Height = LogicalToDeviceUnits(32),
                Padding = new Padding(LogicalToDeviceUnits(10), LogicalToDeviceUnits(4), 0, LogicalToDeviceUnits(2)),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };
            Controls.Add(_lblAnclaRecepcion);
            Controls.SetChildIndex(splitPrincipal, 0);
            Controls.SetChildIndex(pnlBusqueda, 1);
            Controls.SetChildIndex(_lblAnclaRecepcion, 2);

            UiTheme.EstilizarBloqueResumen(lblResumenFolio);

            // Filtros y acciones auxiliares silenciosos; el botón primario activo lo dicta la etapa del folio
            UiTheme.EstilizarBotonSecundario(btnBuscar);
            UiTheme.EstilizarBotonTerciario(btnLimpiar);
            UiTheme.EstilizarBotonSecundario(btnImprimirComprobante);
            UiTheme.EstilizarBotonSecundario(btnConfirmar);
            UiTheme.EstilizarBotonPrimario(btnCheckIn, IconKind.Key);
            UiTheme.EstilizarBotonPeligro(btnCancelar);
            UiTheme.EstilizarBotonTerciario(btnEditarReserva);
            UiTheme.EstilizarBotonSecundario(btnPagar);
            UiTheme.EstilizarBotonSecundario(btnCheckOut);

            btnCheckOut.Text = "Finalizar salida y emitir factura";
            lblResumenFolio.Text = ResumenFolioDefault;

            _boundsGrpCheckIn = grpCheckIn.Bounds;
            _boundsBtnConfirmar = btnConfirmar.Bounds;
            _boundsBtnCheckIn = btnCheckIn.Bounds;
            _boundsBtnCancelar = btnCancelar.Bounds;
            _boundsBtnEditarReserva = btnEditarReserva.Bounds;
            _boundsGrpPago = grpPago.Bounds;
            _boundsGrpCheckOut = grpCheckOut.Bounds;

            _lblPasoRecepcion = new Label
            {
                Name = "lblPasoRecepcion",
                Location = new Point(lblResumenFolio.Left, lblResumenFolio.Bottom + LogicalToDeviceUnits(8)),
                Size = new Size(lblResumenFolio.Width, LogicalToDeviceUnits(38)),
                Padding = new Padding(LogicalToDeviceUnits(10), LogicalToDeviceUnits(4), LogicalToDeviceUnits(10), LogicalToDeviceUnits(4)),
                Font = _fontPasoRecepcion,
                AutoSize = false,
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft,
                Visible = false
            };
            pnlOperaciones.Controls.Add(_lblPasoRecepcion);
            ActualizarPanelesSegunEstado(null);

            Resize += (_, _) => AjustarSplits();
            splitPrincipal.SizeChanged += (_, _) => AjustarSplits();
            splitIzquierdo.SizeChanged += (_, _) => AjustarSplitIzquierdo();
            Disposed += (_, _) =>
            {
                DesuscribirTiempoReal();
                _fontAnclaRecepcion.Dispose();
                _fontPasoRecepcion.Dispose();
            };

            AjustarSplits();
        }

        public FrmCheckInOut(HotelAppContext app) : this()
        {
            _app = app;
            _ctrl = new ReservacionesMvcController(app.Api);
            _habCtrl = new HabitacionesMvcController(app.Api);
            _app.Realtime.ReservacionesActualizadas += OnTiempoReal;
            _suscritoTiempoReal = true;
        }

        private void AjustarSplits()
        {
            if (IsDisposed || splitPrincipal.IsDisposed)
                return;

            int min1 = LogicalToDeviceUnits(300);
            int min2 = LogicalToDeviceUnits(340);
            int anchoOperaciones = LogicalToDeviceUnits(404);
            int distancia = Math.Max(LogicalToDeviceUnits(340), splitPrincipal.Width - anchoOperaciones);
            UiTheme.AjustarSplitSeguro(splitPrincipal, distancia, min1, min2);
            AjustarSplitIzquierdo();
        }

        private void AjustarSplitIzquierdo()
        {
            if (IsDisposed || splitIzquierdo.IsDisposed)
                return;

            int minTop = LogicalToDeviceUnits(140);
            int minBottom = LogicalToDeviceUnits(150);
            int distancia = Math.Max(minTop, (int)(splitIzquierdo.Height * 0.54));
            UiTheme.AjustarSplitSeguro(splitIzquierdo, distancia, minTop, minBottom);
        }

        private void DesuscribirTiempoReal()
        {
            if (!_suscritoTiempoReal || _app == null)
                return;

            _app.Realtime.ReservacionesActualizadas -= OnTiempoReal;
            _suscritoTiempoReal = false;
        }

        private async void FrmCheckInOut_Load(object? sender, EventArgs e)
        {
            try
            {
                await CargarHabitacionesFiltroAsync(mostrarErrores: true);
                if (!IsDisposed)
                    await BuscarAsync(mostrarErrores: true);
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"No se pudo inicializar recepción: {ex.Message}");
            }
        }

        private void FrmCheckInOut_FormClosed(object? sender, FormClosedEventArgs e)
        {
            DesuscribirTiempoReal();
        }

        private void OnTiempoReal()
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
                        await RefrescarDesdeTiempoRealAsync();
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

        private async Task RefrescarDesdeTiempoRealAsync()
        {
            if (_refrescoEnCurso)
            {
                _refrescoPendiente = true;
                return;
            }

            _refrescoEnCurso = true;
            try
            {
                do
                {
                    _refrescoPendiente = false;
                    await BuscarAsync(mostrarErrores: false, desdeTiempoReal: true);
                }
                while (_refrescoPendiente && !IsDisposed);
            }
            finally
            {
                _refrescoEnCurso = false;
            }
        }

        private async void txtBuscar_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;

            e.SuppressKeyPress = true;
            try
            {
                await BuscarAsync(mostrarErrores: true);
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al buscar reservaciones: {ex.Message}");
            }
        }

        private async void btnBuscar_Click(object? sender, EventArgs e)
        {
            try
            {
                await BuscarAsync(mostrarErrores: true);
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al buscar reservaciones: {ex.Message}");
            }
        }

        private async void btnLimpiar_Click(object? sender, EventArgs e)
        {
            try
            {
                txtBuscar.Clear();
                cboFiltroEstado.SelectedIndex = 0;
                if (cboFiltroHabitacion.Items.Count > 0)
                    cboFiltroHabitacion.SelectedIndex = 0;
                dtpDesde.Checked = false;
                dtpHasta.Checked = false;
                await BuscarAsync(mostrarErrores: true);
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al restablecer filtros: {ex.Message}");
            }
        }

        private async void dgvReservas_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0 &&
                    dgvReservas.Rows[e.RowIndex].DataBoundItem is ReservacionModel r &&
                    _reservaSel?.Id != r.Id)
                {
                    _reservaSel = r;
                    await CargarFolioAsync(r.Id, mostrarErrores: true);
                }
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al consultar el folio: {ex.Message}");
            }
        }

        private async void dgvReservas_SelectionChanged(object? sender, EventArgs e)
        {
            if (_actualizandoReservas)
                return;

            try
            {
                if (dgvReservas.CurrentRow?.DataBoundItem is ReservacionModel r && _reservaSel?.Id != r.Id)
                {
                    _reservaSel = r;
                    await CargarFolioAsync(r.Id, mostrarErrores: true);
                }
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al actualizar el folio seleccionado: {ex.Message}");
            }
        }

        private async void btnConfirmar_Click(object? sender, EventArgs e)
        {
            if (_operacionEnCurso)
                return;

            _operacionEnCurso = true;
            btnConfirmar.Enabled = false;
            try
            {
                var reserva = _reservaSel;
                if (_ctrl == null || reserva == null)
                {
                    NotificarUsuario("Seleccione una reservación primero.", "Aviso", MessageBoxIcon.Information);
                    return;
                }

                var res = await _ctrl.ConfirmarAsync(reserva.Id);
                if (IsDisposed) return;

                if (!res.Success)
                {
                    NotificarUsuario(
                        ObtenerMensajeError(res.Error, "No se pudo confirmar la reservación."),
                        "No se pudo confirmar",
                        MessageBoxIcon.Warning);
                }
                else
                {
                    await BuscarAsync(mostrarErrores: true);
                }
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al confirmar la reservación: {ex.Message}");
            }
            finally
            {
                _operacionEnCurso = false;
                if (!IsDisposed)
                    btnConfirmar.Enabled = true;
            }
        }

        private async void btnCancelar_Click(object? sender, EventArgs e)
        {
            if (_operacionEnCurso)
                return;

            _operacionEnCurso = true;
            btnCancelar.Enabled = false;
            try
            {
                var reserva = _reservaSel;
                if (_ctrl == null || reserva == null)
                {
                    NotificarUsuario("Seleccione una reservación primero.", "Aviso", MessageBoxIcon.Information);
                    return;
                }

                if (MessageBox.Show(
                        this,
                        $"¿Desea cancelar la reservación {reserva.Codigo}?",
                        "Confirmar cancelación",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }

                var res = await _ctrl.CancelarAsync(reserva.Id, "Cancelada desde recepción");
                if (IsDisposed) return;

                if (!res.Success)
                {
                    NotificarUsuario(
                        ObtenerMensajeError(res.Error, "No se pudo cancelar la reservación."),
                        "Error",
                        MessageBoxIcon.Warning);
                }
                else
                {
                    await BuscarAsync(mostrarErrores: true);
                }
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al cancelar la reservación: {ex.Message}");
            }
            finally
            {
                _operacionEnCurso = false;
                if (!IsDisposed)
                    btnCancelar.Enabled = true;
            }
        }

        private async void btnEditarReserva_Click(object? sender, EventArgs e)
        {
            try
            {
                var reserva = _reservaSel;
                if (_app == null || reserva == null)
                {
                    NotificarUsuario("Seleccione una reservación primero.", "Aviso", MessageBoxIcon.Information);
                    return;
                }

                if (reserva.Estado is not ("PendientePago" or "Confirmada"))
                {
                    NotificarUsuario(
                        $"Solo se pueden editar reservaciones en estado 'Pendiente' o 'Confirmada'. Estado actual: '{UiTheme.EtiquetaEstadoLegible(reserva.Estado)}'.",
                        "Edición no permitida",
                        MessageBoxIcon.Warning);
                    return;
                }

                using var dlg = new FrmEditarReservacion(_app, reserva);
                if (dlg.ShowDialog(this) == DialogResult.OK || dlg.RequiereRecarga)
                    await BuscarAsync(mostrarErrores: true);
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al editar la reservación: {ex.Message}");
            }
        }

        private async void btnCheckIn_Click(object? sender, EventArgs e)
        {
            await EjecutarCheckInAsync();
        }

        internal async Task EjecutarCheckInAsync()
        {
            if (_operacionEnCurso)
                return;

            _operacionEnCurso = true;
            btnCheckIn.Enabled = false;
            try
            {
                var reserva = _reservaSel;
                if (_ctrl == null || reserva == null)
                {
                    NotificarUsuario("Seleccione una reservación primero.", "Aviso", MessageBoxIcon.Information);
                    return;
                }

                var res = await _ctrl.CheckInAsync(new CheckInRequestModel
                {
                    ReservacionId = reserva.Id,
                    LlavesAsignadas = txtLlaves.Text.Trim(),
                    Acompanantes = txtAcompanantes.Text.Trim(),
                    RowVersion = reserva.RowVersion
                });

                if (IsDisposed) return;

                if (!res.Success)
                {
                    if (res.StatusCode == 409)
                    {
                        MostrarConflictoConcurrencia(res.Error);
                        await BuscarAsync(mostrarErrores: false);
                        return;
                    }

                    NotificarUsuario(
                        ObtenerMensajeError(res.Error, "El registro de llegada fue rechazado."),
                        "Llegada rechazada",
                        MessageBoxIcon.Warning);
                    return;
                }

                txtLlaves.Clear();
                txtAcompanantes.Clear();
                NotificarUsuario(
                    "Llegada confirmada. La habitación fue marcada como Ocupada.",
                    "Registro de llegada",
                    MessageBoxIcon.Information);
                await BuscarAsync(mostrarErrores: true);
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al realizar el registro de llegada: {ex.Message}");
            }
            finally
            {
                _operacionEnCurso = false;
                if (!IsDisposed)
                    btnCheckIn.Enabled = true;
            }
        }

        private async void btnPagar_Click(object? sender, EventArgs e)
        {
            if (_operacionEnCurso)
                return;

            _operacionEnCurso = true;
            btnPagar.Enabled = false;
            try
            {
                var reserva = _reservaSel;
                if (_ctrl == null || reserva == null)
                {
                    NotificarUsuario("Seleccione una reservación primero.", "Aviso", MessageBoxIcon.Information);
                    return;
                }

                var res = await _ctrl.RegistrarPagoAsync(new PagoModel
                {
                    ReservacionId = reserva.Id,
                    Monto = numPago.Value,
                    MetodoPago = cboMetodo.SelectedItem?.ToString() ?? "Efectivo",
                    TipoComprobante = cboComprobante.SelectedItem?.ToString() ?? "Factura",
                    ReferenciaTransaccion = txtRefPago.Text.Trim()
                });

                if (IsDisposed) return;

                if (!res.Success)
                {
                    NotificarUsuario(
                        ObtenerMensajeError(res.Error, "No se pudo registrar el pago."),
                        "Pago rechazado",
                        MessageBoxIcon.Warning);
                    return;
                }

                NotificarUsuario(
                    $"Pago registrado ({res.Data?.NumeroComprobante}).",
                    "Pago exitoso",
                    MessageBoxIcon.Information);
                txtRefPago.Clear();
                await BuscarAsync(mostrarErrores: true);
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al registrar el pago: {ex.Message}");
            }
            finally
            {
                _operacionEnCurso = false;
                if (!IsDisposed)
                    btnPagar.Enabled = true;
            }
        }

        private async void btnImprimirComprobante_Click(object? sender, EventArgs e)
        {
            if (_operacionEnCurso)
                return;

            _operacionEnCurso = true;
            btnImprimirComprobante.Enabled = false;
            try
            {
                if (_ctrl == null)
                    return;

                PagoModel? pago = dgvPagos.CurrentRow?.DataBoundItem as PagoModel;
                if (pago == null && dgvPagos.SelectedRows.Count > 0)
                    pago = dgvPagos.SelectedRows[0].DataBoundItem as PagoModel;

                if (pago == null)
                {
                    NotificarUsuario(
                        "Seleccione un pago del historial para generar el comprobante PDF.",
                        "Imprimir comprobante",
                        MessageBoxIcon.Information);
                    return;
                }

                int pagoId = pago.Id;
                var res = await _ctrl.ObtenerComprobanteAsync(pagoId);
                if (IsDisposed) return;

                if (!res.Success || res.Data == null)
                {
                    NotificarUsuario(
                        ObtenerMensajeError(res.Error, "No se pudo obtener el comprobante del pago."),
                        "Comprobante de pago",
                        MessageBoxIcon.Warning);
                    return;
                }

                string nombreBase = SanitizarNombreArchivo(
                    string.IsNullOrWhiteSpace(res.Data.Pago?.NumeroComprobante)
                        ? $"Pago_{pagoId}"
                        : res.Data.Pago.NumeroComprobante);

                string? rutaPdf = SolicitarRutaPdf($"Comprobante_{nombreBase}.pdf");
                if (string.IsNullOrWhiteSpace(rutaPdf))
                    return;

                try
                {
                    ExportadorReportes.ExportarComprobantePagoPdf(rutaPdf, res.Data);
                    NotificarUsuario(
                        "Comprobante de pago exportado correctamente en PDF.",
                        "Comprobante exportado",
                        MessageBoxIcon.Information);
                }
                catch (Exception exPdf)
                {
                    NotificarUsuario(
                        $"No se pudo guardar el archivo PDF del comprobante: {exPdf.Message}",
                        "Error al exportar PDF",
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al imprimir el comprobante de pago: {ex.Message}");
            }
            finally
            {
                _operacionEnCurso = false;
                if (!IsDisposed)
                    btnImprimirComprobante.Enabled = true;
            }
        }

        private async void btnCheckOut_Click(object? sender, EventArgs e)
        {
            await EjecutarCheckOutAsync();
        }

        internal async Task EjecutarCheckOutAsync()
        {
            if (_operacionEnCurso)
                return;

            _operacionEnCurso = true;
            btnCheckOut.Enabled = false;
            try
            {
                var reserva = _reservaSel;
                if (_ctrl == null || reserva == null)
                {
                    NotificarUsuario("Seleccione una reservación primero.", "Aviso", MessageBoxIcon.Information);
                    return;
                }

                var folio = await _ctrl.ObtenerEstadoCuentaAsync(reserva.Id);
                if (IsDisposed) return;

                if (!folio.Success || folio.Data == null)
                {
                    NotificarUsuario(
                        ObtenerMensajeError(folio.Error, "No se pudo consultar el estado de cuenta antes del registro de salida."),
                        "Error en registro de salida",
                        MessageBoxIcon.Warning);
                    return;
                }

                if (folio.Data.ReservacionId != reserva.Id)
                {
                    NotificarUsuario(
                        "El estado de cuenta recibido no coincide con la reservación seleccionada. Recargue e intente de nuevo.",
                        "Error en registro de salida",
                        MessageBoxIcon.Warning);
                    return;
                }

                decimal saldoConAjustes = Math.Max(0m, folio.Data.SaldoPendiente + numAjustes.Value);
                var res = await _ctrl.CheckOutAsync(new CheckOutRequestModel
                {
                    ReservacionId = reserva.Id,
                    AjustesCheckOut = numAjustes.Value,
                    Observaciones = txtObsOut.Text.Trim(),
                    MontoPagoFinal = saldoConAjustes > 0 ? saldoConAjustes : null,
                    MetodoPagoFinal = saldoConAjustes > 0 ? cboMetodo.SelectedItem?.ToString() : null,
                    ReferenciaPagoFinal = txtRefPago.Text.Trim(),
                    TipoComprobante = cboComprobante.SelectedItem?.ToString() ?? "Factura",
                    RowVersion = reserva.RowVersion
                });

                if (IsDisposed) return;

                if (!res.Success || res.Data == null)
                {
                    if (res.StatusCode == 409)
                    {
                        MostrarConflictoConcurrencia(res.Error);
                        await BuscarAsync(mostrarErrores: false);
                        return;
                    }

                    NotificarUsuario(
                        ObtenerMensajeError(res.Error, "No se pudo completar el registro de salida."),
                        "Error en registro de salida",
                        MessageBoxIcon.Warning);
                    return;
                }

                string? rutaPdf = SolicitarRutaPdf($"Factura_{SanitizarNombreArchivo(res.Data.Codigo)}.pdf");
                if (!string.IsNullOrWhiteSpace(rutaPdf))
                {
                    try
                    {
                        ExportadorReportes.ExportarFacturaCheckOutPdf(rutaPdf, res.Data);
                    }
                    catch (Exception exPdf)
                    {
                        NotificarUsuario(
                            $"La salida se completó, pero no se pudo guardar la factura PDF: {exPdf.Message}",
                            "Error al exportar factura PDF",
                            MessageBoxIcon.Warning);
                    }
                }

                string infoFactura = string.IsNullOrWhiteSpace(res.Data.NumeroFacturaFinal)
                    ? string.Empty
                    : $"\nFactura final: {res.Data.NumeroFacturaFinal}";
                NotificarUsuario(
                    $"Salida completada. La habitación pasó a En limpieza.{infoFactura}",
                    "Registro de salida",
                    MessageBoxIcon.Information);

                numAjustes.Value = 0m;
                txtObsOut.Clear();
                txtRefPago.Clear();
                await BuscarAsync(mostrarErrores: true);
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error durante el registro de salida: {ex.Message}");
            }
            finally
            {
                _operacionEnCurso = false;
                if (!IsDisposed)
                    btnCheckOut.Enabled = true;
            }
        }

        private async Task CargarHabitacionesFiltroAsync(bool mostrarErrores)
        {
            if (_habCtrl == null)
                return;

            var res = await _habCtrl.ListarHabitacionesAsync();
            if (IsDisposed)
                return;

            if (res.Success && res.Data != null)
            {
                PoblarFiltroHabitaciones(res.Data);
            }
            else if (mostrarErrores)
            {
                MostrarErrorSiActivo(
                    ObtenerMensajeError(res.Error, "No se pudieron cargar las habitaciones para el filtro."),
                    "Filtro de habitaciones");
            }
        }

        private void PoblarFiltroHabitaciones(List<HabitacionModel> habitaciones)
        {
            int idPrevio = ObtenerHabitacionFiltroSeleccionada() ?? 0;

            cboFiltroHabitacion.BeginUpdate();
            try
            {
                cboFiltroHabitacion.Items.Clear();
                cboFiltroHabitacion.Items.Add(new OpcionHabitacion(0, "Todas las habitaciones"));
                foreach (var h in habitaciones.OrderBy(h => h.Piso).ThenBy(h => h.Numero, StringComparer.OrdinalIgnoreCase))
                {
                    string tipo = string.IsNullOrWhiteSpace(h.TipoHabitacionNombre) ? string.Empty : $" · {h.TipoHabitacionNombre}";
                    cboFiltroHabitacion.Items.Add(new OpcionHabitacion(h.Id, $"Hab. {h.Numero}{tipo}"));
                }

                int indice = 0;
                for (int i = 0; i < cboFiltroHabitacion.Items.Count; i++)
                {
                    if (cboFiltroHabitacion.Items[i] is OpcionHabitacion op && op.Id == idPrevio)
                    {
                        indice = i;
                        break;
                    }
                }
                cboFiltroHabitacion.SelectedIndex = indice;
            }
            finally
            {
                cboFiltroHabitacion.EndUpdate();
            }
        }

        private int? ObtenerHabitacionFiltroSeleccionada() =>
            cboFiltroHabitacion.SelectedItem is OpcionHabitacion op && op.Id > 0 ? op.Id : null;

        internal async Task BuscarAsync(bool mostrarErrores, bool desdeTiempoReal = false)
        {
            if (_ctrl == null)
                return;

            DateOnly? desde = dtpDesde.Checked ? DateOnly.FromDateTime(dtpDesde.Value) : null;
            DateOnly? hasta = dtpHasta.Checked ? DateOnly.FromDateTime(dtpHasta.Value) : null;

            if (desde.HasValue && hasta.HasValue && hasta.Value < desde.Value)
            {
                if (mostrarErrores)
                {
                    MostrarErrorSiActivo(
                        "La fecha 'Hasta' debe ser mayor o igual a la fecha 'Desde'.",
                        "Filtro de fechas");
                }
                return;
            }

            string? estado = cboFiltroEstado.SelectedItem?.ToString();
            if (string.Equals(estado, "Todos", StringComparison.OrdinalIgnoreCase))
                estado = null;

            int? habitacionId = ObtenerHabitacionFiltroSeleccionada();
            int versionBusqueda = ++_versionBusqueda;

            var res = await _ctrl.BuscarAsync(
                buscar: txtBuscar.Text.Trim(),
                estado: estado,
                desde: desde,
                hasta: hasta,
                habitacionId: habitacionId);

            if (IsDisposed || versionBusqueda != _versionBusqueda)
                return;

            if (!res.Success || res.Data == null)
            {
                if (mostrarErrores)
                {
                    MostrarErrorSiActivo(
                        ObtenerMensajeError(res.Error, "No se pudieron consultar las reservaciones."),
                        "Búsqueda de reservaciones");
                }
                return;
            }

            int? idSeleccionadoPrevio = _reservaSel?.Id;
            bool mismaSeleccion = false;

            _actualizandoReservas = true;
            try
            {
                dgvReservas.DataSource = res.Data;

                if (res.Data.Count > 0 && dgvReservas.Rows.Count > 0)
                {
                    int idx = idSeleccionadoPrevio.HasValue
                        ? res.Data.FindIndex(r => r.Id == idSeleccionadoPrevio.Value)
                        : -1;

                    if (idx >= 0 && idx < dgvReservas.Rows.Count)
                    {
                        mismaSeleccion = true;
                    }
                    else
                    {
                        idx = 0;
                        mismaSeleccion = false;
                    }

                    dgvReservas.CurrentCell = dgvReservas.Rows[idx].Cells[0];
                    _reservaSel = res.Data[idx];
                }
                else
                {
                    _reservaSel = null;
                    dgvReservas.ClearSelection();
                    dgvReservas.CurrentCell = null;
                    LimpiarFolio();
                }
            }
            finally
            {
                _actualizandoReservas = false;
            }

            if (_reservaSel != null)
            {
                bool actualizarMontoPago = !(desdeTiempoReal && mismaSeleccion);
                await CargarFolioAsync(_reservaSel.Id, mostrarErrores, actualizarMontoPago);
            }
        }

        private async Task CargarFolioAsync(int reservacionId, bool mostrarErrores, bool actualizarMontoPago = true)
        {
            if (_ctrl == null)
                return;

            int version = ++_versionFolio;
            var res = await _ctrl.ObtenerEstadoCuentaAsync(reservacionId);
            if (IsDisposed || version != _versionFolio)
                return;

            if (!res.Success || res.Data == null)
            {
                if (mostrarErrores)
                {
                    MostrarErrorSiActivo(
                        ObtenerMensajeError(res.Error, "No se pudo consultar el estado de cuenta de la reservación."),
                        "Estado de cuenta");
                }
                return;
            }

            MostrarEstadoCuenta(res.Data, actualizarMontoPago);
        }

        internal void MostrarEstadoCuenta(EstadoCuentaModel f, bool actualizarMontoPago = true)
        {
            var pagos = f.Pagos ?? new List<PagoModel>();
            var pedidos = f.Pedidos ?? new List<PedidoRestauranteModel>();

            dgvPagos.DataSource = pagos;
            dgvConsumos.DataSource = ConstruirFilasConsumos(pedidos);

            // Bloque financiero escaneable y libre de barras '|'
            var lineas = new List<string>
            {
                $"Reserva {f.Codigo}  ·  Hab. {f.HabitacionNumero}  ·  {UiTheme.EtiquetaEstadoLegible(f.Estado)}",
                $"Huésped:  {f.ClienteNombre}"
            };

            if (!string.IsNullOrWhiteSpace(f.NumeroFacturaFinal))
                lineas.Add($"Factura final: {f.NumeroFacturaFinal}");

            string detalleAjustes = f.AjustesCheckOut != 0m ? $"   ·   Ajustes: {f.AjustesCheckOut:C2}" : string.Empty;
            lineas.Add($"Hospedaje: {f.CostoHospedaje:C2}   ·   Restaurante: {f.TotalRestaurante:C2}{detalleAjustes}");
            lineas.Add($"Total general: {f.TotalGeneral:C2}   ·   Pagado: {f.TotalPagado:C2}");
            lineas.Add($"Saldo pendiente:  {f.SaldoPendiente:C2}");

            lblResumenFolio.Text = string.Join("\r\n", lineas);

            decimal saldoSugerido = Math.Clamp(Math.Max(0m, f.SaldoPendiente), numPago.Minimum, numPago.Maximum);
            if (actualizarMontoPago || numPago.Value == 0m || numPago.Value > saldoSugerido)
                numPago.Value = saldoSugerido;

            ActualizarPanelesSegunEstado(f);
        }

        private void LimpiarFolio()
        {
            _versionFolio++;
            dgvPagos.DataSource = null;
            dgvConsumos.DataSource = null;
            lblResumenFolio.Text = ResumenFolioDefault;
            numPago.Value = 0m;
            ActualizarPanelesSegunEstado(null);
        }

        private void ActualizarPanelesSegunEstado(EstadoCuentaModel? f)
        {
            if (IsDisposed || pnlOperaciones.IsDisposed || _lblPasoRecepcion == null)
                return;

            pnlOperaciones.SuspendLayout();
            try
            {
                pnlOperaciones.AutoScrollPosition = Point.Empty;

                int x = lblResumenFolio.Left;
                int w = lblResumenFolio.Width;
                int gap = LogicalToDeviceUnits(8);

                if (f == null)
                {
                    _lblPasoRecepcion.Visible = false;

                    UiTheme.EstilizarBotonSecundario(btnConfirmar);
                    UiTheme.EstilizarBotonPrimario(btnCheckIn, IconKind.Key);
                    UiTheme.EstilizarBotonSecundario(btnPagar);
                    UiTheme.EstilizarBotonSecundario(btnCheckOut);
                    UiTheme.EstilizarBotonTerciario(btnEditarReserva);
                    UiTheme.EstilizarBotonPeligro(btnCancelar);

                    txtLlaves.Visible = true;
                    txtAcompanantes.Visible = true;
                    btnConfirmar.Visible = true;
                    btnConfirmar.Bounds = _boundsBtnConfirmar;
                    btnCheckIn.Visible = true;
                    btnCheckIn.Bounds = _boundsBtnCheckIn;
                    btnCancelar.Visible = true;
                    btnCancelar.Bounds = _boundsBtnCancelar;
                    btnEditarReserva.Visible = true;
                    btnEditarReserva.Bounds = _boundsBtnEditarReserva;

                    grpCheckIn.Text = "1. Registro de llegada y reserva";
                    grpPago.Text = "2. Registrar abono / pago";
                    grpCheckOut.Text = "3. Salida y facturación";

                    grpCheckIn.Bounds = new Rectangle(x, lblResumenFolio.Bottom + gap, w, _boundsGrpCheckIn.Height);
                    grpPago.Bounds = new Rectangle(x, grpCheckIn.Bottom + gap, w, _boundsGrpPago.Height);
                    grpCheckOut.Bounds = new Rectangle(x, grpPago.Bottom + gap, w, _boundsGrpCheckOut.Height);

                    grpCheckIn.Visible = true;
                    grpPago.Visible = true;
                    grpCheckOut.Visible = true;
                    return;
                }

                var (fondoBanner, textoBanner, _) = UiTheme.ColoresEstado(f.Estado);
                _lblPasoRecepcion.BackColor = fondoBanner;
                _lblPasoRecepcion.ForeColor = textoBanner;
                _lblPasoRecepcion.Location = new Point(x, lblResumenFolio.Bottom + gap);
                _lblPasoRecepcion.Size = new Size(w, LogicalToDeviceUnits(38));
                _lblPasoRecepcion.Visible = true;

                int y = _lblPasoRecepcion.Bottom + gap;
                string estado = (f.Estado ?? string.Empty).Trim();

                if (string.Equals(estado, "PendientePago", StringComparison.OrdinalIgnoreCase))
                {
                    _lblPasoRecepcion.Text = "Pendiente de anticipo → Registrar pago (30%) o confirmar reserva";

                    // Único CTA primario activo: Registrar abono (btnPagar)
                    UiTheme.EstilizarBotonPrimario(btnPagar, IconKind.CheckCircle);
                    UiTheme.EstilizarBotonSecundario(btnConfirmar);
                    UiTheme.EstilizarBotonTerciario(btnEditarReserva);
                    UiTheme.EstilizarBotonPeligro(btnCancelar);

                    grpPago.Text = "1. Registrar anticipo o abono";
                    grpPago.Location = new Point(x, y);
                    grpPago.Size = new Size(w, _boundsGrpPago.Height);
                    grpPago.Visible = true;
                    y = grpPago.Bottom + gap;

                    grpCheckIn.Text = "2. Gestión de la reserva";
                    txtLlaves.Visible = false;
                    txtAcompanantes.Visible = false;
                    btnCheckIn.Visible = false;

                    int yBtnCompact = LogicalToDeviceUnits(22);
                    int mitadW = Math.Max(LogicalToDeviceUnits(80), (w - LogicalToDeviceUnits(28)) / 2);
                    btnConfirmar.Visible = true;
                    btnConfirmar.Bounds = new Rectangle(LogicalToDeviceUnits(10), yBtnCompact, mitadW, _boundsBtnConfirmar.Height);
                    btnCancelar.Visible = true;
                    btnCancelar.Bounds = new Rectangle(btnConfirmar.Right + LogicalToDeviceUnits(8), yBtnCompact, w - LogicalToDeviceUnits(28) - mitadW, _boundsBtnCancelar.Height);
                    btnEditarReserva.Visible = true;
                    btnEditarReserva.Bounds = new Rectangle(LogicalToDeviceUnits(10), btnConfirmar.Bottom + LogicalToDeviceUnits(6), _boundsBtnEditarReserva.Width, _boundsBtnEditarReserva.Height);

                    grpCheckIn.Location = new Point(x, y);
                    grpCheckIn.Size = new Size(w, btnEditarReserva.Bottom + LogicalToDeviceUnits(10));
                    grpCheckIn.Visible = true;

                    grpCheckOut.Visible = false;
                }
                else if (string.Equals(estado, "Confirmada", StringComparison.OrdinalIgnoreCase))
                {
                    _lblPasoRecepcion.Text = "Llegada pendiente → Asignar llaves y confirmar llegada";

                    // Único CTA primario activo: Confirmar llegada (btnCheckIn)
                    UiTheme.EstilizarBotonPrimario(btnCheckIn, IconKind.Key);
                    UiTheme.EstilizarBotonSecundario(btnPagar);
                    UiTheme.EstilizarBotonTerciario(btnEditarReserva);
                    UiTheme.EstilizarBotonPeligro(btnCancelar);

                    grpCheckIn.Text = "1. Registro de llegada";
                    txtLlaves.Visible = true;
                    txtAcompanantes.Visible = true;
                    btnConfirmar.Visible = false;

                    btnCancelar.Visible = true;
                    btnCancelar.Bounds = _boundsBtnCancelar;
                    btnCheckIn.Visible = true;
                    btnCheckIn.Bounds = new Rectangle(
                        _boundsBtnConfirmar.Left,
                        _boundsBtnCheckIn.Top,
                        Math.Max(LogicalToDeviceUnits(120), _boundsBtnCancelar.Left - _boundsBtnConfirmar.Left - LogicalToDeviceUnits(8)),
                        _boundsBtnCheckIn.Height);
                    btnEditarReserva.Visible = true;
                    btnEditarReserva.Bounds = _boundsBtnEditarReserva;

                    grpCheckIn.Location = new Point(x, y);
                    grpCheckIn.Size = new Size(w, _boundsGrpCheckIn.Height);
                    grpCheckIn.Visible = true;
                    y = grpCheckIn.Bottom + gap;

                    if (f.SaldoPendiente > 0m)
                    {
                        grpPago.Text = "2. Registrar abono opcional";
                        grpPago.Location = new Point(x, y);
                        grpPago.Size = new Size(w, _boundsGrpPago.Height);
                        grpPago.Visible = true;
                    }
                    else
                    {
                        grpPago.Visible = false;
                    }

                    grpCheckOut.Visible = false;
                }
                else if (string.Equals(estado, "EnCurso", StringComparison.OrdinalIgnoreCase))
                {
                    bool tieneSaldo = f.SaldoPendiente > 0m;
                    _lblPasoRecepcion.Text = tieneSaldo
                        ? $"Estadía en curso con saldo ({f.SaldoPendiente:C2}) → Liquidar saldo pendiente"
                        : "Estadía con saldo al día → Finalizar salida y emitir factura";

                    grpCheckIn.Visible = false;

                    if (tieneSaldo)
                    {
                        // Único CTA primario activo cuando hay saldo: Registrar abono (btnPagar)
                        UiTheme.EstilizarBotonPrimario(btnPagar, IconKind.CheckCircle);
                        UiTheme.EstilizarBotonSecundario(btnCheckOut);

                        grpPago.Text = "1. Liquidar saldo pendiente";
                        grpPago.Location = new Point(x, y);
                        grpPago.Size = new Size(w, _boundsGrpPago.Height);
                        grpPago.Visible = true;
                        y = grpPago.Bottom + gap;

                        grpCheckOut.Text = "2. Salida y facturación";
                    }
                    else
                    {
                        // Único CTA primario activo cuando el saldo es cero: Finalizar salida (btnCheckOut)
                        UiTheme.EstilizarBotonSecundario(btnPagar);
                        UiTheme.EstilizarBotonPrimario(btnCheckOut, IconKind.CheckCircle);

                        grpPago.Visible = false;
                        grpCheckOut.Text = "1. Salida y facturación";
                    }

                    grpCheckOut.Location = new Point(x, y);
                    grpCheckOut.Size = new Size(w, _boundsGrpCheckOut.Height);
                    grpCheckOut.Visible = true;
                }
                else
                {
                    _lblPasoRecepcion.Text = string.Equals(estado, "Cancelada", StringComparison.OrdinalIgnoreCase)
                        ? "Reservación cancelada · Solo consulta"
                        : "Estadía completada → Consultar o imprimir comprobante PDF";

                    grpCheckIn.Visible = false;
                    grpPago.Visible = false;
                    grpCheckOut.Visible = false;
                }
            }
            finally
            {
                pnlOperaciones.ResumeLayout(true);
            }
        }

        private static void GridPagos_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (sender is not DataGridView grid || e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            string colName = grid.Columns[e.ColumnIndex].DataPropertyName;
            if (colName == "FechaPago" && e.Value is DateTime dt)
            {
                e.Value = dt == DateTime.MinValue ? "-" : dt.ToLocalTime().ToString("dd/MM/yyyy HH:mm");
                e.FormattingApplied = true;
            }
            else if (colName == "MetodoPago" && e.Value is string mp)
            {
                e.Value = UiTheme.EtiquetaMetodoPagoLegible(mp);
                e.FormattingApplied = true;
            }
        }

        private static List<ConsumoRestauranteFila> ConstruirFilasConsumos(List<PedidoRestauranteModel> pedidos)
        {
            return pedidos.Where(p => p != null).Select(p =>
            {
                string fecha = p.FechaPedido == DateTime.MinValue
                    ? "-"
                    : p.FechaPedido.ToLocalTime().ToString("dd/MM/yyyy HH:mm");

                string servicio = p.EsRoomService
                    ? "Room Service"
                    : string.IsNullOrWhiteSpace(p.NumeroMesa)
                        ? "Salón"
                        : $"Mesa {p.NumeroMesa}";

                var detalles = (p.Detalles ?? new List<DetallePedidoModel>()).Where(d => d != null).ToList();
                string detalle = detalles.Count == 0
                    ? "Sin platillos detallados"
                    : string.Join(", ", detalles.Select(d =>
                    {
                        string nombre = string.IsNullOrWhiteSpace(d.PlatilloNombre)
                            ? $"Platillo #{d.PlatilloId}"
                            : d.PlatilloNombre;
                        return $"{d.Cantidad}x {nombre}";
                    }));

                return new ConsumoRestauranteFila(
                    p.Id,
                    fecha,
                    servicio,
                    p.EstadoPedido,
                    p.Subtotal,
                    p.RecargoServicio,
                    p.Total,
                    detalle);
            }).ToList();
        }

        private void MostrarConflictoConcurrencia(string? detalleServidor)
        {
            string detalle = string.IsNullOrWhiteSpace(detalleServidor)
                ? "La reservación fue modificada por otro usuario o sesión."
                : detalleServidor;

            NotificarUsuario(
                $"{detalle}\n\nSe recargará la lista de reservaciones para mostrar la versión actualizada antes de reintentar.",
                "Conflicto de datos o concurrencia",
                MessageBoxIcon.Warning);
        }

        private string? SolicitarRutaPdf(string nombreSugerido)
        {
            if (SeleccionarRutaPdfOverride != null)
                return SeleccionarRutaPdfOverride(nombreSugerido);

            using var sfd = new SaveFileDialog
            {
                Filter = "Archivo PDF (*.pdf)|*.pdf",
                FileName = nombreSugerido
            };

            return sfd.ShowDialog(this) == DialogResult.OK ? sfd.FileName : null;
        }

        private static string SanitizarNombreArchivo(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return "documento";

            var invalidos = Path.GetInvalidFileNameChars();
            return new string(texto.Trim().Select(ch => invalidos.Contains(ch) ? '_' : ch).ToArray());
        }

        private static string ObtenerMensajeError(string? error, string respaldo) =>
            string.IsNullOrWhiteSpace(error) ? respaldo : error;

        private void MostrarErrorSiActivo(string mensaje, string titulo = "Recepción y salidas")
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
    }
}
