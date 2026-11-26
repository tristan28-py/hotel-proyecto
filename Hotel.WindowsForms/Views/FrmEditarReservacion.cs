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

        public FrmEditarReservacion()
        {
            InitializeComponent();
            UiTheme.AplicarEstiloFormulario(this);
            lblTitulo.Font = new Font("Georgia", 13f);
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
            if (_habCtrl == null || _reserva == null) return;

            lblTitulo.Text = $"Editar Reservacion {_reserva.Codigo}";
            lblSubtitulo.Text = $"Huesped: {_reserva.ClienteNombreCompleto} | Estado: {_reserva.Estado} | Pagado: {_reserva.TotalPagado:C2}";

            var habsRes = await _habCtrl.ListarHabitacionesAsync(soloActivas: true);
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

            dtpEntrada.Value = _reserva.FechaInicio.ToDateTime(TimeOnly.MinValue);
            dtpSalida.Value = _reserva.FechaFin.ToDateTime(TimeOnly.MinValue);
            var hora = _reserva.HoraLlegadaPactada ?? new TimeOnly(15, 0);
            dtpHoraLlegada.Value = DateTime.Today.Add(hora.ToTimeSpan());
            numHuespedes.Value = Math.Clamp(_reserva.CantidadHuespedes, 1, 20);
            txtAcompanantes.Text = _reserva.Acompanantes ?? string.Empty;
            txtObservaciones.Text = _reserva.Observaciones ?? string.Empty;

            await RecotizarAsync();
        }

        private async void btnRecotizar_Click(object? sender, EventArgs e)
        {
            await RecotizarAsync();
        }

        private async void btnGuardar_Click(object? sender, EventArgs e)
        {
            if (_resCtrl == null || _reserva == null) return;
            if (cboHabitacion.SelectedValue is not int habId)
            {
                MessageBox.Show("Seleccione una habitacion valida.", "Validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var req = new ModificarReservacionRequestModel
            {
                HabitacionId = habId,
                FechaInicio = DateOnly.FromDateTime(dtpEntrada.Value),
                FechaFin = DateOnly.FromDateTime(dtpSalida.Value),
                HoraLlegadaPactada = TimeOnly.FromDateTime(dtpHoraLlegada.Value),
                CantidadHuespedes = (int)numHuespedes.Value,
                Acompanantes = txtAcompanantes.Text.Trim(),
                Observaciones = txtObservaciones.Text.Trim()
            };

            var res = await _resCtrl.ModificarAsync(_reserva.Id, req);
            if (!res.Success || res.Data == null)
            {
                MessageBox.Show(res.Error, "No se pudo modificar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(
                $"Reservacion {res.Data.Codigo} actualizada.\nNuevo estado: {res.Data.Estado}\nNuevo total: {res.Data.CostoTotal:C2}",
                "Reservacion Modificada",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancelar_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private async Task RecotizarAsync()
        {
            if (_resCtrl == null || _reserva == null || cboHabitacion.SelectedValue is not int habId) return;

            var res = await _resCtrl.CotizarAsync(new CotizacionRequestModel
            {
                HabitacionId = habId,
                ClienteId = _reserva.ClienteId,
                FechaInicio = DateOnly.FromDateTime(dtpEntrada.Value),
                FechaFin = DateOnly.FromDateTime(dtpSalida.Value),
                CantidadHuespedes = (int)numHuespedes.Value
            });

            if (!res.Success || res.Data == null)
            {
                lblCotizacion.Text = res.Error ?? "No se pudo calcular la cotizacion.";
                return;
            }

            var c = res.Data;
            lblCotizacion.Text =
                $"Hab. {c.HabitacionNumero} ({c.TipoHabitacion}) | {c.Noches} noche(s) x {c.TarifaBasePorNoche:C2}\r\n" +
                $"Subtotal: {c.SubtotalHospedaje:C2} | Temp.: +{c.RecargoTemporada:C2} | Extra: +{c.RecargoPersonasExtra:C2}\r\n" +
                $"Descuento: -{c.DescuentoCliente:C2} | IVA (16%): {c.Impuestos:C2}\r\n" +
                $"NUEVO TOTAL: {c.CostoTotal:C2} | Anticipo min. (30%): {c.MontoAnticipoRequerido:C2}\r\n" +
                $"* La disponibilidad final se revalida en servidor excluyendo esta reserva.";
        }
    }
}
