using System.Text;
using Hotel.WindowsForms.Helpers;
using Hotel.WindowsForms.Models;
using Xunit;

namespace Hotel.Tests.Unit
{
    public class ExportadorReportesTests
    {
        [Fact]
        public void ExportarComprobantePagoPdf_GeneraArchivoPdfValido()
        {
            string ruta = Path.Combine(Path.GetTempPath(), $"comprobante_pago_{Guid.NewGuid():N}.pdf");
            try
            {
                var comp = new ComprobantePagoModel
                {
                    ReservacionId = 42,
                    CodigoReservacion = "RES-2026-0042",
                    ClienteNombre = "Sofía Méndez Castro",
                    ClienteDocumento = "1-1234-5678",
                    HabitacionNumero = "204",
                    CostoHospedaje = 420.00m,
                    TotalRestaurante = 68.50m,
                    AjustesCheckOut = 15.00m,
                    TotalGeneral = 503.50m,
                    TotalPagadoAcumulado = 300.00m,
                    SaldoRestante = 203.50m,
                    Pago = new PagoModel
                    {
                        Id = 99,
                        ReservacionId = 42,
                        CodigoReservacion = "RES-2026-0042",
                        Monto = 150.00m,
                        MetodoPago = "TarjetaCredito",
                        FechaPago = new DateTime(2026, 11, 26, 18, 30, 0, DateTimeKind.Utc),
                        ReferenciaTransaccion = "AUTH-778899",
                        TipoComprobante = "Recibo",
                        NumeroComprobante = "REC-2026-0099",
                        Notas = "Abono parcial en recepción"
                    },
                    ConsumosRestaurante = new List<PedidoRestauranteModel>
                    {
                        new()
                        {
                            Id = 15,
                            ReservacionId = 42,
                            FechaPedido = new DateTime(2026, 11, 25, 20, 15, 0, DateTimeKind.Utc),
                            EstadoPedido = "Entregado",
                            EsRoomService = true,
                            Subtotal = 60.00m,
                            RecargoServicio = 8.50m,
                            Total = 68.50m,
                            Detalles = new List<DetallePedidoModel>
                            {
                                new()
                                {
                                    Id = 1,
                                    PedidoId = 15,
                                    PlatilloId = 3,
                                    PlatilloNombre = "Ceviche Guanacasteco",
                                    Cantidad = 2,
                                    PrecioUnitario = 18.00m,
                                    Subtotal = 36.00m
                                },
                                new()
                                {
                                    Id = 2,
                                    PedidoId = 15,
                                    PlatilloId = 7,
                                    PlatilloNombre = "Casado Tico Premium",
                                    Cantidad = 1,
                                    PrecioUnitario = 24.00m,
                                    Subtotal = 24.00m
                                }
                            }
                        }
                    }
                };

                ExportadorReportes.ExportarComprobantePagoPdf(ruta, comp);

                AssertPdfValido(ruta);
            }
            finally
            {
                if (File.Exists(ruta))
                    File.Delete(ruta);
            }
        }

        [Fact]
        public void ExportarFacturaCheckOutPdf_ConFacturaFinalYConsumos_GeneraPdfValido()
        {
            string ruta = Path.Combine(Path.GetTempPath(), $"factura_checkout_{Guid.NewGuid():N}.pdf");
            try
            {
                var cuenta = new EstadoCuentaModel
                {
                    ReservacionId = 55,
                    Codigo = "RES-2026-0055",
                    ClienteNombre = "Carlos Mora Jiménez",
                    HabitacionNumero = "301",
                    Estado = "Completada",
                    CostoHospedaje = 650.00m,
                    TotalRestaurante = 95.00m,
                    AjustesCheckOut = 20.00m,
                    TotalGeneral = 765.00m,
                    TotalPagado = 765.00m,
                    SaldoPendiente = 0.00m,
                    NumeroFacturaFinal = "FAC-2026-0001",
                    Pagos = new List<PagoModel>
                    {
                        new()
                        {
                            Id = 10,
                            ReservacionId = 55,
                            Monto = 250.00m,
                            MetodoPago = "TransferenciaBancaria",
                            FechaPago = new DateTime(2026, 11, 20, 14, 0, 0, DateTimeKind.Utc),
                            ReferenciaTransaccion = "SINPE-001122",
                            TipoComprobante = "Recibo",
                            NumeroComprobante = "REC-2026-0010"
                        },
                        new()
                        {
                            Id = 11,
                            ReservacionId = 55,
                            Monto = 515.00m,
                            MetodoPago = "TarjetaDebito",
                            FechaPago = new DateTime(2026, 11, 26, 16, 45, 0, DateTimeKind.Utc),
                            ReferenciaTransaccion = "POS-994411",
                            TipoComprobante = "Factura",
                            NumeroComprobante = "FAC-2026-0001"
                        }
                    },
                    Pedidos = new List<PedidoRestauranteModel>
                    {
                        new()
                        {
                            Id = 21,
                            ReservacionId = 55,
                            FechaPedido = new DateTime(2026, 11, 24, 19, 0, 0, DateTimeKind.Utc),
                            EstadoPedido = "Entregado",
                            EsRoomService = true,
                            Subtotal = 50.00m,
                            RecargoServicio = 5.00m,
                            Total = 55.00m,
                            Detalles = new List<DetallePedidoModel>
                            {
                                new()
                                {
                                    Id = 100,
                                    PedidoId = 21,
                                    PlatilloId = 1,
                                    PlatilloNombre = "Filete a la Parrilla",
                                    Cantidad = 2,
                                    PrecioUnitario = 25.00m,
                                    Subtotal = 50.00m
                                }
                            }
                        },
                        new()
                        {
                            Id = 22,
                            ReservacionId = 55,
                            FechaPedido = new DateTime(2026, 11, 25, 13, 30, 0, DateTimeKind.Utc),
                            EstadoPedido = "Entregado",
                            EsRoomService = false,
                            NumeroMesa = "M-04",
                            Subtotal = 40.00m,
                            RecargoServicio = 0.00m,
                            Total = 40.00m,
                            Detalles = new List<DetallePedidoModel>
                            {
                                new()
                                {
                                    Id = 101,
                                    PedidoId = 22,
                                    PlatilloId = 5,
                                    PlatilloNombre = "Ensalada Tropical",
                                    Cantidad = 2,
                                    PrecioUnitario = 20.00m,
                                    Subtotal = 40.00m
                                }
                            }
                        }
                    }
                };

                ExportadorReportes.ExportarFacturaCheckOutPdf(ruta, cuenta);

                AssertPdfValido(ruta);
            }
            finally
            {
                if (File.Exists(ruta))
                    File.Delete(ruta);
            }
        }

        [Fact]
        public void ExportarFacturaCheckOutPdf_ConListasVacias_NoLanzaExcepcion()
        {
            string ruta = Path.Combine(Path.GetTempPath(), $"factura_vacia_{Guid.NewGuid():N}.pdf");
            try
            {
                var cuenta = new EstadoCuentaModel
                {
                    ReservacionId = 88,
                    Codigo = "RES-2026-0088",
                    ClienteNombre = "Laura Salas",
                    HabitacionNumero = "102",
                    Estado = "Confirmada",
                    CostoHospedaje = 180.00m,
                    TotalRestaurante = 0m,
                    AjustesCheckOut = 0m,
                    TotalGeneral = 180.00m,
                    TotalPagado = 0m,
                    SaldoPendiente = 180.00m,
                    NumeroFacturaFinal = null,
                    Pagos = new List<PagoModel>(),
                    Pedidos = new List<PedidoRestauranteModel>()
                };

                var ex = Record.Exception(() => ExportadorReportes.ExportarFacturaCheckOutPdf(ruta, cuenta));

                Assert.Null(ex);
                AssertPdfValido(ruta);
            }
            finally
            {
                if (File.Exists(ruta))
                    File.Delete(ruta);
            }
        }

        [Fact]
        public void ExportarComprobantePagoPdf_ConPagoNuloYConsumosVacios_GeneraPdfValido()
        {
            string ruta = Path.Combine(Path.GetTempPath(), $"comprobante_pago_nulo_{Guid.NewGuid():N}.pdf");
            try
            {
                var comp = new ComprobantePagoModel
                {
                    ReservacionId = 71,
                    CodigoReservacion = "RES-2026-0071",
                    ClienteNombre = "Mariana Vega",
                    ClienteDocumento = string.Empty,
                    HabitacionNumero = "105",
                    Pago = null!,
                    CostoHospedaje = 200m,
                    TotalRestaurante = 0m,
                    AjustesCheckOut = 0m,
                    TotalGeneral = 200m,
                    TotalPagadoAcumulado = 0m,
                    SaldoRestante = 200m,
                    ConsumosRestaurante = new List<PedidoRestauranteModel>()
                };

                var ex = Record.Exception(() => ExportadorReportes.ExportarComprobantePagoPdf(ruta, comp));

                Assert.Null(ex);
                AssertPdfValido(ruta);
            }
            finally
            {
                if (File.Exists(ruta))
                    File.Delete(ruta);
            }
        }

        [Fact]
        public void ExportarReportes_ArgumentosInvalidos_LanzaExcepcionEsperada()
        {
            string ruta = Path.Combine(Path.GetTempPath(), $"guard_{Guid.NewGuid():N}.pdf");

            Assert.Throws<ArgumentNullException>(() =>
                ExportadorReportes.ExportarFacturaCheckOutPdf(ruta, null!));
            Assert.Throws<ArgumentNullException>(() =>
                ExportadorReportes.ExportarComprobantePagoPdf(ruta, null!));
            Assert.Throws<ArgumentException>(() =>
                ExportadorReportes.ExportarFacturaCheckOutPdf("   ", new EstadoCuentaModel()));
            Assert.Throws<ArgumentException>(() =>
                ExportadorReportes.ExportarComprobantePagoPdf(string.Empty, new ComprobantePagoModel()));
        }

        private static void AssertPdfValido(string ruta)
        {
            Assert.True(File.Exists(ruta), $"El archivo PDF no se generó en {ruta}");
            var info = new FileInfo(ruta);
            Assert.True(info.Length > 500, $"El PDF generado es demasiado pequeño ({info.Length} bytes)");

            byte[] header = new byte[5];
            using (var fs = File.OpenRead(ruta))
            {
                int leidos = fs.Read(header, 0, header.Length);
                Assert.Equal(5, leidos);
            }

            Assert.Equal("%PDF-", Encoding.ASCII.GetString(header));
        }
    }
}
