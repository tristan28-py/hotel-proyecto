using Hotel.WindowsForms.Controllers;
using Hotel.WindowsForms.Helpers;
using Hotel.WindowsForms.Models;

namespace Hotel.WindowsForms.Views
{
    public partial class FrmPortalHuesped : Form
    {
        private const string ResumenCotizacionDefault =
            "Seleccione una suite para ver el desglose de tarifa e impuestos.";

        private readonly HotelAppContext? _app;
        private readonly HabitacionesMvcController? _habCtrl;
        private readonly ReservacionesMvcController? _resCtrl;
        private readonly Dictionary<int, (Panel Card, Button BtnSeleccionar)> _tarjetasSuites = new();

        private readonly Font _fontCardTag = new("Segoe UI", 8f, FontStyle.Bold);
        private readonly Font _fontCardPrecio = new("Segoe UI", 8.75f, FontStyle.Bold);
        private readonly Font _fontCardTipo = new("Georgia", 11.75f);
        private readonly Font _fontCardCap = new("Segoe UI", 8.75f);
        private readonly Font _fontCardAmen = new("Segoe UI", 8.5f);

        private HabitacionModel? _suiteSeleccionada;
        private CotizacionResponseModel? _cotizacionActual;
        private bool _sincronizandoFiltros;
        private int _versionCotizacion;
        private bool _suscritoTiempoReal;
        private bool _refrescoEnCurso;
        private bool _refrescoPendiente;

        public FrmPortalHuesped()
        {
            InitializeComponent();

            _sincronizandoFiltros = true;
            try
            {
                dtpEntrada.Value = DateTime.Today.AddDays(1);
                dtpSalida.Value = DateTime.Today.AddDays(3);
                cboMetodo.SelectedIndex = 0;
            }
            finally
            {
                _sincronizandoFiltros = false;
            }

            ActualizarEstadoAnticipo();

            UiTheme.ConfigurarColumnas(dgvMisReservas,
                ("Codigo", "Código", 18, 110, null),
                ("HabitacionNumero", "Hab.", 10, 55, null),
                ("TipoHabitacionNombre", "Suite", 24, 130, null),
                ("FechaInicio", "Entrada", 14, 85, "dd/MM/yyyy"),
                ("FechaFin", "Salida", 14, 85, "dd/MM/yyyy"),
                ("Estado", "Estado", 12, 95, null),
                ("SaldoPendiente", "Saldo", 12, 85, "C2"));
            UiTheme.ConfigurarColumnas(dgvMisPagos,
                ("FechaPago", "Fecha", 26, 120, "dd/MM/yyyy HH:mm"),
                ("Monto", "Monto", 18, 85, "C2"),
                ("MetodoPago", "Método", 24, 110, null),
                ("TipoComprobante", "Tipo", 14, 70, null),
                ("NumeroComprobante", "Comprobante", 18, 100, null));

            UiTheme.AplicarEstiloFormulario(this);
            UiTheme.ConfigurarBarraFiltros(pnlFiltroFechas);

            tabExplorar.Text = "Explorar suites";
            tabMisReservas.Text = "Mis reservaciones";
            UiTheme.EstilizarBotonPrimario(btnBuscarSuites, IconKind.Compass);
            UiTheme.EstilizarBotonPrimario(btnConfirmarReserva, IconKind.CheckCircle);
            btnConfirmarReserva.Text = "Confirmar reservación";

            Resize += (_, _) => AjustarSplits();
            splitExplorar.SizeChanged += (_, _) => AjustarSplitExplorar();
            splitMisReservas.SizeChanged += (_, _) => AjustarSplitMisReservas();
            Disposed += (_, _) =>
            {
                DesuscribirTiempoReal();
                _tarjetasSuites.Clear();
                _fontCardTag.Dispose();
                _fontCardPrecio.Dispose();
                _fontCardTipo.Dispose();
                _fontCardCap.Dispose();
                _fontCardAmen.Dispose();
            };

            AjustarSplits();
        }

        public FrmPortalHuesped(HotelAppContext app, int tabInicial = 0) : this()
        {
            _app = app;
            _habCtrl = new HabitacionesMvcController(app.Api);
            _resCtrl = new ReservacionesMvcController(app.Api);
            if (tabInicial >= 0 && tabInicial < tabHuesped.TabCount)
                tabHuesped.SelectedIndex = tabInicial;
            _app.Realtime.ReservacionesActualizadas += OnTiempoReal;
            _suscritoTiempoReal = true;
        }

        private void AjustarSplits()
        {
            AjustarSplitExplorar();
            AjustarSplitMisReservas();
        }

        private void AjustarSplitExplorar()
        {
            if (IsDisposed || splitExplorar.IsDisposed)
                return;

            int min1 = LogicalToDeviceUnits(280);
            int min2 = LogicalToDeviceUnits(320);
            int anchoResumen = LogicalToDeviceUnits(360);
            int distancia = Math.Max(LogicalToDeviceUnits(320), splitExplorar.Width - anchoResumen);
            UiTheme.AjustarSplitSeguro(splitExplorar, distancia, min1, min2);
        }

        private void AjustarSplitMisReservas()
        {
            if (IsDisposed || splitMisReservas.IsDisposed)
                return;

            int minTop = LogicalToDeviceUnits(150);
            int minBottom = LogicalToDeviceUnits(150);
            int distancia = Math.Max(minTop, (int)(splitMisReservas.Height * 0.52));
            UiTheme.AjustarSplitSeguro(splitMisReservas, distancia, minTop, minBottom);
        }

        private void DesuscribirTiempoReal()
        {
            if (!_suscritoTiempoReal || _app == null)
                return;

            _app.Realtime.ReservacionesActualizadas -= OnTiempoReal;
            _suscritoTiempoReal = false;
        }

        private async void FrmPortalHuesped_Load(object? sender, EventArgs e)
        {
            try
            {
                await BuscarSuitesAsync(mostrarErrores: true);
                if (!IsDisposed)
                    await CargarMisReservasAsync(mostrarErrores: true);
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"No se pudo cargar el portal del huésped: {ex.Message}");
            }
        }

        private void FrmPortalHuesped_FormClosed(object? sender, FormClosedEventArgs e)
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
                    await BuscarSuitesAsync(mostrarErrores: false);
                    if (IsDisposed) return;
                    await CargarMisReservasAsync(mostrarErrores: false);
                }
                while (_refrescoPendiente && !IsDisposed);
            }
            finally
            {
                _refrescoEnCurso = false;
            }
        }

        private async void ParametrosBusqueda_Changed(object? sender, EventArgs e)
        {
            if (_sincronizandoFiltros)
                return;

            _sincronizandoFiltros = true;
            try
            {
                DateTime entrada = dtpEntrada.Value.Date;
                DateTime salida = dtpSalida.Value.Date;
                if (salida <= entrada)
                {
                    salida = entrada.AddDays(1);
                    if (salida <= dtpSalida.MaxDate && dtpSalida.Value.Date != salida)
                        dtpSalida.Value = salida;
                }
            }
            finally
            {
                _sincronizandoFiltros = false;
            }

            try
            {
                _cotizacionActual = null;
                int version = ++_versionCotizacion;

                if (_suiteSeleccionada == null)
                {
                    lblCotizacionHuesped.Text = ResumenCotizacionDefault;
                    return;
                }

                lblCotizacionHuesped.Text = "Recalculando cotización...";
                await CotizarSuiteAsync(_suiteSeleccionada, version);
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al recalcular la cotización: {ex.Message}");
            }
        }

        private void chkPagarAnticipo_CheckedChanged(object? sender, EventArgs e)
        {
            ActualizarEstadoAnticipo();
        }

        private void ActualizarEstadoAnticipo()
        {
            cboMetodo.Enabled = chkPagarAnticipo.Checked;
        }

        private async void btnBuscarSuites_Click(object? sender, EventArgs e)
        {
            try
            {
                await BuscarSuitesAsync(mostrarErrores: true);
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al consultar suites disponibles: {ex.Message}");
            }
        }

        private async void btnConfirmarReserva_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_app?.SesionActual?.ClienteId is not int clienteId || _resCtrl == null)
                {
                    MessageBox.Show("Su cuenta no tiene un perfil de huésped vinculado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (_suiteSeleccionada == null || _cotizacionActual == null)
                {
                    MessageBox.Show("Seleccione una suite de la lista y verifique su cotización primero.", "Falta selección", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                DateOnly entrada = DateOnly.FromDateTime(dtpEntrada.Value);
                DateOnly salida = DateOnly.FromDateTime(dtpSalida.Value);
                if (salida <= entrada)
                {
                    MessageBox.Show("La fecha de salida debe ser posterior a la fecha de entrada.", "Fechas inválidas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var req = new CrearReservacionRequestModel
                {
                    ClienteId = clienteId,
                    HabitacionId = _suiteSeleccionada.Id,
                    FechaInicio = entrada,
                    FechaFin = salida,
                    HoraLlegadaPactada = new TimeOnly(15, 0),
                    CantidadHuespedes = (int)numHuespedes.Value,
                    Observaciones = txtObsReserva.Text.Trim(),
                    ConfirmarConAnticipo = chkPagarAnticipo.Checked,
                    MontoAnticipoPagado = chkPagarAnticipo.Checked ? _cotizacionActual.MontoAnticipoRequerido : null,
                    MetodoPagoAnticipo = chkPagarAnticipo.Checked ? cboMetodo.SelectedItem?.ToString() : null,
                    ReferenciaPagoAnticipo = chkPagarAnticipo.Checked ? $"WEB-{DateTime.Now:HHmmss}" : null
                };

                var res = await _resCtrl.CrearAsync(req);
                if (IsDisposed)
                    return;

                if (!res.Success || res.Data == null)
                {
                    MessageBox.Show(
                        ObtenerMensajeError(res.Error, "No se pudo crear la reservación."),
                        "No se pudo reservar",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    await BuscarSuitesAsync(mostrarErrores: false);
                    return;
                }

                MessageBox.Show(
                    $"Reservación confirmada.\nCódigo: {res.Data.Codigo}\nEstado: {UiTheme.EtiquetaEstadoLegible(res.Data.Estado)}\nTotal: {res.Data.CostoTotal:C2}",
                    "Gracias por su reservación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                _suiteSeleccionada = null;
                _cotizacionActual = null;
                _versionCotizacion++;
                ActualizarSeleccionVisualTarjetas(null);
                lblCotizacionHuesped.Text = ResumenCotizacionDefault;
                txtObsReserva.Clear();
                tabHuesped.SelectedIndex = 1;

                await CargarMisReservasAsync(mostrarErrores: true);
                if (!IsDisposed)
                    await BuscarSuitesAsync(mostrarErrores: true);
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al confirmar la reservación: {ex.Message}");
            }
        }

        private async void dgvMisReservas_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (_resCtrl == null || e.RowIndex < 0)
                    return;

                if (dgvMisReservas.Rows[e.RowIndex].DataBoundItem is ReservacionModel r)
                {
                    var folio = await _resCtrl.ObtenerEstadoCuentaAsync(r.Id);
                    if (IsDisposed)
                        return;

                    if (folio.Success && folio.Data != null)
                    {
                        var f = folio.Data;
                        string lineaFactura = string.IsNullOrWhiteSpace(f.NumeroFacturaFinal)
                            ? string.Empty
                            : $" | Factura: {f.NumeroFacturaFinal}";
                        lblMiFolio.Text =
                            $"Reserva {f.Codigo} | Hab. {f.HabitacionNumero} | Estado: {UiTheme.EtiquetaEstadoLegible(f.Estado)}{lineaFactura}\r\n" +
                            $"Hospedaje: {f.CostoHospedaje:C2} | Restaurante: {f.TotalRestaurante:C2} | Total: {f.TotalGeneral:C2} | Pagado: {f.TotalPagado:C2} | Saldo: {f.SaldoPendiente:C2}";
                        dgvMisPagos.DataSource = f.Pagos;
                    }
                    else
                    {
                        MostrarErrorSiActivo(
                            ObtenerMensajeError(folio.Error, "No se pudo consultar el estado de cuenta de la reservación."),
                            "Mi folio");
                    }
                }
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al consultar su folio: {ex.Message}", "Mi folio");
            }
        }

        private async Task BuscarSuitesAsync(bool mostrarErrores)
        {
            if (_habCtrl == null)
                return;

            var entrada = DateOnly.FromDateTime(dtpEntrada.Value);
            var salida = DateOnly.FromDateTime(dtpSalida.Value);
            if (salida <= entrada)
            {
                if (mostrarErrores)
                    MostrarErrorSiActivo("La fecha de salida debe ser posterior a la fecha de entrada.", "Fechas");
                return;
            }

            var res = await _habCtrl.BuscarDisponiblesAsync(entrada, salida, (int)numHuespedes.Value);
            if (IsDisposed)
                return;

            if (!res.Success || res.Data == null)
            {
                if (mostrarErrores)
                {
                    MostrarErrorSiActivo(
                        ObtenerMensajeError(res.Error, "No se pudieron consultar las suites disponibles."),
                        "Disponibilidad");
                }
                return;
            }

            if (_suiteSeleccionada != null && !res.Data.Any(h => h.Id == _suiteSeleccionada.Id))
            {
                _suiteSeleccionada = null;
                _cotizacionActual = null;
                _versionCotizacion++;
                lblCotizacionHuesped.Text = ResumenCotizacionDefault;
            }

            RenderizarSuites(res.Data);
        }

        private void RenderizarSuites(List<HabitacionModel> suites)
        {
            _tarjetasSuites.Clear();
            UiTheme.LimpiarControlesConDispose(flpSuites);

            flpSuites.SuspendLayout();
            try
            {
                foreach (var h in suites)
                {
                    bool seleccionada = _suiteSeleccionada?.Id == h.Id;
                    Image fotoSuite = ImagenPlatilloHelper.ObtenerFotoSuite(
                        h.TipoHabitacionNombre, h.Numero, h.TieneVistaMar, h.TieneJacuzzi);

                    var card = new Panel
                    {
                        Width = 286,
                        Height = 308,
                        BackColor = Color.White,
                        Margin = new Padding(6)
                    };
                    UiTheme.EstilizarPanelTarjeta(card, seleccionada);

                    var pnlFoto = new Panel
                    {
                        Location = new Point(1, 1),
                        Size = new Size(284, 140),
                        BackColor = UiTheme.SuperficieLino
                    };
                    UiTheme.HabilitarDoubleBuffer(pnlFoto);
                    pnlFoto.Paint += (_, pe) =>
                    {
                        if (IsDisposed) return;

                        var g = pe.Graphics;
                        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                        var rect = new Rectangle(0, 0, pnlFoto.Width, pnlFoto.Height);
                        UiTheme.DibujarImagenCover(g, fotoSuite, rect, radioSuperior: 9f);

                        var gradRect = new Rectangle(0, pnlFoto.Height - 54, pnlFoto.Width, 54);
                        using var scrim = new System.Drawing.Drawing2D.LinearGradientBrush(
                            gradRect, Color.FromArgb(0, 18, 28, 24), Color.FromArgb(165, 18, 28, 24), 90f);
                        scrim.WrapMode = System.Drawing.Drawing2D.WrapMode.TileFlipXY;
                        g.FillRectangle(scrim, gradRect);

                        string tagHab = $"Hab. {h.Numero} · Piso {h.Piso}";
                        var szTag = TextRenderer.MeasureText(tagHab, _fontCardTag);
                        var tagRect = new RectangleF(10, 10, szTag.Width + 14, 22);
                        using var tagPath = UiTheme.CrearRutaRedondeada(tagRect, 11f);
                        using var tagBg = new SolidBrush(Color.FromArgb(185, 22, 37, 32));
                        g.FillPath(tagBg, tagPath);
                        TextRenderer.DrawText(g, tagHab, _fontCardTag, Rectangle.Round(tagRect), Color.White,
                            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                        string tagPrecio = $"${h.PrecioBasePorNoche:N0} / noche";
                        var szP = TextRenderer.MeasureText(tagPrecio, _fontCardPrecio);
                        var pRect = new RectangleF(pnlFoto.Width - szP.Width - 22, pnlFoto.Height - 32, szP.Width + 14, 24);
                        using var pPath = UiTheme.CrearRutaRedondeada(pRect, 12f);
                        using var pBg = new SolidBrush(Color.FromArgb(242, 255, 255, 255));
                        g.FillPath(pBg, pPath);
                        TextRenderer.DrawText(g, tagPrecio, _fontCardPrecio, Rectangle.Round(pRect), UiTheme.TextoOscuro,
                            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    };

                    var lblTipo = new Label
                    {
                        Text = h.TipoHabitacionNombre ?? $"Habitación {h.Numero}",
                        Font = _fontCardTipo,
                        ForeColor = UiTheme.TextoOscuro,
                        Location = new Point(14, 152),
                        Size = new Size(258, 24),
                        AutoEllipsis = true
                    };
                    var lblCap = new Label
                    {
                        Text = $"Hasta {h.CapacidadAdultos} adultos · {h.CapacidadNinos} niños",
                        ForeColor = UiTheme.TextoSuave,
                        Font = _fontCardCap,
                        Location = new Point(14, 179),
                        Size = new Size(258, 20),
                        AutoEllipsis = true
                    };

                    var amenidades = new List<string>();
                    if (h.TieneVistaMar) amenidades.Add("Vista al mar");
                    if (h.TieneJacuzzi) amenidades.Add("Jacuzzi");
                    if (h.TieneWifi6) amenidades.Add("Wi-Fi 6");
                    if (h.TieneFrigobar) amenidades.Add("Frigobar");

                    var lblAmen = new Label
                    {
                        Text = amenidades.Count > 0 ? string.Join(" · ", amenidades) : "Comodidades esenciales",
                        ForeColor = UiTheme.Primario,
                        Font = _fontCardAmen,
                        Location = new Point(14, 203),
                        Size = new Size(258, 34),
                        AutoEllipsis = true
                    };

                    var btnSel = new Button
                    {
                        Text = seleccionada ? "Suite seleccionada" : "Cotizar y seleccionar",
                        Location = new Point(14, 252),
                        Size = new Size(258, 38)
                    };
                    AplicarEstiloBotonTarjeta(btnSel, seleccionada);
                    btnSel.Click += async (_, _) =>
                    {
                        try
                        {
                            await SeleccionarSuiteAsync(h);
                        }
                        catch (Exception ex)
                        {
                            MostrarErrorSiActivo($"Error al cotizar la suite seleccionada: {ex.Message}");
                        }
                    };

                    card.Controls.AddRange([btnSel, lblAmen, lblCap, lblTipo, pnlFoto]);
                    _tarjetasSuites[h.Id] = (card, btnSel);
                    flpSuites.Controls.Add(card);
                }
            }
            finally
            {
                flpSuites.ResumeLayout(true);
            }
        }

        private void ActualizarSeleccionVisualTarjetas(int? suiteIdSeleccionada)
        {
            foreach (var (id, par) in _tarjetasSuites)
            {
                if (par.Card.IsDisposed || par.BtnSeleccionar.IsDisposed)
                    continue;

                bool sel = suiteIdSeleccionada.HasValue && id == suiteIdSeleccionada.Value;
                UiTheme.EstilizarPanelTarjeta(par.Card, sel);
                AplicarEstiloBotonTarjeta(par.BtnSeleccionar, sel);
            }
        }

        private static void AplicarEstiloBotonTarjeta(Button btn, bool seleccionada)
        {
            btn.Text = seleccionada ? "Suite seleccionada" : "Cotizar y seleccionar";
            btn.Tag = null;
            if (seleccionada)
                UiTheme.EstilizarBotonPrimario(btn, IconKind.CheckCircle);
            else
                UiTheme.EstilizarBotonSecundario(btn);
        }

        private async Task SeleccionarSuiteAsync(HabitacionModel h)
        {
            _suiteSeleccionada = h;
            _cotizacionActual = null;
            ActualizarSeleccionVisualTarjetas(h.Id);

            int version = ++_versionCotizacion;
            lblCotizacionHuesped.Text = "Calculando cotización...";
            await CotizarSuiteAsync(h, version);
        }

        private async Task CotizarSuiteAsync(HabitacionModel h, int version)
        {
            if (_app?.SesionActual == null || _resCtrl == null)
                return;

            var res = await _resCtrl.CotizarAsync(new CotizacionRequestModel
            {
                HabitacionId = h.Id,
                ClienteId = _app.SesionActual.ClienteId,
                FechaInicio = DateOnly.FromDateTime(dtpEntrada.Value),
                FechaFin = DateOnly.FromDateTime(dtpSalida.Value),
                CantidadHuespedes = (int)numHuespedes.Value
            });

            if (IsDisposed || version != _versionCotizacion)
                return;

            if (!res.Success || res.Data == null)
            {
                _cotizacionActual = null;
                lblCotizacionHuesped.Text = ObtenerMensajeError(res.Error, "No se pudo calcular la cotización.");
                return;
            }

            _cotizacionActual = res.Data;
            AplicarResumenCotizacion(res.Data);
        }

        private void AplicarResumenCotizacion(CotizacionResponseModel c)
        {
            decimal pctIva = c.PorcentajeIva > 0m ? c.PorcentajeIva * 100m : 13m;
            var lineas = new List<string>
            {
                $"Suite {c.HabitacionNumero} ({c.TipoHabitacion})",
                $"Noches: {c.Noches} x {c.TarifaBasePorNoche:C2} = {c.SubtotalHospedaje:C2}",
                $"Temporada: +{c.RecargoTemporada:C2}"
            };

            if (c.RecargoPersonasExtra > 0m)
                lineas.Add($"Personas extra: +{c.RecargoPersonasExtra:C2}");

            lineas.Add($"Desc. cliente frecuente: -{c.DescuentoCliente:C2}");
            lineas.Add($"IVA ({pctIva:0.##}%): {c.Impuestos:C2}");
            lineas.Add($"TOTAL: {c.CostoTotal:C2}");
            lineas.Add($"Anticipo requerido (30%): {c.MontoAnticipoRequerido:C2}");

            lblCotizacionHuesped.Text = string.Join("\r\n", lineas);
        }

        private async Task CargarMisReservasAsync(bool mostrarErrores)
        {
            if (_app?.SesionActual?.ClienteId is not int clienteId || _resCtrl == null)
                return;

            var res = await _resCtrl.BuscarAsync(clienteId: clienteId);
            if (IsDisposed)
                return;

            if (res.Success && res.Data != null)
            {
                dgvMisReservas.DataSource = res.Data;
            }
            else if (mostrarErrores)
            {
                MostrarErrorSiActivo(
                    ObtenerMensajeError(res.Error, "No se pudieron consultar sus reservaciones."),
                    "Mis reservaciones");
            }
        }

        private static string ObtenerMensajeError(string? error, string respaldo) =>
            string.IsNullOrWhiteSpace(error) ? respaldo : error;

        private void MostrarErrorSiActivo(string mensaje, string titulo = "Portal del huésped")
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            MessageBox.Show(this, mensaje, titulo, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
