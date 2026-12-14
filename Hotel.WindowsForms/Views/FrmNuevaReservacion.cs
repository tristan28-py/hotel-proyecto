using Hotel.WindowsForms.Controllers;
using Hotel.WindowsForms.Helpers;
using Hotel.WindowsForms.Models;

namespace Hotel.WindowsForms.Views
{
    public partial class FrmNuevaReservacion : Form
    {
        private const string ResumenCotizacionDefault =
            "Seleccione una habitación disponible en la tabla izquierda para calcular tarifa, impuestos y anticipo.";

        private readonly HotelAppContext? _app;
        private readonly HabitacionesMvcController? _habCtrl;
        private readonly ClientesMvcController? _cliCtrl;
        private readonly ReservacionesMvcController? _resCtrl;
        private readonly Font _fontAnclaReserva = new("Georgia", 13.75f, FontStyle.Regular);
        private readonly Font _fontMatrizCelda = new("Segoe UI", 8.25f, FontStyle.Bold);
        private readonly Label _lblAnclaReserva;
        private readonly Label _lblSeccionHuesped;
        private readonly Label _lblSeccionTarifa;
        private readonly Panel _pnlDivisorHuesped;
        private readonly Panel _pnlDivisorTarifa;

        private HabitacionModel? _habSeleccionada;
        private CotizacionResponseModel? _cotizacionActual;
        private bool _sincronizandoFechas;
        private int _versionCotizacion;
        private bool _creandoReservacion;
        private bool _suscritoTiempoReal;
        private bool _refrescoEnCurso;
        private bool _refrescoPendiente;

        internal CotizacionResponseModel? CotizacionActual => _cotizacionActual;
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        internal Action<string, string, MessageBoxIcon>? NotificarUsuarioOverride { get; set; }

        public FrmNuevaReservacion()
        {
            InitializeComponent();

            _sincronizandoFechas = true;
            try
            {
                DateTime hoy = DateTime.Today;
                DateTime salidaInicial = hoy.AddDays(2);
                dtpEntrada.Value = hoy;
                dtpSalida.Value = salidaInicial;
                calRangoFechas.SelectionRange = new SelectionRange(hoy, salidaInicial);
                dtpHoraLlegada.Value = hoy.AddHours(15);
                dtpMatrizDesde.Value = hoy;
                dtpMatrizHasta.Value = hoy.AddDays(10);
                cboMetodoPago.SelectedIndex = 0;
            UiTheme.ConfigurarFormatoMetodoPago(cboMetodoPago);
            }
            finally
            {
                _sincronizandoFechas = false;
            }

            ActualizarEtiquetaNoches();
            ActualizarEstadoAnticipo();

            UiTheme.ConfigurarColumnas(dgvDisponibles,
                ("Numero", "Hab.", 12, 60, null),
                ("Piso", "Piso", 10, 50, null),
                ("TipoHabitacionNombre", "Tipo", 28, 130, null),
                ("CapacidadAdultos", "Adultos", 12, 60, null),
                ("CapacidadNinos", "Niños", 12, 55, null),
                ("PrecioBasePorNoche", "Tarifa / noche", 16, 95, "C2"),
                ("EstadoOperativo", "Estado", 16, 95, null));

            UiTheme.EstilizarGrid(dgvMatriz);
            dgvMatriz.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            UiTheme.AplicarEstiloFormulario(this);
            UiTheme.ConfigurarBarraFiltros(pnlBuscador);
            UiTheme.ConfigurarBarraFiltros(pnlMatrizTop);

            // Único encabezado Georgia ancla de la vista
            _lblAnclaReserva = new Label
            {
                Name = "lblAnclaReserva",
                Text = "Nueva reservación y disponibilidad",
                Font = _fontAnclaReserva,
                ForeColor = UiTheme.AccionPrimaria,
                BackColor = UiTheme.SuperficieBase,
                Dock = DockStyle.Top,
                Height = LogicalToDeviceUnits(32),
                Padding = new Padding(LogicalToDeviceUnits(10), LogicalToDeviceUnits(4), 0, LogicalToDeviceUnits(2)),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };
            Controls.Add(_lblAnclaReserva);
            Controls.SetChildIndex(tabReservaciones, 0);
            Controls.SetChildIndex(_lblAnclaReserva, 1);

            // Secciones visuales limpias: 1. Estadía -> 2. Huésped -> 3. Tarifa y anticipo -> Crear reservación
            lblPaso3.Font = UiTheme.FuenteSeccion;
            lblPaso3.ForeColor = UiTheme.AccionPrimaria;
            lblPaso3.Text = "1. Estadía y horario de llegada";
            lblCalendario.Font = UiTheme.FuenteMetaFuerte;
            lblCalendario.ForeColor = UiTheme.TextoSecundario;

            _pnlDivisorHuesped = new Panel
            {
                Name = "pnlDivisorHuesped",
                Height = 1,
                BackColor = UiTheme.BordeSutil
            };
            _lblSeccionHuesped = new Label
            {
                Name = "lblSeccionHuesped",
                Text = "2. Huésped y solicitudes",
                Font = UiTheme.FuenteSeccion,
                ForeColor = UiTheme.AccionPrimaria,
                AutoSize = true
            };
            _pnlDivisorTarifa = new Panel
            {
                Name = "pnlDivisorTarifa",
                Height = 1,
                BackColor = UiTheme.BordeSutil
            };
            _lblSeccionTarifa = new Label
            {
                Name = "lblSeccionTarifa",
                Text = "3. Tarifa y anticipo",
                Font = UiTheme.FuenteSeccion,
                ForeColor = UiTheme.AccionPrimaria,
                AutoSize = true
            };
            pnlCotizacion.Controls.AddRange([_pnlDivisorHuesped, _lblSeccionHuesped, _pnlDivisorTarifa, _lblSeccionTarifa]);
            UiTheme.EstilizarBloqueResumen(lblCotizacion);
            lblCotizacion.Text = ResumenCotizacionDefault;

            // Jerarquía estricta: «Crear reservación» es el único CTA primario
            UiTheme.EstilizarBotonSecundario(btnBuscarDisp, IconKind.Compass);
            UiTheme.EstilizarBotonPrimario(btnCrearReserva, IconKind.CheckCircle);
            UiTheme.EstilizarBotonTerciario(btnRefrescarCli);
            UiTheme.EstilizarBotonSecundario(btnCargarMatriz);

            Resize += (_, _) => AjustarSplitAsistente();
            splitAsistente.SizeChanged += (_, _) => AjustarSplitAsistente();
            pnlCotizacion.Resize += (_, _) => AcomodarControlesCotizacion();
            calRangoFechas.HandleCreated += (_, _) => AcomodarControlesCotizacion();
            calRangoFechas.Resize += (_, _) => AcomodarControlesCotizacion();
            calRangoFechas.DateSelected += calRangoFechas_DateSelected;
            Disposed += (_, _) =>
            {
                DesuscribirTiempoReal();
                _fontAnclaReserva.Dispose();
                _fontMatrizCelda.Dispose();
            };

            AcomodarControlesCotizacion();
            AjustarSplitAsistente();
        }

        public FrmNuevaReservacion(HotelAppContext app) : this()
        {
            _app = app;
            _habCtrl = new HabitacionesMvcController(app.Api);
            _cliCtrl = new ClientesMvcController(app.Api);
            _resCtrl = new ReservacionesMvcController(app.Api);
            _app.Realtime.ReservacionesActualizadas += OnTiempoReal;
            _suscritoTiempoReal = true;
        }

        private void AjustarSplitAsistente()
        {
            if (IsDisposed || splitAsistente.IsDisposed)
                return;

            int min1 = LogicalToDeviceUnits(300);
            int min2 = LogicalToDeviceUnits(340);
            int anchoPanelDerecho = LogicalToDeviceUnits(420);
            int distanciaDeseada = Math.Max(LogicalToDeviceUnits(360), splitAsistente.Width - anchoPanelDerecho);
            UiTheme.AjustarSplitSeguro(splitAsistente, distanciaDeseada, min1, min2);
        }

        private void AcomodarControlesCotizacion()
        {
            if (IsDisposed || pnlCotizacion.IsDisposed || calRangoFechas.IsDisposed)
                return;

            Point scrollOffset = pnlCotizacion.AutoScrollPosition;
            int gapSeccion = LogicalToDeviceUnits(14);
            int gap = LogicalToDeviceUnits(10);
            int gapPequeno = LogicalToDeviceUnits(6);
            int padX = LogicalToDeviceUnits(14);
            int x = padX + scrollOffset.X;
            int anchoUtil = Math.Max(LogicalToDeviceUnits(280), pnlCotizacion.ClientSize.Width - padX * 2 - LogicalToDeviceUnits(6));

            pnlCotizacion.SuspendLayout();
            try
            {
                // Sección 1: Estadía y horario
                int y = calRangoFechas.Bottom + LogicalToDeviceUnits(10);
                lblHoraLlegada.Location = new Point(x, y + LogicalToDeviceUnits(4));
                int xHora = Math.Max(x + LogicalToDeviceUnits(112), lblHoraLlegada.Right + LogicalToDeviceUnits(8));
                dtpHoraLlegada.Location = new Point(xHora, y);
                y = Math.Max(lblHoraLlegada.Bottom, dtpHoraLlegada.Bottom) + gapSeccion;

                // Sección 2: Huésped y acompañantes
                _pnlDivisorHuesped.SetBounds(x, y, anchoUtil, 1);
                y += LogicalToDeviceUnits(10);
                _lblSeccionHuesped.Location = new Point(x, y);
                y = _lblSeccionHuesped.Bottom + gapPequeno;

                lblCliente.Location = new Point(x, y);
                y = lblCliente.Bottom + LogicalToDeviceUnits(4);

                int anchoBtnRef = btnRefrescarCli.Width;
                int anchoComboCli = Math.Max(LogicalToDeviceUnits(160), anchoUtil - anchoBtnRef - LogicalToDeviceUnits(8));
                cboClientes.SetBounds(x, y, anchoComboCli, cboClientes.Height);
                btnRefrescarCli.Location = new Point(cboClientes.Right + LogicalToDeviceUnits(8), y - 1);
                y = Math.Max(cboClientes.Bottom, btnRefrescarCli.Bottom) + gap;

                txtAcompanantes.SetBounds(x, y, anchoUtil, txtAcompanantes.Height);
                y = txtAcompanantes.Bottom + gapPequeno;

                txtObservaciones.SetBounds(x, y, anchoUtil, txtObservaciones.Height);
                y = txtObservaciones.Bottom + gapSeccion;

                // Sección 3: Tarifa, anticipo y confirmación
                _pnlDivisorTarifa.SetBounds(x, y, anchoUtil, 1);
                y += LogicalToDeviceUnits(10);
                _lblSeccionTarifa.Location = new Point(x, y);
                y = _lblSeccionTarifa.Bottom + gapPequeno;

                lblCotizacion.SetBounds(x, y, anchoUtil, lblCotizacion.Height);
                y = lblCotizacion.Bottom + gap;

                grpAnticipo.SetBounds(x, y, anchoUtil, grpAnticipo.Height);
                y = grpAnticipo.Bottom + gapSeccion;

                btnCrearReserva.SetBounds(x, y, anchoUtil, Math.Max(LogicalToDeviceUnits(40), btnCrearReserva.Height));
            }
            finally
            {
                pnlCotizacion.ResumeLayout(true);
            }
        }

        private void DesuscribirTiempoReal()
        {
            if (!_suscritoTiempoReal || _app == null)
                return;

            _app.Realtime.ReservacionesActualizadas -= OnTiempoReal;
            _suscritoTiempoReal = false;
        }

        private async void FrmNuevaReservacion_Load(object? sender, EventArgs e)
        {
            try
            {
                await InicializarDatosAsync();
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"No se pudo inicializar el asistente de reservación: {ex.Message}");
            }
        }

        private void FrmNuevaReservacion_FormClosed(object? sender, FormClosedEventArgs e)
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
                        // Evitar interrupciones modales por errores transitorios de sincronización en segundo plano.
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
                    await BuscarDisponiblesAsync(mostrarErrores: false);
                    if (IsDisposed) return;
                    await CargarMatrizAsync(mostrarErrores: false);
                }
                while (_refrescoPendiente && !IsDisposed);
            }
            finally
            {
                _refrescoEnCurso = false;
            }
        }

        private async void dtpFechas_ValueChanged(object? sender, EventArgs e)
        {
            if (_sincronizandoFechas)
                return;

            try
            {
                _sincronizandoFechas = true;
                try
                {
                    DateTime entrada = dtpEntrada.Value.Date;
                    DateTime salida = dtpSalida.Value.Date;
                    if (salida <= entrada)
                    {
                        salida = entrada.AddDays(1);
                        if (salida <= dtpSalida.MaxDate && dtpSalida.Value.Date != salida)
                            dtpSalida.Value = salida;
                    }

                    SincronizarCalendarioDesdePickers(entrada, salida);
                }
                finally
                {
                    _sincronizandoFechas = false;
                }

                await AlCambiarParametrosEstadiaAsync();
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al recalcular la cotización: {ex.Message}");
            }
        }

        private async void calRangoFechas_DateChanged(object? sender, DateRangeEventArgs e)
        {
            if (_sincronizandoFechas)
                return;

            try
            {
                _sincronizandoFechas = true;
                try
                {
                    DateTime entrada = e.Start.Date;
                    DateTime salida = e.End.Date;
                    bool rangoUnSoloDia = salida <= entrada;
                    if (rangoUnSoloDia)
                        salida = entrada.AddDays(1);

                    DateTime maxFinCalendario = entrada.AddDays(Math.Max(0, calRangoFechas.MaxSelectionCount - 1));
                    bool excedeMaximo = salida > maxFinCalendario;
                    if (excedeMaximo)
                        salida = maxFinCalendario;

                    DateTime entradaSegura = ClampFecha(entrada, dtpEntrada.MinDate, dtpEntrada.MaxDate);
                    DateTime salidaSegura = ClampFecha(salida, dtpSalida.MinDate, dtpSalida.MaxDate);

                    if (dtpEntrada.Value.Date != entradaSegura)
                        dtpEntrada.Value = entradaSegura;
                    if (dtpSalida.Value.Date != salidaSegura)
                        dtpSalida.Value = salidaSegura;

                    // No sobrescribir SelectionRange en selecciones de un día durante arrastre en MonthCalendar.
                    if (!rangoUnSoloDia && excedeMaximo)
                        SincronizarCalendarioDesdePickers(entradaSegura, salidaSegura);
                }
                finally
                {
                    _sincronizandoFechas = false;
                }

                await AlCambiarParametrosEstadiaAsync();
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al actualizar fechas desde el calendario: {ex.Message}");
            }
        }

        private void calRangoFechas_DateSelected(object? sender, DateRangeEventArgs e)
        {
            if (_sincronizandoFechas)
                return;

            if (e.End.Date <= e.Start.Date)
            {
                _sincronizandoFechas = true;
                try
                {
                    DateTime entrada = dtpEntrada.Value.Date;
                    DateTime salida = dtpSalida.Value.Date;
                    SincronizarCalendarioDesdePickers(entrada, salida);
                }
                finally
                {
                    _sincronizandoFechas = false;
                }
            }
        }

        private async void numHuespedes_ValueChanged(object? sender, EventArgs e)
        {
            if (_sincronizandoFechas)
                return;

            try
            {
                await AlCambiarParametrosEstadiaAsync();
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al recalcular la cotización: {ex.Message}");
            }
        }

        private void chkConfirmarAnticipo_CheckedChanged(object? sender, EventArgs e)
        {
            ActualizarEstadoAnticipo();
        }

        private void ActualizarEstadoAnticipo()
        {
            bool habilitar = chkConfirmarAnticipo.Checked;
            numAnticipo.Enabled = habilitar;
            cboMetodoPago.Enabled = habilitar;
            txtReferencia.Enabled = habilitar;
        }

        private void SincronizarCalendarioDesdePickers(DateTime entrada, DateTime salida)
        {
            DateTime maxFin = entrada.AddDays(Math.Max(0, calRangoFechas.MaxSelectionCount - 1));
            DateTime finCalendario = salida > maxFin ? maxFin : salida;
            if (finCalendario < entrada)
                finCalendario = entrada;

            if (calRangoFechas.SelectionStart.Date != entrada || calRangoFechas.SelectionEnd.Date != finCalendario)
                calRangoFechas.SelectionRange = new SelectionRange(entrada, finCalendario);
        }

        private async Task AlCambiarParametrosEstadiaAsync()
        {
            ActualizarEtiquetaNoches();
            _cotizacionActual = null;
            int version = ++_versionCotizacion;

            if (_habSeleccionada == null)
            {
                lblCotizacion.Text = ResumenCotizacionDefault;
                return;
            }

            if (dtpSalida.Value.Date <= dtpEntrada.Value.Date)
            {
                lblCotizacion.Text = "La fecha de salida debe ser posterior a la fecha de entrada.";
                return;
            }

            lblCotizacion.Text = "Recalculando cotización...";
            await CotizarAsync(version);
        }

        private void ActualizarEtiquetaNoches()
        {
            int noches = (dtpSalida.Value.Date - dtpEntrada.Value.Date).Days;
            lblNoches.Text = noches > 0 ? $"{noches} noche(s)" : "Rango inválido";
        }

        private async void btnBuscarDisp_Click(object? sender, EventArgs e)
        {
            try
            {
                await BuscarDisponiblesAsync(mostrarErrores: true);
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al consultar disponibilidad: {ex.Message}", "Búsqueda de disponibilidad");
            }
        }

        private async void dgvDisponibles_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0 && dgvDisponibles.Rows[e.RowIndex].DataBoundItem is HabitacionModel h)
                    await SeleccionarYCotizarHabitacionAsync(h);
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al cotizar la habitación: {ex.Message}");
            }
        }

        internal async Task SeleccionarYCotizarHabitacionAsync(HabitacionModel h)
        {
            _habSeleccionada = h;
            _cotizacionActual = null;
            int version = ++_versionCotizacion;
            lblCotizacion.Text = "Calculando cotización...";
            await CotizarAsync(version);
        }

        private async void cboClientes_SelectedIndexChanged(object? sender, EventArgs e)
        {
            try
            {
                if (_habSeleccionada != null)
                {
                    _cotizacionActual = null;
                    int version = ++_versionCotizacion;
                    await CotizarAsync(version);
                }
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al actualizar la cotización del huésped: {ex.Message}");
            }
        }

        private async void btnRefrescarCli_Click(object? sender, EventArgs e)
        {
            try
            {
                await CargarClientesAsync(mostrarErrores: true);
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al recargar huéspedes: {ex.Message}");
            }
        }

        private async void btnCrearReserva_Click(object? sender, EventArgs e)
        {
            if (_creandoReservacion)
                return;

            _creandoReservacion = true;
            btnCrearReserva.Enabled = false;
            try
            {
                await CrearReservacionAsync();
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al crear la reservación: {ex.Message}", "Reservación");
            }
            finally
            {
                _creandoReservacion = false;
                if (!IsDisposed)
                    btnCrearReserva.Enabled = true;
            }
        }

        private async void btnCargarMatriz_Click(object? sender, EventArgs e)
        {
            try
            {
                await CargarMatrizAsync(mostrarErrores: true);
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al consultar la matriz de ocupación: {ex.Message}", "Matriz de ocupación");
            }
        }

        private async Task InicializarDatosAsync()
        {
            if (_habCtrl == null)
                return;

            var tiposRes = await _habCtrl.ListarTiposAsync();
            if (IsDisposed)
                return;

            var listaTipos = new List<TipoHabitacionModel> { new() { Id = 0, Nombre = "-- Todos los tipos --" } };
            if (tiposRes.Success && tiposRes.Data != null)
            {
                listaTipos.AddRange(tiposRes.Data);
            }
            else if (!tiposRes.Success)
            {
                MostrarErrorSiActivo(ObtenerMensajeError(tiposRes.Error, "No se pudieron cargar los tipos de habitación."));
            }

            cboTipo.DisplayMember = "Nombre";
            cboTipo.ValueMember = "Id";
            cboTipo.DataSource = listaTipos;

            await CargarClientesAsync(mostrarErrores: true);
            if (IsDisposed) return;

            await BuscarDisponiblesAsync(mostrarErrores: true);
            if (IsDisposed) return;

            await CargarMatrizAsync(mostrarErrores: true);
        }

        private async Task CargarClientesAsync(bool mostrarErrores)
        {
            if (_cliCtrl == null)
                return;

            var cliRes = await _cliCtrl.ListarAsync();
            if (IsDisposed)
                return;

            if (cliRes.Success && cliRes.Data != null)
            {
                int? clientePrevio = cboClientes.SelectedValue as int?;
                cboClientes.DisplayMember = "NombreCompleto";
                cboClientes.ValueMember = "Id";
                cboClientes.DataSource = cliRes.Data;

                if (clientePrevio.HasValue && cliRes.Data.Any(c => c.Id == clientePrevio.Value))
                    cboClientes.SelectedValue = clientePrevio.Value;
            }
            else if (mostrarErrores)
            {
                MostrarErrorSiActivo(ObtenerMensajeError(cliRes.Error, "No se pudo cargar el listado de huéspedes."));
            }
        }

        private async Task BuscarDisponiblesAsync(bool mostrarErrores)
        {
            if (_habCtrl == null)
                return;

            var entrada = DateOnly.FromDateTime(dtpEntrada.Value);
            var salida = DateOnly.FromDateTime(dtpSalida.Value);
            if (salida <= entrada)
            {
                if (mostrarErrores)
                {
                    MostrarErrorSiActivo(
                        "La fecha de salida debe ser posterior a la fecha de entrada.",
                        "Búsqueda de disponibilidad");
                }
                return;
            }

            int? tipoId = cboTipo.SelectedValue is int id && id > 0 ? id : null;
            var res = await _habCtrl.BuscarDisponiblesAsync(entrada, salida, (int)numHuespedes.Value, tipoId);
            if (IsDisposed)
                return;

            if (!res.Success || res.Data == null)
            {
                if (mostrarErrores)
                {
                    MostrarErrorSiActivo(
                        ObtenerMensajeError(res.Error, "No se pudo consultar la disponibilidad."),
                        "Búsqueda de disponibilidad");
                }
                return;
            }

            dgvDisponibles.DataSource = res.Data;

            if (_habSeleccionada != null)
            {
                var actualizada = res.Data.FirstOrDefault(h => h.Id == _habSeleccionada.Id);
                if (actualizada == null)
                {
                    _habSeleccionada = null;
                    _cotizacionActual = null;
                    _versionCotizacion++;
                    lblCotizacion.Text = ResumenCotizacionDefault;
                }
                else
                {
                    _habSeleccionada = actualizada;
                }
            }
        }

        private async Task CotizarAsync(int version)
        {
            if (_resCtrl == null || _habSeleccionada == null)
                return;

            var req = new CotizacionRequestModel
            {
                HabitacionId = _habSeleccionada.Id,
                ClienteId = cboClientes.SelectedValue as int?,
                FechaInicio = DateOnly.FromDateTime(dtpEntrada.Value),
                FechaFin = DateOnly.FromDateTime(dtpSalida.Value),
                CantidadHuespedes = (int)numHuespedes.Value
            };

            var res = await _resCtrl.CotizarAsync(req);
            if (IsDisposed || version != _versionCotizacion)
                return;

            if (!res.Success || res.Data == null)
            {
                _cotizacionActual = null;
                lblCotizacion.Text = $"No disponible: {ObtenerMensajeError(res.Error, "No se pudo calcular la cotización.")}";
                return;
            }

            if (!res.Data.Disponible)
            {
                _cotizacionActual = null;
                string detalle = string.IsNullOrWhiteSpace(res.Data.MensajeDisponibilidad)
                    ? "La habitación no se encuentra disponible para el rango seleccionado."
                    : res.Data.MensajeDisponibilidad;
                lblCotizacion.Text = $"Habitación no disponible para estas fechas: {detalle}";
                return;
            }

            _cotizacionActual = res.Data;
            AplicarResumenCotizacion(res.Data);
        }

        private void AplicarResumenCotizacion(CotizacionResponseModel c)
        {
            decimal pctIva = Math.Max(0m, c.PorcentajeIva) * 100m;
            var lineas = new List<string>
            {
                $"Habitación {c.HabitacionNumero} · {c.TipoHabitacion}",
                $"Hospedaje ({c.Noches} noche(s) × {c.TarifaBasePorNoche:C2}):  {c.SubtotalHospedaje:C2}"
            };

            if (c.RecargoTemporada > 0m || !string.IsNullOrWhiteSpace(c.DetalleTemporada))
                lineas.Add($"Temporada {c.DetalleTemporada}:  +{c.RecargoTemporada:C2}");
            if (c.RecargoPersonasExtra > 0m)
                lineas.Add($"Personas extra:  +{c.RecargoPersonasExtra:C2}");
            if (c.DescuentoCliente > 0m)
                lineas.Add($"Beneficio cliente frecuente:  -{c.DescuentoCliente:C2}");

            lineas.Add($"IVA ({pctIva:0.##}%):  {c.Impuestos:C2}");
            lineas.Add(string.Empty);
            lineas.Add($"Total estadía:  {c.CostoTotal:C2}");
            lineas.Add($"Anticipo mínimo (30%):  {c.MontoAnticipoRequerido:C2}");

            lblCotizacion.Text = string.Join("\r\n", lineas);
            numAnticipo.Value = Math.Clamp(c.MontoAnticipoRequerido, numAnticipo.Minimum, numAnticipo.Maximum);
        }

        internal async Task CrearReservacionAsync()
        {
            if (_resCtrl == null)
                return;

            var habSeleccionada = _habSeleccionada;
            if (habSeleccionada == null)
            {
                NotificarUsuario("Seleccione una habitación de la lista.", "Falta habitación", MessageBoxIcon.Warning);
                return;
            }

            if (_cotizacionActual == null || !_cotizacionActual.Disponible)
            {
                NotificarUsuario(
                    "Debe contar con una cotización vigente y disponible antes de crear la reservación.",
                    "Cotización requerida",
                    MessageBoxIcon.Warning);
                return;
            }

            if (cboClientes.SelectedValue is not int clienteId)
            {
                NotificarUsuario("Seleccione un huésped.", "Falta huésped", MessageBoxIcon.Warning);
                return;
            }

            DateOnly fechaInicio = DateOnly.FromDateTime(dtpEntrada.Value);
            DateOnly fechaFin = DateOnly.FromDateTime(dtpSalida.Value);
            if (fechaFin <= fechaInicio)
            {
                NotificarUsuario("La fecha de salida debe ser posterior a la fecha de entrada.", "Fechas inválidas", MessageBoxIcon.Warning);
                return;
            }

            var req = new CrearReservacionRequestModel
            {
                ClienteId = clienteId,
                HabitacionId = habSeleccionada.Id,
                FechaInicio = fechaInicio,
                FechaFin = fechaFin,
                HoraLlegadaPactada = TimeOnly.FromDateTime(dtpHoraLlegada.Value),
                CantidadHuespedes = (int)numHuespedes.Value,
                Acompanantes = txtAcompanantes.Text.Trim(),
                Observaciones = txtObservaciones.Text.Trim(),
                ConfirmarConAnticipo = chkConfirmarAnticipo.Checked,
                MontoAnticipoPagado = chkConfirmarAnticipo.Checked ? numAnticipo.Value : null,
                MetodoPagoAnticipo = chkConfirmarAnticipo.Checked ? cboMetodoPago.SelectedItem?.ToString() : null,
                ReferenciaPagoAnticipo = chkConfirmarAnticipo.Checked ? txtReferencia.Text.Trim() : null
            };

            var res = await _resCtrl.CrearAsync(req);
            if (IsDisposed)
                return;

            if (!res.Success || res.Data == null)
            {
                NotificarUsuario(
                    ObtenerMensajeError(res.Error, "No se pudo crear la reservación."),
                    "No se pudo crear la reservación",
                    MessageBoxIcon.Warning);
                await BuscarDisponiblesAsync(mostrarErrores: false);
                return;
            }

            NotificarUsuario(
                $"Reservación creada.\nCódigo: {res.Data.Codigo}\nEstado: {UiTheme.EtiquetaEstadoLegible(res.Data.Estado)}\nTotal: {res.Data.CostoTotal:C2}",
                "Reservación guardada",
                MessageBoxIcon.Information);

            _habSeleccionada = null;
            _cotizacionActual = null;
            _versionCotizacion++;
            lblCotizacion.Text = ResumenCotizacionDefault;
            txtAcompanantes.Clear();
            txtObservaciones.Clear();
            txtReferencia.Clear();

            await BuscarDisponiblesAsync(mostrarErrores: true);
            if (!IsDisposed)
                await CargarMatrizAsync(mostrarErrores: true);
        }

        private async Task CargarMatrizAsync(bool mostrarErrores)
        {
            if (_resCtrl == null)
                return;

            var inicio = DateOnly.FromDateTime(dtpMatrizDesde.Value);
            var fin = DateOnly.FromDateTime(dtpMatrizHasta.Value);
            if (fin < inicio)
            {
                if (mostrarErrores)
                {
                    MostrarErrorSiActivo(
                        "La fecha 'Hasta' debe ser mayor o igual a la fecha 'Desde'.",
                        "Matriz de ocupación");
                }
                return;
            }

            var res = await _resCtrl.ObtenerMatrizAsync(inicio, fin);
            if (IsDisposed)
                return;

            if (!res.Success || res.Data == null)
            {
                if (mostrarErrores)
                {
                    MostrarErrorSiActivo(
                        ObtenerMensajeError(res.Error, "No se pudo consultar la matriz de ocupación."),
                        "Matriz de ocupación");
                }
                return;
            }

            dgvMatriz.SuspendLayout();
            try
            {
                dgvMatriz.Columns.Clear();
                dgvMatriz.Rows.Clear();
                dgvMatriz.Columns.Add("Hab", "Hab.");
                dgvMatriz.Columns.Add("Tipo", "Tipo");

                if (res.Data.Count > 0)
                {
                    foreach (var d in res.Data[0].Dias)
                    {
                        var col = new DataGridViewTextBoxColumn
                        {
                            Name = d.Fecha.ToString("yyyy-MM-dd"),
                            HeaderText = d.Fecha.ToString("dd/MM"),
                            MinimumWidth = 96
                        };
                        dgvMatriz.Columns.Add(col);
                    }

                    foreach (var fila in res.Data)
                    {
                        int idx = dgvMatriz.Rows.Add();
                        var row = dgvMatriz.Rows[idx];
                        row.Cells[0].Value = fila.Numero;
                        row.Cells[1].Value = fila.TipoHabitacion;
                        for (int i = 0; i < fila.Dias.Count && i + 2 < row.Cells.Count; i++)
                        {
                            var dia = fila.Dias[i];
                            var cell = row.Cells[i + 2];
                            var (bg, fg, _) = UiTheme.ColoresEstado(dia.Estado);
                            cell.Value = dia.CodigoReservacion ?? UiTheme.EtiquetaEstadoLegible(dia.Estado);
                            cell.Style.BackColor = bg;
                            cell.Style.ForeColor = fg;
                            cell.Style.SelectionBackColor = bg;
                            cell.Style.SelectionForeColor = fg;
                            cell.Style.Font = _fontMatrizCelda;
                        }
                    }
                }
            }
            finally
            {
                dgvMatriz.ResumeLayout();
            }
        }

        private static DateTime ClampFecha(DateTime valor, DateTime min, DateTime max)
        {
            if (valor < min) return min;
            if (valor > max) return max;
            return valor;
        }

        private static string ObtenerMensajeError(string? error, string respaldo) =>
            string.IsNullOrWhiteSpace(error) ? respaldo : error;

        private void MostrarErrorSiActivo(string mensaje, string titulo = "Reservaciones")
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
    }
}
