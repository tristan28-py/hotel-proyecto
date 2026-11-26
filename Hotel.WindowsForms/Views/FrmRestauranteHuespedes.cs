using Hotel.WindowsForms.Controllers;
using Hotel.WindowsForms.Helpers;
using Hotel.WindowsForms.Models;

namespace Hotel.WindowsForms.Views
{
    public partial class FrmRestauranteHuespedes : Form
    {
        private readonly HotelAppContext? _app;
        private readonly RestauranteMvcController? _restCtrl;
        private readonly ReservacionesMvcController? _resCtrl;
        private readonly List<(PlatilloModel Platillo, int Cantidad)> _carrito = new();
        private readonly Dictionary<int, PlatilloModel> _platillosCache = new();
        private int? _pedidoEnEdicionId;

        public FrmRestauranteHuespedes()
        {
            InitializeComponent();
            UiTheme.ConfigurarColumnas(dgvCarrito,
                ("Nombre", "Platillo", 44, 130, null),
                ("Cantidad", "Cant.", 16, 50, null),
                ("Precio", "Precio", 20, 70, "C2"),
                ("Subtotal", "Subtotal", 20, 75, "C2"));
            UiTheme.ConfigurarColumnas(dgvComandas,
                ("Id", "#", 8, 30, null),
                ("HabitacionNumero", "Hab.", 11, 44, null),
                ("ClienteNombre", "Huésped", 24, 90, null),
                ("EstadoPedido", "Estado", 26, 94, null),
                ("Total", "Total", 18, 66, "C2"),
                ("EsRoomService", "Room", 13, 50, null));

            UiTheme.AplicarEstiloFormulario(this);
            UiTheme.EstilizarPanelTarjeta(pnlFiltro);
            UiTheme.EstilizarBotonPrimario(btnEnviarPedido);
            UiTheme.EstilizarBotonSecundario(btnLimpiarCarrito);
            UiTheme.EstilizarBotonSecundario(btnCocina);
            UiTheme.EstilizarBotonSecundario(btnCamino);
            UiTheme.EstilizarBotonSecundario(btnEntregado);
            UiTheme.EstilizarBotonSecundario(btnEditarCmd);
            UiTheme.EstilizarBotonPeligro(btnCancelarCmd);
            btnEnviarPedido.Text = "Cargar a habitación";
            rdoMesa.Text = "Mesa salón";
            btnCocina.Text = "En cocina";
            btnCamino.Text = "En camino";
            btnEntregado.Text = "Entregado";
            lblComandas.Text = "Comandas activas";
            lblHuesped.Text = "Huésped con estadía activa:";
            lblCategoria.Text = "Categoría:";
        }

        public FrmRestauranteHuespedes(HotelAppContext app) : this()
        {
            _app = app;
            _restCtrl = new RestauranteMvcController(app.Api);
            _resCtrl = new ReservacionesMvcController(app.Api);

            if (app.SesionActual?.Rol == "Cliente")
            {
                btnCocina.Visible = false;
                btnCamino.Visible = false;
                btnEntregado.Visible = false;
                btnEditarCmd.Location = new Point(10, 32);
                btnEditarCmd.Size = new Size(106, 28);
                btnCancelarCmd.Location = new Point(124, 32);
                btnCancelarCmd.Size = new Size(106, 28);
                lblComandas.Text = "Mis Pedidos Realizados";
            }

            _app.Realtime.RestauranteActualizado += OnTiempoReal;
            _app.Realtime.ReservacionesActualizadas += OnTiempoReal;
        }

        private async void FrmRestauranteHuespedes_Load(object? sender, EventArgs e)
        {
            await CargarDatosAsync();
        }

        private void FrmRestauranteHuespedes_FormClosed(object? sender, FormClosedEventArgs e)
        {
            if (_app != null)
            {
                _app.Realtime.RestauranteActualizado -= OnTiempoReal;
                _app.Realtime.ReservacionesActualizadas -= OnTiempoReal;
            }
        }

        private void OnTiempoReal()
        {
            if (IsHandleCreated && !IsDisposed)
                BeginInvoke(async () => await CargarDatosAsync());
        }

        private async void cboCategoria_SelectedIndexChanged(object? sender, EventArgs e)
        {
            await CargarMenuAsync();
        }

        private void rdoRoomService_CheckedChanged(object? sender, EventArgs e)
        {
            txtMesa.Enabled = !rdoRoomService.Checked;
            ActualizarTotalCarrito();
        }

        private void btnLimpiarCarrito_Click(object? sender, EventArgs e)
        {
            SalirModoEdicion(limpiarCarrito: true);
        }

        private void dgvCarrito_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _carrito.Count) return;
            var item = _carrito[e.RowIndex];
            if (item.Cantidad > 1)
                _carrito[e.RowIndex] = (item.Platillo, item.Cantidad - 1);
            else
                _carrito.RemoveAt(e.RowIndex);
            ActualizarTotalCarrito();
        }

        private async void btnEnviarPedido_Click(object? sender, EventArgs e)
        {
            await EnviarPedidoAsync();
        }

        private async void btnCocina_Click(object? sender, EventArgs e) => await AvanzarComandaAsync("EnCocina");
        private async void btnCamino_Click(object? sender, EventArgs e) => await AvanzarComandaAsync("EnCamino");
        private async void btnEntregado_Click(object? sender, EventArgs e) => await AvanzarComandaAsync("Entregado");

        private void btnEditarCmd_Click(object? sender, EventArgs e)
        {
            if (dgvComandas.CurrentRow?.DataBoundItem is not PedidoRestauranteModel ped)
            {
                MessageBox.Show("Seleccione un pedido de la lista de comandas.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (ped.EstadoPedido != "Recibido")
            {
                MessageBox.Show(
                    $"Solo se pueden modificar pedidos en estado 'Recibido'. Estado actual: '{ped.EstadoPedido}'.",
                    "Edicion no permitida",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            _pedidoEnEdicionId = ped.Id;
            _carrito.Clear();
            foreach (var d in ped.Detalles)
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

            cboEstadiaActiva.SelectedValue = ped.ReservacionId;
            cboEstadiaActiva.Enabled = false;
            rdoRoomService.Checked = ped.EsRoomService;
            rdoMesa.Checked = !ped.EsRoomService;
            txtMesa.Text = ped.NumeroMesa ?? string.Empty;
            txtInstrucciones.Text = ped.InstruccionesEspeciales ?? string.Empty;

            btnEnviarPedido.Text = $"Guardar pedido #{ped.Id}";
            UiTheme.EstilizarBotonPrimario(btnEnviarPedido);
            btnLimpiarCarrito.Text = "Cancelar ed.";
            ActualizarTotalCarrito();
        }

        private async void btnCancelarCmd_Click(object? sender, EventArgs e)
        {
            if (_restCtrl == null || dgvComandas.CurrentRow?.DataBoundItem is not PedidoRestauranteModel ped) return;
            var res = await _restCtrl.CancelarPedidoAsync(ped.Id);
            if (!res.Success) MessageBox.Show(res.Error, "No se puede cancelar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else
            {
                if (_pedidoEnEdicionId == ped.Id)
                    SalirModoEdicion(limpiarCarrito: true);
                await CargarComandasAsync();
            }
        }

        private async Task CargarDatosAsync()
        {
            if (_restCtrl == null || _resCtrl == null) return;

            var catsRes = await _restCtrl.ListarCategoriasAsync(soloActivas: true);
            var cats = new List<CategoriaPlatilloModel> { new() { Id = 0, Nombre = "-- Todas --" } };
            if (catsRes.Success && catsRes.Data != null) cats.AddRange(catsRes.Data);
            cboCategoria.DataSource = cats;
            cboCategoria.DisplayMember = "Nombre";
            cboCategoria.ValueMember = "Id";

            int? clienteId = _app?.SesionActual?.Rol == "Cliente" ? _app.SesionActual.ClienteId : null;
            var enCursoRes = await _resCtrl.BuscarAsync(estado: "EnCurso", clienteId: clienteId);
            if (enCursoRes.Success && enCursoRes.Data != null)
            {
                var items = enCursoRes.Data.Select(r => new
                {
                    r.Id,
                    Texto = $"Hab {r.HabitacionNumero} - {r.ClienteNombreCompleto} ({r.Codigo})"
                }).ToList();
                cboEstadiaActiva.DataSource = items;
                cboEstadiaActiva.DisplayMember = "Texto";
                cboEstadiaActiva.ValueMember = "Id";
            }

            await CargarMenuAsync();
            await CargarComandasAsync();
        }

        private async Task CargarMenuAsync()
        {
            if (_restCtrl == null) return;
            int? catId = cboCategoria.SelectedValue is int id && id > 0 ? id : null;
            var res = await _restCtrl.ListarPlatillosAsync(catId, soloDisponibles: true);
            if (!res.Success || res.Data == null) return;

            flpMenu.SuspendLayout();
            flpMenu.Controls.Clear();
            foreach (var p in res.Data)
            {
                _platillosCache[p.Id] = p;
                Image fotoActual = ImagenPlatilloHelper.ObtenerImagenPorCategoria(p.CategoriaNombre);

                var card = new Panel
                {
                    Width = 254,
                    Height = 252,
                    BackColor = Color.White,
                    Margin = new Padding(6)
                };
                UiTheme.EstilizarPanelTarjeta(card);

                var pnlFoto = new Panel
                {
                    Location = new Point(1, 1),
                    Size = new Size(252, 110),
                    BackColor = UiTheme.SuperficieLino
                };
                UiTheme.HabilitarDoubleBuffer(pnlFoto);
                pnlFoto.Paint += (_, pe) =>
                {
                    var g = pe.Graphics;
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                    var rect = new Rectangle(0, 0, pnlFoto.Width, pnlFoto.Height);
                    UiTheme.DibujarImagenCover(g, fotoActual, rect, radioSuperior: 9f);

                    string tagTiempo = $"{p.TiempoPreparacionMinutos} min";
                    using var fTag = new Font("Segoe UI", 7.75f, FontStyle.Bold);
                    var sz = TextRenderer.MeasureText(tagTiempo, fTag);
                    var tRect = new RectangleF(pnlFoto.Width - sz.Width - 20, 8, sz.Width + 12, 20);
                    using var tPath = UiTheme.CrearRutaRedondeada(tRect, 10f);
                    using var tBg = new SolidBrush(Color.FromArgb(185, 22, 37, 32));
                    g.FillPath(tBg, tPath);
                    TextRenderer.DrawText(g, tagTiempo, fTag, Rectangle.Round(tRect), Color.White,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                };

                if (!string.IsNullOrWhiteSpace(p.ImagenUrl))
                {
                    _ = Task.Run(async () =>
                    {
                        var imgRemota = await ImagenPlatilloHelper.CargarImagenRemotaOCategoriaAsync(p.ImagenUrl, p.CategoriaNombre);
                        fotoActual = imgRemota;
                        if (!pnlFoto.IsDisposed && pnlFoto.IsHandleCreated)
                            pnlFoto.BeginInvoke(() => pnlFoto.Invalidate());
                    });
                }

                var lblNombre = new Label
                {
                    Text = p.Nombre,
                    Font = new Font("Georgia", 10.25f),
                    ForeColor = UiTheme.TextoOscuro,
                    Location = new Point(12, 118),
                    Size = new Size(228, 22),
                    AutoEllipsis = true
                };
                var lblCat = new Label
                {
                    Text = p.CategoriaNombre ?? "Cocina",
                    ForeColor = UiTheme.DoradoHotel,
                    Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                    Location = new Point(12, 141),
                    Size = new Size(228, 17),
                    AutoEllipsis = true
                };
                var lblDesc = new Label
                {
                    Text = p.Descripcion ?? string.Empty,
                    ForeColor = UiTheme.TextoSuave,
                    Font = new Font("Segoe UI", 8.25f),
                    Location = new Point(12, 160),
                    Size = new Size(228, 36),
                    AutoEllipsis = true
                };
                var lblPrecio = new Label
                {
                    Text = $"${p.Precio:N2}",
                    ForeColor = UiTheme.TextoOscuro,
                    Font = new Font("Georgia", 11f),
                    Location = new Point(12, 208),
                    Size = new Size(88, 26)
                };
                var btnAgregar = new Button
                {
                    Text = "+ Agregar",
                    Location = new Point(108, 204),
                    Size = new Size(132, 34)
                };
                UiTheme.EstilizarBotonSecundario(btnAgregar);
                btnAgregar.Click += (_, _) => AgregarAlCarrito(p);

                card.Controls.AddRange([btnAgregar, lblPrecio, lblDesc, lblCat, lblNombre, pnlFoto]);
                flpMenu.Controls.Add(card);
            }
            flpMenu.ResumeLayout();
        }

        private void AgregarAlCarrito(PlatilloModel p)
        {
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
            lblTotalPedido.Text = $"Subtotal: {sub:C2} | Recargo: {recargo:C2} | Total: {(sub + recargo):C2}";
        }

        private async Task EnviarPedidoAsync()
        {
            if (_restCtrl == null) return;
            if (_carrito.Count == 0)
            {
                MessageBox.Show("Agregue al menos un platillo.", "Validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var itemsReq = _carrito
                .Select(x => new CrearPedidoItemModel { PlatilloId = x.Platillo.Id, Cantidad = x.Cantidad })
                .ToList();

            if (_pedidoEnEdicionId.HasValue)
            {
                int pedidoId = _pedidoEnEdicionId.Value;
                var modReq = new ModificarPedidoRequestModel
                {
                    FechaHoraDeseada = DateTime.UtcNow,
                    EsRoomService = rdoRoomService.Checked,
                    NumeroMesa = rdoMesa.Checked ? txtMesa.Text.Trim() : null,
                    InstruccionesEspeciales = txtInstrucciones.Text.Trim(),
                    Items = itemsReq
                };

                var modRes = await _restCtrl.ModificarPedidoAsync(pedidoId, modReq);
                if (!modRes.Success)
                {
                    MessageBox.Show(modRes.Error, "No se pudo modificar el pedido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                SalirModoEdicion(limpiarCarrito: true);
                MessageBox.Show($"Pedido #{pedidoId} actualizado correctamente.", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await CargarComandasAsync();
                return;
            }

            if (cboEstadiaActiva.SelectedValue is not int reservaId)
            {
                MessageBox.Show("No hay ninguna habitacion con estadia 'EnCurso' seleccionada.", "Validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var req = new CrearPedidoRequestModel
            {
                ReservacionId = reservaId,
                FechaHoraDeseada = DateTime.UtcNow,
                EsRoomService = rdoRoomService.Checked,
                NumeroMesa = rdoMesa.Checked ? txtMesa.Text.Trim() : null,
                InstruccionesEspeciales = txtInstrucciones.Text.Trim(),
                Items = itemsReq
            };

            var res = await _restCtrl.CrearPedidoAsync(req);
            if (!res.Success)
            {
                MessageBox.Show(res.Error, "No se pudo cargar el pedido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SalirModoEdicion(limpiarCarrito: true);
            MessageBox.Show("Pedido enviado a cocina y cargado al folio de la habitacion.", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await CargarComandasAsync();
        }

        private void SalirModoEdicion(bool limpiarCarrito)
        {
            _pedidoEnEdicionId = null;
            cboEstadiaActiva.Enabled = true;
            btnEnviarPedido.Text = "Cargar a habitación";
            UiTheme.EstilizarBotonPrimario(btnEnviarPedido);
            btnLimpiarCarrito.Text = "Vaciar";
            if (limpiarCarrito)
            {
                _carrito.Clear();
                txtInstrucciones.Clear();
                txtMesa.Clear();
            }
            ActualizarTotalCarrito();
        }

        private async Task CargarComandasAsync()
        {
            if (_restCtrl == null) return;
            int? resId = _app?.SesionActual?.Rol == "Cliente" && cboEstadiaActiva.SelectedValue is int id ? id : null;
            if (_app?.SesionActual?.Rol == "Cliente" && resId == null)
            {
                dgvComandas.DataSource = new List<PedidoRestauranteModel>();
                return;
            }
            var res = await _restCtrl.ListarPedidosAsync(reservacionId: resId);
            if (res.Success) dgvComandas.DataSource = res.Data;
        }

        private async Task AvanzarComandaAsync(string nuevoEstado)
        {
            if (_restCtrl == null || dgvComandas.CurrentRow?.DataBoundItem is not PedidoRestauranteModel ped) return;
            var res = await _restCtrl.CambiarEstadoPedidoAsync(ped.Id, nuevoEstado);
            if (!res.Success) MessageBox.Show(res.Error, "Transicion invalida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else await CargarComandasAsync();
        }
    }
}
