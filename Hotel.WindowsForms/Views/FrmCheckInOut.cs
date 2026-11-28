using Hotel.WindowsForms.Controllers;
using Hotel.WindowsForms.Helpers;
using Hotel.WindowsForms.Models;

namespace Hotel.WindowsForms.Views
{
    public partial class FrmCheckInOut : Form
    {
        private const string ResumenFolioDefault = "Seleccione una reservación para consultar su folio.";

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
            UiTheme.ConfigurarBarraFiltros(pnlBusqueda);
            UiTheme.EstilizarTabControl(tabDetalleCuenta, 190);
            tabPagos.BackColor = UiTheme.Blanco;
            tabConsumos.BackColor = UiTheme.Blanco;

            UiTheme.EstilizarBotonPrimario(btnBuscar);
            UiTheme.EstilizarBotonSecundario(btnLimpiar);
            UiTheme.EstilizarBotonSecundario(btnImprimirComprobante);
            UiTheme.EstilizarBotonSecundario(btnConfirmar);
            UiTheme.EstilizarBotonPrimario(btnCheckIn);
            UiTheme.EstilizarBotonPeligro(btnCancelar);
            UiTheme.EstilizarBotonSecundario(btnEditarReserva);
            UiTheme.EstilizarBotonPrimario(btnPagar);
            UiTheme.EstilizarBotonPrimario(btnCheckOut);

            btnCheckOut.Text = "Finalizar check-out y emitir factura";
            lblResumenFolio.Text = ResumenFolioDefault;

            Resize += (_, _) => AjustarSplits();
            splitPrincipal.SizeChanged += (_, _) => AjustarSplits();
            splitIzquierdo.SizeChanged += (_, _) => AjustarSplitIzquierdo();
            Disposed += (_, _) => DesuscribirTiempoReal();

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
                        ObtenerMensajeError(res.Error, "El check-in fue rechazado."),
                        "Check-in rechazado",
                        MessageBoxIcon.Warning);
                    return;
                }

                txtLlaves.Clear();
                txtAcompanantes.Clear();
                NotificarUsuario(
                    "Check-in completado. La habitación fue marcada como Ocupada.",
                    "Check-in",
                    MessageBoxIcon.Information);
                await BuscarAsync(mostrarErrores: true);
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al realizar el check-in: {ex.Message}");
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
                        ObtenerMensajeError(folio.Error, "No se pudo consultar el estado de cuenta antes del check-out."),
                        "Error en check-out",
                        MessageBoxIcon.Warning);
                    return;
                }

                if (folio.Data.ReservacionId != reserva.Id)
                {
                    NotificarUsuario(
                        "El estado de cuenta recibido no coincide con la reservación seleccionada. Recargue e intente de nuevo.",
                        "Error en check-out",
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
                        ObtenerMensajeError(res.Error, "No se pudo completar el check-out."),
                        "Error en check-out",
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
                            $"El check-out se completó, pero no se pudo guardar la factura PDF: {exPdf.Message}",
                            "Error al exportar factura PDF",
                            MessageBoxIcon.Warning);
                    }
                }

                string infoFactura = string.IsNullOrWhiteSpace(res.Data.NumeroFacturaFinal)
                    ? string.Empty
                    : $"\nFactura final: {res.Data.NumeroFacturaFinal}";
                NotificarUsuario(
                    $"Check-out completado. La habitación pasó a En limpieza.{infoFactura}",
                    "Check-out",
                    MessageBoxIcon.Information);

                numAjustes.Value = 0m;
                txtObsOut.Clear();
                txtRefPago.Clear();
                await BuscarAsync(mostrarErrores: true);
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error durante el check-out: {ex.Message}");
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

            var lineas = new List<string>
            {
                $"Reserva: {f.Codigo} | Hab.: {f.HabitacionNumero} | Estado: {UiTheme.EtiquetaEstadoLegible(f.Estado)}",
                $"Huésped: {f.ClienteNombre}"
            };

            if (!string.IsNullOrWhiteSpace(f.NumeroFacturaFinal))
                lineas.Add($"Factura final: {f.NumeroFacturaFinal}");

            lineas.Add($"Hospedaje: {f.CostoHospedaje:C2} | Rest.: {f.TotalRestaurante:C2} | Ajustes: {f.AjustesCheckOut:C2}");
            lineas.Add($"TOTAL: {f.TotalGeneral:C2} | PAGADO: {f.TotalPagado:C2}");
            lineas.Add($"SALDO PENDIENTE: {f.SaldoPendiente:C2}");

            lblResumenFolio.Text = string.Join("\r\n", lineas);

            decimal saldoSugerido = Math.Clamp(Math.Max(0m, f.SaldoPendiente), numPago.Minimum, numPago.Maximum);
            if (actualizarMontoPago || numPago.Value == 0m || numPago.Value > saldoSugerido)
                numPago.Value = saldoSugerido;
        }

        private void LimpiarFolio()
        {
            _versionFolio++;
            dgvPagos.DataSource = null;
            dgvConsumos.DataSource = null;
            lblResumenFolio.Text = ResumenFolioDefault;
            numPago.Value = 0m;
        }

        private static void GridPagos_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (sender is DataGridView grid &&
                e.RowIndex >= 0 &&
                e.ColumnIndex >= 0 &&
                grid.Columns[e.ColumnIndex].DataPropertyName == "FechaPago" &&
                e.Value is DateTime dt)
            {
                e.Value = dt == DateTime.MinValue ? "-" : dt.ToLocalTime().ToString("dd/MM/yyyy HH:mm");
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

        private void MostrarErrorSiActivo(string mensaje, string titulo = "Recepción y Check-in/Check-out")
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
