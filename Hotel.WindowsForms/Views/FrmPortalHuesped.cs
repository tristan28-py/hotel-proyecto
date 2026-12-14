using Hotel.WindowsForms.Controllers;
using Hotel.WindowsForms.Helpers;
using Hotel.WindowsForms.Models;

namespace Hotel.WindowsForms.Views
{
    public partial class FrmPortalHuesped : Form
    {
        private const string ResumenCotizacionDefault =
            "Aún no ha seleccionado una suite.\r\n\r\n" +
            "← En el Paso 2, pulse «Elegir esta suite» para ver su desglose con impuestos y habilitar la confirmación.";
        private const string ResumenMiFolioDefault =
            "Estado de cuenta de su estadía\r\n" +
            "Seleccione una reservación en la tabla superior para revisar hospedaje, consumos de restaurante y pagos.";

        private readonly HotelAppContext? _app;
        private readonly HabitacionesMvcController? _habCtrl;
        private readonly ReservacionesMvcController? _resCtrl;
        private readonly Dictionary<int, (Panel Card, Button BtnSeleccionar)> _tarjetasSuites = new();

        private readonly Font _fontAnclaPortal = new("Georgia", 14.5f, FontStyle.Regular);
        private readonly Font _fontCardTag = new("Segoe UI", 8f, FontStyle.Bold);
        private readonly Font _fontCardPrecio = new("Segoe UI", 8.75f, FontStyle.Bold);
        private readonly Font _fontCardTipo = new("Segoe UI", 10.5f, FontStyle.Bold);
        private readonly Font _fontCardCap = new("Segoe UI", 8.75f);
        private readonly Font _fontCardAmen = new("Segoe UI", 8.5f);
        private readonly Label _lblAnclaPortal;
        private readonly Label _lblPaso1Fechas;
        private readonly Label _lblPaso2Suites;
        private readonly Label _lblObsTitulo;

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
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        internal Func<HabitacionModel, (bool Confirmado, DateTime Entrada, DateTime Salida, int Huespedes)>? SolicitarFechasModalOverride { get; set; }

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
            UiTheme.ConfigurarFormatoMetodoPago(cboMetodo);
            UiTheme.ConfigurarBarraFiltros(pnlFiltroFechas);

            // Encabezado ancla único en Georgia para toda la vista del portal del huésped
            _lblAnclaPortal = new Label
            {
                Name = "lblAnclaPortal",
                Text = "Reserve su estadía frente al mar",
                Font = _fontAnclaPortal,
                ForeColor = UiTheme.AccionPrimaria,
                BackColor = UiTheme.SuperficieBase,
                Dock = DockStyle.Top,
                Height = LogicalToDeviceUnits(34),
                Padding = new Padding(LogicalToDeviceUnits(4), LogicalToDeviceUnits(2), 0, LogicalToDeviceUnits(4)),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };
            tabExplorar.Controls.Add(_lblAnclaPortal);
            // En DockStyle.Top el índice mayor se acopla primero arriba: _lblAnclaPortal arriba, pnlFiltroFechas debajo, splitExplorar Fill
            tabExplorar.Controls.SetChildIndex(splitExplorar, 0);
            tabExplorar.Controls.SetChildIndex(pnlFiltroFechas, 1);
            tabExplorar.Controls.SetChildIndex(_lblAnclaPortal, 2);

            // Paso 1: Barra de fechas limpia e integrada
            _lblPaso1Fechas = new Label
            {
                Name = "lblPaso1Fechas",
                Text = "Paso 1: Elija sus fechas",
                Font = UiTheme.FuenteCuerpoFuerte,
                ForeColor = UiTheme.AccionPrimaria,
                AutoSize = true,
                Margin = new Padding(0, LogicalToDeviceUnits(8), LogicalToDeviceUnits(10), LogicalToDeviceUnits(4))
            };
            pnlFiltroFechas.Controls.Add(_lblPaso1Fechas);
            pnlFiltroFechas.Controls.SetChildIndex(_lblPaso1Fechas, 0);

            // Paso 2: Encabezado guía sobre la galería de suites (fuera de flpSuites para preservar contratos de tarjetas)
            _lblPaso2Suites = new Label
            {
                Name = "lblPaso2Suites",
                Text = "Paso 2: Seleccione su suite",
                Font = UiTheme.FuenteSeccion,
                ForeColor = UiTheme.TextoPrimario,
                BackColor = UiTheme.SuperficieBase,
                Dock = DockStyle.Top,
                Height = LogicalToDeviceUnits(28),
                Padding = new Padding(LogicalToDeviceUnits(6), LogicalToDeviceUnits(4), 0, LogicalToDeviceUnits(2)),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };
            splitExplorar.Panel1.Controls.Add(_lblPaso2Suites);
            splitExplorar.Panel1.Controls.SetChildIndex(flpSuites, 0);
            splitExplorar.Panel1.Controls.SetChildIndex(_lblPaso2Suites, 1);

            // Paso 3: Resumen limpio con revelación progresiva y un único CTA primario en pantalla
            lblTituloResumen.Font = UiTheme.FuenteSeccion;
            lblTituloResumen.ForeColor = UiTheme.TextoPrimario;
            lblTituloResumen.Text = "Paso 3: Confirme su estadía";

            _lblObsTitulo = new Label
            {
                Name = "lblObsTitulo",
                Text = "Solicitudes especiales (opcional):",
                Font = UiTheme.FuenteMetaFuerte,
                ForeColor = UiTheme.TextoSecundario,
                AutoSize = true,
                Location = new Point(LogicalToDeviceUnits(16), LogicalToDeviceUnits(334))
            };
            pnlReservaResumen.Controls.Add(_lblObsTitulo);

            UiTheme.EstilizarBloqueResumen(lblCotizacionHuesped);
            UiTheme.EstilizarBloqueResumen(lblMiFolio);
            lblMiFolio.Height = LogicalToDeviceUnits(88);
            lblMiFolio.Text = ResumenMiFolioDefault;

            tabExplorar.Text = "Explorar suites";
            tabMisReservas.Text = "Mis reservaciones";
            btnBuscarSuites.Text = "Actualizar disponibilidad";
            UiTheme.EstilizarBotonSecundario(btnBuscarSuites, IconKind.Compass);
            UiTheme.EstilizarBotonPrimario(btnConfirmarReserva, IconKind.CheckCircle);
            btnConfirmarReserva.Text = "Confirmar reservación";
            RestablecerPanelPaso3Vacio();

            Resize += (_, _) => AjustarSplits();
            splitExplorar.SizeChanged += (_, _) => AjustarSplitExplorar();
            splitMisReservas.SizeChanged += (_, _) => AjustarSplitMisReservas();
            pnlReservaResumen.Resize += (_, _) => AjustarGeometriaResumenPaso3();
            Disposed += (_, _) =>
            {
                DesuscribirTiempoReal();
                _tarjetasSuites.Clear();
                _fontAnclaPortal.Dispose();
                _fontCardTag.Dispose();
                _fontCardPrecio.Dispose();
                _fontCardTipo.Dispose();
                _fontCardCap.Dispose();
                _fontCardAmen.Dispose();
            };

            AjustarSplits();
            AjustarGeometriaResumenPaso3();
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
                    RestablecerPanelPaso3Vacio();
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

                bool esEnEspera = string.Equals(res.Data.Estado, "Confirmada", StringComparison.OrdinalIgnoreCase);
                string tituloConfirmacion = esEnEspera
                    ? "Reservación en espera de llegada"
                    : "Reservación pendiente de anticipo";
                string cuerpoConfirmacion = esEnEspera
                    ? $"¡Reservación registrada y en espera de su llegada!\n\nCódigo: {res.Data.Codigo}\nEstado: {UiTheme.EtiquetaEstadoLegible(res.Data.Estado)}\nTotal: {res.Data.CostoTotal:C2}\n\nCuando llegue al hotel, Recepción activará su estadía y se habilitarán automáticamente los pedidos de restaurante y servicio a la habitación."
                    : $"¡Reservación registrada!\n\nCódigo: {res.Data.Codigo}\nEstado: {UiTheme.EtiquetaEstadoLegible(res.Data.Estado)}\nTotal: {res.Data.CostoTotal:C2}\n\nRealice el pago del anticipo en Recepción para apartar su habitación y activar su llegada.";

                NotificarUsuario(cuerpoConfirmacion, tituloConfirmacion, MessageBoxIcon.Information);

                _suiteSeleccionada = null;
                _cotizacionActual = null;
                _versionCotizacion++;
                ActualizarSeleccionVisualTarjetas(null);
                RestablecerPanelPaso3Vacio();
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
                string textoFactura = string.IsNullOrWhiteSpace(f.NumeroFacturaFinal)
                    ? string.Empty
                    : $"  ·  Factura {f.NumeroFacturaFinal}";
                lblMiFolio.Text =
                    $"Reservación {f.Codigo}  ·  Suite {f.HabitacionNumero}  ·  Estado: {UiTheme.EtiquetaEstadoLegible(f.Estado)}{textoFactura}\r\n" +
                    $"Hospedaje: {f.CostoHospedaje:C2}    Restaurante: {f.TotalRestaurante:C2}    Total estadía: {f.TotalGeneral:C2}\r\n" +
                    $"Total abonado: {f.TotalPagado:C2}    Saldo pendiente: {f.SaldoPendiente:C2}";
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
                RestablecerPanelPaso3Vacio();
            }

            RenderizarSuites(res.Data);
        }

        private void RenderizarSuites(List<HabitacionModel> suites)
        {
            _tarjetasSuites.Clear();
            _suiteVisualSeleccionadaId = _suiteSeleccionada?.Id;
            UiTheme.LimpiarControlesConDispose(flpSuites);

            int cardW = LogicalToDeviceUnits(288);
            int cardH = LogicalToDeviceUnits(314);
            int cardMargin = LogicalToDeviceUnits(8);
            int fotoH = LogicalToDeviceUnits(140);
            int padX = LogicalToDeviceUnits(16);
            int contentW = cardW - (padX * 2);
            int yTipo = fotoH + LogicalToDeviceUnits(12);
            int hTipo = LogicalToDeviceUnits(22);
            int yCap = yTipo + hTipo + LogicalToDeviceUnits(4);
            int hCap = LogicalToDeviceUnits(19);
            int yAmen = yCap + hCap + LogicalToDeviceUnits(4);
            int hAmen = LogicalToDeviceUnits(34);
            int yBtn = yAmen + hAmen + LogicalToDeviceUnits(16);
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
                        BackColor = seleccionada ? UiTheme.SuperficieSeleccion : UiTheme.SuperficieElevada,
                        Margin = new Padding(cardMargin)
                    };
                    UiTheme.EstilizarPanelTarjeta(card, seleccionada);
                    card.BackColor = seleccionada ? UiTheme.SuperficieSeleccion : UiTheme.SuperficieElevada;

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
                        ForeColor = UiTheme.TextoSecundario,
                        Font = _fontCardAmen,
                        Location = new Point(padX, yAmen),
                        Size = new Size(contentW, hAmen),
                        AutoEllipsis = true
                    };

                    var btnSel = new Button
                    {
                        Text = seleccionada ? "Suite seleccionada ✓" : "Elegir esta suite",
                        Location = new Point(padX, yBtn),
                        Size = new Size(contentW, hBtn)
                    };
                    AplicarEstiloBotonTarjeta(btnSel, seleccionada);
                    btnSel.Click += async (_, _) =>
                    {
                        try
                        {
                            // Si el huésped ya indicó fechas y ocupación válidas en el Paso 1, cotizar directo sin modal redundante
                            bool requiereModal = SolicitarFechasModalOverride != null || !ParametrosBarraSonValidosParaSuite(h);
                            if (requiereModal && !SolicitarFechasEstadia(h))
                                return;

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
                anterior.Card.BackColor = UiTheme.SuperficieElevada;
                AplicarEstiloBotonTarjeta(anterior.BtnSeleccionar, false);
            }

            if (suiteIdSeleccionada.HasValue &&
                _tarjetasSuites.TryGetValue(suiteIdSeleccionada.Value, out var actual) &&
                !actual.Card.IsDisposed && !actual.BtnSeleccionar.IsDisposed)
            {
                UiTheme.EstilizarPanelTarjeta(actual.Card, true);
                actual.Card.BackColor = UiTheme.SuperficieSeleccion;
                AplicarEstiloBotonTarjeta(actual.BtnSeleccionar, true);
            }

            _suiteVisualSeleccionadaId = suiteIdSeleccionada;
        }

        private static void AplicarEstiloBotonTarjeta(Button btn, bool seleccionada)
        {
            btn.Text = seleccionada ? "Suite seleccionada ✓" : "Elegir esta suite";
            // Mantener botones de tarjeta como secundarios para que «Confirmar reservación» sea el único CTA primario
            UiTheme.EstilizarBotonSecundario(btn, seleccionada ? IconKind.CheckCircle : IconKind.None);
        }

        private bool ParametrosBarraSonValidosParaSuite(HabitacionModel suite)
        {
            int capMax = Math.Max(1, suite.CapacidadAdultos + suite.CapacidadNinos);
            DateTime entrada = dtpEntrada.Value.Date;
            DateTime salida = dtpSalida.Value.Date;
            int huespedes = (int)numHuespedes.Value;
            return entrada >= DateTime.Today && salida > entrada && huespedes >= 1 && huespedes <= capMax;
        }

        private void RestablecerPanelPaso3Vacio()
        {
            lblCotizacionHuesped.Text = ResumenCotizacionDefault;
            EstablecerVisibilidadDetallePaso3(mostrarControlesConfirmacion: false);
        }

        private void EstablecerVisibilidadDetallePaso3(bool mostrarControlesConfirmacion)
        {
            chkPagarAnticipo.Visible = mostrarControlesConfirmacion;
            lblMetodo.Visible = mostrarControlesConfirmacion;
            cboMetodo.Visible = mostrarControlesConfirmacion;
            _lblObsTitulo.Visible = mostrarControlesConfirmacion;
            txtObsReserva.Visible = mostrarControlesConfirmacion;
            if (!_confirmandoReserva)
                btnConfirmarReserva.Enabled = mostrarControlesConfirmacion;
            AjustarGeometriaResumenPaso3();
        }

        private void AjustarGeometriaResumenPaso3()
        {
            if (IsDisposed || pnlReservaResumen.IsDisposed)
                return;

            int pad = LogicalToDeviceUnits(16);
            int anchoUtil = Math.Max(LogicalToDeviceUnits(220), pnlReservaResumen.ClientSize.Width - pad * 2);

            pnlReservaResumen.SuspendLayout();
            try
            {
                lblTituloResumen.Location = new Point(pad, LogicalToDeviceUnits(14));
                lblCotizacionHuesped.Location = new Point(pad, LogicalToDeviceUnits(46));
                lblCotizacionHuesped.Size = new Size(anchoUtil, LogicalToDeviceUnits(194));

                if (chkPagarAnticipo.Visible)
                {
                    int yChk = lblCotizacionHuesped.Bottom + LogicalToDeviceUnits(14);
                    chkPagarAnticipo.Location = new Point(pad, yChk);

                    int yMetodo = chkPagarAnticipo.Bottom + LogicalToDeviceUnits(10);
                    lblMetodo.Location = new Point(pad, yMetodo + LogicalToDeviceUnits(4));
                    int xCombo = pad + LogicalToDeviceUnits(92);
                    cboMetodo.SetBounds(xCombo, yMetodo, Math.Max(LogicalToDeviceUnits(110), anchoUtil - LogicalToDeviceUnits(92)), cboMetodo.Height);

                    int yObsLbl = cboMetodo.Bottom + LogicalToDeviceUnits(12);
                    _lblObsTitulo.Location = new Point(pad, yObsLbl);
                    txtObsReserva.SetBounds(pad, _lblObsTitulo.Bottom + LogicalToDeviceUnits(4), anchoUtil, LogicalToDeviceUnits(48));

                    btnConfirmarReserva.SetBounds(pad, txtObsReserva.Bottom + LogicalToDeviceUnits(14), anchoUtil, LogicalToDeviceUnits(42));
                }
                else
                {
                    btnConfirmarReserva.SetBounds(pad, lblCotizacionHuesped.Bottom + LogicalToDeviceUnits(16), anchoUtil, LogicalToDeviceUnits(42));
                }
            }
            finally
            {
                pnlReservaResumen.ResumeLayout(true);
            }
        }

        internal bool SolicitarFechasEstadia(HabitacionModel suite)
        {
            ArgumentNullException.ThrowIfNull(suite);

            if (SolicitarFechasModalOverride != null)
            {
                var (confirmado, entradaOv, salidaOv, huespedesOv) = SolicitarFechasModalOverride(suite);
                if (!confirmado)
                    return false;

                AplicarParametrosEstadia(entradaOv, salidaOv, huespedesOv, suite);
                return true;
            }

            int capMax = Math.Max(1, suite.CapacidadAdultos + suite.CapacidadNinos);
            DateTime entradaInit = dtpEntrada.Value.Date < DateTime.Today
                ? DateTime.Today
                : dtpEntrada.Value.Date;
            DateTime salidaInit = dtpSalida.Value.Date <= entradaInit
                ? entradaInit.AddDays(1)
                : dtpSalida.Value.Date;
            int huespedesInit = Math.Clamp((int)numHuespedes.Value, 1, capMax);

            using var dlg = new Form
            {
                Text = "Seleccionar fechas de estadía",
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false,
                StartPosition = FormStartPosition.CenterParent,
                BackColor = UiTheme.Blanco,
                ClientSize = new Size(LogicalToDeviceUnits(456), LogicalToDeviceUnits(438))
            };
            UiTheme.AplicarEstiloFormulario(dlg);

            using var fontCab = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            using var fontSub = new Font("Segoe UI", 8.75f);
            using var fontLbl = new Font("Segoe UI", 9f, FontStyle.Bold);
            using var fontResumen = new Font("Segoe UI", 9f, FontStyle.Bold);

            var pnlCab = new Panel
            {
                Dock = DockStyle.Top,
                Height = LogicalToDeviceUnits(62),
                BackColor = UiTheme.SidebarFondo,
                Padding = new Padding(LogicalToDeviceUnits(16), LogicalToDeviceUnits(10), LogicalToDeviceUnits(16), LogicalToDeviceUnits(10))
            };
            var lblCabTitulo = new Label
            {
                Text = $"Suite {suite.Numero} · {suite.TipoHabitacionNombre}",
                Font = fontCab,
                ForeColor = UiTheme.TextoSobreOscuro,
                Dock = DockStyle.Top,
                Height = LogicalToDeviceUnits(24),
                AutoEllipsis = true
            };
            var lblCabSub = new Label
            {
                Text = "¿Qué día deseas ingresar y qué día te retiras?",
                Font = fontSub,
                ForeColor = UiTheme.DoradoHotel,
                Dock = DockStyle.Fill,
                AutoEllipsis = true
            };
            pnlCab.Controls.Add(lblCabSub);
            pnlCab.Controls.Add(lblCabTitulo);

            int pad = LogicalToDeviceUnits(16);
            var cal = new MonthCalendar
            {
                Location = new Point(pad, LogicalToDeviceUnits(74)),
                MinDate = DateTime.Today,
                MaxSelectionCount = 30,
                SelectionStart = entradaInit,
                SelectionEnd = salidaInit
            };

            int yControls = LogicalToDeviceUnits(248);
            var lblIn = new Label { Text = "Entrada:", Font = fontLbl, ForeColor = UiTheme.TextoOscuro, AutoSize = true, Location = new Point(pad, yControls + LogicalToDeviceUnits(4)) };
            var dtpIn = new DateTimePicker
            {
                Format = DateTimePickerFormat.Short,
                MinDate = DateTime.Today,
                Value = entradaInit,
                Location = new Point(LogicalToDeviceUnits(84), yControls),
                Width = LogicalToDeviceUnits(122)
            };

            var lblOut = new Label { Text = "Salida:", Font = fontLbl, ForeColor = UiTheme.TextoOscuro, AutoSize = true, Location = new Point(LogicalToDeviceUnits(224), yControls + LogicalToDeviceUnits(4)) };
            var dtpOut = new DateTimePicker
            {
                Format = DateTimePickerFormat.Short,
                MinDate = DateTime.Today.AddDays(1),
                Value = salidaInit,
                Location = new Point(LogicalToDeviceUnits(284), yControls),
                Width = LogicalToDeviceUnits(122)
            };

            int yHuesp = LogicalToDeviceUnits(284);
            var lblHuesp = new Label { Text = "Huéspedes:", Font = fontLbl, ForeColor = UiTheme.TextoOscuro, AutoSize = true, Location = new Point(pad, yHuesp + LogicalToDeviceUnits(4)) };
            var numHuespModal = new NumericUpDown
            {
                Minimum = 1,
                Maximum = capMax,
                Value = huespedesInit,
                Location = new Point(LogicalToDeviceUnits(102), yHuesp),
                Width = LogicalToDeviceUnits(72)
            };
            var lblCapMax = new Label
            {
                Text = $"(máx. {capMax} personas en esta suite)",
                Font = fontSub,
                ForeColor = UiTheme.TextoSuave,
                AutoSize = true,
                Location = new Point(LogicalToDeviceUnits(184), yHuesp + LogicalToDeviceUnits(4))
            };

            var lblResumenModal = new Label
            {
                Location = new Point(pad, LogicalToDeviceUnits(322)),
                Size = new Size(LogicalToDeviceUnits(424), LogicalToDeviceUnits(42)),
                BackColor = Color.FromArgb(247, 245, 240),
                ForeColor = UiTheme.Primario,
                Font = fontResumen,
                Padding = new Padding(LogicalToDeviceUnits(10), LogicalToDeviceUnits(4), LogicalToDeviceUnits(10), LogicalToDeviceUnits(4)),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var btnCancelarModal = new Button
            {
                Text = "Cancelar",
                DialogResult = DialogResult.Cancel,
                Size = new Size(LogicalToDeviceUnits(110), LogicalToDeviceUnits(34)),
                Location = new Point(pad, LogicalToDeviceUnits(380))
            };
            UiTheme.EstilizarBotonSecundario(btnCancelarModal);

            var btnAceptarModal = new Button
            {
                Text = "Continuar y cotizar",
                DialogResult = DialogResult.OK,
                Size = new Size(LogicalToDeviceUnits(200), LogicalToDeviceUnits(34)),
                Location = new Point(LogicalToDeviceUnits(240), LogicalToDeviceUnits(380))
            };
            UiTheme.EstilizarBotonPrimario(btnAceptarModal, IconKind.CheckCircle);

            bool syncModal = false;
            void ActualizarResumenModal()
            {
                int noches = Math.Max(1, (dtpOut.Value.Date - dtpIn.Value.Date).Days);
                decimal estBase = noches * suite.PrecioBasePorNoche;
                lblResumenModal.Text =
                    $"Estadía: {noches} {(noches == 1 ? "noche" : "noches")} ({dtpIn.Value:dd/MM/yyyy} al {dtpOut.Value:dd/MM/yyyy}) · Base est.: {estBase:C2}";
            }

            cal.DateSelected += (_, e) =>
            {
                if (syncModal) return;
                syncModal = true;
                try
                {
                    DateTime ini = e.Start.Date < DateTime.Today ? DateTime.Today : e.Start.Date;
                    DateTime fin = e.End.Date <= ini ? ini.AddDays(1) : e.End.Date;
                    dtpIn.Value = ini;
                    dtpOut.MinDate = ini.AddDays(1);
                    dtpOut.Value = fin;
                    cal.SetSelectionRange(ini, fin);
                    ActualizarResumenModal();
                }
                finally { syncModal = false; }
            };

            dtpIn.ValueChanged += (_, _) =>
            {
                if (syncModal) return;
                syncModal = true;
                try
                {
                    DateTime ini = dtpIn.Value.Date;
                    dtpOut.MinDate = ini.AddDays(1);
                    if (dtpOut.Value.Date <= ini)
                        dtpOut.Value = ini.AddDays(1);
                    cal.SetSelectionRange(ini, dtpOut.Value.Date);
                    ActualizarResumenModal();
                }
                finally { syncModal = false; }
            };

            dtpOut.ValueChanged += (_, _) =>
            {
                if (syncModal) return;
                syncModal = true;
                try
                {
                    if (dtpOut.Value.Date <= dtpIn.Value.Date)
                        dtpOut.Value = dtpIn.Value.Date.AddDays(1);
                    cal.SetSelectionRange(dtpIn.Value.Date, dtpOut.Value.Date);
                    ActualizarResumenModal();
                }
                finally { syncModal = false; }
            };

            ActualizarResumenModal();
            dlg.CancelButton = btnCancelarModal;
            dlg.AcceptButton = btnAceptarModal;
            dlg.Controls.AddRange([btnAceptarModal, btnCancelarModal, lblResumenModal, lblCapMax, numHuespModal, lblHuesp, dtpOut, lblOut, dtpIn, lblIn, cal, pnlCab]);

            if (dlg.ShowDialog(this) != DialogResult.OK)
                return false;

            AplicarParametrosEstadia(dtpIn.Value.Date, dtpOut.Value.Date, (int)numHuespModal.Value, suite);
            return true;
        }

        private void AplicarParametrosEstadia(DateTime entrada, DateTime salida, int huespedes, HabitacionModel suite)
        {
            DateTime ini = entrada.Date;
            DateTime fin = salida.Date <= ini ? ini.AddDays(1) : salida.Date;
            int capMax = Math.Max(1, suite.CapacidadAdultos + suite.CapacidadNinos);
            decimal huespFinal = Math.Clamp(huespedes, (int)numHuespedes.Minimum, Math.Min((int)numHuespedes.Maximum, capMax));

            _sincronizandoFiltros = true;
            try
            {
                if (ini >= dtpEntrada.MinDate && ini <= dtpEntrada.MaxDate)
                    dtpEntrada.Value = ini;
                if (fin >= dtpSalida.MinDate && fin <= dtpSalida.MaxDate)
                    dtpSalida.Value = fin;
                numHuespedes.Value = huespFinal;
            }
            finally
            {
                _sincronizandoFiltros = false;
            }
        }

        internal async Task SeleccionarSuiteAsync(HabitacionModel h)
        {
            _suiteSeleccionada = h;
            _cotizacionActual = null;
            ActualizarSeleccionVisualTarjetas(h.Id);

            int version = ++_versionCotizacion;
            lblCotizacionHuesped.Text = "Calculando tarifa e impuestos de su estadía...";
            EstablecerVisibilidadDetallePaso3(mostrarControlesConfirmacion: false);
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
                EstablecerVisibilidadDetallePaso3(mostrarControlesConfirmacion: false);
                return;
            }

            if (!res.Data.Disponible)
            {
                _cotizacionActual = null;
                string detalle = string.IsNullOrWhiteSpace(res.Data.MensajeDisponibilidad)
                    ? "La suite no se encuentra disponible para las fechas seleccionadas."
                    : res.Data.MensajeDisponibilidad;
                lblCotizacionHuesped.Text = $"Habitación no disponible para estas fechas: {detalle}";
                EstablecerVisibilidadDetallePaso3(mostrarControlesConfirmacion: false);
                return;
            }

            _cotizacionActual = res.Data;
            AplicarResumenCotizacion(res.Data);
        }

        private void AplicarResumenCotizacion(CotizacionResponseModel c)
        {
            decimal pctIva = Math.Max(0m, c.PorcentajeIva) * 100m;
            string etiquetaNoches = c.Noches == 1 ? "1 noche" : $"{c.Noches} noches";
            var lineas = new List<string>
            {
                $"Suite {c.HabitacionNumero} · {c.TipoHabitacion}",
                $"Hospedaje ({etiquetaNoches} × {c.TarifaBasePorNoche:C2}):  {c.SubtotalHospedaje:C2}"
            };

            if (c.RecargoTemporada > 0m)
                lineas.Add($"Ajuste de temporada:  +{c.RecargoTemporada:C2}");

            if (c.RecargoPersonasExtra > 0m)
                lineas.Add($"Personas extra:  +{c.RecargoPersonasExtra:C2}");

            if (c.DescuentoCliente > 0m)
                lineas.Add($"Beneficio huésped frecuente:  -{c.DescuentoCliente:C2}");

            lineas.Add($"IVA ({pctIva:0.##}%):  {c.Impuestos:C2}");
            lineas.Add(string.Empty);
            lineas.Add($"Total estimado:  {c.CostoTotal:C2}");
            lineas.Add($"Anticipo sugerido (30%):  {c.MontoAnticipoRequerido:C2}");

            lblCotizacionHuesped.Text = string.Join("\r\n", lineas);
            EstablecerVisibilidadDetallePaso3(mostrarControlesConfirmacion: true);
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
