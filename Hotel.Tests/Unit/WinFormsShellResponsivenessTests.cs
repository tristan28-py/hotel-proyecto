using System.Drawing;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Windows.Forms;
using Hotel.WindowsForms.Controllers;
using Hotel.WindowsForms.Models;
using Hotel.WindowsForms.Services;
using Hotel.WindowsForms.Views;
using Xunit;

namespace Hotel.Tests.Unit
{
    public class WinFormsShellResponsivenessTests
    {
        [Fact]
        public void FrmLogin_IniciaMaximizadoYSeAdaptaAlRedimensionar()
        {
            EjecutarEnSta(() =>
            {
                var app = new HotelAppContext("http://localhost:5295");
                using var frm = new FrmLogin(app);

                Assert.Equal(FormWindowState.Maximized, frm.WindowState);
                Assert.Equal(FormBorderStyle.Sizable, frm.FormBorderStyle);
                Assert.True(frm.MaximizeBox);
                Assert.True(frm.MinimizeBox);
                Assert.Equal(new Size(900, 600), frm.MinimumSize);

                frm.WindowState = FormWindowState.Normal;
                frm.CreateControl();
                _ = frm.Handle;

                var pnlMarca = EncontrarControl<Panel>(frm, "pnlMarca");
                var tabAuth = EncontrarControl<TabControl>(frm, "tabAuth");
                var tabLogin = EncontrarControl<TabPage>(frm, "tabLogin");
                var tabRegistro = EncontrarControl<TabPage>(frm, "tabRegistro");
                var pnlLoginContenedor = EncontrarControl<Panel>(frm, "pnlLoginContenedor");
                var pnlRegistroContenedor = EncontrarControl<Panel>(frm, "pnlRegistroContenedor");
                var lblNombreHotel = EncontrarControl<Label>(frm, "lblNombreHotel");
                var btnDemoAdmin = EncontrarControl<Button>(frm, "btnDemoAdmin");
                var btnDemoCliente = EncontrarControl<Button>(frm, "btnDemoCliente");

                Assert.True(tabLogin.AutoScroll);
                Assert.True(tabRegistro.AutoScroll);
                Assert.Same(tabLogin, pnlLoginContenedor.Parent);
                Assert.Same(tabRegistro, pnlRegistroContenedor.Parent);

                var tamanos = new[]
                {
                    new Size(900, 600),
                    new Size(1280, 720),
                    new Size(1920, 1080)
                };

                int anchoMarcaMinimo = 0;
                int anchoMarcaMaximo = 0;
                int maxContenedorEsperado = frm.LogicalToDeviceUnits(460);

                foreach (var tamano in tamanos)
                {
                    var ex = Record.Exception(() =>
                    {
                        frm.Size = tamano;
                        frm.PerformLayout();
                        using var bmp = new Bitmap(Math.Max(1, pnlMarca.Width), Math.Max(1, pnlMarca.Height));
                        pnlMarca.DrawToBitmap(bmp, new Rectangle(Point.Empty, pnlMarca.Size));
                    });

                    Assert.Null(ex);
                    Assert.InRange(pnlMarca.Width, frm.LogicalToDeviceUnits(340), frm.LogicalToDeviceUnits(560));
                    Assert.True(tabAuth.Width > 300, $"tabAuth.Width={tabAuth.Width} en {tamano}");
                    Assert.True(tabAuth.Height > 300, $"tabAuth.Height={tabAuth.Height} en {tamano}");
                    Assert.True(lblNombreHotel.Bottom < btnDemoAdmin.Top,
                        $"lblNombreHotel ({lblNombreHotel.Bottom}) colisionó con btnDemoAdmin ({btnDemoAdmin.Top}) en {tamano}");
                    Assert.True(btnDemoAdmin.Bottom <= pnlMarca.ClientSize.Height,
                        $"btnDemoAdmin ({btnDemoAdmin.Bottom}) excedió pnlMarca ({pnlMarca.ClientSize.Height}) en {tamano}");
                    Assert.True(btnDemoCliente.Right <= pnlMarca.ClientSize.Width,
                        $"btnDemoCliente ({btnDemoCliente.Right}) excedió ancho de pnlMarca ({pnlMarca.ClientSize.Width}) en {tamano}");
                    Assert.True(pnlLoginContenedor.Width <= maxContenedorEsperado,
                        $"pnlLoginContenedor.Width={pnlLoginContenedor.Width} excedió {maxContenedorEsperado} en {tamano}");
                    Assert.True(pnlRegistroContenedor.Width <= maxContenedorEsperado,
                        $"pnlRegistroContenedor.Width={pnlRegistroContenedor.Width} excedió {maxContenedorEsperado} en {tamano}");

                    if (tamano == new Size(900, 600))
                        anchoMarcaMinimo = pnlMarca.Width;
                    if (tamano == new Size(1920, 1080))
                        anchoMarcaMaximo = pnlMarca.Width;
                }

                Assert.True(anchoMarcaMaximo > anchoMarcaMinimo,
                    $"pnlMarca debe escalar al agrandar ventana: 900x600={anchoMarcaMinimo}, 1920x1080={anchoMarcaMaximo}");
                Assert.True(pnlLoginContenedor.Left > frm.LogicalToDeviceUnits(12),
                    $"pnlLoginContenedor debe centrarse en pantallas amplias (Left={pnlLoginContenedor.Left})");
            });
        }

        [Fact]
        public void FrmLogin_CambioPestanaRegistroCentraYRestablecerLimpiaPiiYRechazaTokenMalformado()
        {
            EjecutarEnSta(() =>
            {
                var app = new HotelAppContext("http://localhost:5295");
                using var frm = new FrmLogin(app);
                frm.WindowState = FormWindowState.Normal;
                frm.CreateControl();
                _ = frm.Handle;
                frm.Size = new Size(1280, 720);
                frm.PerformLayout();

                var tabAuth = EncontrarControl<TabControl>(frm, "tabAuth");
                var btnIngresar = EncontrarControl<Button>(frm, "btnIngresar");
                var btnRegistrar = EncontrarControl<Button>(frm, "btnRegistrar");
                var pnlRegistroContenedor = EncontrarControl<Panel>(frm, "pnlRegistroContenedor");
                var txtPassword = EncontrarControl<TextBox>(frm, "txtPassword");
                var txtRegUser = EncontrarControl<TextBox>(frm, "txtRegUser");
                var txtRegPass = EncontrarControl<TextBox>(frm, "txtRegPass");
                var txtRegNumDoc = EncontrarControl<TextBox>(frm, "txtRegNumDoc");
                var txtRegNombres = EncontrarControl<TextBox>(frm, "txtRegNombres");
                var txtRegApellidos = EncontrarControl<TextBox>(frm, "txtRegApellidos");
                var txtRegEmail = EncontrarControl<TextBox>(frm, "txtRegEmail");
                var txtRegTel = EncontrarControl<TextBox>(frm, "txtRegTel");
                var cboRegTipoDoc = EncontrarControl<ComboBox>(frm, "cboRegTipoDoc");

                _ = tabAuth.Handle;
                tabAuth.SelectedIndex = 1;
                frm.PerformLayout();

                Assert.Same(btnRegistrar, frm.AcceptButton);
                Assert.True(pnlRegistroContenedor.Left > frm.LogicalToDeviceUnits(12),
                    $"pnlRegistroContenedor debe centrarse al abrir pestaña Registro (Left={pnlRegistroContenedor.Left})");

                txtPassword.Text = "Secreta123!";
                txtRegUser.Text = "huesped.prueba";
                txtRegPass.Text = "ClaveReg456!";
                txtRegNumDoc.Text = "1-2345-6789";
                txtRegNombres.Text = "Sofía";
                txtRegApellidos.Text = "Méndez";
                txtRegEmail.Text = "sofia@ejemplo.com";
                txtRegTel.Text = "8888-9999";
                cboRegTipoDoc.SelectedIndex = 2;

                var restablecer = typeof(FrmLogin).GetMethod(
                    "RestablecerEstadoTrasCierreSesion",
                    BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.NotNull(restablecer);
                restablecer!.Invoke(frm, null);

                Assert.Equal(string.Empty, txtPassword.Text);
                Assert.Equal(string.Empty, txtRegUser.Text);
                Assert.Equal(string.Empty, txtRegPass.Text);
                Assert.Equal(string.Empty, txtRegNumDoc.Text);
                Assert.Equal(string.Empty, txtRegNombres.Text);
                Assert.Equal(string.Empty, txtRegApellidos.Text);
                Assert.Equal(string.Empty, txtRegEmail.Text);
                Assert.Equal(string.Empty, txtRegTel.Text);
                Assert.Equal(0, cboRegTipoDoc.SelectedIndex);
                Assert.Equal(0, tabAuth.SelectedIndex);
                Assert.Same(btnIngresar, frm.AcceptButton);

                var abrirPrincipal = typeof(FrmLogin).GetMethod(
                    "AbrirPrincipal",
                    BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.NotNull(abrirPrincipal);

                foreach (string tokenInvalido in new[] { "", "   ", "token\r\ninyectado", "token con espacios" })
                {
                    Assert.False(HotelApiClient.EsTokenValidoParaHeader(tokenInvalido));
                    abrirPrincipal!.Invoke(frm, new object[]
                    {
                        new LoginResponseModel
                        {
                            UsuarioId = 9,
                            Username = "invalido",
                            NombreCompleto = "Prueba Token",
                            Rol = "Cliente",
                            Token = tokenInvalido
                        }
                    });
                    Assert.Null(app.SesionActual);
                }
            });
        }

        [Fact]
        public void FrmPrincipal_IniciaMaximizadoYSeAdaptaAlRedimensionar()
        {
            EjecutarEnSta(() =>
            {
                var app = new HotelAppContext("http://localhost:5295");
                using var frm = new FrmPrincipal(app);

                Assert.Equal(FormWindowState.Maximized, frm.WindowState);
                Assert.Equal(new Size(960, 620), frm.MinimumSize);

                frm.WindowState = FormWindowState.Normal;
                frm.CreateControl();
                _ = frm.Handle;

                var pnlMenuLateral = EncontrarControl<Panel>(frm, "pnlMenuLateral");
                var pnlDashboard = EncontrarControl<Panel>(frm, "pnlDashboard");
                var flpAccesos = EncontrarControl<FlowLayoutPanel>(frm, "flpAccesos");
                var pnlSuperior = EncontrarControl<Panel>(frm, "pnlSuperior");
                var btnCerrarSesion = EncontrarControl<Button>(frm, "btnCerrarSesion");
                var lblTituloApp = EncontrarControl<Label>(frm, "lblTituloApp");
                var tlpInferior = EncontrarControl<TableLayoutPanel>(frm, "tlpInferior");

                Assert.True(pnlMenuLateral.AutoScroll);
                Assert.True(flpAccesos.AutoSize);
                Assert.True(flpAccesos.WrapContents);
                Assert.True(lblTituloApp.AutoEllipsis);
                Assert.True(EncontrarControl<Label>(frm, "lblKpiOcupacion").AutoEllipsis);
                Assert.True(EncontrarControl<Label>(frm, "lblKpiLlegadas").AutoEllipsis);
                Assert.True(EncontrarControl<Label>(frm, "lblKpiSalidas").AutoEllipsis);
                Assert.True(EncontrarControl<Label>(frm, "lblKpiIngresos").AutoEllipsis);

                var tamanos = new[]
                {
                    new Size(960, 620),
                    new Size(1366, 768),
                    new Size(1920, 1080)
                };

                int altoInferior620 = 0;
                int altoInferior1080 = 0;
                int altoVentana1080Real = 0;

                foreach (var tamano in tamanos)
                {
                    var ex = Record.Exception(() =>
                    {
                        frm.Size = tamano;
                        frm.PerformLayout();
                    });

                    Assert.Null(ex);
                    Assert.True(btnCerrarSesion.Right <= pnlSuperior.ClientSize.Width,
                        $"btnCerrarSesion.Right={btnCerrarSesion.Right} excedió pnlSuperior.ClientSize.Width={pnlSuperior.ClientSize.Width} en {tamano}");
                    Assert.True(ObtenerDerechaEnContenedor(btnCerrarSesion, pnlSuperior) <= pnlSuperior.ClientSize.Width,
                        $"btnCerrarSesion excedió pnlSuperior en coordenadas reales en {tamano}");
                    Assert.True(tlpInferior.Height >= 300,
                        $"tlpInferior.Height={tlpInferior.Height} debe ser >= 300 en {tamano}");

                    if (tamano == new Size(960, 620))
                        altoInferior620 = tlpInferior.Height;
                    if (tamano == new Size(1920, 1080))
                    {
                        altoInferior1080 = tlpInferior.Height;
                        altoVentana1080Real = frm.Height;
                    }
                }

                if (altoVentana1080Real >= 860)
                {
                    Assert.True(altoInferior1080 > altoInferior620,
                        $"tlpInferior debe crecer en ventana amplia: 960x620={altoInferior620}, {frm.Size}={altoInferior1080}");
                }

                // Verificación independiente de la resolución física del monitor/CI simulando viewport 1080p
                pnlDashboard.Dock = DockStyle.None;
                pnlDashboard.Size = new Size(1650, 980);
                pnlDashboard.PerformLayout();
                Assert.True(tlpInferior.Height > altoInferior620 && tlpInferior.Height >= 450,
                    $"tlpInferior en viewport 1650x980 debe superar {altoInferior620} y >= 450 (actual={tlpInferior.Height})");
            });
        }

        [Fact]
        public void FrmPrincipal_BarraSuperiorNoSolapaConNombreLargoEnVentanaMinima()
        {
            EjecutarEnSta(() =>
            {
                var app = new HotelAppContext("http://localhost:5295");
                app.IniciarSesion(new LoginResponseModel
                {
                    UsuarioId = 1,
                    Username = "admin.extendido",
                    NombreCompleto = "María Guadalupe de los Ángeles Rodríguez Hernández",
                    Rol = "Administrador",
                    Token = "eyJhbGciOiJIUzI1NiJ9.payload.sig"
                });

                using var frm = new FrmPrincipal(app);
                frm.WindowState = FormWindowState.Normal;
                frm.CreateControl();
                _ = frm.Handle;
                frm.Size = new Size(960, 620);
                frm.PerformLayout();

                var pnlSuperior = EncontrarControl<Panel>(frm, "pnlSuperior");
                var lblTituloApp = EncontrarControl<Label>(frm, "lblTituloApp");
                var lblEstadoRealtime = EncontrarControl<Label>(frm, "lblEstadoRealtime");
                var lblUsuarioRol = EncontrarControl<Label>(frm, "lblUsuarioRol");
                var btnCerrarSesion = EncontrarControl<Button>(frm, "btnCerrarSesion");

                int tituloDer = ObtenerDerechaEnContenedor(lblTituloApp, pnlSuperior);
                int estadoIzq = ObtenerIzquierdaEnContenedor(lblEstadoRealtime, pnlSuperior);
                int estadoDer = ObtenerDerechaEnContenedor(lblEstadoRealtime, pnlSuperior);
                int usuarioIzq = ObtenerIzquierdaEnContenedor(lblUsuarioRol, pnlSuperior);
                int usuarioDer = ObtenerDerechaEnContenedor(lblUsuarioRol, pnlSuperior);
                int salirIzq = ObtenerIzquierdaEnContenedor(btnCerrarSesion, pnlSuperior);
                int salirDer = ObtenerDerechaEnContenedor(btnCerrarSesion, pnlSuperior);

                Assert.True(tituloDer <= estadoIzq, $"Título ({tituloDer}) solapa badge de conexión ({estadoIzq}).");
                Assert.True(estadoDer <= usuarioIzq, $"Badge conexión ({estadoDer}) solapa chip usuario ({usuarioIzq}).");
                Assert.True(usuarioDer <= salirIzq, $"Chip usuario ({usuarioDer}) solapa botón Salir ({salirIzq}).");
                Assert.True(salirDer <= pnlSuperior.ClientSize.Width, $"Botón Salir ({salirDer}) excede barra ({pnlSuperior.ClientSize.Width}).");
            });
        }

        [Fact]
        public void FrmPrincipal_RolClienteMuestraSuiteDestacadaYOcultaCheckIn()
        {
            EjecutarEnSta(() =>
            {
                var app = new HotelAppContext("http://localhost:5295");
                app.IniciarSesion(new LoginResponseModel
                {
                    UsuarioId = 14,
                    Username = "ana.solis",
                    NombreCompleto = "Ana Solís",
                    Rol = "Cliente",
                    ClienteId = 7,
                    Token = "eyJhbGciOiJIUzI1NiJ9.payload.sig"
                });

                using var frm = new FrmPrincipal(app);
                frm.WindowState = FormWindowState.Normal;
                frm.CreateControl();
                _ = frm.Handle;

                var btnAccesoCheckIn = EncontrarControl<Button>(frm, "btnAccesoCheckIn");
                var suiteField = typeof(FrmPrincipal).GetField("_pnlSuiteDestacada", BindingFlags.Instance | BindingFlags.NonPublic);
                var donutField = typeof(FrmPrincipal).GetField("_pnlGraficoDonut", BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.NotNull(suiteField);
                Assert.NotNull(donutField);

                var pnlSuite = Assert.IsType<Panel>(suiteField!.GetValue(frm));
                var pnlDonut = Assert.IsType<Panel>(donutField!.GetValue(frm));

                Assert.False(TieneEstadoVisiblePropio(btnAccesoCheckIn));
                Assert.True(TieneEstadoVisiblePropio(pnlSuite));
                Assert.False(TieneEstadoVisiblePropio(pnlDonut));

                foreach (var tamano in new[] { new Size(960, 620), new Size(1920, 1080) })
                {
                    var ex = Record.Exception(() =>
                    {
                        frm.Size = tamano;
                        frm.PerformLayout();
                        using var bmp = new Bitmap(Math.Max(1, pnlSuite.Width), Math.Max(1, pnlSuite.Height));
                        pnlSuite.DrawToBitmap(bmp, new Rectangle(Point.Empty, pnlSuite.Size));
                    });
                    Assert.Null(ex);
                }
            });
        }

        [Fact]
        public void FrmPrincipal_AccesosRapidosEnvuelvenYDesenvuelvenSinSolaparTlpInferior()
        {
            EjecutarEnSta(() =>
            {
                var app = new HotelAppContext("http://localhost:5295");
                using var frm = new FrmPrincipal(app);
                frm.WindowState = FormWindowState.Normal;
                frm.CreateControl();
                _ = frm.Handle;

                var flpAccesos = EncontrarControl<FlowLayoutPanel>(frm, "flpAccesos");
                var tlpInferior = EncontrarControl<TableLayoutPanel>(frm, "tlpInferior");

                frm.Size = new Size(960, 620);
                frm.PerformLayout();
                int altoEstrecho = flpAccesos.Height;
                Assert.True(flpAccesos.Bottom <= tlpInferior.Top,
                    $"flpAccesos.Bottom ({flpAccesos.Bottom}) solapa tlpInferior.Top ({tlpInferior.Top}) en 960x620");

                frm.Size = new Size(1366, 768);
                frm.PerformLayout();
                int altoAmplio = flpAccesos.Height;
                Assert.True(altoAmplio < altoEstrecho,
                    $"flpAccesos debe contraerse al pasar de 2 filas ({altoEstrecho}) a 1 fila ({altoAmplio})");
                Assert.True(flpAccesos.Bottom <= tlpInferior.Top,
                    $"flpAccesos.Bottom ({flpAccesos.Bottom}) solapa tlpInferior.Top ({tlpInferior.Top}) en 1366x768");

                frm.Size = new Size(960, 620);
                frm.PerformLayout();
                Assert.Equal(altoEstrecho, flpAccesos.Height);
                Assert.True(flpAccesos.Bottom <= tlpInferior.Top,
                    $"flpAccesos.Bottom ({flpAccesos.Bottom}) solapa tlpInferior.Top ({tlpInferior.Top}) al volver a 960x620");
            });
        }

        [Fact]
        public void FrmPrincipal_AbrirFormularioCierraYDisponeFormularioAnterior()
        {
            EjecutarEnSta(() =>
            {
                var app = new HotelAppContext("http://localhost:5295");
                using var frm = new FrmPrincipal(app);
                frm.WindowState = FormWindowState.Normal;
                frm.CreateControl();
                _ = frm.Handle;

                var pnlContenedor = EncontrarControl<Panel>(frm, "pnlContenedor");
                var btnClientes = EncontrarControl<Button>(frm, "btnClientes");
                var btnHabitaciones = EncontrarControl<Button>(frm, "btnHabitaciones");
                var abrirFormulario = typeof(FrmPrincipal).GetMethod(
                    "AbrirFormulario",
                    BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.NotNull(abrirFormulario);

                var hijo1 = new Form { Name = "FrmHijoUno" };
                var hijo2 = new Form { Name = "FrmHijoDos" };

                abrirFormulario!.Invoke(frm, new object[] { hijo1, btnClientes });
                Assert.False(hijo1.IsDisposed);
                Assert.Equal(DockStyle.Fill, hijo1.Dock);
                Assert.Same(pnlContenedor, hijo1.Parent);

                abrirFormulario.Invoke(frm, new object[] { hijo2, btnHabitaciones });
                Assert.True(hijo1.IsDisposed);
                Assert.False(pnlContenedor.Controls.Contains(hijo1));
                Assert.False(hijo2.IsDisposed);
                Assert.Equal(DockStyle.Fill, hijo2.Dock);
                Assert.Same(pnlContenedor, hijo2.Parent);

                var onFormClosed = typeof(Form).GetMethod(
                    "OnFormClosed",
                    BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.NotNull(onFormClosed);
                onFormClosed!.Invoke(frm, new object[] { new FormClosedEventArgs(CloseReason.UserClosing) });
                Assert.True(hijo2.IsDisposed);
            });
        }

        [Fact]
        public void FrmPrincipal_DesuscribeTodosLosEventosRealtimeEnFormClosed()
        {
            EjecutarEnSta(() =>
            {
                var app = new HotelAppContext("http://localhost:5295");
                using var frm = new FrmPrincipal(app);

                string[] eventos =
                {
                    nameof(HotelRealtimeService.EstadoConexionCambiado),
                    nameof(HotelRealtimeService.DashboardActualizado),
                    nameof(HotelRealtimeService.ReservacionesActualizadas),
                    nameof(HotelRealtimeService.HabitacionesActualizadas),
                    nameof(HotelRealtimeService.RestauranteActualizado)
                };

                foreach (string evento in eventos)
                {
                    Assert.Equal(1, ContarSuscriptoresEvento(app.Realtime, evento));
                }

                var onFormClosed = typeof(Form).GetMethod(
                    "OnFormClosed",
                    BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.NotNull(onFormClosed);
                onFormClosed!.Invoke(frm, new object[] { new FormClosedEventArgs(CloseReason.UserClosing) });

                foreach (string evento in eventos)
                {
                    Assert.Equal(0, ContarSuscriptoresEvento(app.Realtime, evento));
                }
            });
        }

        [Fact]
        public void FrmPrincipal_DonutRenderizaConBloqueadasEInactivasEnTamanoEstrechoYAmplio()
        {
            EjecutarEnSta(() =>
            {
                var app = new HotelAppContext("http://localhost:5295");
                using var frm = new FrmPrincipal(app);
                frm.WindowState = FormWindowState.Normal;
                frm.CreateControl();
                _ = frm.Handle;

                var kpiField = typeof(FrmPrincipal).GetField("_ultimoKpi", BindingFlags.Instance | BindingFlags.NonPublic);
                var donutField = typeof(FrmPrincipal).GetField("_pnlGraficoDonut", BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.NotNull(kpiField);
                Assert.NotNull(donutField);

                kpiField!.SetValue(frm, new DashboardKpiModel
                {
                    TotalHabitacionesActivas = 18,
                    HabitacionesOcupadas = 6,
                    HabitacionesDisponibles = 5,
                    HabitacionesReservadas = 3,
                    HabitacionesEnLimpieza = 1,
                    HabitacionesEnMantenimiento = 1,
                    HabitacionesBloqueadas = 2,
                    HabitacionesInactivas = 3,
                    PorcentajeOcupacion = 33.3m
                });

                var donutPanel = Assert.IsType<Panel>(donutField!.GetValue(frm));

                foreach (var tamano in new[] { new Size(960, 620), new Size(1920, 1080) })
                {
                    var ex = Record.Exception(() =>
                    {
                        frm.Size = tamano;
                        frm.PerformLayout();
                        using var bmp = new Bitmap(Math.Max(1, donutPanel.Width), Math.Max(1, donutPanel.Height));
                        donutPanel.DrawToBitmap(bmp, new Rectangle(Point.Empty, donutPanel.Size));
                    });

                    Assert.Null(ex);
                }
            });
        }

        [Fact]
        public void Task3_ModulosCatalogo_RedimensionanSinExcepcionYCumprenContratosUi()
        {
            EjecutarEnSta(() =>
            {
                var tamanos = new[]
                {
                    new Size(760, 520),
                    new Size(1100, 700),
                    new Size(1600, 960)
                };

                // 1. FrmHabitaciones
                var appHab = new HotelAppContext("http://localhost:5295");
                using (var frmHab = new FrmHabitaciones(appHab))
                {
                    Assert.Equal(1, ContarSuscriptoresEvento(appHab.Realtime, nameof(HotelRealtimeService.HabitacionesActualizadas)));

                    frmHab.CreateControl();
                    _ = frmHab.Handle;

                    foreach (var tamano in tamanos)
                    {
                        var ex = Record.Exception(() =>
                        {
                            frmHab.Size = tamano;
                            frmHab.PerformLayout();
                        });
                        Assert.Null(ex);
                    }

                    var cboFiltroTipo = EncontrarControl<ComboBox>(frmHab, "cboFiltroTipo");
                    var cboFiltroEstado = EncontrarControl<ComboBox>(frmHab, "cboFiltroEstado");
                    var numFiltroCapacidad = EncontrarControl<NumericUpDown>(frmHab, "numFiltroCapacidad");
                    var numTarifaMin = EncontrarControl<NumericUpDown>(frmHab, "numTarifaMin");
                    var numTarifaMax = EncontrarControl<NumericUpDown>(frmHab, "numTarifaMax");
                    var chkSoloActivas = EncontrarControl<CheckBox>(frmHab, "chkSoloActivas");
                    var cboOrdenarPor = EncontrarControl<ComboBox>(frmHab, "cboOrdenarPor");
                    var chkFiltrarFechas = EncontrarControl<CheckBox>(frmHab, "chkFiltrarFechas");
                    var dtpDispInicio = EncontrarControl<DateTimePicker>(frmHab, "dtpDispInicio");
                    var dtpDispFin = EncontrarControl<DateTimePicker>(frmHab, "dtpDispFin");

                    Control[] filtros =
                    {
                        cboFiltroTipo,
                        cboFiltroEstado,
                        numFiltroCapacidad,
                        numTarifaMin,
                        numTarifaMax,
                        chkSoloActivas,
                        cboOrdenarPor,
                        chkFiltrarFechas,
                        dtpDispInicio,
                        dtpDispFin
                    };

                    foreach (var ctrl in filtros)
                    {
                        var flp = EncontrarAncestro<FlowLayoutPanel>(ctrl);
                        Assert.NotNull(flp);
                        Assert.True(flp!.WrapContents, $"FlowLayoutPanel contenedor de {ctrl.Name} debe tener WrapContents = true");
                    }

                    Assert.False(chkFiltrarFechas.Checked);
                    Assert.False(dtpDispInicio.Enabled);
                    Assert.False(dtpDispFin.Enabled);

                    chkFiltrarFechas.Checked = true;
                    Assert.True(dtpDispInicio.Enabled);
                    Assert.True(dtpDispFin.Enabled);

                    chkFiltrarFechas.Checked = false;
                    Assert.False(dtpDispInicio.Enabled);
                    Assert.False(dtpDispFin.Enabled);

                    var flpLeyenda = EncontrarControl<FlowLayoutPanel>(frmHab, "flpLeyenda");
                    Assert.Contains(
                        flpLeyenda.Controls.OfType<Label>(),
                        lbl => lbl.Text.Contains("Bloqueada", StringComparison.OrdinalIgnoreCase));

                    var pnlFormHab = EncontrarControl<Panel>(frmHab, "pnlFormulario");
                    Assert.True(pnlFormHab.AutoScroll);

                    var onFormClosed = typeof(Form).GetMethod("OnFormClosed", BindingFlags.Instance | BindingFlags.NonPublic);
                    Assert.NotNull(onFormClosed);
                    onFormClosed!.Invoke(frmHab, new object[] { new FormClosedEventArgs(CloseReason.UserClosing) });
                    Assert.Equal(0, ContarSuscriptoresEvento(appHab.Realtime, nameof(HotelRealtimeService.HabitacionesActualizadas)));
                }

                // 2. FrmTipoHabitacion
                var appTipos = new HotelAppContext("http://localhost:5295");
                using (var frmTipos = new FrmTipoHabitacion(appTipos))
                {
                    frmTipos.CreateControl();
                    _ = frmTipos.Handle;

                    foreach (var tamano in tamanos)
                    {
                        var ex = Record.Exception(() =>
                        {
                            frmTipos.Size = tamano;
                            frmTipos.PerformLayout();
                        });
                        Assert.Null(ex);
                    }

                    var pnlFormTipos = EncontrarControl<Panel>(frmTipos, "pnlFormulario");
                    Assert.True(pnlFormTipos.AutoScroll);
                }

                // 3. FrmClientes
                var appCli = new HotelAppContext("http://localhost:5295");
                using (var frmCli = new FrmClientes(appCli))
                {
                    frmCli.CreateControl();
                    _ = frmCli.Handle;

                    foreach (var tamano in tamanos)
                    {
                        var ex = Record.Exception(() =>
                        {
                            frmCli.Size = tamano;
                            frmCli.PerformLayout();
                        });
                        Assert.Null(ex);
                    }

                    var dgvClientes = EncontrarControl<DataGridView>(frmCli, "dgvClientes");
                    Assert.Contains(
                        dgvClientes.Columns.Cast<DataGridViewColumn>(),
                        c => string.Equals(c.DataPropertyName, "Email", StringComparison.OrdinalIgnoreCase));

                    var pnlFormCli = EncontrarControl<Panel>(frmCli, "pnlFormulario");
                    Assert.True(pnlFormCli.AutoScroll);
                }

                // 4. FrmUsuarios
                var appUsr = new HotelAppContext("http://localhost:5295");
                using (var frmUsr = new FrmUsuarios(appUsr))
                {
                    frmUsr.CreateControl();
                    _ = frmUsr.Handle;

                    foreach (var tamano in tamanos)
                    {
                        var ex = Record.Exception(() =>
                        {
                            frmUsr.Size = tamano;
                            frmUsr.PerformLayout();
                        });
                        Assert.Null(ex);
                    }

                    var pnlFormUsr = EncontrarControl<Panel>(frmUsr, "pnlFormulario");
                    Assert.True(pnlFormUsr.AutoScroll);

                    var cboRol = EncontrarControl<ComboBox>(frmUsr, "cboRol");
                    var cboCliente = EncontrarControl<ComboBox>(frmUsr, "cboCliente");
                    var dgvUsuarios = EncontrarControl<DataGridView>(frmUsr, "dgvUsuarios");

                    cboRol.SelectedItem = "Recepcionista";
                    Assert.False(TieneEstadoVisiblePropio(cboCliente));

                    cboRol.SelectedItem = "Administrador";
                    Assert.False(TieneEstadoVisiblePropio(cboCliente));

                    cboRol.SelectedItem = "Cliente";
                    Assert.True(TieneEstadoVisiblePropio(cboCliente));
                    var btnCrear = EncontrarControl<Button>(frmUsr, "btnCrear");
                    Assert.True(cboCliente.Bottom < btnCrear.Top,
                        $"cboCliente ({cboCliente.Bottom}) no debe solapar btnCrear ({btnCrear.Top})");

                    cboRol.SelectedItem = "Recepcionista";
                    Assert.False(TieneEstadoVisiblePropio(cboCliente));

                    Assert.Contains(
                        dgvUsuarios.Columns.Cast<DataGridViewColumn>(),
                        c => string.Equals(c.DataPropertyName, "ClienteId", StringComparison.OrdinalIgnoreCase));
                }
            });
        }

        [Fact]
        public void Task3_FrmHabitaciones_DisponeTarjetasPreviasYExponeOpcionesOrden()
        {
            EjecutarEnSta(() =>
            {
                var app = new HotelAppContext("http://localhost:5295");
                using var frm = new FrmHabitaciones(app);
                frm.CreateControl();
                _ = frm.Handle;

                var cboOrdenarPor = EncontrarControl<ComboBox>(frm, "cboOrdenarPor");
                var opciones = cboOrdenarPor.Items.Cast<object>().ToList();
                var textosOrden = opciones.Select(o => o.ToString()).ToList();
                var clavesOrden = opciones
                    .Select(o => o.GetType().GetProperty("Clave")?.GetValue(o)?.ToString())
                    .ToList();

                Assert.Equal(
                    new[] { "Piso y número", "Tarifa ↑", "Tarifa ↓", "Capacidad ↑", "Capacidad ↓" },
                    textosOrden);
                Assert.Equal(
                    new[] { "numero", "tarifa_asc", "tarifa_desc", "capacidad_asc", "capacidad_desc" },
                    clavesOrden);

                var ordenar = typeof(FrmHabitaciones).GetMethod(
                    "OrdenarHabitaciones",
                    BindingFlags.Static | BindingFlags.NonPublic);
                Assert.NotNull(ordenar);

                var muestraOrden = new List<HabitacionModel>
                {
                    new() { Id = 1, Numero = "202", Piso = 2, CapacidadAdultos = 2, CapacidadNinos = 0, PrecioBasePorNoche = 120m },
                    new() { Id = 2, Numero = "101", Piso = 1, CapacidadAdultos = 4, CapacidadNinos = 2, PrecioBasePorNoche = 300m },
                    new() { Id = 3, Numero = "102", Piso = 1, CapacidadAdultos = 2, CapacidadNinos = 1, PrecioBasePorNoche = 180m }
                };

                var porNumero = Assert.IsType<List<HabitacionModel>>(ordenar!.Invoke(null, new object[] { muestraOrden, "numero" }));
                Assert.Equal(new[] { "101", "102", "202" }, porNumero.Select(h => h.Numero));

                var porTarifaAsc = Assert.IsType<List<HabitacionModel>>(ordenar.Invoke(null, new object[] { muestraOrden, "tarifa_asc" }));
                Assert.Equal(new[] { "202", "102", "101" }, porTarifaAsc.Select(h => h.Numero));

                var porTarifaDesc = Assert.IsType<List<HabitacionModel>>(ordenar.Invoke(null, new object[] { muestraOrden, "tarifa_desc" }));
                Assert.Equal(new[] { "101", "102", "202" }, porTarifaDesc.Select(h => h.Numero));

                var porCapAsc = Assert.IsType<List<HabitacionModel>>(ordenar.Invoke(null, new object[] { muestraOrden, "capacidad_asc" }));
                Assert.Equal(new[] { "202", "102", "101" }, porCapAsc.Select(h => h.Numero));

                var porCapDesc = Assert.IsType<List<HabitacionModel>>(ordenar.Invoke(null, new object[] { muestraOrden, "capacidad_desc" }));
                Assert.Equal(new[] { "101", "102", "202" }, porCapDesc.Select(h => h.Numero));

                var flpMapa = EncontrarControl<FlowLayoutPanel>(frm, "flpMapa");
                var renderizar = typeof(FrmHabitaciones).GetMethod(
                    "RenderizarHabitaciones",
                    BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.NotNull(renderizar);

                var primeraCarga = new List<HabitacionModel>
                {
                    new() { Id = 1, Numero = "101", Piso = 1, TipoHabitacionNombre = "Suite", PrecioBasePorNoche = 180m, EstadoOperativo = "Disponible", Activa = true },
                    new() { Id = 2, Numero = "202", Piso = 2, TipoHabitacionNombre = "Doble", PrecioBasePorNoche = 120m, EstadoOperativo = "Bloqueada", Activa = true }
                };

                renderizar!.Invoke(frm, new object[] { primeraCarga });
                var tarjetasIniciales = flpMapa.Controls.Cast<Control>().ToList();
                Assert.Equal(2, tarjetasIniciales.Count);

                var segundaCarga = new List<HabitacionModel>
                {
                    new() { Id = 3, Numero = "303", Piso = 3, TipoHabitacionNombre = "Presidencial", PrecioBasePorNoche = 350m, EstadoOperativo = "Ocupada", Activa = true }
                };

                renderizar.Invoke(frm, new object[] { segundaCarga });
                Assert.Single(flpMapa.Controls);
                Assert.All(tarjetasIniciales, c => Assert.True(c.IsDisposed));
            });
        }

        [Fact]
        public void Task3_ModulosCatalogo_ClampTipoHabitacionYLimpiarHistorialCliente()
        {
            EjecutarEnSta(() =>
            {
                // Clamp en FrmTipoHabitacion al seleccionar valores fuera de rango
                var appTipos = new HotelAppContext("http://localhost:5295");
                using (var frmTipos = new FrmTipoHabitacion(appTipos))
                {
                    frmTipos.CreateControl();
                    _ = frmTipos.Handle;

                    var dgvTipos = EncontrarControl<DataGridView>(frmTipos, "dgvTipos");
                    var numAdultos = EncontrarControl<NumericUpDown>(frmTipos, "numAdultos");
                    var numNinos = EncontrarControl<NumericUpDown>(frmTipos, "numNinos");
                    var numPrecio = EncontrarControl<NumericUpDown>(frmTipos, "numPrecio");

                    dgvTipos.DataSource = new List<TipoHabitacionModel>
                    {
                        new()
                        {
                            Id = 99,
                            Nombre = "Villa Imperial",
                            Descripcion = "Capacidad extrema de prueba",
                            CapacidadAdultos = 25,
                            CapacidadNinos = -2,
                            PrecioBasePorNoche = 250000m
                        }
                    };

                    var cellClick = typeof(FrmTipoHabitacion).GetMethod(
                        "dgvTipos_CellClick",
                        BindingFlags.Instance | BindingFlags.NonPublic);
                    Assert.NotNull(cellClick);

                    var ex = Record.Exception(() =>
                        cellClick!.Invoke(frmTipos, new object?[] { dgvTipos, new DataGridViewCellEventArgs(0, 0) }));
                    Assert.Null(ex);

                    Assert.Equal(numAdultos.Maximum, numAdultos.Value);
                    Assert.Equal(numNinos.Minimum, numNinos.Value);
                    Assert.Equal(numPrecio.Maximum, numPrecio.Value);
                }

                // Limpiar() en FrmClientes limpia historial y restablece resumen
                var appCli = new HotelAppContext("http://localhost:5295");
                using (var frmCli = new FrmClientes(appCli))
                {
                    frmCli.CreateControl();
                    _ = frmCli.Handle;

                    var dgvHistorial = EncontrarControl<DataGridView>(frmCli, "dgvHistorial");
                    var lblResumenHist = EncontrarControl<Label>(frmCli, "lblResumenHist");
                    string textoInicial = lblResumenHist.Text;

                    dgvHistorial.DataSource = new List<ReservacionModel>
                    {
                        new() { Id = 1, Codigo = "RES-0001", HabitacionNumero = "101", Estado = "Completada", CostoTotal = 450m }
                    };
                    lblResumenHist.Text = "Estadías completadas: 1 | Total facturado: $450.00";

                    var limpiar = typeof(FrmClientes).GetMethod(
                        "Limpiar",
                        BindingFlags.Instance | BindingFlags.NonPublic);
                    Assert.NotNull(limpiar);
                    limpiar!.Invoke(frmCli, null);

                    Assert.Null(dgvHistorial.DataSource);
                    Assert.Equal(textoInicial, lblResumenHist.Text);
                }
            });
        }

        private static T? EncontrarAncestro<T>(Control control) where T : Control
        {
            Control? actual = control.Parent;
            while (actual != null)
            {
                if (actual is T coincidencia)
                    return coincidencia;
                actual = actual.Parent;
            }
            return null;
        }

        private static bool TieneEstadoVisiblePropio(Control control)
        {
            var getState = typeof(Control).GetMethod("GetState", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.NotNull(getState);
            return (bool)getState!.Invoke(control, new object[] { 0x00000002 })!;
        }

        private static int ContarSuscriptoresEvento(object instancia, string nombreEvento)
        {
            var campo = instancia.GetType().GetField(nombreEvento, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.NotNull(campo);
            var delegado = campo!.GetValue(instancia) as Delegate;
            return delegado?.GetInvocationList().Length ?? 0;
        }

        private static T EncontrarControl<T>(Control raiz, string nombre) where T : Control
        {
            var encontrados = raiz.Controls.Find(nombre, searchAllChildren: true);
            var control = Assert.Single(encontrados.OfType<T>());
            return control;
        }

        private static int ObtenerIzquierdaEnContenedor(Control control, Control contenedor)
        {
            int x = control.Left;
            Control? actual = control.Parent;
            while (actual != null && !ReferenceEquals(actual, contenedor))
            {
                x += actual.Left;
                actual = actual.Parent;
            }
            return x;
        }

        private static int ObtenerDerechaEnContenedor(Control control, Control contenedor) =>
            ObtenerIzquierdaEnContenedor(control, contenedor) + control.Width;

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
