using System.ComponentModel;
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
        private readonly ToolTip _toolTip;

        private ReporteOcupacionPeriodoModel? _ocupacionPeriodo;
        private List<ResumenMensualOcupacionModel>? _mensual;
        private ReporteIngresosModel? _ingresos;
        private List<PlatilloMasSolicitadoModel>? _platillosTop;
        private List<ReservacionModel>? _reservaciones;
        private List<PedidoRestauranteModel>? _pedidos;
        private readonly List<string> _seccionesFallidasUltimaCarga = new();
        private int? _anioCargado;

        private int _versionCarga;
        private bool _ajustandoLayout;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        internal Action<string, string, MessageBoxIcon>? NotificarUsuarioOverride { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        internal Func<string, string, DialogResult>? ConfirmarUsuarioOverride { get; set; }

        public FrmReportesOcupacion()
        {
            InitializeComponent();

            components ??= new Container();
            _toolTip = new ToolTip(components);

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
            UiTheme.ConfigurarFormatoEstado(cboEstadoReserva);
            UiTheme.ConfigurarFormatoEstado(cboEstadoPedido);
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

            btnExcel.Enabled = false;
            btnPdf.Enabled = false;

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
                ("Monto", "Monto", 16, 102, "C2"));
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
                ("CostoTotal", "Total", 10, 100, "C2"),
                ("SaldoPendiente", "Saldo", 10, 100, "C2"));

            UiTheme.ConfigurarColumnas(dgvPedidosRep,
                ("Id", "ID", 7, 46, null),
                ("FechaPedido", "Fecha", 15, 112, null),
                ("FechaHoraDeseada", "Entrega", 15, 112, null),
                ("CodigoReservacion", "Reserva", 12, 88, null),
                ("HabitacionNumero", "Habitación", 9, 70, null),
                ("ClienteNombre", "Huésped", 15, 105, null),
                ("EsRoomService", "Servicio", 11, 86, null),
                ("EstadoPedido", "Estado", 11, 90, null),
                ("Total", "Total", 10, 98, "C2"));
            dgvPedidosRep.CellFormatting += DgvPedidosRep_CellFormatting;
        }

        private void EstilizarBarraResumen(Label lbl)
        {
            UiTheme.EstilizarBloqueResumen(lbl);
            lbl.AutoEllipsis = true;
            _toolTip.SetToolTip(lbl, lbl.Text);
        }

        private void ActualizarResumen(Label lbl, string texto)
        {
            lbl.Text = texto;
            _toolTip.SetToolTip(lbl, texto);
        }

        private void DgvIngresos_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string prop = dgvIngresos.Columns[e.ColumnIndex].DataPropertyName;
            var pago = dgvIngresos.Rows[e.RowIndex].DataBoundItem as PagoModel;
            if (pago == null) return;

            if (prop == "FechaPago")
            {
                e.Value = ExportadorReportes.FormatearFechaLocal(pago.FechaPago);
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
                e.Value = ExportadorReportes.FormatearComprobantePago(pago);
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
                e.Value = ExportadorReportes.FormatearFechaLocal(ped.FechaPedido);
                e.FormattingApplied = true;
            }
            else if (prop == "FechaHoraDeseada")
            {
                e.Value = ExportadorReportes.FormatearFechaLocal(ped.FechaHoraDeseada);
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
                int anchoDispTabs = Math.Max(LogicalToDeviceUnits(240), tabReportes.ClientSize.Width - LogicalToDeviceUnits(12));
                int minAnchoTab = Math.Min(LogicalToDeviceUnits(108), Math.Max(40, anchoDispTabs / cantTabs));
                int anchoTab = Math.Clamp(anchoDispTabs / cantTabs, minAnchoTab, LogicalToDeviceUnits(164));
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
            if (!ConfirmarExportacionDisponible("Excel"))
                return;

            using var sfd = new SaveFileDialog
            {
                Filter = "Excel (*.xlsx)|*.xlsx",
                FileName = $"ReporteHotel_{DateTime.Now:yyyyMMdd}.xlsx"
            };
            if (sfd.ShowDialog(this) != DialogResult.OK)
                return;

            EjecutarExportacionArchivo(sfd.FileName, esPdf: false);
        }

        private void btnPdf_Click(object? sender, EventArgs e)
        {
            if (!ConfirmarExportacionDisponible("PDF"))
                return;

            using var sfd = new SaveFileDialog
            {
                Filter = "PDF (*.pdf)|*.pdf",
                FileName = $"ReporteHotel_{DateTime.Now:yyyyMMdd}.pdf"
            };
            if (sfd.ShowDialog(this) != DialogResult.OK)
                return;

            EjecutarExportacionArchivo(sfd.FileName, esPdf: true);
        }

        internal bool ConfirmarExportacionDisponible(string formato)
        {
            if (!TieneAlgunReporteCargado())
            {
                NotificarUsuario(
                    "No hay reportes cargados disponibles para exportar. Genere los reportes primero.",
                    "Exportación",
                    MessageBoxIcon.Warning);
                return false;
            }

            if (_seccionesFallidasUltimaCarga.Count > 0)
            {
                string mensaje =
                    $"Los siguientes reportes fallaron al cargar y se omitirán del archivo {formato}:\n\n• " +
                    string.Join("\n• ", _seccionesFallidasUltimaCarga) +
                    "\n\n¿Desea exportar los reportes cargados de todos modos?";
                if (ConfirmarUsuario(mensaje, "Exportación parcial") != DialogResult.Yes)
                    return false;
            }

            return true;
        }

        internal bool EjecutarExportacionArchivo(string rutaArchivo, bool esPdf)
        {
            UseWaitCursor = true;
            try
            {
                if (esPdf)
                {
                    ExportadorReportes.ExportarPdf(
                        rutaArchivo,
                        _mensual,
                        _ingresos,
                        _platillosTop,
                        _ocupacionPeriodo,
                        _reservaciones,
                        _pedidos);
                }
                else
                {
                    ExportadorReportes.ExportarExcel(
                        rutaArchivo,
                        _mensual,
                        _ingresos,
                        _platillosTop,
                        _ocupacionPeriodo,
                        _reservaciones,
                        _pedidos);
                }

                string formato = esPdf ? "PDF" : "Excel";
                string aviso = _seccionesFallidasUltimaCarga.Count > 0
                    ? $"Reporte exportado a {formato} correctamente (se omitieron {_seccionesFallidasUltimaCarga.Count} sección(es) que no pudieron cargarse)."
                    : $"Reporte exportado a {formato} correctamente.";
                NotificarUsuario(aviso, "Exportación", MessageBoxIcon.Information);
                return true;
            }
            catch (Exception ex)
            {
                string formato = esPdf ? "PDF" : "Excel";
                NotificarUsuario($"No se pudo exportar el archivo {formato}: {ex.Message}", "Error de exportación", MessageBoxIcon.Error);
                return false;
            }
            finally
            {
                if (!IsDisposed)
                    UseWaitCursor = false;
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
                _seccionesFallidasUltimaCarga.Clear();

                var resPeriodo = await tPeriodo;
                if (resPeriodo.Success && resPeriodo.Data != null)
                {
                    _ocupacionPeriodo = resPeriodo.Data;
                    ActualizarResumen(
                        lblResumenOcupacionPeriodo,
                        $"Ocupación: {_ocupacionPeriodo.PorcentajeOcupacionPeriodo:0.0}% | Compromiso: {_ocupacionPeriodo.PorcentajeCompromisoPeriodo:0.0}% | Noches ocupadas: {_ocupacionPeriodo.NochesOcupadas} · Reservadas: {_ocupacionPeriodo.NochesReservadas} · Libres: {_ocupacionPeriodo.NochesLibres} · Fuera de servicio: {_ocupacionPeriodo.NochesFueraDeServicio} | Habitaciones activas: {_ocupacionPeriodo.HabitacionesActivas}");
                    dgvOcupacionDia.DataSource = _ocupacionPeriodo.ResumenPorDia;
                    dgvOcupacionHab.DataSource = _ocupacionPeriodo.DetallePorHabitacion;
                }
                else
                {
                    _ocupacionPeriodo = null;
                    ActualizarResumen(lblResumenOcupacionPeriodo, "No se pudo cargar la ocupación del período.");
                    dgvOcupacionDia.DataSource = new List<OcupacionDiaResumenModel>();
                    dgvOcupacionHab.DataSource = new List<OcupacionHabitacionResumenModel>();
                    _seccionesFallidasUltimaCarga.Add("Ocupación por período");
                    errores.Add($"Ocupación por período: {ObtenerMensajeError(resPeriodo.Error)}");
                }

                var resMensual = await tMensual;
                if (resMensual.Success && resMensual.Data != null)
                {
                    _mensual = resMensual.Data;
                    _anioCargado = anio;
                    dgvMensual.DataSource = _mensual;
                }
                else
                {
                    _mensual = null;
                    _anioCargado = null;
                    dgvMensual.DataSource = new List<ResumenMensualOcupacionModel>();
                    _seccionesFallidasUltimaCarga.Add("Ocupación mensual");
                    errores.Add($"Ocupación mensual: {ObtenerMensajeError(resMensual.Error)}");
                }

                var resIng = await tIngresos;
                if (resIng.Success && resIng.Data != null)
                {
                    _ingresos = resIng.Data;
                    ActualizarResumen(
                        lblResumenIngresos,
                        $"Pagos recibidos: {_ingresos.TotalPagosRecibidos:C2} ({_ingresos.CantidadTransacciones} transacciones) | Hospedaje proyectado: {_ingresos.TotalHospedajeProyectado:C2} | Restaurante: {_ingresos.TotalConsumosRestaurante:C2}");
                    dgvIngresos.DataSource = _ingresos.DetallePagos;
                }
                else
                {
                    _ingresos = null;
                    ActualizarResumen(lblResumenIngresos, "No se pudo cargar el resumen de ingresos.");
                    dgvIngresos.DataSource = new List<PagoModel>();
                    _seccionesFallidasUltimaCarga.Add("Ingresos y pagos");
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
                    _platillosTop = null;
                    dgvPlatillosTop.DataSource = new List<PlatilloMasSolicitadoModel>();
                    _seccionesFallidasUltimaCarga.Add("Platillos más solicitados");
                    errores.Add($"Platillos más solicitados: {ObtenerMensajeError(resTop.Error)}");
                }

                var resReservas = await tReservas;
                if (resReservas.Success && resReservas.Data != null)
                {
                    _reservaciones = resReservas.Data;
                    decimal totalFact = _reservaciones.Sum(r => r.CostoTotal);
                    decimal totalSaldo = _reservaciones.Sum(r => r.SaldoPendiente);
                    ActualizarResumen(
                        lblResumenReservasRep,
                        $"Reservaciones: {_reservaciones.Count} | Facturado: {totalFact:C2} | Saldo pendiente: {totalSaldo:C2}");
                    dgvReservacionesRep.DataSource = _reservaciones;
                }
                else
                {
                    _reservaciones = null;
                    ActualizarResumen(lblResumenReservasRep, "No se pudieron cargar las reservaciones del período.");
                    dgvReservacionesRep.DataSource = new List<ReservacionModel>();
                    _seccionesFallidasUltimaCarga.Add("Reservaciones");
                    errores.Add($"Reservaciones: {ObtenerMensajeError(resReservas.Error)}");
                }

                var resPedidos = await tPedidos;
                if (resPedidos.Success && resPedidos.Data != null)
                {
                    _pedidos = resPedidos.Data;
                    decimal totalPed = _pedidos.Sum(p => p.Total);
                    int roomSvc = _pedidos.Count(p => p.EsRoomService);
                    ActualizarResumen(
                        lblResumenPedidosRep,
                        $"Pedidos: {_pedidos.Count} (Room Service: {roomSvc} · Salón: {_pedidos.Count - roomSvc}) | Monto total: {totalPed:C2}");
                    dgvPedidosRep.DataSource = _pedidos;
                }
                else
                {
                    _pedidos = null;
                    ActualizarResumen(lblResumenPedidosRep, "No se pudieron cargar los pedidos de restaurante.");
                    dgvPedidosRep.DataSource = new List<PedidoRestauranteModel>();
                    _seccionesFallidasUltimaCarga.Add("Pedidos restaurante");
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
                    LimpiarDatosPorErrorGeneral();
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

        private void LimpiarDatosPorErrorGeneral()
        {
            _ocupacionPeriodo = null;
            _mensual = null;
            _anioCargado = null;
            _ingresos = null;
            _platillosTop = null;
            _reservaciones = null;
            _pedidos = null;
            _seccionesFallidasUltimaCarga.Clear();
            _seccionesFallidasUltimaCarga.AddRange(new[]
            {
                "Ocupación por período",
                "Ocupación mensual",
                "Ingresos y pagos",
                "Platillos más solicitados",
                "Reservaciones",
                "Pedidos restaurante"
            });

            ActualizarResumen(lblResumenOcupacionPeriodo, "No se pudo cargar la ocupación del período.");
            ActualizarResumen(lblResumenIngresos, "No se pudo cargar el resumen de ingresos.");
            ActualizarResumen(lblResumenReservasRep, "No se pudieron cargar las reservaciones del período.");
            ActualizarResumen(lblResumenPedidosRep, "No se pudieron cargar los pedidos de restaurante.");

            dgvOcupacionDia.DataSource = new List<OcupacionDiaResumenModel>();
            dgvOcupacionHab.DataSource = new List<OcupacionHabitacionResumenModel>();
            dgvMensual.DataSource = new List<ResumenMensualOcupacionModel>();
            dgvIngresos.DataSource = new List<PagoModel>();
            dgvPlatillosTop.DataSource = new List<PlatilloMasSolicitadoModel>();
            dgvReservacionesRep.DataSource = new List<ReservacionModel>();
            dgvPedidosRep.DataSource = new List<PedidoRestauranteModel>();
            pnlGrafico.Invalidate();
        }

        private bool TieneAlgunReporteCargado() =>
            _ocupacionPeriodo != null ||
            _mensual != null ||
            _ingresos != null ||
            _platillosTop != null ||
            _reservaciones != null ||
            _pedidos != null;

        private void EstablecerEstadoCarga(bool cargando)
        {
            btnGenerar.Enabled = !cargando;
            bool puedeExportar = !cargando && TieneAlgunReporteCargado();
            btnExcel.Enabled = puedeExportar;
            btnPdf.Enabled = puedeExportar;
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

        private DialogResult ConfirmarUsuario(string mensaje, string titulo)
        {
            if (ConfirmarUsuarioOverride != null)
                return ConfirmarUsuarioOverride(mensaje, titulo);

            return IsDisposed
                ? DialogResult.No
                : MessageBox.Show(this, mensaje, titulo, MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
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
                        (_reservaciones ?? new List<ReservacionModel>())
                            .Where(r => r != null)
                            .GroupBy(r => string.IsNullOrWhiteSpace(r.Estado) ? "Sin estado" : r.Estado)
                            .OrderByDescending(gr => gr.Count())
                            .Select(gr => (gr.Key, gr.Count(), gr.Sum(x => x.CostoTotal)))
                            .ToList(),
                        "No hay reservaciones registradas para los filtros seleccionados.");
                    break;
                case 5:
                    DibujarGraficoPorEstado(
                        g,
                        "Pedidos de restaurante por estado",
                        (_pedidos ?? new List<PedidoRestauranteModel>())
                            .Where(p => p != null)
                            .GroupBy(p => string.IsNullOrWhiteSpace(p.EstadoPedido) ? "Sin estado" : p.EstadoPedido)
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

        private (int AreaX, int AreaY, int AreaW, int AreaH, float PadTop, float TituloH, float ValorH, float LabelH)
            CalcularMetricasGrafico(Graphics g, Font fontTitulo, Font fontValor, Font fontLabel)
        {
            int padX = LogicalToDeviceUnits(20);
            int padTop = LogicalToDeviceUnits(8);
            int padBottom = LogicalToDeviceUnits(6);
            float tituloH = fontTitulo.GetHeight(g);
            float valorH = fontValor.GetHeight(g);
            float labelH = fontLabel.GetHeight(g);

            int areaX = padX;
            int areaY = (int)Math.Ceiling(padTop + tituloH + valorH + LogicalToDeviceUnits(8));
            int areaW = Math.Max(LogicalToDeviceUnits(60), pnlGrafico.Width - padX * 2);
            int areaH = Math.Max(LogicalToDeviceUnits(24), pnlGrafico.Height - areaY - (int)Math.Ceiling(labelH) - padBottom - LogicalToDeviceUnits(6));

            return (areaX, areaY, areaW, areaH, padTop, tituloH, valorH, labelH);
        }

        private void DibujarGraficoOcupacionPeriodo(Graphics g)
        {
            var dias = _ocupacionPeriodo?.ResumenPorDia?.Where(d => d != null).ToList();
            string titulo = _ocupacionPeriodo == null
                ? "Ocupación diaria del período"
                : $"Ocupación diaria · {_ocupacionPeriodo.FechaInicio:dd/MM/yyyy} - {_ocupacionPeriodo.FechaFin:dd/MM/yyyy}";

            if (dias == null || dias.Count == 0)
            {
                DibujarEstadoVacio(g, titulo, "No hay datos de ocupación diaria para el período seleccionado.");
                return;
            }

            using var fontTitulo = new Font("Segoe UI", 10f, FontStyle.Bold);
            using var fontLabel = new Font("Segoe UI", 7.75f);
            using var fontValor = new Font("Segoe UI", 7.75f, FontStyle.Bold);
            using var fontLeyenda = new Font("Segoe UI", 8f);
            using var bOcup = new SolidBrush(UiTheme.Primario);
            using var bRes = new SolidBrush(UiTheme.DoradoHotel);
            using var bOscuro = new SolidBrush(UiTheme.TextoOscuro);
            using var bSuave = new SolidBrush(UiTheme.TextoSuave);
            using var sfCentro = new StringFormat { Alignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };

            var m = CalcularMetricasGrafico(g, fontTitulo, fontValor, fontLabel);
            float anchoLeyenda = MedirLeyendaDosSeries(g, fontLeyenda, "Ocupadas", "Reservadas");
            bool mostrarLeyenda = pnlGrafico.Width >= anchoLeyenda + LogicalToDeviceUnits(210);
            int margenDerecho = mostrarLeyenda ? (int)Math.Ceiling(anchoLeyenda) + LogicalToDeviceUnits(12) : 0;

            DibujarEncabezadoGrafico(g, titulo, fontTitulo, bOscuro, m.PadTop, m.TituloH, margenDerecho);
            if (mostrarLeyenda)
            {
                float leyendaY = m.PadTop + Math.Max(0f, (m.TituloH - fontLeyenda.GetHeight(g)) * 0.5f);
                DibujarLeyendaDosSeries(g, fontLeyenda, m.AreaX + m.AreaW, leyendaY, "Ocupadas", UiTheme.Primario, "Reservadas", UiTheme.DoradoHotel);
            }

            DibujarLineasReferencia(g, m.AreaX, m.AreaY, m.AreaW, m.AreaH);

            int maxTotal = Math.Max(1, dias.Max(d => Math.Max(0, d.Ocupadas) + Math.Max(0, d.Reservadas)));
            float slotW = (float)m.AreaW / dias.Count;
            float gap = Math.Min(LogicalToDeviceUnits(6), slotW * 0.22f);
            float barW = Math.Max(2f, slotW - gap);

            float anchoMinEtiqueta = g.MeasureString("31/12", fontLabel).Width + LogicalToDeviceUnits(10);
            float anchoMinValor = g.MeasureString("99", fontValor).Width;
            int maxEtiquetas = Math.Max(1, (int)(m.AreaW / Math.Max(1f, anchoMinEtiqueta)));
            int pasoEtiqueta = Math.Max(1, (int)Math.Ceiling((double)dias.Count / maxEtiquetas));
            float labelY = m.AreaY + m.AreaH + LogicalToDeviceUnits(4);
            float minValY = m.PadTop + m.TituloH + LogicalToDeviceUnits(2);

            for (int i = 0; i < dias.Count; i++)
            {
                var d = dias[i];
                int ocup = Math.Max(0, d.Ocupadas);
                int res = Math.Max(0, d.Reservadas);
                int totalDia = ocup + res;
                float x = m.AreaX + i * slotW + gap * 0.5f;

                float hOcup = ocup > 0 ? Math.Max(1.5f, (float)ocup / maxTotal * m.AreaH) : 0f;
                float hRes = res > 0 ? Math.Max(1.5f, (float)res / maxTotal * m.AreaH) : 0f;
                if (hOcup + hRes > m.AreaH)
                {
                    float escala = m.AreaH / (hOcup + hRes);
                    hOcup *= escala;
                    hRes *= escala;
                }

                float yOcup = m.AreaY + m.AreaH - hOcup;
                float yRes = yOcup - hRes;

                if (hOcup > 0f)
                    g.FillRectangle(bOcup, x, yOcup, barW, hOcup);
                if (hRes > 0f)
                    g.FillRectangle(bRes, x, yRes, barW, hRes);

                if (barW >= anchoMinValor && totalDia > 0)
                {
                    float valW = barW + LogicalToDeviceUnits(12);
                    float valX = Math.Clamp(x + barW * 0.5f - valW * 0.5f, 2f, Math.Max(2f, pnlGrafico.Width - 2f - valW));
                    var rectVal = new RectangleF(valX, Math.Max(minValY, yRes - m.ValorH - 2f), valW, m.ValorH + 2f);
                    g.DrawString(totalDia.ToString(), fontValor, bOscuro, rectVal, sfCentro);
                }

                bool esUltimo = i == dias.Count - 1;
                bool esPaso = i % pasoEtiqueta == 0;
                bool chocaConUltimo = !esUltimo && (dias.Count - 1 - i) * slotW < anchoMinEtiqueta;
                if (esUltimo || (esPaso && !chocaConUltimo))
                {
                    float anchoLabel = Math.Min(Math.Max(anchoMinEtiqueta, slotW * pasoEtiqueta), Math.Max(16f, pnlGrafico.Width - 4f));
                    float lblX = Math.Clamp(x + barW * 0.5f - anchoLabel * 0.5f, 2f, Math.Max(2f, pnlGrafico.Width - 2f - anchoLabel));
                    var rectLbl = new RectangleF(lblX, labelY, anchoLabel, m.LabelH + 2f);
                    g.DrawString(d.Fecha.ToString("dd/MM"), fontLabel, bSuave, rectLbl, sfCentro);
                }
            }
        }

        private void DibujarGraficoMensual(Graphics g)
        {
            int anioTitulo = _anioCargado ?? (int)numAnio.Value;
            string titulo = $"Facturación mensual · {anioTitulo}";
            var listaMensual = _mensual?.Where(m => m != null).ToList();
            if (listaMensual == null || listaMensual.Count == 0)
            {
                DibujarEstadoVacio(g, titulo, "No hay reservaciones facturadas para el año seleccionado.");
                return;
            }

            decimal maxMonto = Math.Max(1m, listaMensual.Max(m => Math.Max(0m, m.TotalFacturado)));
            var barras = listaMensual.Select(m =>
            {
                string mesNombre = m.MesNombre ?? string.Empty;
                string mesCorto = mesNombre.Length > 3 ? mesNombre[..3] : mesNombre;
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
            var listaPlatillos = _platillosTop?.Where(p => p != null).ToList();
            if (listaPlatillos == null || listaPlatillos.Count == 0)
            {
                DibujarEstadoVacio(g, titulo, "No hay consumos de restaurante registrados para el período seleccionado.");
                return;
            }

            int maxCant = Math.Max(1, listaPlatillos.Max(p => Math.Max(0, p.CantidadTotalSolicitada)));
            var barras = listaPlatillos.Take(10).Select(p =>
            {
                bool esPico = p.CantidadTotalSolicitada == maxCant && maxCant > 0;
                return (
                    Etiqueta: p.Nombre ?? string.Empty,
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
            using var fontTitulo = new Font("Segoe UI", 10f, FontStyle.Bold);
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

            var m = CalcularMetricasGrafico(g, fontTitulo, fontValor, fontLabel);
            DibujarEncabezadoGrafico(g, titulo, fontTitulo, bOscuro, m.PadTop, m.TituloH);
            DibujarLineasReferencia(g, m.AreaX, m.AreaY, m.AreaW, m.AreaH);

            decimal maxValor = Math.Max(1m, barras.Max(b => Math.Max(0m, b.Valor)));
            float slotW = (float)m.AreaW / Math.Max(1, barras.Count);
            float barW = Math.Clamp(slotW * 0.58f, LogicalToDeviceUnits(10), LogicalToDeviceUnits(84));
            float minValY = m.PadTop + m.TituloH + LogicalToDeviceUnits(2);
            float labelY = m.AreaY + m.AreaH + LogicalToDeviceUnits(4);

            for (int i = 0; i < barras.Count; i++)
            {
                var item = barras[i];
                float slotX = m.AreaX + i * slotW;
                float x = slotX + (slotW - barW) * 0.5f;
                decimal valorSeguro = Math.Max(0m, item.Valor);
                float h = valorSeguro > 0m
                    ? Math.Clamp((float)(valorSeguro / maxValor) * m.AreaH, 2f, m.AreaH)
                    : 2f;
                float y = m.AreaY + (m.AreaH - h);

                using var brushBarra = new SolidBrush(item.ColorBarra);
                g.FillRectangle(brushBarra, x, y, barW, h);

                var rectVal = new RectangleF(slotX + 2f, Math.Max(minValY, y - m.ValorH - 2f), Math.Max(10f, slotW - 4f), m.ValorH + 2f);
                g.DrawString(item.ValorTexto, fontValor, bOscuro, rectVal, sfCentro);

                var rectLbl = new RectangleF(slotX + 2f, labelY, Math.Max(10f, slotW - 4f), m.LabelH + 2f);
                g.DrawString(item.Etiqueta, fontLabel, bSuave, rectLbl, sfCentro);
            }
        }

        private void DibujarEncabezadoGrafico(
            Graphics g,
            string titulo,
            Font fontTitulo,
            Brush brushOscuro,
            float padTop,
            float tituloH,
            int margenDerecho = 0)
        {
            int padX = LogicalToDeviceUnits(16);
            using var sf = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };
            var rect = new RectangleF(padX, padTop, Math.Max(60f, pnlGrafico.Width - padX * 2 - margenDerecho), tituloH + 2f);
            g.DrawString(titulo, fontTitulo, brushOscuro, rect, sf);
        }

        private void DibujarEstadoVacio(Graphics g, string titulo, string mensaje)
        {
            using var fontTitulo = new Font("Segoe UI", 10f, FontStyle.Bold);
            using var fontLabel = new Font("Segoe UI", 8.75f);
            using var bOscuro = new SolidBrush(UiTheme.TextoOscuro);
            using var bSuave = new SolidBrush(UiTheme.TextoSuave);

            int padX = LogicalToDeviceUnits(16);
            int padTop = LogicalToDeviceUnits(8);
            float tituloH = fontTitulo.GetHeight(g);

            DibujarEncabezadoGrafico(g, titulo, fontTitulo, bOscuro, padTop, tituloH);

            float msgY = padTop + tituloH + LogicalToDeviceUnits(10);
            var rect = new RectangleF(padX, msgY, Math.Max(60f, pnlGrafico.Width - padX * 2), Math.Max(20f, pnlGrafico.Height - msgY - LogicalToDeviceUnits(8)));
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

        private float MedirLeyendaDosSeries(Graphics g, Font font, string etiqueta1, string etiqueta2)
        {
            float swatch = LogicalToDeviceUnits(10);
            float gapSwatch = LogicalToDeviceUnits(4);
            float gapSeries = LogicalToDeviceUnits(14);
            float w1 = g.MeasureString(etiqueta1, font).Width;
            float w2 = g.MeasureString(etiqueta2, font).Width;
            return swatch + gapSwatch + w1 + gapSeries + swatch + gapSwatch + w2;
        }

        private void DibujarLeyendaDosSeries(
            Graphics g,
            Font font,
            int rightEdge,
            float y,
            string etiqueta1,
            Color color1,
            string etiqueta2,
            Color color2)
        {
            using var bTexto = new SolidBrush(UiTheme.TextoSuave);
            using var b1 = new SolidBrush(color1);
            using var b2 = new SolidBrush(color2);

            float swatch = LogicalToDeviceUnits(10);
            float gapSwatch = LogicalToDeviceUnits(4);
            float gapSeries = LogicalToDeviceUnits(14);
            float fontH = font.GetHeight(g);
            float swatchY = y + Math.Max(0f, (fontH - swatch) * 0.5f);

            SizeF s2 = g.MeasureString(etiqueta2, font);
            SizeF s1 = g.MeasureString(etiqueta1, font);

            float x2 = rightEdge - s2.Width;
            g.FillRectangle(b2, x2 - gapSwatch - swatch, swatchY, swatch, swatch);
            g.DrawString(etiqueta2, font, bTexto, x2, y);

            float x1 = x2 - gapSwatch - swatch - gapSeries - s1.Width;
            g.FillRectangle(b1, x1 - gapSwatch - swatch, swatchY, swatch, swatch);
            g.DrawString(etiqueta1, font, bTexto, x1, y);
        }
    }
}
