using Hotel.WindowsForms.Controllers;
using Hotel.WindowsForms.Helpers;
using Hotel.WindowsForms.Models;

namespace Hotel.WindowsForms.Views
{
    public partial class FrmReportesOcupacion : Form
    {
        private readonly ReportesMvcController? _ctrl;
        private List<ResumenMensualOcupacionModel> _mensual = new();
        private ReporteIngresosModel? _ingresos;
        private List<PlatilloMasSolicitadoModel> _platillosTop = new();

        public FrmReportesOcupacion()
        {
            InitializeComponent();
            dtpInicio.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpFin.Value = DateTime.Today;
            numAnio.Value = DateTime.Today.Year;
            UiTheme.ConfigurarColumnas(dgvMensual,
                ("Anio", "Ano", 16, 70, null),
                ("MesNombre", "Mes", 34, 140, null),
                ("CantidadReservaciones", "Reservaciones", 22, 100, null),
                ("TotalFacturado", "Total Facturado", 28, 120, "C2"));
            UiTheme.ConfigurarColumnas(dgvIngresos,
                ("FechaPago", "Fecha Pago", 24, 120, "dd/MM/yyyy HH:mm"),
                ("CodigoReservacion", "Reserva", 20, 105, null),
                ("MetodoPago", "Metodo", 22, 110, null),
                ("NumeroComprobante", "Comprobante", 18, 95, null),
                ("Monto", "Monto", 16, 85, "C2"));
            UiTheme.ConfigurarColumnas(dgvPlatillosTop,
                ("Nombre", "Platillo", 36, 160, null),
                ("Categoria", "Categoría", 24, 115, null),
                ("CantidadTotalSolicitada", "Cantidad", 18, 80, null),
                ("MontoTotalGenerado", "Monto generado", 22, 115, "C2"));

            UiTheme.AplicarEstiloFormulario(this);
            UiTheme.EstilizarBotonPrimario(btnGenerar);
            UiTheme.EstilizarBotonSecundario(btnExcel);
            UiTheme.EstilizarBotonSecundario(btnPdf);
        }

        public FrmReportesOcupacion(HotelAppContext app) : this()
        {
            _ctrl = new ReportesMvcController(app.Api);
        }

        private async void FrmReportesOcupacion_Load(object? sender, EventArgs e)
        {
            await CargarReportesAsync();
        }

        private async void btnGenerar_Click(object? sender, EventArgs e)
        {
            await CargarReportesAsync();
        }

        private void btnExcel_Click(object? sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog { Filter = "Excel (*.xlsx)|*.xlsx", FileName = $"ReporteHotel_{DateTime.Now:yyyyMMdd}.xlsx" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                ExportadorReportes.ExportarExcel(sfd.FileName, _mensual, _ingresos, _platillosTop);
                MessageBox.Show("Reporte exportado a Excel correctamente.", "Exportacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnPdf_Click(object? sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog { Filter = "PDF (*.pdf)|*.pdf", FileName = $"ReporteHotel_{DateTime.Now:yyyyMMdd}.pdf" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                ExportadorReportes.ExportarPdf(sfd.FileName, _mensual, _ingresos, _platillosTop);
                MessageBox.Show("Reporte exportado a PDF correctamente.", "Exportacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async Task CargarReportesAsync()
        {
            if (_ctrl == null) return;
            var inicio = DateOnly.FromDateTime(dtpInicio.Value);
            var fin = DateOnly.FromDateTime(dtpFin.Value);

            var resMensual = await _ctrl.ObtenerOcupacionMensualAsync((int)numAnio.Value);
            if (resMensual.Success && resMensual.Data != null)
            {
                _mensual = resMensual.Data;
                dgvMensual.DataSource = _mensual;
            }

            var resIng = await _ctrl.ObtenerIngresosAsync(inicio, fin);
            if (resIng.Success && resIng.Data != null)
            {
                _ingresos = resIng.Data;
                lblResumenIngresos.Text =
                    $"Pagos recibidos: {_ingresos.TotalPagosRecibidos:C2} | Hospedaje proyectado: {_ingresos.TotalHospedajeProyectado:C2} | Restaurante: {_ingresos.TotalConsumosRestaurante:C2}";
                dgvIngresos.DataSource = _ingresos.DetallePagos;
            }

            var resTop = await _ctrl.ObtenerPlatillosTopAsync(10);
            if (resTop.Success && resTop.Data != null)
            {
                _platillosTop = resTop.Data;
                dgvPlatillosTop.DataSource = _platillosTop;
            }

            pnlGrafico.Invalidate();
        }

        private void pnlGrafico_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            g.Clear(Color.White);

            using var penBorde = new Pen(UiTheme.BordeSuave, 1f);
            g.DrawRectangle(penBorde, 0, 0, pnlGrafico.Width - 1, pnlGrafico.Height - 1);

            using var fontTitulo = new Font("Georgia", 11.5f);
            using var fontLabel = new Font("Segoe UI", 8.25f);
            using var fontValor = new Font("Segoe UI", 8.25f, FontStyle.Bold);
            using var bOscuro = new SolidBrush(UiTheme.TextoOscuro);
            using var bSuave = new SolidBrush(UiTheme.TextoSuave);

            g.DrawString($"Facturación mensual · {numAnio.Value}", fontTitulo, bOscuro, 18, 12);

            if (_mensual.Count == 0)
            {
                g.DrawString("No hay reservaciones facturadas para el año seleccionado.", fontLabel, bSuave, 18, 48);
                return;
            }

            decimal maxMonto = Math.Max(1m, _mensual.Max(m => m.TotalFacturado));
            int areaX = 36;
            int areaY = 48;
            int areaW = Math.Max(200, pnlGrafico.Width - 72);
            int areaH = Math.Max(70, pnlGrafico.Height - 92);

            // Líneas horizontales suaves de referencia
            using var penGrid = new Pen(Color.FromArgb(238, 234, 226), 1f);
            for (int step = 0; step <= 3; step++)
            {
                int gy = areaY + (areaH * step / 3);
                g.DrawLine(penGrid, areaX, gy, areaX + areaW, gy);
            }

            int barW = Math.Max(28, Math.Min(64, areaW / Math.Max(1, _mensual.Count) - 18));
            using var brushBarra = new SolidBrush(UiTheme.Primario);
            using var brushPico = new SolidBrush(UiTheme.DoradoHotel);

            for (int i = 0; i < _mensual.Count; i++)
            {
                var item = _mensual[i];
                int h = (int)(item.TotalFacturado / maxMonto * areaH);
                int x = areaX + i * (barW + 18);
                int y = areaY + (areaH - h);

                bool esPico = item.TotalFacturado == maxMonto && maxMonto > 0;
                g.FillRectangle(esPico ? brushPico : brushBarra, x, y, barW, Math.Max(2, h));
                g.DrawString(item.TotalFacturado.ToString("C0"), fontValor, bOscuro, x, Math.Max(32, y - 16));
                string mesCorto = item.MesNombre.Length > 3 ? item.MesNombre[..3] : item.MesNombre;
                g.DrawString($"{mesCorto} ({item.CantidadReservaciones})", fontLabel, bSuave, x, areaY + areaH + 6);
            }
        }
    }
}
