namespace Hotel.WindowsForms.Views
{
    partial class FrmHabitaciones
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
            pnlEncabezado = new Panel();
            btnActualizar = new Button();
            lblTitulo = new Label();
            flpLeyenda = new FlowLayoutPanel();
            lblLegDisponible = new Label();
            lblLegOcupada = new Label();
            lblLegLimpieza = new Label();
            lblLegReservada = new Label();
            lblLegMantenimiento = new Label();
            lblLegBloqueada = new Label();
            flpFiltros = new FlowLayoutPanel();
            lblFiltroTipo = new Label();
            cboFiltroTipo = new ComboBox();
            lblFiltroEstado = new Label();
            cboFiltroEstado = new ComboBox();
            lblFiltroCapacidad = new Label();
            numFiltroCapacidad = new NumericUpDown();
            lblTarifaMin = new Label();
            numTarifaMin = new NumericUpDown();
            lblTarifaMax = new Label();
            numTarifaMax = new NumericUpDown();
            chkSoloActivas = new CheckBox();
            lblOrdenarPor = new Label();
            cboOrdenarPor = new ComboBox();
            chkFiltrarFechas = new CheckBox();
            dtpDispInicio = new DateTimePicker();
            lblDispA = new Label();
            dtpDispFin = new DateTimePicker();
            btnAplicarFiltros = new Button();
            btnLimpiarFiltros = new Button();
            splitPrincipal = new SplitContainer();
            tabHabitaciones = new TabControl();
            tabMapa = new TabPage();
            flpMapa = new FlowLayoutPanel();
            tabListado = new TabPage();
            dgvHabitaciones = new DataGridView();
            pnlCardFormulario = new Panel();
            pnlFormulario = new Panel();
            btnDesactivar = new Button();
            btnEstadoRapido = new Button();
            btnGuardar = new Button();
            btnNuevo = new Button();
            txtAmenidades = new TextBox();
            chkActiva = new CheckBox();
            chkFrigobar = new CheckBox();
            chkWifi6 = new CheckBox();
            chkVistaMar = new CheckBox();
            chkJacuzzi = new CheckBox();
            cboEstado = new ComboBox();
            cboTipo = new ComboBox();
            numPiso = new NumericUpDown();
            txtNumero = new TextBox();
            lblAmenidades = new Label();
            lblEstado = new Label();
            lblTipo = new Label();
            lblPiso = new Label();
            lblNumero = new Label();
            lblSeleccion = new Label();
            pnlEncabezado.SuspendLayout();
            flpLeyenda.SuspendLayout();
            flpFiltros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numFiltroCapacidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numTarifaMin).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numTarifaMax).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitPrincipal).BeginInit();
            splitPrincipal.Panel1.SuspendLayout();
            splitPrincipal.Panel2.SuspendLayout();
            splitPrincipal.SuspendLayout();
            tabHabitaciones.SuspendLayout();
            tabMapa.SuspendLayout();
            tabListado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHabitaciones).BeginInit();
            pnlCardFormulario.SuspendLayout();
            pnlFormulario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numPiso).BeginInit();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.Transparent;
            pnlEncabezado.Controls.Add(btnActualizar);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Location = new Point(14, 10);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(1046, 40);
            pnlEncabezado.TabIndex = 0;
            // 
            // btnActualizar
            // 
            btnActualizar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnActualizar.BackColor = Color.FromArgb(15, 30, 54);
            btnActualizar.FlatAppearance.BorderSize = 0;
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnActualizar.ForeColor = Color.White;
            btnActualizar.Location = new Point(934, 4);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(112, 30);
            btnActualizar.TabIndex = 1;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Georgia", 15.5F);
            lblTitulo.ForeColor = Color.FromArgb(15, 30, 54);
            lblTitulo.Location = new Point(0, 6);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(146, 26);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Habitaciones";
            // 
            // flpLeyenda
            // 
            flpLeyenda.AutoSize = true;
            flpLeyenda.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpLeyenda.Controls.Add(lblLegDisponible);
            flpLeyenda.Controls.Add(lblLegOcupada);
            flpLeyenda.Controls.Add(lblLegLimpieza);
            flpLeyenda.Controls.Add(lblLegReservada);
            flpLeyenda.Controls.Add(lblLegMantenimiento);
            flpLeyenda.Controls.Add(lblLegBloqueada);
            flpLeyenda.Dock = DockStyle.Top;
            flpLeyenda.Location = new Point(14, 50);
            flpLeyenda.Name = "flpLeyenda";
            flpLeyenda.Padding = new Padding(8, 6, 8, 6);
            flpLeyenda.Size = new Size(1046, 39);
            flpLeyenda.TabIndex = 1;
            // 
            // lblLegDisponible
            // 
            lblLegDisponible.AutoSize = true;
            lblLegDisponible.BackColor = Color.FromArgb(21, 128, 61);
            lblLegDisponible.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            lblLegDisponible.ForeColor = Color.White;
            lblLegDisponible.Location = new Point(11, 9);
            lblLegDisponible.Margin = new Padding(3, 3, 6, 3);
            lblLegDisponible.Name = "lblLegDisponible";
            lblLegDisponible.Padding = new Padding(10, 4, 10, 4);
            lblLegDisponible.Size = new Size(85, 21);
            lblLegDisponible.TabIndex = 0;
            lblLegDisponible.Text = "Disponible";
            // 
            // lblLegOcupada
            // 
            lblLegOcupada.AutoSize = true;
            lblLegOcupada.BackColor = Color.FromArgb(185, 28, 28);
            lblLegOcupada.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            lblLegOcupada.ForeColor = Color.White;
            lblLegOcupada.Location = new Point(105, 9);
            lblLegOcupada.Margin = new Padding(3, 3, 6, 3);
            lblLegOcupada.Name = "lblLegOcupada";
            lblLegOcupada.Padding = new Padding(10, 4, 10, 4);
            lblLegOcupada.Size = new Size(74, 21);
            lblLegOcupada.TabIndex = 1;
            lblLegOcupada.Text = "Ocupada";
            // 
            // lblLegLimpieza
            // 
            lblLegLimpieza.AutoSize = true;
            lblLegLimpieza.BackColor = Color.FromArgb(217, 119, 6);
            lblLegLimpieza.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            lblLegLimpieza.ForeColor = Color.White;
            lblLegLimpieza.Location = new Point(188, 9);
            lblLegLimpieza.Margin = new Padding(3, 3, 6, 3);
            lblLegLimpieza.Name = "lblLegLimpieza";
            lblLegLimpieza.Padding = new Padding(10, 4, 10, 4);
            lblLegLimpieza.Size = new Size(87, 21);
            lblLegLimpieza.TabIndex = 2;
            lblLegLimpieza.Text = "En limpieza";
            // 
            // lblLegReservada
            // 
            lblLegReservada.AutoSize = true;
            lblLegReservada.BackColor = Color.FromArgb(29, 78, 216);
            lblLegReservada.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            lblLegReservada.ForeColor = Color.White;
            lblLegReservada.Location = new Point(284, 9);
            lblLegReservada.Margin = new Padding(3, 3, 6, 3);
            lblLegReservada.Name = "lblLegReservada";
            lblLegReservada.Padding = new Padding(10, 4, 10, 4);
            lblLegReservada.Size = new Size(82, 21);
            lblLegReservada.TabIndex = 3;
            lblLegReservada.Text = "Reservada";
            // 
            // lblLegMantenimiento
            // 
            lblLegMantenimiento.AutoSize = true;
            lblLegMantenimiento.BackColor = Color.FromArgb(75, 85, 99);
            lblLegMantenimiento.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            lblLegMantenimiento.ForeColor = Color.White;
            lblLegMantenimiento.Location = new Point(375, 9);
            lblLegMantenimiento.Margin = new Padding(3, 3, 6, 3);
            lblLegMantenimiento.Name = "lblLegMantenimiento";
            lblLegMantenimiento.Padding = new Padding(10, 4, 10, 4);
            lblLegMantenimiento.Size = new Size(109, 21);
            lblLegMantenimiento.TabIndex = 4;
            lblLegMantenimiento.Text = "Mantenimiento";
            // 
            // lblLegBloqueada
            // 
            lblLegBloqueada.AutoSize = true;
            lblLegBloqueada.BackColor = Color.FromArgb(104, 52, 92);
            lblLegBloqueada.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            lblLegBloqueada.ForeColor = Color.White;
            lblLegBloqueada.Location = new Point(493, 9);
            lblLegBloqueada.Margin = new Padding(3, 3, 6, 3);
            lblLegBloqueada.Name = "lblLegBloqueada";
            lblLegBloqueada.Padding = new Padding(10, 4, 10, 4);
            lblLegBloqueada.Size = new Size(84, 21);
            lblLegBloqueada.TabIndex = 5;
            lblLegBloqueada.Text = "Bloqueada";
            // 
            // flpFiltros
            // 
            flpFiltros.AutoSize = true;
            flpFiltros.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpFiltros.Controls.Add(lblFiltroTipo);
            flpFiltros.Controls.Add(cboFiltroTipo);
            flpFiltros.Controls.Add(lblFiltroEstado);
            flpFiltros.Controls.Add(cboFiltroEstado);
            flpFiltros.Controls.Add(lblFiltroCapacidad);
            flpFiltros.Controls.Add(numFiltroCapacidad);
            flpFiltros.Controls.Add(lblTarifaMin);
            flpFiltros.Controls.Add(numTarifaMin);
            flpFiltros.Controls.Add(lblTarifaMax);
            flpFiltros.Controls.Add(numTarifaMax);
            flpFiltros.Controls.Add(chkSoloActivas);
            flpFiltros.Controls.Add(lblOrdenarPor);
            flpFiltros.Controls.Add(cboOrdenarPor);
            flpFiltros.Controls.Add(chkFiltrarFechas);
            flpFiltros.Controls.Add(dtpDispInicio);
            flpFiltros.Controls.Add(lblDispA);
            flpFiltros.Controls.Add(dtpDispFin);
            flpFiltros.Controls.Add(btnAplicarFiltros);
            flpFiltros.Controls.Add(btnLimpiarFiltros);
            flpFiltros.Dock = DockStyle.Top;
            flpFiltros.Location = new Point(14, 89);
            flpFiltros.Name = "flpFiltros";
            flpFiltros.Padding = new Padding(10, 8, 10, 8);
            flpFiltros.Size = new Size(1046, 78);
            flpFiltros.TabIndex = 2;
            // 
            // lblFiltroTipo
            // 
            lblFiltroTipo.AutoSize = true;
            lblFiltroTipo.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblFiltroTipo.Location = new Point(13, 15);
            lblFiltroTipo.Margin = new Padding(3, 7, 3, 4);
            lblFiltroTipo.Name = "lblFiltroTipo";
            lblFiltroTipo.Size = new Size(34, 15);
            lblFiltroTipo.TabIndex = 0;
            lblFiltroTipo.Text = "Tipo:";
            // 
            // cboFiltroTipo
            // 
            cboFiltroTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFiltroTipo.FormattingEnabled = true;
            cboFiltroTipo.Location = new Point(53, 11);
            cboFiltroTipo.Margin = new Padding(3, 3, 10, 4);
            cboFiltroTipo.Name = "cboFiltroTipo";
            cboFiltroTipo.Size = new Size(146, 23);
            cboFiltroTipo.TabIndex = 1;
            // 
            // lblFiltroEstado
            // 
            lblFiltroEstado.AutoSize = true;
            lblFiltroEstado.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblFiltroEstado.Location = new Point(212, 15);
            lblFiltroEstado.Margin = new Padding(3, 7, 3, 4);
            lblFiltroEstado.Name = "lblFiltroEstado";
            lblFiltroEstado.Size = new Size(46, 15);
            lblFiltroEstado.TabIndex = 2;
            lblFiltroEstado.Text = "Estado:";
            // 
            // cboFiltroEstado
            // 
            cboFiltroEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFiltroEstado.FormattingEnabled = true;
            cboFiltroEstado.Items.AddRange(new object[] { "Todos", "Disponible", "Ocupada", "Reservada", "EnLimpieza", "EnMantenimiento", "Bloqueada" });
            cboFiltroEstado.Location = new Point(264, 11);
            cboFiltroEstado.Margin = new Padding(3, 3, 10, 4);
            cboFiltroEstado.Name = "cboFiltroEstado";
            cboFiltroEstado.Size = new Size(130, 23);
            cboFiltroEstado.TabIndex = 3;
            // 
            // lblFiltroCapacidad
            // 
            lblFiltroCapacidad.AutoSize = true;
            lblFiltroCapacidad.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblFiltroCapacidad.Location = new Point(407, 15);
            lblFiltroCapacidad.Margin = new Padding(3, 7, 3, 4);
            lblFiltroCapacidad.Name = "lblFiltroCapacidad";
            lblFiltroCapacidad.Size = new Size(60, 15);
            lblFiltroCapacidad.TabIndex = 4;
            lblFiltroCapacidad.Text = "Cap. mín.:";
            // 
            // numFiltroCapacidad
            // 
            numFiltroCapacidad.Location = new Point(473, 11);
            numFiltroCapacidad.Margin = new Padding(3, 3, 10, 4);
            numFiltroCapacidad.Maximum = new decimal(new int[] { 40, 0, 0, 0 });
            numFiltroCapacidad.Name = "numFiltroCapacidad";
            numFiltroCapacidad.Size = new Size(56, 23);
            numFiltroCapacidad.TabIndex = 5;
            // 
            // lblTarifaMin
            // 
            lblTarifaMin.AutoSize = true;
            lblTarifaMin.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblTarifaMin.Location = new Point(542, 15);
            lblTarifaMin.Margin = new Padding(3, 7, 3, 4);
            lblTarifaMin.Name = "lblTarifaMin";
            lblTarifaMin.Size = new Size(68, 15);
            lblTarifaMin.TabIndex = 6;
            lblTarifaMin.Text = "Tarifa mín.:";
            // 
            // numTarifaMin
            // 
            numTarifaMin.DecimalPlaces = 2;
            numTarifaMin.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            numTarifaMin.Location = new Point(616, 11);
            numTarifaMin.Margin = new Padding(3, 3, 10, 4);
            numTarifaMin.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            numTarifaMin.Name = "numTarifaMin";
            numTarifaMin.Size = new Size(92, 23);
            numTarifaMin.TabIndex = 7;
            // 
            // lblTarifaMax
            // 
            lblTarifaMax.AutoSize = true;
            lblTarifaMax.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblTarifaMax.Location = new Point(711, 15);
            lblTarifaMax.Margin = new Padding(3, 7, 3, 4);
            lblTarifaMax.Name = "lblTarifaMax";
            lblTarifaMax.Size = new Size(71, 15);
            lblTarifaMax.TabIndex = 8;
            lblTarifaMax.Text = "Tarifa máx.:";
            // 
            // numTarifaMax
            // 
            numTarifaMax.DecimalPlaces = 2;
            numTarifaMax.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            numTarifaMax.Location = new Point(788, 11);
            numTarifaMax.Margin = new Padding(3, 3, 10, 4);
            numTarifaMax.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            numTarifaMax.Name = "numTarifaMax";
            numTarifaMax.Size = new Size(92, 23);
            numTarifaMax.TabIndex = 9;
            // 
            // chkSoloActivas
            // 
            chkSoloActivas.AutoSize = true;
            chkSoloActivas.Location = new Point(883, 13);
            chkSoloActivas.Margin = new Padding(3, 5, 10, 4);
            chkSoloActivas.Name = "chkSoloActivas";
            chkSoloActivas.Size = new Size(88, 19);
            chkSoloActivas.TabIndex = 10;
            chkSoloActivas.Text = "Solo activas";
            chkSoloActivas.UseVisualStyleBackColor = true;
            // 
            // lblOrdenarPor
            // 
            lblOrdenarPor.AutoSize = true;
            lblOrdenarPor.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblOrdenarPor.Location = new Point(13, 45);
            lblOrdenarPor.Margin = new Padding(3, 7, 3, 4);
            lblOrdenarPor.Name = "lblOrdenarPor";
            lblOrdenarPor.Size = new Size(55, 15);
            lblOrdenarPor.TabIndex = 11;
            lblOrdenarPor.Text = "Ordenar:";
            // 
            // cboOrdenarPor
            // 
            cboOrdenarPor.DropDownStyle = ComboBoxStyle.DropDownList;
            cboOrdenarPor.FormattingEnabled = true;
            cboOrdenarPor.Location = new Point(74, 41);
            cboOrdenarPor.Margin = new Padding(3, 3, 10, 4);
            cboOrdenarPor.Name = "cboOrdenarPor";
            cboOrdenarPor.Size = new Size(134, 23);
            cboOrdenarPor.TabIndex = 12;
            // 
            // chkFiltrarFechas
            // 
            chkFiltrarFechas.AutoSize = true;
            chkFiltrarFechas.Location = new Point(205, 43);
            chkFiltrarFechas.Margin = new Padding(3, 5, 6, 4);
            chkFiltrarFechas.Name = "chkFiltrarFechas";
            chkFiltrarFechas.Size = new Size(134, 19);
            chkFiltrarFechas.TabIndex = 13;
            chkFiltrarFechas.Text = "Disponibles en fechas";
            chkFiltrarFechas.UseVisualStyleBackColor = true;
            chkFiltrarFechas.CheckedChanged += chkFiltrarFechas_CheckedChanged;
            // 
            // dtpDispInicio
            // 
            dtpDispInicio.Enabled = false;
            dtpDispInicio.Format = DateTimePickerFormat.Short;
            dtpDispInicio.Location = new Point(348, 41);
            dtpDispInicio.Margin = new Padding(3, 3, 4, 4);
            dtpDispInicio.Name = "dtpDispInicio";
            dtpDispInicio.Size = new Size(104, 23);
            dtpDispInicio.TabIndex = 14;
            // 
            // lblDispA
            // 
            lblDispA.AutoSize = true;
            lblDispA.Font = new Font("Segoe UI", 8.5F);
            lblDispA.Location = new Point(458, 45);
            lblDispA.Margin = new Padding(2, 7, 2, 4);
            lblDispA.Name = "lblDispA";
            lblDispA.Size = new Size(14, 15);
            lblDispA.TabIndex = 15;
            lblDispA.Text = "a";
            // 
            // dtpDispFin
            // 
            dtpDispFin.Enabled = false;
            dtpDispFin.Format = DateTimePickerFormat.Short;
            dtpDispFin.Location = new Point(478, 41);
            dtpDispFin.Margin = new Padding(3, 3, 10, 4);
            dtpDispFin.Name = "dtpDispFin";
            dtpDispFin.Size = new Size(104, 23);
            dtpDispFin.TabIndex = 16;
            // 
            // btnAplicarFiltros
            // 
            btnAplicarFiltros.BackColor = Color.FromArgb(15, 30, 54);
            btnAplicarFiltros.FlatAppearance.BorderSize = 0;
            btnAplicarFiltros.FlatStyle = FlatStyle.Flat;
            btnAplicarFiltros.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnAplicarFiltros.ForeColor = Color.White;
            btnAplicarFiltros.Location = new Point(595, 39);
            btnAplicarFiltros.Margin = new Padding(3, 1, 6, 3);
            btnAplicarFiltros.Name = "btnAplicarFiltros";
            btnAplicarFiltros.Size = new Size(88, 28);
            btnAplicarFiltros.TabIndex = 17;
            btnAplicarFiltros.Text = "Aplicar";
            btnAplicarFiltros.UseVisualStyleBackColor = false;
            btnAplicarFiltros.Click += btnAplicarFiltros_Click;
            // 
            // btnLimpiarFiltros
            // 
            btnLimpiarFiltros.BackColor = Color.FromArgb(100, 116, 139);
            btnLimpiarFiltros.FlatAppearance.BorderSize = 0;
            btnLimpiarFiltros.FlatStyle = FlatStyle.Flat;
            btnLimpiarFiltros.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnLimpiarFiltros.ForeColor = Color.White;
            btnLimpiarFiltros.Location = new Point(692, 39);
            btnLimpiarFiltros.Margin = new Padding(3, 1, 3, 3);
            btnLimpiarFiltros.Name = "btnLimpiarFiltros";
            btnLimpiarFiltros.Size = new Size(116, 28);
            btnLimpiarFiltros.TabIndex = 18;
            btnLimpiarFiltros.Text = "Limpiar filtros";
            btnLimpiarFiltros.UseVisualStyleBackColor = false;
            btnLimpiarFiltros.Click += btnLimpiarFiltros_Click;
            // 
            // splitPrincipal
            // 
            splitPrincipal.BackColor = Color.FromArgb(245, 242, 236);
            splitPrincipal.Dock = DockStyle.Fill;
            splitPrincipal.Location = new Point(14, 167);
            splitPrincipal.Name = "splitPrincipal";
            // 
            // splitPrincipal.Panel1
            // 
            splitPrincipal.Panel1.Controls.Add(tabHabitaciones);
            splitPrincipal.Panel1.Padding = new Padding(0, 8, 4, 0);
            // 
            // splitPrincipal.Panel2
            // 
            splitPrincipal.Panel2.Controls.Add(pnlCardFormulario);
            splitPrincipal.Panel2.Padding = new Padding(4, 8, 0, 0);
            splitPrincipal.Size = new Size(1046, 509);
            splitPrincipal.SplitterDistance = 652;
            splitPrincipal.SplitterWidth = 8;
            splitPrincipal.TabIndex = 3;
            // 
            // tabHabitaciones
            // 
            tabHabitaciones.Controls.Add(tabMapa);
            tabHabitaciones.Controls.Add(tabListado);
            tabHabitaciones.Dock = DockStyle.Fill;
            tabHabitaciones.Location = new Point(0, 8);
            tabHabitaciones.Name = "tabHabitaciones";
            tabHabitaciones.SelectedIndex = 0;
            tabHabitaciones.Size = new Size(648, 501);
            tabHabitaciones.TabIndex = 0;
            // 
            // tabMapa
            // 
            tabMapa.BackColor = Color.FromArgb(247, 245, 240);
            tabMapa.Controls.Add(flpMapa);
            tabMapa.Location = new Point(4, 24);
            tabMapa.Name = "tabMapa";
            tabMapa.Padding = new Padding(4);
            tabMapa.Size = new Size(640, 473);
            tabMapa.TabIndex = 0;
            tabMapa.Text = "Mapa visual";
            // 
            // flpMapa
            // 
            flpMapa.AutoScroll = true;
            flpMapa.Dock = DockStyle.Fill;
            flpMapa.Location = new Point(4, 4);
            flpMapa.Name = "flpMapa";
            flpMapa.Padding = new Padding(8);
            flpMapa.Size = new Size(632, 465);
            flpMapa.TabIndex = 0;
            // 
            // tabListado
            // 
            tabListado.Controls.Add(dgvHabitaciones);
            tabListado.Location = new Point(4, 24);
            tabListado.Name = "tabListado";
            tabListado.Padding = new Padding(4);
            tabListado.Size = new Size(640, 473);
            tabListado.TabIndex = 1;
            tabListado.Text = "Listado detallado";
            tabListado.UseVisualStyleBackColor = true;
            // 
            // dgvHabitaciones
            // 
            dgvHabitaciones.AllowUserToAddRows = false;
            dgvHabitaciones.AllowUserToDeleteRows = false;
            dgvHabitaciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHabitaciones.BackgroundColor = Color.White;
            dgvHabitaciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHabitaciones.Dock = DockStyle.Fill;
            dgvHabitaciones.Location = new Point(4, 4);
            dgvHabitaciones.MultiSelect = false;
            dgvHabitaciones.Name = "dgvHabitaciones";
            dgvHabitaciones.ReadOnly = true;
            dgvHabitaciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHabitaciones.Size = new Size(632, 465);
            dgvHabitaciones.TabIndex = 0;
            dgvHabitaciones.CellClick += dgvHabitaciones_CellClick;
            // 
            // pnlCardFormulario
            // 
            pnlCardFormulario.BackColor = Color.White;
            pnlCardFormulario.BorderStyle = BorderStyle.FixedSingle;
            pnlCardFormulario.Controls.Add(pnlFormulario);
            pnlCardFormulario.Dock = DockStyle.Fill;
            pnlCardFormulario.Location = new Point(4, 8);
            pnlCardFormulario.Name = "pnlCardFormulario";
            pnlCardFormulario.Padding = new Padding(2);
            pnlCardFormulario.Size = new Size(382, 501);
            pnlCardFormulario.TabIndex = 0;
            // 
            // pnlFormulario
            // 
            pnlFormulario.AutoScroll = true;
            pnlFormulario.AutoScrollMinSize = new Size(336, 488);
            pnlFormulario.BackColor = Color.White;
            pnlFormulario.BorderStyle = BorderStyle.None;
            pnlFormulario.Controls.Add(btnDesactivar);
            pnlFormulario.Controls.Add(btnEstadoRapido);
            pnlFormulario.Controls.Add(btnGuardar);
            pnlFormulario.Controls.Add(btnNuevo);
            pnlFormulario.Controls.Add(txtAmenidades);
            pnlFormulario.Controls.Add(chkActiva);
            pnlFormulario.Controls.Add(chkFrigobar);
            pnlFormulario.Controls.Add(chkWifi6);
            pnlFormulario.Controls.Add(chkVistaMar);
            pnlFormulario.Controls.Add(chkJacuzzi);
            pnlFormulario.Controls.Add(cboEstado);
            pnlFormulario.Controls.Add(cboTipo);
            pnlFormulario.Controls.Add(numPiso);
            pnlFormulario.Controls.Add(txtNumero);
            pnlFormulario.Controls.Add(lblAmenidades);
            pnlFormulario.Controls.Add(lblEstado);
            pnlFormulario.Controls.Add(lblTipo);
            pnlFormulario.Controls.Add(lblPiso);
            pnlFormulario.Controls.Add(lblNumero);
            pnlFormulario.Controls.Add(lblSeleccion);
            pnlFormulario.Dock = DockStyle.Fill;
            pnlFormulario.Location = new Point(2, 2);
            pnlFormulario.Name = "pnlFormulario";
            pnlFormulario.Padding = new Padding(10);
            pnlFormulario.Size = new Size(376, 495);
            pnlFormulario.TabIndex = 0;
            // 
            // btnDesactivar
            // 
            btnDesactivar.BackColor = Color.FromArgb(185, 28, 28);
            btnDesactivar.FlatAppearance.BorderSize = 0;
            btnDesactivar.FlatStyle = FlatStyle.Flat;
            btnDesactivar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDesactivar.ForeColor = Color.White;
            btnDesactivar.Location = new Point(178, 434);
            btnDesactivar.Name = "btnDesactivar";
            btnDesactivar.Size = new Size(156, 36);
            btnDesactivar.TabIndex = 19;
            btnDesactivar.Text = "Desactivar";
            btnDesactivar.UseVisualStyleBackColor = false;
            btnDesactivar.Click += btnDesactivar_Click;
            // 
            // btnEstadoRapido
            // 
            btnEstadoRapido.BackColor = Color.FromArgb(21, 128, 61);
            btnEstadoRapido.FlatAppearance.BorderSize = 0;
            btnEstadoRapido.FlatStyle = FlatStyle.Flat;
            btnEstadoRapido.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnEstadoRapido.ForeColor = Color.White;
            btnEstadoRapido.Location = new Point(16, 434);
            btnEstadoRapido.Name = "btnEstadoRapido";
            btnEstadoRapido.Size = new Size(154, 36);
            btnEstadoRapido.TabIndex = 18;
            btnEstadoRapido.Text = "Cambiar estado";
            btnEstadoRapido.UseVisualStyleBackColor = false;
            btnEstadoRapido.Click += btnEstadoRapido_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(15, 30, 54);
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(178, 386);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(156, 36);
            btnGuardar.TabIndex = 17;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.BackColor = Color.FromArgb(100, 116, 139);
            btnNuevo.FlatAppearance.BorderSize = 0;
            btnNuevo.FlatStyle = FlatStyle.Flat;
            btnNuevo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNuevo.ForeColor = Color.White;
            btnNuevo.Location = new Point(16, 386);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(154, 36);
            btnNuevo.TabIndex = 16;
            btnNuevo.Text = "Nueva / Limpiar";
            btnNuevo.UseVisualStyleBackColor = false;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // txtAmenidades
            // 
            txtAmenidades.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAmenidades.Location = new Point(112, 304);
            txtAmenidades.Multiline = true;
            txtAmenidades.Name = "txtAmenidades";
            txtAmenidades.Size = new Size(242, 62);
            txtAmenidades.TabIndex = 15;
            // 
            // chkActiva
            // 
            chkActiva.AutoSize = true;
            chkActiva.Checked = true;
            chkActiva.CheckState = CheckState.Checked;
            chkActiva.Location = new Point(204, 266);
            chkActiva.Name = "chkActiva";
            chkActiva.Size = new Size(124, 19);
            chkActiva.TabIndex = 14;
            chkActiva.Text = "Habitación activa";
            chkActiva.UseVisualStyleBackColor = true;
            // 
            // chkFrigobar
            // 
            chkFrigobar.AutoSize = true;
            chkFrigobar.Location = new Point(112, 266);
            chkFrigobar.Name = "chkFrigobar";
            chkFrigobar.Size = new Size(71, 19);
            chkFrigobar.TabIndex = 13;
            chkFrigobar.Text = "Frigobar";
            chkFrigobar.UseVisualStyleBackColor = true;
            // 
            // chkWifi6
            // 
            chkWifi6.AutoSize = true;
            chkWifi6.Checked = true;
            chkWifi6.CheckState = CheckState.Checked;
            chkWifi6.Location = new Point(16, 266);
            chkWifi6.Name = "chkWifi6";
            chkWifi6.Size = new Size(62, 19);
            chkWifi6.TabIndex = 12;
            chkWifi6.Text = "Wi-Fi 6";
            chkWifi6.UseVisualStyleBackColor = true;
            // 
            // chkVistaMar
            // 
            chkVistaMar.AutoSize = true;
            chkVistaMar.Location = new Point(112, 236);
            chkVistaMar.Name = "chkVistaMar";
            chkVistaMar.Size = new Size(92, 19);
            chkVistaMar.TabIndex = 11;
            chkVistaMar.Text = "Vista al mar";
            chkVistaMar.UseVisualStyleBackColor = true;
            // 
            // chkJacuzzi
            // 
            chkJacuzzi.AutoSize = true;
            chkJacuzzi.Location = new Point(16, 236);
            chkJacuzzi.Name = "chkJacuzzi";
            chkJacuzzi.Size = new Size(64, 19);
            chkJacuzzi.TabIndex = 10;
            chkJacuzzi.Text = "Jacuzzi";
            chkJacuzzi.UseVisualStyleBackColor = true;
            // 
            // cboEstado
            // 
            cboEstado.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEstado.FormattingEnabled = true;
            cboEstado.Items.AddRange(new object[] { "Disponible", "Reservada", "Ocupada", "EnLimpieza", "EnMantenimiento", "Bloqueada" });
            cboEstado.Location = new Point(112, 190);
            cboEstado.Name = "cboEstado";
            cboEstado.Size = new Size(242, 23);
            cboEstado.TabIndex = 9;
            // 
            // cboTipo
            // 
            cboTipo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipo.FormattingEnabled = true;
            cboTipo.Location = new Point(112, 148);
            cboTipo.Name = "cboTipo";
            cboTipo.Size = new Size(242, 23);
            cboTipo.TabIndex = 8;
            // 
            // numPiso
            // 
            numPiso.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            numPiso.Location = new Point(112, 108);
            numPiso.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            numPiso.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numPiso.Name = "numPiso";
            numPiso.Size = new Size(242, 23);
            numPiso.TabIndex = 7;
            numPiso.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // txtNumero
            // 
            txtNumero.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtNumero.Location = new Point(112, 68);
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(242, 23);
            txtNumero.TabIndex = 6;
            // 
            // lblAmenidades
            // 
            lblAmenidades.AutoSize = true;
            lblAmenidades.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblAmenidades.Location = new Point(18, 307);
            lblAmenidades.Name = "lblAmenidades";
            lblAmenidades.Size = new Size(51, 17);
            lblAmenidades.TabIndex = 5;
            lblAmenidades.Text = "Extras:";
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblEstado.Location = new Point(18, 193);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(54, 17);
            lblEstado.TabIndex = 4;
            lblEstado.Text = "Estado:";
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTipo.Location = new Point(18, 151);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(40, 17);
            lblTipo.TabIndex = 3;
            lblTipo.Text = "Tipo:";
            // 
            // lblPiso
            // 
            lblPiso.AutoSize = true;
            lblPiso.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPiso.Location = new Point(18, 110);
            lblPiso.Name = "lblPiso";
            lblPiso.Size = new Size(38, 17);
            lblPiso.TabIndex = 2;
            lblPiso.Text = "Piso:";
            // 
            // lblNumero
            // 
            lblNumero.AutoSize = true;
            lblNumero.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblNumero.Location = new Point(18, 71);
            lblNumero.Name = "lblNumero";
            lblNumero.Size = new Size(61, 17);
            lblNumero.TabIndex = 1;
            lblNumero.Text = "Número:";
            // 
            // lblSeleccion
            // 
            lblSeleccion.AutoSize = true;
            lblSeleccion.Font = new Font("Georgia", 11.5F);
            lblSeleccion.ForeColor = Color.FromArgb(15, 30, 54);
            lblSeleccion.Location = new Point(18, 20);
            lblSeleccion.Name = "lblSeleccion";
            lblSeleccion.Size = new Size(148, 19);
            lblSeleccion.TabIndex = 0;
            lblSeleccion.Text = "Nueva habitación";
            // 
            // FrmHabitaciones
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 242, 236);
            ClientSize = new Size(1074, 690);
            Controls.Add(splitPrincipal);
            Controls.Add(flpFiltros);
            Controls.Add(flpLeyenda);
            Controls.Add(pnlEncabezado);
            Name = "FrmHabitaciones";
            Padding = new Padding(14, 10, 14, 14);
            Text = "Mapa y administración de habitaciones";
            FormClosed += FrmHabitaciones_FormClosed;
            Load += FrmHabitaciones_Load;
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            flpLeyenda.ResumeLayout(false);
            flpLeyenda.PerformLayout();
            flpFiltros.ResumeLayout(false);
            flpFiltros.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numFiltroCapacidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)numTarifaMin).EndInit();
            ((System.ComponentModel.ISupportInitialize)numTarifaMax).EndInit();
            splitPrincipal.Panel1.ResumeLayout(false);
            splitPrincipal.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitPrincipal).EndInit();
            splitPrincipal.ResumeLayout(false);
            tabHabitaciones.ResumeLayout(false);
            tabMapa.ResumeLayout(false);
            tabListado.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHabitaciones).EndInit();
            pnlCardFormulario.ResumeLayout(false);
            pnlFormulario.ResumeLayout(false);
            pnlFormulario.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numPiso).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblTitulo;
        private Button btnActualizar;
        private FlowLayoutPanel flpLeyenda;
        private Label lblLegDisponible;
        private Label lblLegOcupada;
        private Label lblLegLimpieza;
        private Label lblLegReservada;
        private Label lblLegMantenimiento;
        private Label lblLegBloqueada;
        private FlowLayoutPanel flpFiltros;
        private Label lblFiltroTipo;
        private ComboBox cboFiltroTipo;
        private Label lblFiltroEstado;
        private ComboBox cboFiltroEstado;
        private Label lblFiltroCapacidad;
        private NumericUpDown numFiltroCapacidad;
        private Label lblTarifaMin;
        private NumericUpDown numTarifaMin;
        private Label lblTarifaMax;
        private NumericUpDown numTarifaMax;
        private CheckBox chkSoloActivas;
        private Label lblOrdenarPor;
        private ComboBox cboOrdenarPor;
        private CheckBox chkFiltrarFechas;
        private DateTimePicker dtpDispInicio;
        private Label lblDispA;
        private DateTimePicker dtpDispFin;
        private Button btnAplicarFiltros;
        private Button btnLimpiarFiltros;
        private SplitContainer splitPrincipal;
        private TabControl tabHabitaciones;
        private TabPage tabMapa;
        private FlowLayoutPanel flpMapa;
        private TabPage tabListado;
        private DataGridView dgvHabitaciones;
        private Panel pnlCardFormulario;
        private Panel pnlFormulario;
        private Button btnDesactivar;
        private Button btnEstadoRapido;
        private Button btnGuardar;
        private Button btnNuevo;
        private TextBox txtAmenidades;
        private CheckBox chkActiva;
        private CheckBox chkFrigobar;
        private CheckBox chkWifi6;
        private CheckBox chkVistaMar;
        private CheckBox chkJacuzzi;
        private ComboBox cboEstado;
        private ComboBox cboTipo;
        private NumericUpDown numPiso;
        private TextBox txtNumero;
        private Label lblAmenidades;
        private Label lblEstado;
        private Label lblTipo;
        private Label lblPiso;
        private Label lblNumero;
        private Label lblSeleccion;
    }
}
