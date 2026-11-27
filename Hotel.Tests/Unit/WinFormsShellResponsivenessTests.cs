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
                    Assert.InRange(pnlMarca.Width, 340, 560);
                    Assert.True(tabAuth.Width > 300, $"tabAuth.Width={tabAuth.Width} en {tamano}");
                    Assert.True(tabAuth.Height > 300, $"tabAuth.Height={tabAuth.Height} en {tamano}");
                    Assert.True(lblNombreHotel.Bottom < btnDemoAdmin.Top,
                        $"lblNombreHotel ({lblNombreHotel.Bottom}) colisionó con btnDemoAdmin ({btnDemoAdmin.Top}) en {tamano}");
                    Assert.True(btnDemoAdmin.Bottom <= pnlMarca.ClientSize.Height,
                        $"btnDemoAdmin ({btnDemoAdmin.Bottom}) excedió pnlMarca ({pnlMarca.ClientSize.Height}) en {tamano}");
                    Assert.True(btnDemoCliente.Right <= pnlMarca.ClientSize.Width,
                        $"btnDemoCliente ({btnDemoCliente.Right}) excedió ancho de pnlMarca ({pnlMarca.ClientSize.Width}) en {tamano}");
                    Assert.True(pnlLoginContenedor.Width <= 460,
                        $"pnlLoginContenedor.Width={pnlLoginContenedor.Width} debe respetar máximo ~460px en {tamano}");
                    Assert.True(pnlRegistroContenedor.Width <= 460,
                        $"pnlRegistroContenedor.Width={pnlRegistroContenedor.Width} debe respetar máximo ~460px en {tamano}");

                    if (tamano == new Size(900, 600))
                        anchoMarcaMinimo = pnlMarca.Width;
                    if (tamano == new Size(1920, 1080))
                        anchoMarcaMaximo = pnlMarca.Width;
                }

                Assert.True(anchoMarcaMaximo > anchoMarcaMinimo,
                    $"pnlMarca debe escalar al agrandar ventana: 900x600={anchoMarcaMinimo}, 1920x1080={anchoMarcaMaximo}");
                Assert.True(pnlLoginContenedor.Left > 12,
                    $"pnlLoginContenedor debe centrarse en pantallas amplias (Left={pnlLoginContenedor.Left})");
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
                var flpAccesos = EncontrarControl<FlowLayoutPanel>(frm, "flpAccesos");
                var pnlSuperior = EncontrarControl<Panel>(frm, "pnlSuperior");
                var btnCerrarSesion = EncontrarControl<Button>(frm, "btnCerrarSesion");
                var lblTituloApp = EncontrarControl<Label>(frm, "lblTituloApp");
                var tlpInferior = EncontrarControl<TableLayoutPanel>(frm, "tlpInferior");

                Assert.True(pnlMenuLateral.AutoScroll);
                Assert.True(flpAccesos.AutoSize);
                Assert.True(flpAccesos.WrapContents);
                Assert.True(lblTituloApp.AutoEllipsis);

                var tamanos = new[]
                {
                    new Size(960, 620),
                    new Size(1366, 768),
                    new Size(1920, 1080)
                };

                int altoInferior620 = 0;
                int altoInferior1080 = 0;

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
                        altoInferior1080 = tlpInferior.Height;
                }

                Assert.True(altoInferior1080 > altoInferior620,
                    $"tlpInferior debe crecer en 1080p: 960x620={altoInferior620}, 1920x1080={altoInferior1080}");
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
