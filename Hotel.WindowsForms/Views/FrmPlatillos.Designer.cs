namespace Hotel.WindowsForms.Views
{
    partial class FrmPlatillos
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
            tabCatalogo = new TabControl();
            tabPlatillos = new TabPage();
            splitPlatillos = new SplitContainer();
            dgvPlatillos = new DataGridView();
            pnlCardPlatillo = new Panel();
            pnlFormPlatillo = new Panel();
            flpAccionesPlatillo = new FlowLayoutPanel();
            btnNuevo = new Button();
            btnGuardar = new Button();
            btnDesactivar = new Button();
            chkActivo = new CheckBox();
            chkDisponible = new CheckBox();
            txtImagenUrl = new TextBox();
            numTiempo = new NumericUpDown();
            numPrecio = new NumericUpDown();
            txtDescripcion = new TextBox();
            txtNombre = new TextBox();
            cboCategoria = new ComboBox();
            lblImagenUrl = new Label();
            lblTiempo = new Label();
            lblPrecio = new Label();
            lblDescripcion = new Label();
            lblNombre = new Label();
            lblCategoria = new Label();
            lblTituloPlatillo = new Label();
            tabCategorias = new TabPage();
            splitCategorias = new SplitContainer();
            dgvCategorias = new DataGridView();
            pnlCardCategoria = new Panel();
            pnlFormCategoria = new Panel();
            flpAccionesCategoria = new FlowLayoutPanel();
            btnNuevaCategoria = new Button();
            btnGuardarCategoria = new Button();
            btnDesactivarCategoria = new Button();
            chkCatActivo = new CheckBox();
            txtCatDesc = new TextBox();
            txtCatNombre = new TextBox();
            lblCatDesc = new Label();
            lblCatNombre = new Label();
            lblTituloCategoria = new Label();
            tabCatalogo.SuspendLayout();
            tabPlatillos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitPlatillos).BeginInit();
            splitPlatillos.Panel1.SuspendLayout();
            splitPlatillos.Panel2.SuspendLayout();
            splitPlatillos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPlatillos).BeginInit();
            pnlCardPlatillo.SuspendLayout();
            pnlFormPlatillo.SuspendLayout();
            flpAccionesPlatillo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numTiempo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPrecio).BeginInit();
            tabCategorias.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitCategorias).BeginInit();
            splitCategorias.Panel1.SuspendLayout();
            splitCategorias.Panel2.SuspendLayout();
            splitCategorias.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategorias).BeginInit();
            pnlCardCategoria.SuspendLayout();
            pnlFormCategoria.SuspendLayout();
            flpAccionesCategoria.SuspendLayout();
            SuspendLayout();
            // 
            // tabCatalogo
            // 
            tabCatalogo.Controls.Add(tabPlatillos);
            tabCatalogo.Controls.Add(tabCategorias);
            tabCatalogo.Dock = DockStyle.Fill;
            tabCatalogo.Location = new Point(14, 12);
            tabCatalogo.Name = "tabCatalogo";
            tabCatalogo.SelectedIndex = 0;
            tabCatalogo.Size = new Size(996, 612);
            tabCatalogo.TabIndex = 0;
            // 
            // tabPlatillos
            // 
            tabPlatillos.Controls.Add(splitPlatillos);
            tabPlatillos.Location = new Point(4, 24);
            tabPlatillos.Name = "tabPlatillos";
            tabPlatillos.Padding = new Padding(6);
            tabPlatillos.Size = new Size(988, 584);
            tabPlatillos.TabIndex = 0;
            tabPlatillos.Text = "Platillos";
            // 
            // splitPlatillos
            // 
            splitPlatillos.BackColor = Color.FromArgb(245, 242, 236);
            splitPlatillos.Dock = DockStyle.Fill;
            splitPlatillos.Location = new Point(6, 6);
            splitPlatillos.Name = "splitPlatillos";
            // 
            // splitPlatillos.Panel1
            // 
            splitPlatillos.Panel1.Controls.Add(dgvPlatillos);
            splitPlatillos.Panel1.Padding = new Padding(0, 0, 4, 0);
            // 
            // splitPlatillos.Panel2
            // 
            splitPlatillos.Panel2.Controls.Add(pnlCardPlatillo);
            splitPlatillos.Panel2.Padding = new Padding(4, 0, 0, 0);
            splitPlatillos.Size = new Size(976, 572);
            splitPlatillos.SplitterDistance = 588;
            splitPlatillos.SplitterWidth = 8;
            splitPlatillos.TabIndex = 0;
            // 
            // dgvPlatillos
            // 
            dgvPlatillos.AllowUserToAddRows = false;
            dgvPlatillos.AllowUserToDeleteRows = false;
            dgvPlatillos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPlatillos.BackgroundColor = Color.White;
            dgvPlatillos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPlatillos.Dock = DockStyle.Fill;
            dgvPlatillos.Location = new Point(0, 0);
            dgvPlatillos.MultiSelect = false;
            dgvPlatillos.Name = "dgvPlatillos";
            dgvPlatillos.ReadOnly = true;
            dgvPlatillos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPlatillos.Size = new Size(584, 572);
            dgvPlatillos.TabIndex = 0;
            dgvPlatillos.CellClick += dgvPlatillos_CellClick;
            dgvPlatillos.SelectionChanged += dgvPlatillos_SelectionChanged;
            // 
            // pnlCardPlatillo
            // 
            pnlCardPlatillo.BackColor = Color.White;
            pnlCardPlatillo.BorderStyle = BorderStyle.FixedSingle;
            pnlCardPlatillo.Controls.Add(pnlFormPlatillo);
            pnlCardPlatillo.Dock = DockStyle.Fill;
            pnlCardPlatillo.Location = new Point(4, 0);
            pnlCardPlatillo.Name = "pnlCardPlatillo";
            pnlCardPlatillo.Padding = new Padding(2);
            pnlCardPlatillo.Size = new Size(376, 572);
            pnlCardPlatillo.TabIndex = 0;
            // 
            // pnlFormPlatillo
            // 
            pnlFormPlatillo.AutoScroll = true;
            pnlFormPlatillo.BackColor = Color.White;
            pnlFormPlatillo.BorderStyle = BorderStyle.None;
            pnlFormPlatillo.Controls.Add(flpAccionesPlatillo);
            pnlFormPlatillo.Controls.Add(chkActivo);
            pnlFormPlatillo.Controls.Add(chkDisponible);
            pnlFormPlatillo.Controls.Add(txtImagenUrl);
            pnlFormPlatillo.Controls.Add(numTiempo);
            pnlFormPlatillo.Controls.Add(numPrecio);
            pnlFormPlatillo.Controls.Add(txtDescripcion);
            pnlFormPlatillo.Controls.Add(txtNombre);
            pnlFormPlatillo.Controls.Add(cboCategoria);
            pnlFormPlatillo.Controls.Add(lblImagenUrl);
            pnlFormPlatillo.Controls.Add(lblTiempo);
            pnlFormPlatillo.Controls.Add(lblPrecio);
            pnlFormPlatillo.Controls.Add(lblDescripcion);
            pnlFormPlatillo.Controls.Add(lblNombre);
            pnlFormPlatillo.Controls.Add(lblCategoria);
            pnlFormPlatillo.Controls.Add(lblTituloPlatillo);
            pnlFormPlatillo.Dock = DockStyle.Fill;
            pnlFormPlatillo.Location = new Point(2, 2);
            pnlFormPlatillo.Name = "pnlFormPlatillo";
            pnlFormPlatillo.Padding = new Padding(14);
            pnlFormPlatillo.Size = new Size(370, 566);
            pnlFormPlatillo.TabIndex = 0;
            // 
            // flpAccionesPlatillo
            // 
            flpAccionesPlatillo.AutoSize = true;
            flpAccionesPlatillo.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpAccionesPlatillo.BackColor = Color.White;
            flpAccionesPlatillo.Controls.Add(btnNuevo);
            flpAccionesPlatillo.Controls.Add(btnGuardar);
            flpAccionesPlatillo.Controls.Add(btnDesactivar);
            flpAccionesPlatillo.Location = new Point(14, 386);
            flpAccionesPlatillo.Name = "flpAccionesPlatillo";
            flpAccionesPlatillo.Size = new Size(342, 40);
            flpAccionesPlatillo.TabIndex = 15;
            // 
            // btnNuevo
            // 
            btnNuevo.BackColor = Color.FromArgb(100, 116, 139);
            btnNuevo.FlatAppearance.BorderSize = 0;
            btnNuevo.FlatStyle = FlatStyle.Flat;
            btnNuevo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNuevo.ForeColor = Color.White;
            btnNuevo.Location = new Point(0, 3);
            btnNuevo.Margin = new Padding(0, 3, 6, 3);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(88, 34);
            btnNuevo.TabIndex = 0;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = false;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(22, 163, 74);
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(94, 3);
            btnGuardar.Margin = new Padding(0, 3, 6, 3);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(134, 34);
            btnGuardar.TabIndex = 1;
            btnGuardar.Text = "Guardar platillo";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnDesactivar
            // 
            btnDesactivar.BackColor = Color.FromArgb(220, 38, 38);
            btnDesactivar.FlatAppearance.BorderSize = 0;
            btnDesactivar.FlatStyle = FlatStyle.Flat;
            btnDesactivar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDesactivar.ForeColor = Color.White;
            btnDesactivar.Location = new Point(234, 3);
            btnDesactivar.Margin = new Padding(0, 3, 0, 3);
            btnDesactivar.Name = "btnDesactivar";
            btnDesactivar.Size = new Size(102, 34);
            btnDesactivar.TabIndex = 2;
            btnDesactivar.Text = "Desactivar";
            btnDesactivar.UseVisualStyleBackColor = false;
            btnDesactivar.Click += btnDesactivar_Click;
            // 
            // chkActivo
            // 
            chkActivo.AutoSize = true;
            chkActivo.Checked = true;
            chkActivo.CheckState = CheckState.Checked;
            chkActivo.Location = new Point(136, 346);
            chkActivo.Name = "chkActivo";
            chkActivo.Size = new Size(165, 19);
            chkActivo.TabIndex = 14;
            chkActivo.Text = "Platillo activo en catálogo";
            chkActivo.UseVisualStyleBackColor = true;
            // 
            // chkDisponible
            // 
            chkDisponible.AutoSize = true;
            chkDisponible.Checked = true;
            chkDisponible.CheckState = CheckState.Checked;
            chkDisponible.Location = new Point(136, 318);
            chkDisponible.Name = "chkDisponible";
            chkDisponible.Size = new Size(161, 19);
            chkDisponible.TabIndex = 13;
            chkDisponible.Text = "Disponible para pedidos";
            chkDisponible.UseVisualStyleBackColor = true;
            // 
            // txtImagenUrl
            // 
            txtImagenUrl.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtImagenUrl.Location = new Point(136, 280);
            txtImagenUrl.MaxLength = 300;
            txtImagenUrl.Name = "txtImagenUrl";
            txtImagenUrl.PlaceholderText = "https://... (opcional)";
            txtImagenUrl.Size = new Size(216, 23);
            txtImagenUrl.TabIndex = 12;
            // 
            // numTiempo
            // 
            numTiempo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            numTiempo.Location = new Point(136, 242);
            numTiempo.Maximum = new decimal(new int[] { 480, 0, 0, 0 });
            numTiempo.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numTiempo.Name = "numTiempo";
            numTiempo.Size = new Size(216, 23);
            numTiempo.TabIndex = 11;
            numTiempo.Value = new decimal(new int[] { 15, 0, 0, 0 });
            // 
            // numPrecio
            // 
            numPrecio.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            numPrecio.DecimalPlaces = 2;
            numPrecio.Location = new Point(136, 204);
            numPrecio.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numPrecio.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            numPrecio.Name = "numPrecio";
            numPrecio.Size = new Size(216, 23);
            numPrecio.TabIndex = 10;
            numPrecio.Value = new decimal(new int[] { 12, 0, 0, 0 });
            // 
            // txtDescripcion
            // 
            txtDescripcion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDescripcion.Location = new Point(136, 124);
            txtDescripcion.MaxLength = 350;
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.ScrollBars = ScrollBars.Vertical;
            txtDescripcion.Size = new Size(216, 68);
            txtDescripcion.TabIndex = 9;
            // 
            // txtNombre
            // 
            txtNombre.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtNombre.Location = new Point(136, 86);
            txtNombre.MaxLength = 120;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(216, 23);
            txtNombre.TabIndex = 8;
            // 
            // cboCategoria
            // 
            cboCategoria.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategoria.FormattingEnabled = true;
            cboCategoria.Location = new Point(136, 48);
            cboCategoria.Name = "cboCategoria";
            cboCategoria.Size = new Size(216, 23);
            cboCategoria.TabIndex = 7;
            // 
            // lblImagenUrl
            // 
            lblImagenUrl.AutoSize = true;
            lblImagenUrl.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblImagenUrl.Location = new Point(14, 283);
            lblImagenUrl.Name = "lblImagenUrl";
            lblImagenUrl.Size = new Size(94, 15);
            lblImagenUrl.TabIndex = 6;
            lblImagenUrl.Text = "URL de imagen:";
            // 
            // lblTiempo
            // 
            lblTiempo.AutoSize = true;
            lblTiempo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTiempo.Location = new Point(14, 244);
            lblTiempo.Name = "lblTiempo";
            lblTiempo.Size = new Size(112, 15);
            lblTiempo.TabIndex = 5;
            lblTiempo.Text = "Preparación (min):";
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPrecio.Location = new Point(14, 206);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(63, 15);
            lblPrecio.TabIndex = 4;
            lblPrecio.Text = "Precio ($):";
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDescripcion.Location = new Point(14, 127);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(76, 15);
            lblDescripcion.TabIndex = 3;
            lblDescripcion.Text = "Descripción:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNombre.Location = new Point(14, 89);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(58, 15);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "Nombre:";
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCategoria.Location = new Point(14, 51);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(66, 15);
            lblCategoria.TabIndex = 1;
            lblCategoria.Text = "Categoría:";
            // 
            // lblTituloPlatillo
            // 
            lblTituloPlatillo.AutoSize = true;
            lblTituloPlatillo.Font = new Font("Georgia", 11.5F);
            lblTituloPlatillo.Location = new Point(14, 14);
            lblTituloPlatillo.Name = "lblTituloPlatillo";
            lblTituloPlatillo.Size = new Size(109, 19);
            lblTituloPlatillo.TabIndex = 0;
            lblTituloPlatillo.Text = "Nuevo platillo";
            // 
            // tabCategorias
            // 
            tabCategorias.Controls.Add(splitCategorias);
            tabCategorias.Location = new Point(4, 24);
            tabCategorias.Name = "tabCategorias";
            tabCategorias.Padding = new Padding(6);
            tabCategorias.Size = new Size(988, 584);
            tabCategorias.TabIndex = 1;
            tabCategorias.Text = "Categorías";
            // 
            // splitCategorias
            // 
            splitCategorias.BackColor = Color.FromArgb(245, 242, 236);
            splitCategorias.Dock = DockStyle.Fill;
            splitCategorias.Location = new Point(6, 6);
            splitCategorias.Name = "splitCategorias";
            // 
            // splitCategorias.Panel1
            // 
            splitCategorias.Panel1.Controls.Add(dgvCategorias);
            splitCategorias.Panel1.Padding = new Padding(0, 0, 4, 0);
            // 
            // splitCategorias.Panel2
            // 
            splitCategorias.Panel2.Controls.Add(pnlCardCategoria);
            splitCategorias.Panel2.Padding = new Padding(4, 0, 0, 0);
            splitCategorias.Size = new Size(976, 572);
            splitCategorias.SplitterDistance = 588;
            splitCategorias.SplitterWidth = 8;
            splitCategorias.TabIndex = 0;
            // 
            // dgvCategorias
            // 
            dgvCategorias.AllowUserToAddRows = false;
            dgvCategorias.AllowUserToDeleteRows = false;
            dgvCategorias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategorias.BackgroundColor = Color.White;
            dgvCategorias.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCategorias.Dock = DockStyle.Fill;
            dgvCategorias.Location = new Point(0, 0);
            dgvCategorias.MultiSelect = false;
            dgvCategorias.Name = "dgvCategorias";
            dgvCategorias.ReadOnly = true;
            dgvCategorias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategorias.Size = new Size(584, 572);
            dgvCategorias.TabIndex = 0;
            dgvCategorias.CellClick += dgvCategorias_CellClick;
            dgvCategorias.SelectionChanged += dgvCategorias_SelectionChanged;
            // 
            // pnlCardCategoria
            // 
            pnlCardCategoria.BackColor = Color.White;
            pnlCardCategoria.BorderStyle = BorderStyle.FixedSingle;
            pnlCardCategoria.Controls.Add(pnlFormCategoria);
            pnlCardCategoria.Dock = DockStyle.Fill;
            pnlCardCategoria.Location = new Point(4, 0);
            pnlCardCategoria.Name = "pnlCardCategoria";
            pnlCardCategoria.Padding = new Padding(2);
            pnlCardCategoria.Size = new Size(376, 572);
            pnlCardCategoria.TabIndex = 0;
            // 
            // pnlFormCategoria
            // 
            pnlFormCategoria.AutoScroll = true;
            pnlFormCategoria.BackColor = Color.White;
            pnlFormCategoria.BorderStyle = BorderStyle.None;
            pnlFormCategoria.Controls.Add(flpAccionesCategoria);
            pnlFormCategoria.Controls.Add(chkCatActivo);
            pnlFormCategoria.Controls.Add(txtCatDesc);
            pnlFormCategoria.Controls.Add(txtCatNombre);
            pnlFormCategoria.Controls.Add(lblCatDesc);
            pnlFormCategoria.Controls.Add(lblCatNombre);
            pnlFormCategoria.Controls.Add(lblTituloCategoria);
            pnlFormCategoria.Dock = DockStyle.Fill;
            pnlFormCategoria.Location = new Point(2, 2);
            pnlFormCategoria.Name = "pnlFormCategoria";
            pnlFormCategoria.Padding = new Padding(14);
            pnlFormCategoria.Size = new Size(370, 566);
            pnlFormCategoria.TabIndex = 0;
            // 
            // flpAccionesCategoria
            // 
            flpAccionesCategoria.AutoSize = true;
            flpAccionesCategoria.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpAccionesCategoria.BackColor = Color.White;
            flpAccionesCategoria.Controls.Add(btnNuevaCategoria);
            flpAccionesCategoria.Controls.Add(btnGuardarCategoria);
            flpAccionesCategoria.Controls.Add(btnDesactivarCategoria);
            flpAccionesCategoria.Location = new Point(14, 226);
            flpAccionesCategoria.Name = "flpAccionesCategoria";
            flpAccionesCategoria.Size = new Size(342, 82);
            flpAccionesCategoria.TabIndex = 6;
            // 
            // btnNuevaCategoria
            // 
            btnNuevaCategoria.BackColor = Color.FromArgb(100, 116, 139);
            btnNuevaCategoria.FlatAppearance.BorderSize = 0;
            btnNuevaCategoria.FlatStyle = FlatStyle.Flat;
            btnNuevaCategoria.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNuevaCategoria.ForeColor = Color.White;
            btnNuevaCategoria.Location = new Point(0, 3);
            btnNuevaCategoria.Margin = new Padding(0, 3, 6, 3);
            btnNuevaCategoria.Name = "btnNuevaCategoria";
            btnNuevaCategoria.Size = new Size(126, 34);
            btnNuevaCategoria.TabIndex = 0;
            btnNuevaCategoria.Text = "Nueva categoría";
            btnNuevaCategoria.UseVisualStyleBackColor = false;
            btnNuevaCategoria.Click += btnNuevaCategoria_Click;
            // 
            // btnGuardarCategoria
            // 
            btnGuardarCategoria.BackColor = Color.FromArgb(22, 163, 74);
            btnGuardarCategoria.FlatAppearance.BorderSize = 0;
            btnGuardarCategoria.FlatStyle = FlatStyle.Flat;
            btnGuardarCategoria.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGuardarCategoria.ForeColor = Color.White;
            btnGuardarCategoria.Location = new Point(132, 3);
            btnGuardarCategoria.Margin = new Padding(0, 3, 6, 3);
            btnGuardarCategoria.Name = "btnGuardarCategoria";
            btnGuardarCategoria.Size = new Size(138, 34);
            btnGuardarCategoria.TabIndex = 1;
            btnGuardarCategoria.Text = "Guardar categoría";
            btnGuardarCategoria.UseVisualStyleBackColor = false;
            btnGuardarCategoria.Click += btnGuardarCategoria_Click;
            // 
            // btnDesactivarCategoria
            // 
            btnDesactivarCategoria.BackColor = Color.FromArgb(220, 38, 38);
            btnDesactivarCategoria.FlatAppearance.BorderSize = 0;
            btnDesactivarCategoria.FlatStyle = FlatStyle.Flat;
            btnDesactivarCategoria.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDesactivarCategoria.ForeColor = Color.White;
            btnDesactivarCategoria.Location = new Point(0, 43);
            btnDesactivarCategoria.Margin = new Padding(0, 3, 0, 3);
            btnDesactivarCategoria.Name = "btnDesactivarCategoria";
            btnDesactivarCategoria.Size = new Size(154, 34);
            btnDesactivarCategoria.TabIndex = 2;
            btnDesactivarCategoria.Text = "Desactivar categoría";
            btnDesactivarCategoria.UseVisualStyleBackColor = false;
            btnDesactivarCategoria.Click += btnDesactivarCategoria_Click;
            // 
            // chkCatActivo
            // 
            chkCatActivo.AutoSize = true;
            chkCatActivo.Checked = true;
            chkCatActivo.CheckState = CheckState.Checked;
            chkCatActivo.Location = new Point(118, 186);
            chkCatActivo.Name = "chkCatActivo";
            chkCatActivo.Size = new Size(116, 19);
            chkCatActivo.TabIndex = 5;
            chkCatActivo.Text = "Categoría activa";
            chkCatActivo.UseVisualStyleBackColor = true;
            // 
            // txtCatDesc
            // 
            txtCatDesc.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtCatDesc.Location = new Point(118, 88);
            txtCatDesc.MaxLength = 250;
            txtCatDesc.Multiline = true;
            txtCatDesc.Name = "txtCatDesc";
            txtCatDesc.ScrollBars = ScrollBars.Vertical;
            txtCatDesc.Size = new Size(234, 84);
            txtCatDesc.TabIndex = 4;
            // 
            // txtCatNombre
            // 
            txtCatNombre.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtCatNombre.Location = new Point(118, 50);
            txtCatNombre.MaxLength = 80;
            txtCatNombre.Name = "txtCatNombre";
            txtCatNombre.Size = new Size(234, 23);
            txtCatNombre.TabIndex = 3;
            // 
            // lblCatDesc
            // 
            lblCatDesc.AutoSize = true;
            lblCatDesc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCatDesc.Location = new Point(14, 91);
            lblCatDesc.Name = "lblCatDesc";
            lblCatDesc.Size = new Size(76, 15);
            lblCatDesc.TabIndex = 2;
            lblCatDesc.Text = "Descripción:";
            // 
            // lblCatNombre
            // 
            lblCatNombre.AutoSize = true;
            lblCatNombre.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCatNombre.Location = new Point(14, 53);
            lblCatNombre.Name = "lblCatNombre";
            lblCatNombre.Size = new Size(58, 15);
            lblCatNombre.TabIndex = 1;
            lblCatNombre.Text = "Nombre:";
            // 
            // lblTituloCategoria
            // 
            lblTituloCategoria.AutoSize = true;
            lblTituloCategoria.Font = new Font("Georgia", 11.5F);
            lblTituloCategoria.Location = new Point(14, 14);
            lblTituloCategoria.Name = "lblTituloCategoria";
            lblTituloCategoria.Size = new Size(124, 19);
            lblTituloCategoria.TabIndex = 0;
            lblTituloCategoria.Text = "Nueva categoría";
            // 
            // FrmPlatillos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 242, 236);
            ClientSize = new Size(1024, 638);
            Controls.Add(tabCatalogo);
            Name = "FrmPlatillos";
            Padding = new Padding(14, 12, 14, 14);
            Text = "Mantenimiento de Categorías y Platillos";
            Load += FrmPlatillos_Load;
            tabCatalogo.ResumeLayout(false);
            tabPlatillos.ResumeLayout(false);
            splitPlatillos.Panel1.ResumeLayout(false);
            splitPlatillos.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitPlatillos).EndInit();
            splitPlatillos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPlatillos).EndInit();
            pnlCardPlatillo.ResumeLayout(false);
            pnlFormPlatillo.ResumeLayout(false);
            pnlFormPlatillo.PerformLayout();
            flpAccionesPlatillo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numTiempo).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPrecio).EndInit();
            tabCategorias.ResumeLayout(false);
            splitCategorias.Panel1.ResumeLayout(false);
            splitCategorias.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitCategorias).EndInit();
            splitCategorias.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCategorias).EndInit();
            pnlCardCategoria.ResumeLayout(false);
            pnlFormCategoria.ResumeLayout(false);
            pnlFormCategoria.PerformLayout();
            flpAccionesCategoria.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabCatalogo;
        private TabPage tabPlatillos;
        private SplitContainer splitPlatillos;
        private DataGridView dgvPlatillos;
        private Panel pnlCardPlatillo;
        private Panel pnlFormPlatillo;
        private FlowLayoutPanel flpAccionesPlatillo;
        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnDesactivar;
        private CheckBox chkActivo;
        private CheckBox chkDisponible;
        private TextBox txtImagenUrl;
        private NumericUpDown numTiempo;
        private NumericUpDown numPrecio;
        private TextBox txtDescripcion;
        private TextBox txtNombre;
        private ComboBox cboCategoria;
        private Label lblImagenUrl;
        private Label lblTiempo;
        private Label lblPrecio;
        private Label lblDescripcion;
        private Label lblNombre;
        private Label lblCategoria;
        private Label lblTituloPlatillo;
        private TabPage tabCategorias;
        private SplitContainer splitCategorias;
        private DataGridView dgvCategorias;
        private Panel pnlCardCategoria;
        private Panel pnlFormCategoria;
        private FlowLayoutPanel flpAccionesCategoria;
        private Button btnNuevaCategoria;
        private Button btnGuardarCategoria;
        private Button btnDesactivarCategoria;
        private CheckBox chkCatActivo;
        private TextBox txtCatDesc;
        private TextBox txtCatNombre;
        private Label lblCatDesc;
        private Label lblCatNombre;
        private Label lblTituloCategoria;
    }
}
