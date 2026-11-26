using Hotel.WindowsForms.Controllers;
using Hotel.WindowsForms.Helpers;
using Hotel.WindowsForms.Models;

namespace Hotel.WindowsForms.Views
{
    public partial class FrmPortalHuesped : Form
    {
        private readonly HotelAppContext? _app;
        private readonly HabitacionesMvcController? _habCtrl;
        private readonly ReservacionesMvcController? _resCtrl;

        private HabitacionModel? _suiteSeleccionada;
        private CotizacionResponseModel? _cotizacionActual;

        public FrmPortalHuesped()
        {
            InitializeComponent();
            dtpEntrada.Value = DateTime.Today.AddDays(1);
            dtpSalida.Value = DateTime.Today.AddDays(3);
            cboMetodo.SelectedIndex = 0;
            UiTheme.ConfigurarColumnas(dgvMisReservas,
                ("Codigo", "Codigo", 18, 110, null),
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
            tabExplorar.Text = "Explorar suites";
            tabMisReservas.Text = "Mis reservaciones";
            UiTheme.EstilizarBotonPrimario(btnBuscarSuites, IconKind.Compass);
            UiTheme.EstilizarBotonPrimario(btnConfirmarReserva, IconKind.CheckCircle);
            btnConfirmarReserva.Text = "Confirmar reservación";
        }

        public FrmPortalHuesped(HotelAppContext app, int tabInicial = 0) : this()
        {
            _app = app;
            _habCtrl = new HabitacionesMvcController(app.Api);
            _resCtrl = new ReservacionesMvcController(app.Api);
            tabHuesped.SelectedIndex = tabInicial;
            _app.Realtime.ReservacionesActualizadas += OnTiempoReal;
        }

        private async void FrmPortalHuesped_Load(object? sender, EventArgs e)
        {
            await BuscarSuitesAsync();
            await CargarMisReservasAsync();
        }

        private void FrmPortalHuesped_FormClosed(object? sender, FormClosedEventArgs e)
        {
            if (_app != null)
                _app.Realtime.ReservacionesActualizadas -= OnTiempoReal;
        }

        private void OnTiempoReal()
        {
            if (IsHandleCreated && !IsDisposed)
            {
                BeginInvoke(async () =>
                {
                    await BuscarSuitesAsync();
                    await CargarMisReservasAsync();
                });
            }
        }

        private async void btnBuscarSuites_Click(object? sender, EventArgs e)
        {
            await BuscarSuitesAsync();
        }

        private async void btnConfirmarReserva_Click(object? sender, EventArgs e)
        {
            if (_app?.SesionActual?.ClienteId is not int clienteId || _resCtrl == null)
            {
                MessageBox.Show("Su cuenta no tiene un perfil de huesped vinculado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_suiteSeleccionada == null || _cotizacionActual == null)
            {
                MessageBox.Show("Seleccione una suite de la lista primero.", "Falta seleccion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var req = new CrearReservacionRequestModel
            {
                ClienteId = clienteId,
                HabitacionId = _suiteSeleccionada.Id,
                FechaInicio = DateOnly.FromDateTime(dtpEntrada.Value),
                FechaFin = DateOnly.FromDateTime(dtpSalida.Value),
                HoraLlegadaPactada = new TimeOnly(15, 0),
                CantidadHuespedes = (int)numHuespedes.Value,
                Observaciones = txtObsReserva.Text.Trim(),
                ConfirmarConAnticipo = chkPagarAnticipo.Checked,
                MontoAnticipoPagado = chkPagarAnticipo.Checked ? _cotizacionActual.MontoAnticipoRequerido : null,
                MetodoPagoAnticipo = chkPagarAnticipo.Checked ? cboMetodo.SelectedItem?.ToString() : null,
                ReferenciaPagoAnticipo = chkPagarAnticipo.Checked ? $"WEB-{DateTime.Now:HHmmss}" : null
            };

            var res = await _resCtrl.CrearAsync(req);
            if (!res.Success || res.Data == null)
            {
                MessageBox.Show(res.Error, "No se pudo reservar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                await BuscarSuitesAsync();
                return;
            }

            MessageBox.Show(
                $"Reserva confirmada.\nCodigo: {res.Data.Codigo}\nEstado: {res.Data.Estado}\nTotal: {res.Data.CostoTotal:C2}",
                "Gracias por su reserva",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            _suiteSeleccionada = null;
            _cotizacionActual = null;
            tabHuesped.SelectedIndex = 1;
            await CargarMisReservasAsync();
            await BuscarSuitesAsync();
        }

        private async void dgvMisReservas_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (_resCtrl == null || e.RowIndex < 0) return;
            if (dgvMisReservas.Rows[e.RowIndex].DataBoundItem is ReservacionModel r)
            {
                var folio = await _resCtrl.ObtenerEstadoCuentaAsync(r.Id);
                if (folio.Success && folio.Data != null)
                {
                    var f = folio.Data;
                    lblMiFolio.Text =
                        $"Reserva {f.Codigo} | Hab. {f.HabitacionNumero} | Estado: {f.Estado}\r\n" +
                        $"Hospedaje: {f.CostoHospedaje:C2} | Restaurante: {f.TotalRestaurante:C2} | Total: {f.TotalGeneral:C2} | Pagado: {f.TotalPagado:C2} | Saldo: {f.SaldoPendiente:C2}";
                    dgvMisPagos.DataSource = f.Pagos;
                }
            }
        }

        private async Task BuscarSuitesAsync()
        {
            if (_habCtrl == null) return;
            var entrada = DateOnly.FromDateTime(dtpEntrada.Value);
            var salida = DateOnly.FromDateTime(dtpSalida.Value);
            var res = await _habCtrl.BuscarDisponiblesAsync(entrada, salida, (int)numHuespedes.Value);
            if (!res.Success || res.Data == null)
            {
                MessageBox.Show(res.Error, "Fechas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            flpSuites.SuspendLayout();
            flpSuites.Controls.Clear();
            foreach (var h in res.Data)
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
                    using var fTag = new Font("Segoe UI", 8f, FontStyle.Bold);
                    var szTag = TextRenderer.MeasureText(tagHab, fTag);
                    var tagRect = new RectangleF(10, 10, szTag.Width + 14, 22);
                    using var tagPath = UiTheme.CrearRutaRedondeada(tagRect, 11f);
                    using var tagBg = new SolidBrush(Color.FromArgb(185, 22, 37, 32));
                    g.FillPath(tagBg, tagPath);
                    TextRenderer.DrawText(g, tagHab, fTag, Rectangle.Round(tagRect), Color.White,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                    string tagPrecio = $"${h.PrecioBasePorNoche:N0} / noche";
                    using var fPrecio = new Font("Segoe UI", 8.75f, FontStyle.Bold);
                    var szP = TextRenderer.MeasureText(tagPrecio, fPrecio);
                    var pRect = new RectangleF(pnlFoto.Width - szP.Width - 22, pnlFoto.Height - 32, szP.Width + 14, 24);
                    using var pPath = UiTheme.CrearRutaRedondeada(pRect, 12f);
                    using var pBg = new SolidBrush(Color.FromArgb(242, 255, 255, 255));
                    g.FillPath(pBg, pPath);
                    TextRenderer.DrawText(g, tagPrecio, fPrecio, Rectangle.Round(pRect), UiTheme.TextoOscuro,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                };

                var lblTipo = new Label
                {
                    Text = h.TipoHabitacionNombre ?? $"Habitación {h.Numero}",
                    Font = new Font("Georgia", 11.75f),
                    ForeColor = UiTheme.TextoOscuro,
                    Location = new Point(14, 152),
                    Size = new Size(258, 24),
                    AutoEllipsis = true
                };
                var lblCap = new Label
                {
                    Text = $"Hasta {h.CapacidadAdultos} adultos · {h.CapacidadNinos} niños",
                    ForeColor = UiTheme.TextoSuave,
                    Font = new Font("Segoe UI", 8.75f),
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
                    Font = new Font("Segoe UI", 8.5f),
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
                if (seleccionada) UiTheme.EstilizarBotonPrimario(btnSel, IconKind.CheckCircle);
                else UiTheme.EstilizarBotonSecundario(btnSel);
                btnSel.Click += async (_, _) =>
                {
                    await SeleccionarSuiteAsync(h);
                    await BuscarSuitesAsync();
                };

                card.Controls.AddRange([btnSel, lblAmen, lblCap, lblTipo, pnlFoto]);
                flpSuites.Controls.Add(card);
            }
            flpSuites.ResumeLayout();
        }

        private async Task SeleccionarSuiteAsync(HabitacionModel h)
        {
            if (_app?.SesionActual == null || _resCtrl == null) return;
            _suiteSeleccionada = h;

            var res = await _resCtrl.CotizarAsync(new CotizacionRequestModel
            {
                HabitacionId = h.Id,
                ClienteId = _app.SesionActual.ClienteId,
                FechaInicio = DateOnly.FromDateTime(dtpEntrada.Value),
                FechaFin = DateOnly.FromDateTime(dtpSalida.Value),
                CantidadHuespedes = (int)numHuespedes.Value
            });

            if (!res.Success || res.Data == null)
            {
                lblCotizacionHuesped.Text = res.Error;
                _cotizacionActual = null;
                return;
            }

            _cotizacionActual = res.Data;
            var c = res.Data;
            lblCotizacionHuesped.Text =
                $"Suite {c.HabitacionNumero} ({c.TipoHabitacion})\r\n" +
                $"Noches: {c.Noches} x {c.TarifaBasePorNoche:C2} = {c.SubtotalHospedaje:C2}\r\n" +
                $"Temporada: +{c.RecargoTemporada:C2}\r\n" +
                $"Desc. Frecuente: -{c.DescuentoCliente:C2}\r\n" +
                $"IVA (16%): {c.Impuestos:C2}\r\n" +
                $"TOTAL: {c.CostoTotal:C2}\r\n" +
                $"Anticipo requerido (30%): {c.MontoAnticipoRequerido:C2}";
        }

        private async Task CargarMisReservasAsync()
        {
            if (_app?.SesionActual?.ClienteId is not int clienteId || _resCtrl == null) return;
            var res = await _resCtrl.BuscarAsync(clienteId: clienteId);
            if (res.Success)
                dgvMisReservas.DataSource = res.Data;
        }
    }
}
