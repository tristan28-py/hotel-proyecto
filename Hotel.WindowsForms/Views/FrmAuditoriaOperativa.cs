using System.Globalization;
using Hotel.WindowsForms.Controllers;
using Hotel.WindowsForms.Helpers;
using Hotel.WindowsForms.Models;

namespace Hotel.WindowsForms.Views
{
    public class FrmAuditoriaOperativa : Form
    {
        private const int MaxEventosBitacora = 150;

        private sealed record FilaAuditoria(
            string HoraLocal,
            string Modulo,
            string Accion,
            string Usuario,
            string Rol,
            string Resumen);

        private readonly HotelAppContext? _app;
        private readonly ReportesMvcController? _reportesCtrl;
        private readonly List<EventoOperativoModel> _eventos = new();
        private readonly HashSet<string> _clavesEventos = new(StringComparer.OrdinalIgnoreCase);
        private List<AlertaOperativaModel> _alertas = new();

        private readonly Font _fontTitulo = new("Georgia", 13.75f);
        private readonly Font _fontSubtitulo = new("Segoe UI", 8.75f);
        private readonly Font _fontBadgeStream = new("Segoe UI", 8.25f, FontStyle.Bold);
        private readonly Font _fontFiltroLbl = new("Segoe UI", 8.75f, FontStyle.Bold);
        private readonly Font _fontKpiTit = new("Segoe UI", 8.5f, FontStyle.Regular);
        private readonly Font _fontKpiVal = new("Segoe UI", 17.5f, FontStyle.Bold);
        private readonly Font _fontAlerta = new("Segoe UI", 8.75f, FontStyle.Regular);

        private readonly FlowLayoutPanel _pnlFiltros;
        private readonly Label _lblEstadoStream;
        private readonly ComboBox _cboModulo;
        private readonly TextBox _txtBuscar;
        private readonly Button _btnActualizar;
        private readonly Button _btnLimpiar;

        private readonly TableLayoutPanel _tlpKpis;
        private readonly Label _lblTotalEventos;
        private readonly Label _lblEventosReservas;
        private readonly Label _lblEventosRestaurante;
        private readonly Label _lblAlertasActivas;

        private readonly Panel _pnlAlertas;
        private readonly Label _lblAlertasOperativas;
        private readonly Panel _pnlCardTabla;
        private readonly DataGridView _dgvAuditoria;

        private bool _suscritoTiempoReal;
        private int _versionCarga;

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        internal Action<string, string, MessageBoxIcon>? NotificarUsuarioOverride { get; set; }

        public FrmAuditoriaOperativa()
        {
            Text = "Auditoría operativa y monitoreo en vivo";
            BackColor = UiTheme.FondoPrincipal;
            Padding = new Padding(12);
            ClientSize = new Size(1024, 638);
            UiTheme.HabilitarDoubleBuffer(this);

            // Cabecera compacta
            var pnlCabecera = new Panel
            {
                Dock = DockStyle.Top,
                Height = LogicalToDeviceUnits(48),
                BackColor = UiTheme.FondoPrincipal,
                Padding = new Padding(0, 0, 0, LogicalToDeviceUnits(6))
            };
            var lblTitulo = new Label
            {
                Text = "Auditoría operativa en tiempo real",
                Font = _fontTitulo,
                ForeColor = UiTheme.AccionPrimaria,
                Dock = DockStyle.Top,
                Height = LogicalToDeviceUnits(24),
                AutoEllipsis = true
            };
            var lblSubtitulo = new Label
            {
                Text = "Bitácora de movimientos en recepción, habitaciones, pagos y restaurante con actualización instantánea.",
                Font = _fontSubtitulo,
                ForeColor = UiTheme.TextoSuave,
                Dock = DockStyle.Fill,
                AutoEllipsis = true
            };
            pnlCabecera.Controls.Add(lblSubtitulo);
            pnlCabecera.Controls.Add(lblTitulo);

            // Barra de filtros
            _pnlFiltros = new FlowLayoutPanel
            {
                Name = "pnlFiltrosAuditoria",
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = true,
                Padding = new Padding(8, 6, 8, 6)
            };
            UiTheme.ConfigurarBarraFiltros(_pnlFiltros);

            var tonesStream = UiTheme.ColoresEstado("Disponible");
            _lblEstadoStream = new Label
            {
                Name = "lblEstadoStream",
                Text = "● Transmisión en vivo",
                BackColor = tonesStream.Fondo,
                ForeColor = tonesStream.Texto,
                Font = _fontBadgeStream,
                AutoSize = false,
                Size = new Size(LogicalToDeviceUnits(144), LogicalToDeviceUnits(26)),
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = new Padding(2, 2, 10, 2)
            };

            var lblMod = new Label
            {
                Text = "Módulo:",
                Font = _fontFiltroLbl,
                ForeColor = UiTheme.TextoOscuro,
                AutoSize = true,
                Margin = new Padding(2, 6, 4, 2)
            };
            _cboModulo = new ComboBox
            {
                Name = "cboModuloAuditoria",
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = LogicalToDeviceUnits(146),
                Margin = new Padding(0, 2, 10, 2)
            };
            _cboModulo.Items.AddRange(["Todos", "Reservaciones", "Habitaciones", "Restaurante", "Pagos"]);
            _cboModulo.SelectedIndex = 0;
            _cboModulo.SelectedIndexChanged += (_, _) => AplicarFiltros();

            var lblBuscar = new Label
            {
                Text = "Buscar:",
                Font = _fontFiltroLbl,
                ForeColor = UiTheme.TextoOscuro,
                AutoSize = true,
                Margin = new Padding(2, 6, 4, 2)
            };
            _txtBuscar = new TextBox
            {
                Name = "txtBuscarAuditoria",
                PlaceholderText = "Acción, usuario, habitación o código...",
                Width = LogicalToDeviceUnits(240),
                Margin = new Padding(0, 2, 10, 2)
            };
            _txtBuscar.TextChanged += (_, _) => AplicarFiltros();

            _btnActualizar = new Button
            {
                Name = "btnActualizarAuditoria",
                Text = "Actualizar",
                Size = new Size(LogicalToDeviceUnits(108), LogicalToDeviceUnits(28)),
                Margin = new Padding(0, 1, 6, 1)
            };
            UiTheme.EstilizarBotonSecundario(_btnActualizar);
            _btnActualizar.Click += async (_, _) =>
            {
                try
                {
                    await CargarContextoAsync(mostrarErrores: true);
                }
                catch (Exception ex)
                {
                    MostrarErrorSiActivo($"No se pudo actualizar la bitácora operativa: {ex.Message}");
                }
            };

            _btnLimpiar = new Button
            {
                Name = "btnLimpiarAuditoria",
                Text = "Limpiar",
                Size = new Size(LogicalToDeviceUnits(92), LogicalToDeviceUnits(28)),
                Margin = new Padding(0, 1, 2, 1)
            };
            UiTheme.EstilizarBotonTerciario(_btnLimpiar);
            _btnLimpiar.Click += (_, _) =>
            {
                _cboModulo.SelectedIndex = 0;
                _txtBuscar.Clear();
                AplicarFiltros();
            };

            _pnlFiltros.Controls.AddRange([_lblEstadoStream, lblMod, _cboModulo, lblBuscar, _txtBuscar, _btnActualizar, _btnLimpiar]);

            // KPIs
            _tlpKpis = new TableLayoutPanel
            {
                Name = "tlpKpisAuditoria",
                Dock = DockStyle.Top,
                Height = LogicalToDeviceUnits(96),
                ColumnCount = 4,
                RowCount = 1,
                BackColor = UiTheme.FondoPrincipal,
                Padding = new Padding(0, LogicalToDeviceUnits(8), 0, LogicalToDeviceUnits(4))
            };
            for (int i = 0; i < 4; i++)
                _tlpKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            _tlpKpis.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            (_lblTotalEventos, var cardTotal) = CrearTarjetaKpi("Eventos registrados", "lblTotalEventos", UiTheme.Primario);
            (_lblEventosReservas, var cardReservas) = CrearTarjetaKpi("Recepción y reservas", "lblEventosReservas", UiTheme.ColoresEstado("Confirmada").Texto);
            (_lblEventosRestaurante, var cardRest) = CrearTarjetaKpi("Restaurante y salón", "lblEventosRestaurante", UiTheme.DoradoHotel);
            (_lblAlertasActivas, var cardAlertas) = CrearTarjetaKpi("Alertas activas", "lblAlertasActivas", UiTheme.ColoresEstado("PendientePago").Texto);

            _tlpKpis.Controls.Add(cardTotal, 0, 0);
            _tlpKpis.Controls.Add(cardReservas, 1, 0);
            _tlpKpis.Controls.Add(cardRest, 2, 0);
            _tlpKpis.Controls.Add(cardAlertas, 3, 0);

            // Franja de alertas integrada en la superficie base sin parecer otra tarjeta pesada
            _pnlAlertas = new Panel
            {
                Name = "pnlAlertasOperativas",
                Dock = DockStyle.Top,
                Height = LogicalToDeviceUnits(34),
                BackColor = UiTheme.SuperficieBase,
                Padding = new Padding(LogicalToDeviceUnits(4), LogicalToDeviceUnits(2), LogicalToDeviceUnits(8), LogicalToDeviceUnits(4)),
                Margin = new Padding(0, 2, 0, 4)
            };
            _pnlAlertas.Paint += (_, e) =>
            {
                using var pen = new Pen(UiTheme.BordeSutil, 1f);
                e.Graphics.DrawLine(pen, 0, _pnlAlertas.Height - 1, _pnlAlertas.Width, _pnlAlertas.Height - 1);
            };
            _lblAlertasOperativas = new Label
            {
                Name = "lblAlertasOperativas",
                Dock = DockStyle.Fill,
                Font = _fontAlerta,
                ForeColor = UiTheme.TextoSecundario,
                BackColor = UiTheme.SuperficieBase,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true,
                Text = "Sin alertas operativas pendientes."
            };
            _pnlAlertas.Controls.Add(_lblAlertasOperativas);

            // Contenedor de tabla
            _pnlCardTabla = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(4)
            };
            UiTheme.EstilizarPanelTarjeta(_pnlCardTabla);

            _dgvAuditoria = new DataGridView
            {
                Name = "dgvAuditoria",
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            UiTheme.ConfigurarColumnas(_dgvAuditoria,
                ("HoraLocal", "Hora", 12, 95, null),
                ("Modulo", "Módulo", 14, 105, null),
                ("Accion", "Acción", 14, 105, null),
                ("Usuario", "Usuario", 14, 105, null),
                ("Rol", "Rol", 12, 95, null),
                ("Resumen", "Detalle operativo", 34, 240, null));
            _pnlCardTabla.Controls.Add(_dgvAuditoria);

            // Orden de agregado en DockStyle.Top / Fill
            Controls.Add(_pnlCardTabla);
            Controls.Add(_pnlAlertas);
            Controls.Add(_tlpKpis);
            Controls.Add(_pnlFiltros);
            Controls.Add(pnlCabecera);

            UiTheme.AplicarEstiloFormulario(this);

            Load += async (_, _) =>
            {
                try
                {
                    await CargarContextoAsync(mostrarErrores: true);
                }
                catch (Exception ex)
                {
                    MostrarErrorSiActivo($"No se pudo cargar la auditoría operativa: {ex.Message}");
                }
            };
            FormClosed += (_, _) => DesuscribirTiempoReal();
            Disposed += (_, _) =>
            {
                DesuscribirTiempoReal();
                _fontTitulo.Dispose();
                _fontSubtitulo.Dispose();
                _fontBadgeStream.Dispose();
                _fontFiltroLbl.Dispose();
                _fontKpiTit.Dispose();
                _fontKpiVal.Dispose();
                _fontAlerta.Dispose();
            };
        }

        public FrmAuditoriaOperativa(HotelAppContext app) : this()
        {
            ArgumentNullException.ThrowIfNull(app);
            _app = app;
            _reportesCtrl = new ReportesMvcController(app.Api);
            _app.Realtime.EventoOperativoRegistrado += OnEventoOperativoRealtime;
            _suscritoTiempoReal = true;
        }

        private (Label Valor, Panel Card) CrearTarjetaKpi(string titulo, string nombreValor, Color colorValor)
        {
            var card = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, LogicalToDeviceUnits(8), 0),
                Padding = new Padding(LogicalToDeviceUnits(12), LogicalToDeviceUnits(8), LogicalToDeviceUnits(12), LogicalToDeviceUnits(8))
            };
            UiTheme.EstilizarPanelTarjeta(card);

            var lblTit = new Label
            {
                Text = titulo,
                Font = _fontKpiTit,
                ForeColor = UiTheme.TextoSuave,
                Dock = DockStyle.Top,
                Height = LogicalToDeviceUnits(20),
                AutoEllipsis = true
            };
            var lblVal = new Label
            {
                Name = nombreValor,
                Text = "0",
                Font = _fontKpiVal,
                ForeColor = colorValor,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            card.Controls.Add(lblVal);
            card.Controls.Add(lblTit);
            return (lblVal, card);
        }

        private void DesuscribirTiempoReal()
        {
            if (!_suscritoTiempoReal || _app == null)
                return;

            _app.Realtime.EventoOperativoRegistrado -= OnEventoOperativoRealtime;
            _suscritoTiempoReal = false;
        }

        private void OnEventoOperativoRealtime(EventoOperativoModel evento)
        {
            if (IsDisposed || !IsHandleCreated || evento == null)
                return;

            try
            {
                BeginInvoke(() =>
                {
                    if (!IsDisposed)
                        RegistrarEventoEnVivo(evento);
                });
            }
            catch (ObjectDisposedException)
            {
            }
            catch (InvalidOperationException)
            {
            }
        }

        internal async Task CargarContextoAsync(bool mostrarErrores = true)
        {
            if (_reportesCtrl == null || IsDisposed)
                return;

            int version = ++_versionCarga;
            if (!_btnActualizar.IsDisposed)
                _btnActualizar.Enabled = false;

            try
            {
                var res = await _reportesCtrl.ObtenerContextoOperativoAsync(80);
                if (IsDisposed || version != _versionCarga)
                    return;

                if (!res.Success || res.Data == null)
                {
                    if (mostrarErrores)
                    {
                        MostrarErrorSiActivo(
                            string.IsNullOrWhiteSpace(res.Error)
                                ? "No se pudo consultar el registro operativo."
                                : res.Error);
                    }
                    return;
                }

                _alertas = res.Data.Alertas?.Where(a => a != null).ToList() ?? new List<AlertaOperativaModel>();

                var nuevos = (res.Data.EventosRecientes ?? new List<EventoOperativoModel>())
                    .Where(ev => ev != null)
                    .OrderBy(ev => ev.FechaUtc);

                foreach (var ev in nuevos)
                    InsertarEventoInterno(ev);

                ActualizarResumenYAlertas();
                AplicarFiltros();
            }
            finally
            {
                if (!IsDisposed && !_btnActualizar.IsDisposed)
                    _btnActualizar.Enabled = true;
            }
        }

        internal void RegistrarEventoEnVivo(EventoOperativoModel evento)
        {
            if (IsDisposed || evento == null)
                return;

            if (InsertarEventoInterno(evento))
            {
                ActualizarResumenYAlertas();
                AplicarFiltros();
            }
        }

        private bool InsertarEventoInterno(EventoOperativoModel evento)
        {
            string clave = string.IsNullOrWhiteSpace(evento.Id)
                ? $"{evento.Modulo}|{evento.Accion}|{evento.Resumen}|{evento.FechaUtc.Ticks}"
                : evento.Id.Trim();

            if (!_clavesEventos.Add(clave))
                return false;

            _eventos.Insert(0, evento);
            _eventos.Sort((a, b) => b.FechaUtc.CompareTo(a.FechaUtc));

            while (_eventos.Count > MaxEventosBitacora)
            {
                var ultimo = _eventos[^1];
                _eventos.RemoveAt(_eventos.Count - 1);
                string claveUltimo = string.IsNullOrWhiteSpace(ultimo.Id)
                    ? $"{ultimo.Modulo}|{ultimo.Accion}|{ultimo.Resumen}|{ultimo.FechaUtc.Ticks}"
                    : ultimo.Id.Trim();
                _clavesEventos.Remove(claveUltimo);
            }

            return true;
        }

        private void ActualizarResumenYAlertas()
        {
            if (IsDisposed)
                return;

            int reservas = _eventos.Count(e =>
                string.Equals(e.Modulo, "Reservaciones", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(e.Modulo, "Habitaciones", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(e.Modulo, "Pagos", StringComparison.OrdinalIgnoreCase));

            int restaurante = _eventos.Count(e =>
                string.Equals(e.Modulo, "Restaurante", StringComparison.OrdinalIgnoreCase));

            _lblTotalEventos.Text = _eventos.Count.ToString(CultureInfo.InvariantCulture);
            _lblEventosReservas.Text = reservas.ToString(CultureInfo.InvariantCulture);
            _lblEventosRestaurante.Text = restaurante.ToString(CultureInfo.InvariantCulture);
            _lblAlertasActivas.Text = _alertas.Count.ToString(CultureInfo.InvariantCulture);

            if (_alertas.Count == 0)
            {
                _lblAlertasOperativas.Text = "Sin alertas operativas pendientes en este momento.";
                _lblAlertasOperativas.ForeColor = UiTheme.Primario;
            }
            else
            {
                _lblAlertasOperativas.Text = "Alertas activas: " + string.Join(" · ",
                    _alertas.Take(3).Select(a => string.IsNullOrWhiteSpace(a.Titulo) ? a.Mensaje : $"{a.Titulo} ({a.Cantidad})"));
                _lblAlertasOperativas.ForeColor = UiTheme.ColoresEstado("PendientePago").Texto;
            }
        }

        private void AplicarFiltros()
        {
            if (IsDisposed || _dgvAuditoria.IsDisposed)
                return;

            string modulo = _cboModulo.SelectedItem?.ToString() ?? "Todos";
            string buscar = _txtBuscar.Text.Trim();

            IEnumerable<EventoOperativoModel> filtrados = _eventos;

            if (!string.Equals(modulo, "Todos", StringComparison.OrdinalIgnoreCase))
            {
                filtrados = filtrados.Where(e =>
                    string.Equals(e.Modulo, modulo, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                filtrados = filtrados.Where(e =>
                    (e.Modulo?.Contains(buscar, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (e.Accion?.Contains(buscar, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (e.Usuario?.Contains(buscar, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (e.Rol?.Contains(buscar, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (e.Resumen?.Contains(buscar, StringComparison.OrdinalIgnoreCase) ?? false));
            }

            var filas = filtrados.Select(e =>
            {
                DateTime local = e.FechaUtc == default
                    ? DateTime.Now
                    : e.FechaUtc.Kind == DateTimeKind.Unspecified
                        ? DateTime.SpecifyKind(e.FechaUtc, DateTimeKind.Utc).ToLocalTime()
                        : e.FechaUtc.ToLocalTime();

                return new FilaAuditoria(
                    local.ToString("dd/MM HH:mm:ss", CultureInfo.InvariantCulture),
                    string.IsNullOrWhiteSpace(e.Modulo) ? "Sistema" : e.Modulo,
                    string.IsNullOrWhiteSpace(e.Accion) ? "Evento" : e.Accion,
                    string.IsNullOrWhiteSpace(e.Usuario) ? "Sistema" : e.Usuario,
                    string.IsNullOrWhiteSpace(e.Rol) ? "-" : e.Rol,
                    string.IsNullOrWhiteSpace(e.Resumen) ? $"{e.Modulo}: {e.Accion}" : e.Resumen);
            }).ToList();

            _dgvAuditoria.DataSource = filas;
        }

        private void MostrarErrorSiActivo(string mensaje)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            if (NotificarUsuarioOverride != null)
            {
                NotificarUsuarioOverride(mensaje, "Auditoría operativa", MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(this, mensaje, "Auditoría operativa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
