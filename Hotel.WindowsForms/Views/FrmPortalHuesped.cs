using Hotel.WindowsForms.Controllers;
using Hotel.WindowsForms.Helpers;
using Hotel.WindowsForms.Models;

namespace Hotel.WindowsForms.Views
{
    public partial class FrmPortalHuesped : Form
    {
        private const string ResumenCotizacionDefault =
            "Seleccione una suite para ver el desglose de tarifa e impuestos.";
        private const string ResumenMiFolioDefault =
            "Seleccione una de sus reservaciones para ver su estado de cuenta y pagos.";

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
        private int? _suiteVisualSeleccionadaId;
        private CotizacionResponseModel? _cotizacionActual;
        private int? _reservaFolioId;
        private int _versionFolio;
        private bool _sincronizandoFiltros;
        private int _versionCotizacion;
        private bool _confirmandoReserva;
        private bool _suscritoTiempoReal;
        private bool _refrescoEnCurso;
        private bool _refrescoPendiente;

        internal CotizacionResponseModel? CotizacionActual => _cotizacionActual;
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        internal Action<string, string, MessageBoxIcon>? NotificarUsuarioOverride { get; set; }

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
                ("SaldoPendiente", "Saldo", 14, 102, "C2"));
            UiTheme.ConfigurarColumnas(dgvMisPagos,
                ("FechaPago", "Fecha", 26, 120, null),
                ("Monto", "Monto", 18, 102, "C2"),
                ("MetodoPago", "Método", 24, 110, null),
                ("TipoComprobante", "Tipo", 14, 70, null),
                ("NumeroComprobante", "Comprobante", 18, 100, null));
            dgvMisPagos.CellFormatting += GridMisPagos_CellFormatting;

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
            if (_confirmandoReserva)
                return;

            _confirmandoReserva = true;
            btnConfirmarReserva.Enabled = false;
            try
            {
                if (_app?.SesionActual?.ClienteId is not int clienteId || _resCtrl == null)
                {
                    NotificarUsuario("Su cuenta no tiene un perfil de huésped vinculado.", "Aviso", MessageBoxIcon.Warning);
                    return;
                }

                var suite = _suiteSeleccionada;
                var cotizacion = _cotizacionActual;
                if (suite == null || cotizacion == null || !cotizacion.Disponible)
                {
                    NotificarUsuario("Seleccione una suite disponible de la lista y verifique su cotización primero.", "Falta selección", MessageBoxIcon.Information);
                    return;
                }

                DateOnly entrada = DateOnly.FromDateTime(dtpEntrada.Value);
                DateOnly salida = DateOnly.FromDateTime(dtpSalida.Value);
                if (salida <= entrada)
                {
                    NotificarUsuario("La fecha de salida debe ser posterior a la fecha de entrada.", "Fechas inválidas", MessageBoxIcon.Warning);
                    return;
                }

                var req = new CrearReservacionRequestModel
                {
                    ClienteId = clienteId,
                    HabitacionId = suite.Id,
                    FechaInicio = entrada,
                    FechaFin = salida,
                    HoraLlegadaPactada = new TimeOnly(15, 0),
                    CantidadHuespedes = (int)numHuespedes.Value,
                    Observaciones = txtObsReserva.Text.Trim(),
                    ConfirmarConAnticipo = chkPagarAnticipo.Checked,
                    MontoAnticipoPagado = chkPagarAnticipo.Checked ? cotizacion.MontoAnticipoRequerido : null,
                    MetodoPagoAnticipo = chkPagarAnticipo.Checked ? cboMetodo.SelectedItem?.ToString() : null,
                    ReferenciaPagoAnticipo = chkPagarAnticipo.Checked ? $"WEB-{DateTime.Now:HHmmss}" : null
                };

                var res = await _resCtrl.CrearAsync(req);
                if (IsDisposed)
                    return;

                if (!res.Success || res.Data == null)
                {
                    NotificarUsuario(
                        ObtenerMensajeError(res.Error, "No se pudo crear la reservación."),
                        "No se pudo reservar",
                        MessageBoxIcon.Warning);
                    await BuscarSuitesAsync(mostrarErrores: false);
                    return;
                }

                NotificarUsuario(
                    $"Reservación confirmada.\nCódigo: {res.Data.Codigo}\nEstado: {UiTheme.EtiquetaEstadoLegible(res.Data.Estado)}\nTotal: {res.Data.CostoTotal:C2}",
                    "Gracias por su reservación",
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
            finally
            {
                _confirmandoReserva = false;
                if (!IsDisposed)
                    btnConfirmarReserva.Enabled = true;
            }
        }

        private async void dgvMisReservas_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (_resCtrl == null || e.RowIndex < 0)
                    return;

                if (dgvMisReservas.Rows[e.RowIndex].DataBoundItem is ReservacionModel r)
                    await CargarFolioReservaAsync(r.Id, mostrarErrores: true);
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al consultar su folio: {ex.Message}", "Mi folio");
            }
        }

        private async Task CargarFolioReservaAsync(int reservacionId, bool mostrarErrores)
        {
            if (_resCtrl == null)
                return;

            _reservaFolioId = reservacionId;
            int version = ++_versionFolio;

            var folio = await _resCtrl.ObtenerEstadoCuentaAsync(reservacionId);
            if (IsDisposed || version != _versionFolio)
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
            else if (mostrarErrores)
            {
                MostrarErrorSiActivo(
                    ObtenerMensajeError(folio.Error, "No se pudo consultar el estado de cuenta de la reservación."),
                    "Mi folio");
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
            _suiteVisualSeleccionadaId = _suiteSeleccionada?.Id;
            UiTheme.LimpiarControlesConDispose(flpSuites);

            int cardW = LogicalToDeviceUnits(286);
            int cardH = LogicalToDeviceUnits(308);
            int cardMargin = LogicalToDeviceUnits(6);
            int fotoH = LogicalToDeviceUnits(140);
            int padX = LogicalToDeviceUnits(14);
            int contentW = cardW - (padX * 2);
            int yTipo = fotoH + LogicalToDeviceUnits(12);
            int hTipo = LogicalToDeviceUnits(24);
            int yCap = yTipo + hTipo + LogicalToDeviceUnits(3);
            int hCap = LogicalToDeviceUnits(20);
            int yAmen = yCap + hCap + LogicalToDeviceUnits(4);
            int hAmen = LogicalToDeviceUnits(34);
            int yBtn = yAmen + hAmen + LogicalToDeviceUnits(15);
            int hBtn = LogicalToDeviceUnits(38);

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
                        Width = cardW,
                        Height = cardH,
                        BackColor = Color.White,
                        Margin = new Padding(cardMargin)
                    };
                    UiTheme.EstilizarPanelTarjeta(card, seleccionada);

                    var pnlFoto = new Panel
                    {
                        Location = new Point(1, 1),
                        Size = new Size(cardW - 2, fotoH),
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

                        int gradH = LogicalToDeviceUnits(54);
                        var gradRect = new Rectangle(0, pnlFoto.Height - gradH, pnlFoto.Width, gradH);
                        using var scrim = new System.Drawing.Drawing2D.LinearGradientBrush(
                            gradRect, Color.FromArgb(0, 18, 28, 24), Color.FromArgb(165, 18, 28, 24), 90f);
                        scrim.WrapMode = System.Drawing.Drawing2D.WrapMode.TileFlipXY;
                        g.FillRectangle(scrim, gradRect);

                        string tagHab = $"Hab. {h.Numero} · Piso {h.Piso}";
                        var szTag = TextRenderer.MeasureText(tagHab, _fontCardTag);
                        int tagPad = LogicalToDeviceUnits(10);
                        int tagH = LogicalToDeviceUnits(22);
                        var tagRect = new RectangleF(tagPad, tagPad, szTag.Width + LogicalToDeviceUnits(14), tagH);
                        using var tagPath = UiTheme.CrearRutaRedondeada(tagRect, tagH / 2f);
                        using var tagBg = new SolidBrush(Color.FromArgb(185, 22, 37, 32));
                        g.FillPath(tagBg, tagPath);
                        TextRenderer.DrawText(g, tagHab, _fontCardTag, Rectangle.Round(tagRect), Color.White,
                            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                        string tagPrecio = $"{h.PrecioBasePorNoche:C2} / noche";
                        var szP = TextRenderer.MeasureText(tagPrecio, _fontCardPrecio);
                        int pH = LogicalToDeviceUnits(24);
                        int pW = szP.Width + LogicalToDeviceUnits(14);
                        var pRect = new RectangleF(
                            pnlFoto.Width - pW - LogicalToDeviceUnits(10),
                            pnlFoto.Height - pH - LogicalToDeviceUnits(8),
                            pW,
                            pH);
                        using var pPath = UiTheme.CrearRutaRedondeada(pRect, pH / 2f);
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
                        Location = new Point(padX, yTipo),
                        Size = new Size(contentW, hTipo),
                        AutoEllipsis = true
                    };
                    var lblCap = new Label
                    {
                        Text = $"Hasta {h.CapacidadAdultos} adultos · {h.CapacidadNinos} niños",
                        ForeColor = UiTheme.TextoSuave,
                        Font = _fontCardCap,
                        Location = new Point(padX, yCap),
                        Size = new Size(contentW, hCap),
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
                        Location = new Point(padX, yAmen),
                        Size = new Size(contentW, hAmen),
                        AutoEllipsis = true
                    };

                    var btnSel = new Button
                    {
                        Text = seleccionada ? "Suite seleccionada" : "Cotizar y seleccionar",
                        Location = new Point(padX, yBtn),
                        Size = new Size(contentW, hBtn)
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
            if (_suiteVisualSeleccionadaId == suiteIdSeleccionada)
                return;

            if (_suiteVisualSeleccionadaId.HasValue &&
                _tarjetasSuites.TryGetValue(_suiteVisualSeleccionadaId.Value, out var anterior) &&
                !anterior.Card.IsDisposed && !anterior.BtnSeleccionar.IsDisposed)
            {
                UiTheme.EstilizarPanelTarjeta(anterior.Card, false);
                AplicarEstiloBotonTarjeta(anterior.BtnSeleccionar, false);
            }

            if (suiteIdSeleccionada.HasValue &&
                _tarjetasSuites.TryGetValue(suiteIdSeleccionada.Value, out var actual) &&
                !actual.Card.IsDisposed && !actual.BtnSeleccionar.IsDisposed)
            {
                UiTheme.EstilizarPanelTarjeta(actual.Card, true);
                AplicarEstiloBotonTarjeta(actual.BtnSeleccionar, true);
            }

            _suiteVisualSeleccionadaId = suiteIdSeleccionada;
        }

        private static void AplicarEstiloBotonTarjeta(Button btn, bool seleccionada)
        {
            btn.Text = seleccionada ? "Suite seleccionada" : "Cotizar y seleccionar";
            if (seleccionada)
                UiTheme.EstilizarBotonPrimario(btn, IconKind.CheckCircle);
            else
                UiTheme.EstilizarBotonSecundario(btn);
        }

        internal async Task SeleccionarSuiteAsync(HabitacionModel h)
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

            if (!res.Data.Disponible)
            {
                _cotizacionActual = null;
                string detalle = string.IsNullOrWhiteSpace(res.Data.MensajeDisponibilidad)
                    ? "La suite no se encuentra disponible para las fechas seleccionadas."
                    : res.Data.MensajeDisponibilidad;
                lblCotizacionHuesped.Text = $"Habitación no disponible para estas fechas: {detalle}";
                return;
            }

            _cotizacionActual = res.Data;
            AplicarResumenCotizacion(res.Data);
        }

        private void AplicarResumenCotizacion(CotizacionResponseModel c)
        {
            decimal pctIva = Math.Max(0m, c.PorcentajeIva) * 100m;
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

                if (_reservaFolioId.HasValue)
                {
                    if (res.Data.Any(r => r.Id == _reservaFolioId.Value))
                    {
                        await CargarFolioReservaAsync(_reservaFolioId.Value, mostrarErrores: false);
                    }
                    else
                    {
                        _reservaFolioId = null;
                        _versionFolio++;
                        dgvMisPagos.DataSource = null;
                        lblMiFolio.Text = ResumenMiFolioDefault;
                    }
                }
            }
            else if (mostrarErrores)
            {
                MostrarErrorSiActivo(
                    ObtenerMensajeError(res.Error, "No se pudieron consultar sus reservaciones."),
                    "Mis reservaciones");
            }
        }

        private static void GridMisPagos_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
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

        private static string ObtenerMensajeError(string? error, string respaldo) =>
            string.IsNullOrWhiteSpace(error) ? respaldo : error;

        private void MostrarErrorSiActivo(string mensaje, string titulo = "Portal del huésped")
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
