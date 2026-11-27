using Hotel.WindowsForms.Controllers;
using Hotel.WindowsForms.Helpers;
using Hotel.WindowsForms.Models;

namespace Hotel.WindowsForms.Views
{
    public partial class FrmEditarReservacion : Form
    {
        private readonly ReservacionesMvcController? _resCtrl;
        private readonly HabitacionesMvcController? _habCtrl;
        private readonly ReservacionModel? _reserva;

        private bool _cargandoFormulario;
        private int _versionCotizacion;

        public FrmEditarReservacion()
        {
            InitializeComponent();
            UiTheme.AplicarEstiloFormulario(this);
            UiTheme.EstilizarBotonSecundario(btnCancelar);
            UiTheme.EstilizarBotonSecundario(btnRecotizar);
            UiTheme.EstilizarBotonPrimario(btnGuardar);
        }

        public FrmEditarReservacion(HotelAppContext app) : this()
        {
            _resCtrl = new ReservacionesMvcController(app.Api);
            _habCtrl = new HabitacionesMvcController(app.Api);
        }

        public FrmEditarReservacion(HotelAppContext app, ReservacionModel reserva) : this(app)
        {
            _reserva = reserva;
        }

        private async void FrmEditarReservacion_Load(object? sender, EventArgs e)
        {
            if (_habCtrl == null || _reserva == null)
                return;

            _cargandoFormulario = true;
            try
            {
                lblTitulo.Text = $"Editar reservación {_reserva.Codigo}";
                lblSubtitulo.Text =
                    $"Huésped: {_reserva.ClienteNombreCompleto} | Estado: {UiTheme.EtiquetaEstadoLegible(_reserva.Estado)} | Pagado: {_reserva.TotalPagado:C2}";

                var habsRes = await _habCtrl.ListarHabitacionesAsync(soloActivas: true);
                if (IsDisposed)
                    return;

                if (habsRes.Success && habsRes.Data != null)
                {
                    var items = habsRes.Data
                        .Select(h => new
                        {
                            h.Id,
                            Texto = $"Hab. {h.Numero} - {h.TipoHabitacionNombre} (Cap: {h.CapacidadAdultos + h.CapacidadNinos}, {h.PrecioBasePorNoche:C2}/noche)"
                        })
                        .ToList();

                    cboHabitacion.DataSource = items;
                    cboHabitacion.DisplayMember = "Texto";
                    cboHabitacion.ValueMember = "Id";
                    cboHabitacion.SelectedValue = _reserva.HabitacionId;
                }
                else
                {
                    MostrarErrorSiActivo(
                        ObtenerMensajeError(habsRes.Error, "No se pudo cargar el catálogo de habitaciones."),
                        "Habitaciones");
                }

                DateTime entrada = ClampFecha(_reserva.FechaInicio.ToDateTime(TimeOnly.MinValue), dtpEntrada.MinDate, dtpEntrada.MaxDate);
                DateTime salida = ClampFecha(_reserva.FechaFin.ToDateTime(TimeOnly.MinValue), dtpSalida.MinDate, dtpSalida.MaxDate);
                dtpEntrada.Value = entrada;
                dtpSalida.Value = salida;

                var hora = _reserva.HoraLlegadaPactada ?? new TimeOnly(15, 0);
                dtpHoraLlegada.Value = DateTime.Today.Add(hora.ToTimeSpan());
                numHuespedes.Value = Math.Clamp(_reserva.CantidadHuespedes, (int)numHuespedes.Minimum, (int)numHuespedes.Maximum);
                txtAcompanantes.Text = _reserva.Acompanantes ?? string.Empty;
                txtObservaciones.Text = _reserva.Observaciones ?? string.Empty;
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"No se pudieron cargar los datos de la reservación: {ex.Message}");
            }
            finally
            {
                _cargandoFormulario = false;
            }

            try
            {
                await RecotizarAsync(++_versionCotizacion);
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al calcular la cotización inicial: {ex.Message}");
            }
        }

        private async void ParametroEstadia_Changed(object? sender, EventArgs e)
        {
            if (_cargandoFormulario)
                return;

            try
            {
                int version = ++_versionCotizacion;
                if (dtpSalida.Value.Date <= dtpEntrada.Value.Date)
                {
                    lblCotizacion.Text = "La fecha de salida debe ser posterior a la fecha de entrada.";
                    return;
                }

                lblCotizacion.Text = "Recalculando cotización...";
                await RecotizarAsync(version);
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al recalcular la cotización: {ex.Message}");
            }
        }

        private async void btnRecotizar_Click(object? sender, EventArgs e)
        {
            try
            {
                await RecotizarAsync(++_versionCotizacion);
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al recotizar la reservación: {ex.Message}");
            }
        }

        private async void btnGuardar_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_resCtrl == null || _reserva == null)
                    return;

                if (cboHabitacion.SelectedValue is not int habId)
                {
                    MessageBox.Show("Seleccione una habitación válida.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DateOnly entrada = DateOnly.FromDateTime(dtpEntrada.Value);
                DateOnly salida = DateOnly.FromDateTime(dtpSalida.Value);
                if (salida <= entrada)
                {
                    MessageBox.Show("La fecha de salida debe ser posterior a la fecha de entrada.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var req = new ModificarReservacionRequestModel
                {
                    HabitacionId = habId,
                    FechaInicio = entrada,
                    FechaFin = salida,
                    HoraLlegadaPactada = TimeOnly.FromDateTime(dtpHoraLlegada.Value),
                    CantidadHuespedes = (int)numHuespedes.Value,
                    Acompanantes = txtAcompanantes.Text.Trim(),
                    Observaciones = txtObservaciones.Text.Trim(),
                    RowVersion = _reserva.RowVersion
                };

                var res = await _resCtrl.ModificarAsync(_reserva.Id, req);
                if (IsDisposed)
                    return;

                if (!res.Success || res.Data == null)
                {
                    if (res.StatusCode == 409)
                    {
                        string detalle = string.IsNullOrWhiteSpace(res.Error)
                            ? "La reservación fue modificada por otro usuario o sesión."
                            : res.Error;
                        MessageBox.Show(
                            $"{detalle}\n\nCierre esta ventana y recargue la reservación antes de intentar guardar nuevamente.",
                            "Conflicto de concurrencia",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    MessageBox.Show(
                        ObtenerMensajeError(res.Error, "No se pudo modificar la reservación."),
                        "No se pudo modificar",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show(
                    $"Reservación {res.Data.Codigo} actualizada.\nNuevo estado: {UiTheme.EtiquetaEstadoLegible(res.Data.Estado)}\nNuevo total: {res.Data.CostoTotal:C2}",
                    "Reservación modificada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MostrarErrorSiActivo($"Error al guardar cambios de la reservación: {ex.Message}");
            }
        }

        private void btnCancelar_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private async Task RecotizarAsync(int version)
        {
            if (_resCtrl == null || _reserva == null || cboHabitacion.SelectedValue is not int habId)
                return;

            DateOnly entrada = DateOnly.FromDateTime(dtpEntrada.Value);
            DateOnly salida = DateOnly.FromDateTime(dtpSalida.Value);
            if (salida <= entrada)
            {
                lblCotizacion.Text = "La fecha de salida debe ser posterior a la fecha de entrada.";
                return;
            }

            var res = await _resCtrl.CotizarAsync(new CotizacionRequestModel
            {
                HabitacionId = habId,
                ClienteId = _reserva.ClienteId,
                FechaInicio = entrada,
                FechaFin = salida,
                CantidadHuespedes = (int)numHuespedes.Value
            });

            if (IsDisposed || version != _versionCotizacion)
                return;

            if (!res.Success || res.Data == null)
            {
                lblCotizacion.Text = ObtenerMensajeError(res.Error, "No se pudo calcular la cotización.");
                return;
            }

            AplicarResumenCotizacion(res.Data);
        }

        private void AplicarResumenCotizacion(CotizacionResponseModel c)
        {
            decimal pctIva = c.PorcentajeIva > 0m ? c.PorcentajeIva * 100m : 13m;
            lblCotizacion.Text =
                $"Hab. {c.HabitacionNumero} ({c.TipoHabitacion}) | {c.Noches} noche(s) x {c.TarifaBasePorNoche:C2}\r\n" +
                $"Subtotal: {c.SubtotalHospedaje:C2} | Temp.: +{c.RecargoTemporada:C2} | Extra: +{c.RecargoPersonasExtra:C2}\r\n" +
                $"Descuento: -{c.DescuentoCliente:C2} | IVA ({pctIva:0.##}%): {c.Impuestos:C2}\r\n" +
                $"NUEVO TOTAL: {c.CostoTotal:C2} | Anticipo mín. (30%): {c.MontoAnticipoRequerido:C2}\r\n" +
                $"* La disponibilidad final se revalida en servidor excluyendo esta reserva.";
        }

        private static DateTime ClampFecha(DateTime valor, DateTime min, DateTime max)
        {
            if (valor < min) return min;
            if (valor > max) return max;
            return valor;
        }

        private static string ObtenerMensajeError(string? error, string respaldo) =>
            string.IsNullOrWhiteSpace(error) ? respaldo : error;

        private void MostrarErrorSiActivo(string mensaje, string titulo = "Editar reservación")
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            MessageBox.Show(this, mensaje, titulo, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
