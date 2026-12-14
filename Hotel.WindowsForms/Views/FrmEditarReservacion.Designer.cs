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
            pnlCardContenedor = new Panel();
            pnlContenedor = new Panel();
            flpBotones = new FlowLayoutPanel();
            btnGuardar = new Button();
            btnRecotizar = new Button();
            btnCancelar = new Button();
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
            pnlCardContenedor.SuspendLayout();
            pnlContenedor.SuspendLayout();
            flpBotones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numHuespedes).BeginInit();
            SuspendLayout();
            // 
            // pnlCardContenedor
            // 
            pnlCardContenedor.BackColor = Color.White;
            pnlCardContenedor.BorderStyle = BorderStyle.FixedSingle;
            pnlCardContenedor.Controls.Add(pnlContenedor);
            pnlCardContenedor.Dock = DockStyle.Fill;
            pnlCardContenedor.Location = new Point(12, 12);
            pnlCardContenedor.Name = "pnlCardContenedor";
            pnlCardContenedor.Padding = new Padding(2);
            pnlCardContenedor.Size = new Size(556, 516);
            pnlCardContenedor.TabIndex = 0;
            // 
            // pnlContenedor
            // 
            pnlContenedor.AutoScroll = true;
            pnlContenedor.AutoScrollMargin = new Size(0, 14);
            pnlContenedor.BackColor = Color.White;
            pnlContenedor.BorderStyle = BorderStyle.None;
            pnlContenedor.Controls.Add(flpBotones);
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
            pnlContenedor.Location = new Point(2, 2);
            pnlContenedor.Name = "pnlContenedor";
            pnlContenedor.Size = new Size(550, 510);
            pnlContenedor.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Georgia", 13F);
            lblTitulo.ForeColor = Color.FromArgb(35, 33, 30);
            lblTitulo.Location = new Point(20, 16);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(176, 21);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Editar reservación";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSubtitulo.AutoEllipsis = true;
            lblSubtitulo.Font = new Font("Segoe UI", 9F);
            lblSubtitulo.ForeColor = Color.FromArgb(109, 103, 94);
            lblSubtitulo.Location = new Point(20, 44);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(510, 20);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Solo editable mientras esté Pendiente o En espera de llegada";
            // 
            // lblHabitacion
            // 
            lblHabitacion.AutoSize = true;
            lblHabitacion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblHabitacion.Location = new Point(20, 81);
            lblHabitacion.Name = "lblHabitacion";
            lblHabitacion.Size = new Size(76, 15);
            lblHabitacion.TabIndex = 2;
            lblHabitacion.Text = "Habitación:";
            // 
            // cboHabitacion
            // 
            cboHabitacion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboHabitacion.DropDownStyle = ComboBoxStyle.DropDownList;
            cboHabitacion.FormattingEnabled = true;
            cboHabitacion.Location = new Point(148, 78);
            cboHabitacion.Name = "cboHabitacion";
            cboHabitacion.Size = new Size(382, 24);
            cboHabitacion.TabIndex = 3;
            cboHabitacion.SelectedIndexChanged += ParametroEstadia_Changed;
            // 
            // lblEntrada
            // 
            lblEntrada.AutoSize = true;
            lblEntrada.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEntrada.Location = new Point(20, 117);
            lblEntrada.Name = "lblEntrada";
            lblEntrada.Size = new Size(92, 15);
            lblEntrada.TabIndex = 4;
            lblEntrada.Text = "Fecha entrada:";
            // 
            // dtpEntrada
            // 
            dtpEntrada.Format = DateTimePickerFormat.Short;
            dtpEntrada.Location = new Point(148, 114);
            dtpEntrada.Name = "dtpEntrada";
            dtpEntrada.Size = new Size(180, 24);
            dtpEntrada.TabIndex = 5;
            dtpEntrada.ValueChanged += ParametroEstadia_Changed;
            // 
            // lblSalida
            // 
            lblSalida.AutoSize = true;
            lblSalida.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSalida.Location = new Point(20, 153);
            lblSalida.Name = "lblSalida";
            lblSalida.Size = new Size(83, 15);
            lblSalida.TabIndex = 6;
            lblSalida.Text = "Fecha salida:";
            // 
            // dtpSalida
            // 
            dtpSalida.Format = DateTimePickerFormat.Short;
            dtpSalida.Location = new Point(148, 150);
            dtpSalida.Name = "dtpSalida";
            dtpSalida.Size = new Size(180, 24);
            dtpSalida.TabIndex = 7;
            dtpSalida.ValueChanged += ParametroEstadia_Changed;
            // 
            // lblHoraLlegada
            // 
            lblHoraLlegada.AutoSize = true;
            lblHoraLlegada.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblHoraLlegada.Location = new Point(20, 189);
            lblHoraLlegada.Name = "lblHoraLlegada";
            lblHoraLlegada.Size = new Size(94, 15);
            lblHoraLlegada.TabIndex = 8;
            lblHoraLlegada.Text = "Hora llegada:";
            // 
            // dtpHoraLlegada
            // 
            dtpHoraLlegada.CustomFormat = "HH:mm";
            dtpHoraLlegada.Format = DateTimePickerFormat.Custom;
            dtpHoraLlegada.Location = new Point(148, 186);
            dtpHoraLlegada.Name = "dtpHoraLlegada";
            dtpHoraLlegada.ShowUpDown = true;
            dtpHoraLlegada.Size = new Size(120, 24);
            dtpHoraLlegada.TabIndex = 9;
            // 
            // lblHuespedes
            // 
            lblHuespedes.AutoSize = true;
            lblHuespedes.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblHuespedes.Location = new Point(20, 224);
            lblHuespedes.Name = "lblHuespedes";
            lblHuespedes.Size = new Size(76, 15);
            lblHuespedes.TabIndex = 10;
            lblHuespedes.Text = "Huéspedes:";
            // 
            // numHuespedes
            // 
            numHuespedes.Location = new Point(148, 222);
            numHuespedes.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            numHuespedes.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numHuespedes.Name = "numHuespedes";
            numHuespedes.Size = new Size(120, 24);
            numHuespedes.TabIndex = 11;
            numHuespedes.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numHuespedes.ValueChanged += ParametroEstadia_Changed;
            // 
            // lblAcompanantes
            // 
            lblAcompanantes.AutoSize = true;
            lblAcompanantes.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAcompanantes.Location = new Point(20, 261);
            lblAcompanantes.Name = "lblAcompanantes";
            lblAcompanantes.Size = new Size(98, 15);
            lblAcompanantes.TabIndex = 12;
            lblAcompanantes.Text = "Acompañantes:";
            // 
            // txtAcompanantes
            // 
            txtAcompanantes.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAcompanantes.Location = new Point(148, 258);
            txtAcompanantes.Name = "txtAcompanantes";
            txtAcompanantes.Size = new Size(382, 24);
            txtAcompanantes.TabIndex = 13;
            // 
            // lblObservaciones
            // 
            lblObservaciones.AutoSize = true;
            lblObservaciones.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblObservaciones.Location = new Point(20, 297);
            lblObservaciones.Name = "lblObservaciones";
            lblObservaciones.Size = new Size(98, 15);
            lblObservaciones.TabIndex = 14;
            lblObservaciones.Text = "Observaciones:";
            // 
            // txtObservaciones
            // 
            txtObservaciones.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtObservaciones.Location = new Point(148, 294);
            txtObservaciones.Name = "txtObservaciones";
            txtObservaciones.Size = new Size(382, 24);
            txtObservaciones.TabIndex = 15;
            // 
            // lblCotizacion
            // 
            lblCotizacion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblCotizacion.BackColor = Color.FromArgb(247, 245, 240);
            lblCotizacion.BorderStyle = BorderStyle.FixedSingle;
            lblCotizacion.Font = new Font("Segoe UI", 8.8F);
            lblCotizacion.Location = new Point(20, 334);
            lblCotizacion.Name = "lblCotizacion";
            lblCotizacion.Padding = new Padding(10);
            lblCotizacion.Size = new Size(510, 114);
            lblCotizacion.TabIndex = 16;
            lblCotizacion.Text = "Presione 'Recotizar' para previsualizar el nuevo total antes de guardar.";
            // 
            // flpBotones
            // 
            flpBotones.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            flpBotones.AutoSize = true;
            flpBotones.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpBotones.BackColor = Color.White;
            flpBotones.Controls.Add(btnGuardar);
            flpBotones.Controls.Add(btnRecotizar);
            flpBotones.Controls.Add(btnCancelar);
            flpBotones.FlowDirection = FlowDirection.RightToLeft;
            flpBotones.Location = new Point(20, 458);
            flpBotones.Name = "flpBotones";
            flpBotones.Size = new Size(510, 42);
            flpBotones.TabIndex = 17;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(31, 53, 46);
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(332, 3);
            btnGuardar.Margin = new Padding(6, 3, 0, 3);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(178, 36);
            btnGuardar.TabIndex = 2;
            btnGuardar.Text = "Guardar cambios";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnRecotizar
            // 
            btnRecotizar.BackColor = Color.FromArgb(100, 116, 139);
            btnRecotizar.FlatAppearance.BorderSize = 0;
            btnRecotizar.FlatStyle = FlatStyle.Flat;
            btnRecotizar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnRecotizar.ForeColor = Color.White;
            btnRecotizar.Location = new Point(196, 3);
            btnRecotizar.Margin = new Padding(6, 3, 6, 3);
            btnRecotizar.Name = "btnRecotizar";
            btnRecotizar.Size = new Size(124, 36);
            btnRecotizar.TabIndex = 1;
            btnRecotizar.Text = "Recotizar";
            btnRecotizar.UseVisualStyleBackColor = false;
            btnRecotizar.Click += btnRecotizar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(100, 116, 139);
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(74, 3);
            btnCancelar.Margin = new Padding(0, 3, 6, 3);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(116, 36);
            btnCancelar.TabIndex = 0;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // FrmEditarReservacion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 242, 236);
            ClientSize = new Size(580, 540);
            Controls.Add(pnlCardContenedor);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = false;
            MinimumSize = new Size(560, 520);
            Name = "FrmEditarReservacion";
            Padding = new Padding(12);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Editar reservación";
            Load += FrmEditarReservacion_Load;
            pnlCardContenedor.ResumeLayout(false);
            pnlContenedor.ResumeLayout(false);
            pnlContenedor.PerformLayout();
            flpBotones.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numHuespedes).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCardContenedor;
        private Panel pnlContenedor;
        private FlowLayoutPanel flpBotones;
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
