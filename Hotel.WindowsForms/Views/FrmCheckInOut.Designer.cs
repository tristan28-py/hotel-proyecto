namespace Hotel.WindowsForms.Views
{
    partial class FrmCheckInOut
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
            pnlBusqueda = new FlowLayoutPanel();
            lblBuscar = new Label();
            txtBuscar = new TextBox();
            lblEstadoFiltro = new Label();
            cboFiltroEstado = new ComboBox();
            lblHabitacionFiltro = new Label();
            cboFiltroHabitacion = new ComboBox();
            lblDesdeFiltro = new Label();
            dtpDesde = new DateTimePicker();
            lblHastaFiltro = new Label();
            dtpHasta = new DateTimePicker();
            btnBuscar = new Button();
            btnLimpiar = new Button();
            splitPrincipal = new SplitContainer();
            splitIzquierdo = new SplitContainer();
            pnlCardReservas = new Panel();
            dgvReservas = new DataGridView();
            pnlCardDetalleCuenta = new Panel();
            tabDetalleCuenta = new TabControl();
            tabPagos = new TabPage();
            dgvPagos = new DataGridView();
            pnlBarraPagos = new FlowLayoutPanel();
            btnImprimirComprobante = new Button();
            tabConsumos = new TabPage();
            dgvConsumos = new DataGridView();
            pnlCardOperaciones = new Panel();
            pnlOperaciones = new Panel();
            grpCheckOut = new GroupBox();
            btnCheckOut = new Button();
            txtObsOut = new TextBox();
            cboComprobante = new ComboBox();
            numAjustes = new NumericUpDown();
            lblObsOut = new Label();
            lblComp = new Label();
            lblAjustes = new Label();
            grpPago = new GroupBox();
            btnPagar = new Button();
            txtRefPago = new TextBox();
            cboMetodo = new ComboBox();
            numPago = new NumericUpDown();
            lblRef = new Label();
            lblMetodo = new Label();
            lblMonto = new Label();
            grpCheckIn = new GroupBox();
            btnEditarReserva = new Button();
            btnCancelar = new Button();
            btnCheckIn = new Button();
            btnConfirmar = new Button();
            txtAcompanantes = new TextBox();
            txtLlaves = new TextBox();
            lblResumenFolio = new Label();
            pnlBusqueda.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitPrincipal).BeginInit();
            splitPrincipal.Panel1.SuspendLayout();
            splitPrincipal.Panel2.SuspendLayout();
            splitPrincipal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitIzquierdo).BeginInit();
            splitIzquierdo.Panel1.SuspendLayout();
            splitIzquierdo.Panel2.SuspendLayout();
            splitIzquierdo.SuspendLayout();
            pnlCardReservas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReservas).BeginInit();
            pnlCardDetalleCuenta.SuspendLayout();
            tabDetalleCuenta.SuspendLayout();
            tabPagos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPagos).BeginInit();
            pnlBarraPagos.SuspendLayout();
            tabConsumos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvConsumos).BeginInit();
            pnlCardOperaciones.SuspendLayout();
            pnlOperaciones.SuspendLayout();
            grpCheckOut.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numAjustes).BeginInit();
            grpPago.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numPago).BeginInit();
            grpCheckIn.SuspendLayout();
            SuspendLayout();
            // 
            // pnlBusqueda
            // 
            pnlBusqueda.AutoSize = true;
            pnlBusqueda.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlBusqueda.BackColor = Color.FromArgb(239, 236, 229);
            pnlBusqueda.Controls.Add(lblBuscar);
            pnlBusqueda.Controls.Add(txtBuscar);
            pnlBusqueda.Controls.Add(lblEstadoFiltro);
            pnlBusqueda.Controls.Add(cboFiltroEstado);
            pnlBusqueda.Controls.Add(lblHabitacionFiltro);
            pnlBusqueda.Controls.Add(cboFiltroHabitacion);
            pnlBusqueda.Controls.Add(lblDesdeFiltro);
            pnlBusqueda.Controls.Add(dtpDesde);
            pnlBusqueda.Controls.Add(lblHastaFiltro);
            pnlBusqueda.Controls.Add(dtpHasta);
            pnlBusqueda.Controls.Add(btnBuscar);
            pnlBusqueda.Controls.Add(btnLimpiar);
            pnlBusqueda.Dock = DockStyle.Top;
            pnlBusqueda.Location = new Point(10, 10);
            pnlBusqueda.Name = "pnlBusqueda";
            pnlBusqueda.Padding = new Padding(12, 8, 12, 8);
            pnlBusqueda.Size = new Size(1004, 48);
            pnlBusqueda.TabIndex = 0;
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBuscar.Location = new Point(15, 16);
            lblBuscar.Margin = new Padding(3, 8, 4, 4);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(49, 15);
            lblBuscar.TabIndex = 0;
            lblBuscar.Text = "Buscar:";
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(71, 12);
            txtBuscar.Margin = new Padding(3, 4, 10, 4);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.PlaceholderText = "DNI / Código / Huésped";
            txtBuscar.Size = new Size(176, 23);
            txtBuscar.TabIndex = 1;
            txtBuscar.KeyDown += txtBuscar_KeyDown;
            // 
            // lblEstadoFiltro
            // 
            lblEstadoFiltro.AutoSize = true;
            lblEstadoFiltro.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEstadoFiltro.Location = new Point(260, 16);
            lblEstadoFiltro.Margin = new Padding(3, 8, 4, 4);
            lblEstadoFiltro.Name = "lblEstadoFiltro";
            lblEstadoFiltro.Size = new Size(48, 15);
            lblEstadoFiltro.TabIndex = 2;
            lblEstadoFiltro.Text = "Estado:";
            // 
            // cboFiltroEstado
            // 
            cboFiltroEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFiltroEstado.FormattingEnabled = true;
            cboFiltroEstado.Items.AddRange(new object[] { "Todos", "PendientePago", "Confirmada", "EnCurso", "Completada", "Cancelada" });
            cboFiltroEstado.Location = new Point(315, 12);
            cboFiltroEstado.Margin = new Padding(3, 4, 10, 4);
            cboFiltroEstado.Name = "cboFiltroEstado";
            cboFiltroEstado.Size = new Size(134, 23);
            cboFiltroEstado.TabIndex = 3;
            // 
            // lblHabitacionFiltro
            // 
            lblHabitacionFiltro.AutoSize = true;
            lblHabitacionFiltro.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblHabitacionFiltro.Location = new Point(462, 16);
            lblHabitacionFiltro.Margin = new Padding(3, 8, 4, 4);
            lblHabitacionFiltro.Name = "lblHabitacionFiltro";
            lblHabitacionFiltro.Size = new Size(74, 15);
            lblHabitacionFiltro.TabIndex = 4;
            lblHabitacionFiltro.Text = "Habitación:";
            // 
            // cboFiltroHabitacion
            // 
            cboFiltroHabitacion.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFiltroHabitacion.FormattingEnabled = true;
            cboFiltroHabitacion.Location = new Point(543, 12);
            cboFiltroHabitacion.Margin = new Padding(3, 4, 10, 4);
            cboFiltroHabitacion.Name = "cboFiltroHabitacion";
            cboFiltroHabitacion.Size = new Size(168, 23);
            cboFiltroHabitacion.TabIndex = 5;
            // 
            // lblDesdeFiltro
            // 
            lblDesdeFiltro.AutoSize = true;
            lblDesdeFiltro.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDesdeFiltro.Location = new Point(724, 16);
            lblDesdeFiltro.Margin = new Padding(3, 8, 4, 4);
            lblDesdeFiltro.Name = "lblDesdeFiltro";
            lblDesdeFiltro.Size = new Size(46, 15);
            lblDesdeFiltro.TabIndex = 6;
            lblDesdeFiltro.Text = "Desde:";
            // 
            // dtpDesde
            // 
            dtpDesde.Checked = false;
            dtpDesde.Format = DateTimePickerFormat.Short;
            dtpDesde.Location = new Point(777, 12);
            dtpDesde.Margin = new Padding(3, 4, 10, 4);
            dtpDesde.Name = "dtpDesde";
            dtpDesde.ShowCheckBox = true;
            dtpDesde.Size = new Size(124, 23);
            dtpDesde.TabIndex = 7;
            // 
            // lblHastaFiltro
            // 
            lblHastaFiltro.AutoSize = true;
            lblHastaFiltro.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblHastaFiltro.Location = new Point(914, 16);
            lblHastaFiltro.Margin = new Padding(3, 8, 4, 4);
            lblHastaFiltro.Name = "lblHastaFiltro";
            lblHastaFiltro.Size = new Size(44, 15);
            lblHastaFiltro.TabIndex = 8;
            lblHastaFiltro.Text = "Hasta:";
            // 
            // dtpHasta
            // 
            dtpHasta.Checked = false;
            dtpHasta.Format = DateTimePickerFormat.Short;
            dtpHasta.Location = new Point(15, 42);
            dtpHasta.Margin = new Padding(3, 4, 10, 4);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.ShowCheckBox = true;
            dtpHasta.Size = new Size(124, 23);
            dtpHasta.TabIndex = 9;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.FromArgb(31, 53, 46);
            btnBuscar.FlatAppearance.BorderSize = 0;
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBuscar.ForeColor = Color.White;
            btnBuscar.Location = new Point(152, 40);
            btnBuscar.Margin = new Padding(3, 2, 6, 2);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(92, 28);
            btnBuscar.TabIndex = 10;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(100, 116, 139);
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Location = new Point(253, 40);
            btnLimpiar.Margin = new Padding(3, 2, 3, 2);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(88, 28);
            btnLimpiar.TabIndex = 11;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // splitPrincipal
            // 
            splitPrincipal.BackColor = Color.FromArgb(245, 242, 236);
            splitPrincipal.Dock = DockStyle.Fill;
            splitPrincipal.Location = new Point(10, 58);
            splitPrincipal.Name = "splitPrincipal";
            splitPrincipal.Panel1.Controls.Add(splitIzquierdo);
            splitPrincipal.Panel1.Padding = new Padding(0, 8, 4, 0);
            splitPrincipal.Panel2.Controls.Add(pnlCardOperaciones);
            splitPrincipal.Panel2.Padding = new Padding(4, 8, 0, 0);
            splitPrincipal.Size = new Size(1004, 570);
            splitPrincipal.SplitterDistance = 602;
            splitPrincipal.SplitterWidth = 6;
            splitPrincipal.TabIndex = 1;
            // 
            // splitIzquierdo
            // 
            splitIzquierdo.BackColor = Color.FromArgb(245, 242, 236);
            splitIzquierdo.Dock = DockStyle.Fill;
            splitIzquierdo.Location = new Point(0, 8);
            splitIzquierdo.Name = "splitIzquierdo";
            splitIzquierdo.Orientation = Orientation.Horizontal;
            splitIzquierdo.Panel1.Controls.Add(pnlCardReservas);
            splitIzquierdo.Panel1.Padding = new Padding(0, 0, 0, 4);
            splitIzquierdo.Panel2.Controls.Add(pnlCardDetalleCuenta);
            splitIzquierdo.Panel2.Padding = new Padding(0, 4, 0, 0);
            splitIzquierdo.Size = new Size(598, 562);
            splitIzquierdo.SplitterDistance = 304;
            splitIzquierdo.SplitterWidth = 6;
            splitIzquierdo.TabIndex = 0;
            // 
            // pnlCardReservas
            // 
            pnlCardReservas.BackColor = Color.White;
            pnlCardReservas.BorderStyle = BorderStyle.FixedSingle;
            pnlCardReservas.Controls.Add(dgvReservas);
            pnlCardReservas.Dock = DockStyle.Fill;
            pnlCardReservas.Location = new Point(0, 0);
            pnlCardReservas.Name = "pnlCardReservas";
            pnlCardReservas.Padding = new Padding(2);
            pnlCardReservas.Size = new Size(598, 300);
            pnlCardReservas.TabIndex = 0;
            // 
            // dgvReservas
            // 
            dgvReservas.AllowUserToAddRows = false;
            dgvReservas.AllowUserToDeleteRows = false;
            dgvReservas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReservas.BackgroundColor = Color.White;
            dgvReservas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReservas.Dock = DockStyle.Fill;
            dgvReservas.Location = new Point(2, 2);
            dgvReservas.MultiSelect = false;
            dgvReservas.Name = "dgvReservas";
            dgvReservas.ReadOnly = true;
            dgvReservas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReservas.Size = new Size(592, 294);
            dgvReservas.TabIndex = 0;
            dgvReservas.CellClick += dgvReservas_CellClick;
            dgvReservas.SelectionChanged += dgvReservas_SelectionChanged;
            // 
            // pnlCardDetalleCuenta
            // 
            pnlCardDetalleCuenta.BackColor = Color.White;
            pnlCardDetalleCuenta.BorderStyle = BorderStyle.FixedSingle;
            pnlCardDetalleCuenta.Controls.Add(tabDetalleCuenta);
            pnlCardDetalleCuenta.Dock = DockStyle.Fill;
            pnlCardDetalleCuenta.Location = new Point(0, 4);
            pnlCardDetalleCuenta.Name = "pnlCardDetalleCuenta";
            pnlCardDetalleCuenta.Padding = new Padding(4);
            pnlCardDetalleCuenta.Size = new Size(598, 248);
            pnlCardDetalleCuenta.TabIndex = 0;
            // 
            // tabDetalleCuenta
            // 
            tabDetalleCuenta.Controls.Add(tabPagos);
            tabDetalleCuenta.Controls.Add(tabConsumos);
            tabDetalleCuenta.Dock = DockStyle.Fill;
            tabDetalleCuenta.Location = new Point(4, 4);
            tabDetalleCuenta.Name = "tabDetalleCuenta";
            tabDetalleCuenta.SelectedIndex = 0;
            tabDetalleCuenta.Size = new Size(588, 238);
            tabDetalleCuenta.TabIndex = 0;
            // 
            // tabPagos
            // 
            tabPagos.BackColor = Color.White;
            tabPagos.Controls.Add(dgvPagos);
            tabPagos.Controls.Add(pnlBarraPagos);
            tabPagos.Location = new Point(4, 24);
            tabPagos.Name = "tabPagos";
            tabPagos.Padding = new Padding(4);
            tabPagos.Size = new Size(580, 210);
            tabPagos.TabIndex = 0;
            tabPagos.Text = "Pagos y abonos";
            // 
            // dgvPagos
            // 
            dgvPagos.AllowUserToAddRows = false;
            dgvPagos.AllowUserToDeleteRows = false;
            dgvPagos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPagos.BackgroundColor = Color.White;
            dgvPagos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPagos.Dock = DockStyle.Fill;
            dgvPagos.Location = new Point(4, 44);
            dgvPagos.MultiSelect = false;
            dgvPagos.Name = "dgvPagos";
            dgvPagos.ReadOnly = true;
            dgvPagos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPagos.Size = new Size(572, 162);
            dgvPagos.TabIndex = 1;
            // 
            // pnlBarraPagos
            // 
            pnlBarraPagos.AutoSize = true;
            pnlBarraPagos.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlBarraPagos.BackColor = Color.White;
            pnlBarraPagos.Controls.Add(btnImprimirComprobante);
            pnlBarraPagos.Dock = DockStyle.Top;
            pnlBarraPagos.FlowDirection = FlowDirection.RightToLeft;
            pnlBarraPagos.Location = new Point(4, 4);
            pnlBarraPagos.Name = "pnlBarraPagos";
            pnlBarraPagos.Padding = new Padding(4, 4, 4, 6);
            pnlBarraPagos.Size = new Size(572, 40);
            pnlBarraPagos.TabIndex = 0;
            // 
            // btnImprimirComprobante
            // 
            btnImprimirComprobante.BackColor = Color.FromArgb(100, 116, 139);
            btnImprimirComprobante.FlatAppearance.BorderSize = 0;
            btnImprimirComprobante.FlatStyle = FlatStyle.Flat;
            btnImprimirComprobante.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnImprimirComprobante.ForeColor = Color.White;
            btnImprimirComprobante.Location = new Point(365, 6);
            btnImprimirComprobante.Margin = new Padding(3, 2, 3, 2);
            btnImprimirComprobante.Name = "btnImprimirComprobante";
            btnImprimirComprobante.Size = new Size(200, 28);
            btnImprimirComprobante.TabIndex = 0;
            btnImprimirComprobante.Text = "Imprimir comprobante PDF";
            btnImprimirComprobante.UseVisualStyleBackColor = false;
            btnImprimirComprobante.Click += btnImprimirComprobante_Click;
            // 
            // tabConsumos
            // 
            tabConsumos.BackColor = Color.White;
            tabConsumos.Controls.Add(dgvConsumos);
            tabConsumos.Location = new Point(4, 24);
            tabConsumos.Name = "tabConsumos";
            tabConsumos.Padding = new Padding(4);
            tabConsumos.Size = new Size(580, 210);
            tabConsumos.TabIndex = 1;
            tabConsumos.Text = "Consumos de restaurante";
            // 
            // dgvConsumos
            // 
            dgvConsumos.AllowUserToAddRows = false;
            dgvConsumos.AllowUserToDeleteRows = false;
            dgvConsumos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvConsumos.BackgroundColor = Color.White;
            dgvConsumos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvConsumos.Dock = DockStyle.Fill;
            dgvConsumos.Location = new Point(4, 4);
            dgvConsumos.MultiSelect = false;
            dgvConsumos.Name = "dgvConsumos";
            dgvConsumos.ReadOnly = true;
            dgvConsumos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvConsumos.Size = new Size(572, 202);
            dgvConsumos.TabIndex = 0;
            // 
            // pnlCardOperaciones
            // 
            pnlCardOperaciones.BackColor = Color.White;
            pnlCardOperaciones.BorderStyle = BorderStyle.FixedSingle;
            pnlCardOperaciones.Controls.Add(pnlOperaciones);
            pnlCardOperaciones.Dock = DockStyle.Fill;
            pnlCardOperaciones.Location = new Point(4, 8);
            pnlCardOperaciones.Name = "pnlCardOperaciones";
            pnlCardOperaciones.Padding = new Padding(2);
            pnlCardOperaciones.Size = new Size(392, 562);
            pnlCardOperaciones.TabIndex = 0;
            // 
            // pnlOperaciones
            // 
            pnlOperaciones.AutoScroll = true;
            pnlOperaciones.AutoScrollMargin = new Size(0, 14);
            pnlOperaciones.BackColor = Color.White;
            pnlOperaciones.BorderStyle = BorderStyle.None;
            pnlOperaciones.Controls.Add(grpCheckOut);
            pnlOperaciones.Controls.Add(grpPago);
            pnlOperaciones.Controls.Add(grpCheckIn);
            pnlOperaciones.Controls.Add(lblResumenFolio);
            pnlOperaciones.Dock = DockStyle.Fill;
            pnlOperaciones.Location = new Point(2, 2);
            pnlOperaciones.Name = "pnlOperaciones";
            pnlOperaciones.Padding = new Padding(8);
            pnlOperaciones.Size = new Size(386, 556);
            pnlOperaciones.TabIndex = 0;
            // 
            // grpCheckOut
            // 
            grpCheckOut.Controls.Add(btnCheckOut);
            grpCheckOut.Controls.Add(txtObsOut);
            grpCheckOut.Controls.Add(cboComprobante);
            grpCheckOut.Controls.Add(numAjustes);
            grpCheckOut.Controls.Add(lblObsOut);
            grpCheckOut.Controls.Add(lblComp);
            grpCheckOut.Controls.Add(lblAjustes);
            grpCheckOut.Location = new Point(10, 488);
            grpCheckOut.Name = "grpCheckOut";
            grpCheckOut.Size = new Size(358, 148);
            grpCheckOut.TabIndex = 3;
            grpCheckOut.TabStop = false;
            grpCheckOut.Text = "3. Salida y facturación";
            // 
            // btnCheckOut
            // 
            btnCheckOut.BackColor = Color.FromArgb(31, 53, 46);
            btnCheckOut.FlatAppearance.BorderSize = 0;
            btnCheckOut.FlatStyle = FlatStyle.Flat;
            btnCheckOut.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCheckOut.ForeColor = Color.White;
            btnCheckOut.Location = new Point(10, 108);
            btnCheckOut.Name = "btnCheckOut";
            btnCheckOut.Size = new Size(336, 32);
            btnCheckOut.TabIndex = 6;
            btnCheckOut.Text = "Finalizar salida y emitir factura";
            btnCheckOut.UseVisualStyleBackColor = false;
            btnCheckOut.Click += btnCheckOut_Click;
            // 
            // txtObsOut
            // 
            txtObsOut.Location = new Point(126, 76);
            txtObsOut.Name = "txtObsOut";
            txtObsOut.PlaceholderText = "Inspección / minibar";
            txtObsOut.Size = new Size(220, 23);
            txtObsOut.TabIndex = 5;
            // 
            // cboComprobante
            // 
            cboComprobante.DropDownStyle = ComboBoxStyle.DropDownList;
            cboComprobante.FormattingEnabled = true;
            cboComprobante.Items.AddRange(new object[] { "Factura", "Recibo" });
            cboComprobante.Location = new Point(126, 48);
            cboComprobante.Name = "cboComprobante";
            cboComprobante.Size = new Size(220, 23);
            cboComprobante.TabIndex = 4;
            // 
            // numAjustes
            // 
            numAjustes.DecimalPlaces = 2;
            numAjustes.Location = new Point(126, 20);
            numAjustes.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            numAjustes.Minimum = new decimal(new int[] { 10000000, 0, 0, -2147483648 });
            numAjustes.Name = "numAjustes";
            numAjustes.Size = new Size(220, 23);
            numAjustes.TabIndex = 3;
            // 
            // lblObsOut
            // 
            lblObsOut.AutoSize = true;
            lblObsOut.Location = new Point(10, 79);
            lblObsOut.Name = "lblObsOut";
            lblObsOut.Size = new Size(78, 15);
            lblObsOut.TabIndex = 2;
            lblObsOut.Text = "Observación:";
            // 
            // lblComp
            // 
            lblComp.AutoSize = true;
            lblComp.Location = new Point(10, 51);
            lblComp.Name = "lblComp";
            lblComp.Size = new Size(85, 15);
            lblComp.TabIndex = 1;
            lblComp.Text = "Comprobante:";
            // 
            // lblAjustes
            // 
            lblAjustes.AutoSize = true;
            lblAjustes.Location = new Point(10, 22);
            lblAjustes.Name = "lblAjustes";
            lblAjustes.Size = new Size(99, 15);
            lblAjustes.TabIndex = 0;
            lblAjustes.Text = "Ajustes / minibar:";
            // 
            // grpPago
            // 
            grpPago.Controls.Add(btnPagar);
            grpPago.Controls.Add(txtRefPago);
            grpPago.Controls.Add(cboMetodo);
            grpPago.Controls.Add(numPago);
            grpPago.Controls.Add(lblRef);
            grpPago.Controls.Add(lblMetodo);
            grpPago.Controls.Add(lblMonto);
            grpPago.Location = new Point(10, 332);
            grpPago.Name = "grpPago";
            grpPago.Size = new Size(358, 146);
            grpPago.TabIndex = 2;
            grpPago.TabStop = false;
            grpPago.Text = "2. Registrar abono / pago";
            // 
            // btnPagar
            // 
            btnPagar.BackColor = Color.FromArgb(31, 53, 46);
            btnPagar.FlatAppearance.BorderSize = 0;
            btnPagar.FlatStyle = FlatStyle.Flat;
            btnPagar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPagar.ForeColor = Color.White;
            btnPagar.Location = new Point(10, 106);
            btnPagar.Name = "btnPagar";
            btnPagar.Size = new Size(336, 32);
            btnPagar.TabIndex = 6;
            btnPagar.Text = "Registrar abono";
            btnPagar.UseVisualStyleBackColor = false;
            btnPagar.Click += btnPagar_Click;
            // 
            // txtRefPago
            // 
            txtRefPago.Location = new Point(126, 76);
            txtRefPago.Name = "txtRefPago";
            txtRefPago.PlaceholderText = "Referencia de transacción";
            txtRefPago.Size = new Size(220, 23);
            txtRefPago.TabIndex = 5;
            // 
            // cboMetodo
            // 
            cboMetodo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMetodo.FormattingEnabled = true;
            cboMetodo.Items.AddRange(new object[] { "Efectivo", "TarjetaCredito", "TarjetaDebito", "TransferenciaBancaria" });
            cboMetodo.Location = new Point(126, 48);
            cboMetodo.Name = "cboMetodo";
            cboMetodo.Size = new Size(220, 23);
            cboMetodo.TabIndex = 4;
            // 
            // numPago
            // 
            numPago.DecimalPlaces = 2;
            numPago.Location = new Point(126, 20);
            numPago.Maximum = new decimal(new int[] { 50000000, 0, 0, 0 });
            numPago.Name = "numPago";
            numPago.Size = new Size(220, 23);
            numPago.TabIndex = 3;
            // 
            // lblRef
            // 
            lblRef.AutoSize = true;
            lblRef.Location = new Point(10, 79);
            lblRef.Name = "lblRef";
            lblRef.Size = new Size(65, 15);
            lblRef.TabIndex = 2;
            lblRef.Text = "Referencia:";
            // 
            // lblMetodo
            // 
            lblMetodo.AutoSize = true;
            lblMetodo.Location = new Point(10, 51);
            lblMetodo.Name = "lblMetodo";
            lblMetodo.Size = new Size(52, 15);
            lblMetodo.TabIndex = 1;
            lblMetodo.Text = "Método:";
            // 
            // lblMonto
            // 
            lblMonto.AutoSize = true;
            lblMonto.Location = new Point(10, 22);
            lblMonto.Name = "lblMonto";
            lblMonto.Size = new Size(46, 15);
            lblMonto.TabIndex = 0;
            lblMonto.Text = "Monto:";
            // 
            // grpCheckIn
            // 
            grpCheckIn.Controls.Add(btnEditarReserva);
            grpCheckIn.Controls.Add(btnCancelar);
            grpCheckIn.Controls.Add(btnCheckIn);
            grpCheckIn.Controls.Add(btnConfirmar);
            grpCheckIn.Controls.Add(txtAcompanantes);
            grpCheckIn.Controls.Add(txtLlaves);
            grpCheckIn.Location = new Point(10, 174);
            grpCheckIn.Name = "grpCheckIn";
            grpCheckIn.Size = new Size(358, 148);
            grpCheckIn.TabIndex = 1;
            grpCheckIn.TabStop = false;
            grpCheckIn.Text = "1. Registro de llegada y reserva";
            // 
            // btnEditarReserva
            // 
            btnEditarReserva.BackColor = Color.FromArgb(100, 116, 139);
            btnEditarReserva.FlatAppearance.BorderSize = 0;
            btnEditarReserva.FlatStyle = FlatStyle.Flat;
            btnEditarReserva.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnEditarReserva.ForeColor = Color.White;
            btnEditarReserva.Location = new Point(10, 110);
            btnEditarReserva.Name = "btnEditarReserva";
            btnEditarReserva.Size = new Size(336, 28);
            btnEditarReserva.TabIndex = 5;
            btnEditarReserva.Text = "Editar reserva (fechas / habitación / huéspedes)";
            btnEditarReserva.UseVisualStyleBackColor = false;
            btnEditarReserva.Click += btnEditarReserva_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(220, 38, 38);
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(268, 76);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(78, 28);
            btnCancelar.TabIndex = 4;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnCheckIn
            // 
            btnCheckIn.BackColor = Color.FromArgb(31, 53, 46);
            btnCheckIn.FlatAppearance.BorderSize = 0;
            btnCheckIn.FlatStyle = FlatStyle.Flat;
            btnCheckIn.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnCheckIn.ForeColor = Color.White;
            btnCheckIn.Location = new Point(136, 76);
            btnCheckIn.Name = "btnCheckIn";
            btnCheckIn.Size = new Size(124, 28);
            btnCheckIn.TabIndex = 3;
            btnCheckIn.Text = "Confirmar llegada";
            btnCheckIn.UseVisualStyleBackColor = false;
            btnCheckIn.Click += btnCheckIn_Click;
            // 
            // btnConfirmar
            // 
            btnConfirmar.BackColor = Color.FromArgb(100, 116, 139);
            btnConfirmar.FlatAppearance.BorderSize = 0;
            btnConfirmar.FlatStyle = FlatStyle.Flat;
            btnConfirmar.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnConfirmar.ForeColor = Color.White;
            btnConfirmar.Location = new Point(10, 76);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(118, 28);
            btnConfirmar.TabIndex = 2;
            btnConfirmar.Text = "Confirmar";
            btnConfirmar.UseVisualStyleBackColor = false;
            btnConfirmar.Click += btnConfirmar_Click;
            // 
            // txtAcompanantes
            // 
            txtAcompanantes.Location = new Point(10, 48);
            txtAcompanantes.Name = "txtAcompanantes";
            txtAcompanantes.PlaceholderText = "Acompañantes presentes";
            txtAcompanantes.Size = new Size(336, 23);
            txtAcompanantes.TabIndex = 1;
            // 
            // txtLlaves
            // 
            txtLlaves.Location = new Point(10, 20);
            txtLlaves.Name = "txtLlaves";
            txtLlaves.PlaceholderText = "Llaves magnéticas (ej. LLAVE-101A)";
            txtLlaves.Size = new Size(336, 23);
            txtLlaves.TabIndex = 0;
            // 
            // lblResumenFolio
            // 
            lblResumenFolio.BackColor = Color.FromArgb(247, 245, 240);
            lblResumenFolio.BorderStyle = BorderStyle.FixedSingle;
            lblResumenFolio.Font = new Font("Segoe UI", 8.75F);
            lblResumenFolio.Location = new Point(10, 10);
            lblResumenFolio.Name = "lblResumenFolio";
            lblResumenFolio.Padding = new Padding(8);
            lblResumenFolio.Size = new Size(358, 156);
            lblResumenFolio.TabIndex = 0;
            lblResumenFolio.Text = "Seleccione una reservación para consultar su folio.";
            // 
            // FrmCheckInOut
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 242, 236);
            ClientSize = new Size(1024, 638);
            Controls.Add(splitPrincipal);
            Controls.Add(pnlBusqueda);
            Name = "FrmCheckInOut";
            Padding = new Padding(10);
            Text = "Recepción, Salidas, Pagos y Folio";
            FormClosed += FrmCheckInOut_FormClosed;
            Load += FrmCheckInOut_Load;
            pnlBusqueda.ResumeLayout(false);
            pnlBusqueda.PerformLayout();
            splitPrincipal.Panel1.ResumeLayout(false);
            splitPrincipal.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitPrincipal).EndInit();
            splitPrincipal.ResumeLayout(false);
            splitIzquierdo.Panel1.ResumeLayout(false);
            splitIzquierdo.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitIzquierdo).EndInit();
            splitIzquierdo.ResumeLayout(false);
            pnlCardReservas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvReservas).EndInit();
            pnlCardDetalleCuenta.ResumeLayout(false);
            tabDetalleCuenta.ResumeLayout(false);
            tabPagos.ResumeLayout(false);
            tabPagos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPagos).EndInit();
            pnlBarraPagos.ResumeLayout(false);
            tabConsumos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvConsumos).EndInit();
            pnlCardOperaciones.ResumeLayout(false);
            pnlOperaciones.ResumeLayout(false);
            grpCheckOut.ResumeLayout(false);
            grpCheckOut.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numAjustes).EndInit();
            grpPago.ResumeLayout(false);
            grpPago.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numPago).EndInit();
            grpCheckIn.ResumeLayout(false);
            grpCheckIn.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel pnlBusqueda;
        private Label lblBuscar;
        private TextBox txtBuscar;
        private Label lblEstadoFiltro;
        private ComboBox cboFiltroEstado;
        private Label lblHabitacionFiltro;
        private ComboBox cboFiltroHabitacion;
        private Label lblDesdeFiltro;
        private DateTimePicker dtpDesde;
        private Label lblHastaFiltro;
        private DateTimePicker dtpHasta;
        private Button btnBuscar;
        private Button btnLimpiar;
        private SplitContainer splitPrincipal;
        private SplitContainer splitIzquierdo;
        private Panel pnlCardReservas;
        private DataGridView dgvReservas;
        private Panel pnlCardDetalleCuenta;
        private TabControl tabDetalleCuenta;
        private TabPage tabPagos;
        private FlowLayoutPanel pnlBarraPagos;
        private Button btnImprimirComprobante;
        private DataGridView dgvPagos;
        private TabPage tabConsumos;
        private DataGridView dgvConsumos;
        private Panel pnlCardOperaciones;
        private Panel pnlOperaciones;
        private GroupBox grpCheckOut;
        private Button btnCheckOut;
        private TextBox txtObsOut;
        private ComboBox cboComprobante;
        private NumericUpDown numAjustes;
        private Label lblObsOut;
        private Label lblComp;
        private Label lblAjustes;
        private GroupBox grpPago;
        private Button btnPagar;
        private TextBox txtRefPago;
        private ComboBox cboMetodo;
        private NumericUpDown numPago;
        private Label lblRef;
        private Label lblMetodo;
        private Label lblMonto;
        private GroupBox grpCheckIn;
        private Button btnEditarReserva;
        private Button btnCancelar;
        private Button btnCheckIn;
        private Button btnConfirmar;
        private TextBox txtAcompanantes;
        private TextBox txtLlaves;
        private Label lblResumenFolio;
    }
}
