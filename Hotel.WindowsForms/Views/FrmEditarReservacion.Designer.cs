namespace Hotel.WindowsForms.Views
{
    partial class FrmEditarReservacion
    {
        private System.ComponentModel.IContainer components = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            pnlContenedor = new Panel();
            btnCancelar = new Button();
            btnGuardar = new Button();
            btnRecotizar = new Button();
            lblCotizacion = new Label();
            txtObservaciones = new TextBox();
            txtAcompanantes = new TextBox();
            numHuespedes = new NumericUpDown();
            dtpHoraLlegada = new DateTimePicker();
            dtpSalida = new DateTimePicker();
            dtpEntrada = new DateTimePicker();
            cboHabitacion = new ComboBox();
            lblObservaciones = new Label();
            lblAcompanantes = new Label();
            lblHuespedes = new Label();
            lblHoraLlegada = new Label();
            lblSalida = new Label();
            lblEntrada = new Label();
            lblHabitacion = new Label();
            lblSubtitulo = new Label();
            lblTitulo = new Label();
            pnlContenedor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numHuespedes).BeginInit();
            SuspendLayout();
            // 
            // pnlContenedor
            // 
            pnlContenedor.AutoScroll = true;
            pnlContenedor.BackColor = Color.White;
            pnlContenedor.BorderStyle = BorderStyle.FixedSingle;
            pnlContenedor.Controls.Add(btnCancelar);
            pnlContenedor.Controls.Add(btnGuardar);
            pnlContenedor.Controls.Add(btnRecotizar);
            pnlContenedor.Controls.Add(lblCotizacion);
            pnlContenedor.Controls.Add(txtObservaciones);
            pnlContenedor.Controls.Add(txtAcompanantes);
            pnlContenedor.Controls.Add(numHuespedes);
            pnlContenedor.Controls.Add(dtpHoraLlegada);
            pnlContenedor.Controls.Add(dtpSalida);
            pnlContenedor.Controls.Add(dtpEntrada);
            pnlContenedor.Controls.Add(cboHabitacion);
            pnlContenedor.Controls.Add(lblObservaciones);
            pnlContenedor.Controls.Add(lblAcompanantes);
            pnlContenedor.Controls.Add(lblHuespedes);
            pnlContenedor.Controls.Add(lblHoraLlegada);
            pnlContenedor.Controls.Add(lblSalida);
            pnlContenedor.Controls.Add(lblEntrada);
            pnlContenedor.Controls.Add(lblHabitacion);
            pnlContenedor.Controls.Add(lblSubtitulo);
            pnlContenedor.Controls.Add(lblTitulo);
            pnlContenedor.Dock = DockStyle.Fill;
            pnlContenedor.Location = new Point(12, 12);
            pnlContenedor.Name = "pnlContenedor";
            pnlContenedor.Size = new Size(476, 516);
            pnlContenedor.TabIndex = 0;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(100, 116, 139);
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(20, 456);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(116, 36);
            btnCancelar.TabIndex = 19;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(22, 163, 74);
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(276, 456);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(176, 36);
            btnGuardar.TabIndex = 18;
            btnGuardar.Text = "Guardar Cambios";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnRecotizar
            // 
            btnRecotizar.BackColor = Color.FromArgb(37, 99, 235);
            btnRecotizar.FlatAppearance.BorderSize = 0;
            btnRecotizar.FlatStyle = FlatStyle.Flat;
            btnRecotizar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnRecotizar.ForeColor = Color.White;
            btnRecotizar.Location = new Point(144, 456);
            btnRecotizar.Name = "btnRecotizar";
            btnRecotizar.Size = new Size(124, 36);
            btnRecotizar.TabIndex = 17;
            btnRecotizar.Text = "Recotizar";
            btnRecotizar.UseVisualStyleBackColor = false;
            btnRecotizar.Click += btnRecotizar_Click;
            // 
            // lblCotizacion
            // 
            lblCotizacion.BackColor = Color.FromArgb(247, 245, 240);
            lblCotizacion.BorderStyle = BorderStyle.FixedSingle;
            lblCotizacion.Font = new Font("Segoe UI", 8.8F);
            lblCotizacion.Location = new Point(20, 336);
            lblCotizacion.Name = "lblCotizacion";
            lblCotizacion.Padding = new Padding(8);
            lblCotizacion.Size = new Size(432, 108);
            lblCotizacion.TabIndex = 16;
            lblCotizacion.Text = "Presione 'Recotizar' para previsualizar el nuevo total antes de guardar.";
            // 
            // txtObservaciones
            // 
            txtObservaciones.Location = new Point(148, 296);
            txtObservaciones.Name = "txtObservaciones";
            txtObservaciones.Size = new Size(304, 23);
            txtObservaciones.TabIndex = 15;
            // 
            // txtAcompanantes
            // 
            txtAcompanantes.Location = new Point(148, 260);
            txtAcompanantes.Name = "txtAcompanantes";
            txtAcompanantes.Size = new Size(304, 23);
            txtAcompanantes.TabIndex = 14;
            // 
            // numHuespedes
            // 
            numHuespedes.Location = new Point(148, 224);
            numHuespedes.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            numHuespedes.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numHuespedes.Name = "numHuespedes";
            numHuespedes.Size = new Size(120, 23);
            numHuespedes.TabIndex = 13;
            numHuespedes.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // dtpHoraLlegada
            // 
            dtpHoraLlegada.CustomFormat = "HH:mm";
            dtpHoraLlegada.Format = DateTimePickerFormat.Custom;
            dtpHoraLlegada.Location = new Point(148, 188);
            dtpHoraLlegada.Name = "dtpHoraLlegada";
            dtpHoraLlegada.ShowUpDown = true;
            dtpHoraLlegada.Size = new Size(120, 23);
            dtpHoraLlegada.TabIndex = 12;
            // 
            // dtpSalida
            // 
            dtpSalida.Format = DateTimePickerFormat.Short;
            dtpSalida.Location = new Point(148, 152);
            dtpSalida.Name = "dtpSalida";
            dtpSalida.Size = new Size(180, 23);
            dtpSalida.TabIndex = 11;
            // 
            // dtpEntrada
            // 
            dtpEntrada.Format = DateTimePickerFormat.Short;
            dtpEntrada.Location = new Point(148, 116);
            dtpEntrada.Name = "dtpEntrada";
            dtpEntrada.Size = new Size(180, 23);
            dtpEntrada.TabIndex = 10;
            // 
            // cboHabitacion
            // 
            cboHabitacion.DropDownStyle = ComboBoxStyle.DropDownList;
            cboHabitacion.FormattingEnabled = true;
            cboHabitacion.Location = new Point(148, 80);
            cboHabitacion.Name = "cboHabitacion";
            cboHabitacion.Size = new Size(304, 23);
            cboHabitacion.TabIndex = 9;
            // 
            // lblObservaciones
            // 
            lblObservaciones.AutoSize = true;
            lblObservaciones.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblObservaciones.Location = new Point(20, 299);
            lblObservaciones.Name = "lblObservaciones";
            lblObservaciones.Size = new Size(94, 15);
            lblObservaciones.TabIndex = 8;
            lblObservaciones.Text = "Observaciones:";
            // 
            // lblAcompanantes
            // 
            lblAcompanantes.AutoSize = true;
            lblAcompanantes.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAcompanantes.Location = new Point(20, 263);
            lblAcompanantes.Name = "lblAcompanantes";
            lblAcompanantes.Size = new Size(94, 15);
            lblAcompanantes.TabIndex = 7;
            lblAcompanantes.Text = "Acompanantes:";
            // 
            // lblHuespedes
            // 
            lblHuespedes.AutoSize = true;
            lblHuespedes.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblHuespedes.Location = new Point(20, 226);
            lblHuespedes.Name = "lblHuespedes";
            lblHuespedes.Size = new Size(76, 15);
            lblHuespedes.TabIndex = 6;
            lblHuespedes.Text = "Huespedes:";
            // 
            // lblHoraLlegada
            // 
            lblHoraLlegada.AutoSize = true;
            lblHoraLlegada.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblHoraLlegada.Location = new Point(20, 191);
            lblHoraLlegada.Name = "lblHoraLlegada";
            lblHoraLlegada.Size = new Size(88, 15);
            lblHoraLlegada.TabIndex = 5;
            lblHoraLlegada.Text = "Hora Llegada:";
            // 
            // lblSalida
            // 
            lblSalida.AutoSize = true;
            lblSalida.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSalida.Location = new Point(20, 155);
            lblSalida.Name = "lblSalida";
            lblSalida.Size = new Size(83, 15);
            lblSalida.TabIndex = 4;
            lblSalida.Text = "Fecha Salida:";
            // 
            // lblEntrada
            // 
            lblEntrada.AutoSize = true;
            lblEntrada.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEntrada.Location = new Point(20, 119);
            lblEntrada.Name = "lblEntrada";
            lblEntrada.Size = new Size(92, 15);
            lblEntrada.TabIndex = 3;
            lblEntrada.Text = "Fecha Entrada:";
            // 
            // lblHabitacion
            // 
            lblHabitacion.AutoSize = true;
            lblHabitacion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblHabitacion.Location = new Point(20, 83);
            lblHabitacion.Name = "lblHabitacion";
            lblHabitacion.Size = new Size(73, 15);
            lblHabitacion.TabIndex = 2;
            lblHabitacion.Text = "Habitacion:";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 9F);
            lblSubtitulo.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitulo.Location = new Point(20, 44);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(216, 15);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Solo editable en PendientePago o Confirmada";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(15, 30, 54);
            lblTitulo.Location = new Point(20, 16);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(165, 21);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Editar Reservacion";
            // 
            // FrmEditarReservacion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 246, 250);
            ClientSize = new Size(500, 540);
            Controls.Add(pnlContenedor);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmEditarReservacion";
            Padding = new Padding(12);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Editar Reservacion";
            Load += FrmEditarReservacion_Load;
            pnlContenedor.ResumeLayout(false);
            pnlContenedor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numHuespedes).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlContenedor;
        private Button btnCancelar;
        private Button btnGuardar;
        private Button btnRecotizar;
        private Label lblCotizacion;
        private TextBox txtObservaciones;
        private TextBox txtAcompanantes;
        private NumericUpDown numHuespedes;
        private DateTimePicker dtpHoraLlegada;
        private DateTimePicker dtpSalida;
        private DateTimePicker dtpEntrada;
        private ComboBox cboHabitacion;
        private Label lblObservaciones;
        private Label lblAcompanantes;
        private Label lblHuespedes;
        private Label lblHoraLlegada;
        private Label lblSalida;
        private Label lblEntrada;
        private Label lblHabitacion;
        private Label lblSubtitulo;
        private Label lblTitulo;
    }
}
