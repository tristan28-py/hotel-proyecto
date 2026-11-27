using System.Drawing.Drawing2D;
using System.Drawing.Text;
using Hotel.WindowsForms.Controllers;
using Hotel.WindowsForms.Helpers;
using Hotel.WindowsForms.Models;

namespace Hotel.WindowsForms.Views
{
    public partial class FrmReportesOcupacion : Form
    {
        private readonly ReportesMvcController? _reportesCtrl;
        private readonly ReservacionesMvcController? _resCtrl;
        private readonly RestauranteMvcController? _restCtrl;

        private ReporteOcupacionPeriodoModel? _ocupacionPeriodo;
        private List<ResumenMensualOcupacionModel> _mensual = new();
        private ReporteIngresosModel? _ingresos;
        private List<PlatilloMasSolicitadoModel> _platillosTop = new();
        private List<ReservacionModel> _reservaciones = new();
        private List<PedidoRestauranteModel> _pedidos = new();

        private int _versionCarga;
        private bool _ajustandoLayout;

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        internal Action<string, string, MessageBoxIcon>? NotificarUsuarioOverride { get; set; }

        public FrmReportesOcupacion()
        {
            InitializeComponent();

            dtpInicio.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpFin.Value = DateTime.Today;
            numAnio.Value = Math.Clamp(DateTime.Today.Year, (int)numAnio.Minimum, (int)numAnio.Maximum);

            cboEstadoReserva.Items.AddRange(new object[]
            {
                "Todos", "PendientePago", "Confirmada", "EnCurso", "Completada", "Cancelada"
            });
            cboEstadoReserva.SelectedIndex = 0;

            cboEstadoPedido.Items.AddRange(new object[]
            {
                "Todos", "Recibido", "EnCocina", "EnCamino", "Entregado", "Cancelado"
            });
            cboEstadoPedido.SelectedIndex = 0;

            ConfigurarGrids();

            UiTheme.AplicarEstiloFormulario(this);
            UiTheme.ConfigurarBarraFiltros(flpFiltros);
            UiTheme.EstilizarTabControl(tabReportes, 152);
            UiTheme.HabilitarDoubleBuffer(pnlGrafico);
            UiTheme.EstilizarBotonPrimario(btnGenerar);
            UiTheme.EstilizarBotonSecundario(btnExcel);
            UiTheme.EstilizarBotonSecundario(btnPdf);

            EstilizarBarraResumen(lblResumenOcupacionPeriodo);
            EstilizarBarraResumen(lblResumenIngresos);
            EstilizarBarraResumen(lblResumenReservasRep);
            EstilizarBarraResumen(lblResumenPedidosRep);

            splitPrincipal.BackColor = UiTheme.FondoPrincipal;
            splitOcupacionPeriodo.BackColor = UiTheme.FondoPrincipal;

            Resize += (_, _) => AjustarLayoutResponsivo();
            Shown += (_, _) => AjustarLayoutResponsivo();
            flpFiltros.SizeChanged += (_, _) => AjustarLayoutResponsivo();
            splitPrincipal.SplitterMoved += (_, _) =>
            {
                AjustarSplitOcupacion();
                pnlGrafico.Invalidate();
            };
            pnlGrafico.Resize += (_, _) => pnlGrafico.Invalidate();
            tabReportes.SelectedIndexChanged += (_, _) =>
            {
                AjustarSplitOcupacion();
                pnlGrafico.Invalidate();
            };

            AjustarLayoutResponsivo();
        }

        public FrmReportesOcupacion(HotelAppContext app) : this()
        {
            ArgumentNullException.ThrowIfNull(app);
            _reportesCtrl = new ReportesMvcController(app.Api);
            _resCtrl = new ReservacionesMvcController(app.Api);
            _restCtrl = new RestauranteMvcController(app.Api);
        }

        private void ConfigurarGrids()
        {
            UiTheme.ConfigurarColumnas(dgvOcupacionDia,
                ("Fecha", "Fecha", 24, 82, "dd/MM/yyyy"),
                ("Ocupadas", "Ocupadas", 18, 66, null),
                ("Reservadas", "Reservadas", 19, 72, null),
                ("Disponibles", "Disponibles", 19, 72, null),
                ("FueraDeServicio", "Fuera de servicio", 20, 82, null));

            UiTheme.ConfigurarColumnas(dgvOcupacionHab,
                ("Numero", "Habitación", 13, 72, null),
                ("Piso", "Piso", 8, 46, null),
                ("TipoHabitacion", "Tipo", 18, 90, null),
                ("EstadoOperativoActual", "Estado actual", 16, 95, null),
                ("NochesOcupadas", "N. ocupadas", 11, 68, null),
                ("NochesReservadas", "N. reservadas", 11, 72, null),
                ("NochesDisponibles", "N. disponibles", 11, 72, null),
                ("PorcentajeOcupacion", "% Ocupación", 12, 74, "0.0'%'"));

            UiTheme.ConfigurarColumnas(dgvMensual,
                ("Anio", "Año", 16, 70, null),
                ("MesNombre", "Mes", 34, 140, null),
                ("CantidadReservaciones", "Reservaciones", 22, 100, null),
                ("TotalFacturado", "Total facturado", 28, 120, "C2"));

            UiTheme.ConfigurarColumnas(dgvIngresos,
                ("FechaPago", "Fecha de pago", 22, 125, null),
                ("CodigoReservacion", "Reserva", 18, 100, null),
                ("MetodoPago", "Método", 22, 115, null),
                ("NumeroComprobante", "Comprobante", 22, 110, null),
                ("Monto", "Monto", 16, 85, "C2"));
            dgvIngresos.CellFormatting += DgvIngresos_CellFormatting;

            UiTheme.ConfigurarColumnas(dgvPlatillosTop,
                ("Nombre", "Platillo", 36, 160, null),
                ("Categoria", "Categoría", 24, 115, null),
                ("CantidadTotalSolicitada", "Cantidad", 18, 80, null),
                ("MontoTotalGenerado", "Monto generado", 22, 115, "C2"));

            UiTheme.ConfigurarColumnas(dgvReservacionesRep,
                ("Codigo", "Código", 13, 95, null),
                ("ClienteNombreCompleto", "Huésped", 19, 115, null),
                ("HabitacionNumero", "Habitación", 10, 72, null),
                ("TipoHabitacionNombre", "Tipo", 14, 92, null),
                ("FechaInicio", "Entrada", 10, 78, "dd/MM/yyyy"),
                ("FechaFin", "Salida", 10, 78, "dd/MM/yyyy"),
                ("Estado", "Estado", 12, 92, null),
                ("CostoTotal", "Total", 10, 76, "C2"),
                ("SaldoPendiente", "Saldo", 10, 76, "C2"));

            UiTheme.ConfigurarColumnas(dgvPedidosRep,
                ("Id", "ID", 7, 46, null),
                ("FechaPedido", "Fecha", 15, 112, null),
                ("FechaHoraDeseada", "Entrega", 15, 112, null),
                ("CodigoReservacion", "Reserva", 12, 88, null),
                ("HabitacionNumero", "Habitación", 9, 70, null),
                ("ClienteNombre", "Huésped", 15, 105, null),
                ("EsRoomService", "Servicio", 11, 86, null),
                ("EstadoPedido", "Estado", 11, 90, null),
                ("Total", "Total", 10, 76, "C2"));
            dgvPedidosRep.CellFormatting += DgvPedidosRep_CellFormatting;
        }

        private static void EstilizarBarraResumen(Label lbl)
        {
            lbl.BackColor = UiTheme.SuperficieLino;
            lbl.ForeColor = UiTheme.TextoOscuro;
            lbl.AutoEllipsis = true;
        }

        private void DgvIngresos_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string prop = dgvIngresos.Columns[e.ColumnIndex].DataPropertyName;
            var pago = dgvIngresos.Rows[e.RowIndex].DataBoundItem as PagoModel;
            if (pago == null) return;

            if (prop == "FechaPago")
            {
                e.Value = pago.FechaPago == DateTime.MinValue
                    ? "-"
                    : pago.FechaPago.ToLocalTime().ToString("dd/MM/yyyy HH:mm");
                e.FormattingApplied = true;
            }
            else if (prop == "MetodoPago")
            {
                e.Value = ExportadorReportes.FormatearMetodoPago(pago.MetodoPago);
                e.FormattingApplied = true;
            }
            else if (prop == "CodigoReservacion")
            {
                e.Value = string.IsNullOrWhiteSpace(pago.CodigoReservacion) ? "-" : pago.CodigoReservacion;
                e.FormattingApplied = true;
            }
            else if (prop == "NumeroComprobante")
            {
                string comp = $"{pago.TipoComprobante} {pago.NumeroComprobante}".Trim();
                e.Value = string.IsNullOrWhiteSpace(comp) ? "-" : comp;
                e.FormattingApplied = true;
            }
        }

        private void DgvPedidosRep_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string prop = dgvPedidosRep.Columns[e.ColumnIndex].DataPropertyName;
            var ped = dgvPedidosRep.Rows[e.RowIndex].DataBoundItem as PedidoRestauranteModel;
            if (ped == null) return;

            if (prop == "FechaPedido")
            {
                e.Value = ped.FechaPedido == DateTime.MinValue
                    ? "-"
                    : ped.FechaPedido.ToLocalTime().ToString("dd/MM/yyyy HH:mm");
                e.FormattingApplied = true;
            }
            else if (prop == "FechaHoraDeseada")
            {
                e.Value = ped.FechaHoraDeseada == DateTime.MinValue
                    ? "-"
                    : ped.FechaHoraDeseada.ToLocalTime().ToString("dd/MM/yyyy HH:mm");
                e.FormattingApplied = true;
            }
            else if (prop == "EsRoomService")
            {
                e.Value = ExportadorReportes.FormatearServicioPedido(ped);
                e.FormattingApplied = true;
            }
            else if (prop == "CodigoReservacion")
            {
                e.Value = string.IsNullOrWhiteSpace(ped.CodigoReservacion) ? $"#{ped.ReservacionId}" : ped.CodigoReservacion;
                e.FormattingApplied = true;
            }
            else if (prop == "HabitacionNumero")
            {
                e.Value = string.IsNullOrWhiteSpace(ped.HabitacionNumero) ? "-" : ped.HabitacionNumero;
                e.FormattingApplied = true;
            }
            else if (prop == "ClienteNombre")
            {
                e.Value = string.IsNullOrWhiteSpace(ped.ClienteNombre) ? "-" : ped.ClienteNombre;
                e.FormattingApplied = true;
            }
        }

        private void AjustarLayoutResponsivo()
        {
            if (_ajustandoLayout || IsDisposed || splitPrincipal.IsDisposed || tabReportes.IsDisposed)
                return;

            _ajustandoLayout = true;
            try
            {
                int totalH = splitPrincipal.Height;
                if (totalH > splitPrincipal.SplitterWidth)
                {
                    int minTop = LogicalToDeviceUnits(180);
                    int minBottom = LogicalToDeviceUnits(150);
                    int distanciaTop = (int)Math.Round(totalH * 0.68);
                    UiTheme.AjustarSplitSeguro(splitPrincipal, distanciaTop, minTop, minBottom);
                }

                int cantTabs = Math.Max(1, tabReportes.TabPages.Count);
                int anchoDispTabs = Math.Max(LogicalToDeviceUnits(480), tabReportes.ClientSize.Width - LogicalToDeviceUnits(12));
                int anchoTab = Math.Clamp(anchoDispTabs / cantTabs, LogicalToDeviceUnits(108), LogicalToDeviceUnits(164));
                int altoTab = LogicalToDeviceUnits(38);
                var nuevoItemSize = new Size(anchoTab, altoTab);
                if (tabReportes.ItemSize != nuevoItemSize)
                    tabReportes.ItemSize = nuevoItemSize;

                AjustarSplitOcupacion();
            }
            finally
            {
                _ajustandoLayout = false;
            }
        }

        private void AjustarSplitOcupacion()
        {
            if (IsDisposed || splitOcupacionPeriodo.IsDisposed)
                return;

            int totalW = splitOcupacionPeriodo.Width;
            if (totalW <= splitOcupacionPeriodo.SplitterWidth)
                return;

            int minIzq = LogicalToDeviceUnits(210);
            int minDer = LogicalToDeviceUnits(280);
            int distIzq = (int)Math.Round(totalW * 0.42);
            UiTheme.AjustarSplitSeguro(splitOcupacionPeriodo, distIzq, minIzq, minDer);
        }

        private async void FrmReportesOcupacion_Load(object? sender, EventArgs e)
        {
            try
            {
                AjustarLayoutResponsivo();
                await CargarReportesAsync();
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    NotificarUsuario($"Error al inicializar reportes: {ex.Message}", "Reportes", MessageBoxIcon.Error);
            }
        }

        private async void btnGenerar_Click(object? sender, EventArgs e)
        {
            try
            {
                await CargarReportesAsync();
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    NotificarUsuario($"Error al generar reportes: {ex.Message}", "Reportes", MessageBoxIcon.Error);
            }
        }

        private void btnExcel_Click(object? sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog
            {
                Filter = "Excel (*.xlsx)|*.xlsx",
                FileName = $"ReporteHotel_{DateTime.Now:yyyyMMdd}.xlsx"
            };
            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                ExportadorReportes.ExportarExcel(
                    sfd.FileName,
                    _mensual,
                    _ingresos,
                    _platillosTop,
                    _ocupacionPeriodo,
                    _reservaciones,
                    _pedidos);
                NotificarUsuario("Reporte exportado a Excel correctamente.", "Exportación", MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                NotificarUsuario($"No se pudo exportar el archivo Excel: {ex.Message}", "Error de exportación", MessageBoxIcon.Error);
            }
        }

        private void btnPdf_Click(object? sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog
            {
                Filter = "PDF (*.pdf)|*.pdf",
                FileName = $"ReporteHotel_{DateTime.Now:yyyyMMdd}.pdf"
            };
            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                ExportadorReportes.ExportarPdf(
                    sfd.FileName,
                    _mensual,
                    _ingresos,
                    _platillosTop,
                    _ocupacionPeriodo,
                    _reservaciones,
                    _pedidos);
                NotificarUsuario("Reporte exportado a PDF correctamente.", "Exportación", MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                NotificarUsuario($"No se pudo exportar el archivo PDF: {ex.Message}", "Error de exportación", MessageBoxIcon.Error);
            }
        }

        internal async Task CargarReportesAsync()
        {
            if (_reportesCtrl == null || _resCtrl == null || _restCtrl == null || IsDisposed)
                return;

            var inicio = DateOnly.FromDateTime(dtpInicio.Value);
            var fin = DateOnly.FromDateTime(dtpFin.Value);
            if (fin < inicio)
            {
                NotificarUsuario(
                    "La fecha final debe ser mayor o igual a la fecha inicial.",
                    "Rango de fechas inválido",
                    MessageBoxIcon.Warning);
                return;
            }

            int anio = (int)numAnio.Value;
            string? estadoReserva = ObtenerEstadoFiltro(cboEstadoReserva);
            string? estadoPedido = ObtenerEstadoFiltro(cboEstadoPedido);

            int version = ++_versionCarga;
            EstablecerEstadoCarga(true);
            try
            {
                var tPeriodo = _reportesCtrl.ObtenerOcupacionPeriodoAsync(inicio, fin);
                var tMensual = _reportesCtrl.ObtenerOcupacionMensualAsync(anio);
                var tIngresos = _reportesCtrl.ObtenerIngresosAsync(inicio, fin);
                var tPlatillos = _reportesCtrl.ObtenerPlatillosTopAsync(10, inicio, fin);
                var tReservas = _resCtrl.BuscarAsync(estado: estadoReserva, desde: inicio, hasta: fin);
                var tPedidos = _restCtrl.ListarPedidosAsync(estado: estadoPedido, desde: inicio, hasta: fin);

                await Task.WhenAll(tPeriodo, tMensual, tIngresos, tPlatillos, tReservas, tPedidos);
                if (IsDisposed || version != _versionCarga)
                    return;

                var errores = new List<string>();

                var resPeriodo = await tPeriodo;
                if (resPeriodo.Success && resPeriodo.Data != null)
                {
                    _ocupacionPeriodo = resPeriodo.Data;
                    lblResumenOcupacionPeriodo.Text =
                        $"Ocupación: {_ocupacionPeriodo.PorcentajeOcupacionPeriodo:0.0}% | Compromiso: {_ocupacionPeriodo.PorcentajeCompromisoPeriodo:0.0}% | Noches ocupadas: {_ocupacionPeriodo.NochesOcupadas} · Reservadas: {_ocupacionPeriodo.NochesReservadas} · Libres: {_ocupacionPeriodo.NochesLibres} · Fuera de servicio: {_ocupacionPeriodo.NochesFueraDeServicio} | Habitaciones activas: {_ocupacionPeriodo.HabitacionesActivas}";
                    dgvOcupacionDia.DataSource = _ocupacionPeriodo.ResumenPorDia;
                    dgvOcupacionHab.DataSource = _ocupacionPeriodo.DetallePorHabitacion;
                }
                else
                {
                    _ocupacionPeriodo = null;
                    lblResumenOcupacionPeriodo.Text = "No se pudo cargar la ocupación del período.";
                    dgvOcupacionDia.DataSource = new List<OcupacionDiaResumenModel>();
                    dgvOcupacionHab.DataSource = new List<OcupacionHabitacionResumenModel>();
                    errores.Add($"Ocupación por período: {ObtenerMensajeError(resPeriodo.Error)}");
                }

                var resMensual = await tMensual;
                if (resMensual.Success && resMensual.Data != null)
                {
                    _mensual = resMensual.Data;
                    dgvMensual.DataSource = _mensual;
                }
                else
                {
                    _mensual = new List<ResumenMensualOcupacionModel>();
                    dgvMensual.DataSource = _mensual;
                    errores.Add($"Ocupación mensual: {ObtenerMensajeError(resMensual.Error)}");
                }

                var resIng = await tIngresos;
                if (resIng.Success && resIng.Data != null)
                {
                    _ingresos = resIng.Data;
                    lblResumenIngresos.Text =
                        $"Pagos recibidos: {_ingresos.TotalPagosRecibidos:C2} ({_ingresos.CantidadTransacciones} transacciones) | Hospedaje proyectado: {_ingresos.TotalHospedajeProyectado:C2} | Restaurante: {_ingresos.TotalConsumosRestaurante:C2}";
                    dgvIngresos.DataSource = _ingresos.DetallePagos;
                }
                else
                {
                    _ingresos = null;
                    lblResumenIngresos.Text = "No se pudo cargar el resumen de ingresos.";
                    dgvIngresos.DataSource = new List<PagoModel>();
                    errores.Add($"Ingresos y pagos: {ObtenerMensajeError(resIng.Error)}");
                }

                var resTop = await tPlatillos;
                if (resTop.Success && resTop.Data != null)
                {
                    _platillosTop = resTop.Data;
                    dgvPlatillosTop.DataSource = _platillosTop;
                }
                else
                {
                    _platillosTop = new List<PlatilloMasSolicitadoModel>();
                    dgvPlatillosTop.DataSource = _platillosTop;
                    errores.Add($"Platillos más solicitados: {ObtenerMensajeError(resTop.Error)}");
                }

                var resReservas = await tReservas;
                if (resReservas.Success && resReservas.Data != null)
                {
                    _reservaciones = resReservas.Data;
                    decimal totalFact = _reservaciones.Sum(r => r.CostoTotal);
                    decimal totalSaldo = _reservaciones.Sum(r => r.SaldoPendiente);
                    lblResumenReservasRep.Text =
                        $"Reservaciones: {_reservaciones.Count} | Facturado: {totalFact:C2} | Saldo pendiente: {totalSaldo:C2}";
                    dgvReservacionesRep.DataSource = _reservaciones;
                }
                else
                {
                    _reservaciones = new List<ReservacionModel>();
                    lblResumenReservasRep.Text = "No se pudieron cargar las reservaciones del período.";
                    dgvReservacionesRep.DataSource = _reservaciones;
                    errores.Add($"Reservaciones: {ObtenerMensajeError(resReservas.Error)}");
                }

                var resPedidos = await tPedidos;
                if (resPedidos.Success && resPedidos.Data != null)
                {
                    _pedidos = resPedidos.Data;
                    decimal totalPed = _pedidos.Sum(p => p.Total);
                    int roomSvc = _pedidos.Count(p => p.EsRoomService);
                    lblResumenPedidosRep.Text =
                        $"Pedidos: {_pedidos.Count} (Room Service: {roomSvc} · Salón: {_pedidos.Count - roomSvc}) | Monto total: {totalPed:C2}";
                    dgvPedidosRep.DataSource = _pedidos;
                }
                else
                {
                    _pedidos = new List<PedidoRestauranteModel>();
                    lblResumenPedidosRep.Text = "No se pudieron cargar los pedidos de restaurante.";
                    dgvPedidosRep.DataSource = _pedidos;
                    errores.Add($"Pedidos restaurante: {ObtenerMensajeError(resPedidos.Error)}");
                }

                pnlGrafico.Invalidate();

                if (errores.Count > 0)
                {
                    NotificarUsuario(
                        "No se pudieron cargar algunos reportes:\n\n• " + string.Join("\n• ", errores),
                        "Error al cargar reportes",
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                if (!IsDisposed && version == _versionCarga)
                {
                    NotificarUsuario(
                        $"Ocurrió un error al consultar los reportes: {ex.Message}",
                        "Error al cargar reportes",
                        MessageBoxIcon.Error);
                }
            }
            finally
            {
                if (!IsDisposed && version == _versionCarga)
                    EstablecerEstadoCarga(false);
            }
        }

        private void EstablecerEstadoCarga(bool cargando)
        {
            btnGenerar.Enabled = !cargando;
            btnExcel.Enabled = !cargando;
            btnPdf.Enabled = !cargando;
            UseWaitCursor = cargando;
        }

        private static string? ObtenerEstadoFiltro(ComboBox combo)
        {
            string? val = combo.SelectedItem?.ToString();
            return string.IsNullOrWhiteSpace(val) || val.Equals("Todos", StringComparison.OrdinalIgnoreCase)
                ? null
                : val;
        }

        private static string ObtenerMensajeError(string? error) =>
            string.IsNullOrWhiteSpace(error) ? "Error desconocido del servidor." : error;

        private void NotificarUsuario(string mensaje, string titulo, MessageBoxIcon icono)
        {
            if (NotificarUsuarioOverride != null)
            {
                NotificarUsuarioOverride(mensaje, titulo, icono);
                return;
            }

            if (!IsDisposed)
                MessageBox.Show(this, mensaje, titulo, MessageBoxButtons.OK, icono);
        }

        private void pnlGrafico_Paint(object? sender, PaintEventArgs e)
        {
            if (pnlGrafico.Width < 10 || pnlGrafico.Height < 10)
                return;

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.Clear(UiTheme.Blanco);

            using var penBorde = new Pen(UiTheme.BordeSuave, 1f);
            g.DrawRectangle(penBorde, 0, 0, pnlGrafico.Width - 1, pnlGrafico.Height - 1);

            switch (tabReportes.SelectedIndex)
            {
                case 0:
                    DibujarGraficoOcupacionPeriodo(g);
                    break;
                case 1:
                    DibujarGraficoMensual(g);
                    break;
                case 2:
                    DibujarGraficoIngresos(g);
                    break;
                case 3:
                    DibujarGraficoPlatillosTop(g);
                    break;
                case 4:
                    DibujarGraficoPorEstado(
                        g,
                        "Reservaciones por estado",
                        _reservaciones
                            .GroupBy(r => string.IsNullOrWhiteSpace(r.Estado) ? "SinEstado" : r.Estado)
                            .OrderByDescending(gr => gr.Count())
                            .Select(gr => (gr.Key, gr.Count(), gr.Sum(x => x.CostoTotal)))
                            .ToList(),
                        "No hay reservaciones registradas para los filtros seleccionados.");
                    break;
                case 5:
                    DibujarGraficoPorEstado(
                        g,
                        "Pedidos de restaurante por estado",
                        _pedidos
                            .GroupBy(p => string.IsNullOrWhiteSpace(p.EstadoPedido) ? "SinEstado" : p.EstadoPedido)
                            .OrderByDescending(gr => gr.Count())
                            .Select(gr => (gr.Key, gr.Count(), gr.Sum(x => x.Total)))
                            .ToList(),
                        "No hay pedidos de restaurante para los filtros seleccionados.");
                    break;
                default:
                    DibujarEstadoVacio(g, "Resumen gráfico", "Seleccione una pestaña para visualizar los datos.");
                    break;
            }
        }

        private void DibujarGraficoOcupacionPeriodo(Graphics g)
        {
            var dias = _ocupacionPeriodo?.ResumenPorDia;
            string titulo = _ocupacionPeriodo == null
                ? "Ocupación diaria del período"
                : $"Ocupación diaria · {_ocupacionPeriodo.FechaInicio:dd/MM/yyyy} - {_ocupacionPeriodo.FechaFin:dd/MM/yyyy}";

            if (dias == null || dias.Count == 0)
            {
                DibujarEstadoVacio(g, titulo, "No hay datos de ocupación diaria para el período seleccionado.");
                return;
            }

            int areaX = 24;
            int areaY = 44;
            int areaW = Math.Max(60, pnlGrafico.Width - 48);
            int areaH = Math.Max(28, pnlGrafico.Height - 76);

            bool mostrarLeyenda = (areaX + areaW) >= 340;
            DibujarEncabezadoGrafico(g, titulo, mostrarLeyenda ? 185 : 0);

            if (mostrarLeyenda)
                DibujarLeyendaDosSeries(g, areaX + areaW, 14, "Ocupadas", UiTheme.Primario, "Reservadas", UiTheme.DoradoHotel);
            DibujarLineasReferencia(g, areaX, areaY, areaW, areaH);

            int maxTotal = Math.Max(1, dias.Max(d => d.Ocupadas + d.Reservadas));
            float slotW = (float)areaW / dias.Count;
            float gap = Math.Min(6f, slotW * 0.22f);
            float barW = Math.Max(2f, slotW - gap);
            int maxEtiquetas = Math.Max(1, areaW / 46);
            int pasoEtiqueta = Math.Max(1, (int)Math.Ceiling((double)dias.Count / maxEtiquetas));

            using var bOcup = new SolidBrush(UiTheme.Primario);
            using var bRes = new SolidBrush(UiTheme.DoradoHotel);
            using var bOscuro = new SolidBrush(UiTheme.TextoOscuro);
            using var bSuave = new SolidBrush(UiTheme.TextoSuave);
            using var fontLabel = new Font("Segoe UI", 7.75f);
            using var fontValor = new Font("Segoe UI", 7.75f, FontStyle.Bold);
            using var sfCentro = new StringFormat { Alignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };

            for (int i = 0; i < dias.Count; i++)
            {
                var d = dias[i];
                int ocup = Math.Max(0, d.Ocupadas);
                int res = Math.Max(0, d.Reservadas);
                int totalDia = ocup + res;
                float x = areaX + i * slotW + gap * 0.5f;

                float hOcup = ocup > 0 ? Math.Max(1.5f, (float)ocup / maxTotal * areaH) : 0f;
                float hRes = res > 0 ? Math.Max(1.5f, (float)res / maxTotal * areaH) : 0f;
                if (hOcup + hRes > areaH)
                {
                    float escala = areaH / (hOcup + hRes);
                    hOcup *= escala;
                    hRes *= escala;
                }

                float yOcup = areaY + areaH - hOcup;
                float yRes = yOcup - hRes;

                if (hOcup > 0f)
                    g.FillRectangle(bOcup, x, yOcup, barW, hOcup);
                if (hRes > 0f)
                    g.FillRectangle(bRes, x, yRes, barW, hRes);

                if (barW >= 18f && totalDia > 0)
                {
                    var rectVal = new RectangleF(x - 6f, Math.Max(28f, yRes - 15f), barW + 12f, 14f);
                    g.DrawString(totalDia.ToString(), fontValor, bOscuro, rectVal, sfCentro);
                }

                if (i % pasoEtiqueta == 0 || i == dias.Count - 1)
                {
                    float anchoLabel = Math.Max(38f, slotW * pasoEtiqueta);
                    var rectLbl = new RectangleF(x + barW * 0.5f - anchoLabel * 0.5f, areaY + areaH + 5f, anchoLabel, 18f);
                    g.DrawString(d.Fecha.ToString("dd/MM"), fontLabel, bSuave, rectLbl, sfCentro);
                }
            }
        }

        private void DibujarGraficoMensual(Graphics g)
        {
            string titulo = $"Facturación mensual · {numAnio.Value}";
            if (_mensual.Count == 0)
            {
                DibujarEstadoVacio(g, titulo, "No hay reservaciones facturadas para el año seleccionado.");
                return;
            }

            decimal maxMonto = Math.Max(1m, _mensual.Max(m => m.TotalFacturado));
            var barras = _mensual.Select(m =>
            {
                string mesCorto = m.MesNombre.Length > 3 ? m.MesNombre[..3] : m.MesNombre;
                bool esPico = m.TotalFacturado == maxMonto && maxMonto > 0m;
                return (
                    Etiqueta: $"{mesCorto} ({m.CantidadReservaciones})",
                    ValorTexto: m.TotalFacturado.ToString("C0"),
                    Valor: m.TotalFacturado,
                    ColorBarra: esPico ? UiTheme.DoradoHotel : UiTheme.Primario);
            }).ToList();

            DibujarBarrasSimples(g, titulo, barras);
        }

        private void DibujarGraficoIngresos(Graphics g)
        {
            string titulo = _ingresos == null
                ? "Comparativa de ingresos del período"
                : $"Comparativa de ingresos · {_ingresos.FechaInicio:dd/MM/yyyy} - {_ingresos.FechaFin:dd/MM/yyyy}";

            if (_ingresos == null)
            {
                DibujarEstadoVacio(g, titulo, "No hay datos de ingresos para el período seleccionado.");
                return;
            }

            var barras = new List<(string Etiqueta, string ValorTexto, decimal Valor, Color ColorBarra)>
            {
                ("Pagos recibidos", _ingresos.TotalPagosRecibidos.ToString("C0"), _ingresos.TotalPagosRecibidos, UiTheme.Primario),
                ("Hospedaje proyectado", _ingresos.TotalHospedajeProyectado.ToString("C0"), _ingresos.TotalHospedajeProyectado, UiTheme.DoradoHotel),
                ("Consumos restaurante", _ingresos.TotalConsumosRestaurante.ToString("C0"), _ingresos.TotalConsumosRestaurante, UiTheme.ColoresEstado("Reservada").Punto)
            };

            DibujarBarrasSimples(g, titulo, barras);
        }

        private void DibujarGraficoPlatillosTop(Graphics g)
        {
            const string titulo = "Platillos más solicitados (cantidad y monto)";
            if (_platillosTop.Count == 0)
            {
                DibujarEstadoVacio(g, titulo, "No hay consumos de restaurante registrados para el período seleccionado.");
                return;
            }

            int maxCant = Math.Max(1, _platillosTop.Max(p => p.CantidadTotalSolicitada));
            var barras = _platillosTop.Take(10).Select(p =>
            {
                bool esPico = p.CantidadTotalSolicitada == maxCant && maxCant > 0;
                return (
                    Etiqueta: p.Nombre,
                    ValorTexto: $"{p.CantidadTotalSolicitada} · {p.MontoTotalGenerado:C0}",
                    Valor: (decimal)p.CantidadTotalSolicitada,
                    ColorBarra: esPico ? UiTheme.DoradoHotel : UiTheme.Primario);
            }).ToList();

            DibujarBarrasSimples(g, titulo, barras);
        }

        private void DibujarGraficoPorEstado(
            Graphics g,
            string titulo,
            List<(string Estado, int Cantidad, decimal Monto)> grupos,
            string mensajeVacio)
        {
            if (grupos.Count == 0)
            {
                DibujarEstadoVacio(g, titulo, mensajeVacio);
                return;
            }

            var barras = grupos.Select(item => (
                Etiqueta: UiTheme.EtiquetaEstadoLegible(item.Estado),
                ValorTexto: $"{item.Cantidad} ({item.Monto:C0})",
                Valor: (decimal)item.Cantidad,
                ColorBarra: UiTheme.ColoresEstado(item.Estado).Punto)).ToList();

            DibujarBarrasSimples(g, titulo, barras);
        }

        private void DibujarBarrasSimples(
            Graphics g,
            string titulo,
            List<(string Etiqueta, string ValorTexto, decimal Valor, Color ColorBarra)> barras)
        {
            DibujarEncabezadoGrafico(g, titulo);

            int areaX = 24;
            int areaY = 44;
            int areaW = Math.Max(60, pnlGrafico.Width - 48);
            int areaH = Math.Max(28, pnlGrafico.Height - 76);

            DibujarLineasReferencia(g, areaX, areaY, areaW, areaH);

            decimal maxValor = Math.Max(1m, barras.Max(b => b.Valor));
            float slotW = (float)areaW / Math.Max(1, barras.Count);
            float barW = Math.Clamp(slotW * 0.58f, 10f, 84f);

            using var fontLabel = new Font("Segoe UI", 8f);
            using var fontValor = new Font("Segoe UI", 8f, FontStyle.Bold);
            using var bOscuro = new SolidBrush(UiTheme.TextoOscuro);
            using var bSuave = new SolidBrush(UiTheme.TextoSuave);
            using var sfCentro = new StringFormat
            {
                Alignment = StringAlignment.Center,
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap
            };

            for (int i = 0; i < barras.Count; i++)
            {
                var item = barras[i];
                float slotX = areaX + i * slotW;
                float x = slotX + (slotW - barW) * 0.5f;
                decimal valorSeguro = Math.Max(0m, item.Valor);
                float h = valorSeguro > 0m
                    ? Math.Clamp((float)(valorSeguro / maxValor) * areaH, 2f, areaH)
                    : 2f;
                float y = areaY + (areaH - h);

                using var brushBarra = new SolidBrush(item.ColorBarra);
                g.FillRectangle(brushBarra, x, y, barW, h);

                var rectVal = new RectangleF(slotX + 2f, Math.Max(28f, y - 16f), Math.Max(10f, slotW - 4f), 15f);
                g.DrawString(item.ValorTexto, fontValor, bOscuro, rectVal, sfCentro);

                var rectLbl = new RectangleF(slotX + 2f, areaY + areaH + 5f, Math.Max(10f, slotW - 4f), 18f);
                g.DrawString(item.Etiqueta, fontLabel, bSuave, rectLbl, sfCentro);
            }
        }

        private void DibujarEncabezadoGrafico(Graphics g, string titulo, int margenDerecho = 0)
        {
            using var fontTitulo = new Font("Georgia", 10.5f);
            using var bOscuro = new SolidBrush(UiTheme.TextoOscuro);
            using var sf = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };
            var rect = new RectangleF(16, 10, Math.Max(60, pnlGrafico.Width - 32 - margenDerecho), 24);
            g.DrawString(titulo, fontTitulo, bOscuro, rect, sf);
        }

        private void DibujarEstadoVacio(Graphics g, string titulo, string mensaje)
        {
            DibujarEncabezadoGrafico(g, titulo);
            using var fontLabel = new Font("Segoe UI", 8.75f);
            using var bSuave = new SolidBrush(UiTheme.TextoSuave);
            var rect = new RectangleF(16, 44, Math.Max(60, pnlGrafico.Width - 32), Math.Max(24, pnlGrafico.Height - 54));
            g.DrawString(mensaje, fontLabel, bSuave, rect);
        }

        private static void DibujarLineasReferencia(Graphics g, int areaX, int areaY, int areaW, int areaH)
        {
            using var penGrid = new Pen(Color.FromArgb(238, 234, 226), 1f);
            for (int step = 0; step <= 3; step++)
            {
                int gy = areaY + (areaH * step / 3);
                g.DrawLine(penGrid, areaX, gy, areaX + areaW, gy);
            }
        }

        private static void DibujarLeyendaDosSeries(
            Graphics g,
            int rightEdge,
            int y,
            string etiqueta1,
            Color color1,
            string etiqueta2,
            Color color2)
        {
            if (rightEdge < 340)
                return;

            using var font = new Font("Segoe UI", 8f);
            using var bTexto = new SolidBrush(UiTheme.TextoSuave);
            using var b1 = new SolidBrush(color1);
            using var b2 = new SolidBrush(color2);

            SizeF s2 = g.MeasureString(etiqueta2, font);
            SizeF s1 = g.MeasureString(etiqueta1, font);

            float x2 = rightEdge - s2.Width;
            g.FillRectangle(b2, x2 - 14f, y + 3f, 10f, 10f);
            g.DrawString(etiqueta2, font, bTexto, x2, y);

            float x1 = x2 - 24f - s1.Width;
            g.FillRectangle(b1, x1 - 14f, y + 3f, 10f, 10f);
            g.DrawString(etiqueta1, font, bTexto, x1, y);
        }
    }
}
