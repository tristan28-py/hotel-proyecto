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
            List<ResumenMensualOcupacionModel> mensual,
            ReporteIngresosModel? ingresos,
            List<PlatilloMasSolicitadoModel> platillosTop)
        {
            using var wb = new XLWorkbook();

            var wsMensual = wb.Worksheets.Add("Ocupación Mensual");
            wsMensual.Cell(1, 1).Value = "Año";
            wsMensual.Cell(1, 2).Value = "Mes";
            wsMensual.Cell(1, 3).Value = "Reservaciones";
            wsMensual.Cell(1, 4).Value = "Total Facturado";
            wsMensual.Row(1).Style.Font.Bold = true;

            for (int i = 0; i < mensual.Count; i++)
            {
                var r = mensual[i];
                wsMensual.Cell(i + 2, 1).Value = r.Anio;
                wsMensual.Cell(i + 2, 2).Value = r.MesNombre;
                wsMensual.Cell(i + 2, 3).Value = r.CantidadReservaciones;
                wsMensual.Cell(i + 2, 4).Value = r.TotalFacturado;
                wsMensual.Cell(i + 2, 4).Style.NumberFormat.Format = "$#,##0.00";
            }
            wsMensual.Columns().AdjustToContents();

            if (ingresos != null)
            {
                var wsIng = wb.Worksheets.Add("Ingresos y Pagos");
                wsIng.Cell(1, 1).Value = "Período";
                wsIng.Cell(1, 2).Value = $"{ingresos.FechaInicio:yyyy-MM-dd} al {ingresos.FechaFin:yyyy-MM-dd}";
                wsIng.Cell(2, 1).Value = "Total Pagos Recibidos";
                wsIng.Cell(2, 2).Value = ingresos.TotalPagosRecibidos;
                wsIng.Cell(3, 1).Value = "Total Hospedaje Proyectado";
                wsIng.Cell(3, 2).Value = ingresos.TotalHospedajeProyectado;
                wsIng.Cell(4, 1).Value = "Total Consumos Restaurante";
                wsIng.Cell(4, 2).Value = ingresos.TotalConsumosRestaurante;

                wsIng.Cell(6, 1).Value = "Fecha Pago";
                wsIng.Cell(6, 2).Value = "Reserva";
                wsIng.Cell(6, 3).Value = "Método";
                wsIng.Cell(6, 4).Value = "Comprobante";
                wsIng.Cell(6, 5).Value = "Monto";
                wsIng.Row(6).Style.Font.Bold = true;

                for (int i = 0; i < ingresos.DetallePagos.Count; i++)
                {
                    var p = ingresos.DetallePagos[i];
                    wsIng.Cell(i + 7, 1).Value = p.FechaPago.ToLocalTime().ToString("yyyy-MM-dd HH:mm");
                    wsIng.Cell(i + 7, 2).Value = p.CodigoReservacion ?? "-";
                    wsIng.Cell(i + 7, 3).Value = p.MetodoPago;
                    wsIng.Cell(i + 7, 4).Value = $"{p.TipoComprobante} {p.NumeroComprobante}";
                    wsIng.Cell(i + 7, 5).Value = p.Monto;
                    wsIng.Cell(i + 7, 5).Style.NumberFormat.Format = "$#,##0.00";
                }
                wsIng.Columns().AdjustToContents();
            }

            var wsPlat = wb.Worksheets.Add("Platillos Top");
            wsPlat.Cell(1, 1).Value = "Platillo";
            wsPlat.Cell(1, 2).Value = "Categoría";
            wsPlat.Cell(1, 3).Value = "Cantidad";
            wsPlat.Cell(1, 4).Value = "Monto Generado";
            wsPlat.Row(1).Style.Font.Bold = true;

            for (int i = 0; i < platillosTop.Count; i++)
            {
                var p = platillosTop[i];
                wsPlat.Cell(i + 2, 1).Value = p.Nombre;
                wsPlat.Cell(i + 2, 2).Value = p.Categoria;
                wsPlat.Cell(i + 2, 3).Value = p.CantidadTotalSolicitada;
                wsPlat.Cell(i + 2, 4).Value = p.MontoTotalGenerado;
                wsPlat.Cell(i + 2, 4).Style.NumberFormat.Format = "$#,##0.00";
            }
            wsPlat.Columns().AdjustToContents();

            wb.SaveAs(rutaArchivo);
        }

        public static void ExportarPdf(
            string rutaArchivo,
            List<ResumenMensualOcupacionModel> mensual,
            ReporteIngresosModel? ingresos,
            List<PlatilloMasSolicitadoModel> platillosTop)
        {
            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.Letter);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(10));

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
                        col.Spacing(14);

                        if (ingresos != null)
                        {
                            col.Item().Text($"Resumen de Ingresos ({ingresos.FechaInicio:dd/MM/yyyy} - {ingresos.FechaFin:dd/MM/yyyy})")
                                .FontSize(12).Bold();
                            col.Item().Text($"- Pagos recibidos: {ingresos.TotalPagosRecibidos:C2} ({ingresos.CantidadTransacciones} transacciones)");
                            col.Item().Text($"- Hospedaje proyectado: {ingresos.TotalHospedajeProyectado:C2}");
                            col.Item().Text($"- Consumos restaurante: {ingresos.TotalConsumosRestaurante:C2}");
                        }

                        col.Item().Text("Ocupación Mensual").FontSize(12).Bold();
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
                                h.Cell().Text("Año").Bold();
                                h.Cell().Text("Mes").Bold();
                                h.Cell().Text("Reservas").Bold();
                                h.Cell().Text("Facturado").Bold();
                            });
                            foreach (var m in mensual)
                            {
                                table.Cell().Text(m.Anio.ToString());
                                table.Cell().Text(m.MesNombre);
                                table.Cell().Text(m.CantidadReservaciones.ToString());
                                table.Cell().Text(m.TotalFacturado.ToString("C2"));
                            }
                        });

                        col.Item().Text("Platillos Más Solicitados").FontSize(12).Bold();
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
                                h.Cell().Text("Platillo").Bold();
                                h.Cell().Text("Categoría").Bold();
                                h.Cell().Text("Cantidad").Bold();
                                h.Cell().Text("Total").Bold();
                            });
                            foreach (var p in platillosTop)
                            {
                                table.Cell().Text(p.Nombre);
                                table.Cell().Text(p.Categoria);
                                table.Cell().Text(p.CantidadTotalSolicitada.ToString());
                                table.Cell().Text(p.MontoTotalGenerado.ToString("C2"));
                            }
                        });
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
                    page.DefaultTextStyle(x => x.FontSize(10));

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
                    page.DefaultTextStyle(x => x.FontSize(10));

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

                    string servicio = pedido.EsRoomService
                        ? "Room Service"
                        : string.IsNullOrWhiteSpace(pedido.NumeroMesa)
                            ? "Salón"
                            : $"Mesa {pedido.NumeroMesa}";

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

        private static string FormatearMetodoPago(string? metodo) => (metodo?.Trim() ?? string.Empty) switch
        {
            "" => "N/A",
            "TarjetaCredito" => "Tarjeta de crédito",
            "TarjetaDebito" => "Tarjeta de débito",
            "TransferenciaBancaria" => "Transferencia bancaria",
            "Efectivo" => "Efectivo",
            var otro => otro
        };

        private static string FormatearFechaLocal(DateTime fecha) =>
            fecha == DateTime.MinValue ? "-" : fecha.ToLocalTime().ToString("dd/MM/yyyy HH:mm");
    }
}
