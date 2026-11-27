namespace Hotel.WindowsForms.Views
{
    partial class FrmPortalHuesped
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
            tabHuesped = new TabControl();
            tabExplorar = new TabPage();
            splitExplorar = new SplitContainer();
            flpSuites = new FlowLayoutPanel();
            pnlCardResumen = new Panel();
            pnlReservaResumen = new Panel();
            btnConfirmarReserva = new Button();
            txtObsReserva = new TextBox();
            cboMetodo = new ComboBox();
            lblMetodo = new Label();
            chkPagarAnticipo = new CheckBox();
            lblCotizacionHuesped = new Label();
            lblTituloResumen = new Label();
            pnlFiltroFechas = new FlowLayoutPanel();
            lblEntrada = new Label();
            dtpEntrada = new DateTimePicker();
            lblSalida = new Label();
            dtpSalida = new DateTimePicker();
            lblHuespedes = new Label();
            numHuespedes = new NumericUpDown();
            btnBuscarSuites = new Button();
            tabMisReservas = new TabPage();
            splitMisReservas = new SplitContainer();
            pnlCardMisReservas = new Panel();
            dgvMisReservas = new DataGridView();
            pnlMiFolio = new Panel();
            dgvMisPagos = new DataGridView();
            lblMiFolio = new Label();
            tabHuesped.SuspendLayout();
            tabExplorar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitExplorar).BeginInit();
            splitExplorar.Panel1.SuspendLayout();
            splitExplorar.Panel2.SuspendLayout();
            splitExplorar.SuspendLayout();
            pnlCardResumen.SuspendLayout();
            pnlReservaResumen.SuspendLayout();
            pnlFiltroFechas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numHuespedes).BeginInit();
            tabMisReservas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitMisReservas).BeginInit();
            splitMisReservas.Panel1.SuspendLayout();
            splitMisReservas.Panel2.SuspendLayout();
            splitMisReservas.SuspendLayout();
            pnlCardMisReservas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMisReservas).BeginInit();
            pnlMiFolio.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMisPagos).BeginInit();
            SuspendLayout();
            // 
            // tabHuesped
            // 
            tabHuesped.Controls.Add(tabExplorar);
            tabHuesped.Controls.Add(tabMisReservas);
            tabHuesped.Dock = DockStyle.Fill;
            tabHuesped.Font = new Font("Segoe UI", 9.5F);
            tabHuesped.Location = new Point(0, 0);
            tabHuesped.Name = "tabHuesped";
            tabHuesped.SelectedIndex = 0;
            tabHuesped.Size = new Size(1024, 638);
            tabHuesped.TabIndex = 0;
            // 
            // tabExplorar
            // 
            tabExplorar.BackColor = Color.FromArgb(245, 242, 236);
            tabExplorar.Controls.Add(splitExplorar);
            tabExplorar.Controls.Add(pnlFiltroFechas);
            tabExplorar.Location = new Point(4, 25);
            tabExplorar.Name = "tabExplorar";
            tabExplorar.Padding = new Padding(10);
            tabExplorar.Size = new Size(1016, 609);
            tabExplorar.TabIndex = 0;
            tabExplorar.Text = "Explorar suites";
            // 
            // splitExplorar
            // 
            splitExplorar.BackColor = Color.FromArgb(245, 242, 236);
            splitExplorar.Dock = DockStyle.Fill;
            splitExplorar.Location = new Point(10, 62);
            splitExplorar.Name = "splitExplorar";
            splitExplorar.Panel1.Controls.Add(flpSuites);
            splitExplorar.Panel1.Padding = new Padding(0, 8, 4, 0);
            splitExplorar.Panel2.Controls.Add(pnlCardResumen);
            splitExplorar.Panel2.Padding = new Padding(4, 8, 0, 0);
            splitExplorar.Size = new Size(996, 537);
            splitExplorar.SplitterDistance = 636;
            splitExplorar.SplitterWidth = 6;
            splitExplorar.TabIndex = 1;
            // 
            // flpSuites
            // 
            flpSuites.AutoScroll = true;
            flpSuites.BackColor = Color.FromArgb(245, 242, 236);
            flpSuites.Dock = DockStyle.Fill;
            flpSuites.Location = new Point(0, 8);
            flpSuites.Name = "flpSuites";
            flpSuites.Padding = new Padding(4);
            flpSuites.Size = new Size(632, 529);
            flpSuites.TabIndex = 0;
            // 
            // pnlCardResumen
            // 
            pnlCardResumen.BackColor = Color.White;
            pnlCardResumen.BorderStyle = BorderStyle.FixedSingle;
            pnlCardResumen.Controls.Add(pnlReservaResumen);
            pnlCardResumen.Dock = DockStyle.Fill;
            pnlCardResumen.Location = new Point(4, 8);
            pnlCardResumen.Name = "pnlCardResumen";
            pnlCardResumen.Padding = new Padding(2);
            pnlCardResumen.Size = new Size(350, 529);
            pnlCardResumen.TabIndex = 0;
            // 
            // pnlReservaResumen
            // 
            pnlReservaResumen.AutoScroll = true;
            pnlReservaResumen.AutoScrollMargin = new Size(0, 16);
            pnlReservaResumen.BackColor = Color.White;
            pnlReservaResumen.BorderStyle = BorderStyle.None;
            pnlReservaResumen.Controls.Add(btnConfirmarReserva);
            pnlReservaResumen.Controls.Add(txtObsReserva);
            pnlReservaResumen.Controls.Add(cboMetodo);
            pnlReservaResumen.Controls.Add(lblMetodo);
            pnlReservaResumen.Controls.Add(chkPagarAnticipo);
            pnlReservaResumen.Controls.Add(lblCotizacionHuesped);
            pnlReservaResumen.Controls.Add(lblTituloResumen);
            pnlReservaResumen.Dock = DockStyle.Fill;
            pnlReservaResumen.Location = new Point(2, 2);
            pnlReservaResumen.Name = "pnlReservaResumen";
            pnlReservaResumen.Size = new Size(344, 523);
            pnlReservaResumen.TabIndex = 0;
            // 
            // btnConfirmarReserva
            // 
            btnConfirmarReserva.BackColor = Color.FromArgb(31, 53, 46);
            btnConfirmarReserva.FlatAppearance.BorderSize = 0;
            btnConfirmarReserva.FlatStyle = FlatStyle.Flat;
            btnConfirmarReserva.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnConfirmarReserva.ForeColor = Color.White;
            btnConfirmarReserva.Location = new Point(16, 412);
            btnConfirmarReserva.Name = "btnConfirmarReserva";
            btnConfirmarReserva.Size = new Size(308, 44);
            btnConfirmarReserva.TabIndex = 6;
            btnConfirmarReserva.Text = "Confirmar reservación";
            btnConfirmarReserva.UseVisualStyleBackColor = false;
            btnConfirmarReserva.Click += btnConfirmarReserva_Click;
            // 
            // txtObsReserva
            // 
            txtObsReserva.Location = new Point(16, 344);
            txtObsReserva.Multiline = true;
            txtObsReserva.Name = "txtObsReserva";
            txtObsReserva.PlaceholderText = "Preferencias o comentarios de llegada";
            txtObsReserva.Size = new Size(308, 52);
            txtObsReserva.TabIndex = 5;
            // 
            // cboMetodo
            // 
            cboMetodo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMetodo.FormattingEnabled = true;
            cboMetodo.Items.AddRange(new object[] { "TarjetaCredito", "TarjetaDebito", "TransferenciaBancaria" });
            cboMetodo.Location = new Point(110, 302);
            cboMetodo.Name = "cboMetodo";
            cboMetodo.Size = new Size(214, 24);
            cboMetodo.TabIndex = 4;
            // 
            // lblMetodo
            // 
            lblMetodo.AutoSize = true;
            lblMetodo.Location = new Point(16, 305);
            lblMetodo.Name = "lblMetodo";
            lblMetodo.Size = new Size(86, 17);
            lblMetodo.TabIndex = 3;
            lblMetodo.Text = "Forma pago:";
            // 
            // chkPagarAnticipo
            // 
            chkPagarAnticipo.AutoSize = true;
            chkPagarAnticipo.Checked = true;
            chkPagarAnticipo.CheckState = CheckState.Checked;
            chkPagarAnticipo.Location = new Point(16, 266);
            chkPagarAnticipo.Name = "chkPagarAnticipo";
            chkPagarAnticipo.Size = new Size(258, 21);
            chkPagarAnticipo.TabIndex = 2;
            chkPagarAnticipo.Text = "Pagar anticipo (30%) para confirmar";
            chkPagarAnticipo.UseVisualStyleBackColor = true;
            chkPagarAnticipo.CheckedChanged += chkPagarAnticipo_CheckedChanged;
            // 
            // lblCotizacionHuesped
            // 
            lblCotizacionHuesped.BackColor = Color.FromArgb(239, 236, 229);
            lblCotizacionHuesped.BorderStyle = BorderStyle.FixedSingle;
            lblCotizacionHuesped.Font = new Font("Segoe UI", 9F);
            lblCotizacionHuesped.Location = new Point(16, 52);
            lblCotizacionHuesped.Name = "lblCotizacionHuesped";
            lblCotizacionHuesped.Padding = new Padding(10);
            lblCotizacionHuesped.Size = new Size(308, 200);
            lblCotizacionHuesped.TabIndex = 1;
            lblCotizacionHuesped.Text = "Seleccione una suite para ver el desglose de tarifa e impuestos.";
            // 
            // lblTituloResumen
            // 
            lblTituloResumen.AutoSize = true;
            lblTituloResumen.Font = new Font("Georgia", 12.5F);
            lblTituloResumen.ForeColor = Color.FromArgb(35, 33, 30);
            lblTituloResumen.Location = new Point(16, 16);
            lblTituloResumen.Name = "lblTituloResumen";
            lblTituloResumen.Size = new Size(197, 20);
            lblTituloResumen.TabIndex = 0;
            lblTituloResumen.Text = "Resumen de tu estadía";
            // 
            // pnlFiltroFechas
            // 
            pnlFiltroFechas.AutoSize = true;
            pnlFiltroFechas.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlFiltroFechas.BackColor = Color.FromArgb(239, 236, 229);
            pnlFiltroFechas.Controls.Add(lblEntrada);
            pnlFiltroFechas.Controls.Add(dtpEntrada);
            pnlFiltroFechas.Controls.Add(lblSalida);
            pnlFiltroFechas.Controls.Add(dtpSalida);
            pnlFiltroFechas.Controls.Add(lblHuespedes);
            pnlFiltroFechas.Controls.Add(numHuespedes);
            pnlFiltroFechas.Controls.Add(btnBuscarSuites);
            pnlFiltroFechas.Dock = DockStyle.Top;
            pnlFiltroFechas.Location = new Point(10, 10);
            pnlFiltroFechas.Name = "pnlFiltroFechas";
            pnlFiltroFechas.Padding = new Padding(12, 8, 12, 8);
            pnlFiltroFechas.Size = new Size(996, 52);
            pnlFiltroFechas.TabIndex = 0;
            // 
            // lblEntrada
            // 
            lblEntrada.AutoSize = true;
            lblEntrada.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEntrada.ForeColor = Color.FromArgb(35, 33, 30);
            lblEntrada.Location = new Point(15, 16);
            lblEntrada.Margin = new Padding(3, 8, 4, 4);
            lblEntrada.Name = "lblEntrada";
            lblEntrada.Size = new Size(58, 15);
            lblEntrada.TabIndex = 0;
            lblEntrada.Text = "Entrada:";
            // 
            // dtpEntrada
            // 
            dtpEntrada.Format = DateTimePickerFormat.Short;
            dtpEntrada.Location = new Point(80, 12);
            dtpEntrada.Margin = new Padding(3, 4, 12, 4);
            dtpEntrada.Name = "dtpEntrada";
            dtpEntrada.Size = new Size(116, 24);
            dtpEntrada.TabIndex = 1;
            dtpEntrada.ValueChanged += ParametrosBusqueda_Changed;
            // 
            // lblSalida
            // 
            lblSalida.AutoSize = true;
            lblSalida.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSalida.ForeColor = Color.FromArgb(35, 33, 30);
            lblSalida.Location = new Point(211, 16);
            lblSalida.Margin = new Padding(3, 8, 4, 4);
            lblSalida.Name = "lblSalida";
            lblSalida.Size = new Size(46, 15);
            lblSalida.TabIndex = 2;
            lblSalida.Text = "Salida:";
            // 
            // dtpSalida
            // 
            dtpSalida.Format = DateTimePickerFormat.Short;
            dtpSalida.Location = new Point(264, 12);
            dtpSalida.Margin = new Padding(3, 4, 12, 4);
            dtpSalida.Name = "dtpSalida";
            dtpSalida.Size = new Size(116, 24);
            dtpSalida.TabIndex = 3;
            dtpSalida.ValueChanged += ParametrosBusqueda_Changed;
            // 
            // lblHuespedes
            // 
            lblHuespedes.AutoSize = true;
            lblHuespedes.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblHuespedes.ForeColor = Color.FromArgb(35, 33, 30);
            lblHuespedes.Location = new Point(395, 16);
            lblHuespedes.Margin = new Padding(3, 8, 4, 4);
            lblHuespedes.Name = "lblHuespedes";
            lblHuespedes.Size = new Size(78, 15);
            lblHuespedes.TabIndex = 4;
            lblHuespedes.Text = "Huéspedes:";
            // 
            // numHuespedes
            // 
            numHuespedes.Location = new Point(480, 12);
            numHuespedes.Margin = new Padding(3, 4, 12, 4);
            numHuespedes.Maximum = new decimal(new int[] { 8, 0, 0, 0 });
            numHuespedes.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numHuespedes.Name = "numHuespedes";
            numHuespedes.Size = new Size(68, 24);
            numHuespedes.TabIndex = 5;
            numHuespedes.Value = new decimal(new int[] { 2, 0, 0, 0 });
            numHuespedes.ValueChanged += ParametrosBusqueda_Changed;
            // 
            // btnBuscarSuites
            // 
            btnBuscarSuites.BackColor = Color.FromArgb(31, 53, 46);
            btnBuscarSuites.FlatAppearance.BorderSize = 0;
            btnBuscarSuites.FlatStyle = FlatStyle.Flat;
            btnBuscarSuites.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            btnBuscarSuites.ForeColor = Color.FromArgb(245, 242, 236);
            btnBuscarSuites.Location = new Point(563, 10);
            btnBuscarSuites.Margin = new Padding(3, 2, 3, 2);
            btnBuscarSuites.Name = "btnBuscarSuites";
            btnBuscarSuites.Size = new Size(184, 34);
            btnBuscarSuites.TabIndex = 6;
            btnBuscarSuites.Text = "Ver disponibilidad";
            btnBuscarSuites.UseVisualStyleBackColor = false;
            btnBuscarSuites.Click += btnBuscarSuites_Click;
            // 
            // tabMisReservas
            // 
            tabMisReservas.BackColor = Color.FromArgb(245, 242, 236);
            tabMisReservas.Controls.Add(splitMisReservas);
            tabMisReservas.Location = new Point(4, 25);
            tabMisReservas.Name = "tabMisReservas";
            tabMisReservas.Padding = new Padding(10);
            tabMisReservas.Size = new Size(1016, 609);
            tabMisReservas.TabIndex = 1;
            tabMisReservas.Text = "Mis reservaciones";
            // 
            // splitMisReservas
            // 
            splitMisReservas.BackColor = Color.FromArgb(245, 242, 236);
            splitMisReservas.Dock = DockStyle.Fill;
            splitMisReservas.Location = new Point(10, 10);
            splitMisReservas.Name = "splitMisReservas";
            splitMisReservas.Orientation = Orientation.Horizontal;
            splitMisReservas.Panel1.Controls.Add(pnlCardMisReservas);
            splitMisReservas.Panel1.Padding = new Padding(0, 0, 0, 4);
            splitMisReservas.Panel2.Controls.Add(pnlMiFolio);
            splitMisReservas.Panel2.Padding = new Padding(0, 4, 0, 0);
            splitMisReservas.Size = new Size(996, 589);
            splitMisReservas.SplitterDistance = 304;
            splitMisReservas.SplitterWidth = 6;
            splitMisReservas.TabIndex = 0;
            // 
            // pnlCardMisReservas
            // 
            pnlCardMisReservas.BackColor = Color.White;
            pnlCardMisReservas.BorderStyle = BorderStyle.FixedSingle;
            pnlCardMisReservas.Controls.Add(dgvMisReservas);
            pnlCardMisReservas.Dock = DockStyle.Fill;
            pnlCardMisReservas.Location = new Point(0, 0);
            pnlCardMisReservas.Name = "pnlCardMisReservas";
            pnlCardMisReservas.Padding = new Padding(2);
            pnlCardMisReservas.Size = new Size(996, 300);
            pnlCardMisReservas.TabIndex = 0;
            // 
            // dgvMisReservas
            // 
            dgvMisReservas.AllowUserToAddRows = false;
            dgvMisReservas.AllowUserToDeleteRows = false;
            dgvMisReservas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMisReservas.BackgroundColor = Color.White;
            dgvMisReservas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMisReservas.Dock = DockStyle.Fill;
            dgvMisReservas.Location = new Point(2, 2);
            dgvMisReservas.MultiSelect = false;
            dgvMisReservas.Name = "dgvMisReservas";
            dgvMisReservas.ReadOnly = true;
            dgvMisReservas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMisReservas.Size = new Size(990, 294);
            dgvMisReservas.TabIndex = 0;
            dgvMisReservas.CellClick += dgvMisReservas_CellClick;
            // 
            // pnlMiFolio
            // 
            pnlMiFolio.BackColor = Color.White;
            pnlMiFolio.BorderStyle = BorderStyle.FixedSingle;
            pnlMiFolio.Controls.Add(dgvMisPagos);
            pnlMiFolio.Controls.Add(lblMiFolio);
            pnlMiFolio.Dock = DockStyle.Fill;
            pnlMiFolio.Location = new Point(0, 4);
            pnlMiFolio.Name = "pnlMiFolio";
            pnlMiFolio.Padding = new Padding(2);
            pnlMiFolio.Size = new Size(996, 275);
            pnlMiFolio.TabIndex = 0;
            // 
            // dgvMisPagos
            // 
            dgvMisPagos.AllowUserToAddRows = false;
            dgvMisPagos.AllowUserToDeleteRows = false;
            dgvMisPagos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMisPagos.BackgroundColor = Color.White;
            dgvMisPagos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMisPagos.Dock = DockStyle.Fill;
            dgvMisPagos.Location = new Point(2, 74);
            dgvMisPagos.MultiSelect = false;
            dgvMisPagos.Name = "dgvMisPagos";
            dgvMisPagos.ReadOnly = true;
            dgvMisPagos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMisPagos.Size = new Size(990, 197);
            dgvMisPagos.TabIndex = 1;
            // 
            // lblMiFolio
            // 
            lblMiFolio.Dock = DockStyle.Top;
            lblMiFolio.Font = new Font("Segoe UI", 9.25F);
            lblMiFolio.Location = new Point(2, 2);
            lblMiFolio.Name = "lblMiFolio";
            lblMiFolio.Padding = new Padding(10);
            lblMiFolio.Size = new Size(990, 72);
            lblMiFolio.TabIndex = 0;
            lblMiFolio.Text = "Seleccione una de sus reservaciones para ver su estado de cuenta y pagos.";
            // 
            // FrmPortalHuesped
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 242, 236);
            ClientSize = new Size(1024, 638);
            Controls.Add(tabHuesped);
            Name = "FrmPortalHuesped";
            Text = "Portal del Huésped - Reservas y Estadía";
            FormClosed += FrmPortalHuesped_FormClosed;
            Load += FrmPortalHuesped_Load;
            tabHuesped.ResumeLayout(false);
            tabExplorar.ResumeLayout(false);
            tabExplorar.PerformLayout();
            splitExplorar.Panel1.ResumeLayout(false);
            splitExplorar.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitExplorar).EndInit();
            splitExplorar.ResumeLayout(false);
            pnlCardResumen.ResumeLayout(false);
            pnlReservaResumen.ResumeLayout(false);
            pnlReservaResumen.PerformLayout();
            pnlFiltroFechas.ResumeLayout(false);
            pnlFiltroFechas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numHuespedes).EndInit();
            tabMisReservas.ResumeLayout(false);
            splitMisReservas.Panel1.ResumeLayout(false);
            splitMisReservas.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMisReservas).EndInit();
            splitMisReservas.ResumeLayout(false);
            pnlCardMisReservas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMisReservas).EndInit();
            pnlMiFolio.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMisPagos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabHuesped;
        private TabPage tabExplorar;
        private SplitContainer splitExplorar;
        private FlowLayoutPanel flpSuites;
        private Panel pnlCardResumen;
        private Panel pnlReservaResumen;
        private Button btnConfirmarReserva;
        private TextBox txtObsReserva;
        private ComboBox cboMetodo;
        private Label lblMetodo;
        private CheckBox chkPagarAnticipo;
        private Label lblCotizacionHuesped;
        private Label lblTituloResumen;
        private FlowLayoutPanel pnlFiltroFechas;
        private Button btnBuscarSuites;
        private NumericUpDown numHuespedes;
        private Label lblHuespedes;
        private DateTimePicker dtpSalida;
        private Label lblSalida;
        private DateTimePicker dtpEntrada;
        private Label lblEntrada;
        private TabPage tabMisReservas;
        private SplitContainer splitMisReservas;
        private Panel pnlCardMisReservas;
        private DataGridView dgvMisReservas;
        private Panel pnlMiFolio;
        private DataGridView dgvMisPagos;
        private Label lblMiFolio;
    }
}
