namespace Hotel.WindowsForms.Views
{
    partial class FrmRestauranteHuespedes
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
            splitPrincipal = new SplitContainer();
            flpMenu = new FlowLayoutPanel();
            flpFiltroMenu = new FlowLayoutPanel();
            lblCategoria = new Label();
            cboCategoria = new ComboBox();
            lblBuscarPlatillo = new Label();
            txtBuscarPlatillo = new TextBox();
            btnActualizarMenu = new Button();
            splitDerecho = new SplitContainer();
            pnlCardPedido = new Panel();
            pnlPedido = new Panel();
            flpAccionesPedido = new FlowLayoutPanel();
            btnLimpiarCarrito = new Button();
            btnEnviarPedido = new Button();
            lblTotalPedido = new Label();
            dgvCarrito = new DataGridView();
            txtInstrucciones = new TextBox();
            dtpFechaHoraDeseada = new DateTimePicker();
            lblFechaHoraDeseada = new Label();
            txtMesa = new TextBox();
            lblMesa = new Label();
            rdoMesa = new RadioButton();
            rdoRoomService = new RadioButton();
            cboEstadiaActiva = new ComboBox();
            lblHuesped = new Label();
            pnlComandas = new Panel();
            dgvComandas = new DataGridView();
            flpAccionesComandas = new FlowLayoutPanel();
            btnCocina = new Button();
            btnCamino = new Button();
            btnEntregado = new Button();
            btnEditarCmd = new Button();
            btnCancelarCmd = new Button();
            flpFiltrosComandas = new FlowLayoutPanel();
            lblFiltroEstadoCmd = new Label();
            cboFiltroEstadoCmd = new ComboBox();
            lblCmdDesde = new Label();
            dtpCmdDesde = new DateTimePicker();
            lblCmdHasta = new Label();
            dtpCmdHasta = new DateTimePicker();
            lblFiltroHabCmd = new Label();
            cboFiltroHabCmd = new ComboBox();
            btnFiltrarCmd = new Button();
            btnLimpiarCmd = new Button();
            lblComandas = new Label();
            ((System.ComponentModel.ISupportInitialize)splitPrincipal).BeginInit();
            splitPrincipal.Panel1.SuspendLayout();
            splitPrincipal.Panel2.SuspendLayout();
            splitPrincipal.SuspendLayout();
            flpFiltroMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitDerecho).BeginInit();
            splitDerecho.Panel1.SuspendLayout();
            splitDerecho.Panel2.SuspendLayout();
            splitDerecho.SuspendLayout();
            pnlCardPedido.SuspendLayout();
            pnlPedido.SuspendLayout();
            flpAccionesPedido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCarrito).BeginInit();
            pnlComandas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvComandas).BeginInit();
            flpAccionesComandas.SuspendLayout();
            flpFiltrosComandas.SuspendLayout();
            SuspendLayout();
            // 
            // splitPrincipal
            // 
            splitPrincipal.BackColor = Color.FromArgb(245, 242, 236);
            splitPrincipal.Dock = DockStyle.Fill;
            splitPrincipal.Location = new Point(12, 12);
            splitPrincipal.Name = "splitPrincipal";
            // 
            // splitPrincipal.Panel1
            // 
            splitPrincipal.Panel1.Controls.Add(flpMenu);
            splitPrincipal.Panel1.Controls.Add(flpFiltroMenu);
            splitPrincipal.Panel1.Padding = new Padding(0, 0, 4, 0);
            // 
            // splitPrincipal.Panel2
            // 
            splitPrincipal.Panel2.Controls.Add(splitDerecho);
            splitPrincipal.Panel2.Padding = new Padding(4, 0, 0, 0);
            splitPrincipal.Size = new Size(1000, 614);
            splitPrincipal.SplitterDistance = 528;
            splitPrincipal.SplitterWidth = 8;
            splitPrincipal.TabIndex = 0;
            // 
            // flpMenu
            // 
            flpMenu.AutoScroll = true;
            flpMenu.BackColor = Color.FromArgb(245, 242, 236);
            flpMenu.Dock = DockStyle.Fill;
            flpMenu.Location = new Point(0, 46);
            flpMenu.Name = "flpMenu";
            flpMenu.Padding = new Padding(4);
            flpMenu.Size = new Size(524, 568);
            flpMenu.TabIndex = 1;
            // 
            // flpFiltroMenu
            // 
            flpFiltroMenu.AutoSize = true;
            flpFiltroMenu.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpFiltroMenu.Controls.Add(lblCategoria);
            flpFiltroMenu.Controls.Add(cboCategoria);
            flpFiltroMenu.Controls.Add(lblBuscarPlatillo);
            flpFiltroMenu.Controls.Add(txtBuscarPlatillo);
            flpFiltroMenu.Controls.Add(btnActualizarMenu);
            flpFiltroMenu.Dock = DockStyle.Top;
            flpFiltroMenu.Location = new Point(0, 0);
            flpFiltroMenu.Name = "flpFiltroMenu";
            flpFiltroMenu.Padding = new Padding(8, 6, 8, 6);
            flpFiltroMenu.Size = new Size(524, 46);
            flpFiltroMenu.TabIndex = 0;
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCategoria.Location = new Point(11, 12);
            lblCategoria.Margin = new Padding(3, 6, 4, 3);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(66, 15);
            lblCategoria.TabIndex = 0;
            lblCategoria.Text = "Categoría:";
            // 
            // cboCategoria
            // 
            cboCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategoria.FormattingEnabled = true;
            cboCategoria.Location = new Point(84, 9);
            cboCategoria.Margin = new Padding(3, 3, 10, 3);
            cboCategoria.Name = "cboCategoria";
            cboCategoria.Size = new Size(164, 23);
            cboCategoria.TabIndex = 1;
            cboCategoria.SelectedIndexChanged += cboCategoria_SelectedIndexChanged;
            // 
            // lblBuscarPlatillo
            // 
            lblBuscarPlatillo.AutoSize = true;
            lblBuscarPlatillo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBuscarPlatillo.Location = new Point(261, 12);
            lblBuscarPlatillo.Margin = new Padding(3, 6, 4, 3);
            lblBuscarPlatillo.Name = "lblBuscarPlatillo";
            lblBuscarPlatillo.Size = new Size(49, 15);
            lblBuscarPlatillo.TabIndex = 2;
            lblBuscarPlatillo.Text = "Buscar:";
            // 
            // txtBuscarPlatillo
            // 
            txtBuscarPlatillo.Location = new Point(317, 9);
            txtBuscarPlatillo.Margin = new Padding(3, 3, 10, 3);
            txtBuscarPlatillo.Name = "txtBuscarPlatillo";
            txtBuscarPlatillo.PlaceholderText = "Nombre o descripción...";
            txtBuscarPlatillo.Size = new Size(156, 23);
            txtBuscarPlatillo.TabIndex = 3;
            txtBuscarPlatillo.TextChanged += txtBuscarPlatillo_TextChanged;
            // 
            // btnActualizarMenu
            // 
            btnActualizarMenu.BackColor = Color.FromArgb(100, 116, 139);
            btnActualizarMenu.FlatAppearance.BorderSize = 0;
            btnActualizarMenu.FlatStyle = FlatStyle.Flat;
            btnActualizarMenu.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnActualizarMenu.ForeColor = Color.White;
            btnActualizarMenu.Location = new Point(486, 8);
            btnActualizarMenu.Margin = new Padding(3, 2, 3, 2);
            btnActualizarMenu.Name = "btnActualizarMenu";
            btnActualizarMenu.Size = new Size(92, 26);
            btnActualizarMenu.TabIndex = 4;
            btnActualizarMenu.Text = "Actualizar";
            btnActualizarMenu.UseVisualStyleBackColor = false;
            btnActualizarMenu.Click += btnActualizarMenu_Click;
            // 
            // splitDerecho
            // 
            splitDerecho.BackColor = Color.FromArgb(245, 242, 236);
            splitDerecho.Dock = DockStyle.Fill;
            splitDerecho.Location = new Point(4, 0);
            splitDerecho.Name = "splitDerecho";
            splitDerecho.Orientation = Orientation.Horizontal;
            // 
            // splitDerecho.Panel1
            // 
            splitDerecho.Panel1.Controls.Add(pnlCardPedido);
            splitDerecho.Panel1.Padding = new Padding(0, 0, 0, 4);
            // 
            // splitDerecho.Panel2
            // 
            splitDerecho.Panel2.Controls.Add(pnlComandas);
            splitDerecho.Panel2.Padding = new Padding(0, 4, 0, 0);
            splitDerecho.Size = new Size(460, 614);
            splitDerecho.SplitterDistance = 324;
            splitDerecho.SplitterWidth = 8;
            splitDerecho.TabIndex = 0;
            // 
            // pnlCardPedido
            // 
            pnlCardPedido.BackColor = Color.White;
            pnlCardPedido.BorderStyle = BorderStyle.FixedSingle;
            pnlCardPedido.Controls.Add(pnlPedido);
            pnlCardPedido.Dock = DockStyle.Fill;
            pnlCardPedido.Location = new Point(0, 0);
            pnlCardPedido.Name = "pnlCardPedido";
            pnlCardPedido.Padding = new Padding(2);
            pnlCardPedido.Size = new Size(460, 320);
            pnlCardPedido.TabIndex = 0;
            // 
            // pnlPedido
            // 
            pnlPedido.AutoScroll = true;
            pnlPedido.BackColor = Color.White;
            pnlPedido.BorderStyle = BorderStyle.None;
            pnlPedido.Controls.Add(flpAccionesPedido);
            pnlPedido.Controls.Add(lblTotalPedido);
            pnlPedido.Controls.Add(dgvCarrito);
            pnlPedido.Controls.Add(txtInstrucciones);
            pnlPedido.Controls.Add(dtpFechaHoraDeseada);
            pnlPedido.Controls.Add(lblFechaHoraDeseada);
            pnlPedido.Controls.Add(txtMesa);
            pnlPedido.Controls.Add(lblMesa);
            pnlPedido.Controls.Add(rdoMesa);
            pnlPedido.Controls.Add(rdoRoomService);
            pnlPedido.Controls.Add(cboEstadiaActiva);
            pnlPedido.Controls.Add(lblHuesped);
            pnlPedido.Dock = DockStyle.Fill;
            pnlPedido.Location = new Point(2, 2);
            pnlPedido.Name = "pnlPedido";
            pnlPedido.Padding = new Padding(12);
            pnlPedido.Size = new Size(454, 314);
            pnlPedido.TabIndex = 0;
            // 
            // flpAccionesPedido
            // 
            flpAccionesPedido.AutoSize = true;
            flpAccionesPedido.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpAccionesPedido.BackColor = Color.White;
            flpAccionesPedido.Controls.Add(btnLimpiarCarrito);
            flpAccionesPedido.Controls.Add(btnEnviarPedido);
            flpAccionesPedido.Location = new Point(12, 360);
            flpAccionesPedido.Name = "flpAccionesPedido";
            flpAccionesPedido.Size = new Size(310, 38);
            flpAccionesPedido.TabIndex = 11;
            // 
            // btnLimpiarCarrito
            // 
            btnLimpiarCarrito.BackColor = Color.FromArgb(100, 116, 139);
            btnLimpiarCarrito.FlatAppearance.BorderSize = 0;
            btnLimpiarCarrito.FlatStyle = FlatStyle.Flat;
            btnLimpiarCarrito.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLimpiarCarrito.ForeColor = Color.White;
            btnLimpiarCarrito.Location = new Point(0, 3);
            btnLimpiarCarrito.Margin = new Padding(0, 3, 8, 3);
            btnLimpiarCarrito.Name = "btnLimpiarCarrito";
            btnLimpiarCarrito.Size = new Size(108, 32);
            btnLimpiarCarrito.TabIndex = 0;
            btnLimpiarCarrito.Text = "Vaciar";
            btnLimpiarCarrito.UseVisualStyleBackColor = false;
            btnLimpiarCarrito.Click += btnLimpiarCarrito_Click;
            // 
            // btnEnviarPedido
            // 
            btnEnviarPedido.BackColor = Color.FromArgb(22, 163, 74);
            btnEnviarPedido.FlatAppearance.BorderSize = 0;
            btnEnviarPedido.FlatStyle = FlatStyle.Flat;
            btnEnviarPedido.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEnviarPedido.ForeColor = Color.White;
            btnEnviarPedido.Location = new Point(116, 3);
            btnEnviarPedido.Margin = new Padding(0, 3, 0, 3);
            btnEnviarPedido.Name = "btnEnviarPedido";
            btnEnviarPedido.Size = new Size(186, 32);
            btnEnviarPedido.TabIndex = 1;
            btnEnviarPedido.Text = "Pedir a habitación";
            btnEnviarPedido.UseVisualStyleBackColor = false;
            btnEnviarPedido.Click += btnEnviarPedido_Click;
            // 
            // lblTotalPedido
            // 
            lblTotalPedido.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTotalPedido.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            lblTotalPedido.Location = new Point(12, 336);
            lblTotalPedido.Name = "lblTotalPedido";
            lblTotalPedido.Size = new Size(424, 20);
            lblTotalPedido.TabIndex = 10;
            lblTotalPedido.Text = "Subtotal: ₡0.00 | Recargo: ₡0.00 | Total: ₡0.00";
            // 
            // dgvCarrito
            // 
            dgvCarrito.AllowUserToAddRows = false;
            dgvCarrito.AllowUserToDeleteRows = false;
            dgvCarrito.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvCarrito.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCarrito.BackgroundColor = Color.White;
            dgvCarrito.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCarrito.Location = new Point(12, 214);
            dgvCarrito.MultiSelect = false;
            dgvCarrito.Name = "dgvCarrito";
            dgvCarrito.ReadOnly = true;
            dgvCarrito.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCarrito.Size = new Size(424, 96);
            dgvCarrito.TabIndex = 9;
            dgvCarrito.CellDoubleClick += dgvCarrito_CellDoubleClick;
            // 
            // txtInstrucciones
            // 
            txtInstrucciones.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtInstrucciones.Location = new Point(12, 184);
            txtInstrucciones.MaxLength = 500;
            txtInstrucciones.Name = "txtInstrucciones";
            txtInstrucciones.PlaceholderText = "Instrucciones especiales para cocina";
            txtInstrucciones.Size = new Size(424, 23);
            txtInstrucciones.TabIndex = 8;
            // 
            // dtpFechaHoraDeseada
            // 
            dtpFechaHoraDeseada.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpFechaHoraDeseada.Format = DateTimePickerFormat.Custom;
            dtpFechaHoraDeseada.Location = new Point(128, 153);
            dtpFechaHoraDeseada.Name = "dtpFechaHoraDeseada";
            dtpFechaHoraDeseada.Size = new Size(172, 23);
            dtpFechaHoraDeseada.TabIndex = 7;
            // 
            // lblFechaHoraDeseada
            // 
            lblFechaHoraDeseada.AutoSize = true;
            lblFechaHoraDeseada.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFechaHoraDeseada.Location = new Point(12, 157);
            lblFechaHoraDeseada.Name = "lblFechaHoraDeseada";
            lblFechaHoraDeseada.Size = new Size(106, 15);
            lblFechaHoraDeseada.TabIndex = 6;
            lblFechaHoraDeseada.Text = "Entrega deseada:";
            // 
            // txtMesa
            // 
            txtMesa.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtMesa.Enabled = false;
            txtMesa.Location = new Point(128, 124);
            txtMesa.MaxLength = 20;
            txtMesa.MinimumSize = new Size(100, 23);
            txtMesa.Name = "txtMesa";
            txtMesa.PlaceholderText = "Número de mesa";
            txtMesa.Size = new Size(308, 23);
            txtMesa.TabIndex = 5;
            // 
            // lblMesa
            // 
            lblMesa.AutoSize = true;
            lblMesa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMesa.Location = new Point(12, 128);
            lblMesa.Name = "lblMesa";
            lblMesa.Size = new Size(104, 15);
            lblMesa.TabIndex = 4;
            lblMesa.Text = "Número de mesa:";
            // 
            // rdoMesa
            // 
            rdoMesa.AutoSize = true;
            rdoMesa.Location = new Point(196, 99);
            rdoMesa.Name = "rdoMesa";
            rdoMesa.Size = new Size(138, 19);
            rdoMesa.TabIndex = 3;
            rdoMesa.Text = "Mesa en salón (auto)";
            rdoMesa.UseVisualStyleBackColor = true;
            // 
            // rdoRoomService
            // 
            rdoRoomService.AutoSize = true;
            rdoRoomService.Checked = true;
            rdoRoomService.Location = new Point(12, 99);
            rdoRoomService.Name = "rdoRoomService";
            rdoRoomService.Size = new Size(164, 19);
            rdoRoomService.TabIndex = 2;
            rdoRoomService.TabStop = true;
            rdoRoomService.Text = "A mi habitación (+10%)";
            rdoRoomService.UseVisualStyleBackColor = true;
            rdoRoomService.CheckedChanged += rdoRoomService_CheckedChanged;
            // 
            // cboEstadiaActiva
            // 
            cboEstadiaActiva.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboEstadiaActiva.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEstadiaActiva.FormattingEnabled = true;
            cboEstadiaActiva.Location = new Point(12, 70);
            cboEstadiaActiva.Name = "cboEstadiaActiva";
            cboEstadiaActiva.Size = new Size(424, 23);
            cboEstadiaActiva.TabIndex = 1;
            cboEstadiaActiva.SelectedIndexChanged += cboEstadiaActiva_SelectedIndexChanged;
            // 
            // lblHuesped
            // 
            lblHuesped.AutoSize = true;
            lblHuesped.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            lblHuesped.Location = new Point(12, 48);
            lblHuesped.Name = "lblHuesped";
            lblHuesped.Size = new Size(179, 17);
            lblHuesped.TabIndex = 0;
            lblHuesped.Text = "Huésped con estadía activa:";
            // 
            // pnlComandas
            // 
            pnlComandas.BackColor = Color.White;
            pnlComandas.BorderStyle = BorderStyle.FixedSingle;
            pnlComandas.Controls.Add(dgvComandas);
            pnlComandas.Controls.Add(flpAccionesComandas);
            pnlComandas.Controls.Add(flpFiltrosComandas);
            pnlComandas.Controls.Add(lblComandas);
            pnlComandas.Dock = DockStyle.Fill;
            pnlComandas.Location = new Point(0, 4);
            pnlComandas.Name = "pnlComandas";
            pnlComandas.Padding = new Padding(8);
            pnlComandas.Size = new Size(460, 278);
            pnlComandas.TabIndex = 0;
            // 
            // dgvComandas
            // 
            dgvComandas.AllowUserToAddRows = false;
            dgvComandas.AllowUserToDeleteRows = false;
            dgvComandas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvComandas.BackgroundColor = Color.White;
            dgvComandas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvComandas.Dock = DockStyle.Fill;
            dgvComandas.Location = new Point(8, 128);
            dgvComandas.MultiSelect = false;
            dgvComandas.Name = "dgvComandas";
            dgvComandas.ReadOnly = true;
            dgvComandas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvComandas.Size = new Size(442, 140);
            dgvComandas.TabIndex = 3;
            dgvComandas.CurrentCellChanged += dgvComandas_SelectionChanged;
            dgvComandas.SelectionChanged += dgvComandas_SelectionChanged;
            // 
            // flpAccionesComandas
            // 
            flpAccionesComandas.AutoSize = true;
            flpAccionesComandas.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpAccionesComandas.BackColor = Color.White;
            flpAccionesComandas.Controls.Add(btnCocina);
            flpAccionesComandas.Controls.Add(btnCamino);
            flpAccionesComandas.Controls.Add(btnEntregado);
            flpAccionesComandas.Controls.Add(btnEditarCmd);
            flpAccionesComandas.Controls.Add(btnCancelarCmd);
            flpAccionesComandas.Dock = DockStyle.Top;
            flpAccionesComandas.Location = new Point(8, 84);
            flpAccionesComandas.Name = "flpAccionesComandas";
            flpAccionesComandas.Padding = new Padding(2, 2, 2, 2);
            flpAccionesComandas.Size = new Size(442, 30);
            flpAccionesComandas.TabIndex = 2;
            // 
            // btnCocina
            // 
            btnCocina.BackColor = Color.FromArgb(234, 179, 8);
            btnCocina.FlatAppearance.BorderSize = 0;
            btnCocina.FlatStyle = FlatStyle.Flat;
            btnCocina.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnCocina.ForeColor = Color.Black;
            btnCocina.Location = new Point(4, 3);
            btnCocina.Margin = new Padding(2, 1, 2, 1);
            btnCocina.Name = "btnCocina";
            btnCocina.Size = new Size(70, 24);
            btnCocina.TabIndex = 0;
            btnCocina.Text = "En cocina";
            btnCocina.UseVisualStyleBackColor = false;
            btnCocina.Click += btnCocina_Click;
            // 
            // btnCamino
            // 
            btnCamino.BackColor = Color.FromArgb(37, 99, 235);
            btnCamino.FlatAppearance.BorderSize = 0;
            btnCamino.FlatStyle = FlatStyle.Flat;
            btnCamino.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnCamino.ForeColor = Color.White;
            btnCamino.Location = new Point(78, 3);
            btnCamino.Margin = new Padding(2, 1, 2, 1);
            btnCamino.Name = "btnCamino";
            btnCamino.Size = new Size(72, 24);
            btnCamino.TabIndex = 1;
            btnCamino.Text = "En camino";
            btnCamino.UseVisualStyleBackColor = false;
            btnCamino.Click += btnCamino_Click;
            // 
            // btnEntregado
            // 
            btnEntregado.BackColor = Color.FromArgb(22, 163, 74);
            btnEntregado.FlatAppearance.BorderSize = 0;
            btnEntregado.FlatStyle = FlatStyle.Flat;
            btnEntregado.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnEntregado.ForeColor = Color.White;
            btnEntregado.Location = new Point(154, 3);
            btnEntregado.Margin = new Padding(2, 1, 2, 1);
            btnEntregado.Name = "btnEntregado";
            btnEntregado.Size = new Size(72, 24);
            btnEntregado.TabIndex = 2;
            btnEntregado.Text = "Entregado";
            btnEntregado.UseVisualStyleBackColor = false;
            btnEntregado.Click += btnEntregado_Click;
            // 
            // btnEditarCmd
            // 
            btnEditarCmd.BackColor = Color.FromArgb(200, 157, 84);
            btnEditarCmd.FlatAppearance.BorderSize = 0;
            btnEditarCmd.FlatStyle = FlatStyle.Flat;
            btnEditarCmd.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnEditarCmd.ForeColor = Color.White;
            btnEditarCmd.Location = new Point(230, 3);
            btnEditarCmd.Margin = new Padding(2, 1, 2, 1);
            btnEditarCmd.Name = "btnEditarCmd";
            btnEditarCmd.Size = new Size(56, 24);
            btnEditarCmd.TabIndex = 3;
            btnEditarCmd.Text = "Editar";
            btnEditarCmd.UseVisualStyleBackColor = false;
            btnEditarCmd.Click += btnEditarCmd_Click;
            // 
            // btnCancelarCmd
            // 
            btnCancelarCmd.BackColor = Color.FromArgb(220, 38, 38);
            btnCancelarCmd.FlatAppearance.BorderSize = 0;
            btnCancelarCmd.FlatStyle = FlatStyle.Flat;
            btnCancelarCmd.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnCancelarCmd.ForeColor = Color.White;
            btnCancelarCmd.Location = new Point(290, 3);
            btnCancelarCmd.Margin = new Padding(2, 1, 2, 1);
            btnCancelarCmd.Name = "btnCancelarCmd";
            btnCancelarCmd.Size = new Size(64, 24);
            btnCancelarCmd.TabIndex = 4;
            btnCancelarCmd.Text = "Cancelar";
            btnCancelarCmd.UseVisualStyleBackColor = false;
            btnCancelarCmd.Click += btnCancelarCmd_Click;
            // 
            // flpFiltrosComandas
            // 
            flpFiltrosComandas.AutoSize = true;
            flpFiltrosComandas.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpFiltrosComandas.Controls.Add(lblFiltroEstadoCmd);
            flpFiltrosComandas.Controls.Add(cboFiltroEstadoCmd);
            flpFiltrosComandas.Controls.Add(lblCmdDesde);
            flpFiltrosComandas.Controls.Add(dtpCmdDesde);
            flpFiltrosComandas.Controls.Add(lblCmdHasta);
            flpFiltrosComandas.Controls.Add(dtpCmdHasta);
            flpFiltrosComandas.Controls.Add(lblFiltroHabCmd);
            flpFiltrosComandas.Controls.Add(cboFiltroHabCmd);
            flpFiltrosComandas.Controls.Add(btnFiltrarCmd);
            flpFiltrosComandas.Controls.Add(btnLimpiarCmd);
            flpFiltrosComandas.Dock = DockStyle.Top;
            flpFiltrosComandas.Location = new Point(8, 28);
            flpFiltrosComandas.Name = "flpFiltrosComandas";
            flpFiltrosComandas.Padding = new Padding(6, 4, 6, 4);
            flpFiltrosComandas.Size = new Size(442, 56);
            flpFiltrosComandas.TabIndex = 1;
            // 
            // lblFiltroEstadoCmd
            // 
            lblFiltroEstadoCmd.AutoSize = true;
            lblFiltroEstadoCmd.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblFiltroEstadoCmd.Location = new Point(8, 9);
            lblFiltroEstadoCmd.Margin = new Padding(2, 5, 2, 2);
            lblFiltroEstadoCmd.Name = "lblFiltroEstadoCmd";
            lblFiltroEstadoCmd.Size = new Size(46, 15);
            lblFiltroEstadoCmd.TabIndex = 0;
            lblFiltroEstadoCmd.Text = "Estado:";
            // 
            // cboFiltroEstadoCmd
            // 
            cboFiltroEstadoCmd.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFiltroEstadoCmd.FormattingEnabled = true;
            cboFiltroEstadoCmd.Items.AddRange(new object[] { "Todos", "Recibido", "EnCocina", "EnCamino", "Entregado", "Cancelado" });
            cboFiltroEstadoCmd.Location = new Point(58, 6);
            cboFiltroEstadoCmd.Margin = new Padding(2, 2, 4, 2);
            cboFiltroEstadoCmd.Name = "cboFiltroEstadoCmd";
            cboFiltroEstadoCmd.Size = new Size(88, 23);
            cboFiltroEstadoCmd.TabIndex = 1;
            // 
            // lblCmdDesde
            // 
            lblCmdDesde.AutoSize = true;
            lblCmdDesde.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblCmdDesde.Location = new Point(152, 9);
            lblCmdDesde.Margin = new Padding(2, 5, 2, 2);
            lblCmdDesde.Name = "lblCmdDesde";
            lblCmdDesde.Size = new Size(44, 15);
            lblCmdDesde.TabIndex = 2;
            lblCmdDesde.Text = "Desde:";
            // 
            // dtpCmdDesde
            // 
            dtpCmdDesde.Checked = false;
            dtpCmdDesde.Format = DateTimePickerFormat.Short;
            dtpCmdDesde.Location = new Point(200, 6);
            dtpCmdDesde.Margin = new Padding(2, 2, 4, 2);
            dtpCmdDesde.Name = "dtpCmdDesde";
            dtpCmdDesde.ShowCheckBox = true;
            dtpCmdDesde.Size = new Size(100, 23);
            dtpCmdDesde.TabIndex = 3;
            // 
            // lblCmdHasta
            // 
            lblCmdHasta.AutoSize = true;
            lblCmdHasta.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblCmdHasta.Location = new Point(306, 9);
            lblCmdHasta.Margin = new Padding(2, 5, 2, 2);
            lblCmdHasta.Name = "lblCmdHasta";
            lblCmdHasta.Size = new Size(41, 15);
            lblCmdHasta.TabIndex = 4;
            lblCmdHasta.Text = "Hasta:";
            // 
            // dtpCmdHasta
            // 
            dtpCmdHasta.Checked = false;
            dtpCmdHasta.Format = DateTimePickerFormat.Short;
            dtpCmdHasta.Location = new Point(8, 33);
            dtpCmdHasta.Margin = new Padding(2, 2, 4, 2);
            dtpCmdHasta.Name = "dtpCmdHasta";
            dtpCmdHasta.ShowCheckBox = true;
            dtpCmdHasta.Size = new Size(100, 23);
            dtpCmdHasta.TabIndex = 5;
            // 
            // lblFiltroHabCmd
            // 
            lblFiltroHabCmd.AutoSize = true;
            lblFiltroHabCmd.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblFiltroHabCmd.Location = new Point(114, 36);
            lblFiltroHabCmd.Margin = new Padding(2, 5, 2, 2);
            lblFiltroHabCmd.Name = "lblFiltroHabCmd";
            lblFiltroHabCmd.Size = new Size(68, 15);
            lblFiltroHabCmd.TabIndex = 6;
            lblFiltroHabCmd.Text = "Habitación:";
            // 
            // cboFiltroHabCmd
            // 
            cboFiltroHabCmd.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFiltroHabCmd.FormattingEnabled = true;
            cboFiltroHabCmd.Location = new Point(186, 33);
            cboFiltroHabCmd.Margin = new Padding(2, 2, 4, 2);
            cboFiltroHabCmd.Name = "cboFiltroHabCmd";
            cboFiltroHabCmd.Size = new Size(108, 23);
            cboFiltroHabCmd.TabIndex = 7;
            // 
            // btnFiltrarCmd
            // 
            btnFiltrarCmd.BackColor = Color.FromArgb(31, 53, 46);
            btnFiltrarCmd.FlatAppearance.BorderSize = 0;
            btnFiltrarCmd.FlatStyle = FlatStyle.Flat;
            btnFiltrarCmd.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnFiltrarCmd.ForeColor = Color.White;
            btnFiltrarCmd.Location = new Point(300, 32);
            btnFiltrarCmd.Margin = new Padding(2, 1, 2, 1);
            btnFiltrarCmd.Name = "btnFiltrarCmd";
            btnFiltrarCmd.Size = new Size(62, 24);
            btnFiltrarCmd.TabIndex = 8;
            btnFiltrarCmd.Text = "Filtrar";
            btnFiltrarCmd.UseVisualStyleBackColor = false;
            btnFiltrarCmd.Click += btnFiltrarCmd_Click;
            // 
            // btnLimpiarCmd
            // 
            btnLimpiarCmd.BackColor = Color.FromArgb(100, 116, 139);
            btnLimpiarCmd.FlatAppearance.BorderSize = 0;
            btnLimpiarCmd.FlatStyle = FlatStyle.Flat;
            btnLimpiarCmd.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnLimpiarCmd.ForeColor = Color.White;
            btnLimpiarCmd.Location = new Point(366, 32);
            btnLimpiarCmd.Margin = new Padding(2, 1, 2, 1);
            btnLimpiarCmd.Name = "btnLimpiarCmd";
            btnLimpiarCmd.Size = new Size(64, 24);
            btnLimpiarCmd.TabIndex = 9;
            btnLimpiarCmd.Text = "Limpiar";
            btnLimpiarCmd.UseVisualStyleBackColor = false;
            btnLimpiarCmd.Click += btnLimpiarCmd_Click;
            // 
            // lblComandas
            // 
            lblComandas.Dock = DockStyle.Top;
            lblComandas.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblComandas.Location = new Point(8, 8);
            lblComandas.Name = "lblComandas";
            lblComandas.Padding = new Padding(4, 2, 4, 4);
            lblComandas.Size = new Size(442, 26);
            lblComandas.TabIndex = 0;
            lblComandas.Text = "Comandas activas";
            lblComandas.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // FrmRestauranteHuespedes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 242, 236);
            ClientSize = new Size(1024, 638);
            Controls.Add(splitPrincipal);
            Name = "FrmRestauranteHuespedes";
            Padding = new Padding(12);
            Text = "Restaurante, Room Service y Comandas";
            FormClosed += FrmRestauranteHuespedes_FormClosed;
            Load += FrmRestauranteHuespedes_Load;
            splitPrincipal.Panel1.ResumeLayout(false);
            splitPrincipal.Panel1.PerformLayout();
            splitPrincipal.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitPrincipal).EndInit();
            splitPrincipal.ResumeLayout(false);
            flpFiltroMenu.ResumeLayout(false);
            flpFiltroMenu.PerformLayout();
            splitDerecho.Panel1.ResumeLayout(false);
            splitDerecho.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitDerecho).EndInit();
            splitDerecho.ResumeLayout(false);
            pnlCardPedido.ResumeLayout(false);
            pnlPedido.ResumeLayout(false);
            pnlPedido.PerformLayout();
            flpAccionesPedido.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCarrito).EndInit();
            pnlComandas.ResumeLayout(false);
            pnlComandas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvComandas).EndInit();
            flpAccionesComandas.ResumeLayout(false);
            flpFiltrosComandas.ResumeLayout(false);
            flpFiltrosComandas.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitPrincipal;
        private FlowLayoutPanel flpMenu;
        private FlowLayoutPanel flpFiltroMenu;
        private Label lblCategoria;
        private ComboBox cboCategoria;
        private Label lblBuscarPlatillo;
        private TextBox txtBuscarPlatillo;
        private Button btnActualizarMenu;
        private SplitContainer splitDerecho;
        private Panel pnlCardPedido;
        private Panel pnlPedido;
        private FlowLayoutPanel flpAccionesPedido;
        private Button btnLimpiarCarrito;
        private Button btnEnviarPedido;
        private Label lblTotalPedido;
        private DataGridView dgvCarrito;
        private TextBox txtInstrucciones;
        private DateTimePicker dtpFechaHoraDeseada;
        private Label lblFechaHoraDeseada;
        private TextBox txtMesa;
        private Label lblMesa;
        private RadioButton rdoMesa;
        private RadioButton rdoRoomService;
        private ComboBox cboEstadiaActiva;
        private Label lblHuesped;
        private Panel pnlComandas;
        private DataGridView dgvComandas;
        private FlowLayoutPanel flpAccionesComandas;
        private Button btnCocina;
        private Button btnCamino;
        private Button btnEntregado;
        private Button btnEditarCmd;
        private Button btnCancelarCmd;
        private FlowLayoutPanel flpFiltrosComandas;
        private Label lblFiltroEstadoCmd;
        private ComboBox cboFiltroEstadoCmd;
        private Label lblCmdDesde;
        private DateTimePicker dtpCmdDesde;
        private Label lblCmdHasta;
        private DateTimePicker dtpCmdHasta;
        private Label lblFiltroHabCmd;
        private ComboBox cboFiltroHabCmd;
        private Button btnFiltrarCmd;
        private Button btnLimpiarCmd;
        private Label lblComandas;
    }
}
