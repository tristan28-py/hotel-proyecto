using System.Runtime.ExceptionServices;
using System.Text.Json;
using System.Windows.Forms;
using Hotel.WindowsForms.Helpers;
using Hotel.WindowsForms.Models;
using Hotel.WindowsForms.Services;
using Xunit;

namespace Hotel.Tests.Unit
{
    public class HotelApiClientTests
    {
        private static readonly JsonSerializerOptions CamelCaseOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        [Fact]
        public void HotelApiClient_EsTokenValidoParaHeader_RechazaNoAsciiControlYEspacios()
        {
            Assert.False(HotelApiClient.EsTokenValidoParaHeader(null));
            Assert.False(HotelApiClient.EsTokenValidoParaHeader(string.Empty));
            Assert.False(HotelApiClient.EsTokenValidoParaHeader("   "));
            Assert.False(HotelApiClient.EsTokenValidoParaHeader("abcñdef"));
            Assert.False(HotelApiClient.EsTokenValidoParaHeader("abc\r\ndef"));
            Assert.False(HotelApiClient.EsTokenValidoParaHeader("abc def"));
            Assert.False(HotelApiClient.EsTokenValidoParaHeader("abc\tdef"));
            Assert.True(HotelApiClient.EsTokenValidoParaHeader("eyJhbGciOiJIUzI1NiJ9.payload.sig"));
        }

        [Fact]
        public void HotelApiClient_BaseUrl_NormalizaYValida()
        {
            var invalido = new HotelApiClient("not-a-url");
            Assert.Equal("http://localhost:5295", invalido.BaseUrl);

            var normalizado = new HotelApiClient("http://127.0.0.1:5295/");
            Assert.Equal("http://127.0.0.1:5295", normalizado.BaseUrl);

            bool actualizado = normalizado.ActualizarBaseUrl("http://localhost:6000/");
            Assert.True(actualizado);
            Assert.Equal("http://localhost:6000", normalizado.BaseUrl);

            Assert.False(normalizado.ActualizarBaseUrl("not-a-url"));
            Assert.Equal("http://localhost:6000", normalizado.BaseUrl);
        }

        [Fact]
        public async Task HotelRealtimeService_DesconectarSinConexion_NoLanzaExcepcion()
        {
            await using var realtime = new HotelRealtimeService();

            Action<EventoOperativoModel> handler = _ => { };
            realtime.EventoOperativoRegistrado += handler;
            realtime.EventoOperativoRegistrado -= handler;

            await realtime.DesconectarAsync();
            await realtime.DesconectarAsync();

            Assert.False(realtime.EstaConectado);
        }

        [Fact]
        public void HotelClientModels_DeserializaContratosFase1()
        {
            const string reservaJson = """
                {
                  "id": 42,
                  "codigo": "RES-2026-0042",
                  "clienteId": 7,
                  "clienteNombreCompleto": "Ana Pérez",
                  "clienteDocumento": "1-1234-5678",
                  "habitacionId": 12,
                  "habitacionNumero": "204",
                  "tipoHabitacionNombre": "Suite Vista Mar",
                  "fechaInicio": "2026-12-01",
                  "fechaFin": "2026-12-04",
                  "estado": "Confirmada",
                  "cantidadHuespedes": 2,
                  "costoTotal": 450.00,
                  "saldoPendiente": 200.00,
                  "rowVersion": "AQIDBAUGBwg="
                }
                """;
            var reserva = JsonSerializer.Deserialize<ReservacionModel>(reservaJson, CamelCaseOptions);
            Assert.NotNull(reserva);
            Assert.Equal(42, reserva!.Id);
            Assert.Equal("RES-2026-0042", reserva.Codigo);
            Assert.Equal(new DateOnly(2026, 12, 1), reserva.FechaInicio);
            Assert.Equal(new DateOnly(2026, 12, 4), reserva.FechaFin);
            Assert.Equal(new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 }, reserva.RowVersion);

            const string cotizacionJson = """
                {
                  "habitacionId": 12,
                  "habitacionNumero": "204",
                  "tipoHabitacion": "Suite Vista Mar",
                  "disponible": true,
                  "noches": 3,
                  "tarifaBasePorNoche": 150.00,
                  "subtotalHospedaje": 450.00,
                  "recargoTemporada": 45.00,
                  "recargoPersonasExtra": 20.00,
                  "descuentoCliente": 15.00,
                  "porcentajeIva": 0.13,
                  "impuestos": 65.00,
                  "costoTotal": 565.00,
                  "montoAnticipoRequerido": 169.50,
                  "detalleTemporada": "Temporada alta"
                }
                """;
            var cotizacion = JsonSerializer.Deserialize<CotizacionResponseModel>(cotizacionJson, CamelCaseOptions);
            Assert.NotNull(cotizacion);
            Assert.Equal(0.13m, cotizacion!.PorcentajeIva);
            Assert.Equal(565.00m, cotizacion.CostoTotal);

            const string estadoCuentaJson = """
                {
                  "reservacionId": 42,
                  "codigo": "RES-2026-0042",
                  "clienteNombre": "Ana Pérez",
                  "habitacionNumero": "204",
                  "estado": "Completada",
                  "costoHospedaje": 565.00,
                  "totalRestaurante": 85.00,
                  "ajustesCheckOut": 10.00,
                  "totalGeneral": 660.00,
                  "totalPagado": 660.00,
                  "saldoPendiente": 0.00,
                  "numeroFacturaFinal": "FAC-2026-0001",
                  "pagos": [],
                  "pedidos": []
                }
                """;
            var estadoCuenta = JsonSerializer.Deserialize<EstadoCuentaModel>(estadoCuentaJson, CamelCaseOptions);
            Assert.NotNull(estadoCuenta);
            Assert.Equal("FAC-2026-0001", estadoCuenta!.NumeroFacturaFinal);
            Assert.Equal(660.00m, estadoCuenta.TotalGeneral);

            const string kpiJson = """
                {
                  "totalHabitacionesActivas": 20,
                  "habitacionesDisponibles": 10,
                  "habitacionesOcupadas": 5,
                  "habitacionesReservadas": 2,
                  "habitacionesEnLimpieza": 1,
                  "habitacionesEnMantenimiento": 1,
                  "habitacionesBloqueadas": 1,
                  "habitacionesInactivas": 3,
                  "porcentajeOcupacion": 25.0,
                  "llegadasPendientesHoy": 4,
                  "salidasProgramadasHoy": 2,
                  "ingresosDelMes": 12450.50,
                  "pedidosActivosCocina": 6
                }
                """;
            var kpi = JsonSerializer.Deserialize<DashboardKpiModel>(kpiJson, CamelCaseOptions);
            Assert.NotNull(kpi);
            Assert.Equal(3, kpi!.HabitacionesInactivas);
            Assert.Equal(20, kpi.TotalHabitacionesActivas);
            Assert.Equal(12450.50m, kpi.IngresosDelMes);

            const string comprobanteJson = """
                {
                  "pago": {
                    "id": 99,
                    "reservacionId": 42,
                    "codigoReservacion": "RES-2026-0042",
                    "monto": 250.00,
                    "metodoPago": "Tarjeta",
                    "fechaPago": "2026-12-02T14:30:00Z",
                    "referenciaTransaccion": "TX-9988",
                    "tipoComprobante": "Recibo",
                    "numeroComprobante": "REC-2026-0099",
                    "notas": "Abono parcial"
                  },
                  "reservacionId": 42,
                  "codigoReservacion": "RES-2026-0042",
                  "clienteNombre": "Ana Pérez",
                  "clienteDocumento": "1-1234-5678",
                  "habitacionNumero": "204",
                  "costoHospedaje": 565.00,
                  "totalRestaurante": 85.00,
                  "ajustesCheckOut": 10.00,
                  "totalGeneral": 660.00,
                  "totalPagadoAcumulado": 450.00,
                  "saldoRestante": 210.00,
                  "consumosRestaurante": [
                    {
                      "id": 15,
                      "reservacionId": 42,
                      "estadoPedido": "Entregado",
                      "subtotal": 75.00,
                      "recargoServicio": 10.00,
                      "total": 85.00,
                      "esRoomService": true
                    }
                  ]
                }
                """;
            var comprobante = JsonSerializer.Deserialize<ComprobantePagoModel>(comprobanteJson, CamelCaseOptions);
            Assert.NotNull(comprobante);
            Assert.Equal(99, comprobante!.Pago.Id);
            Assert.Equal("REC-2026-0099", comprobante.Pago.NumeroComprobante);
            Assert.Equal(42, comprobante.ReservacionId);
            Assert.Equal("RES-2026-0042", comprobante.CodigoReservacion);
            Assert.Equal("Ana Pérez", comprobante.ClienteNombre);
            Assert.Equal("1-1234-5678", comprobante.ClienteDocumento);
            Assert.Equal("204", comprobante.HabitacionNumero);
            Assert.Equal(565.00m, comprobante.CostoHospedaje);
            Assert.Equal(85.00m, comprobante.TotalRestaurante);
            Assert.Equal(10.00m, comprobante.AjustesCheckOut);
            Assert.Equal(660.00m, comprobante.TotalGeneral);
            Assert.Equal(450.00m, comprobante.TotalPagadoAcumulado);
            Assert.Equal(210.00m, comprobante.SaldoRestante);
            Assert.Single(comprobante.ConsumosRestaurante);
            Assert.Equal(85.00m, comprobante.ConsumosRestaurante[0].Total);

            const string ocupacionPeriodoJson = """
                {
                  "fechaInicio": "2026-12-01",
                  "fechaFin": "2026-12-03",
                  "diasPeriodo": 3,
                  "totalHabitaciones": 10,
                  "habitacionesActivas": 9,
                  "habitacionesFueraDeServicio": 1,
                  "habitacionesOperativas": 8,
                  "nochesOcupadas": 12,
                  "nochesReservadas": 6,
                  "nochesLibres": 6,
                  "nochesFueraDeServicio": 3,
                  "nochesDisponiblesTotales": 24,
                  "porcentajeOcupacionPeriodo": 50.0,
                  "porcentajeCompromisoPeriodo": 75.0,
                  "resumenPorDia": [
                    {
                      "fecha": "2026-12-01",
                      "ocupadas": 4,
                      "reservadas": 2,
                      "disponibles": 2,
                      "fueraDeServicio": 1
                    }
                  ],
                  "detallePorHabitacion": [
                    {
                      "habitacionId": 12,
                      "numero": "204",
                      "piso": 2,
                      "tipoHabitacion": "Suite Vista Mar",
                      "estadoOperativoActual": "Ocupada",
                      "activa": true,
                      "nochesOcupadas": 2,
                      "nochesReservadas": 1,
                      "nochesDisponibles": 0,
                      "nochesFueraDeServicio": 0,
                      "porcentajeOcupacion": 66.67
                    }
                  ]
                }
                """;
            var ocupacion = JsonSerializer.Deserialize<ReporteOcupacionPeriodoModel>(ocupacionPeriodoJson, CamelCaseOptions);
            Assert.NotNull(ocupacion);
            Assert.Equal(new DateOnly(2026, 12, 1), ocupacion!.FechaInicio);
            Assert.Equal(new DateOnly(2026, 12, 3), ocupacion.FechaFin);
            Assert.Equal(3, ocupacion.DiasPeriodo);
            Assert.Equal(10, ocupacion.TotalHabitaciones);
            Assert.Equal(9, ocupacion.HabitacionesActivas);
            Assert.Equal(1, ocupacion.HabitacionesFueraDeServicio);
            Assert.Equal(8, ocupacion.HabitacionesOperativas);
            Assert.Equal(12, ocupacion.NochesOcupadas);
            Assert.Equal(6, ocupacion.NochesReservadas);
            Assert.Equal(6, ocupacion.NochesLibres);
            Assert.Equal(3, ocupacion.NochesFueraDeServicio);
            Assert.Equal(24, ocupacion.NochesDisponiblesTotales);
            Assert.Equal(50.0m, ocupacion.PorcentajeOcupacionPeriodo);
            Assert.Equal(75.0m, ocupacion.PorcentajeCompromisoPeriodo);
            Assert.Single(ocupacion.ResumenPorDia);
            Assert.Equal(4, ocupacion.ResumenPorDia[0].Ocupadas);
            Assert.Equal(1, ocupacion.ResumenPorDia[0].FueraDeServicio);
            Assert.Single(ocupacion.DetallePorHabitacion);
            Assert.Equal("204", ocupacion.DetallePorHabitacion[0].Numero);
            Assert.True(ocupacion.DetallePorHabitacion[0].Activa);
            Assert.Equal(66.67m, ocupacion.DetallePorHabitacion[0].PorcentajeOcupacion);

            const string contextoJson = """
                {
                  "generadoUtc": "2026-12-01T15:00:00Z",
                  "fechaHotel": "2026-12-01",
                  "rol": "Administrador",
                  "clienteId": null,
                  "kpis": {
                    "totalHabitacionesActivas": 20,
                    "habitacionesInactivas": 2,
                    "porcentajeOcupacion": 40.0
                  },
                  "alertas": [
                    {
                      "codigo": "LLEGADAS_HOY",
                      "severidad": "Alerta",
                      "titulo": "Llegadas pendientes",
                      "mensaje": "Hay 3 llegadas por registrar hoy.",
                      "cantidad": 3,
                      "modulo": "CheckInOut"
                    }
                  ],
                  "reservacionesCliente": [],
                  "pedidosActivosCliente": [],
                  "saldoPendienteCliente": 0.00,
                  "eventosRecientes": [
                    {
                      "id": "evt001",
                      "evento": "ReservacionesActualizadas",
                      "modulo": "Reservaciones",
                      "accion": "Crear",
                      "entidadId": 42,
                      "clienteId": 7,
                      "resumen": "Reservación RES-2026-0042 creada",
                      "usuario": "admin",
                      "rol": "Administrador",
                      "fechaUtc": "2026-12-01T14:55:00Z",
                      "datos": { "codigo": "RES-2026-0042" }
                    }
                  ],
                  "accionesSugeridas": [
                    "Revisar llegadas pendientes de hoy"
                  ]
                }
                """;
            var contexto = JsonSerializer.Deserialize<ContextoOperativoModel>(contextoJson, CamelCaseOptions);
            Assert.NotNull(contexto);
            Assert.Equal(new DateOnly(2026, 12, 1), contexto!.FechaHotel);
            Assert.Equal("Administrador", contexto.Rol);
            Assert.Null(contexto.ClienteId);
            Assert.NotNull(contexto.Kpis);
            Assert.Equal(2, contexto.Kpis!.HabitacionesInactivas);
            Assert.Single(contexto.Alertas);
            Assert.Equal("LLEGADAS_HOY", contexto.Alertas[0].Codigo);
            Assert.Equal("Alerta", contexto.Alertas[0].Severidad);
            Assert.Equal(3, contexto.Alertas[0].Cantidad);
            Assert.Equal("CheckInOut", contexto.Alertas[0].Modulo);
            Assert.Single(contexto.EventosRecientes);
            Assert.Equal("evt001", contexto.EventosRecientes[0].Id);
            Assert.Equal("ReservacionesActualizadas", contexto.EventosRecientes[0].Evento);
            Assert.Equal("Reservaciones", contexto.EventosRecientes[0].Modulo);
            Assert.Equal("Crear", contexto.EventosRecientes[0].Accion);
            Assert.Equal(42, contexto.EventosRecientes[0].EntidadId);
            Assert.Equal(7, contexto.EventosRecientes[0].ClienteId);
            Assert.Equal("admin", contexto.EventosRecientes[0].Usuario);
            Assert.Equal("Administrador", contexto.EventosRecientes[0].Rol);
            Assert.NotNull(contexto.EventosRecientes[0].Datos);
            Assert.Single(contexto.AccionesSugeridas);
            Assert.Equal("Revisar llegadas pendientes de hoy", contexto.AccionesSugeridas[0]);
        }

        [Fact]
        public void UiTheme_AjustarSplitSeguro_NuncaLanzaExcepcionConAnchoPequeno()
        {
            EjecutarEnSta(() =>
            {
                using var form = new Form { Size = new Size(300, 400) };
                using var split = new SplitContainer
                {
                    Orientation = Orientation.Vertical,
                    Size = new Size(200, 300)
                };
                form.Controls.Add(split);
                form.CreateControl();

                var ex = Record.Exception(() => UiTheme.AjustarSplitSeguro(split, 420, 260, 260));
                Assert.Null(ex);

                int minValido = split.Panel1MinSize;
                int maxValido = split.Width - split.Panel2MinSize - split.SplitterWidth;
                Assert.True(minValido <= maxValido, $"Rango inválido: [{minValido}, {maxValido}]");
                Assert.InRange(split.SplitterDistance, minValido, maxValido);

                // También verificar reducción dinámica con handle creado y orientación horizontal
                split.Size = new Size(800, 400);
                UiTheme.AjustarSplitSeguro(split, 420, 260, 260);
                Assert.Equal(420, split.SplitterDistance);

                split.Size = new Size(200, 400);
                UiTheme.AjustarSplitSeguro(split, 420, 260, 260);
                Assert.InRange(split.SplitterDistance, split.Panel1MinSize, split.Width - split.Panel2MinSize - split.SplitterWidth);

                using var splitHoriz = new SplitContainer
                {
                    Orientation = Orientation.Horizontal,
                    Size = new Size(400, 180)
                };
                form.Controls.Add(splitHoriz);
                var exHoriz = Record.Exception(() => UiTheme.AjustarSplitSeguro(splitHoriz, 300, 200, 200));
                Assert.Null(exHoriz);
                Assert.InRange(splitHoriz.SplitterDistance, splitHoriz.Panel1MinSize, splitHoriz.Height - splitHoriz.Panel2MinSize - splitHoriz.SplitterWidth);
            });
        }

        [Fact]
        public void UiTheme_ConfigurarBarraFiltros_YHelpersAdicionales_FuncionanCorrectamente()
        {
            EjecutarEnSta(() =>
            {
                using var parent = new Panel { Size = new Size(640, 400), Padding = new Padding(10) };
                using var flp = new FlowLayoutPanel();

                UiTheme.ConfigurarBarraFiltros(flp);
                parent.Controls.Add(flp);
                // Llamada repetida no debe duplicar comportamiento ni fallar
                UiTheme.ConfigurarBarraFiltros(flp);

                Assert.Equal(DockStyle.Top, flp.Dock);
                Assert.True(flp.AutoSize);
                Assert.Equal(AutoSizeMode.GrowAndShrink, flp.AutoSizeMode);
                Assert.True(flp.WrapContents);
                Assert.Equal(FlowDirection.LeftToRight, flp.FlowDirection);
                Assert.Equal(UiTheme.SuperficieLino, flp.BackColor);
                Assert.Equal(new Padding(12, 8, 12, 8), flp.Padding);
                Assert.Equal(new Size(620, 0), flp.MaximumSize);

                parent.Size = new Size(480, 400);
                Assert.Equal(new Size(460, 0), flp.MaximumSize);

                parent.Size = new Size(120, 400);
                Assert.Equal(new Size(200, 0), flp.MaximumSize);

                using var tab = new TabControl();
                UiTheme.EstilizarTabControl(tab, 150);
                Assert.Equal(150, tab.ItemSize.Width);

                Assert.Equal("Crítica", UiTheme.EtiquetaEstadoLegible("Critica"));
                Assert.Equal("Bloqueada", UiTheme.EtiquetaEstadoLegible("Bloqueada"));
                Assert.Equal("Inactiva", UiTheme.EtiquetaEstadoLegible("Inactiva"));
                Assert.Equal("Alerta", UiTheme.EtiquetaEstadoLegible("Alerta"));
                Assert.Equal("Info", UiTheme.EtiquetaEstadoLegible("Info"));

                using var bmp = new Bitmap(24, 24);
                using var g = Graphics.FromImage(bmp);
                Assert.Null(Record.Exception(() => VectorIcons.Draw(g, IconKind.MessageCircle, new RectangleF(4, 4, 16, 16), UiTheme.Primario)));
                Assert.Null(Record.Exception(() => VectorIcons.Draw(g, IconKind.Send, new RectangleF(4, 4, 16, 16), UiTheme.Primario)));
            });
        }

        [Fact]
        public void UiTheme_LimpiarControlesConDispose_DisponeHijosYLimpiaColeccion()
        {
            EjecutarEnSta(() =>
            {
                using var parent = new Panel();
                var hijos = new[] { new Panel(), new Panel(), new Panel() };
                foreach (var hijo in hijos)
                {
                    parent.Controls.Add(hijo);
                }

                UiTheme.LimpiarControlesConDispose(parent);

                Assert.Empty(parent.Controls);
                foreach (var hijo in hijos)
                {
                    Assert.True(hijo.IsDisposed);
                }
            });
        }

        private static void EjecutarEnSta(Action accion)
        {
            Exception? error = null;
            var hilo = new Thread(() =>
            {
                try
                {
                    accion();
                }
                catch (Exception ex)
                {
                    error = ex;
                }
            });
            hilo.SetApartmentState(ApartmentState.STA);
            hilo.Start();
            hilo.Join();

            if (error != null)
            {
                ExceptionDispatchInfo.Capture(error).Throw();
            }
        }
    }
}
