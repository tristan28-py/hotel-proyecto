namespace Hotel.WindowsForms.Views
{
    partial class FrmTipoHabitacion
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
            lblTitulo = new Label();
            splitPrincipal = new SplitContainer();
            pnlListado = new Panel();
            dgvTipos = new DataGridView();
            pnlCardFormulario = new Panel();
            pnlFormulario = new Panel();
            btnEliminar = new Button();
            btnGuardar = new Button();
            btnNuevo = new Button();
            numPrecio = new NumericUpDown();
            numNinos = new NumericUpDown();
            numAdultos = new NumericUpDown();
            txtDescripcion = new TextBox();
            txtNombre = new TextBox();
            lblPrecio = new Label();
            lblNinos = new Label();
            lblAdultos = new Label();
            lblDescripcion = new Label();
            lblNombre = new Label();
            lblSubtitulo = new Label();
            pnlEncabezado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitPrincipal).BeginInit();
            splitPrincipal.Panel1.SuspendLayout();
            splitPrincipal.Panel2.SuspendLayout();
            splitPrincipal.SuspendLayout();
            pnlListado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTipos).BeginInit();
            pnlCardFormulario.SuspendLayout();
            pnlFormulario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numPrecio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numNinos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numAdultos).BeginInit();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.Transparent;
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Location = new Point(14, 12);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(996, 40);
            pnlEncabezado.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Georgia", 15.5F);
            lblTitulo.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitulo.Location = new Point(0, 5);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(300, 26);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Catálogo de tipos de habitación";
            // 
            // splitPrincipal
            // 
            splitPrincipal.BackColor = Color.FromArgb(245, 242, 236);
            splitPrincipal.Dock = DockStyle.Fill;
            splitPrincipal.Location = new Point(14, 52);
            splitPrincipal.Name = "splitPrincipal";
            // 
            // splitPrincipal.Panel1
            // 
            splitPrincipal.Panel1.Controls.Add(pnlListado);
            splitPrincipal.Panel1.Padding = new Padding(0, 6, 4, 0);
            // 
            // splitPrincipal.Panel2
            // 
            splitPrincipal.Panel2.Controls.Add(pnlCardFormulario);
            splitPrincipal.Panel2.Padding = new Padding(4, 6, 0, 0);
            splitPrincipal.Size = new Size(996, 564);
            splitPrincipal.SplitterDistance = 604;
            splitPrincipal.SplitterWidth = 8;
            splitPrincipal.TabIndex = 1;
            // 
            // pnlListado
            // 
            pnlListado.BackColor = Color.White;
            pnlListado.BorderStyle = BorderStyle.FixedSingle;
            pnlListado.Controls.Add(dgvTipos);
            pnlListado.Dock = DockStyle.Fill;
            pnlListado.Location = new Point(0, 6);
            pnlListado.Name = "pnlListado";
            pnlListado.Padding = new Padding(8);
            pnlListado.Size = new Size(600, 558);
            pnlListado.TabIndex = 0;
            // 
            // dgvTipos
            // 
            dgvTipos.AllowUserToAddRows = false;
            dgvTipos.AllowUserToDeleteRows = false;
            dgvTipos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTipos.BackgroundColor = Color.White;
            dgvTipos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTipos.Dock = DockStyle.Fill;
            dgvTipos.Location = new Point(8, 8);
            dgvTipos.MultiSelect = false;
            dgvTipos.Name = "dgvTipos";
            dgvTipos.ReadOnly = true;
            dgvTipos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTipos.Size = new Size(582, 540);
            dgvTipos.TabIndex = 0;
            dgvTipos.CellClick += dgvTipos_CellClick;
            // 
            // pnlCardFormulario
            // 
            pnlCardFormulario.BackColor = Color.White;
            pnlCardFormulario.BorderStyle = BorderStyle.FixedSingle;
            pnlCardFormulario.Controls.Add(pnlFormulario);
            pnlCardFormulario.Dock = DockStyle.Fill;
            pnlCardFormulario.Location = new Point(4, 6);
            pnlCardFormulario.Name = "pnlCardFormulario";
            pnlCardFormulario.Padding = new Padding(2);
            pnlCardFormulario.Size = new Size(380, 558);
            pnlCardFormulario.TabIndex = 0;
            // 
            // pnlFormulario
            // 
            pnlFormulario.AutoScroll = true;
            pnlFormulario.AutoScrollMinSize = new Size(334, 368);
            pnlFormulario.BackColor = Color.White;
            pnlFormulario.BorderStyle = BorderStyle.None;
            pnlFormulario.Controls.Add(btnEliminar);
            pnlFormulario.Controls.Add(btnGuardar);
            pnlFormulario.Controls.Add(btnNuevo);
            pnlFormulario.Controls.Add(numPrecio);
            pnlFormulario.Controls.Add(numNinos);
            pnlFormulario.Controls.Add(numAdultos);
            pnlFormulario.Controls.Add(txtDescripcion);
            pnlFormulario.Controls.Add(txtNombre);
            pnlFormulario.Controls.Add(lblPrecio);
            pnlFormulario.Controls.Add(lblNinos);
            pnlFormulario.Controls.Add(lblAdultos);
            pnlFormulario.Controls.Add(lblDescripcion);
            pnlFormulario.Controls.Add(lblNombre);
            pnlFormulario.Controls.Add(lblSubtitulo);
            pnlFormulario.Dock = DockStyle.Fill;
            pnlFormulario.Location = new Point(2, 2);
            pnlFormulario.Name = "pnlFormulario";
            pnlFormulario.Padding = new Padding(10);
            pnlFormulario.Size = new Size(374, 552);
            pnlFormulario.TabIndex = 0;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(220, 38, 38);
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(236, 315);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(96, 34);
            btnEliminar.TabIndex = 13;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(37, 99, 235);
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(120, 315);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(108, 34);
            btnGuardar.TabIndex = 12;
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
            btnNuevo.Location = new Point(16, 315);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(96, 34);
            btnNuevo.TabIndex = 11;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = false;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // numPrecio
            // 
            numPrecio.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            numPrecio.DecimalPlaces = 2;
            numPrecio.Location = new Point(140, 262);
            numPrecio.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            numPrecio.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numPrecio.Name = "numPrecio";
            numPrecio.Size = new Size(206, 23);
            numPrecio.TabIndex = 10;
            numPrecio.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // numNinos
            // 
            numNinos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            numNinos.Location = new Point(140, 224);
            numNinos.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            numNinos.Name = "numNinos";
            numNinos.Size = new Size(206, 23);
            numNinos.TabIndex = 9;
            // 
            // numAdultos
            // 
            numAdultos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            numAdultos.Location = new Point(140, 186);
            numAdultos.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            numAdultos.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numAdultos.Name = "numAdultos";
            numAdultos.Size = new Size(206, 23);
            numAdultos.TabIndex = 8;
            numAdultos.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // txtDescripcion
            // 
            txtDescripcion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDescripcion.Location = new Point(140, 102);
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(206, 68);
            txtDescripcion.TabIndex = 7;
            // 
            // txtNombre
            // 
            txtNombre.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtNombre.Location = new Point(140, 64);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(206, 23);
            txtNombre.TabIndex = 6;
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPrecio.Location = new Point(20, 264);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(100, 17);
            lblPrecio.TabIndex = 5;
            lblPrecio.Text = "Precio / noche:";
            // 
            // lblNinos
            // 
            lblNinos.AutoSize = true;
            lblNinos.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblNinos.Location = new Point(20, 226);
            lblNinos.Name = "lblNinos";
            lblNinos.Size = new Size(78, 17);
            lblNinos.TabIndex = 4;
            lblNinos.Text = "Cap. niños:";
            // 
            // lblAdultos
            // 
            lblAdultos.AutoSize = true;
            lblAdultos.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblAdultos.Location = new Point(20, 188);
            lblAdultos.Name = "lblAdultos";
            lblAdultos.Size = new Size(88, 17);
            lblAdultos.TabIndex = 3;
            lblAdultos.Text = "Cap. adultos:";
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDescripcion.Location = new Point(20, 105);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(84, 17);
            lblDescripcion.TabIndex = 2;
            lblDescripcion.Text = "Descripción:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblNombre.Location = new Point(20, 67);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(62, 17);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "Nombre:";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Georgia", 11.5F);
            lblSubtitulo.ForeColor = Color.FromArgb(30, 41, 59);
            lblSubtitulo.Location = new Point(20, 18);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(167, 20);
            lblSubtitulo.TabIndex = 0;
            lblSubtitulo.Text = "Datos del tipo";
            // 
            // FrmTipoHabitacion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 242, 236);
            ClientSize = new Size(1024, 630);
            Controls.Add(splitPrincipal);
            Controls.Add(pnlEncabezado);
            Name = "FrmTipoHabitacion";
            Padding = new Padding(14, 12, 14, 14);
            Text = "Tipos de habitación";
            Load += FrmTipoHabitacion_Load;
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            splitPrincipal.Panel1.ResumeLayout(false);
            splitPrincipal.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitPrincipal).EndInit();
            splitPrincipal.ResumeLayout(false);
            pnlListado.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTipos).EndInit();
            pnlCardFormulario.ResumeLayout(false);
            pnlFormulario.ResumeLayout(false);
            pnlFormulario.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numPrecio).EndInit();
            ((System.ComponentModel.ISupportInitialize)numNinos).EndInit();
            ((System.ComponentModel.ISupportInitialize)numAdultos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblTitulo;
        private SplitContainer splitPrincipal;
        private Panel pnlListado;
        private DataGridView dgvTipos;
        private Panel pnlCardFormulario;
        private Panel pnlFormulario;
        private Button btnEliminar;
        private Button btnGuardar;
        private Button btnNuevo;
        private NumericUpDown numPrecio;
        private NumericUpDown numNinos;
        private NumericUpDown numAdultos;
        private TextBox txtDescripcion;
        private TextBox txtNombre;
        private Label lblPrecio;
        private Label lblNinos;
        private Label lblAdultos;
        private Label lblDescripcion;
        private Label lblNombre;
        private Label lblSubtitulo;
    }
}
