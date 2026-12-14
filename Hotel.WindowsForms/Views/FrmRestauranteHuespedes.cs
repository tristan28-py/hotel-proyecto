using Hotel.WindowsForms.Controllers;
using Hotel.WindowsForms.Helpers;
using Hotel.WindowsForms.Models;

namespace Hotel.WindowsForms.Views
{
    public partial class FrmRestauranteHuespedes : Form
    {
        private sealed record OpcionHabitacion(int Id, string Texto)
        {
            public override string ToString() => Texto;
        }

        private sealed record OpcionEstadia(int Id, string Texto)
        {
            public override string ToString() => Texto;
        }

        private readonly HotelAppContext? _app;
        private readonly RestauranteMvcController? _restCtrl;
        private readonly ReservacionesMvcController? _resCtrl;
        private readonly HabitacionesMvcController? _habCtrl;
        private readonly List<(PlatilloModel Platillo, int Cantidad)> _carrito = new();
        private readonly Dictionary<int, PlatilloModel> _platillosCache = new();
        private readonly List<PlatilloModel> _platillosCategoriaActual = new();

        private readonly Font _fontAnclaRestaurante = new("Georgia", 13.75f, FontStyle.Regular);
        private readonly Font _fontCardNombre = new("Segoe UI", 9.75f, FontStyle.Bold);
        private readonly Font _fontCardCategoria = new("Segoe UI", 7.75f, FontStyle.Bold);
        private readonly Font _fontCardDesc = new("Segoe UI", 8.25f);
        private readonly Font _fontCardPrecio = new("Segoe UI", 10f, FontStyle.Bold);
        private readonly Font _fontCardTag = new("Segoe UI", 7.75f, FontStyle.Bold);
        private readonly Font _fontGuiaPedido = new("Segoe UI", 8.5f, FontStyle.Regular);
        private readonly Font _fontTiempoEstimado = new("Segoe UI", 8.5f, FontStyle.Bold);
        private readonly Label _lblAnclaRestaurante;
        private readonly Label _lblTituloSeccionPedido;
        private readonly Label _lblGuiaPedido;
        private readonly Label _lblEstadiaCliente;
        private readonly Label _lblTiempoEstimado;
        private List<PedidoRestauranteModel> _comandasActuales = new();

        private int? _pedidoEnEdicionId;
        private bool _suscritoTiempoReal;
        private bool _actualizandoFiltros;
        private bool _actualizandoEstadias;
        private bool _actualizandoComandas;
        private bool _actualizandoHoraInterna;
        private bool _horaDeseadaPersonalizada;
        private bool _operacionEnCurso;
        private bool _refrescoEnCurso;
        private bool _refrescoPendiente;
        private int _versionMenu;
        private int _versionRenderMenu;
        private int _versionComandas;

        private bool EsCliente =>
            string.Equals(_app?.SesionActual?.Rol, "Cliente", StringComparison.OrdinalIgnoreCase);

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        internal Action<string, string, MessageBoxIcon>? NotificarUsuarioOverride { get; set; }

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        internal Func<string, string, DialogResult>? ConfirmarUsuarioOverride { get; set; }

        public FrmRestauranteHuespedes()
        {
            InitializeComponent();

            cboFiltroEstadoCmd.SelectedIndex = 0;
            _actualizandoHoraInterna = true;
            try
            {
                dtpFechaHoraDeseada.Value = ClampFechaPicker(DateTime.Now.AddMinutes(20), dtpFechaHoraDeseada);
            }
            finally
            {
                _actualizandoHoraInterna = false;
            }
            dtpFechaHoraDeseada.ValueChanged += (_, _) =>
            {
                if (!_actualizandoHoraInterna)
                    _horaDeseadaPersonalizada = true;
            };
            txtMesa.TextChanged += (_, _) =>
            {
                if (!_pedidoEnEdicionId.HasValue && rdoMesa.Checked)
                    ActualizarTextoAccionYGuia();
            };

            dtpCmdDesde.Value = DateTime.Today.AddDays(-7);
            dtpCmdDesde.Checked = false;
            dtpCmdHasta.Value = DateTime.Today;
            dtpCmdHasta.Checked = false;

            PoblarFiltroHabitaciones(new List<HabitacionModel>());

            UiTheme.ConfigurarColumnas(dgvCarrito,
                ("Nombre", "Platillo", 44, 120, null),
                ("Cantidad", "Cant.", 16, 48, null),
                ("Precio", "Precio", 20, 92, "C2"),
                ("Subtotal", "Subtotal", 20, 96, "C2"));

            UiTheme.ConfigurarColumnas(dgvComandas,
                ("Id", "#", 8, 36, null),
                ("HabitacionNumero", "Hab.", 10, 48, null),
                ("ClienteNombre", "Huésped", 20, 86, null),
                ("FechaHoraDeseada", "Entrega", 18, 96, null),
                ("EstadoPedido", "Estado", 18, 92, null),
                ("Total", "Total", 14, 96, "C2"),
                ("EsRoomService", "Room", 12, 48, null));
            dgvComandas.CellFormatting += dgvComandas_CellFormatting;

            UiTheme.AplicarEstiloFormulario(this);
            UiTheme.ConfigurarFormatoEstado(cboFiltroEstadoCmd);

            UiTheme.ConfigurarBarraFiltros(flpFiltroMenu);
            UiTheme.ConfigurarBarraFiltros(flpFiltrosComandas);
            flpFiltrosComandas.Padding = new Padding(6, 3, 6, 3);
            UiTheme.ConfigurarBarraFiltros(flpAccionesComandas);
            flpAccionesComandas.BackColor = UiTheme.SuperficieElevada;
            flpAccionesComandas.Padding = new Padding(2, 2, 2, 2);

            // Único encabezado Georgia ancla de la vista en el panel de menú
            _lblAnclaRestaurante = new Label
            {
                Name = "lblAnclaRestaurante",
                Text = "Restaurante y operación de comandas",
                Font = _fontAnclaRestaurante,
                ForeColor = UiTheme.AccionPrimaria,
                BackColor = UiTheme.SuperficieBase,
                Dock = DockStyle.Top,
                Height = LogicalToDeviceUnits(32),
                Padding = new Padding(LogicalToDeviceUnits(4), LogicalToDeviceUnits(2), 0, LogicalToDeviceUnits(4)),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };
            splitPrincipal.Panel1.Controls.Add(_lblAnclaRestaurante);
            splitPrincipal.Panel1.Controls.SetChildIndex(flpMenu, 0);
            splitPrincipal.Panel1.Controls.SetChildIndex(flpFiltroMenu, 1);
            splitPrincipal.Panel1.Controls.SetChildIndex(_lblAnclaRestaurante, 2);

            // Jerarquía estricta: 1 CTA primario para enviar pedido; auxiliares y filtros en secundario/terciario
            UiTheme.EstilizarBotonTerciario(btnActualizarMenu);
            UiTheme.EstilizarBotonPrimario(btnEnviarPedido, IconKind.Utensils);
            UiTheme.EstilizarBotonTerciario(btnLimpiarCarrito);
            flpAccionesPedido.Controls.SetChildIndex(btnEnviarPedido, 0);
            flpAccionesPedido.Controls.SetChildIndex(btnLimpiarCarrito, 1);
            btnEnviarPedido.Margin = new Padding(0, 3, LogicalToDeviceUnits(8), 3);
            btnLimpiarCarrito.Margin = new Padding(0, 3, 0, 3);

            UiTheme.EstilizarBotonSecundario(btnFiltrarCmd);
            UiTheme.EstilizarBotonTerciario(btnLimpiarCmd);

            int altoBtnCmd = LogicalToDeviceUnits(26);
            btnCocina.Size = new Size(LogicalToDeviceUnits(72), altoBtnCmd);
            btnCamino.Size = new Size(LogicalToDeviceUnits(74), altoBtnCmd);
            btnEntregado.Size = new Size(LogicalToDeviceUnits(74), altoBtnCmd);
            btnEditarCmd.Size = new Size(LogicalToDeviceUnits(64), altoBtnCmd);
            btnCancelarCmd.Size = new Size(LogicalToDeviceUnits(68), altoBtnCmd);
            foreach (Button bCmd in new[] { btnCocina, btnCamino, btnEntregado, btnEditarCmd, btnCancelarCmd })
                bCmd.Margin = new Padding(0, 1, LogicalToDeviceUnits(4), 1);

            UiTheme.EstilizarBotonSecundario(btnCocina);
            UiTheme.EstilizarBotonSecundario(btnCamino);
            UiTheme.EstilizarBotonSecundario(btnEntregado);
            UiTheme.EstilizarBotonTerciario(btnEditarCmd);
            UiTheme.EstilizarBotonPeligro(btnCancelarCmd);

            btnEnviarPedido.Text = "Pedir a habitación";
            rdoRoomService.Text = "A mi habitación (+10%)";
            rdoMesa.Text = "Mesa en salón (auto)";
            btnCocina.Text = "En cocina";
            btnCamino.Text = "En camino";
            btnEntregado.Text = "Entregado";
            lblComandas.Font = UiTheme.FuenteSeccion;
            lblComandas.ForeColor = UiTheme.TextoPrimario;
            lblComandas.Text = "B. Comandas activas y seguimiento";
            lblHuesped.Text = "Estadía activa:";
            lblCategoria.Text = "Categoría:";

            _lblTituloSeccionPedido = new Label
            {
                Name = "lblTituloSeccionPedido",
                Text = "A. Armar y enviar pedido",
                Font = UiTheme.FuenteSeccion,
                ForeColor = UiTheme.TextoPrimario,
                AutoSize = true,
                Location = new Point(LogicalToDeviceUnits(12), LogicalToDeviceUnits(8))
            };
            _lblGuiaPedido = new Label
            {
                Name = "lblGuiaPedido",
                Location = new Point(LogicalToDeviceUnits(12), LogicalToDeviceUnits(30)),
                Size = new Size(Math.Max(LogicalToDeviceUnits(220), pnlPedido.ClientSize.Width - LogicalToDeviceUnits(24)), LogicalToDeviceUnits(26)),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = UiTheme.SuperficieBase,
                ForeColor = UiTheme.AccionPrimaria,
                Font = _fontGuiaPedido,
                Padding = new Padding(LogicalToDeviceUnits(8), LogicalToDeviceUnits(3), LogicalToDeviceUnits(8), LogicalToDeviceUnits(3)),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };

            // Reacomodar controles de la sección A con respiración limpia debajo del título y guía
            int dy = LogicalToDeviceUnits(16);
            lblHuesped.Location = new Point(lblHuesped.Left, LogicalToDeviceUnits(48) + dy);
            cboEstadiaActiva.Location = new Point(cboEstadiaActiva.Left, LogicalToDeviceUnits(70) + dy);
            _lblEstadiaCliente = new Label
            {
                Name = "lblEstadiaCliente",
                Location = cboEstadiaActiva.Location,
                Size = cboEstadiaActiva.Size,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BorderStyle = BorderStyle.FixedSingle,
                Font = _fontGuiaPedido,
                Padding = new Padding(LogicalToDeviceUnits(8), 0, LogicalToDeviceUnits(8), 0),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true,
                Visible = false
            };
            rdoRoomService.Location = new Point(rdoRoomService.Left, LogicalToDeviceUnits(99) + dy);
            rdoMesa.Location = new Point(rdoMesa.Left, LogicalToDeviceUnits(99) + dy);
            lblMesa.Location = new Point(lblMesa.Left, LogicalToDeviceUnits(128) + dy);
            txtMesa.Location = new Point(txtMesa.Left, LogicalToDeviceUnits(124) + dy);
            lblFechaHoraDeseada.Location = new Point(lblFechaHoraDeseada.Left, LogicalToDeviceUnits(157) + dy);
            dtpFechaHoraDeseada.Location = new Point(dtpFechaHoraDeseada.Left, LogicalToDeviceUnits(153) + dy);
            txtInstrucciones.Location = new Point(txtInstrucciones.Left, LogicalToDeviceUnits(184) + dy);
            dgvCarrito.Location = new Point(dgvCarrito.Left, LogicalToDeviceUnits(214) + dy);

            _lblTiempoEstimado = new Label
            {
                Name = "lblTiempoEstimado",
                Location = new Point(LogicalToDeviceUnits(12), LogicalToDeviceUnits(314) + dy),
                Size = new Size(Math.Max(LogicalToDeviceUnits(220), pnlPedido.ClientSize.Width - LogicalToDeviceUnits(24)), LogicalToDeviceUnits(19)),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                ForeColor = UiTheme.AccionPrimaria,
                Font = _fontTiempoEstimado,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };
            lblTotalPedido.Location = new Point(lblTotalPedido.Left, LogicalToDeviceUnits(336) + dy);
            flpAccionesPedido.Location = new Point(flpAccionesPedido.Left, LogicalToDeviceUnits(360) + dy);

            pnlPedido.Controls.Add(_lblTituloSeccionPedido);
            pnlPedido.Controls.Add(_lblTiempoEstimado);
            pnlPedido.Controls.Add(_lblEstadiaCliente);
            pnlPedido.Controls.Add(_lblGuiaPedido);

            Resize += (_, _) => AjustarSplits();
            splitPrincipal.SizeChanged += (_, _) => AjustarSplits();
            splitDerecho.SizeChanged += (_, _) => AjustarSplitDerecho();
            pnlPedido.SizeChanged += (_, _) => ActualizarAnchoAccionesPedido();

            Disposed += (_, _) =>
            {
                DesuscribirTiempoReal();
                UiTheme.LimpiarControlesConDispose(flpMenu);
                _fontAnclaRestaurante.Dispose();
                _fontCardNombre.Dispose();
                _fontCardCategoria.Dispose();
                _fontCardDesc.Dispose();
                _fontCardPrecio.Dispose();
                _fontCardTag.Dispose();
                _fontGuiaPedido.Dispose();
                _fontTiempoEstimado.Dispose();
            };

            AjustarSplits();
            ActualizarAnchoAccionesPedido();
            ActualizarModoEntregaUI(asignarMesaSiVacio: false);
            ActualizarTotalCarrito();
            ActualizarBotonesComanda();
        }

        public FrmRestauranteHuespedes(HotelAppContext app) : this()
        {
            ArgumentNullException.ThrowIfNull(app);
            _app = app;
            _restCtrl = new RestauranteMvcController(app.Api);
            _resCtrl = new ReservacionesMvcController(app.Api);
            _habCtrl = new HabitacionesMvcController(app.Api);

            if (EsCliente)
            {
                _lblAnclaRestaurante.Text = "Gastronomía y servicio a la habitación";
                _lblTituloSeccionPedido.Text = "A. Armar y enviar su pedido";
                lblHuesped.Text = "Su estadía activa:";
                btnCocina.Visible = false;
                btnCamino.Visible = false;
                btnEntregado.Visible = false;
                lblFiltroHabCmd.Visible = false;
                cboFiltroHabCmd.Visible = false;
                lblCmdDesde.Visible = false;
                dtpCmdDesde.Visible = false;
                lblCmdHasta.Visible = false;
                dtpCmdHasta.Visible = false;
                btnLimpiarCmd.Visible = false;
                btnFiltrarCmd.Text = "Actualizar";
                btnFiltrarCmd.Size = new Size(LogicalToDeviceUnits(104), LogicalToDeviceUnits(26));
                UiTheme.EstilizarBotonTerciario(btnFiltrarCmd);
                lblComandas.Text = "B. Seguimiento de mis pedidos";
                ActualizarSelectorEstadiaCliente();
                ActualizarModoEntregaUI(asignarMesaSiVacio: false);
                ActualizarBotonesComanda();
            }

            _app.Realtime.RestauranteActualizado += OnTiempoReal;
            _app.Realtime.ReservacionesActualizadas += OnTiempoReal;
            _suscritoTiempoReal = true;
        }

        private void AjustarSplits()
        {
            if (IsDisposed || splitPrincipal.IsDisposed)
                return;

            int minPanel1 = LogicalToDeviceUnits(250);
            int minPanel2 = LogicalToDeviceUnits(360);
            int anchoDerecho = Math.Clamp(
                (int)(splitPrincipal.Width * 0.54),
                LogicalToDeviceUnits(390),
                LogicalToDeviceUnits(600));
            int distanciaPrincipal = Math.Max(minPanel1, splitPrincipal.Width - anchoDerecho);
            UiTheme.AjustarSplitSeguro(splitPrincipal, distanciaPrincipal, minPanel1, minPanel2);
            AjustarSplitDerecho();
        }

        private void AjustarSplitDerecho()
        {
            if (IsDisposed || splitDerecho.IsDisposed)
                return;

            int minTop = LogicalToDeviceUnits(160);
            int minBottom = LogicalToDeviceUnits(260);
            int distancia = Math.Max(minTop, (int)(splitDerecho.Height * 0.39));
            UiTheme.AjustarSplitSeguro(splitDerecho, distancia, minTop, minBottom);
        }

        private void ActualizarAnchoAccionesPedido()
        {
            if (IsDisposed || pnlPedido.IsDisposed || flpAccionesPedido.IsDisposed)
                return;

            int ancho = Math.Max(LogicalToDeviceUnits(220), pnlPedido.ClientSize.Width - LogicalToDeviceUnits(24));
            var nuevoMax = new Size(ancho, 0);
            if (flpAccionesPedido.MaximumSize != nuevoMax)
                flpAccionesPedido.MaximumSize = nuevoMax;
        }

        private void DesuscribirTiempoReal()
        {
            if (!_suscritoTiempoReal || _app == null)
                return;

            _app.Realtime.RestauranteActualizado -= OnTiempoReal;
            _app.Realtime.ReservacionesActualizadas -= OnTiempoReal;
            _suscritoTiempoReal = false;
        }

        private async void FrmRestauranteHuespedes_Load(object? sender, EventArgs e)
        {
            try
            {
                await CargarDatosAsync(mostrarErrores: true);
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"No se pudieron cargar los datos del restaurante: {ex.Message}");
            }
        }

        private void FrmRestauranteHuespedes_FormClosed(object? sender, FormClosedEventArgs e)
        {
            DesuscribirTiempoReal();
        }

        private void OnTiempoReal()
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            try
            {
                BeginInvoke(new Action(async () =>
                {
                    if (IsDisposed || !IsHandleCreated)
                        return;

                    try
                    {
                        await RefrescarDesdeTiempoRealAsync();
                    }
                    catch (Exception)
                    {
                        // Evitar cuadros modales disruptivos en sincronización de fondo.
                    }
                }));
            }
            catch (ObjectDisposedException)
            {
            }
            catch (InvalidOperationException)
            {
            }
        }

        private async Task RefrescarDesdeTiempoRealAsync()
        {
            if (_refrescoEnCurso)
            {
                _refrescoPendiente = true;
                return;
            }

            _refrescoEnCurso = true;
            try
            {
                do
                {
                    _refrescoPendiente = false;
                    await CargarDatosAsync(mostrarErrores: false, desdeTiempoReal: true);
                }
                while (_refrescoPendiente && !IsDisposed);
            }
            finally
            {
                _refrescoEnCurso = false;
            }
        }

        private async void cboCategoria_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_actualizandoFiltros)
                return;

            try
            {
                await CargarMenuAsync(mostrarErrores: true);
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"No se pudo cargar el menú de la categoría: {ex.Message}");
            }
        }

        private void txtBuscarPlatillo_TextChanged(object? sender, EventArgs e)
        {
            RenderizarMenuCards();
        }

        private async void btnActualizarMenu_Click(object? sender, EventArgs e)
        {
            if (!btnActualizarMenu.Enabled)
                return;

            btnActualizarMenu.Enabled = false;
            try
            {
                await CargarDatosAsync(mostrarErrores: true);
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"No se pudo actualizar el restaurante: {ex.Message}");
            }
            finally
            {
                if (!IsDisposed && !btnActualizarMenu.IsDisposed)
                    btnActualizarMenu.Enabled = !_operacionEnCurso;
            }
        }

        private async void cboEstadiaActiva_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_actualizandoEstadias || _pedidoEnEdicionId.HasValue || !EsCliente)
                return;

            try
            {
                await CargarComandasAsync(mostrarErrores: true);
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"No se pudieron actualizar sus pedidos: {ex.Message}");
            }
        }

        private void rdoRoomService_CheckedChanged(object? sender, EventArgs e)
        {
            ActualizarModoEntregaUI(asignarMesaSiVacio: !_pedidoEnEdicionId.HasValue);
            ActualizarTotalCarrito();
        }

        private void ActualizarModoEntregaUI(bool asignarMesaSiVacio)
        {
            bool enMesa = rdoMesa.Checked;
            txtMesa.Enabled = enMesa;
            txtMesa.ReadOnly = enMesa && EsCliente;
            lblMesa.Text = enMesa ? "Mesa asignada:" : "Número de mesa:";

            if (enMesa)
            {
                if (asignarMesaSiVacio && string.IsNullOrWhiteSpace(txtMesa.Text))
                    txtMesa.Text = ObtenerSiguienteMesaDisponible();
            }
            else if (!_pedidoEnEdicionId.HasValue)
            {
                txtMesa.Clear();
            }

            ActualizarTextoAccionYGuia();
        }

        internal string ObtenerSiguienteMesaDisponible()
        {
            var ocupadas = _comandasActuales
                .Where(p => !p.EsRoomService &&
                            !string.IsNullOrWhiteSpace(p.NumeroMesa) &&
                            (string.Equals(p.EstadoPedido, "Recibido", StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(p.EstadoPedido, "EnCocina", StringComparison.OrdinalIgnoreCase)))
                .Select(p => p.NumeroMesa!.Trim())
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            for (int n = 1; n <= 15; n++)
            {
                string candidata = $"M-{n:00}";
                if (!ocupadas.Contains(candidata))
                    return candidata;
            }

            return "M-01";
        }

        internal int CalcularMinutosEstimadosCarrito()
        {
            if (_carrito.Count == 0)
                return 0;

            int maxPrep = _carrito.Max(x => Math.Max(4, x.Platillo.TiempoPreparacionMinutos > 0 ? x.Platillo.TiempoPreparacionMinutos : 12));
            int unidadesExtra = Math.Max(0, _carrito.Sum(x => x.Cantidad) - 1);
            int extraVolumen = Math.Min(12, unidadesExtra * 2);
            int traslado = rdoRoomService.Checked ? 5 : 0;
            return maxPrep + extraVolumen + traslado;
        }

        private void ActualizarTextoAccionYGuia()
        {
            if (_lblGuiaPedido == null || btnEnviarPedido.IsDisposed)
                return;

            if (_pedidoEnEdicionId.HasValue)
            {
                _lblGuiaPedido.Text = $"Editando pedido #{_pedidoEnEdicionId.Value}. Ajuste sus platillos o entrega y guarde los cambios.";
                return;
            }

            string mesaMostrar = string.IsNullOrWhiteSpace(txtMesa.Text)
                ? "salón"
                : txtMesa.Text.Trim();

            btnEnviarPedido.Text = rdoRoomService.Checked
                ? "Pedir a habitación"
                : $"Pedir en mesa {mesaMostrar}";

            if (_app != null && cboEstadiaActiva.Items.Count == 0)
            {
                _lblGuiaPedido.Text = EsCliente
                    ? "Su reservación está en espera de llegada. Cuando Recepción active su ingreso al hotel, podrá ordenar desde aquí."
                    : "No hay huéspedes con estadía en curso actualmente.";
            }
            else if (_carrito.Count == 0)
            {
                _lblGuiaPedido.Text = "Paso 1 de 2: elija platillos o bebidas del menú con '+ Agregar'.";
            }
            else
            {
                _lblGuiaPedido.Text = rdoRoomService.Checked
                    ? "Paso 2 de 2: confirme el envío directo a la habitación."
                    : $"Paso 2 de 2: mesa {mesaMostrar} asignada automáticamente en salón.";
            }
        }

        private void btnLimpiarCarrito_Click(object? sender, EventArgs e)
        {
            SalirModoEdicion(limpiarCarrito: true);
        }

        private void dgvCarrito_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _carrito.Count)
                return;

            var item = _carrito[e.RowIndex];
            if (item.Cantidad > 1)
                _carrito[e.RowIndex] = (item.Platillo, item.Cantidad - 1);
            else
                _carrito.RemoveAt(e.RowIndex);
            ActualizarTotalCarrito();
        }

        private async void btnEnviarPedido_Click(object? sender, EventArgs e)
        {
            try
            {
                await EnviarPedidoAsync();
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al enviar el pedido: {ex.Message}");
            }
        }

        private async void btnFiltrarCmd_Click(object? sender, EventArgs e)
        {
            try
            {
                await CargarComandasAsync(mostrarErrores: true);
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al filtrar comandas: {ex.Message}");
            }
        }

        private async void btnLimpiarCmd_Click(object? sender, EventArgs e)
        {
            try
            {
                RestablecerFiltrosComandas();
                await CargarComandasAsync(mostrarErrores: true);
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al limpiar los filtros de comandas: {ex.Message}");
            }
        }

        private void dgvComandas_SelectionChanged(object? sender, EventArgs e)
        {
            if (_actualizandoComandas)
                return;

            ActualizarBotonesComanda();
        }

        private static void dgvComandas_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (sender is DataGridView grid &&
                e.RowIndex >= 0 &&
                e.ColumnIndex >= 0 &&
                grid.Columns[e.ColumnIndex].DataPropertyName == "FechaHoraDeseada" &&
                e.Value is DateTime dt)
            {
                if (dt == DateTime.MinValue)
                {
                    e.Value = "-";
                }
                else
                {
                    DateTime local = dt.Kind == DateTimeKind.Unspecified
                        ? DateTime.SpecifyKind(dt, DateTimeKind.Utc).ToLocalTime()
                        : dt.ToLocalTime();
                    e.Value = local.ToString("dd/MM HH:mm");
                }
                e.FormattingApplied = true;
            }
        }

        private async void btnCocina_Click(object? sender, EventArgs e)
        {
            try
            {
                await AvanzarComandaAsync("EnCocina");
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al cambiar el estado de la comanda: {ex.Message}");
            }
        }

        private async void btnCamino_Click(object? sender, EventArgs e)
        {
            try
            {
                await AvanzarComandaAsync("EnCamino");
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al cambiar el estado de la comanda: {ex.Message}");
            }
        }

        private async void btnEntregado_Click(object? sender, EventArgs e)
        {
            try
            {
                await AvanzarComandaAsync("Entregado");
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al cambiar el estado de la comanda: {ex.Message}");
            }
        }

        private void btnEditarCmd_Click(object? sender, EventArgs e)
        {
            EditarComandaSeleccionada();
        }

        private async void btnCancelarCmd_Click(object? sender, EventArgs e)
        {
            try
            {
                await CancelarComandaSeleccionadaAsync();
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al cancelar el pedido: {ex.Message}");
            }
        }

        private void RestablecerFiltrosComandas()
        {
            if (cboFiltroEstadoCmd.Items.Count > 0)
                cboFiltroEstadoCmd.SelectedIndex = 0;

            dtpCmdDesde.Checked = false;
            dtpCmdHasta.Checked = false;

            if (cboFiltroHabCmd.Items.Count > 0)
                cboFiltroHabCmd.SelectedIndex = 0;
        }

        private void PoblarFiltroHabitaciones(List<HabitacionModel> habitaciones)
        {
            int habPrevia = cboFiltroHabCmd.SelectedValue is int idPrev ? idPrev : 0;
            var opciones = new List<OpcionHabitacion> { new(0, "Todas las hab.") };
            opciones.AddRange(habitaciones
                .OrderBy(h => h.Numero, StringComparer.OrdinalIgnoreCase)
                .Select(h => new OpcionHabitacion(
                    h.Id,
                    string.IsNullOrWhiteSpace(h.TipoHabitacionNombre)
                        ? $"Hab. {h.Numero}"
                        : $"Hab. {h.Numero} - {h.TipoHabitacionNombre}")));

            _actualizandoFiltros = true;
            try
            {
                cboFiltroHabCmd.DataSource = null;
                cboFiltroHabCmd.DisplayMember = nameof(OpcionHabitacion.Texto);
                cboFiltroHabCmd.ValueMember = nameof(OpcionHabitacion.Id);
                cboFiltroHabCmd.DataSource = opciones;

                if (habPrevia > 0 && opciones.Any(o => o.Id == habPrevia))
                    cboFiltroHabCmd.SelectedValue = habPrevia;
                else if (cboFiltroHabCmd.Items.Count > 0)
                    cboFiltroHabCmd.SelectedIndex = 0;
            }
            finally
            {
                _actualizandoFiltros = false;
            }
        }

        internal async Task CargarDatosAsync(bool mostrarErrores = true, bool desdeTiempoReal = false)
        {
            if (_restCtrl == null || _resCtrl == null)
                return;

            var catsRes = await _restCtrl.ListarCategoriasAsync(soloActivas: true);
            if (IsDisposed)
                return;

            if (catsRes.Success && catsRes.Data != null)
            {
                int catPrevia = cboCategoria.SelectedValue is int idCat ? idCat : 0;
                var cats = new List<CategoriaPlatilloModel> { new() { Id = 0, Nombre = "Todas las categorías" } };
                cats.AddRange(catsRes.Data);

                _actualizandoFiltros = true;
                try
                {
                    cboCategoria.DataSource = null;
                    cboCategoria.DisplayMember = nameof(CategoriaPlatilloModel.Nombre);
                    cboCategoria.ValueMember = nameof(CategoriaPlatilloModel.Id);
                    cboCategoria.DataSource = cats;

                    if (cats.Any(c => c.Id == catPrevia))
                        cboCategoria.SelectedValue = catPrevia;
                    else if (cboCategoria.Items.Count > 0)
                        cboCategoria.SelectedIndex = 0;
                }
                finally
                {
                    _actualizandoFiltros = false;
                }
            }
            else if (mostrarErrores)
            {
                NotificarUsuario(
                    ObtenerMensajeError(catsRes.Error, "No se pudieron cargar las categorías del menú."),
                    "Menú del restaurante",
                    MessageBoxIcon.Warning);
            }

            if (!EsCliente && _habCtrl != null)
            {
                var habsRes = await _habCtrl.ListarHabitacionesAsync();
                if (IsDisposed)
                    return;

                if (habsRes.Success && habsRes.Data != null)
                {
                    PoblarFiltroHabitaciones(habsRes.Data);
                }
                else if (mostrarErrores)
                {
                    NotificarUsuario(
                        ObtenerMensajeError(habsRes.Error, "No se pudo cargar el listado de habitaciones para filtrar comandas."),
                        "Filtro de habitaciones",
                        MessageBoxIcon.Warning);
                }
            }

            int? clienteId = EsCliente ? _app?.SesionActual?.ClienteId : null;
            var enCursoRes = await _resCtrl.BuscarAsync(estado: "EnCurso", clienteId: clienteId);
            if (IsDisposed)
                return;

            if (enCursoRes.Success && enCursoRes.Data != null)
            {
                int? estadiaPrevia = cboEstadiaActiva.SelectedValue is int idEst ? idEst : null;
                var items = enCursoRes.Data.Select(r => new OpcionEstadia(
                    r.Id,
                    $"Hab. {r.HabitacionNumero} - {r.ClienteNombreCompleto} ({r.Codigo})")).ToList();

                _actualizandoEstadias = true;
                try
                {
                    cboEstadiaActiva.DataSource = null;
                    cboEstadiaActiva.DisplayMember = nameof(OpcionEstadia.Texto);
                    cboEstadiaActiva.ValueMember = nameof(OpcionEstadia.Id);
                    cboEstadiaActiva.DataSource = items;

                    if (estadiaPrevia.HasValue && items.Any(x => x.Id == estadiaPrevia.Value))
                        cboEstadiaActiva.SelectedValue = estadiaPrevia.Value;
                }
                finally
                {
                    _actualizandoEstadias = false;
                }
            }
            else if (mostrarErrores)
            {
                NotificarUsuario(
                    ObtenerMensajeError(enCursoRes.Error, "No se pudieron cargar las estadías activas."),
                    "Estadías activas",
                    MessageBoxIcon.Warning);
            }

            ActualizarSelectorEstadiaCliente();
            await CargarMenuAsync(mostrarErrores);
            await CargarComandasAsync(mostrarErrores, desdeTiempoReal);
            ActualizarTextoAccionYGuia();
        }

        private void ActualizarSelectorEstadiaCliente()
        {
            if (IsDisposed || _lblEstadiaCliente == null || _lblEstadiaCliente.IsDisposed || cboEstadiaActiva.IsDisposed)
                return;

            if (!EsCliente)
            {
                cboEstadiaActiva.Visible = true;
                _lblEstadiaCliente.Visible = false;
                return;
            }

            if (cboEstadiaActiva.Items.Count == 0)
            {
                cboEstadiaActiva.Visible = false;
                _lblEstadiaCliente.Bounds = cboEstadiaActiva.Bounds;
                _lblEstadiaCliente.BackColor = UiTheme.Primitivos.AvisoFondo;
                _lblEstadiaCliente.ForeColor = UiTheme.Primitivos.AvisoTexto;
                _lblEstadiaCliente.Text = "Sin estadía activa — si ya reservó, está en espera de llegada en Recepción.";
                _lblEstadiaCliente.Visible = true;
            }
            else if (cboEstadiaActiva.Items.Count == 1)
            {
                cboEstadiaActiva.Visible = false;
                _lblEstadiaCliente.Bounds = cboEstadiaActiva.Bounds;
                _lblEstadiaCliente.BackColor = UiTheme.Primitivos.ExitoFondo;
                _lblEstadiaCliente.ForeColor = UiTheme.Primitivos.ExitoTexto;
                _lblEstadiaCliente.Text = cboEstadiaActiva.Text;
                _lblEstadiaCliente.Visible = true;
            }
            else
            {
                _lblEstadiaCliente.Visible = false;
                cboEstadiaActiva.Visible = true;
            }
        }

        internal async Task CargarMenuAsync(bool mostrarErrores = true)
        {
            if (_restCtrl == null)
                return;

            int version = ++_versionMenu;
            int? catId = cboCategoria.SelectedValue is int id && id > 0 ? id : null;
            var res = await _restCtrl.ListarPlatillosAsync(catId, soloDisponibles: true);
            if (IsDisposed || version != _versionMenu)
                return;

            if (!res.Success || res.Data == null)
            {
                if (mostrarErrores)
                {
                    NotificarUsuario(
                        ObtenerMensajeError(res.Error, "No se pudo cargar el menú de platillos."),
                        "Menú del restaurante",
                        MessageBoxIcon.Warning);
                }
                return;
            }

            _platillosCategoriaActual.Clear();
            foreach (var p in res.Data)
            {
                _platillosCache[p.Id] = p;
                _platillosCategoriaActual.Add(p);
            }

            RenderizarMenuCards();
        }

        private void RenderizarMenuCards()
        {
            if (IsDisposed || flpMenu.IsDisposed)
                return;

            int versionRender = ++_versionRenderMenu;
            string filtroTexto = txtBuscarPlatillo.Text.Trim();
            IEnumerable<PlatilloModel> visibles = string.IsNullOrWhiteSpace(filtroTexto)
                ? _platillosCategoriaActual
                : _platillosCategoriaActual.Where(p =>
                    (p.Nombre?.Contains(filtroTexto, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (p.Descripcion?.Contains(filtroTexto, StringComparison.OrdinalIgnoreCase) ?? false));

            int cardW = LogicalToDeviceUnits(266);
            int cardH = LogicalToDeviceUnits(258);
            int cardMargin = LogicalToDeviceUnits(8);
            int fotoInset = LogicalToDeviceUnits(1);
            int fotoW = cardW - (fotoInset * 2);
            int fotoH = LogicalToDeviceUnits(108);
            int padX = LogicalToDeviceUnits(14);
            int contentW = cardW - (padX * 2);
            int badgeRightMargin = LogicalToDeviceUnits(20);
            int badgeTop = LogicalToDeviceUnits(8);
            int badgePadX = LogicalToDeviceUnits(12);
            int badgePadY = LogicalToDeviceUnits(4);
            int badgeMinH = LogicalToDeviceUnits(20);
            float badgeRadius = LogicalToDeviceUnits(10);
            float fotoRadius = LogicalToDeviceUnits(7);
            int yNombre = LogicalToDeviceUnits(118);
            int hNombre = LogicalToDeviceUnits(21);
            int yCat = LogicalToDeviceUnits(140);
            int hCat = LogicalToDeviceUnits(16);
            int yDesc = LogicalToDeviceUnits(158);
            int hDesc = LogicalToDeviceUnits(38);
            int yPrecio = LogicalToDeviceUnits(212);
            int wPrecio = LogicalToDeviceUnits(122);
            int hPrecio = LogicalToDeviceUnits(26);
            int xBtn = padX + wPrecio + LogicalToDeviceUnits(6);
            int yBtn = LogicalToDeviceUnits(208);
            int wBtn = cardW - xBtn - padX;
            int hBtn = LogicalToDeviceUnits(34);

            var fotosPendientes = new List<(PlatilloModel Platillo, Panel PanelFoto, Action<Image> AsignarFoto)>();

            UiTheme.LimpiarControlesConDispose(flpMenu);
            flpMenu.SuspendLayout();
            try
            {
                foreach (var p in visibles)
                {
                    Image fotoActual = ImagenPlatilloHelper.ObtenerImagenInicialPlatillo(p.ImagenUrl, p.CategoriaNombre);

                    var card = new Panel
                    {
                        Width = cardW,
                        Height = cardH,
                        BackColor = Color.White,
                        Margin = new Padding(cardMargin)
                    };
                    UiTheme.EstilizarPanelTarjeta(card);

                    var pnlFoto = new Panel
                    {
                        Location = new Point(fotoInset, fotoInset),
                        Size = new Size(fotoW, fotoH),
                        BackColor = UiTheme.SuperficieLino
                    };
                    UiTheme.HabilitarDoubleBuffer(pnlFoto);
                    pnlFoto.Paint += (_, pe) =>
                    {
                        if (IsDisposed || pnlFoto.IsDisposed)
                            return;

                        var g = pe.Graphics;
                        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                        var rect = new Rectangle(0, 0, pnlFoto.Width, pnlFoto.Height);
                        UiTheme.DibujarImagenCover(g, fotoActual, rect, radioSuperior: fotoRadius);

                        string tagTiempo = $"{p.TiempoPreparacionMinutos} min";
                        var sz = TextRenderer.MeasureText(tagTiempo, _fontCardTag);
                        int badgeW = sz.Width + badgePadX;
                        int badgeH = Math.Max(badgeMinH, sz.Height + badgePadY);
                        var tRect = new RectangleF(pnlFoto.Width - sz.Width - badgeRightMargin, badgeTop, badgeW, badgeH);
                        using var tPath = UiTheme.CrearRutaRedondeada(tRect, badgeRadius);
                        using var tBg = new SolidBrush(Color.FromArgb(185, 22, 37, 32));
                        g.FillPath(tBg, tPath);
                        TextRenderer.DrawText(g, tagTiempo, _fontCardTag, Rectangle.Round(tRect), Color.White,
                            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    };

                    var lblNombre = new Label
                    {
                        Text = p.Nombre,
                        Font = _fontCardNombre,
                        ForeColor = UiTheme.TextoOscuro,
                        Location = new Point(padX, yNombre),
                        Size = new Size(contentW, hNombre),
                        AutoEllipsis = true
                    };
                    var lblCat = new Label
                    {
                        Text = p.CategoriaNombre ?? "Cocina",
                        ForeColor = UiTheme.TextoSecundario,
                        Font = _fontCardCategoria,
                        Location = new Point(padX, yCat),
                        Size = new Size(contentW, hCat),
                        AutoEllipsis = true
                    };
                    var lblDesc = new Label
                    {
                        Text = p.Descripcion ?? string.Empty,
                        ForeColor = UiTheme.TextoSuave,
                        Font = _fontCardDesc,
                        Location = new Point(padX, yDesc),
                        Size = new Size(contentW, hDesc),
                        AutoEllipsis = true
                    };
                    var lblPrecio = new Label
                    {
                        Text = $"{p.Precio:C2}",
                        ForeColor = UiTheme.TextoOscuro,
                        Font = _fontCardPrecio,
                        Location = new Point(padX, yPrecio),
                        Size = new Size(wPrecio, hPrecio),
                        AutoEllipsis = true
                    };
                    var btnAgregar = new Button
                    {
                        Text = "+ Agregar",
                        Location = new Point(xBtn, yBtn),
                        Size = new Size(wBtn, hBtn)
                    };
                    UiTheme.EstilizarBotonSecundario(btnAgregar);
                    btnAgregar.Click += (_, _) => AgregarAlCarrito(p);

                    card.Controls.AddRange([btnAgregar, lblPrecio, lblDesc, lblCat, lblNombre, pnlFoto]);
                    flpMenu.Controls.Add(card);

                    if (ImagenPlatilloHelper.RequiereCargaAsincrona(p.ImagenUrl))
                        fotosPendientes.Add((p, pnlFoto, img => { fotoActual = img; }));
                }
            }
            finally
            {
                flpMenu.ResumeLayout(true);
            }

            foreach (var item in fotosPendientes)
                _ = CargarFotoTarjetaAsync(item.Platillo, item.PanelFoto, versionRender, item.AsignarFoto);
        }

        private async Task CargarFotoTarjetaAsync(
            PlatilloModel platillo,
            Panel pnlFoto,
            int versionRender,
            Action<Image> asignarFoto)
        {
            try
            {
                Image imgRemota = await ImagenPlatilloHelper.CargarImagenRemotaOCategoriaAsync(
                    platillo.ImagenUrl,
                    platillo.CategoriaNombre);

                if (IsDisposed || pnlFoto.IsDisposed || versionRender != _versionRenderMenu)
                    return;

                asignarFoto(imgRemota);
                pnlFoto.Invalidate();
            }
            catch (Exception)
            {
                // Mantener fotografía de respaldo por categoría
            }
        }

        internal void AgregarAlCarrito(PlatilloModel p)
        {
            ArgumentNullException.ThrowIfNull(p);
            int idx = _carrito.FindIndex(x => x.Platillo.Id == p.Id);
            if (idx >= 0) _carrito[idx] = (p, _carrito[idx].Cantidad + 1);
            else _carrito.Add((p, 1));
            ActualizarTotalCarrito();
        }

        private void ActualizarTotalCarrito()
        {
            dgvCarrito.DataSource = _carrito.Select(x => new
            {
                x.Platillo.Nombre,
                x.Cantidad,
                Precio = x.Platillo.Precio,
                Subtotal = x.Platillo.Precio * x.Cantidad
            }).ToList();

            decimal sub = _carrito.Sum(x => x.Platillo.Precio * x.Cantidad);
            decimal recargo = rdoRoomService.Checked ? Math.Round(sub * 0.10m, 2) : 0m;
            lblTotalPedido.Text = $"Subtotal: {sub:C2}   ·   Servicio: {recargo:C2}   ·   Total: {(sub + recargo):C2}";

            if (_carrito.Count == 0)
            {
                _lblTiempoEstimado.Text = "Tiempo estimado: seleccione sus platillos o bebidas del menú.";
            }
            else
            {
                int minEst = CalcularMinutosEstimadosCarrito();
                if (!_pedidoEnEdicionId.HasValue && !_horaDeseadaPersonalizada)
                {
                    _actualizandoHoraInterna = true;
                    try
                    {
                        dtpFechaHoraDeseada.Value = ClampFechaPicker(DateTime.Now.AddMinutes(minEst), dtpFechaHoraDeseada);
                    }
                    finally
                    {
                        _actualizandoHoraInterna = false;
                    }
                }

                string mesaDestino = string.IsNullOrWhiteSpace(txtMesa.Text)
                    ? ObtenerSiguienteMesaDisponible()
                    : txtMesa.Text.Trim();
                string destino = rdoRoomService.Checked ? "en su habitación" : $"en mesa {mesaDestino}";
                _lblTiempoEstimado.Text = $"Entrega estimada: ~{minEst} min {destino} ({DateTime.Now.AddMinutes(minEst):HH:mm})";
            }

            ActualizarTextoAccionYGuia();
        }

        internal void EditarComandaSeleccionada()
        {
            var ped = ObtenerComandaSeleccionada();
            if (ped == null)
            {
                NotificarUsuario("Seleccione un pedido de la lista de comandas.", "Aviso", MessageBoxIcon.Information);
                return;
            }

            if (!string.Equals(ped.EstadoPedido, "Recibido", StringComparison.OrdinalIgnoreCase))
            {
                NotificarUsuario(
                    $"Solo se pueden modificar pedidos en estado 'Recibido'. Estado actual: '{ped.EstadoPedido}'.",
                    "Edición no permitida",
                    MessageBoxIcon.Warning);
                return;
            }

            _pedidoEnEdicionId = ped.Id;
            _carrito.Clear();
            foreach (var d in ped.Detalles ?? new List<DetallePedidoModel>())
            {
                var platillo = _platillosCache.TryGetValue(d.PlatilloId, out var cached)
                    ? cached
                    : new PlatilloModel
                    {
                        Id = d.PlatilloId,
                        Nombre = d.PlatilloNombre ?? $"Platillo #{d.PlatilloId}",
                        Precio = d.PrecioUnitario
                    };
                _carrito.Add((platillo, d.Cantidad));
            }

            _actualizandoEstadias = true;
            try
            {
                if (cboEstadiaActiva.DataSource is IEnumerable<OpcionEstadia> estadias &&
                    estadias.Any(x => x.Id == ped.ReservacionId))
                {
                    cboEstadiaActiva.SelectedValue = ped.ReservacionId;
                }
                cboEstadiaActiva.Enabled = false;
            }
            finally
            {
                _actualizandoEstadias = false;
            }

            rdoRoomService.Checked = ped.EsRoomService;
            rdoMesa.Checked = !ped.EsRoomService;
            txtMesa.Text = ped.NumeroMesa ?? string.Empty;
            txtInstrucciones.Text = ped.InstruccionesEspeciales ?? string.Empty;

            DateTime fechaLocal = ped.FechaHoraDeseada == default
                ? DateTime.Now.AddMinutes(20)
                : ped.FechaHoraDeseada.Kind == DateTimeKind.Unspecified
                    ? DateTime.SpecifyKind(ped.FechaHoraDeseada, DateTimeKind.Utc).ToLocalTime()
                    : ped.FechaHoraDeseada.ToLocalTime();
            _actualizandoHoraInterna = true;
            try
            {
                dtpFechaHoraDeseada.Value = ClampFechaPicker(fechaLocal, dtpFechaHoraDeseada);
            }
            finally
            {
                _actualizandoHoraInterna = false;
            }

            btnEnviarPedido.Text = $"Guardar pedido #{ped.Id}";
            btnLimpiarCarrito.Text = "Cancelar ed.";
            ActualizarTotalCarrito();
        }

        internal async Task EnviarPedidoAsync()
        {
            if (_operacionEnCurso || _restCtrl == null)
                return;

            if (_carrito.Count == 0)
            {
                NotificarUsuario("Agregue al menos un platillo al carrito.", "Validación", MessageBoxIcon.Warning);
                return;
            }

            if (rdoMesa.Checked && string.IsNullOrWhiteSpace(txtMesa.Text))
            {
                txtMesa.Text = ObtenerSiguienteMesaDisponible();
            }

            int minEstEnvio = CalcularMinutosEstimadosCarrito();
            var itemsReq = _carrito
                .Select(x => new CrearPedidoItemModel { PlatilloId = x.Platillo.Id, Cantidad = x.Cantidad })
                .ToList();

            bool esRoomService = rdoRoomService.Checked;
            string? numeroMesa = rdoMesa.Checked ? txtMesa.Text.Trim() : null;
            string destinoEnvio = esRoomService ? "su habitación" : $"la mesa {numeroMesa}";
            string? instrucciones = string.IsNullOrWhiteSpace(txtInstrucciones.Text) ? null : txtInstrucciones.Text.Trim();
            DateTime fechaDeseadaUtc = dtpFechaHoraDeseada.Value.ToUniversalTime();
            int? pedidoEnEdicion = _pedidoEnEdicionId;

            if (pedidoEnEdicion.HasValue)
            {
                int pedidoId = pedidoEnEdicion.Value;
                var modReq = new ModificarPedidoRequestModel
                {
                    FechaHoraDeseada = fechaDeseadaUtc,
                    EsRoomService = esRoomService,
                    NumeroMesa = numeroMesa,
                    InstruccionesEspeciales = instrucciones,
                    Items = itemsReq
                };

                EstablecerOperacionEnCurso(true);
                try
                {
                    var modRes = await _restCtrl.ModificarPedidoAsync(pedidoId, modReq);
                    if (IsDisposed)
                        return;

                    if (!modRes.Success)
                    {
                        NotificarUsuario(
                            ObtenerMensajeError(modRes.Error, "No se pudo modificar el pedido."),
                            "No se pudo modificar el pedido",
                            MessageBoxIcon.Warning);
                        return;
                    }

                    SalirModoEdicion(limpiarCarrito: true);
                    await CargarComandasAsync(mostrarErrores: true);
                    NotificarUsuario($"Pedido #{pedidoId} actualizado correctamente.", "Éxito", MessageBoxIcon.Information);
                }
                finally
                {
                    EstablecerOperacionEnCurso(false);
                }
                return;
            }

            if (cboEstadiaActiva.SelectedValue is not int reservaId || reservaId <= 0)
            {
                NotificarUsuario(
                    "Su reservación aún está en espera de llegada (o no cuenta con una estadía activa). Cuando Recepción registre su ingreso al hotel, podrá ordenar desde aquí.",
                    "En espera de ingreso",
                    MessageBoxIcon.Warning);
                return;
            }

            var req = new CrearPedidoRequestModel
            {
                ReservacionId = reservaId,
                FechaHoraDeseada = fechaDeseadaUtc,
                EsRoomService = esRoomService,
                NumeroMesa = numeroMesa,
                InstruccionesEspeciales = instrucciones,
                Items = itemsReq
            };

            EstablecerOperacionEnCurso(true);
            try
            {
                var res = await _restCtrl.CrearPedidoAsync(req);
                if (IsDisposed)
                    return;

                if (!res.Success)
                {
                    NotificarUsuario(
                        ObtenerMensajeError(res.Error, "No se pudo registrar el pedido."),
                        "No se pudo cargar el pedido",
                        MessageBoxIcon.Warning);
                    return;
                }

                SalirModoEdicion(limpiarCarrito: true);
                await CargarComandasAsync(mostrarErrores: true);
                NotificarUsuario(
                    $"¡Pedido confirmado para {destinoEnvio}!\nTiempo estimado de entrega: ~{minEstEnvio} minutos.\nEl cargo quedó registrado en el folio de la estadía.",
                    "Pedido en preparación",
                    MessageBoxIcon.Information);
            }
            finally
            {
                EstablecerOperacionEnCurso(false);
            }
        }

        private void SalirModoEdicion(bool limpiarCarrito)
        {
            _pedidoEnEdicionId = null;
            cboEstadiaActiva.Enabled = true;
            btnLimpiarCarrito.Text = "Vaciar";
            if (limpiarCarrito)
            {
                _carrito.Clear();
                txtInstrucciones.Clear();
                txtMesa.Clear();
                _horaDeseadaPersonalizada = false;
                _actualizandoHoraInterna = true;
                try
                {
                    dtpFechaHoraDeseada.Value = ClampFechaPicker(DateTime.Now.AddMinutes(20), dtpFechaHoraDeseada);
                }
                finally
                {
                    _actualizandoHoraInterna = false;
                }
            }
            ActualizarModoEntregaUI(asignarMesaSiVacio: rdoMesa.Checked);
            ActualizarTotalCarrito();
        }

        internal async Task CargarComandasAsync(bool mostrarErrores = true, bool desdeTiempoReal = false)
        {
            if (_restCtrl == null)
                return;

            DateOnly? desde = dtpCmdDesde.Checked ? DateOnly.FromDateTime(dtpCmdDesde.Value) : null;
            DateOnly? hasta = dtpCmdHasta.Checked ? DateOnly.FromDateTime(dtpCmdHasta.Value) : null;

            if (desde.HasValue && hasta.HasValue && hasta.Value < desde.Value)
            {
                if (mostrarErrores)
                {
                    NotificarUsuario(
                        "La fecha final ('Hasta') no puede ser anterior a la fecha inicial ('Desde').",
                        "Rango de fechas inválido",
                        MessageBoxIcon.Warning);
                }
                return;
            }

            string? estado = cboFiltroEstadoCmd.SelectedItem is string est &&
                             !string.Equals(est, "Todos", StringComparison.OrdinalIgnoreCase)
                ? est
                : null;

            int? clienteId = null;
            int? reservacionId = null;
            int? habitacionId = null;

            if (EsCliente)
            {
                clienteId = _app?.SesionActual?.ClienteId;
                if (!clienteId.HasValue)
                {
                    EnlazarComandas(new List<PedidoRestauranteModel>());
                    return;
                }

                if (cboEstadiaActiva.SelectedValue is int resId && resId > 0)
                    reservacionId = resId;
            }
            else
            {
                if (cboFiltroHabCmd.SelectedValue is int habId && habId > 0)
                    habitacionId = habId;
            }

            int version = ++_versionComandas;
            var res = await _restCtrl.ListarPedidosAsync(
                reservacionId: reservacionId,
                estado: estado,
                clienteId: clienteId,
                habitacionId: habitacionId,
                desde: desde,
                hasta: hasta);

            if (IsDisposed || version != _versionComandas)
                return;

            if (res.Success && res.Data != null)
            {
                EnlazarComandas(res.Data);
            }
            else if (mostrarErrores && !desdeTiempoReal)
            {
                NotificarUsuario(
                    ObtenerMensajeError(res.Error, "No se pudieron cargar las comandas."),
                    "Comandas",
                    MessageBoxIcon.Warning);
            }
        }

        private void EnlazarComandas(List<PedidoRestauranteModel> pedidos)
        {
            _comandasActuales = pedidos?.ToList() ?? new List<PedidoRestauranteModel>();
            int? pedidoPrevioId = ObtenerComandaSeleccionada()?.Id;

            _actualizandoComandas = true;
            try
            {
                dgvComandas.DataSource = _comandasActuales;

                if (dgvComandas.Rows.Count > 0)
                {
                    DataGridViewRow filaSeleccion = pedidoPrevioId.HasValue
                        ? dgvComandas.Rows
                            .Cast<DataGridViewRow>()
                            .FirstOrDefault(r => r.DataBoundItem is PedidoRestauranteModel p && p.Id == pedidoPrevioId.Value)
                            ?? dgvComandas.Rows[0]
                        : dgvComandas.Rows[0];

                    filaSeleccion.Selected = true;
                    dgvComandas.CurrentCell = filaSeleccion.Cells[0];
                }
            }
            finally
            {
                _actualizandoComandas = false;
            }

            ActualizarBotonesComanda();
        }

        internal async Task AvanzarComandaAsync(string nuevoEstado)
        {
            if (_operacionEnCurso || _restCtrl == null)
                return;

            var ped = ObtenerComandaSeleccionada();
            if (ped == null)
            {
                NotificarUsuario("Seleccione un pedido de la lista de comandas.", "Aviso", MessageBoxIcon.Information);
                return;
            }

            if (string.Equals(nuevoEstado, "EnCamino", StringComparison.OrdinalIgnoreCase) && !ped.EsRoomService)
            {
                NotificarUsuario(
                    "El estado 'En camino' solo aplica a pedidos de Room Service. Para pedidos en mesa avance directamente a 'Entregado'.",
                    "Transición inválida",
                    MessageBoxIcon.Warning);
                return;
            }

            if (string.Equals(nuevoEstado, "Entregado", StringComparison.OrdinalIgnoreCase) &&
                string.Equals(ped.EstadoPedido, "EnCocina", StringComparison.OrdinalIgnoreCase) &&
                ped.EsRoomService)
            {
                NotificarUsuario(
                    "Los pedidos de Room Service deben pasar por 'En camino' antes de marcarse como 'Entregado'.",
                    "Transición inválida",
                    MessageBoxIcon.Warning);
                return;
            }

            int pedidoId = ped.Id;
            EstablecerOperacionEnCurso(true);
            try
            {
                var res = await _restCtrl.CambiarEstadoPedidoAsync(pedidoId, nuevoEstado);
                if (IsDisposed)
                    return;

                if (!res.Success)
                {
                    NotificarUsuario(
                        ObtenerMensajeError(res.Error, "No se pudo cambiar el estado del pedido."),
                        "Transición inválida",
                        MessageBoxIcon.Warning);
                    return;
                }

                if (_pedidoEnEdicionId == pedidoId)
                    SalirModoEdicion(limpiarCarrito: true);

                await CargarComandasAsync(mostrarErrores: true);
            }
            finally
            {
                EstablecerOperacionEnCurso(false);
            }
        }

        internal async Task CancelarComandaSeleccionadaAsync()
        {
            if (_operacionEnCurso || _restCtrl == null)
                return;

            var ped = ObtenerComandaSeleccionada();
            if (ped == null)
            {
                NotificarUsuario("Seleccione un pedido de la lista de comandas.", "Aviso", MessageBoxIcon.Information);
                return;
            }

            int pedidoId = ped.Id;
            if (ConfirmarUsuario($"¿Desea cancelar el pedido #{pedidoId} de restaurante?", "Confirmar cancelación") != DialogResult.Yes)
                return;

            EstablecerOperacionEnCurso(true);
            try
            {
                var res = await _restCtrl.CancelarPedidoAsync(pedidoId);
                if (IsDisposed)
                    return;

                if (!res.Success)
                {
                    NotificarUsuario(
                        ObtenerMensajeError(res.Error, "No se pudo cancelar el pedido."),
                        "No se puede cancelar",
                        MessageBoxIcon.Warning);
                    return;
                }

                if (_pedidoEnEdicionId == pedidoId)
                    SalirModoEdicion(limpiarCarrito: true);

                await CargarComandasAsync(mostrarErrores: true);
            }
            finally
            {
                EstablecerOperacionEnCurso(false);
            }
        }

        private PedidoRestauranteModel? ObtenerComandaSeleccionada()
        {
            if (dgvComandas.CurrentRow?.DataBoundItem is PedidoRestauranteModel actual)
                return actual;

            if (dgvComandas.SelectedRows.Count > 0 &&
                dgvComandas.SelectedRows[0].DataBoundItem is PedidoRestauranteModel sel)
                return sel;

            return null;
        }

        private void ActualizarBotonesComanda()
        {
            if (IsDisposed)
                return;

            void ResetearEstilosTransicion()
            {
                UiTheme.EstilizarBotonSecundario(btnCocina);
                UiTheme.EstilizarBotonSecundario(btnCamino);
                UiTheme.EstilizarBotonSecundario(btnEntregado);
            }

            if (_operacionEnCurso)
            {
                btnCocina.Enabled = false;
                btnCamino.Enabled = false;
                btnEntregado.Enabled = false;
                btnEditarCmd.Enabled = false;
                btnCancelarCmd.Enabled = false;
                ResetearEstilosTransicion();
                return;
            }

            var ped = ObtenerComandaSeleccionada();
            if (ped == null)
            {
                btnCocina.Enabled = false;
                btnCamino.Enabled = false;
                btnEntregado.Enabled = false;
                btnEditarCmd.Enabled = false;
                btnCancelarCmd.Enabled = false;
                if (EsCliente)
                    flpAccionesComandas.Visible = false;
                ResetearEstilosTransicion();
                return;
            }

            bool esRecibido = string.Equals(ped.EstadoPedido, "Recibido", StringComparison.OrdinalIgnoreCase);
            bool esEnCocina = string.Equals(ped.EstadoPedido, "EnCocina", StringComparison.OrdinalIgnoreCase);
            bool esEnCamino = string.Equals(ped.EstadoPedido, "EnCamino", StringComparison.OrdinalIgnoreCase);

            bool puedeCocina = esRecibido;
            bool puedeCamino = esEnCocina && ped.EsRoomService;
            bool puedeEntregado = esEnCamino || (esEnCocina && !ped.EsRoomService);

            btnCocina.Enabled = puedeCocina;
            btnCamino.Enabled = puedeCamino;
            btnEntregado.Enabled = puedeEntregado;
            btnEditarCmd.Enabled = esRecibido;
            btnCancelarCmd.Enabled = esRecibido;

            if (EsCliente)
            {
                // Para el huésped, ocultar la barra de acciones cuando el pedido ya está en cocina/entregado
                flpAccionesComandas.Visible = esRecibido;
                UiTheme.EstilizarBotonSecundario(btnEditarCmd);
            }
            else
            {
                // Para Recepción/Administración, resaltar únicamente el siguiente paso lógico de cocina
                flpAccionesComandas.Visible = true;
                if (puedeCocina)
                {
                    UiTheme.EstilizarBotonPrimario(btnCocina);
                    UiTheme.EstilizarBotonSecundario(btnCamino);
                    UiTheme.EstilizarBotonSecundario(btnEntregado);
                }
                else if (puedeCamino)
                {
                    UiTheme.EstilizarBotonSecundario(btnCocina);
                    UiTheme.EstilizarBotonPrimario(btnCamino);
                    UiTheme.EstilizarBotonSecundario(btnEntregado);
                }
                else if (puedeEntregado)
                {
                    UiTheme.EstilizarBotonSecundario(btnCocina);
                    UiTheme.EstilizarBotonSecundario(btnCamino);
                    UiTheme.EstilizarBotonPrimario(btnEntregado);
                }
                else
                {
                    ResetearEstilosTransicion();
                }
            }
        }

        private void EstablecerOperacionEnCurso(bool enCurso)
        {
            _operacionEnCurso = enCurso;
            if (IsDisposed)
                return;

            bool habilitado = !enCurso;
            btnActualizarMenu.Enabled = habilitado;
            btnEnviarPedido.Enabled = habilitado;
            btnLimpiarCarrito.Enabled = habilitado;
            btnFiltrarCmd.Enabled = habilitado;
            btnLimpiarCmd.Enabled = habilitado;
            ActualizarBotonesComanda();
        }

        private static DateTime ClampFechaPicker(DateTime valor, DateTimePicker picker)
        {
            if (valor < picker.MinDate) return picker.MinDate;
            if (valor > picker.MaxDate) return picker.MaxDate;
            return valor;
        }

        private static string ObtenerMensajeError(string? error, string respaldo) =>
            string.IsNullOrWhiteSpace(error) ? respaldo : error;

        private void MostrarErrorSiActivo(string mensaje, string titulo = "Restaurante")
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            NotificarUsuario(mensaje, titulo, MessageBoxIcon.Warning);
        }

        private void NotificarUsuario(string mensaje, string titulo, MessageBoxIcon icono)
        {
            if (NotificarUsuarioOverride != null)
            {
                NotificarUsuarioOverride(mensaje, titulo, icono);
                return;
            }

            if (IsDisposed || !IsHandleCreated)
                return;

            MessageBox.Show(this, mensaje, titulo, MessageBoxButtons.OK, icono);
        }

        private DialogResult ConfirmarUsuario(string mensaje, string titulo)
        {
            if (ConfirmarUsuarioOverride != null)
                return ConfirmarUsuarioOverride(mensaje, titulo);

            if (IsDisposed || !IsHandleCreated)
                return DialogResult.No;

            return MessageBox.Show(
                this,
                mensaje,
                titulo,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);
        }
    }
}
