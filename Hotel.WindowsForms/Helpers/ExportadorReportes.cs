using System.Globalization;
using ClosedXML.Excel;
using Hotel.WindowsForms.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Hotel.WindowsForms.Helpers
{
    public static class ExportadorReportes
    {
        static ExportadorReportes()
        {
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public static void ExportarExcel(
            string rutaArchivo,
            List<ResumenMensualOcupacionModel>? mensual,
            ReporteIngresosModel? ingresos,
            List<PlatilloMasSolicitadoModel>? platillosTop,
            ReporteOcupacionPeriodoModel? ocupacionPeriodo = null,
            List<ReservacionModel>? reservaciones = null,
            List<PedidoRestauranteModel>? pedidos = null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(rutaArchivo);

            var listaMensual = mensual?.Where(m => m != null).ToList();
            var listaPlatillos = platillosTop?.Where(p => p != null).ToList();
            var listaReservas = reservaciones?.Where(r => r != null).ToList();
            var listaPedidos = pedidos?.Where(p => p != null).ToList();

            using var wb = new XLWorkbook();

            if (ocupacionPeriodo != null)
            {
                var wsPer = wb.Worksheets.Add("Ocupación por Período");
                wsPer.Cell(1, 1).Value = "Período";
                wsPer.Cell(1, 2).Value = $"{ocupacionPeriodo.FechaInicio:yyyy-MM-dd} al {ocupacionPeriodo.FechaFin:yyyy-MM-dd}";
                wsPer.Cell(2, 1).Value = "Días";
                wsPer.Cell(2, 2).Value = ocupacionPeriodo.DiasPeriodo;
                wsPer.Cell(3, 1).Value = "Habitaciones activas";
                wsPer.Cell(3, 2).Value = ocupacionPeriodo.HabitacionesActivas;
                wsPer.Cell(4, 1).Value = "Fuera de servicio";
                wsPer.Cell(4, 2).Value = ocupacionPeriodo.HabitacionesFueraDeServicio;
                wsPer.Cell(5, 1).Value = "% Ocupación";
                wsPer.Cell(5, 2).Value = ocupacionPeriodo.PorcentajeOcupacionPeriodo / 100m;
                wsPer.Cell(5, 2).Style.NumberFormat.Format = "0.0%";
                wsPer.Cell(6, 1).Value = "% Compromiso";
                wsPer.Cell(6, 2).Value = ocupacionPeriodo.PorcentajeCompromisoPeriodo / 100m;
                wsPer.Cell(6, 2).Style.NumberFormat.Format = "0.0%";
                wsPer.Cell(7, 1).Value = "Noches ocupadas";
                wsPer.Cell(7, 2).Value = ocupacionPeriodo.NochesOcupadas;
                wsPer.Cell(8, 1).Value = "Noches reservadas";
                wsPer.Cell(8, 2).Value = ocupacionPeriodo.NochesReservadas;
                wsPer.Cell(9, 1).Value = "Noches libres";
                wsPer.Cell(9, 2).Value = ocupacionPeriodo.NochesLibres;
                wsPer.Cell(10, 1).Value = "Noches fuera de servicio";
                wsPer.Cell(10, 2).Value = ocupacionPeriodo.NochesFueraDeServicio;
                wsPer.Range(1, 1, 10, 1).Style.Font.Bold = true;

                wsPer.Cell(12, 1).Value = "Fecha";
                wsPer.Cell(12, 2).Value = "Ocupadas";
                wsPer.Cell(12, 3).Value = "Reservadas";
                wsPer.Cell(12, 4).Value = "Disponibles";
                wsPer.Cell(12, 5).Value = "Fuera de servicio";
                wsPer.Row(12).Style.Font.Bold = true;

                var dias = (ocupacionPeriodo.ResumenPorDia ?? new List<OcupacionDiaResumenModel>())
                    .Where(d => d != null)
                    .ToList();
                for (int i = 0; i < dias.Count; i++)
                {
                    var d = dias[i];
                    wsPer.Cell(i + 13, 1).Value = d.Fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                    wsPer.Cell(i + 13, 2).Value = d.Ocupadas;
                    wsPer.Cell(i + 13, 3).Value = d.Reservadas;
                    wsPer.Cell(i + 13, 4).Value = d.Disponibles;
                    wsPer.Cell(i + 13, 5).Value = d.FueraDeServicio;
                }
                wsPer.Columns().AdjustToContents();

                var wsHab = wb.Worksheets.Add("Ocupación por Habitación");
                wsHab.Cell(1, 1).Value = "Habitación";
                wsHab.Cell(1, 2).Value = "Piso";
                wsHab.Cell(1, 3).Value = "Tipo";
                wsHab.Cell(1, 4).Value = "Estado actual";
                wsHab.Cell(1, 5).Value = "Activa";
                wsHab.Cell(1, 6).Value = "Noches ocupadas";
                wsHab.Cell(1, 7).Value = "Noches reservadas";
                wsHab.Cell(1, 8).Value = "Noches disponibles";
                wsHab.Cell(1, 9).Value = "Fuera de servicio";
                wsHab.Cell(1, 10).Value = "% Ocupación";
                wsHab.Row(1).Style.Font.Bold = true;

                var habs = (ocupacionPeriodo.DetallePorHabitacion ?? new List<OcupacionHabitacionResumenModel>())
                    .Where(h => h != null)
                    .ToList();
                for (int i = 0; i < habs.Count; i++)
                {
                    var h = habs[i];
                    EstablecerTextoSeguro(wsHab.Cell(i + 2, 1), h.Numero);
                    wsHab.Cell(i + 2, 2).Value = h.Piso;
                    EstablecerTextoSeguro(wsHab.Cell(i + 2, 3), h.TipoHabitacion);
                    EstablecerTextoSeguro(wsHab.Cell(i + 2, 4), UiTheme.EtiquetaEstadoLegible(h.EstadoOperativoActual));
                    wsHab.Cell(i + 2, 5).Value = h.Activa ? "Sí" : "No";
                    wsHab.Cell(i + 2, 6).Value = h.NochesOcupadas;
                    wsHab.Cell(i + 2, 7).Value = h.NochesReservadas;
                    wsHab.Cell(i + 2, 8).Value = h.NochesDisponibles;
                    wsHab.Cell(i + 2, 9).Value = h.NochesFueraDeServicio;
                    wsHab.Cell(i + 2, 10).Value = h.PorcentajeOcupacion / 100m;
                    wsHab.Cell(i + 2, 10).Style.NumberFormat.Format = "0.0%";
                }
                wsHab.Columns().AdjustToContents();
            }

            if (listaMensual != null)
            {
                var wsMensual = wb.Worksheets.Add("Ocupación Mensual");
                wsMensual.Cell(1, 1).Value = "Año";
                wsMensual.Cell(1, 2).Value = "Mes";
                wsMensual.Cell(1, 3).Value = "Reservaciones";
                wsMensual.Cell(1, 4).Value = "Total Facturado";
                wsMensual.Row(1).Style.Font.Bold = true;

                for (int i = 0; i < listaMensual.Count; i++)
                {
                    var r = listaMensual[i];
                    wsMensual.Cell(i + 2, 1).Value = r.Anio;
                    EstablecerTextoSeguro(wsMensual.Cell(i + 2, 2), r.MesNombre);
                    wsMensual.Cell(i + 2, 3).Value = r.CantidadReservaciones;
                    wsMensual.Cell(i + 2, 4).Value = r.TotalFacturado;
                    wsMensual.Cell(i + 2, 4).Style.NumberFormat.Format = "₡#,##0.00";
                }
                wsMensual.Columns().AdjustToContents();
            }

            if (ingresos != null)
            {
                var wsIng = wb.Worksheets.Add("Ingresos y Pagos");
                wsIng.Cell(1, 1).Value = "Período";
                wsIng.Cell(1, 2).Value = $"{ingresos.FechaInicio:yyyy-MM-dd} al {ingresos.FechaFin:yyyy-MM-dd}";
                wsIng.Cell(2, 1).Value = "Total Pagos Recibidos";
                wsIng.Cell(2, 2).Value = ingresos.TotalPagosRecibidos;
                wsIng.Cell(2, 2).Style.NumberFormat.Format = "₡#,##0.00";
                wsIng.Cell(3, 1).Value = "Total Hospedaje Proyectado";
                wsIng.Cell(3, 2).Value = ingresos.TotalHospedajeProyectado;
                wsIng.Cell(3, 2).Style.NumberFormat.Format = "₡#,##0.00";
                wsIng.Cell(4, 1).Value = "Total Consumos Restaurante";
                wsIng.Cell(4, 2).Value = ingresos.TotalConsumosRestaurante;
                wsIng.Cell(4, 2).Style.NumberFormat.Format = "₡#,##0.00";
                wsIng.Cell(5, 1).Value = "Cantidad de Transacciones";
                wsIng.Cell(5, 2).Value = ingresos.CantidadTransacciones;
                wsIng.Range(1, 1, 5, 1).Style.Font.Bold = true;

                wsIng.Cell(7, 1).Value = "Fecha Pago";
                wsIng.Cell(7, 2).Value = "Reserva";
                wsIng.Cell(7, 3).Value = "Método";
                wsIng.Cell(7, 4).Value = "Comprobante";
                wsIng.Cell(7, 5).Value = "Monto";
                wsIng.Row(7).Style.Font.Bold = true;

                var pagos = (ingresos.DetallePagos ?? new List<PagoModel>()).Where(p => p != null).ToList();
                for (int i = 0; i < pagos.Count; i++)
                {
                    var p = pagos[i];
                    string comprobante = FormatearComprobantePago(p);
                    wsIng.Cell(i + 8, 1).Value = FormatearFechaExcelLocal(p.FechaPago);
                    EstablecerTextoSeguro(wsIng.Cell(i + 8, 2), string.IsNullOrWhiteSpace(p.CodigoReservacion) ? "-" : p.CodigoReservacion);
                    EstablecerTextoSeguro(wsIng.Cell(i + 8, 3), FormatearMetodoPago(p.MetodoPago));
                    EstablecerTextoSeguro(wsIng.Cell(i + 8, 4), comprobante);
                    wsIng.Cell(i + 8, 5).Value = p.Monto;
                    wsIng.Cell(i + 8, 5).Style.NumberFormat.Format = "₡#,##0.00";
                }
                wsIng.Columns().AdjustToContents();
            }

            if (listaPlatillos != null)
            {
                var wsPlat = wb.Worksheets.Add("Platillos Top");
                wsPlat.Cell(1, 1).Value = "Platillo";
                wsPlat.Cell(1, 2).Value = "Categoría";
                wsPlat.Cell(1, 3).Value = "Cantidad";
                wsPlat.Cell(1, 4).Value = "Monto Generado";
                wsPlat.Row(1).Style.Font.Bold = true;

                for (int i = 0; i < listaPlatillos.Count; i++)
                {
                    var p = listaPlatillos[i];
                    EstablecerTextoSeguro(wsPlat.Cell(i + 2, 1), p.Nombre);
                    EstablecerTextoSeguro(wsPlat.Cell(i + 2, 2), p.Categoria);
                    wsPlat.Cell(i + 2, 3).Value = p.CantidadTotalSolicitada;
                    wsPlat.Cell(i + 2, 4).Value = p.MontoTotalGenerado;
                    wsPlat.Cell(i + 2, 4).Style.NumberFormat.Format = "₡#,##0.00";
                }
                wsPlat.Columns().AdjustToContents();
            }

            if (listaReservas != null)
            {
                var wsRes = wb.Worksheets.Add("Reservaciones");
                wsRes.Cell(1, 1).Value = "Código";
                wsRes.Cell(1, 2).Value = "Huésped";
                wsRes.Cell(1, 3).Value = "Habitación";
                wsRes.Cell(1, 4).Value = "Tipo";
                wsRes.Cell(1, 5).Value = "Entrada";
                wsRes.Cell(1, 6).Value = "Salida";
                wsRes.Cell(1, 7).Value = "Estado";
                wsRes.Cell(1, 8).Value = "Huéspedes";
                wsRes.Cell(1, 9).Value = "Total";
                wsRes.Cell(1, 10).Value = "Pagado";
                wsRes.Cell(1, 11).Value = "Saldo";
                wsRes.Row(1).Style.Font.Bold = true;

                for (int i = 0; i < listaReservas.Count; i++)
                {
                    var r = listaReservas[i];
                    EstablecerTextoSeguro(wsRes.Cell(i + 2, 1), string.IsNullOrWhiteSpace(r.Codigo) ? "-" : r.Codigo);
                    EstablecerTextoSeguro(wsRes.Cell(i + 2, 2), string.IsNullOrWhiteSpace(r.ClienteNombreCompleto) ? "-" : r.ClienteNombreCompleto);
                    EstablecerTextoSeguro(wsRes.Cell(i + 2, 3), string.IsNullOrWhiteSpace(r.HabitacionNumero) ? "-" : r.HabitacionNumero);
                    EstablecerTextoSeguro(wsRes.Cell(i + 2, 4), string.IsNullOrWhiteSpace(r.TipoHabitacionNombre) ? "-" : r.TipoHabitacionNombre);
                    wsRes.Cell(i + 2, 5).Value = r.FechaInicio.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                    wsRes.Cell(i + 2, 6).Value = r.FechaFin.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                    EstablecerTextoSeguro(wsRes.Cell(i + 2, 7), UiTheme.EtiquetaEstadoLegible(r.Estado));
                    wsRes.Cell(i + 2, 8).Value = r.CantidadHuespedes;
                    wsRes.Cell(i + 2, 9).Value = r.CostoTotal;
                    wsRes.Cell(i + 2, 9).Style.NumberFormat.Format = "₡#,##0.00";
                    wsRes.Cell(i + 2, 10).Value = r.TotalPagado;
                    wsRes.Cell(i + 2, 10).Style.NumberFormat.Format = "₡#,##0.00";
                    wsRes.Cell(i + 2, 11).Value = r.SaldoPendiente;
                    wsRes.Cell(i + 2, 11).Style.NumberFormat.Format = "₡#,##0.00";
                }
                wsRes.Columns().AdjustToContents();
            }

            if (listaPedidos != null)
            {
                var wsPed = wb.Worksheets.Add("Pedidos Restaurante");
                wsPed.Cell(1, 1).Value = "ID";
                wsPed.Cell(1, 2).Value = "Fecha";
                wsPed.Cell(1, 3).Value = "Entrega deseada";
                wsPed.Cell(1, 4).Value = "Reserva";
                wsPed.Cell(1, 5).Value = "Habitación";
                wsPed.Cell(1, 6).Value = "Huésped";
                wsPed.Cell(1, 7).Value = "Servicio";
                wsPed.Cell(1, 8).Value = "Estado";
                wsPed.Cell(1, 9).Value = "Subtotal";
                wsPed.Cell(1, 10).Value = "Recargo";
                wsPed.Cell(1, 11).Value = "Total";
                wsPed.Row(1).Style.Font.Bold = true;

                for (int i = 0; i < listaPedidos.Count; i++)
                {
                    var p = listaPedidos[i];
                    wsPed.Cell(i + 2, 1).Value = p.Id;
                    wsPed.Cell(i + 2, 2).Value = FormatearFechaExcelLocal(p.FechaPedido);
                    wsPed.Cell(i + 2, 3).Value = FormatearFechaExcelLocal(p.FechaHoraDeseada);
                    EstablecerTextoSeguro(wsPed.Cell(i + 2, 4), string.IsNullOrWhiteSpace(p.CodigoReservacion) ? $"#{p.ReservacionId}" : p.CodigoReservacion);
                    EstablecerTextoSeguro(wsPed.Cell(i + 2, 5), string.IsNullOrWhiteSpace(p.HabitacionNumero) ? "-" : p.HabitacionNumero);
                    EstablecerTextoSeguro(wsPed.Cell(i + 2, 6), string.IsNullOrWhiteSpace(p.ClienteNombre) ? "-" : p.ClienteNombre);
                    EstablecerTextoSeguro(wsPed.Cell(i + 2, 7), FormatearServicioPedido(p));
                    EstablecerTextoSeguro(wsPed.Cell(i + 2, 8), UiTheme.EtiquetaEstadoLegible(p.EstadoPedido));
                    wsPed.Cell(i + 2, 9).Value = p.Subtotal;
                    wsPed.Cell(i + 2, 9).Style.NumberFormat.Format = "₡#,##0.00";
                    wsPed.Cell(i + 2, 10).Value = p.RecargoServicio;
                    wsPed.Cell(i + 2, 10).Style.NumberFormat.Format = "₡#,##0.00";
                    wsPed.Cell(i + 2, 11).Value = p.Total;
                    wsPed.Cell(i + 2, 11).Style.NumberFormat.Format = "₡#,##0.00";
                }
                wsPed.Columns().AdjustToContents();
            }

            if (wb.Worksheets.Count == 0)
            {
                var wsResumen = wb.Worksheets.Add("Resumen");
                wsResumen.Cell(1, 1).Value = "Estado";
                wsResumen.Cell(1, 2).Value = "No hay datos disponibles para exportar.";
                wsResumen.Cell(1, 1).Style.Font.Bold = true;
                wsResumen.Columns().AdjustToContents();
            }

            wb.SaveAs(rutaArchivo);
        }

        public static void ExportarPdf(
            string rutaArchivo,
            List<ResumenMensualOcupacionModel>? mensual,
            ReporteIngresosModel? ingresos,
            List<PlatilloMasSolicitadoModel>? platillosTop,
            ReporteOcupacionPeriodoModel? ocupacionPeriodo = null,
            List<ReservacionModel>? reservaciones = null,
            List<PedidoRestauranteModel>? pedidos = null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(rutaArchivo);

            var listaMensual = mensual?.Where(m => m != null).ToList();
            var listaPlatillos = platillosTop?.Where(p => p != null).ToList();
            var listaReservas = reservaciones?.Where(r => r != null).ToList();
            var listaPedidos = pedidos?.Where(p => p != null).ToList();
            bool hayAlgunaSeccion = ocupacionPeriodo != null || ingresos != null || listaMensual != null ||
                listaPlatillos != null || listaReservas != null || listaPedidos != null;

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.Letter);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontFamily("Segoe UI").FontSize(9.5f));

                    page.Header().Column(col =>
                    {
                        col.Item().Text("Hotel Costa Dorada")
                            .FontSize(17).Bold().FontColor("#1F352E");
                        col.Item().Text("Reporte operativo y financiero · Guanacaste, Costa Rica")
                            .FontSize(9.5f).FontColor("#6D675E");
                        col.Item().PaddingTop(4).LineHorizontal(1).LineColor("#E4DFD6");
                        col.Item().PaddingTop(4).Text($"Emitido el {DateTime.Now:dd/MM/yyyy HH:mm}")
                            .FontSize(8.5f).FontColor("#6D675E");
                    });

                    page.Content().PaddingVertical(12).Column(col =>
                    {
                        col.Spacing(12);

                        if (!hayAlgunaSeccion)
                        {
                            col.Item().Text("No hay datos disponibles para exportar.").FontColor("#6D675E");
                        }

                        if (ocupacionPeriodo != null)
                        {
                            col.Item().Text($"Ocupación por Período ({ocupacionPeriodo.FechaInicio:dd/MM/yyyy} - {ocupacionPeriodo.FechaFin:dd/MM/yyyy})")
                                .FontSize(12).Bold().FontColor("#1F352E");
                            col.Item().Text(
                                $"Días: {ocupacionPeriodo.DiasPeriodo} · Habitaciones activas: {ocupacionPeriodo.HabitacionesActivas} · Fuera de servicio: {ocupacionPeriodo.HabitacionesFueraDeServicio}");
                            col.Item().Text(
                                $"Ocupación: {ocupacionPeriodo.PorcentajeOcupacionPeriodo:0.0}% · Compromiso: {ocupacionPeriodo.PorcentajeCompromisoPeriodo:0.0}% · Noches ocupadas: {ocupacionPeriodo.NochesOcupadas} · Reservadas: {ocupacionPeriodo.NochesReservadas} · Libres: {ocupacionPeriodo.NochesLibres}");

                            var dias = (ocupacionPeriodo.ResumenPorDia ?? new List<OcupacionDiaResumenModel>())
                                .Where(d => d != null)
                                .ToList();
                            if (dias.Count == 0)
                            {
                                col.Item().Text("Sin registros para el período seleccionado.").FontColor("#6D675E");
                            }
                            else
                            {
                                col.Item().Table(table =>
                                {
                                    table.ColumnsDefinition(c =>
                                    {
                                        c.RelativeColumn(1.4f);
                                        c.RelativeColumn();
                                        c.RelativeColumn();
                                        c.RelativeColumn();
                                        c.RelativeColumn(1.2f);
                                    });
                                    table.Header(h =>
                                    {
                                        h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(3).PaddingRight(4).Text("Fecha").Bold().FontSize(8.5f);
                                        h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(3).PaddingRight(4).AlignRight().Text("Ocupadas").Bold().FontSize(8.5f);
                                        h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(3).PaddingRight(4).AlignRight().Text("Reservadas").Bold().FontSize(8.5f);
                                        h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(3).PaddingRight(4).AlignRight().Text("Disponibles").Bold().FontSize(8.5f);
                                        h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(3).PaddingRight(4).AlignRight().Text("Fuera serv.").Bold().FontSize(8.5f);
                                    });
                                    foreach (var d in dias)
                                    {
                                        table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(3).PaddingRight(4).Text(d.Fecha.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)).FontSize(8.5f);
                                        table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(3).PaddingRight(4).AlignRight().Text(d.Ocupadas.ToString()).FontSize(8.5f);
                                        table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(3).PaddingRight(4).AlignRight().Text(d.Reservadas.ToString()).FontSize(8.5f);
                                        table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(3).PaddingRight(4).AlignRight().Text(d.Disponibles.ToString()).FontSize(8.5f);
                                        table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(3).PaddingRight(4).AlignRight().Text(d.FueraDeServicio.ToString()).FontSize(8.5f);
                                    }
                                });
                            }

                            var habs = (ocupacionPeriodo.DetallePorHabitacion ?? new List<OcupacionHabitacionResumenModel>())
                                .Where(h => h != null)
                                .ToList();
                            if (habs.Count > 0)
                            {
                                col.Item().PaddingTop(4).Text("Detalle por Habitación").FontSize(10.5f).Bold().FontColor("#1F352E");
                                col.Item().Table(table =>
                                {
                                    table.ColumnsDefinition(c =>
                                    {
                                        c.RelativeColumn(0.9f);
                                        c.RelativeColumn(1.8f);
                                        c.RelativeColumn(1.2f);
                                        c.RelativeColumn(0.8f);
                                        c.RelativeColumn(0.8f);
                                        c.RelativeColumn(0.8f);
                                        c.RelativeColumn(0.9f);
                                    });
                                    table.Header(h =>
                                    {
                                        h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(3).PaddingRight(4).Text("Hab.").Bold().FontSize(8.5f);
                                        h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(3).PaddingRight(4).Text("Tipo").Bold().FontSize(8.5f);
                                        h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(3).PaddingRight(4).Text("Estado").Bold().FontSize(8.5f);
                                        h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(3).PaddingRight(4).AlignRight().Text("Ocup.").Bold().FontSize(8.5f);
                                        h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(3).PaddingRight(4).AlignRight().Text("Res.").Bold().FontSize(8.5f);
                                        h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(3).PaddingRight(4).AlignRight().Text("Disp.").Bold().FontSize(8.5f);
                                        h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(3).PaddingRight(4).AlignRight().Text("% Ocup.").Bold().FontSize(8.5f);
                                    });
                                    foreach (var hab in habs)
                                    {
                                        table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(3).PaddingRight(4).Text($"{hab.Numero} (P{hab.Piso})").FontSize(8.5f);
                                        table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(3).PaddingRight(4).Text(hab.TipoHabitacion).FontSize(8.5f);
                                        table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(3).PaddingRight(4).Text(UiTheme.EtiquetaEstadoLegible(hab.EstadoOperativoActual)).FontSize(8.5f);
                                        table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(3).PaddingRight(4).AlignRight().Text(hab.NochesOcupadas.ToString()).FontSize(8.5f);
                                        table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(3).PaddingRight(4).AlignRight().Text(hab.NochesReservadas.ToString()).FontSize(8.5f);
                                        table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(3).PaddingRight(4).AlignRight().Text(hab.NochesDisponibles.ToString()).FontSize(8.5f);
                                        table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(3).PaddingRight(4).AlignRight().Text($"{hab.PorcentajeOcupacion:0.0}%").FontSize(8.5f);
                                    }
                                });
                            }
                        }

                        if (ingresos != null)
                        {
                            col.Item().Text($"Resumen de Ingresos ({ingresos.FechaInicio:dd/MM/yyyy} - {ingresos.FechaFin:dd/MM/yyyy})")
                                .FontSize(12).Bold().FontColor("#1F352E");
                            col.Item().Text($"- Pagos recibidos: {ingresos.TotalPagosRecibidos:C2} ({ingresos.CantidadTransacciones} transacciones)");
                            col.Item().Text($"- Hospedaje proyectado: {ingresos.TotalHospedajeProyectado:C2}");
                            col.Item().Text($"- Consumos restaurante: {ingresos.TotalConsumosRestaurante:C2}");

                            var pagos = (ingresos.DetallePagos ?? new List<PagoModel>()).Where(p => p != null).ToList();
                            if (pagos.Count == 0)
                            {
                                col.Item().Text("Sin registros para el período seleccionado.").FontColor("#6D675E");
                            }
                            else
                            {
                                col.Item().Table(table =>
                                {
                                    table.ColumnsDefinition(c =>
                                    {
                                        c.RelativeColumn(1.4f);
                                        c.RelativeColumn(1.2f);
                                        c.RelativeColumn(1.4f);
                                        c.RelativeColumn(1.4f);
                                        c.RelativeColumn(1.0f);
                                    });
                                    table.Header(h =>
                                    {
                                        h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(3).PaddingRight(4).Text("Fecha").Bold().FontSize(8.5f);
                                        h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(3).PaddingRight(4).Text("Reserva").Bold().FontSize(8.5f);
                                        h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(3).PaddingRight(4).Text("Método").Bold().FontSize(8.5f);
                                        h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(3).PaddingRight(4).Text("Comprobante").Bold().FontSize(8.5f);
                                        h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(3).PaddingRight(4).AlignRight().Text("Monto").Bold().FontSize(8.5f);
                                    });
                                    foreach (var p in pagos)
                                    {
                                        table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(3).PaddingRight(4).Text(FormatearFechaLocal(p.FechaPago)).FontSize(8.5f);
                                        table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(3).PaddingRight(4).Text(string.IsNullOrWhiteSpace(p.CodigoReservacion) ? "-" : p.CodigoReservacion).FontSize(8.5f);
                                        table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(3).PaddingRight(4).Text(FormatearMetodoPago(p.MetodoPago)).FontSize(8.5f);
                                        table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(3).PaddingRight(4).Text(FormatearComprobantePago(p)).FontSize(8.5f);
                                        table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(3).PaddingRight(4).AlignRight().Text(p.Monto.ToString("C2")).FontSize(8.5f);
                                    }
                                });
                            }
                        }

                        if (listaMensual != null)
                        {
                            col.Item().Text("Ocupación Mensual").FontSize(12).Bold().FontColor("#1F352E");
                            if (listaMensual.Count == 0)
                            {
                                col.Item().Text("Sin registros para el período seleccionado.").FontColor("#6D675E");
                            }
                            else
                            {
                                col.Item().Table(table =>
                                {
                                    table.ColumnsDefinition(c =>
                                    {
                                        c.RelativeColumn();
                                        c.RelativeColumn(2);
                                        c.RelativeColumn();
                                        c.RelativeColumn();
                                    });
                                    table.Header(h =>
                                    {
                                        h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(3).PaddingRight(4).Text("Año").Bold().FontSize(8.5f);
                                        h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(3).PaddingRight(4).Text("Mes").Bold().FontSize(8.5f);
                                        h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(3).PaddingRight(4).AlignRight().Text("Reservas").Bold().FontSize(8.5f);
                                        h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(3).PaddingRight(4).AlignRight().Text("Facturado").Bold().FontSize(8.5f);
                                    });
                                    foreach (var m in listaMensual)
                                    {
                                        table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(3).PaddingRight(4).Text(m.Anio.ToString()).FontSize(8.5f);
                                        table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(3).PaddingRight(4).Text(m.MesNombre ?? string.Empty).FontSize(8.5f);
                                        table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(3).PaddingRight(4).AlignRight().Text(m.CantidadReservaciones.ToString()).FontSize(8.5f);
                                        table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(3).PaddingRight(4).AlignRight().Text(m.TotalFacturado.ToString("C2")).FontSize(8.5f);
                                    }
                                });
                            }
                        }

                        if (listaPlatillos != null)
                        {
                            col.Item().Text("Platillos Más Solicitados").FontSize(12).Bold().FontColor("#1F352E");
                            if (listaPlatillos.Count == 0)
                            {
                                col.Item().Text("Sin registros para el período seleccionado.").FontColor("#6D675E");
                            }
                            else
                            {
                                col.Item().Table(table =>
                                {
                                    table.ColumnsDefinition(c =>
                                    {
                                        c.RelativeColumn(2);
                                        c.RelativeColumn();
                                        c.RelativeColumn();
                                        c.RelativeColumn();
                                    });
                                    table.Header(h =>
                                    {
                                        h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(3).PaddingRight(4).Text("Platillo").Bold().FontSize(8.5f);
                                        h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(3).PaddingRight(4).Text("Categoría").Bold().FontSize(8.5f);
                                        h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(3).PaddingRight(4).AlignRight().Text("Cantidad").Bold().FontSize(8.5f);
                                        h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(3).PaddingRight(4).AlignRight().Text("Total").Bold().FontSize(8.5f);
                                    });
                                    foreach (var p in listaPlatillos)
                                    {
                                        table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(3).PaddingRight(4).Text(p.Nombre).FontSize(8.5f);
                                        table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(3).PaddingRight(4).Text(p.Categoria).FontSize(8.5f);
                                        table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(3).PaddingRight(4).AlignRight().Text(p.CantidadTotalSolicitada.ToString()).FontSize(8.5f);
                                        table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(3).PaddingRight(4).AlignRight().Text(p.MontoTotalGenerado.ToString("C2")).FontSize(8.5f);
                                    }
                                });
                            }
                        }

                        if (listaReservas != null)
                        {
                            col.Item().Text($"Reservaciones del Período ({listaReservas.Count})")
                                .FontSize(12).Bold().FontColor("#1F352E");
                            if (listaReservas.Count == 0)
                            {
                                col.Item().Text("Sin registros para el período seleccionado.").FontColor("#6D675E");
                            }
                            else
                            {
                                decimal totalRes = listaReservas.Sum(r => r.CostoTotal);
                                decimal saldoRes = listaReservas.Sum(r => r.SaldoPendiente);
                                col.Item().Text($"Total facturado: {totalRes:C2} · Saldo pendiente: {saldoRes:C2}");
                                col.Item().Table(table =>
                                {
                                    table.ColumnsDefinition(c =>
                                    {
                                        c.RelativeColumn(1.2f);
                                        c.RelativeColumn(1.7f);
                                        c.RelativeColumn(0.8f);
                                        c.RelativeColumn(1.5f);
                                        c.RelativeColumn(1.0f);
                                        c.RelativeColumn(0.9f);
                                        c.RelativeColumn(0.9f);
                                    });
                                    table.Header(h =>
                                    {
                                        h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(3).PaddingRight(4).Text("Código").Bold().FontSize(8.5f);
                                        h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(3).PaddingRight(4).Text("Huésped").Bold().FontSize(8.5f);
                                        h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(3).PaddingRight(4).Text("Hab.").Bold().FontSize(8.5f);
                                        h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(3).PaddingRight(4).Text("Estadía").Bold().FontSize(8.5f);
                                        h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(3).PaddingRight(4).Text("Estado").Bold().FontSize(8.5f);
                                        h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(3).PaddingRight(4).AlignRight().Text("Total").Bold().FontSize(8.5f);
                                        h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(3).PaddingRight(4).AlignRight().Text("Saldo").Bold().FontSize(8.5f);
                                    });
                                    foreach (var r in listaReservas)
                                    {
                                        table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(3).PaddingRight(4).Text(r.Codigo).FontSize(8.2f);
                                        table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(3).PaddingRight(4).Text(string.IsNullOrWhiteSpace(r.ClienteNombreCompleto) ? "-" : r.ClienteNombreCompleto).FontSize(8.2f);
                                        table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(3).PaddingRight(4).Text(string.IsNullOrWhiteSpace(r.HabitacionNumero) ? "-" : r.HabitacionNumero).FontSize(8.2f);
                                        table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(3).PaddingRight(4).Text($"{r.FechaInicio:dd/MM} - {r.FechaFin:dd/MM/yy}").FontSize(8.2f);
                                        table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(3).PaddingRight(4).Text(UiTheme.EtiquetaEstadoLegible(r.Estado)).FontSize(8.2f);
                                        table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(3).PaddingRight(4).AlignRight().Text(r.CostoTotal.ToString("C2")).FontSize(8.2f);
                                        table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(3).PaddingRight(4).AlignRight().Text(r.SaldoPendiente.ToString("C2")).FontSize(8.2f);
                                    }
                                });
                            }
                        }

                        if (listaPedidos != null)
                        {
                            col.Item().Text($"Pedidos de Restaurante ({listaPedidos.Count})")
                                .FontSize(12).Bold().FontColor("#1F352E");
                            if (listaPedidos.Count == 0)
                            {
                                col.Item().Text("Sin registros para el período seleccionado.").FontColor("#6D675E");
                            }
                            else
                            {
                                decimal totalPed = listaPedidos.Sum(p => p.Total);
                                col.Item().Text($"Monto total de pedidos: {totalPed:C2}");
                                col.Item().Table(table =>
                                {
                                    table.ColumnsDefinition(c =>
                                    {
                                        c.RelativeColumn(0.6f);
                                        c.RelativeColumn(1.4f);
                                        c.RelativeColumn(1.5f);
                                        c.RelativeColumn(1.1f);
                                        c.RelativeColumn(1.1f);
                                        c.RelativeColumn(0.9f);
                                    });
                                    table.Header(h =>
                                    {
                                        h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(3).PaddingRight(4).Text("ID").Bold().FontSize(8.5f);
                                        h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(3).PaddingRight(4).Text("Fecha").Bold().FontSize(8.5f);
                                        h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(3).PaddingRight(4).Text("Reserva / Hab.").Bold().FontSize(8.5f);
                                        h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(3).PaddingRight(4).Text("Servicio").Bold().FontSize(8.5f);
                                        h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(3).PaddingRight(4).Text("Estado").Bold().FontSize(8.5f);
                                        h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(3).PaddingRight(4).AlignRight().Text("Total").Bold().FontSize(8.5f);
                                    });
                                    foreach (var p in listaPedidos)
                                    {
                                        string resHab = string.IsNullOrWhiteSpace(p.CodigoReservacion)
                                            ? $"#{p.ReservacionId}"
                                            : p.CodigoReservacion;
                                        if (!string.IsNullOrWhiteSpace(p.HabitacionNumero))
                                            resHab += $" · Hab. {p.HabitacionNumero}";

                                        table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(3).PaddingRight(4).Text($"#{p.Id}").FontSize(8.2f);
                                        table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(3).PaddingRight(4).Text(FormatearFechaLocal(p.FechaPedido)).FontSize(8.2f);
                                        table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(3).PaddingRight(4).Text(resHab).FontSize(8.2f);
                                        table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(3).PaddingRight(4).Text(FormatearServicioPedido(p)).FontSize(8.2f);
                                        table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(3).PaddingRight(4).Text(UiTheme.EtiquetaEstadoLegible(p.EstadoPedido)).FontSize(8.2f);
                                        table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(3).PaddingRight(4).AlignRight().Text(p.Total.ToString("C2")).FontSize(8.2f);
                                    }
                                });
                            }
                        }
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Página ");
                        x.CurrentPageNumber();
                    });
                });
            }).GeneratePdf(rutaArchivo);
        }

        public static void ExportarFacturaCheckOutPdf(string rutaArchivo, EstadoCuentaModel cuenta)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(rutaArchivo);
            ArgumentNullException.ThrowIfNull(cuenta);

            var pagos = (cuenta.Pagos ?? new List<PagoModel>()).Where(p => p != null).ToList();
            var pedidos = (cuenta.Pedidos ?? new List<PedidoRestauranteModel>()).Where(p => p != null).ToList();

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.Letter);
                    page.Margin(35);
                    page.DefaultTextStyle(x => x.FontFamily("Segoe UI").FontSize(10));

                    page.Header().Column(col =>
                    {
                        col.Item().Text("Hotel Costa Dorada")
                            .FontSize(17).Bold().FontColor("#1F352E");
                        col.Item().Text("Comprobante de estadía · Guanacaste, Costa Rica")
                            .FontSize(9.5f).FontColor("#6D675E");
                        col.Item().PaddingTop(4).LineHorizontal(1).LineColor("#E4DFD6");

                        if (!string.IsNullOrWhiteSpace(cuenta.NumeroFacturaFinal))
                        {
                            col.Item().PaddingTop(6).Text($"Factura final: {cuenta.NumeroFacturaFinal}")
                                .FontSize(11).Bold().FontColor("#1F352E");
                        }

                        col.Item().PaddingTop(string.IsNullOrWhiteSpace(cuenta.NumeroFacturaFinal) ? 6 : 2)
                            .Text($"Reserva {cuenta.Codigo} · Habitación {cuenta.HabitacionNumero} · Huésped: {cuenta.ClienteNombre}")
                            .FontSize(10).FontColor("#23211E");
                        col.Item().Text($"Estado: {UiTheme.EtiquetaEstadoLegible(cuenta.Estado)} · Fecha de emisión: {DateTime.Now:dd/MM/yyyy HH:mm}")
                            .FontSize(8.5f).FontColor("#6D675E");
                    });

                    page.Content().PaddingVertical(15).Column(col =>
                    {
                        col.Spacing(10);
                        col.Item().Text("Desglose de Cargos").FontSize(12).Bold().FontColor("#1F352E");
                        col.Item().Text($"- Hospedaje (incluye impuestos/temporada): {cuenta.CostoHospedaje:C2}");
                        col.Item().Text($"- Consumos de Restaurante / Room Service: {cuenta.TotalRestaurante:C2}");
                        col.Item().Text($"- Ajustes Check-out: {cuenta.AjustesCheckOut:C2}");
                        col.Item().Text($"- Total General: {cuenta.TotalGeneral:C2}").Bold();
                        col.Item().Text($"- Total Pagado: {cuenta.TotalPagado:C2}");
                        col.Item().Text($"- Saldo Pendiente: {cuenta.SaldoPendiente:C2}").Bold();

                        if (pedidos.Count > 0)
                        {
                            col.Item().PaddingTop(8).Text("Detalle de Consumos de Restaurante")
                                .FontSize(11.5f).Bold().FontColor("#1F352E");
                            AgregarTablaConsumosRestaurante(col, pedidos);
                        }

                        if (pagos.Count > 0)
                        {
                            col.Item().PaddingTop(8).Text("Historial de Pagos")
                                .FontSize(11.5f).Bold().FontColor("#1F352E");
                            foreach (var p in pagos)
                            {
                                string referencia = string.IsNullOrWhiteSpace(p.ReferenciaTransaccion)
                                    ? string.Empty
                                    : $" | Ref: {p.ReferenciaTransaccion}";
                                string comprobanteTxt = $"{p.TipoComprobante} {p.NumeroComprobante}".Trim();
                                col.Item().Text(
                                    $"  - {FormatearFechaLocal(p.FechaPago)} | {FormatearMetodoPago(p.MetodoPago)} | {comprobanteTxt}{referencia} | {p.Monto:C2}");
                            }
                        }
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Página ");
                        x.CurrentPageNumber();
                    });
                });
            }).GeneratePdf(rutaArchivo);
        }

        public static void ExportarComprobantePagoPdf(string rutaArchivo, ComprobantePagoModel comprobante)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(rutaArchivo);
            ArgumentNullException.ThrowIfNull(comprobante);

            PagoModel? pago = comprobante.Pago;
            var consumos = (comprobante.ConsumosRestaurante ?? new List<PedidoRestauranteModel>())
                .Where(p => p != null)
                .ToList();

            string tituloComprobante = pago == null
                ? "Comprobante de pago"
                : $"{pago.TipoComprobante} {pago.NumeroComprobante}".Trim();
            if (string.IsNullOrWhiteSpace(tituloComprobante))
                tituloComprobante = "Comprobante de pago";

            string lineaHuesped = string.IsNullOrWhiteSpace(comprobante.ClienteDocumento)
                ? $"Huésped: {comprobante.ClienteNombre}"
                : $"Huésped: {comprobante.ClienteNombre} · Documento: {comprobante.ClienteDocumento}";

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.Letter);
                    page.Margin(35);
                    page.DefaultTextStyle(x => x.FontFamily("Segoe UI").FontSize(10));

                    page.Header().Column(col =>
                    {
                        col.Item().Text("Hotel Costa Dorada")
                            .FontSize(17).Bold().FontColor("#1F352E");
                        col.Item().Text("Comprobante oficial de pago · Guanacaste, Costa Rica")
                            .FontSize(9.5f).FontColor("#6D675E");
                        col.Item().PaddingTop(4).LineHorizontal(1).LineColor("#E4DFD6");
                        col.Item().PaddingTop(6).Text(tituloComprobante)
                            .FontSize(12).Bold().FontColor("#1F352E");
                        col.Item().PaddingTop(2)
                            .Text($"Reserva {comprobante.CodigoReservacion} · Habitación {comprobante.HabitacionNumero}")
                            .FontSize(10).FontColor("#23211E");
                        col.Item().Text(lineaHuesped).FontSize(9.5f).FontColor("#23211E");
                        col.Item().Text($"Fecha de emisión: {DateTime.Now:dd/MM/yyyy HH:mm}")
                            .FontSize(8.5f).FontColor("#6D675E");
                    });

                    page.Content().PaddingVertical(15).Column(col =>
                    {
                        col.Spacing(10);

                        col.Item().Text("Detalle del Pago").FontSize(12).Bold().FontColor("#1F352E");
                        if (pago == null)
                        {
                            col.Item().Text("- Sin detalle de pago registrado.").FontColor("#6D675E");
                        }
                        else
                        {
                            col.Item().Text($"- Monto pagado: {pago.Monto:C2}").Bold();
                            col.Item().Text($"- Método de pago: {FormatearMetodoPago(pago.MetodoPago)}");
                            col.Item().Text($"- Fecha del pago: {FormatearFechaLocal(pago.FechaPago)}");
                            col.Item().Text($"- Referencia de transacción: {(string.IsNullOrWhiteSpace(pago.ReferenciaTransaccion) ? "N/A" : pago.ReferenciaTransaccion)}");
                            if (!string.IsNullOrWhiteSpace(pago.Notas))
                                col.Item().Text($"- Notas: {pago.Notas}");
                        }

                        col.Item().PaddingTop(6).Text("Resumen de Estado de Cuenta").FontSize(12).Bold().FontColor("#1F352E");
                        col.Item().Text($"- Hospedaje: {comprobante.CostoHospedaje:C2}");
                        col.Item().Text($"- Consumos de Restaurante: {comprobante.TotalRestaurante:C2}");
                        col.Item().Text($"- Ajustes Check-out: {comprobante.AjustesCheckOut:C2}");
                        col.Item().Text($"- Total General: {comprobante.TotalGeneral:C2}").Bold();
                        col.Item().Text($"- Total Pagado Acumulado: {comprobante.TotalPagadoAcumulado:C2}");
                        col.Item().Text($"- Saldo Restante: {comprobante.SaldoRestante:C2}").Bold();

                        if (consumos.Count > 0)
                        {
                            col.Item().PaddingTop(8).Text("Detalle de Consumos de Restaurante")
                                .FontSize(11.5f).Bold().FontColor("#1F352E");
                            AgregarTablaConsumosRestaurante(col, consumos);
                        }
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Página ");
                        x.CurrentPageNumber();
                    });
                });
            }).GeneratePdf(rutaArchivo);
        }

        private static void AgregarTablaConsumosRestaurante(ColumnDescriptor col, List<PedidoRestauranteModel> pedidos)
        {
            col.Item().Table(table =>
            {
                table.ColumnsDefinition(c =>
                {
                    c.RelativeColumn(1.4f);
                    c.RelativeColumn(1.2f);
                    c.RelativeColumn(1.0f);
                    c.RelativeColumn(2.6f);
                    c.RelativeColumn(1.0f);
                });

                table.Header(h =>
                {
                    h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(4).Text("Fecha").Bold().FontSize(9);
                    h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(4).Text("Servicio").Bold().FontSize(9);
                    h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(4).Text("Estado").Bold().FontSize(9);
                    h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(4).Text("Platillos").Bold().FontSize(9);
                    h.Cell().BorderBottom(1).BorderColor("#D4CCC0").PaddingBottom(4).AlignRight().Text("Total").Bold().FontSize(9);
                });

                foreach (var pedido in pedidos)
                {
                    if (pedido == null)
                        continue;

                    string servicio = FormatearServicioPedido(pedido);
                    string detalle = FormatearDetallePedido(pedido);

                    table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(4)
                        .Text(FormatearFechaLocal(pedido.FechaPedido)).FontSize(8.5f);
                    table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(4)
                        .Text(servicio).FontSize(8.5f);
                    table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(4)
                        .Text(UiTheme.EtiquetaEstadoLegible(pedido.EstadoPedido)).FontSize(8.5f);
                    table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(4)
                        .Text(detalle).FontSize(8.5f);
                    table.Cell().BorderBottom(0.5f).BorderColor("#E4DFD6").PaddingVertical(4).AlignRight()
                        .Text(pedido.Total.ToString("C2")).FontSize(8.5f).Bold();
                }
            });
        }

        private static string FormatearDetallePedido(PedidoRestauranteModel pedido)
        {
            var detalles = (pedido.Detalles ?? new List<DetallePedidoModel>()).Where(d => d != null).ToList();
            string items = detalles.Count == 0
                ? "Sin detalle de platillos"
                : string.Join(", ", detalles.Select(d =>
                {
                    string nombre = string.IsNullOrWhiteSpace(d.PlatilloNombre)
                        ? $"Platillo #{d.PlatilloId}"
                        : d.PlatilloNombre;
                    return $"{d.Cantidad}x {nombre} ({d.Subtotal:C2})";
                }));

            if (pedido.RecargoServicio > 0m)
                items += $" · Recargo servicio: {pedido.RecargoServicio:C2}";

            return items;
        }

        private static void EstablecerTextoSeguro(IXLCell cell, string? valor)
        {
            string texto = valor ?? string.Empty;
            cell.Value = texto;
            if (texto.Length > 0 &&
                (texto[0] is '=' or '+' or '@' or '\t' or '\r' || (texto[0] == '-' && texto.Length > 1)))
            {
                cell.Style.IncludeQuotePrefix = true;
            }
        }

        internal static string FormatearComprobantePago(PagoModel pago)
        {
            string comp = $"{pago.TipoComprobante} {pago.NumeroComprobante}".Trim();
            return string.IsNullOrWhiteSpace(comp) ? "-" : comp;
        }

        internal static string FormatearServicioPedido(PedidoRestauranteModel pedido) =>
            pedido.EsRoomService
                ? "Room Service"
                : string.IsNullOrWhiteSpace(pedido.NumeroMesa)
                    ? "Salón"
                    : $"Mesa {pedido.NumeroMesa}";

        internal static string FormatearMetodoPago(string? metodo) => (metodo?.Trim() ?? string.Empty) switch
        {
            "" => "N/A",
            "TarjetaCredito" => "Tarjeta de crédito",
            "TarjetaDebito" => "Tarjeta de débito",
            "TransferenciaBancaria" => "Transferencia bancaria",
            "Efectivo" => "Efectivo",
            var otro => otro
        };

        internal static string FormatearFechaLocal(DateTime fecha) =>
            fecha == DateTime.MinValue
                ? "-"
                : fecha.ToLocalTime().ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);

        private static string FormatearFechaExcelLocal(DateTime fecha) =>
            fecha == DateTime.MinValue
                ? "-"
                : fecha.ToLocalTime().ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
    }
}
