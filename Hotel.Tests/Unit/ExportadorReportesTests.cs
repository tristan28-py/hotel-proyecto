using System.Text;
using ClosedXML.Excel;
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

        [Fact]
        public void ExportarExcel_ConLos6Reportes_CreaTodasLasHojasEsperadas()
        {
            string ruta = Path.Combine(Path.GetTempPath(), $"reporte_6_{Guid.NewGuid():N}.xlsx");
            try
            {
                var (mensual, ingresos, platillosTop, ocupacionPeriodo, reservaciones, pedidos) = CrearDatosCompletos6Reportes();

                ExportadorReportes.ExportarExcel(
                    ruta,
                    mensual,
                    ingresos,
                    platillosTop,
                    ocupacionPeriodo,
                    reservaciones,
                    pedidos);

                Assert.True(File.Exists(ruta), $"El archivo Excel no se generó en {ruta}");
                Assert.True(new FileInfo(ruta).Length > 1000);

                using var wb = new XLWorkbook(ruta);
                string[] hojasEsperadas =
                {
                    "Ocupación por Período",
                    "Ocupación por Habitación",
                    "Ocupación Mensual",
                    "Ingresos y Pagos",
                    "Platillos Top",
                    "Reservaciones",
                    "Pedidos Restaurante"
                };

                foreach (string hoja in hojasEsperadas)
                {
                    Assert.True(wb.Worksheets.Contains(hoja), $"Falta la hoja esperada '{hoja}'.");
                }

                var wsPeriodo = wb.Worksheet("Ocupación por Período");
                Assert.Equal("Período", wsPeriodo.Cell(1, 1).GetString());
                Assert.Equal(0.60, wsPeriodo.Cell(5, 2).GetDouble(), 3);
                Assert.Equal(0.80, wsPeriodo.Cell(6, 2).GetDouble(), 3);
                Assert.True(wsPeriodo.RowsUsed().Count() >= 14);

                var wsHab = wb.Worksheet("Ocupación por Habitación");
                Assert.Equal("Habitación", wsHab.Cell(1, 1).GetString());
                Assert.Equal(1.0, wsHab.Cell(2, 10).GetDouble(), 3);
                Assert.Equal(3, wsHab.RowsUsed().Count()); // encabezado + 2 habitaciones

                var wsMensual = wb.Worksheet("Ocupación Mensual");
                Assert.Equal("Año", wsMensual.Cell(1, 1).GetString());
                Assert.Equal(3, wsMensual.RowsUsed().Count()); // encabezado + 2 meses

                var wsIngresos = wb.Worksheet("Ingresos y Pagos");
                Assert.Equal("Período", wsIngresos.Cell(1, 1).GetString());
                Assert.Equal("Método", wsIngresos.Cell(6, 3).GetString());
                Assert.Equal("Tarjeta de crédito", wsIngresos.Cell(7, 3).GetString());
                Assert.True(wsIngresos.RowsUsed().Count() >= 7);

                var wsPlatillos = wb.Worksheet("Platillos Top");
                Assert.Equal("Categoría", wsPlatillos.Cell(1, 2).GetString());
                Assert.Equal(3, wsPlatillos.RowsUsed().Count());

                var wsReservas = wb.Worksheet("Reservaciones");
                Assert.Equal("Código", wsReservas.Cell(1, 1).GetString());
                Assert.Equal("Huésped", wsReservas.Cell(1, 2).GetString());
                Assert.Equal("Habitación", wsReservas.Cell(1, 3).GetString());
                Assert.Equal(3, wsReservas.RowsUsed().Count());

                var wsPedidos = wb.Worksheet("Pedidos Restaurante");
                Assert.Equal("Habitación", wsPedidos.Cell(1, 5).GetString());
                Assert.Equal("Huésped", wsPedidos.Cell(1, 6).GetString());
                Assert.Equal(3, wsPedidos.RowsUsed().Count());
            }
            finally
            {
                if (File.Exists(ruta))
                    File.Delete(ruta);
            }
        }

        [Fact]
        public void ExportarPdf_ConLos6Reportes_GeneraPdfValido()
        {
            string ruta = Path.Combine(Path.GetTempPath(), $"reporte_6_{Guid.NewGuid():N}.pdf");
            try
            {
                var (mensual, ingresos, platillosTop, ocupacionPeriodo, reservaciones, pedidos) = CrearDatosCompletos6Reportes();

                ExportadorReportes.ExportarPdf(
                    ruta,
                    mensual,
                    ingresos,
                    platillosTop,
                    ocupacionPeriodo,
                    reservaciones,
                    pedidos);

                AssertPdfValido(ruta, minBytes: 1000);
            }
            finally
            {
                if (File.Exists(ruta))
                    File.Delete(ruta);
            }
        }

        [Fact]
        public void ExportarExcelYPdf_ConDatosVacios_NoLanzaExcepcion()
        {
            string rutaXlsx = Path.Combine(Path.GetTempPath(), $"reporte_vacio_{Guid.NewGuid():N}.xlsx");
            string rutaPdf = Path.Combine(Path.GetTempPath(), $"reporte_vacio_{Guid.NewGuid():N}.pdf");
            try
            {
                Assert.Throws<ArgumentException>(() =>
                    ExportadorReportes.ExportarExcel("   ", new List<ResumenMensualOcupacionModel>(), null, new List<PlatilloMasSolicitadoModel>()));
                Assert.Throws<ArgumentException>(() =>
                    ExportadorReportes.ExportarExcel(string.Empty, null, null, null));
                Assert.Throws<ArgumentException>(() =>
                    ExportadorReportes.ExportarPdf("   ", new List<ResumenMensualOcupacionModel>(), null, new List<PlatilloMasSolicitadoModel>()));
                Assert.Throws<ArgumentException>(() =>
                    ExportadorReportes.ExportarPdf(string.Empty, null, null, null));

                var exXlsx = Record.Exception(() =>
                    ExportadorReportes.ExportarExcel(
                        rutaXlsx,
                        new List<ResumenMensualOcupacionModel>(),
                        null,
                        new List<PlatilloMasSolicitadoModel>(),
                        ocupacionPeriodo: null,
                        reservaciones: null,
                        pedidos: null));
                Assert.Null(exXlsx);
                Assert.True(File.Exists(rutaXlsx));

                var exPdf = Record.Exception(() =>
                    ExportadorReportes.ExportarPdf(
                        rutaPdf,
                        new List<ResumenMensualOcupacionModel>(),
                        null,
                        new List<PlatilloMasSolicitadoModel>(),
                        ocupacionPeriodo: null,
                        reservaciones: null,
                        pedidos: null));
                Assert.Null(exPdf);
                AssertPdfValido(rutaPdf);

                var exXlsxVacio6 = Record.Exception(() =>
                    ExportadorReportes.ExportarExcel(
                        rutaXlsx,
                        new List<ResumenMensualOcupacionModel>(),
                        new ReporteIngresosModel(),
                        new List<PlatilloMasSolicitadoModel>(),
                        new ReporteOcupacionPeriodoModel(),
                        new List<ReservacionModel>(),
                        new List<PedidoRestauranteModel>()));
                Assert.Null(exXlsxVacio6);

                var exPdfVacio6 = Record.Exception(() =>
                    ExportadorReportes.ExportarPdf(
                        rutaPdf,
                        new List<ResumenMensualOcupacionModel>(),
                        new ReporteIngresosModel(),
                        new List<PlatilloMasSolicitadoModel>(),
                        new ReporteOcupacionPeriodoModel(),
                        new List<ReservacionModel>(),
                        new List<PedidoRestauranteModel>()));
                Assert.Null(exPdfVacio6);
                AssertPdfValido(rutaPdf);
            }
            finally
            {
                if (File.Exists(rutaXlsx))
                    File.Delete(rutaXlsx);
                if (File.Exists(rutaPdf))
                    File.Delete(rutaPdf);
            }
        }

        private static (
            List<ResumenMensualOcupacionModel> Mensual,
            ReporteIngresosModel Ingresos,
            List<PlatilloMasSolicitadoModel> PlatillosTop,
            ReporteOcupacionPeriodoModel OcupacionPeriodo,
            List<ReservacionModel> Reservaciones,
            List<PedidoRestauranteModel> Pedidos) CrearDatosCompletos6Reportes()
        {
            var mensual = new List<ResumenMensualOcupacionModel>
            {
                new() { Anio = 2026, Mes = 10, MesNombre = "Octubre", CantidadReservaciones = 14, TotalFacturado = 4200m },
                new() { Anio = 2026, Mes = 11, MesNombre = "Noviembre", CantidadReservaciones = 19, TotalFacturado = 5850m }
            };

            var ingresos = new ReporteIngresosModel
            {
                FechaInicio = new DateOnly(2026, 11, 1),
                FechaFin = new DateOnly(2026, 11, 27),
                TotalPagosRecibidos = 4900m,
                TotalHospedajeProyectado = 5400m,
                TotalConsumosRestaurante = 620m,
                CantidadTransacciones = 2,
                DetallePagos = new List<PagoModel>
                {
                    new()
                    {
                        Id = 1,
                        ReservacionId = 10,
                        CodigoReservacion = "RES-2026-0010",
                        Monto = 2500m,
                        MetodoPago = "TarjetaCredito",
                        FechaPago = new DateTime(2026, 11, 10, 15, 30, 0, DateTimeKind.Utc),
                        TipoComprobante = "Factura",
                        NumeroComprobante = "FAC-2026-0010"
                    },
                    new()
                    {
                        Id = 2,
                        ReservacionId = 11,
                        CodigoReservacion = "RES-2026-0011",
                        Monto = 2400m,
                        MetodoPago = "TransferenciaBancaria",
                        FechaPago = new DateTime(2026, 11, 15, 18, 45, 0, DateTimeKind.Utc),
                        TipoComprobante = "Recibo",
                        NumeroComprobante = "REC-2026-0011"
                    }
                }
            };

            var platillosTop = new List<PlatilloMasSolicitadoModel>
            {
                new() { PlatilloId = 1, Nombre = "Ceviche Guanacasteco", Categoria = "Entradas", CantidadTotalSolicitada = 28, MontoTotalGenerado = 504m },
                new() { PlatilloId = 2, Nombre = "Casado Tico Premium", Categoria = "Platos Fuertes", CantidadTotalSolicitada = 21, MontoTotalGenerado = 504m }
            };

            var ocupacionPeriodo = new ReporteOcupacionPeriodoModel
            {
                FechaInicio = new DateOnly(2026, 11, 1),
                FechaFin = new DateOnly(2026, 11, 3),
                DiasPeriodo = 3,
                TotalHabitaciones = 12,
                HabitacionesActivas = 11,
                HabitacionesFueraDeServicio = 1,
                HabitacionesOperativas = 10,
                NochesOcupadas = 18,
                NochesReservadas = 6,
                NochesLibres = 6,
                NochesFueraDeServicio = 3,
                NochesDisponiblesTotales = 30,
                PorcentajeOcupacionPeriodo = 60.0m,
                PorcentajeCompromisoPeriodo = 80.0m,
                ResumenPorDia = new List<OcupacionDiaResumenModel>
                {
                    new() { Fecha = new DateOnly(2026, 11, 1), Ocupadas = 6, Reservadas = 2, Disponibles = 2, FueraDeServicio = 1 },
                    new() { Fecha = new DateOnly(2026, 11, 2), Ocupadas = 7, Reservadas = 2, Disponibles = 1, FueraDeServicio = 1 },
                    new() { Fecha = new DateOnly(2026, 11, 3), Ocupadas = 5, Reservadas = 2, Disponibles = 3, FueraDeServicio = 1 }
                },
                DetallePorHabitacion = new List<OcupacionHabitacionResumenModel>
                {
                    new()
                    {
                        HabitacionId = 1,
                        Numero = "101",
                        Piso = 1,
                        TipoHabitacion = "Suite Vista Mar",
                        EstadoOperativoActual = "Ocupada",
                        Activa = true,
                        NochesOcupadas = 3,
                        NochesReservadas = 0,
                        NochesDisponibles = 0,
                        NochesFueraDeServicio = 0,
                        PorcentajeOcupacion = 100.0m
                    },
                    new()
                    {
                        HabitacionId = 2,
                        Numero = "204",
                        Piso = 2,
                        TipoHabitacion = "Junior Suite",
                        EstadoOperativoActual = "Disponible",
                        Activa = true,
                        NochesOcupadas = 1,
                        NochesReservadas = 1,
                        NochesDisponibles = 1,
                        NochesFueraDeServicio = 0,
                        PorcentajeOcupacion = 33.3m
                    }
                }
            };

            var reservaciones = new List<ReservacionModel>
            {
                new()
                {
                    Id = 10,
                    Codigo = "RES-2026-0010",
                    ClienteNombreCompleto = "Sofía Méndez Castro",
                    HabitacionNumero = "101",
                    TipoHabitacionNombre = "Suite Vista Mar",
                    FechaInicio = new DateOnly(2026, 11, 1),
                    FechaFin = new DateOnly(2026, 11, 4),
                    Estado = "EnCurso",
                    CantidadHuespedes = 2,
                    CostoTotal = 900m,
                    TotalPagado = 500m,
                    SaldoPendiente = 400m
                },
                new()
                {
                    Id = 11,
                    Codigo = "RES-2026-0011",
                    ClienteNombreCompleto = "Carlos Mora Jiménez",
                    HabitacionNumero = "204",
                    TipoHabitacionNombre = "Junior Suite",
                    FechaInicio = new DateOnly(2026, 11, 2),
                    FechaFin = new DateOnly(2026, 11, 5),
                    Estado = "Confirmada",
                    CantidadHuespedes = 3,
                    CostoTotal = 750m,
                    TotalPagado = 750m,
                    SaldoPendiente = 0m
                }
            };

            var pedidos = new List<PedidoRestauranteModel>
            {
                new()
                {
                    Id = 51,
                    ReservacionId = 10,
                    CodigoReservacion = "RES-2026-0010",
                    HabitacionNumero = "101",
                    ClienteNombre = "Sofía Méndez Castro",
                    FechaPedido = new DateTime(2026, 11, 1, 19, 0, 0, DateTimeKind.Utc),
                    FechaHoraDeseada = new DateTime(2026, 11, 1, 19, 30, 0, DateTimeKind.Utc),
                    EsRoomService = true,
                    EstadoPedido = "Entregado",
                    Subtotal = 60m,
                    RecargoServicio = 6m,
                    Total = 66m
                },
                new()
                {
                    Id = 52,
                    ReservacionId = 11,
                    CodigoReservacion = "RES-2026-0011",
                    HabitacionNumero = "204",
                    ClienteNombre = "Carlos Mora Jiménez",
                    FechaPedido = new DateTime(2026, 11, 2, 13, 0, 0, DateTimeKind.Utc),
                    FechaHoraDeseada = new DateTime(2026, 11, 2, 13, 20, 0, DateTimeKind.Utc),
                    EsRoomService = false,
                    NumeroMesa = "M-04",
                    EstadoPedido = "EnCocina",
                    Subtotal = 42m,
                    RecargoServicio = 0m,
                    Total = 42m
                }
            };

            return (mensual, ingresos, platillosTop, ocupacionPeriodo, reservaciones, pedidos);
        }

        private static void AssertPdfValido(string ruta, int minBytes = 500)
        {
            Assert.True(File.Exists(ruta), $"El archivo PDF no se generó en {ruta}");
            var info = new FileInfo(ruta);
            Assert.True(info.Length > minBytes, $"El PDF generado es demasiado pequeño ({info.Length} bytes, esperado > {minBytes})");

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
