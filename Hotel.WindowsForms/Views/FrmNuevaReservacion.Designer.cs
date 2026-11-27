namespace Hotel.WindowsForms.Views
{
    partial class FrmNuevaReservacion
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
            tabReservaciones = new TabControl();
            tabAsistente = new TabPage();
            splitAsistente = new SplitContainer();
            pnlCardIzquierdo = new Panel();
            dgvDisponibles = new DataGridView();
            pnlBuscador = new FlowLayoutPanel();
            lblEntrada = new Label();
            dtpEntrada = new DateTimePicker();
            lblSalida = new Label();
            dtpSalida = new DateTimePicker();
            lblNoches = new Label();
            lblHuespedes = new Label();
            numHuespedes = new NumericUpDown();
            lblTipo = new Label();
            cboTipo = new ComboBox();
            btnBuscarDisp = new Button();
            pnlCardCotizacion = new Panel();
            pnlCotizacion = new Panel();
            btnCrearReserva = new Button();
            grpAnticipo = new GroupBox();
            txtReferencia = new TextBox();
            cboMetodoPago = new ComboBox();
            numAnticipo = new NumericUpDown();
            lblRef = new Label();
            lblMetodo = new Label();
            lblMontoAnt = new Label();
            chkConfirmarAnticipo = new CheckBox();
            txtObservaciones = new TextBox();
            txtAcompanantes = new TextBox();
            lblCotizacion = new Label();
            btnRefrescarCli = new Button();
            cboClientes = new ComboBox();
            lblCliente = new Label();
            dtpHoraLlegada = new DateTimePicker();
            lblHoraLlegada = new Label();
            calRangoFechas = new MonthCalendar();
            lblCalendario = new Label();
            lblPaso3 = new Label();
            tabMatriz = new TabPage();
            pnlCardMatriz = new Panel();
            dgvMatriz = new DataGridView();
            pnlMatrizTop = new FlowLayoutPanel();
            lblDesde = new Label();
            dtpMatrizDesde = new DateTimePicker();
            lblHasta = new Label();
            dtpMatrizHasta = new DateTimePicker();
            btnCargarMatriz = new Button();
            tabReservaciones.SuspendLayout();
            tabAsistente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitAsistente).BeginInit();
            splitAsistente.Panel1.SuspendLayout();
            splitAsistente.Panel2.SuspendLayout();
            splitAsistente.SuspendLayout();
            pnlCardIzquierdo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDisponibles).BeginInit();
            pnlBuscador.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numHuespedes).BeginInit();
            pnlCardCotizacion.SuspendLayout();
            pnlCotizacion.SuspendLayout();
            grpAnticipo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numAnticipo).BeginInit();
            tabMatriz.SuspendLayout();
            pnlCardMatriz.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMatriz).BeginInit();
            pnlMatrizTop.SuspendLayout();
            SuspendLayout();
            // 
            // tabReservaciones
            // 
            tabReservaciones.Controls.Add(tabAsistente);
            tabReservaciones.Controls.Add(tabMatriz);
            tabReservaciones.Dock = DockStyle.Fill;
            tabReservaciones.Font = new Font("Segoe UI", 9.5F);
            tabReservaciones.Location = new Point(0, 0);
            tabReservaciones.Name = "tabReservaciones";
            tabReservaciones.SelectedIndex = 0;
            tabReservaciones.Size = new Size(1074, 690);
            tabReservaciones.TabIndex = 0;
            // 
            // tabAsistente
            // 
            tabAsistente.BackColor = Color.FromArgb(245, 242, 236);
            tabAsistente.Controls.Add(splitAsistente);
            tabAsistente.Location = new Point(4, 25);
            tabAsistente.Name = "tabAsistente";
            tabAsistente.Padding = new Padding(8);
            tabAsistente.Size = new Size(1066, 661);
            tabAsistente.TabIndex = 0;
            tabAsistente.Text = "Asistente de nueva reservación";
            // 
            // splitAsistente
            // 
            splitAsistente.BackColor = Color.FromArgb(245, 242, 236);
            splitAsistente.Dock = DockStyle.Fill;
            splitAsistente.Location = new Point(8, 8);
            splitAsistente.Name = "splitAsistente";
            splitAsistente.Panel1.Controls.Add(pnlCardIzquierdo);
            splitAsistente.Panel1.Padding = new Padding(0, 0, 4, 0);
            splitAsistente.Panel2.Controls.Add(pnlCardCotizacion);
            splitAsistente.Panel2.Padding = new Padding(4, 0, 0, 0);
            splitAsistente.Size = new Size(1050, 645);
            splitAsistente.SplitterDistance = 626;
            splitAsistente.SplitterWidth = 6;
            splitAsistente.TabIndex = 0;
            // 
            // pnlCardIzquierdo
            // 
            pnlCardIzquierdo.BackColor = Color.White;
            pnlCardIzquierdo.BorderStyle = BorderStyle.FixedSingle;
            pnlCardIzquierdo.Controls.Add(dgvDisponibles);
            pnlCardIzquierdo.Controls.Add(pnlBuscador);
            pnlCardIzquierdo.Dock = DockStyle.Fill;
            pnlCardIzquierdo.Location = new Point(0, 0);
            pnlCardIzquierdo.Name = "pnlCardIzquierdo";
            pnlCardIzquierdo.Padding = new Padding(2);
            pnlCardIzquierdo.Size = new Size(622, 645);
            pnlCardIzquierdo.TabIndex = 0;
            // 
            // dgvDisponibles
            // 
            dgvDisponibles.AllowUserToAddRows = false;
            dgvDisponibles.AllowUserToDeleteRows = false;
            dgvDisponibles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDisponibles.BackgroundColor = Color.White;
            dgvDisponibles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDisponibles.Dock = DockStyle.Fill;
            dgvDisponibles.Location = new Point(2, 84);
            dgvDisponibles.MultiSelect = false;
            dgvDisponibles.Name = "dgvDisponibles";
            dgvDisponibles.ReadOnly = true;
            dgvDisponibles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDisponibles.Size = new Size(616, 557);
            dgvDisponibles.TabIndex = 1;
            dgvDisponibles.CellClick += dgvDisponibles_CellClick;
            // 
            // pnlBuscador
            // 
            pnlBuscador.AutoSize = true;
            pnlBuscador.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlBuscador.BackColor = Color.FromArgb(239, 236, 229);
            pnlBuscador.Controls.Add(lblEntrada);
            pnlBuscador.Controls.Add(dtpEntrada);
            pnlBuscador.Controls.Add(lblSalida);
            pnlBuscador.Controls.Add(dtpSalida);
            pnlBuscador.Controls.Add(lblNoches);
            pnlBuscador.Controls.Add(lblHuespedes);
            pnlBuscador.Controls.Add(numHuespedes);
            pnlBuscador.Controls.Add(lblTipo);
            pnlBuscador.Controls.Add(cboTipo);
            pnlBuscador.Controls.Add(btnBuscarDisp);
            pnlBuscador.Dock = DockStyle.Top;
            pnlBuscador.Location = new Point(2, 2);
            pnlBuscador.Name = "pnlBuscador";
            pnlBuscador.Padding = new Padding(10, 8, 10, 8);
            pnlBuscador.Size = new Size(616, 82);
            pnlBuscador.TabIndex = 0;
            // 
            // lblEntrada
            // 
            lblEntrada.AutoSize = true;
            lblEntrada.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEntrada.ForeColor = Color.FromArgb(35, 33, 30);
            lblEntrada.Location = new Point(13, 16);
            lblEntrada.Margin = new Padding(3, 8, 4, 4);
            lblEntrada.Name = "lblEntrada";
            lblEntrada.Size = new Size(54, 15);
            lblEntrada.TabIndex = 0;
            lblEntrada.Text = "Entrada:";
            // 
            // dtpEntrada
            // 
            dtpEntrada.Format = DateTimePickerFormat.Short;
            dtpEntrada.Location = new Point(74, 12);
            dtpEntrada.Margin = new Padding(3, 4, 10, 4);
            dtpEntrada.Name = "dtpEntrada";
            dtpEntrada.Size = new Size(112, 24);
            dtpEntrada.TabIndex = 1;
            dtpEntrada.ValueChanged += dtpFechas_ValueChanged;
            // 
            // lblSalida
            // 
            lblSalida.AutoSize = true;
            lblSalida.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSalida.ForeColor = Color.FromArgb(35, 33, 30);
            lblSalida.Location = new Point(199, 16);
            lblSalida.Margin = new Padding(3, 8, 4, 4);
            lblSalida.Name = "lblSalida";
            lblSalida.Size = new Size(44, 15);
            lblSalida.TabIndex = 2;
            lblSalida.Text = "Salida:";
            // 
            // dtpSalida
            // 
            dtpSalida.Format = DateTimePickerFormat.Short;
            dtpSalida.Location = new Point(250, 12);
            dtpSalida.Margin = new Padding(3, 4, 10, 4);
            dtpSalida.Name = "dtpSalida";
            dtpSalida.Size = new Size(112, 24);
            dtpSalida.TabIndex = 3;
            dtpSalida.ValueChanged += dtpFechas_ValueChanged;
            // 
            // lblNoches
            // 
            lblNoches.AutoSize = true;
            lblNoches.BackColor = Color.White;
            lblNoches.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNoches.ForeColor = Color.FromArgb(31, 53, 46);
            lblNoches.Location = new Point(375, 12);
            lblNoches.Margin = new Padding(3, 4, 10, 4);
            lblNoches.Name = "lblNoches";
            lblNoches.Padding = new Padding(8, 4, 8, 4);
            lblNoches.Size = new Size(73, 23);
            lblNoches.TabIndex = 4;
            lblNoches.Text = "2 noche(s)";
            // 
            // lblHuespedes
            // 
            lblHuespedes.AutoSize = true;
            lblHuespedes.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblHuespedes.ForeColor = Color.FromArgb(35, 33, 30);
            lblHuespedes.Location = new Point(13, 48);
            lblHuespedes.Margin = new Padding(3, 8, 4, 4);
            lblHuespedes.Name = "lblHuespedes";
            lblHuespedes.Size = new Size(74, 15);
            lblHuespedes.TabIndex = 5;
            lblHuespedes.Text = "Huéspedes:";
            // 
            // numHuespedes
            // 
            numHuespedes.Location = new Point(94, 44);
            numHuespedes.Margin = new Padding(3, 4, 10, 4);
            numHuespedes.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numHuespedes.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numHuespedes.Name = "numHuespedes";
            numHuespedes.Size = new Size(64, 24);
            numHuespedes.TabIndex = 6;
            numHuespedes.Value = new decimal(new int[] { 2, 0, 0, 0 });
            numHuespedes.ValueChanged += numHuespedes_ValueChanged;
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTipo.ForeColor = Color.FromArgb(35, 33, 30);
            lblTipo.Location = new Point(171, 48);
            lblTipo.Margin = new Padding(3, 8, 4, 4);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(34, 15);
            lblTipo.TabIndex = 7;
            lblTipo.Text = "Tipo:";
            // 
            // cboTipo
            // 
            cboTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipo.FormattingEnabled = true;
            cboTipo.Location = new Point(212, 44);
            cboTipo.Margin = new Padding(3, 4, 10, 4);
            cboTipo.Name = "cboTipo";
            cboTipo.Size = new Size(184, 24);
            cboTipo.TabIndex = 8;
            // 
            // btnBuscarDisp
            // 
            btnBuscarDisp.BackColor = Color.FromArgb(31, 53, 46);
            btnBuscarDisp.FlatAppearance.BorderSize = 0;
            btnBuscarDisp.FlatStyle = FlatStyle.Flat;
            btnBuscarDisp.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBuscarDisp.ForeColor = Color.White;
            btnBuscarDisp.Location = new Point(409, 42);
            btnBuscarDisp.Margin = new Padding(3, 2, 3, 2);
            btnBuscarDisp.Name = "btnBuscarDisp";
            btnBuscarDisp.Size = new Size(164, 30);
            btnBuscarDisp.TabIndex = 9;
            btnBuscarDisp.Text = "Buscar disponibles";
            btnBuscarDisp.UseVisualStyleBackColor = false;
            btnBuscarDisp.Click += btnBuscarDisp_Click;
            // 
            // pnlCardCotizacion
            // 
            pnlCardCotizacion.BackColor = Color.White;
            pnlCardCotizacion.BorderStyle = BorderStyle.FixedSingle;
            pnlCardCotizacion.Controls.Add(pnlCotizacion);
            pnlCardCotizacion.Dock = DockStyle.Fill;
            pnlCardCotizacion.Location = new Point(4, 0);
            pnlCardCotizacion.Name = "pnlCardCotizacion";
            pnlCardCotizacion.Padding = new Padding(2);
            pnlCardCotizacion.Size = new Size(414, 645);
            pnlCardCotizacion.TabIndex = 0;
            // 
            // pnlCotizacion
            // 
            pnlCotizacion.AutoScroll = true;
            pnlCotizacion.AutoScrollMargin = new Size(0, 16);
            pnlCotizacion.BackColor = Color.White;
            pnlCotizacion.BorderStyle = BorderStyle.None;
            pnlCotizacion.Controls.Add(btnCrearReserva);
            pnlCotizacion.Controls.Add(grpAnticipo);
            pnlCotizacion.Controls.Add(txtObservaciones);
            pnlCotizacion.Controls.Add(txtAcompanantes);
            pnlCotizacion.Controls.Add(lblCotizacion);
            pnlCotizacion.Controls.Add(btnRefrescarCli);
            pnlCotizacion.Controls.Add(cboClientes);
            pnlCotizacion.Controls.Add(lblCliente);
            pnlCotizacion.Controls.Add(dtpHoraLlegada);
            pnlCotizacion.Controls.Add(lblHoraLlegada);
            pnlCotizacion.Controls.Add(calRangoFechas);
            pnlCotizacion.Controls.Add(lblCalendario);
            pnlCotizacion.Controls.Add(lblPaso3);
            pnlCotizacion.Dock = DockStyle.Fill;
            pnlCotizacion.Location = new Point(2, 2);
            pnlCotizacion.Name = "pnlCotizacion";
            pnlCotizacion.Padding = new Padding(12);
            pnlCotizacion.Size = new Size(408, 639);
            pnlCotizacion.TabIndex = 0;
            // 
            // lblPaso3
            // 
            lblPaso3.AutoSize = true;
            lblPaso3.Font = new Font("Georgia", 11.5F, FontStyle.Bold);
            lblPaso3.ForeColor = Color.FromArgb(35, 33, 30);
            lblPaso3.Location = new Point(14, 14);
            lblPaso3.Name = "lblPaso3";
            lblPaso3.Size = new Size(304, 19);
            lblPaso3.TabIndex = 0;
            lblPaso3.Text = "2. Fechas, huésped y cotización en vivo";
            // 
            // lblCalendario
            // 
            lblCalendario.AutoSize = true;
            lblCalendario.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCalendario.ForeColor = Color.FromArgb(109, 103, 94);
            lblCalendario.Location = new Point(14, 42);
            lblCalendario.Name = "lblCalendario";
            lblCalendario.Size = new Size(192, 15);
            lblCalendario.TabIndex = 1;
            lblCalendario.Text = "Calendario de entrada y salida:";
            // 
            // calRangoFechas
            // 
            calRangoFechas.Location = new Point(14, 62);
            calRangoFechas.MaxSelectionCount = 62;
            calRangoFechas.Name = "calRangoFechas";
            calRangoFechas.ShowTodayCircle = true;
            calRangoFechas.TabIndex = 2;
            calRangoFechas.DateChanged += calRangoFechas_DateChanged;
            // 
            // lblHoraLlegada
            // 
            lblHoraLlegada.AutoSize = true;
            lblHoraLlegada.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblHoraLlegada.Location = new Point(14, 240);
            lblHoraLlegada.Name = "lblHoraLlegada";
            lblHoraLlegada.Size = new Size(106, 15);
            lblHoraLlegada.TabIndex = 3;
            lblHoraLlegada.Text = "Hora de llegada:";
            // 
            // dtpHoraLlegada
            // 
            dtpHoraLlegada.CustomFormat = "HH:mm";
            dtpHoraLlegada.Format = DateTimePickerFormat.Custom;
            dtpHoraLlegada.Location = new Point(126, 236);
            dtpHoraLlegada.Name = "dtpHoraLlegada";
            dtpHoraLlegada.ShowUpDown = true;
            dtpHoraLlegada.Size = new Size(104, 24);
            dtpHoraLlegada.TabIndex = 4;
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCliente.Location = new Point(14, 270);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(64, 15);
            lblCliente.TabIndex = 5;
            lblCliente.Text = "Huésped:";
            // 
            // cboClientes
            // 
            cboClientes.DropDownStyle = ComboBoxStyle.DropDownList;
            cboClientes.FormattingEnabled = true;
            cboClientes.Location = new Point(14, 290);
            cboClientes.Name = "cboClientes";
            cboClientes.Size = new Size(268, 24);
            cboClientes.TabIndex = 6;
            cboClientes.SelectedIndexChanged += cboClientes_SelectedIndexChanged;
            // 
            // btnRefrescarCli
            // 
            btnRefrescarCli.BackColor = Color.FromArgb(100, 116, 139);
            btnRefrescarCli.FlatAppearance.BorderSize = 0;
            btnRefrescarCli.FlatStyle = FlatStyle.Flat;
            btnRefrescarCli.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnRefrescarCli.ForeColor = Color.White;
            btnRefrescarCli.Location = new Point(290, 289);
            btnRefrescarCli.Name = "btnRefrescarCli";
            btnRefrescarCli.Size = new Size(88, 26);
            btnRefrescarCli.TabIndex = 7;
            btnRefrescarCli.Text = "Recargar";
            btnRefrescarCli.UseVisualStyleBackColor = false;
            btnRefrescarCli.Click += btnRefrescarCli_Click;
            // 
            // lblCotizacion
            // 
            lblCotizacion.BackColor = Color.FromArgb(247, 245, 240);
            lblCotizacion.BorderStyle = BorderStyle.FixedSingle;
            lblCotizacion.Font = new Font("Segoe UI", 9F);
            lblCotizacion.Location = new Point(14, 326);
            lblCotizacion.Name = "lblCotizacion";
            lblCotizacion.Padding = new Padding(10);
            lblCotizacion.Size = new Size(364, 194);
            lblCotizacion.TabIndex = 8;
            lblCotizacion.Text = "Seleccione fechas y una habitación disponible para calcular la cotización.";
            // 
            // txtAcompanantes
            // 
            txtAcompanantes.Location = new Point(14, 530);
            txtAcompanantes.Name = "txtAcompanantes";
            txtAcompanantes.PlaceholderText = "Acompañantes (opcional)";
            txtAcompanantes.Size = new Size(364, 24);
            txtAcompanantes.TabIndex = 9;
            // 
            // txtObservaciones
            // 
            txtObservaciones.Location = new Point(14, 562);
            txtObservaciones.Multiline = true;
            txtObservaciones.Name = "txtObservaciones";
            txtObservaciones.PlaceholderText = "Observaciones o solicitudes del huésped";
            txtObservaciones.Size = new Size(364, 54);
            txtObservaciones.TabIndex = 10;
            // 
            // grpAnticipo
            // 
            grpAnticipo.Controls.Add(txtReferencia);
            grpAnticipo.Controls.Add(cboMetodoPago);
            grpAnticipo.Controls.Add(numAnticipo);
            grpAnticipo.Controls.Add(lblRef);
            grpAnticipo.Controls.Add(lblMetodo);
            grpAnticipo.Controls.Add(lblMontoAnt);
            grpAnticipo.Controls.Add(chkConfirmarAnticipo);
            grpAnticipo.Location = new Point(14, 626);
            grpAnticipo.Name = "grpAnticipo";
            grpAnticipo.Size = new Size(364, 152);
            grpAnticipo.TabIndex = 11;
            grpAnticipo.TabStop = false;
            grpAnticipo.Text = "Pago de anticipo (30% mínimo para confirmar)";
            // 
            // txtReferencia
            // 
            txtReferencia.Location = new Point(132, 116);
            txtReferencia.Name = "txtReferencia";
            txtReferencia.PlaceholderText = "N.° aprobación / transferencia";
            txtReferencia.Size = new Size(220, 24);
            txtReferencia.TabIndex = 6;
            // 
            // cboMetodoPago
            // 
            cboMetodoPago.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMetodoPago.FormattingEnabled = true;
            cboMetodoPago.Items.AddRange(new object[] { "TarjetaCredito", "TarjetaDebito", "Efectivo", "TransferenciaBancaria" });
            cboMetodoPago.Location = new Point(132, 86);
            cboMetodoPago.Name = "cboMetodoPago";
            cboMetodoPago.Size = new Size(220, 24);
            cboMetodoPago.TabIndex = 5;
            // 
            // numAnticipo
            // 
            numAnticipo.DecimalPlaces = 2;
            numAnticipo.Location = new Point(132, 56);
            numAnticipo.Maximum = new decimal(new int[] { 50000000, 0, 0, 0 });
            numAnticipo.Name = "numAnticipo";
            numAnticipo.Size = new Size(220, 24);
            numAnticipo.TabIndex = 4;
            // 
            // lblRef
            // 
            lblRef.AutoSize = true;
            lblRef.Location = new Point(12, 119);
            lblRef.Name = "lblRef";
            lblRef.Size = new Size(71, 17);
            lblRef.TabIndex = 3;
            lblRef.Text = "Referencia:";
            // 
            // lblMetodo
            // 
            lblMetodo.AutoSize = true;
            lblMetodo.Location = new Point(12, 89);
            lblMetodo.Name = "lblMetodo";
            lblMetodo.Size = new Size(57, 17);
            lblMetodo.TabIndex = 2;
            lblMetodo.Text = "Método:";
            // 
            // lblMontoAnt
            // 
            lblMontoAnt.AutoSize = true;
            lblMontoAnt.Location = new Point(12, 58);
            lblMontoAnt.Name = "lblMontoAnt";
            lblMontoAnt.Size = new Size(102, 17);
            lblMontoAnt.TabIndex = 1;
            lblMontoAnt.Text = "Monto anticipo:";
            // 
            // chkConfirmarAnticipo
            // 
            chkConfirmarAnticipo.AutoSize = true;
            chkConfirmarAnticipo.Checked = true;
            chkConfirmarAnticipo.CheckState = CheckState.Checked;
            chkConfirmarAnticipo.Location = new Point(12, 24);
            chkConfirmarAnticipo.Name = "chkConfirmarAnticipo";
            chkConfirmarAnticipo.Size = new Size(292, 21);
            chkConfirmarAnticipo.TabIndex = 0;
            chkConfirmarAnticipo.Text = "Registrar anticipo y confirmar inmediatamente";
            chkConfirmarAnticipo.UseVisualStyleBackColor = true;
            chkConfirmarAnticipo.CheckedChanged += chkConfirmarAnticipo_CheckedChanged;
            // 
            // btnCrearReserva
            // 
            btnCrearReserva.BackColor = Color.FromArgb(31, 53, 46);
            btnCrearReserva.FlatAppearance.BorderSize = 0;
            btnCrearReserva.FlatStyle = FlatStyle.Flat;
            btnCrearReserva.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCrearReserva.ForeColor = Color.White;
            btnCrearReserva.Location = new Point(14, 788);
            btnCrearReserva.Name = "btnCrearReserva";
            btnCrearReserva.Size = new Size(364, 42);
            btnCrearReserva.TabIndex = 12;
            btnCrearReserva.Text = "Crear reservación";
            btnCrearReserva.UseVisualStyleBackColor = false;
            btnCrearReserva.Click += btnCrearReserva_Click;
            // 
            // tabMatriz
            // 
            tabMatriz.BackColor = Color.FromArgb(245, 242, 236);
            tabMatriz.Controls.Add(pnlCardMatriz);
            tabMatriz.Location = new Point(4, 25);
            tabMatriz.Name = "tabMatriz";
            tabMatriz.Padding = new Padding(8);
            tabMatriz.Size = new Size(1066, 661);
            tabMatriz.TabIndex = 1;
            tabMatriz.Text = "Matriz visual de ocupación";
            // 
            // pnlCardMatriz
            // 
            pnlCardMatriz.BackColor = Color.White;
            pnlCardMatriz.BorderStyle = BorderStyle.FixedSingle;
            pnlCardMatriz.Controls.Add(dgvMatriz);
            pnlCardMatriz.Controls.Add(pnlMatrizTop);
            pnlCardMatriz.Dock = DockStyle.Fill;
            pnlCardMatriz.Location = new Point(8, 8);
            pnlCardMatriz.Name = "pnlCardMatriz";
            pnlCardMatriz.Padding = new Padding(2);
            pnlCardMatriz.Size = new Size(1050, 645);
            pnlCardMatriz.TabIndex = 0;
            // 
            // dgvMatriz
            // 
            dgvMatriz.AllowUserToAddRows = false;
            dgvMatriz.AllowUserToDeleteRows = false;
            dgvMatriz.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvMatriz.BackgroundColor = Color.White;
            dgvMatriz.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMatriz.Dock = DockStyle.Fill;
            dgvMatriz.Location = new Point(2, 50);
            dgvMatriz.MultiSelect = false;
            dgvMatriz.Name = "dgvMatriz";
            dgvMatriz.ReadOnly = true;
            dgvMatriz.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMatriz.Size = new Size(1044, 591);
            dgvMatriz.TabIndex = 1;
            // 
            // pnlMatrizTop
            // 
            pnlMatrizTop.AutoSize = true;
            pnlMatrizTop.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlMatrizTop.BackColor = Color.FromArgb(239, 236, 229);
            pnlMatrizTop.Controls.Add(lblDesde);
            pnlMatrizTop.Controls.Add(dtpMatrizDesde);
            pnlMatrizTop.Controls.Add(lblHasta);
            pnlMatrizTop.Controls.Add(dtpMatrizHasta);
            pnlMatrizTop.Controls.Add(btnCargarMatriz);
            pnlMatrizTop.Dock = DockStyle.Top;
            pnlMatrizTop.Location = new Point(2, 2);
            pnlMatrizTop.Name = "pnlMatrizTop";
            pnlMatrizTop.Padding = new Padding(10, 8, 10, 8);
            pnlMatrizTop.Size = new Size(1044, 48);
            pnlMatrizTop.TabIndex = 0;
            // 
            // lblDesde
            // 
            lblDesde.AutoSize = true;
            lblDesde.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDesde.Location = new Point(13, 16);
            lblDesde.Margin = new Padding(3, 8, 4, 4);
            lblDesde.Name = "lblDesde";
            lblDesde.Size = new Size(46, 17);
            lblDesde.TabIndex = 0;
            lblDesde.Text = "Desde:";
            // 
            // dtpMatrizDesde
            // 
            dtpMatrizDesde.Format = DateTimePickerFormat.Short;
            dtpMatrizDesde.Location = new Point(66, 12);
            dtpMatrizDesde.Margin = new Padding(3, 4, 10, 4);
            dtpMatrizDesde.Name = "dtpMatrizDesde";
            dtpMatrizDesde.Size = new Size(116, 24);
            dtpMatrizDesde.TabIndex = 1;
            // 
            // lblHasta
            // 
            lblHasta.AutoSize = true;
            lblHasta.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblHasta.Location = new Point(195, 16);
            lblHasta.Margin = new Padding(3, 8, 4, 4);
            lblHasta.Name = "lblHasta";
            lblHasta.Size = new Size(44, 17);
            lblHasta.TabIndex = 2;
            lblHasta.Text = "Hasta:";
            // 
            // dtpMatrizHasta
            // 
            dtpMatrizHasta.Format = DateTimePickerFormat.Short;
            dtpMatrizHasta.Location = new Point(246, 12);
            dtpMatrizHasta.Margin = new Padding(3, 4, 12, 4);
            dtpMatrizHasta.Name = "dtpMatrizHasta";
            dtpMatrizHasta.Size = new Size(116, 24);
            dtpMatrizHasta.TabIndex = 3;
            // 
            // btnCargarMatriz
            // 
            btnCargarMatriz.BackColor = Color.FromArgb(31, 53, 46);
            btnCargarMatriz.FlatAppearance.BorderSize = 0;
            btnCargarMatriz.FlatStyle = FlatStyle.Flat;
            btnCargarMatriz.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCargarMatriz.ForeColor = Color.White;
            btnCargarMatriz.Location = new Point(377, 10);
            btnCargarMatriz.Margin = new Padding(3, 2, 3, 2);
            btnCargarMatriz.Name = "btnCargarMatriz";
            btnCargarMatriz.Size = new Size(154, 30);
            btnCargarMatriz.TabIndex = 4;
            btnCargarMatriz.Text = "Consultar matriz";
            btnCargarMatriz.UseVisualStyleBackColor = false;
            btnCargarMatriz.Click += btnCargarMatriz_Click;
            // 
            // FrmNuevaReservacion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 242, 236);
            ClientSize = new Size(1074, 690);
            Controls.Add(tabReservaciones);
            Name = "FrmNuevaReservacion";
            Text = "Nueva Reservación y Matriz de Ocupación";
            FormClosed += FrmNuevaReservacion_FormClosed;
            Load += FrmNuevaReservacion_Load;
            tabReservaciones.ResumeLayout(false);
            tabAsistente.ResumeLayout(false);
            splitAsistente.Panel1.ResumeLayout(false);
            splitAsistente.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitAsistente).EndInit();
            splitAsistente.ResumeLayout(false);
            pnlCardIzquierdo.ResumeLayout(false);
            pnlCardIzquierdo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDisponibles).EndInit();
            pnlBuscador.ResumeLayout(false);
            pnlBuscador.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numHuespedes).EndInit();
            pnlCardCotizacion.ResumeLayout(false);
            pnlCotizacion.ResumeLayout(false);
            pnlCotizacion.PerformLayout();
            grpAnticipo.ResumeLayout(false);
            grpAnticipo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numAnticipo).EndInit();
            tabMatriz.ResumeLayout(false);
            pnlCardMatriz.ResumeLayout(false);
            pnlCardMatriz.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMatriz).EndInit();
            pnlMatrizTop.ResumeLayout(false);
            pnlMatrizTop.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabReservaciones;
        private TabPage tabAsistente;
        private SplitContainer splitAsistente;
        private Panel pnlCardIzquierdo;
        private DataGridView dgvDisponibles;
        private FlowLayoutPanel pnlBuscador;
        private Label lblEntrada;
        private DateTimePicker dtpEntrada;
        private Label lblSalida;
        private DateTimePicker dtpSalida;
        private Label lblNoches;
        private Label lblHuespedes;
        private NumericUpDown numHuespedes;
        private Label lblTipo;
        private ComboBox cboTipo;
        private Button btnBuscarDisp;
        private Panel pnlCardCotizacion;
        private Panel pnlCotizacion;
        private Label lblPaso3;
        private Label lblCalendario;
        private MonthCalendar calRangoFechas;
        private Label lblHoraLlegada;
        private DateTimePicker dtpHoraLlegada;
        private Label lblCliente;
        private ComboBox cboClientes;
        private Button btnRefrescarCli;
        private Label lblCotizacion;
        private TextBox txtAcompanantes;
        private TextBox txtObservaciones;
        private GroupBox grpAnticipo;
        private CheckBox chkConfirmarAnticipo;
        private Label lblMontoAnt;
        private NumericUpDown numAnticipo;
        private Label lblMetodo;
        private ComboBox cboMetodoPago;
        private Label lblRef;
        private TextBox txtReferencia;
        private Button btnCrearReserva;
        private TabPage tabMatriz;
        private Panel pnlCardMatriz;
        private DataGridView dgvMatriz;
        private FlowLayoutPanel pnlMatrizTop;
        private Label lblDesde;
        private DateTimePicker dtpMatrizDesde;
        private Label lblHasta;
        private DateTimePicker dtpMatrizHasta;
        private Button btnCargarMatriz;
    }
}
