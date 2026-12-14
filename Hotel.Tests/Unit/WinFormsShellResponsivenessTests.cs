using System.Drawing;
using System.Net;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;
using Hotel.WindowsForms.Controllers;
using Hotel.WindowsForms.Helpers;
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
                var lblDescripcionMarca = EncontrarControl<Label>(frm, "lblDescripcionMarca");

                Assert.True(tabLogin.AutoScroll);
                Assert.True(tabRegistro.AutoScroll);
                Assert.Same(tabLogin, pnlLoginContenedor.Parent);
                Assert.Same(tabRegistro, pnlRegistroContenedor.Parent);
                Assert.Empty(frm.Controls.Find("btnDemoAdmin", true));
                Assert.Empty(frm.Controls.Find("btnDemoRecep", true));
                Assert.Empty(frm.Controls.Find("btnDemoCliente", true));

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
                    Assert.True(lblNombreHotel.Bottom < lblDescripcionMarca.Top,
                        $"lblNombreHotel ({lblNombreHotel.Bottom}) colisionó con lblDescripcionMarca ({lblDescripcionMarca.Top}) en {tamano}");
                    Assert.True(lblDescripcionMarca.Bottom <= pnlMarca.ClientSize.Height,
                        $"lblDescripcionMarca ({lblDescripcionMarca.Bottom}) excedió pnlMarca ({pnlMarca.ClientSize.Height}) en {tamano}");
                    Assert.True(lblDescripcionMarca.Right <= pnlMarca.ClientSize.Width,
                        $"lblDescripcionMarca ({lblDescripcionMarca.Right}) excedió ancho de pnlMarca ({pnlMarca.ClientSize.Width}) en {tamano}");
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
                var btnVerTodas = EncontrarControl<Button>(frm, "btnVerTodas");
                var suiteField = typeof(FrmPrincipal).GetField("_pnlSuiteDestacada", BindingFlags.Instance | BindingFlags.NonPublic);
                var donutField = typeof(FrmPrincipal).GetField("_pnlGraficoDonut", BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.NotNull(suiteField);
                Assert.NotNull(donutField);

                var pnlSuite = Assert.IsType<Panel>(suiteField!.GetValue(frm));
                var pnlDonut = Assert.IsType<Panel>(donutField!.GetValue(frm));

                Assert.Equal("Mis reservaciones", btnVerTodas.Text);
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

                    var splitHab = EncontrarControl<SplitContainer>(frmHab, "splitPrincipal");
                    foreach (var tamano in tamanos)
                    {
                        var ex = Record.Exception(() =>
                        {
                            frmHab.Size = tamano;
                            frmHab.PerformLayout();
                        });
                        Assert.Null(ex);
                        Assert.True(splitHab.Panel1.Width > 0 && splitHab.Panel2.Width > 0,
                            $"FrmHabitaciones splitPrincipal debe mantener ambos paneles > 0 en {tamano}");
                    }

                    var cboFiltroTipo = EncontrarControl<ComboBox>(frmHab, "cboFiltroTipo");
                    var cboFiltroEstado = EncontrarControl<ComboBox>(frmHab, "cboFiltroEstado");
                    var numFiltroCapacidad = EncontrarControl<NumericUpDown>(frmHab, "numFiltroCapacidad");
                    var numTarifaMin = EncontrarControl<NumericUpDown>(frmHab, "numTarifaMin");
                    var numTarifaMax = EncontrarControl<NumericUpDown>(frmHab, "numTarifaMax");
                    var numPiso = EncontrarControl<NumericUpDown>(frmHab, "numPiso");
                    var chkSoloActivas = EncontrarControl<CheckBox>(frmHab, "chkSoloActivas");
                    var cboOrdenarPor = EncontrarControl<ComboBox>(frmHab, "cboOrdenarPor");
                    var chkFiltrarFechas = EncontrarControl<CheckBox>(frmHab, "chkFiltrarFechas");
                    var dtpDispInicio = EncontrarControl<DateTimePicker>(frmHab, "dtpDispInicio");
                    var dtpDispFin = EncontrarControl<DateTimePicker>(frmHab, "dtpDispFin");

                    Assert.Equal(100m, numPiso.Maximum);
                    Assert.Equal(40m, numFiltroCapacidad.Maximum);
                    Assert.Equal(10000000m, numTarifaMin.Maximum);
                    Assert.Equal(10000000m, numTarifaMax.Maximum);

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
                    Assert.True(chkSoloActivas.Enabled);

                    chkFiltrarFechas.Checked = true;
                    Assert.True(dtpDispInicio.Enabled);
                    Assert.True(dtpDispFin.Enabled);
                    Assert.False(chkSoloActivas.Enabled);
                    Assert.True(chkSoloActivas.Checked);

                    chkFiltrarFechas.Checked = false;
                    Assert.False(dtpDispInicio.Enabled);
                    Assert.False(dtpDispFin.Enabled);
                    Assert.True(chkSoloActivas.Enabled);

                    var flpLeyenda = EncontrarControl<FlowLayoutPanel>(frmHab, "flpLeyenda");
                    Assert.Contains(
                        flpLeyenda.Controls.OfType<Label>(),
                        lbl => lbl.Text.Contains("Bloqueada", StringComparison.OrdinalIgnoreCase));

                    var pnlCardHab = EncontrarControl<Panel>(frmHab, "pnlCardFormulario");
                    var pnlFormHab = EncontrarControl<Panel>(frmHab, "pnlFormulario");
                    Assert.False(pnlCardHab.AutoScroll);
                    Assert.Same(pnlCardHab, pnlFormHab.Parent);
                    Assert.Equal(BorderStyle.None, pnlFormHab.BorderStyle);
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

                    var splitTipos = EncontrarControl<SplitContainer>(frmTipos, "splitPrincipal");
                    foreach (var tamano in tamanos)
                    {
                        var ex = Record.Exception(() =>
                        {
                            frmTipos.Size = tamano;
                            frmTipos.PerformLayout();
                        });
                        Assert.Null(ex);
                        Assert.True(splitTipos.Panel1.Width > 0 && splitTipos.Panel2.Width > 0,
                            $"FrmTipoHabitacion splitPrincipal debe mantener ambos paneles > 0 en {tamano}");
                    }

                    Assert.Equal(10000000m, EncontrarControl<NumericUpDown>(frmTipos, "numPrecio").Maximum);
                    Assert.Equal(20m, EncontrarControl<NumericUpDown>(frmTipos, "numAdultos").Maximum);
                    Assert.Equal(20m, EncontrarControl<NumericUpDown>(frmTipos, "numNinos").Maximum);

                    var pnlCardTipos = EncontrarControl<Panel>(frmTipos, "pnlCardFormulario");
                    var pnlFormTipos = EncontrarControl<Panel>(frmTipos, "pnlFormulario");
                    Assert.False(pnlCardTipos.AutoScroll);
                    Assert.Same(pnlCardTipos, pnlFormTipos.Parent);
                    Assert.Equal(BorderStyle.None, pnlFormTipos.BorderStyle);
                    Assert.True(pnlFormTipos.AutoScroll);
                }

                // 3. FrmClientes
                var appCli = new HotelAppContext("http://localhost:5295");
                using (var frmCli = new FrmClientes(appCli))
                {
                    frmCli.CreateControl();
                    _ = frmCli.Handle;

                    var splitCli = EncontrarControl<SplitContainer>(frmCli, "splitPrincipal");
                    foreach (var tamano in tamanos)
                    {
                        var ex = Record.Exception(() =>
                        {
                            frmCli.Size = tamano;
                            frmCli.PerformLayout();
                        });
                        Assert.Null(ex);
                        Assert.True(splitCli.Panel1.Width > 0 && splitCli.Panel2.Width > 0,
                            $"FrmClientes splitPrincipal debe mantener ambos paneles > 0 en {tamano}");
                    }

                    var dgvClientes = EncontrarControl<DataGridView>(frmCli, "dgvClientes");
                    Assert.Contains(
                        dgvClientes.Columns.Cast<DataGridViewColumn>(),
                        c => string.Equals(c.DataPropertyName, "Email", StringComparison.OrdinalIgnoreCase));

                    Assert.True(EncontrarControl<Label>(frmCli, "lblResumenHist").AutoEllipsis);

                    var pnlCardCli = EncontrarControl<Panel>(frmCli, "pnlCardFormulario");
                    var pnlFormCli = EncontrarControl<Panel>(frmCli, "pnlFormulario");
                    Assert.False(pnlCardCli.AutoScroll);
                    Assert.Same(pnlCardCli, pnlFormCli.Parent);
                    Assert.Equal(BorderStyle.None, pnlFormCli.BorderStyle);
                    Assert.True(pnlFormCli.AutoScroll);
                }

                // 4. FrmUsuarios
                var appUsr = new HotelAppContext("http://localhost:5295");
                using (var frmUsr = new FrmUsuarios(appUsr))
                {
                    frmUsr.CreateControl();
                    _ = frmUsr.Handle;

                    var splitUsr = EncontrarControl<SplitContainer>(frmUsr, "splitPrincipal");
                    foreach (var tamano in tamanos)
                    {
                        var ex = Record.Exception(() =>
                        {
                            frmUsr.Size = tamano;
                            frmUsr.PerformLayout();
                        });
                        Assert.Null(ex);
                        Assert.True(splitUsr.Panel1.Width > 0 && splitUsr.Panel2.Width > 0,
                            $"FrmUsuarios splitPrincipal debe mantener ambos paneles > 0 en {tamano}");
                    }

                    var pnlCardUsr = EncontrarControl<Panel>(frmUsr, "pnlCardFormulario");
                    var pnlFormUsr = EncontrarControl<Panel>(frmUsr, "pnlFormulario");
                    Assert.False(pnlCardUsr.AutoScroll);
                    Assert.Same(pnlCardUsr, pnlFormUsr.Parent);
                    Assert.Equal(BorderStyle.None, pnlFormUsr.BorderStyle);
                    Assert.True(pnlFormUsr.AutoScroll);

                    var cboRol = EncontrarControl<ComboBox>(frmUsr, "cboRol");
                    var cboCliente = EncontrarControl<ComboBox>(frmUsr, "cboCliente");
                    var dgvUsuarios = EncontrarControl<DataGridView>(frmUsr, "dgvUsuarios");
                    var btnCrear = EncontrarControl<Button>(frmUsr, "btnCrear");
                    var btnActivar = EncontrarControl<Button>(frmUsr, "btnActivar");
                    var btnDesactivar = EncontrarControl<Button>(frmUsr, "btnDesactivar");
                    var btnEliminar = EncontrarControl<Button>(frmUsr, "btnEliminar");

                    cboRol.SelectedItem = "Recepcionista";
                    Assert.False(TieneEstadoVisiblePropio(cboCliente));
                    Assert.True(btnCrear.Top >= cboRol.Bottom);
                    Assert.True(btnActivar.Top >= btnCrear.Bottom);
                    Assert.True(btnDesactivar.Top >= btnCrear.Bottom);
                    Assert.True(btnEliminar.Top >= btnActivar.Bottom);

                    cboRol.SelectedItem = "Administrador";
                    Assert.False(TieneEstadoVisiblePropio(cboCliente));

                    cboRol.SelectedItem = "Cliente";
                    Assert.True(TieneEstadoVisiblePropio(cboCliente));
                    Assert.True(btnCrear.Top >= cboCliente.Bottom,
                        $"cboCliente ({cboCliente.Bottom}) no debe solapar btnCrear ({btnCrear.Top})");
                    Assert.True(btnActivar.Top >= btnCrear.Bottom,
                        $"btnCrear ({btnCrear.Bottom}) no debe solapar btnActivar ({btnActivar.Top})");
                    Assert.True(btnDesactivar.Top >= btnCrear.Bottom,
                        $"btnCrear ({btnCrear.Bottom}) no debe solapar btnDesactivar ({btnDesactivar.Top})");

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
                using (var frm = new FrmHabitaciones(app))
                {
                    Assert.Equal(1, ContarSuscriptoresEvento(app.Realtime, nameof(HotelRealtimeService.HabitacionesActualizadas)));

                    frm.CreateControl();
                    _ = frm.Handle;
                    frm.Size = new Size(1100, 700);
                    frm.PerformLayout();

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
                    var cargarForm = typeof(FrmHabitaciones).GetMethod(
                        "CargarEnFormulario",
                        BindingFlags.Instance | BindingFlags.NonPublic);
                    var limpiarForm = typeof(FrmHabitaciones).GetMethod(
                        "LimpiarFormulario",
                        BindingFlags.Instance | BindingFlags.NonPublic);
                    Assert.NotNull(renderizar);
                    Assert.NotNull(cargarForm);
                    Assert.NotNull(limpiarForm);

                    var primeraCarga = new List<HabitacionModel>
                    {
                        new() { Id = 1, Numero = "101", Piso = 1, TipoHabitacionNombre = "Suite", PrecioBasePorNoche = 180m, EstadoOperativo = "Disponible", Activa = true },
                        new() { Id = 2, Numero = "202", Piso = 2, TipoHabitacionNombre = "Doble", PrecioBasePorNoche = 120m, EstadoOperativo = "Bloqueada", Activa = true }
                    };

                    renderizar!.Invoke(frm, new object[] { primeraCarga });
                    var tarjetasIniciales = flpMapa.Controls.Cast<Control>().ToList();
                    Assert.Equal(2, tarjetasIniciales.Count);

                    // Renderizar tarjetas con DrawToBitmap para verificar pintura sin excepciones
                    var exDibujo = Record.Exception(() =>
                    {
                        using var bmp = new Bitmap(Math.Max(1, flpMapa.Width), Math.Max(1, flpMapa.Height));
                        flpMapa.DrawToBitmap(bmp, new Rectangle(Point.Empty, flpMapa.Size));
                    });
                    Assert.Null(exDibujo);

                    // Seleccionar desde formulario actualiza CardSelected y LimpiarFormulario lo limpia
                    cargarForm!.Invoke(frm, new object[] { primeraCarga[1] });
                    Assert.Equal("CardHairline", tarjetasIniciales[0].Tag);
                    Assert.Equal("CardSelected", tarjetasIniciales[1].Tag);

                    limpiarForm!.Invoke(frm, null);
                    Assert.Equal("CardHairline", tarjetasIniciales[0].Tag);
                    Assert.Equal("CardHairline", tarjetasIniciales[1].Tag);

                    var segundaCarga = new List<HabitacionModel>
                    {
                        new() { Id = 3, Numero = "303", Piso = 3, TipoHabitacionNombre = "Presidencial", PrecioBasePorNoche = 350m, EstadoOperativo = "Ocupada", Activa = true }
                    };

                    renderizar.Invoke(frm, new object[] { segundaCarga });
                    Assert.Single(flpMapa.Controls);
                    Assert.All(tarjetasIniciales, c => Assert.True(c.IsDisposed));
                }

                // Verificar desuscripción directa por Dispose() (cierre de formulario embebido sin OnFormClosed)
                Assert.Equal(0, ContarSuscriptoresEvento(app.Realtime, nameof(HotelRealtimeService.HabitacionesActualizadas)));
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
                            PrecioBasePorNoche = 25000000m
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

                // Limpiar() y clamp de FechaNacimiento en FrmClientes
                var appCli = new HotelAppContext("http://localhost:5295");
                using (var frmCli = new FrmClientes(appCli))
                {
                    frmCli.CreateControl();
                    _ = frmCli.Handle;

                    var dgvHistorial = EncontrarControl<DataGridView>(frmCli, "dgvHistorial");
                    var lblResumenHist = EncontrarControl<Label>(frmCli, "lblResumenHist");
                    var dtpFechaNac = EncontrarControl<DateTimePicker>(frmCli, "dtpFechaNacimiento");
                    string textoInicial = lblResumenHist.Text;

                    var cargarFormulario = typeof(FrmClientes).GetMethod(
                        "CargarFormulario",
                        BindingFlags.Instance | BindingFlags.NonPublic);
                    Assert.NotNull(cargarFormulario);

                    var exFechaMin = Record.Exception(() =>
                        cargarFormulario!.Invoke(frmCli, new object[]
                        {
                            new ClienteModel
                            {
                                Id = 10,
                                TipoDocumento = "Cédula",
                                NumeroDocumento = "1-1111-1111",
                                Nombres = "Elena",
                                Apellidos = "Vargas",
                                FechaNacimiento = new DateOnly(1700, 1, 1)
                            }
                        }));
                    Assert.Null(exFechaMin);
                    Assert.True(dtpFechaNac.Checked);
                    Assert.Equal(dtpFechaNac.MinDate, dtpFechaNac.Value);

                    cargarFormulario!.Invoke(frmCli, new object[]
                    {
                        new ClienteModel
                        {
                            Id = 11,
                            TipoDocumento = "Pasaporte",
                            NumeroDocumento = "P-998877",
                            Nombres = "Carlos",
                            Apellidos = "Mora",
                            FechaNacimiento = null
                        }
                    });
                    Assert.False(dtpFechaNac.Checked);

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

        [Fact]
        public void Task3_FrmUsuarios_FiltraClientesActivosYSincronizaSeleccionTrasRecarga()
        {
            EjecutarEnSta(() =>
            {
                var app = new HotelAppContext("http://localhost:5295");
                using var frm = new FrmUsuarios(app);
                frm.CreateControl();
                _ = frm.Handle;

                var dgvUsuarios = EncontrarControl<DataGridView>(frm, "dgvUsuarios");
                var cboCliente = EncontrarControl<ComboBox>(frm, "cboCliente");

                var poblarClientes = typeof(FrmUsuarios).GetMethod(
                    "PoblarClientesDisponibles",
                    BindingFlags.Instance | BindingFlags.NonPublic);
                var aplicarUsuarios = typeof(FrmUsuarios).GetMethod(
                    "AplicarUsuariosYRestaurarSeleccion",
                    BindingFlags.Instance | BindingFlags.NonPublic);
                var obtenerSelId = typeof(FrmUsuarios).GetMethod(
                    "ObtenerUsuarioSeleccionadoId",
                    BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.NotNull(poblarClientes);
                Assert.NotNull(aplicarUsuarios);
                Assert.NotNull(obtenerSelId);

                var usuariosIniciales = new List<UsuarioModel>
                {
                    new() { Id = 10, Username = "admin", NombreCompleto = "Admin", Rol = "Administrador", Activo = true },
                    new() { Id = 20, Username = "huesped.activo", NombreCompleto = "Ana Activa", Rol = "Cliente", ClienteId = 1, Activo = true },
                    new() { Id = 30, Username = "huesped.inactivo", NombreCompleto = "Luis Inactivo", Rol = "Cliente", ClienteId = 2, Activo = false }
                };

                var clientes = new List<ClienteModel>
                {
                    new() { Id = 1, Nombres = "Ana", Apellidos = "Activa", NumeroDocumento = "101" },
                    new() { Id = 2, Nombres = "Luis", Apellidos = "Inactivo", NumeroDocumento = "202" },
                    new() { Id = 3, Nombres = "Sofía", Apellidos = "Libre", NumeroDocumento = "303" }
                };

                // 1. Cliente vinculado a usuario activo (Id=1) excluido; usuario inactivo (Id=2) y libre (Id=3) incluidos
                poblarClientes!.Invoke(frm, new object[] { usuariosIniciales, clientes });
                var disponibles = Assert.IsType<List<ClienteModel>>(cboCliente.DataSource);
                Assert.Equal(new[] { 2, 3 }, disponibles.Select(c => c.Id));

                // 2. Sincronización de selección con CurrentCell y preservación tras recarga con nuevo orden
                aplicarUsuarios!.Invoke(frm, new object[] { usuariosIniciales });
                Assert.Equal(10, (int)obtenerSelId!.Invoke(frm, null)!);

                dgvUsuarios.CurrentCell = dgvUsuarios.Rows[1].Cells[0];
                Assert.Equal(20, (int)obtenerSelId.Invoke(frm, null)!);

                var usuariosReordenados = new List<UsuarioModel>
                {
                    usuariosIniciales[2],
                    usuariosIniciales[0],
                    usuariosIniciales[1]
                };

                aplicarUsuarios.Invoke(frm, new object[] { usuariosReordenados });
                Assert.Equal(20, (int)obtenerSelId.Invoke(frm, null)!);
                Assert.Equal(20, Assert.IsType<UsuarioModel>(dgvUsuarios.CurrentRow?.DataBoundItem).Id);

                // Navegación con teclado / CurrentCell cambia objetivo inmediatamente
                dgvUsuarios.CurrentCell = dgvUsuarios.Rows[0].Cells[0];
                Assert.Equal(30, (int)obtenerSelId.Invoke(frm, null)!);
            });
        }

        [Fact]
        public void Task4_ModulosReservacionesYCheckInOut_RedimensionanYCumprenContratos()
        {
            EjecutarEnSta(() =>
            {
                var tamanos = new[]
                {
                    new Size(760, 520),
                    new Size(1024, 680),
                    new Size(1600, 960)
                };

                // 1. FrmNuevaReservacion
                var appNueva = new HotelAppContext("http://localhost:5295");
                using (var frmNueva = new FrmNuevaReservacion(appNueva))
                {
                    Assert.Equal(1, ContarSuscriptoresEvento(appNueva.Realtime, nameof(HotelRealtimeService.ReservacionesActualizadas)));

                    frmNueva.CreateControl();
                    _ = frmNueva.Handle;

                    var splitAsistente = EncontrarControl<SplitContainer>(frmNueva, "splitAsistente");
                    var calRangoFechas = EncontrarControl<MonthCalendar>(frmNueva, "calRangoFechas");
                    var dtpEntrada = EncontrarControl<DateTimePicker>(frmNueva, "dtpEntrada");
                    var dtpSalida = EncontrarControl<DateTimePicker>(frmNueva, "dtpSalida");
                    var dtpHoraLlegada = EncontrarControl<DateTimePicker>(frmNueva, "dtpHoraLlegada");
                    var pnlBuscador = EncontrarControl<FlowLayoutPanel>(frmNueva, "pnlBuscador");
                    var pnlMatrizTop = EncontrarControl<FlowLayoutPanel>(frmNueva, "pnlMatrizTop");
                    var pnlCardCotizacion = EncontrarControl<Panel>(frmNueva, "pnlCardCotizacion");
                    var pnlCotizacion = EncontrarControl<Panel>(frmNueva, "pnlCotizacion");

                    Assert.True(pnlBuscador.WrapContents);
                    Assert.True(pnlMatrizTop.WrapContents);
                    Assert.False(pnlCardCotizacion.AutoScroll);
                    Assert.Same(pnlCardCotizacion, pnlCotizacion.Parent);
                    Assert.Equal(BorderStyle.None, pnlCotizacion.BorderStyle);
                    Assert.True(pnlCotizacion.AutoScroll);

                    Assert.Equal(62, calRangoFechas.MaxSelectionCount);
                    Assert.Equal(DateTimePickerFormat.Custom, dtpHoraLlegada.Format);
                    Assert.Equal("HH:mm", dtpHoraLlegada.CustomFormat);
                    Assert.Equal(15, dtpHoraLlegada.Value.Hour);
                    Assert.Equal(0, dtpHoraLlegada.Value.Minute);
                    Assert.True(calRangoFechas.Bottom <= dtpHoraLlegada.Top,
                        $"calRangoFechas ({calRangoFechas.Bottom}) no debe solapar dtpHoraLlegada ({dtpHoraLlegada.Top})");

                    foreach (var tamano in tamanos)
                    {
                        var ex = Record.Exception(() =>
                        {
                            frmNueva.Size = tamano;
                            frmNueva.PerformLayout();
                        });
                        Assert.Null(ex);
                        Assert.True(splitAsistente.Panel1.Width > 0 && splitAsistente.Panel2.Width > 0,
                            $"FrmNuevaReservacion splitAsistente debe mantener ambos paneles > 0 en {tamano}");
                    }

                    // Sincronización bidireccional dtp -> cal y cal -> dtp sin recursión ni desajuste
                    DateTime nuevaEntrada = DateTime.Today.AddDays(5);
                    DateTime nuevaSalida = DateTime.Today.AddDays(9);
                    dtpEntrada.Value = nuevaEntrada;
                    dtpSalida.Value = nuevaSalida;
                    Assert.Equal(nuevaEntrada, calRangoFechas.SelectionStart.Date);
                    Assert.Equal(nuevaSalida, calRangoFechas.SelectionEnd.Date);

                    DateTime calInicio = DateTime.Today.AddDays(12);
                    DateTime calFin = DateTime.Today.AddDays(16);
                    calRangoFechas.SelectionRange = new SelectionRange(calInicio, calFin);
                    Assert.Equal(calInicio, dtpEntrada.Value.Date);
                    Assert.Equal(calFin, dtpSalida.Value.Date);

                    // Rango mayor a 62 días debe acotarse en MonthCalendar sin lanzar excepción
                    var exRangoLargo = Record.Exception(() =>
                    {
                        dtpSalida.Value = calInicio.AddDays(90);
                    });
                    Assert.Null(exRangoLargo);
                    Assert.Equal(calInicio, calRangoFechas.SelectionStart.Date);
                    Assert.Equal(calInicio.AddDays(61), calRangoFechas.SelectionEnd.Date);
                }
                Assert.Equal(0, ContarSuscriptoresEvento(appNueva.Realtime, nameof(HotelRealtimeService.ReservacionesActualizadas)));

                // 2. FrmEditarReservacion
                var appEditar = new HotelAppContext("http://localhost:5295");
                var muestraReserva = new ReservacionModel
                {
                    Id = 77,
                    Codigo = "RES-2026-0077",
                    ClienteId = 3,
                    ClienteNombreCompleto = "Ana María Gómez",
                    HabitacionId = 2,
                    HabitacionNumero = "102",
                    FechaInicio = DateOnly.FromDateTime(DateTime.Today.AddDays(2)),
                    FechaFin = DateOnly.FromDateTime(DateTime.Today.AddDays(5)),
                    HoraLlegadaPactada = new TimeOnly(16, 30),
                    CantidadHuespedes = 2,
                    Estado = "Confirmada",
                    TotalPagado = 150m,
                    RowVersion = new byte[] { 0, 0, 0, 0, 0, 0, 0, 7 }
                };
                using (var frmEditar = new FrmEditarReservacion(appEditar, muestraReserva))
                {
                    Assert.Equal(FormBorderStyle.Sizable, frmEditar.FormBorderStyle);
                    Assert.Equal(new Size(560, 520), frmEditar.MinimumSize);

                    frmEditar.CreateControl();
                    _ = frmEditar.Handle;

                    var pnlCard = EncontrarControl<Panel>(frmEditar, "pnlCardContenedor");
                    var pnlContenedor = EncontrarControl<Panel>(frmEditar, "pnlContenedor");
                    Assert.False(pnlCard.AutoScroll);
                    Assert.Same(pnlCard, pnlContenedor.Parent);
                    Assert.Equal(BorderStyle.None, pnlContenedor.BorderStyle);
                    Assert.True(pnlContenedor.AutoScroll);

                    foreach (var tamano in new[] { new Size(560, 520), new Size(720, 640), new Size(900, 760) })
                    {
                        var ex = Record.Exception(() =>
                        {
                            frmEditar.Size = tamano;
                            frmEditar.PerformLayout();
                        });
                        Assert.Null(ex);
                    }
                }

                // 3. FrmPortalHuesped
                var appPortal = new HotelAppContext("http://localhost:5295");
                using (var frmPortal = new FrmPortalHuesped(appPortal))
                {
                    Assert.Equal(1, ContarSuscriptoresEvento(appPortal.Realtime, nameof(HotelRealtimeService.ReservacionesActualizadas)));

                    frmPortal.CreateControl();
                    _ = frmPortal.Handle;

                    var pnlFiltroFechas = EncontrarControl<FlowLayoutPanel>(frmPortal, "pnlFiltroFechas");
                    var splitExplorar = EncontrarControl<SplitContainer>(frmPortal, "splitExplorar");
                    var pnlCardResumen = EncontrarControl<Panel>(frmPortal, "pnlCardResumen");
                    var pnlReservaResumen = EncontrarControl<Panel>(frmPortal, "pnlReservaResumen");

                    Assert.True(pnlFiltroFechas.WrapContents);
                    Assert.False(pnlCardResumen.AutoScroll);
                    Assert.Same(pnlCardResumen, pnlReservaResumen.Parent);
                    Assert.Equal(BorderStyle.None, pnlReservaResumen.BorderStyle);
                    Assert.True(pnlReservaResumen.AutoScroll);

                    foreach (var tamano in tamanos)
                    {
                        var ex = Record.Exception(() =>
                        {
                            frmPortal.Size = tamano;
                            frmPortal.PerformLayout();
                        });
                        Assert.Null(ex);
                        Assert.True(splitExplorar.Panel1.Width > 0 && splitExplorar.Panel2.Width > 0,
                            $"FrmPortalHuesped splitExplorar debe mantener ambos paneles > 0 en {tamano}");
                    }
                }
                Assert.Equal(0, ContarSuscriptoresEvento(appPortal.Realtime, nameof(HotelRealtimeService.ReservacionesActualizadas)));

                // 4. FrmCheckInOut
                var appCheck = new HotelAppContext("http://localhost:5295");
                using (var frmCheck = new FrmCheckInOut(appCheck))
                {
                    Assert.Equal(1, ContarSuscriptoresEvento(appCheck.Realtime, nameof(HotelRealtimeService.ReservacionesActualizadas)));

                    frmCheck.CreateControl();
                    _ = frmCheck.Handle;

                    var pnlBusqueda = EncontrarControl<FlowLayoutPanel>(frmCheck, "pnlBusqueda");
                    var dtpDesde = EncontrarControl<DateTimePicker>(frmCheck, "dtpDesde");
                    var dtpHasta = EncontrarControl<DateTimePicker>(frmCheck, "dtpHasta");
                    var cboFiltroHabitacion = EncontrarControl<ComboBox>(frmCheck, "cboFiltroHabitacion");
                    var cboComprobante = EncontrarControl<ComboBox>(frmCheck, "cboComprobante");
                    var tabDetalleCuenta = EncontrarControl<TabControl>(frmCheck, "tabDetalleCuenta");
                    var btnImprimirComprobante = EncontrarControl<Button>(frmCheck, "btnImprimirComprobante");
                    var dgvPagos = EncontrarControl<DataGridView>(frmCheck, "dgvPagos");
                    var dgvConsumos = EncontrarControl<DataGridView>(frmCheck, "dgvConsumos");
                    var splitPrincipal = EncontrarControl<SplitContainer>(frmCheck, "splitPrincipal");
                    var splitIzquierdo = EncontrarControl<SplitContainer>(frmCheck, "splitIzquierdo");
                    var pnlCardOperaciones = EncontrarControl<Panel>(frmCheck, "pnlCardOperaciones");
                    var pnlOperaciones = EncontrarControl<Panel>(frmCheck, "pnlOperaciones");

                    Assert.True(pnlBusqueda.WrapContents);
                    Assert.True(dtpDesde.ShowCheckBox);
                    Assert.False(dtpDesde.Checked);
                    Assert.True(dtpHasta.ShowCheckBox);
                    Assert.False(dtpHasta.Checked);
                    Assert.NotNull(cboFiltroHabitacion);
                    Assert.Equal("Factura", cboComprobante.SelectedItem?.ToString());

                    Assert.Equal(2, tabDetalleCuenta.TabPages.Count);
                    Assert.Equal("Pagos y abonos", tabDetalleCuenta.TabPages[0].Text);
                    Assert.Equal("Consumos de restaurante", tabDetalleCuenta.TabPages[1].Text);
                    Assert.Same(tabDetalleCuenta.TabPages[0], EncontrarAncestro<TabPage>(btnImprimirComprobante));
                    Assert.Same(tabDetalleCuenta.TabPages[0], EncontrarAncestro<TabPage>(dgvPagos));
                    Assert.Same(tabDetalleCuenta.TabPages[1], EncontrarAncestro<TabPage>(dgvConsumos));

                    Assert.False(pnlCardOperaciones.AutoScroll);
                    Assert.Same(pnlCardOperaciones, pnlOperaciones.Parent);
                    Assert.Equal(BorderStyle.None, pnlOperaciones.BorderStyle);
                    Assert.True(pnlOperaciones.AutoScroll);

                    foreach (var tamano in tamanos)
                    {
                        var ex = Record.Exception(() =>
                        {
                            frmCheck.Size = tamano;
                            frmCheck.PerformLayout();
                        });
                        Assert.Null(ex);
                        Assert.True(splitPrincipal.Panel1.Width > 0 && splitPrincipal.Panel2.Width > 0,
                            $"FrmCheckInOut splitPrincipal debe mantener ambos paneles > 0 en {tamano}");
                        Assert.True(splitIzquierdo.Panel1.Height > 0 && splitIzquierdo.Panel2.Height > 0,
                            $"FrmCheckInOut splitIzquierdo debe mantener ambos paneles > 0 en {tamano}");
                    }
                }
                Assert.Equal(0, ContarSuscriptoresEvento(appCheck.Realtime, nameof(HotelRealtimeService.ReservacionesActualizadas)));
            });
        }

        [Fact]
        public void Task4_CotizacionesFolioYTarjetasSuite_CumplenReglasNegocioYDispose()
        {
            EjecutarEnSta(() =>
            {
                // 1. FrmNuevaReservacion: IVA dinámico + exento 0% + invalidación al cambiar huéspedes
                var appNueva = new HotelAppContext("http://localhost:5295");
                using (var frmNueva = new FrmNuevaReservacion(appNueva))
                {
                    frmNueva.CreateControl();
                    _ = frmNueva.Handle;

                    var lblCot = EncontrarControl<Label>(frmNueva, "lblCotizacion");
                    var numHuespedes = EncontrarControl<NumericUpDown>(frmNueva, "numHuespedes");
                    var aplicarCot = typeof(FrmNuevaReservacion).GetMethod(
                        "AplicarResumenCotizacion",
                        BindingFlags.Instance | BindingFlags.NonPublic);
                    var campoCot = typeof(FrmNuevaReservacion).GetField(
                        "_cotizacionActual",
                        BindingFlags.Instance | BindingFlags.NonPublic);
                    Assert.NotNull(aplicarCot);
                    Assert.NotNull(campoCot);

                    var cot16 = new CotizacionResponseModel
                    {
                        HabitacionId = 1,
                        HabitacionNumero = "101",
                        TipoHabitacion = "Suite Vista Mar",
                        Noches = 2,
                        TarifaBasePorNoche = 200m,
                        SubtotalHospedaje = 400m,
                        PorcentajeIva = 0.16m,
                        Impuestos = 64m,
                        CostoTotal = 464m,
                        MontoAnticipoRequerido = 139.20m
                    };
                    campoCot!.SetValue(frmNueva, cot16);
                    aplicarCot!.Invoke(frmNueva, new object[] { cot16 });
                    Assert.Contains("IVA (16%):", lblCot.Text);

                    var cotExenta = new CotizacionResponseModel
                    {
                        HabitacionId = 1,
                        HabitacionNumero = "101",
                        TipoHabitacion = "Suite Vista Mar",
                        Noches = 1,
                        TarifaBasePorNoche = 100m,
                        SubtotalHospedaje = 100m,
                        PorcentajeIva = 0m,
                        Impuestos = 0m,
                        CostoTotal = 100m,
                        MontoAnticipoRequerido = 30.00m
                    };
                    campoCot.SetValue(frmNueva, cotExenta);
                    aplicarCot.Invoke(frmNueva, new object[] { cotExenta });
                    Assert.Contains("IVA (0%):", lblCot.Text);

                    numHuespedes.Value = 3;
                    Assert.Null(campoCot.GetValue(frmNueva));
                }

                // 2. FrmEditarReservacion: IVA dinámico
                var appEditar = new HotelAppContext("http://localhost:5295");
                using (var frmEditar = new FrmEditarReservacion(appEditar, new ReservacionModel { Id = 1, RowVersion = new byte[] { 1 } }))
                {
                    frmEditar.CreateControl();
                    _ = frmEditar.Handle;

                    var lblCot = EncontrarControl<Label>(frmEditar, "lblCotizacion");
                    var aplicarCot = typeof(FrmEditarReservacion).GetMethod(
                        "AplicarResumenCotizacion",
                        BindingFlags.Instance | BindingFlags.NonPublic);
                    Assert.NotNull(aplicarCot);

                    aplicarCot!.Invoke(frmEditar, new object[]
                    {
                        new CotizacionResponseModel
                        {
                            HabitacionNumero = "205",
                            TipoHabitacion = "Deluxe",
                            Noches = 3,
                            TarifaBasePorNoche = 150m,
                            SubtotalHospedaje = 450m,
                            PorcentajeIva = 0.21m,
                            Impuestos = 94.50m,
                            CostoTotal = 544.50m,
                            MontoAnticipoRequerido = 163.35m
                        }
                    });
                    Assert.Contains("IVA (21%):", lblCot.Text);
                }

                // 3. FrmPortalHuesped: RecargoPersonasExtra condicional, IVA dinámico, tarjetas con Dispose y selección visual sin recargar
                var appPortal = new HotelAppContext("http://localhost:5295");
                using (var frmPortal = new FrmPortalHuesped(appPortal))
                {
                    frmPortal.CreateControl();
                    _ = frmPortal.Handle;
                    frmPortal.Size = new Size(1100, 700);
                    frmPortal.PerformLayout();

                    var lblCot = EncontrarControl<Label>(frmPortal, "lblCotizacionHuesped");
                    var flpSuites = EncontrarControl<FlowLayoutPanel>(frmPortal, "flpSuites");
                    var numHuespedes = EncontrarControl<NumericUpDown>(frmPortal, "numHuespedes");

                    var aplicarCot = typeof(FrmPortalHuesped).GetMethod(
                        "AplicarResumenCotizacion",
                        BindingFlags.Instance | BindingFlags.NonPublic);
                    var renderizar = typeof(FrmPortalHuesped).GetMethod(
                        "RenderizarSuites",
                        BindingFlags.Instance | BindingFlags.NonPublic);
                    var actualizarSel = typeof(FrmPortalHuesped).GetMethod(
                        "ActualizarSeleccionVisualTarjetas",
                        BindingFlags.Instance | BindingFlags.NonPublic);
                    var campoCot = typeof(FrmPortalHuesped).GetField(
                        "_cotizacionActual",
                        BindingFlags.Instance | BindingFlags.NonPublic);
                    Assert.NotNull(aplicarCot);
                    Assert.NotNull(renderizar);
                    Assert.NotNull(actualizarSel);
                    Assert.NotNull(campoCot);

                    var cotSinExtra = new CotizacionResponseModel
                    {
                        HabitacionNumero = "301",
                        TipoHabitacion = "Junior Suite",
                        Noches = 2,
                        TarifaBasePorNoche = 180m,
                        SubtotalHospedaje = 360m,
                        RecargoPersonasExtra = 0m,
                        PorcentajeIva = 0.13m,
                        Impuestos = 46.80m,
                        CostoTotal = 406.80m,
                        MontoAnticipoRequerido = 122.04m
                    };
                    aplicarCot!.Invoke(frmPortal, new object[] { cotSinExtra });
                    Assert.DoesNotContain("Personas extra", lblCot.Text);
                    Assert.Contains("IVA (13%):", lblCot.Text);

                    var cotConExtra = new CotizacionResponseModel
                    {
                        HabitacionNumero = "301",
                        TipoHabitacion = "Junior Suite",
                        Noches = 2,
                        TarifaBasePorNoche = 180m,
                        SubtotalHospedaje = 360m,
                        RecargoPersonasExtra = 50m,
                        PorcentajeIva = 0.16m,
                        Impuestos = 65.60m,
                        CostoTotal = 475.60m,
                        MontoAnticipoRequerido = 142.68m
                    };
                    campoCot!.SetValue(frmPortal, cotConExtra);
                    aplicarCot.Invoke(frmPortal, new object[] { cotConExtra });
                    Assert.Contains("Personas extra", lblCot.Text);
                    Assert.Contains("IVA (16%):", lblCot.Text);

                    numHuespedes.Value = 3;
                    Assert.Null(campoCot.GetValue(frmPortal));

                    var primera = new List<HabitacionModel>
                    {
                        new() { Id = 1, Numero = "101", Piso = 1, TipoHabitacionNombre = "Suite Mar", CapacidadAdultos = 2, CapacidadNinos = 1, PrecioBasePorNoche = 220m, TieneVistaMar = true },
                        new() { Id = 2, Numero = "202", Piso = 2, TipoHabitacionNombre = "Suite Jardín", CapacidadAdultos = 2, CapacidadNinos = 0, PrecioBasePorNoche = 180m }
                    };
                    renderizar!.Invoke(frmPortal, new object[] { primera });
                    var tarjetasIniciales = flpSuites.Controls.Cast<Control>().ToList();
                    Assert.Equal(2, tarjetasIniciales.Count);

                    var exDibujo = Record.Exception(() =>
                    {
                        using var bmp = new Bitmap(Math.Max(1, flpSuites.Width), Math.Max(1, flpSuites.Height));
                        flpSuites.DrawToBitmap(bmp, new Rectangle(Point.Empty, flpSuites.Size));
                    });
                    Assert.Null(exDibujo);

                    actualizarSel!.Invoke(frmPortal, new object?[] { 2 });
                    Assert.Equal("CardHairline", tarjetasIniciales[0].Tag);
                    Assert.Equal("CardSelected", tarjetasIniciales[1].Tag);

                    renderizar.Invoke(frmPortal, new object[]
                    {
                        new List<HabitacionModel>
                        {
                            new() { Id = 3, Numero = "303", Piso = 3, TipoHabitacionNombre = "Presidencial", CapacidadAdultos = 4, CapacidadNinos = 2, PrecioBasePorNoche = 450m, TieneJacuzzi = true }
                        }
                    });
                    Assert.Single(flpSuites.Controls);
                    Assert.All(tarjetasIniciales, c => Assert.True(c.IsDisposed));
                }

                // 4. FrmCheckInOut: NumeroFacturaFinal en resumen, consumos de restaurante y filtro de habitación
                var appCheck = new HotelAppContext("http://localhost:5295");
                using (var frmCheck = new FrmCheckInOut(appCheck))
                {
                    frmCheck.CreateControl();
                    _ = frmCheck.Handle;

                    var lblResumen = EncontrarControl<Label>(frmCheck, "lblResumenFolio");
                    var dgvPagos = EncontrarControl<DataGridView>(frmCheck, "dgvPagos");
                    var dgvConsumos = EncontrarControl<DataGridView>(frmCheck, "dgvConsumos");
                    var cboHabitacion = EncontrarControl<ComboBox>(frmCheck, "cboFiltroHabitacion");

                    var poblarHab = typeof(FrmCheckInOut).GetMethod(
                        "PoblarFiltroHabitaciones",
                        BindingFlags.Instance | BindingFlags.NonPublic);
                    var obtenerHabSel = typeof(FrmCheckInOut).GetMethod(
                        "ObtenerHabitacionFiltroSeleccionada",
                        BindingFlags.Instance | BindingFlags.NonPublic);
                    Assert.NotNull(poblarHab);
                    Assert.NotNull(obtenerHabSel);

                    poblarHab!.Invoke(frmCheck, new object[]
                    {
                        new List<HabitacionModel>
                        {
                            new() { Id = 15, Numero = "204", Piso = 2, TipoHabitacionNombre = "Deluxe" },
                            new() { Id = 8, Numero = "101", Piso = 1, TipoHabitacionNombre = "Estándar" }
                        }
                    });
                    Assert.Equal(3, cboHabitacion.Items.Count);
                    Assert.Null(obtenerHabSel!.Invoke(frmCheck, null));
                    cboHabitacion.SelectedIndex = 2;
                    Assert.Equal(15, (int?)obtenerHabSel.Invoke(frmCheck, null));

                    frmCheck.MostrarEstadoCuenta(
                        new EstadoCuentaModel
                        {
                            ReservacionId = 55,
                            Codigo = "RES-2026-0055",
                            ClienteNombre = "Carlos Mora",
                            HabitacionNumero = "204",
                            Estado = "Completada",
                            CostoHospedaje = 400m,
                            TotalRestaurante = 75m,
                            AjustesCheckOut = 10m,
                            TotalGeneral = 485m,
                            TotalPagado = 485m,
                            SaldoPendiente = 0m,
                            NumeroFacturaFinal = "FAC-2026-0001",
                            Pagos = new List<PagoModel>
                            {
                                new() { Id = 1, Monto = 485m, MetodoPago = "TarjetaCredito", TipoComprobante = "Factura", NumeroComprobante = "FAC-2026-0001", FechaPago = DateTime.UtcNow }
                            },
                            Pedidos = new List<PedidoRestauranteModel>
                            {
                                new()
                                {
                                    Id = 10,
                                    FechaPedido = DateTime.UtcNow,
                                    EstadoPedido = "Entregado",
                                    EsRoomService = true,
                                    Subtotal = 40m,
                                    RecargoServicio = 5m,
                                    Total = 45m,
                                    Detalles = new List<DetallePedidoModel>
                                    {
                                        new() { PlatilloId = 1, PlatilloNombre = "Ceviche", Cantidad = 2, PrecioUnitario = 20m, Subtotal = 40m }
                                    }
                                },
                                new()
                                {
                                    Id = 11,
                                    FechaPedido = DateTime.UtcNow,
                                    EstadoPedido = "Entregado",
                                    EsRoomService = false,
                                    NumeroMesa = "M-04",
                                    Subtotal = 30m,
                                    RecargoServicio = 0m,
                                    Total = 30m,
                                    Detalles = new List<DetallePedidoModel>
                                    {
                                        new() { PlatilloId = 2, PlatilloNombre = "Ensalada", Cantidad = 1, PrecioUnitario = 30m, Subtotal = 30m }
                                    }
                                }
                            }
                        });

                    Assert.Contains("Factura final: FAC-2026-0001", lblResumen.Text);
                    Assert.Equal(1, dgvPagos.Rows.Count);
                    Assert.Equal(2, dgvConsumos.Rows.Count);
                    Assert.Equal("Room Service", dgvConsumos.Rows[0].Cells["Servicio"].Value?.ToString());
                    Assert.Equal("Mesa M-04", dgvConsumos.Rows[1].Cells["Servicio"].Value?.ToString());
                    Assert.Contains("2x Ceviche", dgvConsumos.Rows[0].Cells["Detalle"].Value?.ToString());
                }
            });
        }

        [Fact]
        public void Task4_FrmEditarReservacion_EnviaRowVersionMantieneHabInactivaYMarcaRecargaEn409()
        {
            EjecutarEnStaAsync(async () =>
            {
                ModificarReservacionRequestModel? payloadEnviado = null;
                var rowVersionEsperada = new byte[] { 0, 0, 0, 0, 0, 0, 0, 7 };

                using var handler = new DelegateHttpMessageHandler(async (req, _) =>
                {
                    string path = req.RequestUri!.AbsolutePath;
                    if (req.Method == HttpMethod.Get && path.EndsWith("/api/habitaciones", StringComparison.OrdinalIgnoreCase))
                    {
                        return JsonResponse(new List<HabitacionModel>
                        {
                            new() { Id = 2, Numero = "102", TipoHabitacionNombre = "Estándar", CapacidadAdultos = 2, CapacidadNinos = 0, PrecioBasePorNoche = 120m, Activa = true }
                        });
                    }

                    if (req.Method == HttpMethod.Post && path.EndsWith("/api/reservaciones/cotizar", StringComparison.OrdinalIgnoreCase))
                    {
                        return JsonResponse(new CotizacionResponseModel
                        {
                            HabitacionId = 99,
                            HabitacionNumero = "909",
                            TipoHabitacion = "Suite Histórica",
                            Disponible = true,
                            Noches = 3,
                            TarifaBasePorNoche = 180m,
                            SubtotalHospedaje = 540m,
                            PorcentajeIva = 0.16m,
                            Impuestos = 86.40m,
                            CostoTotal = 626.40m,
                            MontoAnticipoRequerido = 187.92m
                        });
                    }

                    if (req.Method == HttpMethod.Put && path.EndsWith("/api/reservaciones/77", StringComparison.OrdinalIgnoreCase))
                    {
                        string body = await req.Content!.ReadAsStringAsync();
                        payloadEnviado = JsonSerializer.Deserialize<ModificarReservacionRequestModel>(
                            body,
                            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        return JsonResponse(new { error = "Registro modificado por otra sesión." }, HttpStatusCode.Conflict);
                    }

                    return new HttpResponseMessage(HttpStatusCode.NotFound);
                });

                var app = new HotelAppContext(new HotelApiClient("http://localhost:5295", handler));
                var reserva = new ReservacionModel
                {
                    Id = 77,
                    Codigo = "RES-2026-0077",
                    ClienteId = 3,
                    ClienteNombreCompleto = "Ana María Gómez",
                    HabitacionId = 99,
                    HabitacionNumero = "909",
                    TipoHabitacionNombre = "Suite Histórica",
                    FechaInicio = DateOnly.FromDateTime(DateTime.Today.AddDays(2)),
                    FechaFin = DateOnly.FromDateTime(DateTime.Today.AddDays(5)),
                    HoraLlegadaPactada = new TimeOnly(15, 30),
                    CantidadHuespedes = 2,
                    Estado = "Confirmada",
                    TotalPagado = 150m,
                    RowVersion = rowVersionEsperada
                };

                using var frm = new FrmEditarReservacion(app, reserva);
                var avisos = new List<(string Mensaje, string Titulo)>();
                frm.NotificarUsuarioOverride = (m, t, _) => avisos.Add((m, t));
                frm.CreateControl();
                _ = frm.Handle;

                await frm.CargarDatosInicialesAsync();

                // Habitación inactiva 99 debe mantenerse seleccionada vía respaldo (sin saltar a índice 0 / Id=2)
                var cboHabitacion = EncontrarControl<ComboBox>(frm, "cboHabitacion");
                Assert.Equal(99, (int)cboHabitacion.SelectedValue!);

                bool guardado = await frm.GuardarCambiosAsync();

                Assert.False(guardado);
                Assert.NotNull(payloadEnviado);
                Assert.Equal(99, payloadEnviado!.HabitacionId);
                Assert.Equal(rowVersionEsperada, payloadEnviado.RowVersion);
                Assert.True(frm.RequiereRecarga);
                Assert.Contains(avisos, a => a.Titulo == "Conflicto de datos o concurrencia");
            });
        }

        [Fact]
        public void Task4_FrmCheckInOut_SincronizaSeleccionEnBuscarYEnviaRowVersionCapturadaEnCheckInOut()
        {
            EjecutarEnStaAsync(async () =>
            {
                var rv10 = new byte[] { 1, 2, 3, 4, 5, 6, 7, 10 };
                var rv20 = new byte[] { 1, 2, 3, 4, 5, 6, 7, 20 };
                var rv30 = new byte[] { 1, 2, 3, 4, 5, 6, 7, 30 };

                var reservasActivas = new List<ReservacionModel>
                {
                    new() { Id = 10, Codigo = "RES-0010", ClienteNombreCompleto = "Cliente 10", HabitacionNumero = "101", Estado = "Confirmada", SaldoPendiente = 200m, RowVersion = rv10 },
                    new() { Id = 20, Codigo = "RES-0020", ClienteNombreCompleto = "Cliente 20", HabitacionNumero = "202", Estado = "EnCurso", SaldoPendiente = 350m, RowVersion = rv20 }
                };

                CheckInRequestModel? checkInCapturado = null;
                CheckOutRequestModel? checkOutCapturado = null;
                TaskCompletionSource<bool>? pausarEstadoCuentaCheckOut = null;
                TaskCompletionSource<bool>? estadoCuentaEnVuelo = null;

                using var handler = new DelegateHttpMessageHandler(async (req, _) =>
                {
                    string path = req.RequestUri!.AbsolutePath;

                    if (req.Method == HttpMethod.Get && path.EndsWith("/api/reservaciones", StringComparison.OrdinalIgnoreCase))
                        return JsonResponse(reservasActivas);

                    if (req.Method == HttpMethod.Get && path.Contains("/estado-cuenta", StringComparison.OrdinalIgnoreCase))
                    {
                        int id = path.Contains("/10/") ? 10 : path.Contains("/20/") ? 20 : 30;
                        if (pausarEstadoCuentaCheckOut != null && id == 20)
                        {
                            estadoCuentaEnVuelo?.TrySetResult(true);
                            await pausarEstadoCuentaCheckOut.Task;
                        }

                        return JsonResponse(new EstadoCuentaModel
                        {
                            ReservacionId = id,
                            Codigo = $"RES-00{id}",
                            ClienteNombre = $"Cliente {id}",
                            HabitacionNumero = id == 10 ? "101" : "202",
                            Estado = id == 10 ? "Confirmada" : "EnCurso",
                            CostoHospedaje = id == 10 ? 200m : 350m,
                            TotalGeneral = id == 10 ? 200m : 350m,
                            SaldoPendiente = id == 10 ? 200m : 350m
                        });
                    }

                    if (req.Method == HttpMethod.Post && path.EndsWith("/api/reservaciones/checkin", StringComparison.OrdinalIgnoreCase))
                    {
                        string body = await req.Content!.ReadAsStringAsync();
                        checkInCapturado = JsonSerializer.Deserialize<CheckInRequestModel>(
                            body, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        return JsonResponse(new ReservacionModel { Id = 20, Codigo = "RES-0020", Estado = "EnCurso", RowVersion = rv20 });
                    }

                    if (req.Method == HttpMethod.Post && path.EndsWith("/api/reservaciones/checkout", StringComparison.OrdinalIgnoreCase))
                    {
                        string body = await req.Content!.ReadAsStringAsync();
                        checkOutCapturado = JsonSerializer.Deserialize<CheckOutRequestModel>(
                            body, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        return JsonResponse(new EstadoCuentaModel
                        {
                            ReservacionId = 20,
                            Codigo = "RES-0020",
                            ClienteNombre = "Cliente 20",
                            HabitacionNumero = "202",
                            Estado = "Completada",
                            NumeroFacturaFinal = "FAC-2026-0020"
                        });
                    }

                    return new HttpResponseMessage(HttpStatusCode.NotFound);
                });

                var app = new HotelAppContext(new HotelApiClient("http://localhost:5295", handler));
                using var frm = new FrmCheckInOut(app);
                frm.NotificarUsuarioOverride = (_, _, _) => { };
                frm.SeleccionarRutaPdfOverride = _ => null;
                frm.CreateControl();
                _ = frm.Handle;

                var dgvReservas = EncontrarControl<DataGridView>(frm, "dgvReservas");
                var numPago = EncontrarControl<NumericUpDown>(frm, "numPago");
                var txtLlaves = EncontrarControl<TextBox>(frm, "txtLlaves");
                var txtAcompanantes = EncontrarControl<TextBox>(frm, "txtAcompanantes");

                // 1. Carga inicial selecciona fila 0 y sincroniza _reservaSel + monto de pago
                await frm.BuscarAsync(mostrarErrores: true);
                Assert.NotNull(frm.ReservaSeleccionadaActual);
                Assert.Equal(10, frm.ReservaSeleccionadaActual!.Id);
                Assert.Equal(10, Assert.IsType<ReservacionModel>(dgvReservas.CurrentRow?.DataBoundItem).Id);
                Assert.Equal(200m, numPago.Value);

                // 2. Refresco SignalR en segundo plano de la misma reserva NO pisa un abono parcial en edición
                numPago.Value = 50m;
                await frm.BuscarAsync(mostrarErrores: false, desdeTiempoReal: true);
                Assert.Equal(50m, numPago.Value);

                // 3. Cuando la reserva previa (10) desaparece del filtro, se selecciona fila 0 (20) sin desfase
                reservasActivas = new List<ReservacionModel>
                {
                    new() { Id = 20, Codigo = "RES-0020", ClienteNombreCompleto = "Cliente 20", HabitacionNumero = "202", Estado = "Confirmada", SaldoPendiente = 350m, RowVersion = rv20 },
                    new() { Id = 30, Codigo = "RES-0030", ClienteNombreCompleto = "Cliente 30", HabitacionNumero = "303", Estado = "Confirmada", SaldoPendiente = 400m, RowVersion = rv30 }
                };
                await frm.BuscarAsync(mostrarErrores: true);
                Assert.Equal(20, frm.ReservaSeleccionadaActual!.Id);
                Assert.Equal(20, Assert.IsType<ReservacionModel>(dgvReservas.CurrentRow?.DataBoundItem).Id);
                Assert.Equal(350m, numPago.Value);

                // 4. Check-in envía RowVersion de reserva 20 y limpia cajas de texto al completar
                txtLlaves.Text = "LLAVE-202A";
                txtAcompanantes.Text = "Luis Rojas";
                await frm.EjecutarCheckInAsync();
                Assert.NotNull(checkInCapturado);
                Assert.Equal(20, checkInCapturado!.ReservacionId);
                Assert.Equal(rv20, checkInCapturado.RowVersion);
                Assert.Equal(string.Empty, txtLlaves.Text);
                Assert.Equal(string.Empty, txtAcompanantes.Text);

                // 5. Check-out captura reserva 20 antes de await incluso si _reservaSel cambia durante el await
                pausarEstadoCuentaCheckOut = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                estadoCuentaEnVuelo = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

                Task tareaCheckOut = frm.EjecutarCheckOutAsync();
                await estadoCuentaEnVuelo.Task;

                // Simular cambio de selección concurrente a reserva 30 mientras estado-cuenta está en vuelo
                var campoReservaSel = typeof(FrmCheckInOut).GetField("_reservaSel", BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.NotNull(campoReservaSel);
                campoReservaSel!.SetValue(frm, reservasActivas[1]);

                pausarEstadoCuentaCheckOut.TrySetResult(true);
                await tareaCheckOut;

                Assert.NotNull(checkOutCapturado);
                Assert.Equal(20, checkOutCapturado!.ReservacionId);
                Assert.Equal(rv20, checkOutCapturado.RowVersion);
            });
        }

        [Fact]
        public void Task4_Cotizaciones_RechazaNoDisponibleYDescartaRespuestasObsoletas()
        {
            EjecutarEnStaAsync(async () =>
            {
                // 1. FrmNuevaReservacion: Disponible=false mantiene CotizacionActual=null, no pisa numAnticipo y bloquea creación;
                //    y respuestas fuera de orden se descartan por _versionCotizacion.
                var tcsLentaNueva = new TaskCompletionSource<HttpResponseMessage>(TaskCreationOptions.RunContinuationsAsynchronously);
                var tcsEnVueloNueva = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                int llamadasCotNueva = 0;

                using var handlerNueva = new DelegateHttpMessageHandler(async (req, _) =>
                {
                    if (req.Method == HttpMethod.Post && req.RequestUri!.AbsolutePath.EndsWith("/api/reservaciones/cotizar", StringComparison.OrdinalIgnoreCase))
                    {
                        int n = Interlocked.Increment(ref llamadasCotNueva);
                        if (n == 1)
                        {
                            return JsonResponse(new CotizacionResponseModel
                            {
                                HabitacionId = 1,
                                HabitacionNumero = "101",
                                TipoHabitacion = "Suite",
                                Disponible = false,
                                MensajeDisponibilidad = "Ocupada por reserva previa",
                                MontoAnticipoRequerido = 999m
                            });
                        }

                        if (n == 2)
                        {
                            tcsEnVueloNueva.TrySetResult(true);
                            return await tcsLentaNueva.Task;
                        }

                        return JsonResponse(new CotizacionResponseModel
                        {
                            HabitacionId = 2,
                            HabitacionNumero = "202",
                            TipoHabitacion = "Suite Mar",
                            Disponible = true,
                            Noches = 2,
                            TarifaBasePorNoche = 220m,
                            SubtotalHospedaje = 440m,
                            PorcentajeIva = 0.16m,
                            Impuestos = 70.40m,
                            CostoTotal = 510.40m,
                            MontoAnticipoRequerido = 153.12m
                        });
                    }

                    return new HttpResponseMessage(HttpStatusCode.NotFound);
                });

                var appNueva = new HotelAppContext(new HotelApiClient("http://localhost:5295", handlerNueva));
                using (var frmNueva = new FrmNuevaReservacion(appNueva))
                {
                    var avisos = new List<(string Mensaje, string Titulo)>();
                    frmNueva.NotificarUsuarioOverride = (m, t, _) => avisos.Add((m, t));
                    frmNueva.CreateControl();
                    _ = frmNueva.Handle;

                    var lblCot = EncontrarControl<Label>(frmNueva, "lblCotizacion");
                    var numAnticipo = EncontrarControl<NumericUpDown>(frmNueva, "numAnticipo");
                    numAnticipo.Value = 25m;

                    await frmNueva.SeleccionarYCotizarHabitacionAsync(new HabitacionModel { Id = 1, Numero = "101" });
                    Assert.Null(frmNueva.CotizacionActual);
                    Assert.Contains("Ocupada por reserva previa", lblCot.Text);
                    Assert.Equal(25m, numAnticipo.Value);

                    await frmNueva.CrearReservacionAsync();
                    Assert.Contains(avisos, a => a.Titulo == "Cotización requerida");

                    // Fuera de orden: cotización #2 (hab 101, lenta) llega después de #3 (hab 202, rápida)
                    Task cotLenta = frmNueva.SeleccionarYCotizarHabitacionAsync(new HabitacionModel { Id = 1, Numero = "101" });
                    await tcsEnVueloNueva.Task;

                    await frmNueva.SeleccionarYCotizarHabitacionAsync(new HabitacionModel { Id = 2, Numero = "202" });
                    Assert.NotNull(frmNueva.CotizacionActual);
                    Assert.Equal(2, frmNueva.CotizacionActual!.HabitacionId);

                    tcsLentaNueva.TrySetResult(JsonResponse(new CotizacionResponseModel
                    {
                        HabitacionId = 1,
                        HabitacionNumero = "101",
                        TipoHabitacion = "Obsoleta",
                        Disponible = true,
                        Noches = 2,
                        TarifaBasePorNoche = 100m,
                        SubtotalHospedaje = 200m,
                        PorcentajeIva = 0.16m,
                        Impuestos = 32m,
                        CostoTotal = 232m,
                        MontoAnticipoRequerido = 69.60m
                    }));
                    await cotLenta;

                    Assert.Equal(2, frmNueva.CotizacionActual!.HabitacionId);
                    Assert.Contains("202", lblCot.Text);
                }

                // 2. FrmPortalHuesped: Disponible=false y descarte de cotizaciones fuera de orden
                var tcsLentaPortal = new TaskCompletionSource<HttpResponseMessage>(TaskCreationOptions.RunContinuationsAsynchronously);
                var tcsEnVueloPortal = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                int llamadasCotPortal = 0;

                using var handlerPortal = new DelegateHttpMessageHandler(async (req, _) =>
                {
                    if (req.Method == HttpMethod.Post && req.RequestUri!.AbsolutePath.EndsWith("/api/reservaciones/cotizar", StringComparison.OrdinalIgnoreCase))
                    {
                        int n = Interlocked.Increment(ref llamadasCotPortal);
                        if (n == 1)
                        {
                            return JsonResponse(new CotizacionResponseModel
                            {
                                HabitacionId = 10,
                                HabitacionNumero = "301",
                                Disponible = false,
                                MensajeDisponibilidad = "Mantenimiento programado"
                            });
                        }

                        if (n == 2)
                        {
                            tcsEnVueloPortal.TrySetResult(true);
                            return await tcsLentaPortal.Task;
                        }

                        return JsonResponse(new CotizacionResponseModel
                        {
                            HabitacionId = 20,
                            HabitacionNumero = "302",
                            TipoHabitacion = "Junior Suite",
                            Disponible = true,
                            Noches = 2,
                            TarifaBasePorNoche = 260m,
                            SubtotalHospedaje = 520m,
                            PorcentajeIva = 0.13m,
                            Impuestos = 67.60m,
                            CostoTotal = 587.60m,
                            MontoAnticipoRequerido = 176.28m
                        });
                    }

                    return new HttpResponseMessage(HttpStatusCode.NotFound);
                });

                var appPortal = new HotelAppContext(new HotelApiClient("http://localhost:5295", handlerPortal));
                appPortal.IniciarSesion(new LoginResponseModel
                {
                    UsuarioId = 5,
                    ClienteId = 12,
                    Username = "huesped",
                    NombreCompleto = "Huésped Prueba",
                    Rol = "Cliente",
                    Token = "token-valido"
                });

                using var frmPortal = new FrmPortalHuesped(appPortal);
                frmPortal.NotificarUsuarioOverride = (_, _, _) => { };
                frmPortal.CreateControl();
                _ = frmPortal.Handle;

                var lblCotPortal = EncontrarControl<Label>(frmPortal, "lblCotizacionHuesped");

                await frmPortal.SeleccionarSuiteAsync(new HabitacionModel { Id = 10, Numero = "301" });
                Assert.Null(frmPortal.CotizacionActual);
                Assert.Contains("Mantenimiento programado", lblCotPortal.Text);

                Task cotPortalLenta = frmPortal.SeleccionarSuiteAsync(new HabitacionModel { Id = 10, Numero = "301" });
                await tcsEnVueloPortal.Task;

                await frmPortal.SeleccionarSuiteAsync(new HabitacionModel { Id = 20, Numero = "302" });
                Assert.NotNull(frmPortal.CotizacionActual);
                Assert.Equal(20, frmPortal.CotizacionActual!.HabitacionId);

                tcsLentaPortal.TrySetResult(JsonResponse(new CotizacionResponseModel
                {
                    HabitacionId = 10,
                    HabitacionNumero = "301",
                    TipoHabitacion = "Obsoleta",
                    Disponible = true,
                    Noches = 2,
                    TarifaBasePorNoche = 100m,
                    SubtotalHospedaje = 200m,
                    PorcentajeIva = 0.13m,
                    Impuestos = 26m,
                    CostoTotal = 226m,
                    MontoAnticipoRequerido = 67.80m
                }));
                await cotPortalLenta;

                Assert.Equal(20, frmPortal.CotizacionActual!.HabitacionId);
                Assert.Contains("302", lblCotPortal.Text);
            });
        }

        [Fact]
        public void Task5_RestauranteYPlatillos_RedimensionanYCumprenContratosUi()
        {
            EjecutarEnSta(() =>
            {
                var tamanos = new[]
                {
                    new Size(760, 520),
                    new Size(1100, 700),
                    new Size(1600, 960)
                };

                var appStaff = new HotelAppContext("http://localhost:5295");
                appStaff.IniciarSesion(new LoginResponseModel
                {
                    UsuarioId = 1,
                    Username = "admin",
                    NombreCompleto = "Administrador Prueba",
                    Rol = "Administrador",
                    Token = "token-staff"
                });

                // 1. FrmPlatillos: 2-tab TabControl ("Platillos" y "Categorías"), controles completos, clamping y resize seguro
                using (var frmPlatillos = new FrmPlatillos(appStaff))
                {
                    frmPlatillos.CreateControl();
                    _ = frmPlatillos.Handle;

                    var tabCatalogo = EncontrarControl<TabControl>(frmPlatillos, "tabCatalogo");
                    Assert.Equal(2, tabCatalogo.TabPages.Count);
                    Assert.Equal("Platillos", tabCatalogo.TabPages[0].Text);
                    Assert.Equal("Categorías", tabCatalogo.TabPages[1].Text);

                    var splitPlatillos = EncontrarControl<SplitContainer>(frmPlatillos, "splitPlatillos");
                    var splitCategorias = EncontrarControl<SplitContainer>(frmPlatillos, "splitCategorias");
                    var dgvPlatillos = EncontrarControl<DataGridView>(frmPlatillos, "dgvPlatillos");
                    var dgvCategorias = EncontrarControl<DataGridView>(frmPlatillos, "dgvCategorias");
                    var chkActivo = EncontrarControl<CheckBox>(frmPlatillos, "chkActivo");
                    var txtImagenUrl = EncontrarControl<TextBox>(frmPlatillos, "txtImagenUrl");
                    var numPrecio = EncontrarControl<NumericUpDown>(frmPlatillos, "numPrecio");
                    var numTiempo = EncontrarControl<NumericUpDown>(frmPlatillos, "numTiempo");
                    var txtCatNombre = EncontrarControl<TextBox>(frmPlatillos, "txtCatNombre");
                    var txtCatDesc = EncontrarControl<TextBox>(frmPlatillos, "txtCatDesc");
                    var chkCatActivo = EncontrarControl<CheckBox>(frmPlatillos, "chkCatActivo");
                    var btnNuevaCategoria = EncontrarControl<Button>(frmPlatillos, "btnNuevaCategoria");
                    var btnGuardarCategoria = EncontrarControl<Button>(frmPlatillos, "btnGuardarCategoria");
                    var btnDesactivarCategoria = EncontrarControl<Button>(frmPlatillos, "btnDesactivarCategoria");
                    var pnlFormPlatillo = EncontrarControl<Panel>(frmPlatillos, "pnlFormPlatillo");
                    var pnlFormCategoria = EncontrarControl<Panel>(frmPlatillos, "pnlFormCategoria");

                    Assert.NotNull(chkActivo);
                    Assert.NotNull(txtImagenUrl);
                    Assert.NotNull(dgvCategorias);
                    Assert.NotNull(txtCatNombre);
                    Assert.NotNull(txtCatDesc);
                    Assert.NotNull(chkCatActivo);
                    Assert.NotNull(btnNuevaCategoria);
                    Assert.NotNull(btnGuardarCategoria);
                    Assert.NotNull(btnDesactivarCategoria);
                    Assert.True(pnlFormPlatillo.AutoScroll);
                    Assert.True(pnlFormCategoria.AutoScroll);
                    Assert.Contains(dgvPlatillos.Columns.Cast<DataGridViewColumn>(), c => c.DataPropertyName == "Activo");
                    Assert.Contains(dgvCategorias.Columns.Cast<DataGridViewColumn>(), c => c.DataPropertyName == "Activo");

                    // Clamping seguro con valores fuera de rango
                    var exClampAlto = Record.Exception(() => frmPlatillos.CargarPlatilloEnFormulario(new PlatilloModel
                    {
                        Id = 99,
                        CategoriaId = 1,
                        Nombre = "Langosta Real",
                        Precio = 9999999m,
                        TiempoPreparacionMinutos = 9999,
                        Disponible = true,
                        Activo = false,
                        ImagenUrl = "https://hotel.example/langosta.jpg"
                    }));
                    Assert.Null(exClampAlto);
                    Assert.Equal(numPrecio.Maximum, numPrecio.Value);
                    Assert.Equal(numTiempo.Maximum, numTiempo.Value);
                    Assert.False(chkActivo.Checked);
                    Assert.Equal("https://hotel.example/langosta.jpg", txtImagenUrl.Text);

                    var exClampBajo = Record.Exception(() => frmPlatillos.CargarPlatilloEnFormulario(new PlatilloModel
                    {
                        Id = 100,
                        CategoriaId = 1,
                        Nombre = "Muestra",
                        Precio = -50m,
                        TiempoPreparacionMinutos = -10,
                        Disponible = false,
                        Activo = true
                    }));
                    Assert.Null(exClampBajo);
                    Assert.Equal(numPrecio.Minimum, numPrecio.Value);
                    Assert.Equal(numTiempo.Minimum, numTiempo.Value);

                    foreach (var tamano in tamanos)
                    {
                        var ex = Record.Exception(() =>
                        {
                            frmPlatillos.Size = tamano;
                            frmPlatillos.PerformLayout();
                        });
                        Assert.Null(ex);
                        Assert.True(splitPlatillos.Panel1.Width > 0 && splitPlatillos.Panel2.Width > 0,
                            $"splitPlatillos inválido en {tamano}: P1={splitPlatillos.Panel1.Width}, P2={splitPlatillos.Panel2.Width}");

                        tabCatalogo.SelectedIndex = 1;
                        frmPlatillos.PerformLayout();
                        Assert.True(splitCategorias.Panel1.Width > 0 && splitCategorias.Panel2.Width > 0,
                            $"splitCategorias inválido en {tamano}: P1={splitCategorias.Panel1.Width}, P2={splitCategorias.Panel2.Width}");

                        tabCatalogo.SelectedIndex = 0;
                        frmPlatillos.PerformLayout();
                    }
                }

                // 2. FrmRestauranteHuespedes (Staff): dtpFechaHoraDeseada, filtros con cboFiltroHabCmd visible, resize seguro (incl. dgvComandas y txtMesa) y desuscripción en FormClosed
                int subsRestAntesStaff = ContarSuscriptoresEvento(appStaff.Realtime, "RestauranteActualizado");
                int subsResAntesStaff = ContarSuscriptoresEvento(appStaff.Realtime, "ReservacionesActualizadas");
                using (var frmRestStaff = new FrmRestauranteHuespedes(appStaff))
                {
                    frmRestStaff.CreateControl();
                    _ = frmRestStaff.Handle;

                    Assert.Equal(subsRestAntesStaff + 1, ContarSuscriptoresEvento(appStaff.Realtime, "RestauranteActualizado"));
                    Assert.Equal(subsResAntesStaff + 1, ContarSuscriptoresEvento(appStaff.Realtime, "ReservacionesActualizadas"));

                    var dtpFechaHoraDeseada = EncontrarControl<DateTimePicker>(frmRestStaff, "dtpFechaHoraDeseada");
                    var cboFiltroEstadoCmd = EncontrarControl<ComboBox>(frmRestStaff, "cboFiltroEstadoCmd");
                    var dtpCmdDesde = EncontrarControl<DateTimePicker>(frmRestStaff, "dtpCmdDesde");
                    var dtpCmdHasta = EncontrarControl<DateTimePicker>(frmRestStaff, "dtpCmdHasta");
                    var cboFiltroHabCmd = EncontrarControl<ComboBox>(frmRestStaff, "cboFiltroHabCmd");
                    var splitPrincipal = EncontrarControl<SplitContainer>(frmRestStaff, "splitPrincipal");
                    var splitDerecho = EncontrarControl<SplitContainer>(frmRestStaff, "splitDerecho");
                    var pnlPedido = EncontrarControl<Panel>(frmRestStaff, "pnlPedido");
                    var dgvComandas = EncontrarControl<DataGridView>(frmRestStaff, "dgvComandas");
                    var txtMesa = EncontrarControl<TextBox>(frmRestStaff, "txtMesa");

                    Assert.Equal(DateTimePickerFormat.Custom, dtpFechaHoraDeseada.Format);
                    Assert.Equal("dd/MM/yyyy HH:mm", dtpFechaHoraDeseada.CustomFormat);
                    Assert.NotNull(cboFiltroEstadoCmd);
                    Assert.True(dtpCmdDesde.ShowCheckBox);
                    Assert.True(dtpCmdHasta.ShowCheckBox);
                    Assert.True(TieneEstadoVisiblePropio(cboFiltroHabCmd));
                    Assert.True(pnlPedido.AutoScroll);

                    foreach (var tamano in tamanos)
                    {
                        var ex = Record.Exception(() =>
                        {
                            frmRestStaff.Size = tamano;
                            frmRestStaff.PerformLayout();
                        });
                        Assert.Null(ex);
                        Assert.True(splitPrincipal.Panel1.Width > 0 && splitPrincipal.Panel2.Width > 0,
                            $"splitPrincipal inválido (Staff) en {tamano}: P1={splitPrincipal.Panel1.Width}, P2={splitPrincipal.Panel2.Width}");
                        Assert.True(splitDerecho.Panel1.Height > 0 && splitDerecho.Panel2.Height > 0,
                            $"splitDerecho inválido (Staff) en {tamano}: P1={splitDerecho.Panel1.Height}, P2={splitDerecho.Panel2.Height}");
                        Assert.True(dgvComandas.Height >= 60,
                            $"dgvComandas aplastado (Staff) en {tamano}: Height={dgvComandas.Height}");
                        Assert.True(txtMesa.Width >= 80,
                            $"txtMesa colapsado (Staff) en {tamano}: Width={txtMesa.Width}");
                    }

                    var onFormClosed = typeof(Form).GetMethod("OnFormClosed", BindingFlags.Instance | BindingFlags.NonPublic);
                    Assert.NotNull(onFormClosed);
                    onFormClosed!.Invoke(frmRestStaff, new object[] { new FormClosedEventArgs(CloseReason.UserClosing) });
                    Assert.Equal(subsRestAntesStaff, ContarSuscriptoresEvento(appStaff.Realtime, "RestauranteActualizado"));
                    Assert.Equal(subsResAntesStaff, ContarSuscriptoresEvento(appStaff.Realtime, "ReservacionesActualizadas"));
                }

                // 3. FrmRestauranteHuespedes (Cliente): cboFiltroHabCmd oculto, resize seguro y desuscripción en Dispose() directo
                var appCliente = new HotelAppContext("http://localhost:5295");
                appCliente.IniciarSesion(new LoginResponseModel
                {
                    UsuarioId = 7,
                    ClienteId = 42,
                    Username = "huesped",
                    NombreCompleto = "Huésped Prueba",
                    Rol = "Cliente",
                    Token = "token-cliente"
                });

                int subsRestAntesCliente = ContarSuscriptoresEvento(appCliente.Realtime, "RestauranteActualizado");
                int subsResAntesCliente = ContarSuscriptoresEvento(appCliente.Realtime, "ReservacionesActualizadas");
                var frmRestCliente = new FrmRestauranteHuespedes(appCliente);
                try
                {
                    frmRestCliente.CreateControl();
                    _ = frmRestCliente.Handle;

                    Assert.Equal(subsRestAntesCliente + 1, ContarSuscriptoresEvento(appCliente.Realtime, "RestauranteActualizado"));
                    Assert.Equal(subsResAntesCliente + 1, ContarSuscriptoresEvento(appCliente.Realtime, "ReservacionesActualizadas"));

                    var cboFiltroHabCmd = EncontrarControl<ComboBox>(frmRestCliente, "cboFiltroHabCmd");
                    var splitPrincipal = EncontrarControl<SplitContainer>(frmRestCliente, "splitPrincipal");
                    var splitDerecho = EncontrarControl<SplitContainer>(frmRestCliente, "splitDerecho");
                    var dgvComandas = EncontrarControl<DataGridView>(frmRestCliente, "dgvComandas");
                    var txtMesa = EncontrarControl<TextBox>(frmRestCliente, "txtMesa");

                    Assert.False(TieneEstadoVisiblePropio(cboFiltroHabCmd));

                    foreach (var tamano in tamanos)
                    {
                        var ex = Record.Exception(() =>
                        {
                            frmRestCliente.Size = tamano;
                            frmRestCliente.PerformLayout();
                        });
                        Assert.Null(ex);
                        Assert.True(splitPrincipal.Panel1.Width > 0 && splitPrincipal.Panel2.Width > 0);
                        Assert.True(splitDerecho.Panel1.Height > 0 && splitDerecho.Panel2.Height > 0);
                        Assert.True(dgvComandas.Height >= 60,
                            $"dgvComandas aplastado (Cliente) en {tamano}: Height={dgvComandas.Height}");
                        Assert.True(txtMesa.Width >= 80,
                            $"txtMesa colapsado (Cliente) en {tamano}: Width={txtMesa.Width}");
                    }
                }
                finally
                {
                    frmRestCliente.Dispose();
                }

                Assert.Equal(subsRestAntesCliente, ContarSuscriptoresEvento(appCliente.Realtime, "RestauranteActualizado"));
                Assert.Equal(subsResAntesCliente, ContarSuscriptoresEvento(appCliente.Realtime, "ReservacionesActualizadas"));
            });
        }

        [Fact]
        public void Task5_FrmPlatillosYComandas_VerbosHttpAntiHuerfanosYCancelacionConfirmada()
        {
            EjecutarEnStaAsync(async () =>
            {
                // Parte A: FrmPlatillos (POST vs PUT platillos, POST/PUT/DELETE categorías + HTTP 409 anti-huérfanos)
                var solicitudesPlatillos = new List<(string Method, string PathAndQuery, string Body)>();
                var categorias = new List<CategoriaPlatilloModel>
                {
                    new() { Id = 1, Nombre = "Entradas", Descripcion = "Platos ligeros", Activo = true },
                    new() { Id = 2, Nombre = "Postres", Descripcion = "Dulces de la casa", Activo = true }
                };
                var platillos = new List<PlatilloModel>
                {
                    new()
                    {
                        Id = 10,
                        CategoriaId = 1,
                        CategoriaNombre = "Entradas",
                        Nombre = "Ceviche Costero",
                        Descripcion = "Corvina fresca",
                        Precio = 14.50m,
                        TiempoPreparacionMinutos = 15,
                        Disponible = true,
                        Activo = true,
                        ImagenUrl = "https://hotel.example/ceviche.jpg"
                    }
                };

                using var handlerPlatillos = new DelegateHttpMessageHandler(async (req, _) =>
                {
                    string path = req.RequestUri!.AbsolutePath;
                    string pathAndQuery = req.RequestUri.PathAndQuery;
                    string body = req.Content != null ? await req.Content.ReadAsStringAsync() : string.Empty;
                    solicitudesPlatillos.Add((req.Method.Method, pathAndQuery, body));

                    if (req.Method == HttpMethod.Get && path.EndsWith("/api/restaurante/categorias", StringComparison.OrdinalIgnoreCase))
                        return JsonResponse(categorias);

                    if (req.Method == HttpMethod.Get && path.EndsWith("/api/restaurante/platillos", StringComparison.OrdinalIgnoreCase))
                        return JsonResponse(platillos);

                    if (req.Method == HttpMethod.Post && path.EndsWith("/api/restaurante/platillos", StringComparison.OrdinalIgnoreCase))
                    {
                        var dto = JsonSerializer.Deserialize<PlatilloModel>(body, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
                        dto.Id = 11;
                        dto.CategoriaNombre = categorias.First(c => c.Id == dto.CategoriaId).Nombre;
                        platillos.Add(dto);
                        return JsonResponse(dto, HttpStatusCode.Created);
                    }

                    if (req.Method == HttpMethod.Put && path.EndsWith("/api/restaurante/platillos/10", StringComparison.OrdinalIgnoreCase))
                    {
                        var dto = JsonSerializer.Deserialize<PlatilloModel>(body, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
                        dto.Id = 10;
                        return JsonResponse(dto);
                    }

                    if (req.Method == HttpMethod.Post && path.EndsWith("/api/restaurante/categorias", StringComparison.OrdinalIgnoreCase))
                    {
                        var dto = JsonSerializer.Deserialize<CategoriaPlatilloModel>(body, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
                        dto.Id = 3;
                        categorias.Add(dto);
                        return JsonResponse(dto, HttpStatusCode.Created);
                    }

                    if (req.Method == HttpMethod.Put && path.EndsWith("/api/restaurante/categorias/2", StringComparison.OrdinalIgnoreCase))
                    {
                        var dto = JsonSerializer.Deserialize<CategoriaPlatilloModel>(body, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
                        dto.Id = 2;
                        var cat = categorias.First(c => c.Id == 2);
                        cat.Nombre = dto.Nombre;
                        cat.Descripcion = dto.Descripcion;
                        cat.Activo = dto.Activo;
                        return JsonResponse(cat);
                    }

                    if (req.Method == HttpMethod.Delete && path.EndsWith("/api/restaurante/categorias/1", StringComparison.OrdinalIgnoreCase))
                    {
                        return JsonResponse(
                            new
                            {
                                success = false,
                                error = "No se puede desactivar la categoría porque tiene 1 platillo(s) activo(s) dependiente(s).",
                                statusCode = 409
                            },
                            HttpStatusCode.Conflict);
                    }

                    if (req.Method == HttpMethod.Delete && path.EndsWith("/api/restaurante/categorias/2", StringComparison.OrdinalIgnoreCase))
                    {
                        categorias.First(c => c.Id == 2).Activo = false;
                        return JsonResponse(true);
                    }

                    return new HttpResponseMessage(HttpStatusCode.NotFound);
                });

                var appPlatillos = new HotelAppContext(new HotelApiClient("http://localhost:5295", handlerPlatillos));
                using (var frmPlatillos = new FrmPlatillos(appPlatillos))
                {
                    var avisos = new List<(string Mensaje, string Titulo, MessageBoxIcon Icono)>();
                    frmPlatillos.NotificarUsuarioOverride = (m, t, i) => avisos.Add((m, t, i));
                    frmPlatillos.ConfirmarUsuarioOverride = (_, _) => DialogResult.Yes;
                    frmPlatillos.CreateControl();
                    _ = frmPlatillos.Handle;

                    await frmPlatillos.CargarTodoAsync();

                    var cboCategoria = EncontrarControl<ComboBox>(frmPlatillos, "cboCategoria");
                    var txtNombre = EncontrarControl<TextBox>(frmPlatillos, "txtNombre");
                    var txtDescripcion = EncontrarControl<TextBox>(frmPlatillos, "txtDescripcion");
                    var numPrecio = EncontrarControl<NumericUpDown>(frmPlatillos, "numPrecio");
                    var numTiempo = EncontrarControl<NumericUpDown>(frmPlatillos, "numTiempo");
                    var txtImagenUrl = EncontrarControl<TextBox>(frmPlatillos, "txtImagenUrl");
                    var chkDisponible = EncontrarControl<CheckBox>(frmPlatillos, "chkDisponible");
                    var chkActivo = EncontrarControl<CheckBox>(frmPlatillos, "chkActivo");
                    var txtCatNombre = EncontrarControl<TextBox>(frmPlatillos, "txtCatNombre");
                    var txtCatDesc = EncontrarControl<TextBox>(frmPlatillos, "txtCatDesc");
                    var chkCatActivo = EncontrarControl<CheckBox>(frmPlatillos, "chkCatActivo");

                    // 1. Crear nuevo platillo -> POST api/restaurante/platillos
                    cboCategoria.SelectedValue = 1;
                    txtNombre.Text = "Carpaccio de Pulpo";
                    txtDescripcion.Text = "Aceite de oliva y limón";
                    numPrecio.Value = 18.75m;
                    numTiempo.Value = 12;
                    txtImagenUrl.Text = "https://hotel.example/pulpo.jpg";
                    chkDisponible.Checked = true;
                    chkActivo.Checked = true;
                    await frmPlatillos.GuardarPlatilloAsync();

                    var postPlatillo = Assert.Single(solicitudesPlatillos, s => s.Method == "POST" && s.PathAndQuery.Equals("/api/restaurante/platillos", StringComparison.OrdinalIgnoreCase));
                    Assert.Contains("Carpaccio de Pulpo", postPlatillo.Body);
                    Assert.Contains("https://hotel.example/pulpo.jpg", postPlatillo.Body);

                    // 2. Editar platillo existente -> PUT api/restaurante/platillos/10 (NO POST) con Activo e ImagenUrl
                    frmPlatillos.CargarPlatilloEnFormulario(platillos[0]);
                    txtNombre.Text = "Ceviche Costero Especial";
                    txtImagenUrl.Text = "https://hotel.example/ceviche-v2.jpg";
                    chkActivo.Checked = false;
                    await frmPlatillos.GuardarPlatilloAsync();

                    var putPlatillo = Assert.Single(solicitudesPlatillos, s => s.Method == "PUT" && s.PathAndQuery.Equals("/api/restaurante/platillos/10", StringComparison.OrdinalIgnoreCase));
                    var putPlatilloDto = JsonSerializer.Deserialize<PlatilloModel>(putPlatillo.Body, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
                    Assert.Equal(10, putPlatilloDto.Id);
                    Assert.False(putPlatilloDto.Activo);
                    Assert.Equal("https://hotel.example/ceviche-v2.jpg", putPlatilloDto.ImagenUrl);
                    Assert.Single(solicitudesPlatillos, s => s.Method == "POST" && s.PathAndQuery.Equals("/api/restaurante/platillos", StringComparison.OrdinalIgnoreCase));

                    // 3. Crear categoría -> POST api/restaurante/categorias y sincroniza cboCategoria
                    txtCatNombre.Text = "Vinos";
                    txtCatDesc.Text = "Cava seleccionada";
                    chkCatActivo.Checked = true;
                    await frmPlatillos.GuardarCategoriaAsync();

                    Assert.Single(solicitudesPlatillos, s => s.Method == "POST" && s.PathAndQuery.Equals("/api/restaurante/categorias", StringComparison.OrdinalIgnoreCase));
                    Assert.Contains(cboCategoria.Items.Cast<CategoriaPlatilloModel>(), c => c.Id == 3 && c.Nombre == "Vinos");

                    // 4. Editar categoría existente -> PUT api/restaurante/categorias/2
                    frmPlatillos.CargarCategoriaEnFormulario(categorias[1]);
                    txtCatNombre.Text = "Postres Artesanales";
                    txtCatDesc.Text = "Repostería diaria";
                    await frmPlatillos.GuardarCategoriaAsync();

                    Assert.Single(solicitudesPlatillos, s => s.Method == "PUT" && s.PathAndQuery.Equals("/api/restaurante/categorias/2", StringComparison.OrdinalIgnoreCase));

                    // 5. Desactivar categoría con platillos activos -> DELETE api/restaurante/categorias/1 y muestra HTTP 409 anti-huérfanos
                    avisos.Clear();
                    frmPlatillos.CargarCategoriaEnFormulario(categorias[0]);
                    await frmPlatillos.DesactivarCategoriaAsync();

                    Assert.Single(solicitudesPlatillos, s => s.Method == "DELETE" && s.PathAndQuery.Equals("/api/restaurante/categorias/1", StringComparison.OrdinalIgnoreCase));
                    Assert.Contains(avisos, a => a.Mensaje.Contains("platillo(s) activo(s)", StringComparison.OrdinalIgnoreCase));

                    // 6. Desactivar categoría sin platillos (200 OK) -> cboCategoria excluye la categoría inactiva
                    frmPlatillos.CargarCategoriaEnFormulario(categorias[1]);
                    await frmPlatillos.DesactivarCategoriaAsync();

                    Assert.Single(solicitudesPlatillos, s => s.Method == "DELETE" && s.PathAndQuery.Equals("/api/restaurante/categorias/2", StringComparison.OrdinalIgnoreCase));
                    Assert.DoesNotContain(cboCategoria.Items.Cast<CategoriaPlatilloModel>(), c => c.Id == 2);

                    // 7. Cargar platillo con categoría ausente reinicia SelectedIndex = -1 sin conservar la categoría anterior
                    frmPlatillos.CargarPlatilloEnFormulario(new PlatilloModel
                    {
                        Id = 999,
                        CategoriaId = 9999,
                        Nombre = "Huérfano",
                        Precio = 10m,
                        TiempoPreparacionMinutos = 5,
                        Disponible = true,
                        Activo = true
                    });
                    Assert.Equal(-1, cboCategoria.SelectedIndex);
                }

                // Parte B: FrmRestauranteHuespedes (UTC FechaHoraDeseada en POST/PUT, filtros Staff & Cliente, confirmación cancelación)
                var solicitudesRest = new List<(string Method, string PathAndQuery, string Body)>();
                int cancelacionesEnviadas = 0;
                TaskCompletionSource<string>? tcsCambioEstadia = null;
                var fechaDeseadaPedido88Utc = new DateTime(2026, 11, 27, 20, 30, 0, DateTimeKind.Utc);
                var fechaDeseadaPedido89UnspecifiedUtc = new DateTime(2026, 11, 27, 22, 15, 0, DateTimeKind.Unspecified);

                using var handlerRest = new DelegateHttpMessageHandler(async (req, _) =>
                {
                    string path = req.RequestUri!.AbsolutePath;
                    string pathAndQuery = req.RequestUri.PathAndQuery;
                    string body = req.Content != null ? await req.Content.ReadAsStringAsync() : string.Empty;
                    solicitudesRest.Add((req.Method.Method, pathAndQuery, body));

                    if (req.Method == HttpMethod.Get && path.EndsWith("/api/restaurante/categorias", StringComparison.OrdinalIgnoreCase))
                        return JsonResponse(new List<CategoriaPlatilloModel> { new() { Id = 1, Nombre = "Entradas", Activo = true } });

                    if (req.Method == HttpMethod.Get && path.EndsWith("/api/restaurante/platillos", StringComparison.OrdinalIgnoreCase))
                        return JsonResponse(new List<PlatilloModel>
                        {
                            new() { Id = 10, CategoriaId = 1, CategoriaNombre = "Entradas", Nombre = "Ceviche", Precio = 15m, TiempoPreparacionMinutos = 10, Disponible = true, Activo = true }
                        });

                    if (req.Method == HttpMethod.Get && path.EndsWith("/api/habitaciones", StringComparison.OrdinalIgnoreCase))
                        return JsonResponse(new List<HabitacionModel>
                        {
                            new() { Id = 7, Numero = "305", TipoHabitacionNombre = "Suite", Activa = true }
                        });

                    if (req.Method == HttpMethod.Get && path.EndsWith("/api/reservaciones", StringComparison.OrdinalIgnoreCase))
                        return JsonResponse(new List<ReservacionModel>
                        {
                            new() { Id = 50, Codigo = "RES-050", ClienteId = 42, ClienteNombreCompleto = "Ana Morales", HabitacionId = 7, HabitacionNumero = "305", Estado = "EnCurso" },
                            new() { Id = 60, Codigo = "RES-060", ClienteId = 42, ClienteNombreCompleto = "Ana Morales", HabitacionId = 8, HabitacionNumero = "306", Estado = "EnCurso" }
                        });

                    if (req.Method == HttpMethod.Get && path.EndsWith("/api/restaurante/pedidos", StringComparison.OrdinalIgnoreCase))
                    {
                        if (pathAndQuery.Contains("reservacionId=60", StringComparison.OrdinalIgnoreCase))
                            tcsCambioEstadia?.TrySetResult(pathAndQuery);

                        return JsonResponse(new List<PedidoRestauranteModel>
                        {
                            new()
                            {
                                Id = 88,
                                ReservacionId = 50,
                                HabitacionNumero = "305",
                                ClienteNombre = "Ana Morales",
                                FechaPedido = DateTime.UtcNow,
                                FechaHoraDeseada = fechaDeseadaPedido88Utc,
                                EstadoPedido = "Recibido",
                                EsRoomService = true,
                                Subtotal = 15m,
                                RecargoServicio = 1.50m,
                                Total = 16.50m,
                                Detalles = new List<DetallePedidoModel>
                                {
                                    new() { Id = 1, PedidoId = 88, PlatilloId = 10, PlatilloNombre = "Ceviche", Cantidad = 1, PrecioUnitario = 15m, Subtotal = 15m }
                                }
                            },
                            new()
                            {
                                Id = 89,
                                ReservacionId = 50,
                                HabitacionNumero = "305",
                                ClienteNombre = "Ana Morales",
                                FechaPedido = DateTime.UtcNow,
                                FechaHoraDeseada = fechaDeseadaPedido89UnspecifiedUtc,
                                EstadoPedido = "Recibido",
                                EsRoomService = false,
                                NumeroMesa = "M2",
                                Subtotal = 15m,
                                RecargoServicio = 0m,
                                Total = 15m,
                                Detalles = new List<DetallePedidoModel>
                                {
                                    new() { Id = 2, PedidoId = 89, PlatilloId = 10, PlatilloNombre = "Ceviche", Cantidad = 1, PrecioUnitario = 15m, Subtotal = 15m }
                                }
                            }
                        });
                    }

                    if (req.Method == HttpMethod.Post && path.EndsWith("/api/restaurante/pedidos", StringComparison.OrdinalIgnoreCase))
                        return JsonResponse(new PedidoRestauranteModel { Id = 89, ReservacionId = 50, EstadoPedido = "Recibido" }, HttpStatusCode.Created);

                    if (req.Method == HttpMethod.Put && path.EndsWith("/api/restaurante/pedidos/88", StringComparison.OrdinalIgnoreCase))
                        return JsonResponse(new PedidoRestauranteModel { Id = 88, ReservacionId = 50, EstadoPedido = "Recibido" });

                    if (req.Method == HttpMethod.Post && path.EndsWith("/api/restaurante/pedidos/88/cancelar", StringComparison.OrdinalIgnoreCase))
                    {
                        Interlocked.Increment(ref cancelacionesEnviadas);
                        return JsonResponse(new PedidoRestauranteModel { Id = 88, ReservacionId = 50, EstadoPedido = "Cancelado" });
                    }

                    return new HttpResponseMessage(HttpStatusCode.NotFound);
                });

                // B1: Sesión Staff
                var appRestStaff = new HotelAppContext(new HotelApiClient("http://localhost:5295", handlerRest));
                appRestStaff.IniciarSesion(new LoginResponseModel
                {
                    UsuarioId = 1,
                    Username = "recepcion",
                    NombreCompleto = "Recepción Prueba",
                    Rol = "Recepcionista",
                    Token = "token-staff"
                });

                using (var frmRest = new FrmRestauranteHuespedes(appRestStaff))
                {
                    DialogResult respuestaConfirmacion = DialogResult.No;
                    frmRest.NotificarUsuarioOverride = (_, _, _) => { };
                    frmRest.ConfirmarUsuarioOverride = (_, _) => respuestaConfirmacion;
                    frmRest.CreateControl();
                    _ = frmRest.Handle;

                    await frmRest.CargarDatosAsync();

                    var dtpFechaHoraDeseada = EncontrarControl<DateTimePicker>(frmRest, "dtpFechaHoraDeseada");
                    var cboFiltroEstadoCmd = EncontrarControl<ComboBox>(frmRest, "cboFiltroEstadoCmd");
                    var dtpCmdDesde = EncontrarControl<DateTimePicker>(frmRest, "dtpCmdDesde");
                    var dtpCmdHasta = EncontrarControl<DateTimePicker>(frmRest, "dtpCmdHasta");
                    var cboFiltroHabCmd = EncontrarControl<ComboBox>(frmRest, "cboFiltroHabCmd");

                    // 1. Crear pedido -> envía FechaHoraDeseada en UTC (con sufijo Z)
                    var fechaLocalDeseada = new DateTime(2026, 11, 28, 13, 45, 0, DateTimeKind.Local);
                    dtpFechaHoraDeseada.Value = fechaLocalDeseada;
                    frmRest.AgregarAlCarrito(new PlatilloModel { Id = 10, Nombre = "Ceviche", Precio = 15m });
                    await frmRest.EnviarPedidoAsync();

                    var postPedido = Assert.Single(solicitudesRest, s => s.Method == "POST" && s.PathAndQuery.Equals("/api/restaurante/pedidos", StringComparison.OrdinalIgnoreCase));
                    using (var docPost = JsonDocument.Parse(postPedido.Body))
                    {
                        string fechaRaw = docPost.RootElement.EnumerateObject()
                            .Single(p => p.Name.Equals("FechaHoraDeseada", StringComparison.OrdinalIgnoreCase))
                            .Value.GetString()!;
                        Assert.EndsWith("Z", fechaRaw, StringComparison.OrdinalIgnoreCase);
                        var parsed = DateTime.Parse(fechaRaw, null, System.Globalization.DateTimeStyles.RoundtripKind);
                        Assert.Equal(DateTimeKind.Utc, parsed.Kind);
                        Assert.Equal(fechaLocalDeseada.ToUniversalTime(), parsed);
                    }

                    // 2. Modificar pedido existente -> restaura FechaHoraDeseada local (UTC y Unspecified EF) y envía PUT en UTC
                    var dgvComandasStaff = EncontrarControl<DataGridView>(frmRest, "dgvComandas");

                    // 2a. Pedido #89 con DateTimeKind.Unspecified (estilo EF UTC) restaura hora local equivalente
                    dgvComandasStaff.CurrentCell = dgvComandasStaff.Rows[1].Cells[0];
                    frmRest.EditarComandaSeleccionada();
                    Assert.Equal(
                        DateTime.SpecifyKind(fechaDeseadaPedido89UnspecifiedUtc, DateTimeKind.Utc).ToLocalTime(),
                        dtpFechaHoraDeseada.Value);

                    // 2b. Pedido #88 con DateTimeKind.Utc restaura hora local equivalente antes de modificar
                    dgvComandasStaff.CurrentCell = dgvComandasStaff.Rows[0].Cells[0];
                    frmRest.EditarComandaSeleccionada();
                    Assert.Equal(fechaDeseadaPedido88Utc.ToLocalTime(), dtpFechaHoraDeseada.Value);

                    var fechaLocalMod = new DateTime(2026, 11, 28, 18, 15, 0, DateTimeKind.Local);
                    dtpFechaHoraDeseada.Value = fechaLocalMod;
                    await frmRest.EnviarPedidoAsync();

                    var putPedido = Assert.Single(solicitudesRest, s => s.Method == "PUT" && s.PathAndQuery.Equals("/api/restaurante/pedidos/88", StringComparison.OrdinalIgnoreCase));
                    using (var docPut = JsonDocument.Parse(putPedido.Body))
                    {
                        string fechaRaw = docPut.RootElement.EnumerateObject()
                            .Single(p => p.Name.Equals("FechaHoraDeseada", StringComparison.OrdinalIgnoreCase))
                            .Value.GetString()!;
                        Assert.EndsWith("Z", fechaRaw, StringComparison.OrdinalIgnoreCase);
                        var parsed = DateTime.Parse(fechaRaw, null, System.Globalization.DateTimeStyles.RoundtripKind);
                        Assert.Equal(DateTimeKind.Utc, parsed.Kind);
                        Assert.Equal(fechaLocalMod.ToUniversalTime(), parsed);
                    }

                    // 3. Filtros de comandas Staff: estado, desde, hasta y habitacionId
                    solicitudesRest.Clear();
                    cboFiltroEstadoCmd.SelectedItem = "EnCocina";
                    dtpCmdDesde.Checked = true;
                    dtpCmdDesde.Value = new DateTime(2026, 11, 20);
                    dtpCmdHasta.Checked = true;
                    dtpCmdHasta.Value = new DateTime(2026, 11, 27);
                    cboFiltroHabCmd.SelectedValue = 7;
                    await frmRest.CargarComandasAsync();

                    var getStaff = Assert.Single(solicitudesRest, s => s.Method == "GET" && s.PathAndQuery.StartsWith("/api/restaurante/pedidos", StringComparison.OrdinalIgnoreCase));
                    Assert.Contains("estado=EnCocina", getStaff.PathAndQuery);
                    Assert.Contains("desde=2026-11-20", getStaff.PathAndQuery);
                    Assert.Contains("hasta=2026-11-27", getStaff.PathAndQuery);
                    Assert.Contains("habitacionId=7", getStaff.PathAndQuery);

                    // 3b. Validación de rango de fechas invertido (hasta < desde) no consulta la API
                    solicitudesRest.Clear();
                    dtpCmdDesde.Value = new DateTime(2026, 11, 28);
                    dtpCmdHasta.Value = new DateTime(2026, 11, 20);
                    await frmRest.CargarComandasAsync();
                    Assert.Empty(solicitudesRest);
                    dtpCmdDesde.Checked = false;
                    dtpCmdHasta.Checked = false;

                    // 4. Cancelar pedido: DialogResult.No -> 0 llamadas; DialogResult.Yes -> 1 llamada POST .../88/cancelar
                    respuestaConfirmacion = DialogResult.No;
                    await frmRest.CancelarComandaSeleccionadaAsync();
                    Assert.Equal(0, cancelacionesEnviadas);

                    respuestaConfirmacion = DialogResult.Yes;
                    await frmRest.CancelarComandaSeleccionadaAsync();
                    Assert.Equal(1, cancelacionesEnviadas);
                }

                // B2: Sesión Cliente -> filtros envían clienteId y NO habitacionId
                var appRestCliente = new HotelAppContext(new HotelApiClient("http://localhost:5295", handlerRest));
                appRestCliente.IniciarSesion(new LoginResponseModel
                {
                    UsuarioId = 7,
                    ClienteId = 42,
                    Username = "huesped",
                    NombreCompleto = "Ana Morales",
                    Rol = "Cliente",
                    Token = "token-cliente"
                });

                using (var frmRestCliente = new FrmRestauranteHuespedes(appRestCliente))
                {
                    frmRestCliente.NotificarUsuarioOverride = (_, _, _) => { };
                    frmRestCliente.CreateControl();
                    _ = frmRestCliente.Handle;

                    await frmRestCliente.CargarDatosAsync();

                    var cboFiltroEstadoCmd = EncontrarControl<ComboBox>(frmRestCliente, "cboFiltroEstadoCmd");
                    var dtpCmdDesde = EncontrarControl<DateTimePicker>(frmRestCliente, "dtpCmdDesde");
                    var dtpCmdHasta = EncontrarControl<DateTimePicker>(frmRestCliente, "dtpCmdHasta");

                    solicitudesRest.Clear();
                    cboFiltroEstadoCmd.SelectedItem = "Recibido";
                    dtpCmdDesde.Checked = true;
                    dtpCmdDesde.Value = new DateTime(2026, 11, 22);
                    dtpCmdHasta.Checked = true;
                    dtpCmdHasta.Value = new DateTime(2026, 11, 27);
                    await frmRestCliente.CargarComandasAsync();

                    var getCliente = Assert.Single(solicitudesRest, s => s.Method == "GET" && s.PathAndQuery.StartsWith("/api/restaurante/pedidos", StringComparison.OrdinalIgnoreCase));
                    Assert.Contains("clienteId=42", getCliente.PathAndQuery);
                    Assert.Contains("estado=Recibido", getCliente.PathAndQuery);
                    Assert.Contains("desde=2026-11-22", getCliente.PathAndQuery);
                    Assert.Contains("hasta=2026-11-27", getCliente.PathAndQuery);
                    Assert.DoesNotContain("habitacionId=", getCliente.PathAndQuery);

                    // Cambiar estadía activa en cboEstadiaActiva recarga comandas automáticamente con la nueva reservación
                    var cboEstadiaActiva = EncontrarControl<ComboBox>(frmRestCliente, "cboEstadiaActiva");
                    tcsCambioEstadia = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
                    cboEstadiaActiva.SelectedValue = 60;
                    string queryCambioEstadia = await tcsCambioEstadia.Task.WaitAsync(TimeSpan.FromSeconds(5));
                    Assert.Contains("reservacionId=60", queryCambioEstadia);
                    Assert.Contains("clienteId=42", queryCambioEstadia);
                    Assert.DoesNotContain("habitacionId=", queryCambioEstadia);
                }

                // B3: Transiciones Room Service vs Mesa + descarte de refresco lento obsoleto (_versionComandas)
                var tcsLentaComandas = new TaskCompletionSource<HttpResponseMessage>(TaskCreationOptions.RunContinuationsAsynchronously);
                var tcsComandasEnVuelo = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                int llamadasComandas = 0;

                using var handlerTransiciones = new DelegateHttpMessageHandler(async (req, _) =>
                {
                    if (req.Method == HttpMethod.Get && req.RequestUri!.AbsolutePath.EndsWith("/api/restaurante/pedidos", StringComparison.OrdinalIgnoreCase))
                    {
                        int n = Interlocked.Increment(ref llamadasComandas);
                        if (n == 1)
                        {
                            tcsComandasEnVuelo.TrySetResult(true);
                            return await tcsLentaComandas.Task;
                        }

                        return JsonResponse(new List<PedidoRestauranteModel>
                        {
                            new() { Id = 201, ReservacionId = 50, EstadoPedido = "EnCocina", EsRoomService = false, NumeroMesa = "M4", Total = 25m },
                            new() { Id = 202, ReservacionId = 50, EstadoPedido = "EnCocina", EsRoomService = true, Total = 33m }
                        });
                    }

                    return new HttpResponseMessage(HttpStatusCode.NotFound);
                });

                var appTrans = new HotelAppContext(new HotelApiClient("http://localhost:5295", handlerTransiciones));
                appTrans.IniciarSesion(new LoginResponseModel
                {
                    UsuarioId = 1,
                    Username = "admin",
                    NombreCompleto = "Admin",
                    Rol = "Administrador",
                    Token = "token-staff"
                });

                using (var frmTrans = new FrmRestauranteHuespedes(appTrans))
                {
                    var avisosTrans = new List<string>();
                    frmTrans.NotificarUsuarioOverride = (m, _, _) => avisosTrans.Add(m);
                    frmTrans.CreateControl();
                    _ = frmTrans.Handle;

                    var dgvComandas = EncontrarControl<DataGridView>(frmTrans, "dgvComandas");
                    var btnCamino = EncontrarControl<Button>(frmTrans, "btnCamino");
                    var btnEntregado = EncontrarControl<Button>(frmTrans, "btnEntregado");

                    // Lanzar refresco lento en segundo plano, luego consulta explícita más nueva
                    Task refrescoLento = frmTrans.CargarComandasAsync(mostrarErrores: false, desdeTiempoReal: true);
                    await tcsComandasEnVuelo.Task;

                    await frmTrans.CargarComandasAsync(mostrarErrores: true);
                    Assert.Equal(2, dgvComandas.Rows.Count);

                    // Respuesta obsoleta llega después y NO debe sobrescribir la grilla actual
                    tcsLentaComandas.TrySetResult(JsonResponse(new List<PedidoRestauranteModel>
                    {
                        new() { Id = 999, ReservacionId = 1, EstadoPedido = "Cancelado", Total = 1m }
                    }));
                    await refrescoLento;

                    Assert.Equal(2, dgvComandas.Rows.Count);
                    Assert.Equal(201, Assert.IsType<PedidoRestauranteModel>(dgvComandas.Rows[0].DataBoundItem).Id);

                    // Mesa en estado EnCocina: EnCamino deshabilitado y bloqueado; Entregado habilitado
                    dgvComandas.CurrentCell = dgvComandas.Rows[0].Cells[0];
                    Assert.False(btnCamino.Enabled);
                    Assert.True(btnEntregado.Enabled);
                    await frmTrans.AvanzarComandaAsync("EnCamino");
                    Assert.Contains(avisosTrans, m => m.Contains("Room Service", StringComparison.OrdinalIgnoreCase));

                    // Room Service en estado EnCocina: EnCamino habilitado; Entregado deshabilitado y bloqueado
                    avisosTrans.Clear();
                    dgvComandas.CurrentCell = dgvComandas.Rows[1].Cells[0];
                    Assert.True(btnCamino.Enabled);
                    Assert.False(btnEntregado.Enabled);
                    await frmTrans.AvanzarComandaAsync("Entregado");
                    Assert.Contains(avisosTrans, m => m.Contains("En camino", StringComparison.OrdinalIgnoreCase));
                }
            });
        }

        [Fact]
        public void Task6_FrmReportesOcupacion_Carga6ReportesRedimensionaYDibujaGraficoPorPestana()
        {
            EjecutarEnStaAsync(async () =>
            {
                var solicitudes = new List<string>();
                using var handler = new DelegateHttpMessageHandler((req, _) =>
                {
                    string pathAndQuery = req.RequestUri!.PathAndQuery;
                    lock (solicitudes)
                    {
                        solicitudes.Add(pathAndQuery);
                    }

                    string path = req.RequestUri.AbsolutePath;
                    if (path.EndsWith("/api/reportes/ocupacion-periodo", StringComparison.OrdinalIgnoreCase))
                    {
                        var periodo = new ReporteOcupacionPeriodoModel
                        {
                            FechaInicio = new DateOnly(2026, 11, 1),
                            FechaFin = new DateOnly(2026, 11, 25),
                            DiasPeriodo = 25,
                            TotalHabitaciones = 12,
                            HabitacionesActivas = 11,
                            HabitacionesFueraDeServicio = 1,
                            HabitacionesOperativas = 10,
                            NochesOcupadas = 140,
                            NochesReservadas = 45,
                            NochesLibres = 65,
                            NochesFueraDeServicio = 25,
                            NochesDisponiblesTotales = 250,
                            PorcentajeOcupacionPeriodo = 56.0m,
                            PorcentajeCompromisoPeriodo = 74.0m,
                            ResumenPorDia = Enumerable.Range(0, 25).Select(i => new OcupacionDiaResumenModel
                            {
                                Fecha = new DateOnly(2026, 11, 1).AddDays(i),
                                Ocupadas = 4 + (i % 4),
                                Reservadas = 1 + (i % 3),
                                Disponibles = 3,
                                FueraDeServicio = 1
                            }).ToList(),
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
                                    NochesOcupadas = 18,
                                    NochesReservadas = 4,
                                    NochesDisponibles = 3,
                                    NochesFueraDeServicio = 0,
                                    PorcentajeOcupacion = 72.0m
                                },
                                new()
                                {
                                    HabitacionId = 2,
                                    Numero = "204",
                                    Piso = 2,
                                    TipoHabitacion = "Junior Suite",
                                    EstadoOperativoActual = "Disponible",
                                    Activa = true,
                                    NochesOcupadas = 10,
                                    NochesReservadas = 5,
                                    NochesDisponibles = 10,
                                    NochesFueraDeServicio = 0,
                                    PorcentajeOcupacion = 40.0m
                                }
                            }
                        };
                        return Task.FromResult(JsonResponse(periodo));
                    }

                    if (path.Contains("/api/reportes/ocupacion-mensual/", StringComparison.OrdinalIgnoreCase))
                    {
                        var mensual = Enumerable.Range(1, 12).Select(m => new ResumenMensualOcupacionModel
                        {
                            Anio = 2026,
                            Mes = m,
                            MesNombre = new DateTime(2026, m, 1).ToString("MMMM"),
                            CantidadReservaciones = 5 + m,
                            TotalFacturado = 1200m + m * 350m
                        }).ToList();
                        return Task.FromResult(JsonResponse(mensual));
                    }

                    if (path.EndsWith("/api/reportes/ingresos", StringComparison.OrdinalIgnoreCase))
                    {
                        var ingresos = new ReporteIngresosModel
                        {
                            FechaInicio = new DateOnly(2026, 11, 1),
                            FechaFin = new DateOnly(2026, 11, 25),
                            TotalPagosRecibidos = 6200m,
                            TotalHospedajeProyectado = 7100m,
                            TotalConsumosRestaurante = 890m,
                            CantidadTransacciones = 2,
                            DetallePagos = new List<PagoModel>
                            {
                                new()
                                {
                                    Id = 1,
                                    ReservacionId = 10,
                                    CodigoReservacion = "RES-2026-0010",
                                    Monto = 3200m,
                                    MetodoPago = "TarjetaCredito",
                                    FechaPago = new DateTime(2026, 11, 5, 16, 0, 0, DateTimeKind.Utc),
                                    TipoComprobante = "Factura",
                                    NumeroComprobante = "FAC-2026-0010"
                                },
                                new()
                                {
                                    Id = 2,
                                    ReservacionId = 11,
                                    CodigoReservacion = "RES-2026-0011",
                                    Monto = 3000m,
                                    MetodoPago = "TransferenciaBancaria",
                                    FechaPago = new DateTime(2026, 11, 14, 19, 30, 0, DateTimeKind.Utc),
                                    TipoComprobante = "Recibo",
                                    NumeroComprobante = "REC-2026-0011"
                                }
                            }
                        };
                        return Task.FromResult(JsonResponse(ingresos));
                    }

                    if (path.EndsWith("/api/reportes/platillos-top", StringComparison.OrdinalIgnoreCase))
                    {
                        var platillos = new List<PlatilloMasSolicitadoModel>
                        {
                            new() { PlatilloId = 1, Nombre = "Ceviche Guanacasteco", Categoria = "Entradas", CantidadTotalSolicitada = 32, MontoTotalGenerado = 576m },
                            new() { PlatilloId = 2, Nombre = "Casado Tico Premium", Categoria = "Platos Fuertes", CantidadTotalSolicitada = 24, MontoTotalGenerado = 576m }
                        };
                        return Task.FromResult(JsonResponse(platillos));
                    }

                    if (path.EndsWith("/api/reservaciones", StringComparison.OrdinalIgnoreCase))
                    {
                        var reservas = new List<ReservacionModel>
                        {
                            new()
                            {
                                Id = 10,
                                Codigo = "RES-2026-0010",
                                ClienteNombreCompleto = "Sofía Méndez",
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
                                ClienteNombreCompleto = "Carlos Mora",
                                HabitacionNumero = "204",
                                TipoHabitacionNombre = "Junior Suite",
                                FechaInicio = new DateOnly(2026, 11, 5),
                                FechaFin = new DateOnly(2026, 11, 8),
                                Estado = "Confirmada",
                                CantidadHuespedes = 2,
                                CostoTotal = 750m,
                                TotalPagado = 750m,
                                SaldoPendiente = 0m
                            }
                        };
                        return Task.FromResult(JsonResponse(reservas));
                    }

                    if (path.EndsWith("/api/restaurante/pedidos", StringComparison.OrdinalIgnoreCase))
                    {
                        var pedidos = new List<PedidoRestauranteModel>
                        {
                            new()
                            {
                                Id = 51,
                                ReservacionId = 10,
                                CodigoReservacion = "RES-2026-0010",
                                HabitacionNumero = "101",
                                ClienteNombre = "Sofía Méndez",
                                FechaPedido = new DateTime(2026, 11, 2, 18, 0, 0, DateTimeKind.Utc),
                                FechaHoraDeseada = new DateTime(2026, 11, 2, 18, 30, 0, DateTimeKind.Utc),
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
                                ClienteNombre = "Carlos Mora",
                                FechaPedido = new DateTime(2026, 11, 6, 13, 0, 0, DateTimeKind.Utc),
                                FechaHoraDeseada = new DateTime(2026, 11, 6, 13, 20, 0, DateTimeKind.Utc),
                                EsRoomService = false,
                                NumeroMesa = "M-04",
                                EstadoPedido = "EnCocina",
                                Subtotal = 42m,
                                RecargoServicio = 0m,
                                Total = 42m
                            }
                        };
                        return Task.FromResult(JsonResponse(pedidos));
                    }

                    return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));
                });

                var app = new HotelAppContext(new HotelApiClient("http://localhost:5295", handler));
                using var frm = new FrmReportesOcupacion(app);
                var avisos = new List<string>();
                frm.NotificarUsuarioOverride = (msg, _, _) => avisos.Add(msg);

                frm.CreateControl();
                _ = frm.Handle;

                var tabReportes = EncontrarControl<TabControl>(frm, "tabReportes");
                var pnlGrafico = EncontrarControl<Panel>(frm, "pnlGrafico");
                var flpFiltros = EncontrarControl<FlowLayoutPanel>(frm, "flpFiltros");
                var dtpInicio = EncontrarControl<DateTimePicker>(frm, "dtpInicio");
                var dtpFin = EncontrarControl<DateTimePicker>(frm, "dtpFin");
                var numAnio = EncontrarControl<NumericUpDown>(frm, "numAnio");
                var cboEstadoReserva = EncontrarControl<ComboBox>(frm, "cboEstadoReserva");
                var cboEstadoPedido = EncontrarControl<ComboBox>(frm, "cboEstadoPedido");

                var dgvOcupacionDia = EncontrarControl<DataGridView>(frm, "dgvOcupacionDia");
                var dgvOcupacionHab = EncontrarControl<DataGridView>(frm, "dgvOcupacionHab");
                var dgvMensual = EncontrarControl<DataGridView>(frm, "dgvMensual");
                var dgvIngresos = EncontrarControl<DataGridView>(frm, "dgvIngresos");
                var dgvPlatillosTop = EncontrarControl<DataGridView>(frm, "dgvPlatillosTop");
                var dgvReservacionesRep = EncontrarControl<DataGridView>(frm, "dgvReservacionesRep");
                var dgvPedidosRep = EncontrarControl<DataGridView>(frm, "dgvPedidosRep");

                Assert.Equal(6, tabReportes.TabPages.Count);

                // Verificar acentos en encabezados clave
                Assert.Equal("Año", dgvMensual.Columns["Anio"]!.HeaderText);
                Assert.Equal("Método", dgvIngresos.Columns["MetodoPago"]!.HeaderText);
                Assert.Equal("Categoría", dgvPlatillosTop.Columns["Categoria"]!.HeaderText);

                // Configurar filtros y ejecutar carga de los 6 reportes
                dtpInicio.Value = new DateTime(2026, 11, 1);
                dtpFin.Value = new DateTime(2026, 11, 25);
                numAnio.Value = 2026;
                cboEstadoReserva.SelectedItem = "Confirmada";
                cboEstadoPedido.SelectedItem = "EnCocina";

                await frm.CargarReportesAsync();
                Assert.Empty(avisos);

                // Verificar que todos los endpoints recibieron los filtros correctos
                Assert.Contains(solicitudes, s =>
                    s.StartsWith("/api/reportes/ocupacion-periodo", StringComparison.OrdinalIgnoreCase) &&
                    s.Contains("fechaInicio=2026-11-01") &&
                    s.Contains("fechaFin=2026-11-25"));
                Assert.Contains(solicitudes, s =>
                    s.Equals("/api/reportes/ocupacion-mensual/2026", StringComparison.OrdinalIgnoreCase));
                Assert.Contains(solicitudes, s =>
                    s.StartsWith("/api/reportes/ingresos", StringComparison.OrdinalIgnoreCase) &&
                    s.Contains("fechaInicio=2026-11-01") &&
                    s.Contains("fechaFin=2026-11-25"));
                Assert.Contains(solicitudes, s =>
                    s.StartsWith("/api/reportes/platillos-top", StringComparison.OrdinalIgnoreCase) &&
                    s.Contains("fechaInicio=2026-11-01") &&
                    s.Contains("fechaFin=2026-11-25"));
                Assert.Contains(solicitudes, s =>
                    s.StartsWith("/api/reservaciones", StringComparison.OrdinalIgnoreCase) &&
                    s.Contains("estado=Confirmada") &&
                    s.Contains("desde=2026-11-01") &&
                    s.Contains("hasta=2026-11-25"));
                Assert.Contains(solicitudes, s =>
                    s.StartsWith("/api/restaurante/pedidos", StringComparison.OrdinalIgnoreCase) &&
                    s.Contains("estado=EnCocina") &&
                    s.Contains("desde=2026-11-01") &&
                    s.Contains("hasta=2026-11-25"));

                // Verificar filas pobladas en las 6 pestañas
                Assert.Equal(25, dgvOcupacionDia.Rows.Count);
                Assert.Equal(2, dgvOcupacionHab.Rows.Count);
                Assert.Equal(12, dgvMensual.Rows.Count);
                Assert.Equal(2, dgvIngresos.Rows.Count);
                Assert.Equal(2, dgvPlatillosTop.Rows.Count);
                Assert.Equal(2, dgvReservacionesRep.Rows.Count);
                Assert.Equal(2, dgvPedidosRep.Rows.Count);

                // Verificar formateo legible en grillas de ingresos y pedidos
                Assert.Equal("Tarjeta de crédito", dgvIngresos.Rows[0].Cells["MetodoPago"].FormattedValue?.ToString());
                Assert.Equal("Room Service", dgvPedidosRep.Rows[0].Cells["EsRoomService"].FormattedValue?.ToString());
                Assert.Equal("Mesa M-04", dgvPedidosRep.Rows[1].Cells["EsRoomService"].FormattedValue?.ToString());

                var pnlContenido = EncontrarControl<Panel>(frm, "pnlContenido");

                // Redimensionar a compacto, mediano, amplio y Full HD y dibujar gráfico en cada pestaña
                Size[] tamanos = { new(760, 520), new(1100, 700), new(1600, 960), new(1920, 1080) };
                foreach (var tamano in tamanos)
                {
                    frm.ClientSize = tamano;
                    frm.PerformLayout();
                    flpFiltros.PerformLayout();

                    Assert.True(pnlContenido.Top >= flpFiltros.Bottom, $"pnlContenido.Top={pnlContenido.Top} < flpFiltros.Bottom={flpFiltros.Bottom} en {tamano}");
                    foreach (Control ctrlFiltro in flpFiltros.Controls)
                    {
                        Assert.True(ctrlFiltro.Right <= frm.ClientSize.Width, $"Filtro '{ctrlFiltro.Name}' desbordado ({ctrlFiltro.Right} > {frm.ClientSize.Width}) en {tamano}");
                    }

                    if (tamano.Width == 760)
                    {
                        Assert.True(
                            tabReportes.ItemSize.Width * 6 <= tabReportes.ClientSize.Width + 12,
                            $"6 pestañas ({tabReportes.ItemSize.Width * 6}) exceden tabReportes.ClientSize.Width ({tabReportes.ClientSize.Width}) en {tamano}");
                    }

                    Assert.True(tabReportes.Width >= 600, $"tabReportes.Width={tabReportes.Width} en {tamano}");
                    Assert.True(tabReportes.Height >= 150, $"tabReportes.Height={tabReportes.Height} en {tamano}");
                    Assert.True(pnlGrafico.Width >= 600, $"pnlGrafico.Width={pnlGrafico.Width} en {tamano}");
                    Assert.True(pnlGrafico.Height >= 120, $"pnlGrafico.Height={pnlGrafico.Height} en {tamano}");

                    for (int tabIdx = 0; tabIdx < tabReportes.TabPages.Count; tabIdx++)
                    {
                        tabReportes.SelectedIndex = tabIdx;
                        tabReportes.PerformLayout();

                        if (tabIdx == 0)
                        {
                            Assert.True(dgvOcupacionDia.Width >= 180, $"dgvOcupacionDia.Width={dgvOcupacionDia.Width} en {tamano}");
                            Assert.True(dgvOcupacionHab.Width >= 240, $"dgvOcupacionHab.Width={dgvOcupacionHab.Width} en {tamano}");
                            Assert.True(dgvOcupacionDia.Height >= 100, $"dgvOcupacionDia.Height={dgvOcupacionDia.Height} en {tamano}");
                        }

                        using var bmp = new Bitmap(Math.Max(1, pnlGrafico.Width), Math.Max(1, pnlGrafico.Height));
                        var exPaint = Record.Exception(() => pnlGrafico.DrawToBitmap(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height)));
                        Assert.Null(exPaint);
                    }
                }
            });
        }

        [Fact]
        public void Task6_FrmReportesOcupacion_ValidaFechasSuperficieErroresYGraficoVacioNoFalla()
        {
            EjecutarEnStaAsync(async () =>
            {
                int llamadas = 0;
                using var handler = new DelegateHttpMessageHandler((req, _) =>
                {
                    Interlocked.Increment(ref llamadas);
                    if (req.RequestUri!.AbsolutePath.EndsWith("/api/reportes/ingresos", StringComparison.OrdinalIgnoreCase))
                    {
                        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.InternalServerError)
                        {
                            Content = new StringContent("{\"success\":false,\"error\":\"Error simulado en ingresos\"}", Encoding.UTF8, "application/json")
                        });
                    }

                    if (req.RequestUri.AbsolutePath.EndsWith("/api/reportes/ocupacion-periodo", StringComparison.OrdinalIgnoreCase))
                        return Task.FromResult(JsonResponse(new ReporteOcupacionPeriodoModel()));
                    if (req.RequestUri.AbsolutePath.Contains("/api/reportes/ocupacion-mensual/", StringComparison.OrdinalIgnoreCase))
                        return Task.FromResult(JsonResponse(new List<ResumenMensualOcupacionModel>()));
                    if (req.RequestUri.AbsolutePath.EndsWith("/api/reportes/platillos-top", StringComparison.OrdinalIgnoreCase))
                        return Task.FromResult(JsonResponse(new List<PlatilloMasSolicitadoModel>()));
                    if (req.RequestUri.AbsolutePath.EndsWith("/api/reservaciones", StringComparison.OrdinalIgnoreCase))
                        return Task.FromResult(JsonResponse(new List<ReservacionModel>()));
                    if (req.RequestUri.AbsolutePath.EndsWith("/api/restaurante/pedidos", StringComparison.OrdinalIgnoreCase))
                        return Task.FromResult(JsonResponse(new List<PedidoRestauranteModel>()));

                    return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));
                });

                var app = new HotelAppContext(new HotelApiClient("http://localhost:5295", handler));
                using var frm = new FrmReportesOcupacion(app);
                var avisos = new List<string>();
                frm.NotificarUsuarioOverride = (msg, _, _) => avisos.Add(msg);

                frm.CreateControl();
                _ = frm.Handle;
                frm.ClientSize = new Size(760, 520);

                var tabReportes = EncontrarControl<TabControl>(frm, "tabReportes");
                var pnlGrafico = EncontrarControl<Panel>(frm, "pnlGrafico");
                var dtpInicio = EncontrarControl<DateTimePicker>(frm, "dtpInicio");
                var dtpFin = EncontrarControl<DateTimePicker>(frm, "dtpFin");

                // 1. Gráfico con datasets vacíos no lanza excepciones en ninguna pestaña
                for (int i = 0; i < tabReportes.TabPages.Count; i++)
                {
                    tabReportes.SelectedIndex = i;
                    using var bmp = new Bitmap(Math.Max(1, pnlGrafico.Width), Math.Max(1, pnlGrafico.Height));
                    Assert.Null(Record.Exception(() => pnlGrafico.DrawToBitmap(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height))));
                }

                // 2. Rango de fechas inválido bloquea llamadas API y avisa al usuario
                dtpInicio.Value = new DateTime(2026, 11, 25);
                dtpFin.Value = new DateTime(2026, 11, 10);
                await frm.CargarReportesAsync();
                Assert.Equal(0, llamadas);
                Assert.NotEmpty(avisos);

                // 3. Error parcial de API se reporta al usuario (no se silencia)
                avisos.Clear();
                dtpInicio.Value = new DateTime(2026, 11, 1);
                dtpFin.Value = new DateTime(2026, 11, 25);
                await frm.CargarReportesAsync();
                Assert.Equal(6, llamadas);
                Assert.Contains(avisos, a => a.Contains("Error simulado en ingresos", StringComparison.OrdinalIgnoreCase));

                // 4. Respuesta obsoleta de una carga anterior NO sobrescribe la carga más reciente (_versionCarga)
                var tcsLento = new TaskCompletionSource<HttpResponseMessage>(TaskCreationOptions.RunContinuationsAsynchronously);
                var tcsEnVuelo = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                int conteoMensual = 0;

                using var handlerConcurrencia = new DelegateHttpMessageHandler(async (req, _) =>
                {
                    string path = req.RequestUri!.AbsolutePath;
                    if (path.Contains("/api/reportes/ocupacion-mensual/", StringComparison.OrdinalIgnoreCase))
                    {
                        int n = Interlocked.Increment(ref conteoMensual);
                        if (n == 1)
                        {
                            tcsEnVuelo.TrySetResult(true);
                            return await tcsLento.Task;
                        }
                        return JsonResponse(new List<ResumenMensualOcupacionModel>
                        {
                            new() { Anio = 2026, Mes = 11, MesNombre = "Noviembre", CantidadReservaciones = 9, TotalFacturado = 3300m }
                        });
                    }

                    if (path.EndsWith("/api/reportes/ocupacion-periodo", StringComparison.OrdinalIgnoreCase))
                        return JsonResponse(new ReporteOcupacionPeriodoModel());
                    if (path.EndsWith("/api/reportes/ingresos", StringComparison.OrdinalIgnoreCase))
                        return JsonResponse(new ReporteIngresosModel());
                    if (path.EndsWith("/api/reportes/platillos-top", StringComparison.OrdinalIgnoreCase))
                        return JsonResponse(new List<PlatilloMasSolicitadoModel>());
                    if (path.EndsWith("/api/reservaciones", StringComparison.OrdinalIgnoreCase))
                        return JsonResponse(new List<ReservacionModel>());
                    if (path.EndsWith("/api/restaurante/pedidos", StringComparison.OrdinalIgnoreCase))
                        return JsonResponse(new List<PedidoRestauranteModel>());

                    return new HttpResponseMessage(HttpStatusCode.NotFound);
                });

                var appConc = new HotelAppContext(new HotelApiClient("http://localhost:5295", handlerConcurrencia));
                using var frmConc = new FrmReportesOcupacion(appConc);
                frmConc.NotificarUsuarioOverride = (_, _, _) => { };
                frmConc.CreateControl();
                _ = frmConc.Handle;

                var dgvMensualConc = EncontrarControl<DataGridView>(frmConc, "dgvMensual");
                var btnGenerarConc = EncontrarControl<Button>(frmConc, "btnGenerar");
                var btnExcelConc = EncontrarControl<Button>(frmConc, "btnExcel");
                var btnPdfConc = EncontrarControl<Button>(frmConc, "btnPdf");

                // Botones de exportación inician deshabilitados antes de cargar datos
                Assert.False(btnExcelConc.Enabled);
                Assert.False(btnPdfConc.Enabled);

                Task cargaLenta = frmConc.CargarReportesAsync();
                await tcsEnVuelo.Task.WaitAsync(TimeSpan.FromSeconds(5));

                // Durante la carga todos los botones de acción y exportación deben estar deshabilitados
                Assert.False(btnGenerarConc.Enabled);
                Assert.False(btnExcelConc.Enabled);
                Assert.False(btnPdfConc.Enabled);

                await frmConc.CargarReportesAsync();
                Assert.True(btnGenerarConc.Enabled);
                Assert.True(btnExcelConc.Enabled);
                Assert.True(btnPdfConc.Enabled);
                Assert.Single(dgvMensualConc.Rows);
                Assert.Equal("Noviembre", Assert.IsType<ResumenMensualOcupacionModel>(dgvMensualConc.Rows[0].DataBoundItem).MesNombre);

                tcsLento.TrySetResult(JsonResponse(new List<ResumenMensualOcupacionModel>
                {
                    new() { Anio = 2026, Mes = 1, MesNombre = "EneroObsoleto", CantidadReservaciones = 1, TotalFacturado = 100m },
                    new() { Anio = 2026, Mes = 2, MesNombre = "FebreroObsoleto", CantidadReservaciones = 2, TotalFacturado = 200m }
                }));
                await cargaLenta;

                Assert.Single(dgvMensualConc.Rows);
                Assert.Equal("Noviembre", Assert.IsType<ResumenMensualOcupacionModel>(dgvMensualConc.Rows[0].DataBoundItem).MesNombre);
            });
        }

        [Fact]
        public void Task6_FrmReportesOcupacion_LimpiaDatosEnFalloParcialOTotalYResisteGraficosExtremos()
        {
            EjecutarEnStaAsync(async () =>
            {
                string modo = "extremo"; // "extremo" -> 366 días + null MesNombre + negativos; "parcial" -> falla ingresos/reservas; "todoFalla" -> fallan los 6
                using var handler = new DelegateHttpMessageHandler((req, _) =>
                {
                    string path = req.RequestUri!.AbsolutePath;
                    if (modo == "todoFalla")
                    {
                        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.InternalServerError)
                        {
                            Content = new StringContent("{\"success\":false,\"error\":\"Fallo total simulado\"}", Encoding.UTF8, "application/json")
                        });
                    }

                    if (modo == "parcial" &&
                        (path.EndsWith("/api/reportes/ingresos", StringComparison.OrdinalIgnoreCase) ||
                         path.EndsWith("/api/reservaciones", StringComparison.OrdinalIgnoreCase)))
                    {
                        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.InternalServerError)
                        {
                            Content = new StringContent("{\"success\":false,\"error\":\"Fallo parcial simulado\"}", Encoding.UTF8, "application/json")
                        });
                    }

                    if (path.EndsWith("/api/reportes/ocupacion-periodo", StringComparison.OrdinalIgnoreCase))
                    {
                        var inicio = new DateOnly(2024, 1, 1);
                        return Task.FromResult(JsonResponse(new ReporteOcupacionPeriodoModel
                        {
                            FechaInicio = inicio,
                            FechaFin = inicio.AddDays(365),
                            DiasPeriodo = 366,
                            HabitacionesActivas = 10,
                            ResumenPorDia = Enumerable.Range(0, 366).Select(i => new OcupacionDiaResumenModel
                            {
                                Fecha = inicio.AddDays(i),
                                Ocupadas = i == 0 ? -3 : (i % 6),
                                Reservadas = i == 1 ? -1 : (i % 4),
                                Disponibles = 2,
                                FueraDeServicio = 0
                            }).ToList(),
                            DetallePorHabitacion = new List<OcupacionHabitacionResumenModel>
                            {
                                new() { HabitacionId = 1, Numero = "101", Piso = 1, TipoHabitacion = "Suite", EstadoOperativoActual = "Ocupada", Activa = true, PorcentajeOcupacion = 50m }
                            }
                        }));
                    }

                    if (path.Contains("/api/reportes/ocupacion-mensual/", StringComparison.OrdinalIgnoreCase))
                    {
                        return Task.FromResult(JsonResponse(new List<ResumenMensualOcupacionModel>
                        {
                            new() { Anio = 2026, Mes = 1, MesNombre = null!, CantidadReservaciones = 0, TotalFacturado = -50m },
                            new() { Anio = 2026, Mes = 2, MesNombre = "Febrero", CantidadReservaciones = 0, TotalFacturado = 0m }
                        }));
                    }

                    if (path.EndsWith("/api/reportes/ingresos", StringComparison.OrdinalIgnoreCase))
                    {
                        return Task.FromResult(JsonResponse(new ReporteIngresosModel
                        {
                            FechaInicio = new DateOnly(2026, 11, 1),
                            FechaFin = new DateOnly(2026, 11, 25),
                            TotalPagosRecibidos = 0m,
                            TotalHospedajeProyectado = -100m,
                            TotalConsumosRestaurante = 0m,
                            CantidadTransacciones = 1,
                            DetallePagos = new List<PagoModel>
                            {
                                new() { Id = 1, Monto = 120m, MetodoPago = "Efectivo", FechaPago = DateTime.MinValue }
                            }
                        }));
                    }

                    if (path.EndsWith("/api/reportes/platillos-top", StringComparison.OrdinalIgnoreCase))
                    {
                        return Task.FromResult(JsonResponse(new List<PlatilloMasSolicitadoModel>
                        {
                            new() { PlatilloId = 1, Nombre = null!, Categoria = "Entradas", CantidadTotalSolicitada = 0, MontoTotalGenerado = 0m }
                        }));
                    }

                    if (path.EndsWith("/api/reservaciones", StringComparison.OrdinalIgnoreCase))
                    {
                        return Task.FromResult(JsonResponse(new List<ReservacionModel>
                        {
                            new() { Id = 1, Codigo = "RES-001", Estado = string.Empty, CostoTotal = 0m, SaldoPendiente = 0m }
                        }));
                    }

                    if (path.EndsWith("/api/restaurante/pedidos", StringComparison.OrdinalIgnoreCase))
                    {
                        return Task.FromResult(JsonResponse(new List<PedidoRestauranteModel>
                        {
                            new() { Id = 1, ReservacionId = 1, EstadoPedido = string.Empty, Total = 0m }
                        }));
                    }

                    return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));
                });

                var app = new HotelAppContext(new HotelApiClient("http://localhost:5295", handler));
                using var frm = new FrmReportesOcupacion(app);
                var avisos = new List<string>();
                var confirmaciones = new List<string>();
                DialogResult respuestaConfirm = DialogResult.Yes;
                frm.NotificarUsuarioOverride = (msg, _, _) => avisos.Add(msg);
                frm.ConfirmarUsuarioOverride = (msg, _) =>
                {
                    confirmaciones.Add(msg);
                    return respuestaConfirm;
                };

                frm.CreateControl();
                _ = frm.Handle;

                var tabReportes = EncontrarControl<TabControl>(frm, "tabReportes");
                var pnlGrafico = EncontrarControl<Panel>(frm, "pnlGrafico");
                var dgvIngresos = EncontrarControl<DataGridView>(frm, "dgvIngresos");
                var dgvReservacionesRep = EncontrarControl<DataGridView>(frm, "dgvReservacionesRep");
                var lblResumenIngresos = EncontrarControl<Label>(frm, "lblResumenIngresos");
                var lblResumenReservasRep = EncontrarControl<Label>(frm, "lblResumenReservasRep");
                var btnExcel = EncontrarControl<Button>(frm, "btnExcel");
                var btnPdf = EncontrarControl<Button>(frm, "btnPdf");

                // 1. Carga exitosa con 366 días, MesNombre=null y valores cero/negativos; graficar sin errores
                await frm.CargarReportesAsync();
                Assert.Single(dgvIngresos.Rows);
                Assert.Single(dgvReservacionesRep.Rows);
                Assert.True(btnExcel.Enabled);
                Assert.True(btnPdf.Enabled);

                foreach (var tamano in new[] { new Size(760, 520), new Size(1920, 1080) })
                {
                    frm.ClientSize = tamano;
                    frm.PerformLayout();
                    for (int i = 0; i < tabReportes.TabPages.Count; i++)
                    {
                        tabReportes.SelectedIndex = i;
                        using var bmp = new Bitmap(Math.Max(1, pnlGrafico.Width), Math.Max(1, pnlGrafico.Height));
                        Assert.Null(Record.Exception(() => pnlGrafico.DrawToBitmap(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height))));
                    }
                }

                // 2. Recarga con fallo parcial limpia filas y resúmenes previos (no deja datos obsoletos)
                //    y al exportar pide confirmación y omite hojas fallidas en lugar de exportar 0 registros falsos
                modo = "parcial";
                await frm.CargarReportesAsync();
                Assert.Empty(dgvIngresos.Rows);
                Assert.Empty(dgvReservacionesRep.Rows);
                Assert.Contains("No se pudo cargar", lblResumenIngresos.Text, StringComparison.OrdinalIgnoreCase);
                Assert.Contains("No se pudieron cargar", lblResumenReservasRep.Text, StringComparison.OrdinalIgnoreCase);
                Assert.True(btnExcel.Enabled);
                Assert.True(btnPdf.Enabled);

                respuestaConfirm = DialogResult.No;
                Assert.False(frm.ConfirmarExportacionDisponible("Excel"));
                Assert.Contains(confirmaciones, c => c.Contains("Ingresos y pagos") && c.Contains("Reservaciones"));

                respuestaConfirm = DialogResult.Yes;
                Assert.True(frm.ConfirmarExportacionDisponible("Excel"));
                string rutaParcial = Path.Combine(Path.GetTempPath(), $"reporte_parcial_{Guid.NewGuid():N}.xlsx");
                try
                {
                    Assert.True(frm.EjecutarExportacionArchivo(rutaParcial, esPdf: false));
                    using var wb = new ClosedXML.Excel.XLWorkbook(rutaParcial);
                    Assert.True(wb.Worksheets.Contains("Ocupación por Período"));
                    Assert.True(wb.Worksheets.Contains("Ocupación Mensual"));
                    Assert.False(wb.Worksheets.Contains("Ingresos y Pagos"));
                    Assert.False(wb.Worksheets.Contains("Reservaciones"));
                }
                finally
                {
                    if (File.Exists(rutaParcial))
                        File.Delete(rutaParcial);
                }

                // 3. Si fallan los 6 endpoints, se limpian todas las grillas y se deshabilitan btnExcel y btnPdf
                modo = "todoFalla";
                await frm.CargarReportesAsync();
                Assert.Empty(EncontrarControl<DataGridView>(frm, "dgvOcupacionDia").Rows);
                Assert.Empty(EncontrarControl<DataGridView>(frm, "dgvMensual").Rows);
                Assert.Empty(EncontrarControl<DataGridView>(frm, "dgvPlatillosTop").Rows);
                Assert.Empty(EncontrarControl<DataGridView>(frm, "dgvPedidosRep").Rows);
                Assert.False(btnExcel.Enabled);
                Assert.False(btnPdf.Enabled);
            });
        }

        [Fact]
        public void Task7_FrmPrincipal_AsistenteSoporteToggleRedimensionaNavegaYAislaEventosPorRol()
        {
            EjecutarEnSta(() =>
            {
                var roles = new (string Rol, int? ClienteId, string Nombre, ModuloDestinoAsistente ModuloPermitido, ModuloDestinoAsistente ModuloProhibido)[]
                {
                    ("Administrador", null, "Carlos Dirección General", ModuloDestinoAsistente.Reportes, ModuloDestinoAsistente.ExplorarSuites),
                    ("Recepcionista", null, "Laura Recepción", ModuloDestinoAsistente.Habitaciones, ModuloDestinoAsistente.Usuarios),
                    ("Cliente", 5, "Ana Solís", ModuloDestinoAsistente.MisReservas, ModuloDestinoAsistente.Usuarios)
                };

                foreach (var caso in roles)
                {
                    var app = new HotelAppContext("http://localhost:5295");
                    app.IniciarSesion(new LoginResponseModel
                    {
                        UsuarioId = caso.ClienteId ?? 1,
                        Username = caso.Rol.ToLowerInvariant(),
                        NombreCompleto = caso.Nombre,
                        Rol = caso.Rol,
                        ClienteId = caso.ClienteId,
                        Token = "eyJhbGciOiJIUzI1NiJ9.payload.sig"
                    });

                    using var frm = new FrmPrincipal(app);
                    frm.WindowState = FormWindowState.Normal;
                    frm.CreateControl();
                    _ = frm.Handle;

                    Assert.Equal(1, ContarSuscriptoresEvento(app.Realtime, "EventoOperativoRegistrado"));

                    var pnlSuperior = EncontrarControl<Panel>(frm, "pnlSuperior");
                    var lblTituloApp = EncontrarControl<Label>(frm, "lblTituloApp");
                    var lblEstadoRealtime = EncontrarControl<Label>(frm, "lblEstadoRealtime");
                    var lblUsuarioRol = EncontrarControl<Label>(frm, "lblUsuarioRol");
                    var btnMenuToggle = EncontrarControl<Button>(frm, "btnMenuToggle");
                    var pnlMenuLateral = EncontrarControl<Panel>(frm, "pnlMenuLateral");
                    var btnAsistente = EncontrarControl<Button>(frm, "btnAsistente");
                    var btnCerrarSesion = EncontrarControl<Button>(frm, "btnCerrarSesion");
                    var pnlContenedor = EncontrarControl<Panel>(frm, "pnlContenedor");
                    var panelAsistente = EncontrarControl<PanelAsistenteSoporte>(frm, "panelAsistenteSoporte");
                    var flpSugerencias = EncontrarControl<FlowLayoutPanel>(panelAsistente, "flpSugerencias");

                    Assert.Same(pnlSuperior, btnAsistente.Parent);
                    Assert.Equal(DockStyle.Right, panelAsistente.Dock);
                    Assert.False(TieneEstadoVisiblePropio(panelAsistente));
                    Assert.Equal("Asistente", btnAsistente.Text);

                    // Eventos en vivo mientras está colapsado: aislamiento estricto por rol
                    panelAsistente.RegistrarEventoEnVivo(new EventoOperativoModel
                    {
                        Id = $"ev-otro-{caso.Rol}",
                        Evento = "ReservacionesActualizadas",
                        Modulo = "Reservaciones",
                        Accion = "CheckIn",
                        ClienteId = 99,
                        Resumen = "Check-in completado para Juan Otros en 202",
                        FechaUtc = DateTime.UtcNow
                    });
                    panelAsistente.RegistrarEventoEnVivo(new EventoOperativoModel
                    {
                        Id = $"ev-global-{caso.Rol}",
                        Evento = "HabitacionesActualizadas",
                        Modulo = "Habitaciones",
                        Accion = "Limpieza",
                        ClienteId = null,
                        Resumen = "Habitación 105 marcada en limpieza",
                        FechaUtc = DateTime.UtcNow
                    });

                    if (caso.Rol == "Cliente")
                    {
                        Assert.Equal(0, panelAsistente.EventosSinLeer);
                        Assert.Equal("Asistente", btnAsistente.Text);

                        panelAsistente.RegistrarEventoEnVivo(new EventoOperativoModel
                        {
                            Id = "ev-propio-5",
                            Evento = "RestauranteActualizado",
                            Modulo = "Restaurante",
                            Accion = "EnCamino",
                            ClienteId = 5,
                            Resumen = "Tu pedido #71 va en camino a la habitación 301",
                            FechaUtc = DateTime.UtcNow
                        });

                        Assert.Equal(1, panelAsistente.EventosSinLeer);
                        Assert.Contains("(1)", btnAsistente.Text);
                    }
                    else
                    {
                        Assert.Equal(2, panelAsistente.EventosSinLeer);
                        Assert.Contains("(2)", btnAsistente.Text);
                    }

                    // Verificar barra superior sin solapamientos en 960x620 incluso con badge "Asistente (1)/(2)"
                    frm.Size = new Size(960, 620);
                    frm.PerformLayout();
                    Assert.True(lblTituloApp.Right <= lblEstadoRealtime.Left,
                        $"[{caso.Rol} badge 960] lblTituloApp.Right ({lblTituloApp.Right}) > lblEstadoRealtime.Left ({lblEstadoRealtime.Left})");
                    Assert.True(lblEstadoRealtime.Right <= lblUsuarioRol.Left,
                        $"[{caso.Rol} badge 960] lblEstadoRealtime.Right ({lblEstadoRealtime.Right}) > lblUsuarioRol.Left ({lblUsuarioRol.Left})");
                    Assert.True(lblUsuarioRol.Right <= btnAsistente.Left,
                        $"[{caso.Rol} badge 960] lblUsuarioRol.Right ({lblUsuarioRol.Right}) > btnAsistente.Left ({btnAsistente.Left})");
                    Assert.True(btnAsistente.Right <= btnCerrarSesion.Left,
                        $"[{caso.Rol} badge 960] btnAsistente.Right ({btnAsistente.Right}) > btnCerrarSesion.Left ({btnCerrarSesion.Left})");

                    // Abrir drawer mediante el botón de la barra superior -> resetea no leídos
                    var onClick = typeof(Control).GetMethod("OnClick", BindingFlags.Instance | BindingFlags.NonPublic);
                    Assert.NotNull(onClick);
                    onClick!.Invoke(btnAsistente, new object[] { EventArgs.Empty });
                    Assert.True(TieneEstadoVisiblePropio(panelAsistente));
                    Assert.Equal(0, panelAsistente.EventosSinLeer);
                    Assert.Equal("Asistente", btnAsistente.Text);

                    // Verificar respuesta en 960x620, 1280x720 y 1920x1080 sin solapamientos ni recorte de chips
                    int minDrawer = frm.LogicalToDeviceUnits(300);
                    int maxDrawer = frm.LogicalToDeviceUnits(410);
                    foreach (var tamano in new[] { new Size(960, 620), new Size(1280, 720), new Size(1920, 1080) })
                    {
                        var ex = Record.Exception(() =>
                        {
                            frm.Size = tamano;
                            frm.PerformLayout();
                            using var bmp = new Bitmap(Math.Max(1, panelAsistente.Width), Math.Max(1, panelAsistente.Height));
                            panelAsistente.DrawToBitmap(bmp, new Rectangle(Point.Empty, panelAsistente.Size));
                        });

                        Assert.Null(ex);
                        Assert.True(lblTituloApp.Right <= lblEstadoRealtime.Left,
                            $"[{caso.Rol} {tamano}] lblTituloApp.Right ({lblTituloApp.Right}) > lblEstadoRealtime.Left ({lblEstadoRealtime.Left})");
                        Assert.True(lblEstadoRealtime.Right <= lblUsuarioRol.Left,
                            $"[{caso.Rol} {tamano}] lblEstadoRealtime.Right ({lblEstadoRealtime.Right}) > lblUsuarioRol.Left ({lblUsuarioRol.Left})");
                        Assert.True(lblUsuarioRol.Right <= btnAsistente.Left,
                            $"[{caso.Rol} {tamano}] lblUsuarioRol.Right ({lblUsuarioRol.Right}) > btnAsistente.Left ({btnAsistente.Left})");
                        Assert.True(btnAsistente.Right <= btnCerrarSesion.Left,
                            $"[{caso.Rol} {tamano}] btnAsistente.Right ({btnAsistente.Right}) > btnCerrarSesion.Left ({btnCerrarSesion.Left})");
                        Assert.InRange(panelAsistente.Width, minDrawer, maxDrawer);
                        Assert.True(pnlContenedor.Width >= frm.LogicalToDeviceUnits(420),
                            $"[{caso.Rol} {tamano}] pnlContenedor.Width ({pnlContenedor.Width}) aplastado por el drawer");

                        if (tamano == new Size(960, 620))
                        {
                            Assert.NotEmpty(flpSugerencias.Controls);
                            foreach (Control chip in flpSugerencias.Controls)
                            {
                                Assert.True(chip.Bottom <= flpSugerencias.ClientSize.Height,
                                    $"[{caso.Rol} 960] Chip '{chip.Text}' recortado verticalmente ({chip.Bottom} > {flpSugerencias.ClientSize.Height})");
                            }
                        }
                    }

                    // En ventana estrecha (960x620) con drawer abierto, expandir menú lateral cierra drawer y expande menú limpiamente
                    frm.Size = new Size(960, 620);
                    frm.PerformLayout();
                    Assert.True(TieneEstadoVisiblePropio(panelAsistente));
                    Assert.Equal(56, pnlMenuLateral.Width);
                    onClick.Invoke(btnMenuToggle, new object[] { EventArgs.Empty });
                    Assert.False(TieneEstadoVisiblePropio(panelAsistente));
                    Assert.Equal(236, pnlMenuLateral.Width);

                    // Verificar doble defensa de navegación por rol
                    var campoFormActivo = typeof(FrmPrincipal).GetField("_formularioActivo", BindingFlags.Instance | BindingFlags.NonPublic);
                    var metodoNav = typeof(FrmPrincipal).GetMethod("NavegarDesdeAsistente", BindingFlags.Instance | BindingFlags.NonPublic);
                    Assert.NotNull(campoFormActivo);
                    Assert.NotNull(metodoNav);

                    metodoNav!.Invoke(frm, new object[] { caso.ModuloProhibido });
                    Assert.Null(campoFormActivo!.GetValue(frm));

                    metodoNav.Invoke(frm, new object[] { caso.ModuloPermitido });
                    var formAbierto = campoFormActivo.GetValue(frm) as Form;
                    Assert.NotNull(formAbierto);

                    // Verificar desuscripción de SignalR al cerrar y disponer
                    var onClosed = typeof(Form).GetMethod("OnFormClosed", BindingFlags.Instance | BindingFlags.NonPublic);
                    Assert.NotNull(onClosed);
                    onClosed!.Invoke(frm, new object[] { new FormClosedEventArgs(CloseReason.UserClosing) });
                    Assert.Equal(0, ContarSuscriptoresEvento(app.Realtime, "EventoOperativoRegistrado"));

                    frm.Dispose();
                    Assert.Equal(0, ContarSuscriptoresEvento(app.Realtime, "EventoOperativoRegistrado"));
                }
            });
        }

        [Fact]
        public void Task7_PanelAsistenteSoporte_LimiteDeBurbujasDisposeYAccionNavega()
        {
            EjecutarEnSta(() =>
            {
                var app = new HotelAppContext("http://localhost:5295");
                app.IniciarSesion(new LoginResponseModel
                {
                    UsuarioId = 1,
                    Username = "admin",
                    NombreCompleto = "Carlos Admin",
                    Rol = "Administrador",
                    Token = "eyJhbGciOiJIUzI1NiJ9.payload.sig"
                });

                using var host = new Form { Size = new Size(420, 680) };
                var panel = new PanelAsistenteSoporte(app) { Dock = DockStyle.Fill, Visible = true };
                host.Controls.Add(panel);
                host.CreateControl();
                _ = host.Handle;
                host.PerformLayout();

                ModuloDestinoAsistente? destinoInvocado = null;
                panel.NavegacionSolicitada += m => destinoInvocado = m;

                var flpMensajes = EncontrarControl<FlowLayoutPanel>(panel, "flpMensajes");

                // 1. Pregunta de seguridad -> burbuja de rechazo sin excepciones
                panel.EnviarPregunta("¿Cuánto gana el jefe?");
                Assert.Equal(2, flpMensajes.Controls.Count);
                var primerControl = flpMensajes.Controls[0];

                // 2. Pregunta autorizada con acciones -> botón de acción dispara NavegacionSolicitada
                panel.EnviarPregunta("usuarios del sistema");
                var filaRespuesta = flpMensajes.Controls[flpMensajes.Controls.Count - 1];
                var btnAccion = filaRespuesta.Controls.OfType<Control>()
                    .SelectMany(c => c.Controls.OfType<Control>())
                    .SelectMany(c => c.Controls.OfType<Button>())
                    .FirstOrDefault();
                Assert.NotNull(btnAccion);
                var onClick = typeof(Control).GetMethod("OnClick", BindingFlags.Instance | BindingFlags.NonPublic);
                onClick!.Invoke(btnAccion, new object[] { EventArgs.Empty });
                Assert.Equal(ModuloDestinoAsistente.Usuarios, destinoInvocado);

                // 3. Evento en vivo mientras el drawer está abierto -> no suma no leídos, agrega pill
                int antesVivo = flpMensajes.Controls.Count;
                panel.RegistrarEventoEnVivo(new EventoOperativoModel
                {
                    Id = "ev-abierto-1",
                    Evento = "HabitacionesActualizadas",
                    Modulo = "Habitaciones",
                    Accion = "Disponible",
                    Resumen = "Habitación 102 lista y disponible",
                    FechaUtc = DateTime.UtcNow
                });
                Assert.Equal(0, panel.EventosSinLeer);
                Assert.Equal(antesVivo + 1, flpMensajes.Controls.Count);

                // 4. Superar tope de 40 mensajes -> poda y hace Dispose del mensaje más antiguo
                for (int i = 0; i < 22; i++)
                {
                    panel.EnviarPregunta($"Consulta operativa #{i}");
                }

                Assert.Equal(40, flpMensajes.Controls.Count);
                Assert.True(primerControl.IsDisposed);

                // 5. Evicción del buffer con Id vacío limpia también _eventosIds sin fuga de memoria
                var campoIds = typeof(PanelAsistenteSoporte).GetField("_eventosIds", BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.NotNull(campoIds);
                var setIds = Assert.IsType<HashSet<string>>(campoIds!.GetValue(panel));

                var baseUtc = new DateTime(2026, 11, 27, 19, 0, 0, DateTimeKind.Utc);
                EventoOperativoModel? primerSinId = null;
                for (int i = 0; i < 55; i++)
                {
                    var ev = new EventoOperativoModel
                    {
                        Id = string.Empty,
                        Evento = "HabitacionesActualizadas",
                        Modulo = "Habitaciones",
                        Accion = "EstadoCambiado",
                        Resumen = $"Evento sin Id #{i}",
                        FechaUtc = baseUtc.AddSeconds(i)
                    };
                    if (i == 0) primerSinId = ev;
                    panel.RegistrarEventoEnVivo(ev);
                }

                Assert.Equal(50, setIds.Count);
                // El más antiguo (i=0) fue evictado y puede volver a registrarse
                int mensajesAntesReingreso = flpMensajes.Controls.Count;
                panel.RegistrarEventoEnVivo(primerSinId!);
                Assert.Equal(50, setIds.Count);
                Assert.Equal(Math.Min(40, mensajesAntesReingreso), flpMensajes.Controls.Count);

                using var bmp = new Bitmap(Math.Max(1, panel.Width), Math.Max(1, panel.Height));
                panel.DrawToBitmap(bmp, new Rectangle(Point.Empty, panel.Size));
            });
        }

        [Fact]
        public void Task7_PanelAsistenteSoporte_InicializarConcurrenteCoalesceYDescartaRespuestasObsoletas()
        {
            EjecutarEnStaAsync(async () =>
            {
                int llamadasHttp = 0;
                var tcsPrimeraCarga = new TaskCompletionSource<HttpResponseMessage>(TaskCreationOptions.RunContinuationsAsynchronously);

                var handler = new DelegateHttpMessageHandler((req, _) =>
                {
                    Interlocked.Increment(ref llamadasHttp);
                    return tcsPrimeraCarga.Task;
                });

                var api = new HotelApiClient("http://localhost:5295", handler);
                var app = new HotelAppContext(api);
                app.IniciarSesion(new LoginResponseModel
                {
                    UsuarioId = 1,
                    Username = "admin",
                    NombreCompleto = "Carlos Admin",
                    Rol = "Administrador",
                    Token = "eyJhbGciOiJIUzI1NiJ9.payload.sig"
                });

                using var host = new Form { Size = new Size(420, 680) };
                var panel = new PanelAsistenteSoporte(app) { Dock = DockStyle.Fill, Visible = true };
                host.Controls.Add(panel);
                host.CreateControl();
                _ = host.Handle;

                // Dos InicializarAsync concurrentes deben compartir una sola carga HTTP y publicar bienvenida con KPIs
                Task init1 = panel.InicializarAsync();
                Task init2 = panel.InicializarAsync();

                Assert.Equal(1, Volatile.Read(ref llamadasHttp));

                tcsPrimeraCarga.SetResult(JsonResponse(new ContextoOperativoModel
                {
                    Rol = "Administrador",
                    Kpis = new DashboardKpiModel
                    {
                        TotalHabitacionesActivas = 10,
                        HabitacionesOcupadas = 7,
                        PorcentajeOcupacion = 70m,
                        LlegadasPendientesHoy = 2,
                        SalidasProgramadasHoy = 1,
                        PedidosActivosCocina = 3
                    }
                }));

                await Task.WhenAll(init1, init2);

                var flpMensajes = EncontrarControl<FlowLayoutPanel>(panel, "flpMensajes");
                Assert.Single(flpMensajes.Controls);
                string textoBienvenida = string.Join(" ", flpMensajes.Controls[0].Controls.OfType<Control>()
                    .SelectMany(c => c.Controls.OfType<Label>())
                    .Select(l => l.Text));
                Assert.Contains("70%", textoBienvenida);

                // Reconfigurar sesión mientras una carga anterior está en vuelo descarta la respuesta obsoleta
                var tcsObsoleta = new TaskCompletionSource<HttpResponseMessage>(TaskCreationOptions.RunContinuationsAsynchronously);
                var handlerObsoleto = new DelegateHttpMessageHandler((_, _) => tcsObsoleta.Task);
                var apiObsoleta = new HotelApiClient("http://localhost:5295", handlerObsoleto);
                var appAdmin = new HotelAppContext(apiObsoleta);
                appAdmin.IniciarSesion(new LoginResponseModel
                {
                    UsuarioId = 1,
                    Username = "admin",
                    NombreCompleto = "Admin",
                    Rol = "Administrador",
                    Token = "eyJhbGciOiJIUzI1NiJ9.payload.sig"
                });
                panel.ConfigurarContexto(appAdmin);
                Task recargaObsoleta = panel.RecargarContextoAsync();

                var appCliente = new HotelAppContext("http://localhost:5295");
                appCliente.IniciarSesion(new LoginResponseModel
                {
                    UsuarioId = 2,
                    Username = "ana",
                    NombreCompleto = "Ana Cliente",
                    Rol = "Cliente",
                    ClienteId = 5,
                    Token = "eyJhbGciOiJIUzI1NiJ9.payload.sig"
                });
                panel.ConfigurarContexto(appCliente);

                tcsObsoleta.SetResult(JsonResponse(new ContextoOperativoModel
                {
                    Rol = "Administrador",
                    Kpis = new DashboardKpiModel { IngresosDelMes = 99999m }
                }));
                await recargaObsoleta;

                var campoContexto = typeof(PanelAsistenteSoporte).GetField("_contexto", BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.Null(campoContexto!.GetValue(panel));
            });
        }

        [Fact]
        public void FrmLogin_OcultaServidorPorDefectoYAlternaConAtajo()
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

                var lblApiUrl = EncontrarControl<Label>(frm, "lblApiUrl");
                var txtApiUrl = EncontrarControl<TextBox>(frm, "txtApiUrl");
                var lblEstadoApi = EncontrarControl<Label>(frm, "lblEstadoApi");
                var pnlLoginContenedor = EncontrarControl<Panel>(frm, "pnlLoginContenedor");

                Assert.False(TieneEstadoVisiblePropio(lblApiUrl));
                Assert.False(TieneEstadoVisiblePropio(txtApiUrl));
                Assert.DoesNotContain("localhost", lblEstadoApi.Text, StringComparison.OrdinalIgnoreCase);
                Assert.DoesNotContain("5295", lblEstadoApi.Text, StringComparison.OrdinalIgnoreCase);

                frm.AlternarConfiguracionServidor(true);
                frm.PerformLayout();
                Assert.True(TieneEstadoVisiblePropio(lblApiUrl));
                Assert.True(TieneEstadoVisiblePropio(txtApiUrl));
                Assert.True(lblEstadoApi.Bottom <= pnlLoginContenedor.ClientSize.Height);

                frm.AlternarConfiguracionServidor(false);
                frm.PerformLayout();
                Assert.False(TieneEstadoVisiblePropio(lblApiUrl));
                Assert.False(TieneEstadoVisiblePropio(txtApiUrl));
            });
        }

        [Fact]
        public void NavegacionYRecepcion_UsanTextosHotelerosSinCheckInOut()
        {
            EjecutarEnSta(() =>
            {
                var app = new HotelAppContext("http://localhost:5295");
                app.IniciarSesion(new LoginResponseModel
                {
                    UsuarioId = 1,
                    Username = "admin",
                    NombreCompleto = "Administrador General",
                    Rol = "Administrador",
                    Token = "eyJhbGciOiJIUzI1NiJ9.payload.sig"
                });

                using var frmPrincipal = new FrmPrincipal(app);
                frmPrincipal.WindowState = FormWindowState.Normal;
                frmPrincipal.CreateControl();
                _ = frmPrincipal.Handle;
                frmPrincipal.Size = new Size(1280, 720);
                frmPrincipal.PerformLayout();

                Assert.Equal("Recepción y salidas", EncontrarControl<Button>(frmPrincipal, "btnCheckInOut").Text);
                Assert.Equal("Recepción y pagos", EncontrarControl<Button>(frmPrincipal, "btnAccesoCheckIn").Text);
                Assert.Equal("Restaurante y servicio a habitación", EncontrarControl<Button>(frmPrincipal, "btnRestaurante").Text);
                Assert.Equal("Restaurante y servicio a habitación", EncontrarControl<Button>(frmPrincipal, "btnAccesoRestaurante").Text);

                using var frmCheck = new FrmCheckInOut(app);
                frmCheck.CreateControl();
                _ = frmCheck.Handle;
                frmCheck.Size = new Size(1280, 720);
                frmCheck.PerformLayout();

                var grpCheckIn = EncontrarControl<GroupBox>(frmCheck, "grpCheckIn");
                var btnCheckIn = EncontrarControl<Button>(frmCheck, "btnCheckIn");
                var grpCheckOut = EncontrarControl<GroupBox>(frmCheck, "grpCheckOut");
                var btnCheckOut = EncontrarControl<Button>(frmCheck, "btnCheckOut");

                Assert.Equal("Recepción, Salidas, Pagos y Folio", frmCheck.Text);
                Assert.Equal("1. Registro de llegada y reserva", grpCheckIn.Text);
                Assert.Equal("Confirmar llegada", btnCheckIn.Text);
                Assert.Equal("3. Salida y facturación", grpCheckOut.Text);
                Assert.Equal("Finalizar salida y emitir factura", btnCheckOut.Text);
                Assert.True(btnCheckIn.Right <= grpCheckIn.ClientSize.Width);
                Assert.True(btnCheckOut.Right <= grpCheckOut.ClientSize.Width);
            });
        }

        [Fact]
        public void FrmPrincipal_ToastRealtimeMuestraActividadYAislaPorRol()
        {
            EjecutarEnSta(() =>
            {
                var appAdmin = new HotelAppContext("http://localhost:5295");
                appAdmin.IniciarSesion(new LoginResponseModel
                {
                    UsuarioId = 1,
                    Username = "admin",
                    NombreCompleto = "Administrador General",
                    Rol = "Administrador",
                    Token = "eyJhbGciOiJIUzI1NiJ9.payload.sig"
                });

                using var frmAdmin = new FrmPrincipal(appAdmin);
                frmAdmin.WindowState = FormWindowState.Normal;
                frmAdmin.CreateControl();
                _ = frmAdmin.Handle;
                frmAdmin.Size = new Size(1280, 720);
                frmAdmin.PerformLayout();

                var pnlContenedorAdmin = EncontrarControl<Panel>(frmAdmin, "pnlContenedor");
                var panelAsistenteAdmin = EncontrarControl<PanelAsistenteSoporte>(frmAdmin, "panelAsistenteSoporte");
                var pnlToastAdmin = EncontrarControl<Panel>(frmAdmin, "pnlToastRealtime");
                var lblToastResumenAdmin = EncontrarControl<Label>(frmAdmin, "lblToastResumen");

                Assert.Same(pnlContenedorAdmin, pnlToastAdmin.Parent);
                Assert.False(TieneEstadoVisiblePropio(pnlToastAdmin));

                panelAsistenteAdmin.RegistrarEventoEnVivo(new EventoOperativoModel
                {
                    Id = "ev-toast-admin-1",
                    Evento = "ReservacionesActualizadas",
                    Modulo = "Reservaciones",
                    Accion = "Crear",
                    ClienteId = 12,
                    Resumen = "Reservación RES-2026-0910 creada",
                    FechaUtc = DateTime.UtcNow
                });

                Assert.True(TieneEstadoVisiblePropio(pnlToastAdmin));
                Assert.Contains("RES-2026-0910", lblToastResumenAdmin.Text);
                Assert.True(pnlToastAdmin.Right <= pnlContenedorAdmin.ClientSize.Width);
                Assert.True(pnlToastAdmin.Top >= 0);

                var appCliente = new HotelAppContext("http://localhost:5295");
                appCliente.IniciarSesion(new LoginResponseModel
                {
                    UsuarioId = 25,
                    Username = "cliente.prueba",
                    NombreCompleto = "Carlos Cliente",
                    Rol = "Cliente",
                    ClienteId = 5,
                    Token = "eyJhbGciOiJIUzI1NiJ9.payload.sig"
                });

                using var frmCliente = new FrmPrincipal(appCliente);
                frmCliente.WindowState = FormWindowState.Normal;
                frmCliente.CreateControl();
                _ = frmCliente.Handle;
                frmCliente.Size = new Size(1280, 720);
                frmCliente.PerformLayout();

                var panelAsistenteCliente = EncontrarControl<PanelAsistenteSoporte>(frmCliente, "panelAsistenteSoporte");
                var pnlToastCliente = EncontrarControl<Panel>(frmCliente, "pnlToastRealtime");
                var lblToastResumenCliente = EncontrarControl<Label>(frmCliente, "lblToastResumen");

                panelAsistenteCliente.RegistrarEventoEnVivo(new EventoOperativoModel
                {
                    Id = "ev-toast-ajeno",
                    Evento = "ReservacionesActualizadas",
                    Modulo = "Reservaciones",
                    Accion = "Crear",
                    ClienteId = 99,
                    Resumen = "Reservación privada de otro huésped",
                    FechaUtc = DateTime.UtcNow
                });
                Assert.False(TieneEstadoVisiblePropio(pnlToastCliente));

                panelAsistenteCliente.RegistrarEventoEnVivo(new EventoOperativoModel
                {
                    Id = "ev-toast-propio",
                    Evento = "RestauranteActualizado",
                    Modulo = "Restaurante",
                    Accion = "EnCamino",
                    ClienteId = 5,
                    Resumen = "Su pedido #88 va en camino a la habitación 201",
                    FechaUtc = DateTime.UtcNow
                });
                Assert.True(TieneEstadoVisiblePropio(pnlToastCliente));
                Assert.Contains("pedido #88", lblToastResumenCliente.Text);
            });
        }

        [Fact]
        public void CatalogoVisual_HabitacionesYPlatillosConchal_CarganImagenesUnicasLocales()
        {
            string[] habitaciones = ["101", "102", "103", "104", "201", "202", "203", "204", "301", "302", "303", "304"];
            var imgsHabitaciones = new HashSet<Image>(ReferenceEqualityComparer.Instance);

            foreach (string num in habitaciones)
            {
                var img = ImagenPlatilloHelper.ObtenerFotoSuite("Suite Ejecutiva", num, true, true);
                Assert.NotNull(img);
                Assert.Equal(720, img.Width);
                Assert.Equal(480, img.Height);
                Assert.True(imgsHabitaciones.Add(img), $"La habitación {num} reutilizó una instancia de imagen repetida.");
            }
            Assert.Equal(12, imgsHabitaciones.Count);

            var imgFallbackHab = ImagenPlatilloHelper.ObtenerFotoSuite("Simple", "999", false, false);
            Assert.NotNull(imgFallbackHab);
            Assert.DoesNotContain(imgFallbackHab, imgsHabitaciones);

            string[] rutasPlatillos =
            [
                "platillos/ceviche_corvina.jpg",
                "platillos/bruschettas_caprese.jpg",
                "platillos/ceviche_neenda.jpg",
                "platillos/camarones_pilpil.jpg",
                "platillos/trio_hummus.jpg",
                "platillos/salmon_parrilla.jpg",
                "platillos/lomo_fino_vino.jpg",
                "platillos/risotto_hongos.jpg",
                "platillos/neenda_surf_turf.jpg",
                "platillos/pargo_rojo_conchal.jpg",
                "platillos/arroz_mariscos.jpg",
                "platillos/papas_romero.jpg",
                "platillos/ensalada_cesar.jpg",
                "platillos/ensalada_neenda.jpg",
                "platillos/patacones_guacamole.jpg",
                "platillos/vegetales_parrilla.jpg",
                "platillos/volcan_chocolate.jpg",
                "platillos/cheesecake_maracuya.jpg",
                "platillos/tres_leches_coco.jpg",
                "platillos/flan_coco.jpg",
                "platillos/tartaleta_cacao.jpg",
                "platillos/limonada_hierbabuena.jpg",
                "platillos/espresso_doble.jpg",
                "platillos/agua_pipa.jpg",
                "platillos/batido_tropical.jpg",
                "platillos/cafe_chorreado.jpg",
                "platillos/copa_cabernet.jpg",
                "platillos/copa_sauvignon_blanc.jpg",
                "platillos/copa_rose.jpg",
                "platillos/sangria_tropical.jpg"
            ];

            var fallbackCategoria = ImagenPlatilloHelper.ObtenerImagenPorCategoria("Entradas");
            var imgsPlatillos = new HashSet<Image>(ReferenceEqualityComparer.Instance);

            foreach (string ruta in rutasPlatillos)
            {
                Assert.False(ImagenPlatilloHelper.RequiereCargaAsincrona(ruta));
                var img = ImagenPlatilloHelper.ObtenerImagenInicialPlatillo(ruta, "Entradas");
                Assert.NotNull(img);
                Assert.NotSame(fallbackCategoria, img);
                Assert.Equal(720, img.Width);
                Assert.Equal(480, img.Height);
                Assert.True(imgsPlatillos.Add(img), $"El platillo '{ruta}' reutilizó una instancia de imagen repetida.");
            }
            Assert.Equal(30, imgsPlatillos.Count);
            Assert.True(ImagenPlatilloHelper.RequiereCargaAsincrona("https://ejemplo.com/platillo.jpg"));
        }

        [Fact]
        public void Restaurante_AsignaMesaAutomaticaCalculaTiempoEstimadoYNoCortaPrecios()
        {
            EjecutarEnStaAsync(async () =>
            {
                var solicitudes = new List<string>();
                var handler = new DelegateHttpMessageHandler((req, _) =>
                {
                    string path = req.RequestUri!.AbsolutePath;
                    if (req.Method == HttpMethod.Get && path.EndsWith("/api/restaurante/categorias", StringComparison.OrdinalIgnoreCase))
                    {
                        return Task.FromResult(JsonResponse(new List<CategoriaPlatilloModel>
                        {
                            new() { Id = 1, Nombre = "Bebidas", Activo = true }
                        }));
                    }

                    if (req.Method == HttpMethod.Get && path.EndsWith("/api/reservaciones", StringComparison.OrdinalIgnoreCase))
                    {
                        return Task.FromResult(JsonResponse(new List<ReservacionModel>()));
                    }

                    if (req.Method == HttpMethod.Get && path.EndsWith("/api/restaurante/platillos", StringComparison.OrdinalIgnoreCase))
                    {
                        return Task.FromResult(JsonResponse(new List<PlatilloModel>
                        {
                            new()
                            {
                                Id = 25,
                                Nombre = "Batido Tropical de Guanábana",
                                CategoriaId = 1,
                                CategoriaNombre = "Bebidas",
                                Descripcion = "Fruta fresca batida al momento",
                                Precio = 2900m,
                                TiempoPreparacionMinutos = 8,
                                Disponible = true
                            }
                        }));
                    }

                    if (req.Method == HttpMethod.Get && path.EndsWith("/api/restaurante/pedidos", StringComparison.OrdinalIgnoreCase))
                    {
                        return Task.FromResult(JsonResponse(new List<PedidoRestauranteModel>
                        {
                            new()
                            {
                                Id = 101,
                                ReservacionId = 5,
                                HabitacionNumero = "102",
                                ClienteNombre = "Carlos Solís",
                                FechaPedido = DateTime.UtcNow.AddMinutes(-5),
                                FechaHoraDeseada = DateTime.UtcNow.AddMinutes(15),
                                EstadoPedido = "EnCocina",
                                EsRoomService = false,
                                NumeroMesa = "M-01",
                                Subtotal = 2900m,
                                Total = 2900m
                            }
                        }));
                    }

                    solicitudes.Add($"{req.Method} {path}");
                    return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));
                });

                var app = new HotelAppContext(new HotelApiClient("http://localhost:5295", handler));
                app.IniciarSesion(new LoginResponseModel
                {
                    UsuarioId = 7,
                    ClienteId = 42,
                    Username = "cliente",
                    NombreCompleto = "Cliente Prueba",
                    Rol = "Cliente",
                    Token = "token-cliente"
                });

                using var frm = new FrmRestauranteHuespedes(app);
                string ultimoAviso = string.Empty;
                frm.NotificarUsuarioOverride = (msg, _, _) => ultimoAviso = msg;
                frm.CreateControl();
                _ = frm.Handle;

                await frm.CargarDatosAsync();

                var rdoMesa = EncontrarControl<RadioButton>(frm, "rdoMesa");
                var txtMesa = EncontrarControl<TextBox>(frm, "txtMesa");
                var cboEstadiaActiva = EncontrarControl<ComboBox>(frm, "cboEstadiaActiva");
                var lblEstadiaCliente = EncontrarControl<Label>(frm, "lblEstadiaCliente");
                var btnFiltrarCmd = EncontrarControl<Button>(frm, "btnFiltrarCmd");
                var lblTiempoEstimado = EncontrarControl<Label>(frm, "lblTiempoEstimado");
                var flpMenu = EncontrarControl<FlowLayoutPanel>(frm, "flpMenu");
                var lblGuiaPedido = EncontrarControl<Label>(frm, "lblGuiaPedido");

                Assert.Equal("En espera de llegada", UiTheme.EtiquetaEstadoLegible("Confirmada"));
                Assert.Contains("en espera de llegada", lblGuiaPedido.Text, StringComparison.OrdinalIgnoreCase);
                Assert.False(TieneEstadoVisiblePropio(cboEstadiaActiva));
                Assert.True(TieneEstadoVisiblePropio(lblEstadiaCliente));
                Assert.Equal("Actualizar", btnFiltrarCmd.Text);
                Assert.True(btnFiltrarCmd.Width >= frm.LogicalToDeviceUnits(96), $"btnFiltrarCmd recortado: Width={btnFiltrarCmd.Width}");
                Assert.True(flpMenu.Controls.Count == 1);
                string precioEsperado = $"{2900m:C2}";
                var precioLbl = flpMenu.Controls[0].Controls.OfType<Label>().First(l => l.Text == precioEsperado);
                Assert.True(precioLbl.Width >= frm.LogicalToDeviceUnits(115), $"Ancho insuficiente para precio: {precioLbl.Width}");

                // Al elegir mesa en salón como cliente, salta M-01 ocupada en cocina y asigna M-02 en modo solo lectura
                rdoMesa.Checked = true;
                Assert.Equal("M-02", txtMesa.Text);
                Assert.True(txtMesa.ReadOnly);

                frm.AgregarAlCarrito(new PlatilloModel
                {
                    Id = 25,
                    Nombre = "Batido Tropical de Guanábana",
                    Precio = 2900m,
                    TiempoPreparacionMinutos = 8
                });

                Assert.Equal(8, frm.CalcularMinutosEstimadosCarrito());
                Assert.Contains("~8 min", lblTiempoEstimado.Text);
                Assert.Contains("M-02", lblTiempoEstimado.Text);

                // Sin estadía activa muestra mensaje amigable sin tecnicismo 'EnCurso'
                await frm.EnviarPedidoAsync();
                Assert.DoesNotContain("EnCurso", ultimoAviso);
                Assert.Contains("Recepción", ultimoAviso);
            });
        }

        [Fact]
        public void Recepcion_MuestraSoloPanelesDeLaEtapaActiva()
        {
            EjecutarEnSta(() =>
            {
                var app = new HotelAppContext("http://localhost:5295");
                app.IniciarSesion(new LoginResponseModel
                {
                    UsuarioId = 1,
                    Username = "recepcion",
                    NombreCompleto = "Recepción Costa Dorada",
                    Rol = "Recepcionista",
                    Token = "eyJhbGciOiJIUzI1NiJ9.payload.sig"
                });

                using var frm = new FrmCheckInOut(app);
                frm.CreateControl();
                _ = frm.Handle;
                frm.Size = new Size(1280, 720);
                frm.PerformLayout();

                var grpCheckIn = EncontrarControl<GroupBox>(frm, "grpCheckIn");
                var grpPago = EncontrarControl<GroupBox>(frm, "grpPago");
                var grpCheckOut = EncontrarControl<GroupBox>(frm, "grpCheckOut");
                var lblPaso = EncontrarControl<Label>(frm, "lblPasoRecepcion");
                var cboMetodo = EncontrarControl<ComboBox>(frm, "cboMetodo");
                var dgvPagos = EncontrarControl<DataGridView>(frm, "dgvPagos");

                // 1. PendientePago -> anticipo/pago y gestión compacta, oculta salida
                frm.MostrarEstadoCuenta(new EstadoCuentaModel
                {
                    ReservacionId = 10,
                    Codigo = "RES-2026-0010",
                    Estado = "PendientePago",
                    ClienteNombre = "Sofía Ramírez",
                    HabitacionNumero = "304",
                    SaldoPendiente = 120000m
                });
                Assert.True(TieneEstadoVisiblePropio(lblPaso));
                Assert.True(TieneEstadoVisiblePropio(grpPago));
                Assert.True(TieneEstadoVisiblePropio(grpCheckIn));
                Assert.False(TieneEstadoVisiblePropio(grpCheckOut));

                // 2. Confirmada con saldo 0 -> solo registro de llegada (oculta pago y salida)
                frm.MostrarEstadoCuenta(new EstadoCuentaModel
                {
                    ReservacionId = 11,
                    Codigo = "RES-2026-0011",
                    Estado = "Confirmada",
                    ClienteNombre = "Tristán Pérez",
                    HabitacionNumero = "103",
                    SaldoPendiente = 0m,
                    Pagos = new List<PagoModel>
                    {
                        new() { Id = 1, Monto = 50000m, MetodoPago = "TarjetaCredito", TipoComprobante = "Recibo", NumeroComprobante = "REC-0011-1" }
                    }
                });
                Assert.True(TieneEstadoVisiblePropio(grpCheckIn));
                Assert.False(TieneEstadoVisiblePropio(grpPago));
                Assert.False(TieneEstadoVisiblePropio(grpCheckOut));

                // Verifica texto legible en combo y tabla de pagos manteniendo valor API
                Assert.Equal("Tarjeta de crédito", cboMetodo.GetItemText("TarjetaCredito"));
                int colMetodo = dgvPagos.Columns.Cast<DataGridViewColumn>().First(c => c.DataPropertyName == "MetodoPago").Index;
                Assert.Equal("Tarjeta de crédito", dgvPagos.Rows[0].Cells[colMetodo].FormattedValue?.ToString());

                // 3. EnCurso con saldo pendiente -> muestra pago y salida, oculta llegada
                frm.MostrarEstadoCuenta(new EstadoCuentaModel
                {
                    ReservacionId = 12,
                    Codigo = "RES-2026-0012",
                    Estado = "EnCurso",
                    ClienteNombre = "Valeria Mendoza",
                    HabitacionNumero = "202",
                    SaldoPendiente = 80000m
                });
                Assert.False(TieneEstadoVisiblePropio(grpCheckIn));
                Assert.True(TieneEstadoVisiblePropio(grpPago));
                Assert.True(TieneEstadoVisiblePropio(grpCheckOut));

                // 4. Completada -> solo consulta, oculta todos los grupos de acción
                frm.MostrarEstadoCuenta(new EstadoCuentaModel
                {
                    ReservacionId = 13,
                    Codigo = "RES-2026-0013",
                    Estado = "Completada",
                    ClienteNombre = "Mateo Fernández",
                    HabitacionNumero = "104",
                    SaldoPendiente = 0m
                });
                Assert.False(TieneEstadoVisiblePropio(grpCheckIn));
                Assert.False(TieneEstadoVisiblePropio(grpPago));
                Assert.False(TieneEstadoVisiblePropio(grpCheckOut));
            });
        }

        [Fact]
        public void AuditoriaOperativa_CargaBitacoraFiltraPorModuloYRecibeEventosRealtime()
        {
            EjecutarEnStaAsync(async () =>
            {
                var contextoMock = new ContextoOperativoModel
                {
                    GeneradoUtc = DateTime.UtcNow,
                    FechaHotel = DateOnly.FromDateTime(DateTime.Today),
                    Rol = "Administrador",
                    Alertas = new List<AlertaOperativaModel>
                    {
                        new() { Codigo = "LIMP", Severidad = "Media", Titulo = "Habitaciones en limpieza", Cantidad = 2, Modulo = "Habitaciones" }
                    },
                    EventosRecientes = new List<EventoOperativoModel>
                    {
                        new()
                        {
                            Id = "ev-aud-1",
                            Evento = "ReservacionesActualizadas",
                            Modulo = "Reservaciones",
                            Accion = "CheckIn",
                            Usuario = "recepcion",
                            Rol = "Recepcionista",
                            Resumen = "Llegada confirmada en Hab. 201",
                            FechaUtc = DateTime.UtcNow.AddMinutes(-3)
                        },
                        new()
                        {
                            Id = "ev-aud-2",
                            Evento = "RestauranteActualizado",
                            Modulo = "Restaurante",
                            Accion = "NuevoPedido",
                            Usuario = "cliente",
                            Rol = "Cliente",
                            Resumen = "Pedido #14 para mesa M-01",
                            FechaUtc = DateTime.UtcNow.AddMinutes(-1)
                        }
                    }
                };

                var handler = new DelegateHttpMessageHandler((req, _) =>
                {
                    if (req.Method == HttpMethod.Get &&
                        req.RequestUri!.AbsolutePath.EndsWith("/api/reportes/contexto-operativo", StringComparison.OrdinalIgnoreCase))
                    {
                        return Task.FromResult(JsonResponse(contextoMock));
                    }
                    return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));
                });

                var appAdmin = new HotelAppContext(new HotelApiClient("http://localhost:5295", handler));
                appAdmin.IniciarSesion(new LoginResponseModel
                {
                    UsuarioId = 1,
                    Username = "admin",
                    NombreCompleto = "Administrador",
                    Rol = "Administrador",
                    Token = "token-admin"
                });

                // Botón Auditoría visible en FrmPrincipal para Administrador y oculto para Cliente
                using (var frmPrinAdmin = new FrmPrincipal(appAdmin))
                {
                    frmPrinAdmin.WindowState = FormWindowState.Normal;
                    frmPrinAdmin.CreateControl();
                    _ = frmPrinAdmin.Handle;
                    Assert.True(TieneEstadoVisiblePropio(EncontrarControl<Button>(frmPrinAdmin, "btnAuditoria")));
                }

                var appCliente = new HotelAppContext("http://localhost:5295");
                appCliente.IniciarSesion(new LoginResponseModel
                {
                    UsuarioId = 7,
                    ClienteId = 42,
                    Username = "cliente",
                    NombreCompleto = "Cliente",
                    Rol = "Cliente",
                    Token = "token-cli"
                });
                using (var frmPrinCli = new FrmPrincipal(appCliente))
                {
                    frmPrinCli.WindowState = FormWindowState.Normal;
                    frmPrinCli.CreateControl();
                    _ = frmPrinCli.Handle;
                    Assert.False(TieneEstadoVisiblePropio(EncontrarControl<Button>(frmPrinCli, "btnAuditoria")));
                }

                int subsAntes = ContarSuscriptoresEvento(appAdmin.Realtime, "EventoOperativoRegistrado");
                var frmAud = new FrmAuditoriaOperativa(appAdmin);
                try
                {
                    frmAud.CreateControl();
                    _ = frmAud.Handle;
                    Assert.Equal(subsAntes + 1, ContarSuscriptoresEvento(appAdmin.Realtime, "EventoOperativoRegistrado"));

                    await frmAud.CargarContextoAsync();

                    var dgvAuditoria = EncontrarControl<DataGridView>(frmAud, "dgvAuditoria");
                    var cboModulo = EncontrarControl<ComboBox>(frmAud, "cboModuloAuditoria");
                    var lblTotalEventos = EncontrarControl<Label>(frmAud, "lblTotalEventos");
                    var lblAlertasActivas = EncontrarControl<Label>(frmAud, "lblAlertasActivas");

                    Assert.Equal("2", lblTotalEventos.Text);
                    Assert.Equal("1", lblAlertasActivas.Text);
                    Assert.Equal(2, dgvAuditoria.Rows.Count);

                    // Filtrar por módulo Restaurante
                    cboModulo.SelectedItem = "Restaurante";
                    Assert.Single(dgvAuditoria.Rows);

                    // Volver a Todos y recibir evento SignalR en vivo
                    cboModulo.SelectedItem = "Todos";
                    frmAud.RegistrarEventoEnVivo(new EventoOperativoModel
                    {
                        Id = "ev-aud-3",
                        Evento = "ReservacionesActualizadas",
                        Modulo = "Pagos",
                        Accion = "RegistrarPago",
                        Usuario = "recepcion",
                        Rol = "Recepcionista",
                        Resumen = "Abono registrado RES-2026-0009",
                        FechaUtc = DateTime.UtcNow
                    });

                    Assert.Equal("3", lblTotalEventos.Text);
                    Assert.Equal(3, dgvAuditoria.Rows.Count);
                }
                finally
                {
                    frmAud.Dispose();
                }

                Assert.Equal(subsAntes, ContarSuscriptoresEvento(appAdmin.Realtime, "EventoOperativoRegistrado"));
            });
        }

        [Fact]
        public void FrmLogin_RegistroValidaTodosLosCamposEnOrdenVisualSinLlamarApi()
        {
            EjecutarEnStaAsync(async () =>
            {
                int solicitudesHttp = 0;
                var handler = new DelegateHttpMessageHandler((req, _) =>
                {
                    if (!req.RequestUri!.AbsolutePath.EndsWith("/api/health", StringComparison.OrdinalIgnoreCase))
                        Interlocked.Increment(ref solicitudesHttp);

                    return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
                });

                var app = new HotelAppContext(new HotelApiClient("http://localhost:5295", handler));
                using var frm = new FrmLogin(app);
                frm.WindowState = FormWindowState.Normal;
                frm.CreateControl();
                _ = frm.Handle;
                frm.Size = new Size(1280, 720);

                var tabAuth = EncontrarControl<TabControl>(frm, "tabAuth");
                _ = tabAuth.Handle;
                tabAuth.SelectedIndex = 1;
                frm.PerformLayout();

                var pnlRegistroContenedor = EncontrarControl<Panel>(frm, "pnlRegistroContenedor");
                var lblErrorRegistro = EncontrarControl<Label>(frm, "lblErrorRegistro");
                var btnRegistrar = EncontrarControl<Button>(frm, "btnRegistrar");
                var txtRegNumDoc = EncontrarControl<TextBox>(frm, "txtRegNumDoc");
                var txtRegNombres = EncontrarControl<TextBox>(frm, "txtRegNombres");
                var txtRegApellidos = EncontrarControl<TextBox>(frm, "txtRegApellidos");
                var txtRegEmail = EncontrarControl<TextBox>(frm, "txtRegEmail");
                var txtRegTel = EncontrarControl<TextBox>(frm, "txtRegTel");
                var txtRegUser = EncontrarControl<TextBox>(frm, "txtRegUser");
                var txtRegPass = EncontrarControl<TextBox>(frm, "txtRegPass");

                // 1. Enviar formulario vacío -> no llama a la API y lista todos los campos en orden visual
                await frm.RegistrarCuentaAsync();

                Assert.Equal(0, solicitudesHttp);
                Assert.True(TieneEstadoVisiblePropio(lblErrorRegistro));

                string resumen = lblErrorRegistro.Text;
                int iDoc = resumen.IndexOf("Documento:", StringComparison.Ordinal);
                int iNom = resumen.IndexOf("Nombres:", StringComparison.Ordinal);
                int iApe = resumen.IndexOf("Apellidos:", StringComparison.Ordinal);
                int iCor = resumen.IndexOf("Correo:", StringComparison.Ordinal);
                int iTel = resumen.IndexOf("Teléfono:", StringComparison.Ordinal);
                int iUsu = resumen.IndexOf("Usuario:", StringComparison.Ordinal);
                int iCon = resumen.IndexOf("Contraseña:", StringComparison.Ordinal);

                Assert.True(iDoc >= 0 && iNom > iDoc && iApe > iNom && iCor > iApe && iTel > iCor && iUsu > iTel && iCon > iUsu,
                    $"El orden de validación no coincide con el formulario: {resumen}");
                Assert.True(lblErrorRegistro.Bottom < btnRegistrar.Top,
                    $"lblErrorRegistro ({lblErrorRegistro.Bottom}) se solapó con btnRegistrar ({btnRegistrar.Top})");
                Assert.True(btnRegistrar.Bottom <= pnlRegistroContenedor.ClientSize.Height,
                    $"btnRegistrar ({btnRegistrar.Bottom}) excedió pnlRegistroContenedor ({pnlRegistroContenedor.ClientSize.Height})");

                // 2. Llenar todos excepto correo inválido -> reporta solo Correo sin llamar a la API
                txtRegNumDoc.Text = "1-1234-5678";
                txtRegNombres.Text = "María José";
                txtRegApellidos.Text = "Solís Vega";
                txtRegEmail.Text = "correo-invalido";
                txtRegTel.Text = "8888-9999";
                txtRegUser.Text = "maria.solis";
                txtRegPass.Text = "Clave123";

                await frm.RegistrarCuentaAsync();

                Assert.Equal(0, solicitudesHttp);
                Assert.True(TieneEstadoVisiblePropio(lblErrorRegistro));
                Assert.Contains("Correo:", lblErrorRegistro.Text);
                Assert.DoesNotContain("Usuario:", lblErrorRegistro.Text);
                Assert.DoesNotContain("Contraseña:", lblErrorRegistro.Text);

                // 3. Restablecer limpia todos los errores
                var restablecer = typeof(FrmLogin).GetMethod(
                    "RestablecerEstadoTrasCierreSesion",
                    BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.NotNull(restablecer);
                restablecer!.Invoke(frm, null);
                Assert.False(TieneEstadoVisiblePropio(lblErrorRegistro));
            });
        }

        [Fact]
        public void FiltrosEstado_MuestranEtiquetasLegiblesSinAlterarValorApi()
        {
            EjecutarEnSta(() =>
            {
                var app = new HotelAppContext("http://localhost:5295");

                using var frmCheck = new FrmCheckInOut(app);
                var cboFiltroEstado = EncontrarControl<ComboBox>(frmCheck, "cboFiltroEstado");
                Assert.Equal("En espera de llegada", cboFiltroEstado.GetItemText("Confirmada"));
                Assert.Equal("Pendiente", cboFiltroEstado.GetItemText("PendientePago"));
                Assert.Equal("En curso", cboFiltroEstado.GetItemText("EnCurso"));
                cboFiltroEstado.SelectedItem = "Confirmada";
                Assert.Equal("Confirmada", cboFiltroEstado.SelectedItem);

                using var frmRest = new FrmRestauranteHuespedes(app);
                var cboFiltroCmd = EncontrarControl<ComboBox>(frmRest, "cboFiltroEstadoCmd");
                Assert.Equal("En cocina", cboFiltroCmd.GetItemText("EnCocina"));
                Assert.Equal("En camino", cboFiltroCmd.GetItemText("EnCamino"));
                cboFiltroCmd.SelectedItem = "EnCocina";
                Assert.Equal("EnCocina", cboFiltroCmd.SelectedItem);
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

        private static void EjecutarEnStaAsync(Func<Task> accion)
        {
            Exception? error = null;
            var hilo = new Thread(() =>
            {
                var syncCtx = new WindowsFormsSynchronizationContext();
                SynchronizationContext.SetSynchronizationContext(syncCtx);
                try
                {
                    using var ctx = new ApplicationContext();
                    Task? tarea = null;
                    syncCtx.Post(_ => tarea = EjecutarYFinalizarAsync(accion, ctx), null);

                    Application.Run(ctx);
                    tarea?.GetAwaiter().GetResult();
                }
                catch (Exception ex)
                {
                    error = ex;
                }
                finally
                {
                    SynchronizationContext.SetSynchronizationContext(null);
                    syncCtx.Dispose();
                }
            });
            hilo.SetApartmentState(ApartmentState.STA);
            hilo.Start();
            hilo.Join();

            if (error != null)
                ExceptionDispatchInfo.Capture(error).Throw();
        }

        private static async Task EjecutarYFinalizarAsync(Func<Task> accion, ApplicationContext ctx)
        {
            try
            {
                await accion();
            }
            finally
            {
                ctx.ExitThread();
            }
        }

        private static HttpResponseMessage JsonResponse(object payload, HttpStatusCode statusCode = HttpStatusCode.OK)
        {
            object body = (int)statusCode is >= 200 and < 300
                ? new { success = true, data = payload, error = string.Empty, statusCode = (int)statusCode }
                : payload;

            return new HttpResponseMessage(statusCode)
            {
                Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json")
            };
        }

        private sealed class DelegateHttpMessageHandler : HttpMessageHandler
        {
            private readonly Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> _handler;

            public DelegateHttpMessageHandler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> handler)
            {
                _handler = handler;
            }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
                _handler(request, cancellationToken);
        }
    }
}
