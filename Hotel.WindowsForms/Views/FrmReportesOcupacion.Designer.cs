namespace Hotel.WindowsForms.Views
{
    partial class FrmReportesOcupacion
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
            flpFiltros = new FlowLayoutPanel();
            lblDesde = new Label();
            dtpInicio = new DateTimePicker();
            lblHasta = new Label();
            dtpFin = new DateTimePicker();
            lblAnio = new Label();
            numAnio = new NumericUpDown();
            lblEstadoReserva = new Label();
            cboEstadoReserva = new ComboBox();
            lblEstadoPedido = new Label();
            cboEstadoPedido = new ComboBox();
            btnGenerar = new Button();
            btnExcel = new Button();
            btnPdf = new Button();
            pnlContenido = new Panel();
            splitPrincipal = new SplitContainer();
            tabReportes = new TabControl();
            tabOcupacionPeriodo = new TabPage();
            splitOcupacionPeriodo = new SplitContainer();
            dgvOcupacionDia = new DataGridView();
            dgvOcupacionHab = new DataGridView();
            lblResumenOcupacionPeriodo = new Label();
            tabMensual = new TabPage();
            dgvMensual = new DataGridView();
            tabIngresos = new TabPage();
            dgvIngresos = new DataGridView();
            lblResumenIngresos = new Label();
            tabPlatillos = new TabPage();
            dgvPlatillosTop = new DataGridView();
            tabReservaciones = new TabPage();
            dgvReservacionesRep = new DataGridView();
            lblResumenReservasRep = new Label();
            tabPedidos = new TabPage();
            dgvPedidosRep = new DataGridView();
            lblResumenPedidosRep = new Label();
            pnlGrafico = new Panel();

            flpFiltros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numAnio).BeginInit();
            pnlContenido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitPrincipal).BeginInit();
            splitPrincipal.Panel1.SuspendLayout();
            splitPrincipal.Panel2.SuspendLayout();
            splitPrincipal.SuspendLayout();
            tabReportes.SuspendLayout();
            tabOcupacionPeriodo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitOcupacionPeriodo).BeginInit();
            splitOcupacionPeriodo.Panel1.SuspendLayout();
            splitOcupacionPeriodo.Panel2.SuspendLayout();
            splitOcupacionPeriodo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOcupacionDia).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvOcupacionHab).BeginInit();
            tabMensual.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMensual).BeginInit();
            tabIngresos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvIngresos).BeginInit();
            tabPlatillos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPlatillosTop).BeginInit();
            tabReservaciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReservacionesRep).BeginInit();
            tabPedidos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPedidosRep).BeginInit();
            SuspendLayout();
            // 
            // flpFiltros
            // 
            flpFiltros.AutoSize = true;
            flpFiltros.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpFiltros.Controls.Add(lblDesde);
            flpFiltros.Controls.Add(dtpInicio);
            flpFiltros.Controls.Add(lblHasta);
            flpFiltros.Controls.Add(dtpFin);
            flpFiltros.Controls.Add(lblAnio);
            flpFiltros.Controls.Add(numAnio);
            flpFiltros.Controls.Add(lblEstadoReserva);
            flpFiltros.Controls.Add(cboEstadoReserva);
            flpFiltros.Controls.Add(lblEstadoPedido);
            flpFiltros.Controls.Add(cboEstadoPedido);
            flpFiltros.Controls.Add(btnGenerar);
            flpFiltros.Controls.Add(btnExcel);
            flpFiltros.Controls.Add(btnPdf);
            flpFiltros.Dock = DockStyle.Top;
            flpFiltros.Location = new Point(0, 0);
            flpFiltros.Name = "flpFiltros";
            flpFiltros.Padding = new Padding(12, 8, 12, 8);
            flpFiltros.Size = new Size(1060, 48);
            flpFiltros.TabIndex = 0;
            // 
            // lblDesde
            // 
            lblDesde.AutoSize = true;
            lblDesde.Margin = new Padding(2, 8, 3, 4);
            lblDesde.Name = "lblDesde";
            lblDesde.Size = new Size(42, 15);
            lblDesde.TabIndex = 0;
            lblDesde.Text = "Desde:";
            // 
            // dtpInicio
            // 
            dtpInicio.Format = DateTimePickerFormat.Short;
            dtpInicio.Margin = new Padding(0, 4, 10, 4);
            dtpInicio.Name = "dtpInicio";
            dtpInicio.Size = new Size(100, 23);
            dtpInicio.TabIndex = 1;
            // 
            // lblHasta
            // 
            lblHasta.AutoSize = true;
            lblHasta.Margin = new Padding(2, 8, 3, 4);
            lblHasta.Name = "lblHasta";
            lblHasta.Size = new Size(40, 15);
            lblHasta.TabIndex = 2;
            lblHasta.Text = "Hasta:";
            // 
            // dtpFin
            // 
            dtpFin.Format = DateTimePickerFormat.Short;
            dtpFin.Margin = new Padding(0, 4, 10, 4);
            dtpFin.Name = "dtpFin";
            dtpFin.Size = new Size(100, 23);
            dtpFin.TabIndex = 3;
            // 
            // lblAnio
            // 
            lblAnio.AutoSize = true;
            lblAnio.Margin = new Padding(2, 8, 3, 4);
            lblAnio.Name = "lblAnio";
            lblAnio.Size = new Size(34, 15);
            lblAnio.TabIndex = 4;
            lblAnio.Text = "Año:";
            // 
            // numAnio
            // 
            numAnio.Margin = new Padding(0, 4, 10, 4);
            numAnio.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            numAnio.Minimum = new decimal(new int[] { 2020, 0, 0, 0 });
            numAnio.Name = "numAnio";
            numAnio.Size = new Size(68, 23);
            numAnio.TabIndex = 5;
            numAnio.Value = new decimal(new int[] { 2026, 0, 0, 0 });
            // 
            // lblEstadoReserva
            // 
            lblEstadoReserva.AutoSize = true;
            lblEstadoReserva.Margin = new Padding(2, 8, 3, 4);
            lblEstadoReserva.Name = "lblEstadoReserva";
            lblEstadoReserva.Size = new Size(50, 15);
            lblEstadoReserva.TabIndex = 6;
            lblEstadoReserva.Text = "Reserva:";
            // 
            // cboEstadoReserva
            // 
            cboEstadoReserva.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEstadoReserva.FormattingEnabled = true;
            cboEstadoReserva.Margin = new Padding(0, 4, 10, 4);
            cboEstadoReserva.Name = "cboEstadoReserva";
            cboEstadoReserva.Size = new Size(122, 23);
            cboEstadoReserva.TabIndex = 7;
            // 
            // lblEstadoPedido
            // 
            lblEstadoPedido.AutoSize = true;
            lblEstadoPedido.Margin = new Padding(2, 8, 3, 4);
            lblEstadoPedido.Name = "lblEstadoPedido";
            lblEstadoPedido.Size = new Size(47, 15);
            lblEstadoPedido.TabIndex = 8;
            lblEstadoPedido.Text = "Pedido:";
            // 
            // cboEstadoPedido
            // 
            cboEstadoPedido.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEstadoPedido.FormattingEnabled = true;
            cboEstadoPedido.Margin = new Padding(0, 4, 10, 4);
            cboEstadoPedido.Name = "cboEstadoPedido";
            cboEstadoPedido.Size = new Size(112, 23);
            cboEstadoPedido.TabIndex = 9;
            // 
            // btnGenerar
            // 
            btnGenerar.Margin = new Padding(2, 1, 6, 3);
            btnGenerar.Name = "btnGenerar";
            btnGenerar.Size = new Size(138, 30);
            btnGenerar.TabIndex = 10;
            btnGenerar.Text = "Generar reportes";
            btnGenerar.UseVisualStyleBackColor = false;
            btnGenerar.Click += btnGenerar_Click;
            // 
            // btnExcel
            // 
            btnExcel.Margin = new Padding(0, 1, 6, 3);
            btnExcel.Name = "btnExcel";
            btnExcel.Size = new Size(122, 30);
            btnExcel.TabIndex = 11;
            btnExcel.Text = "Exportar Excel";
            btnExcel.UseVisualStyleBackColor = false;
            btnExcel.Click += btnExcel_Click;
            // 
            // btnPdf
            // 
            btnPdf.Margin = new Padding(0, 1, 2, 3);
            btnPdf.Name = "btnPdf";
            btnPdf.Size = new Size(114, 30);
            btnPdf.TabIndex = 12;
            btnPdf.Text = "Exportar PDF";
            btnPdf.UseVisualStyleBackColor = false;
            btnPdf.Click += btnPdf_Click;
            // 
            // pnlContenido
            // 
            pnlContenido.Controls.Add(splitPrincipal);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Location = new Point(0, 48);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Padding = new Padding(12, 8, 12, 12);
            pnlContenido.Size = new Size(1060, 612);
            pnlContenido.TabIndex = 1;
            // 
            // splitPrincipal
            // 
            splitPrincipal.Dock = DockStyle.Fill;
            splitPrincipal.Location = new Point(12, 8);
            splitPrincipal.Name = "splitPrincipal";
            splitPrincipal.Orientation = Orientation.Horizontal;
            splitPrincipal.Panel1.Controls.Add(tabReportes);
            splitPrincipal.Panel1MinSize = 0;
            splitPrincipal.Panel2.Controls.Add(pnlGrafico);
            splitPrincipal.Panel2MinSize = 0;
            splitPrincipal.Size = new Size(1036, 592);
            splitPrincipal.SplitterDistance = 396;
            splitPrincipal.SplitterWidth = 8;
            splitPrincipal.TabIndex = 0;
            // 
            // tabReportes
            // 
            tabReportes.Controls.Add(tabOcupacionPeriodo);
            tabReportes.Controls.Add(tabMensual);
            tabReportes.Controls.Add(tabIngresos);
            tabReportes.Controls.Add(tabPlatillos);
            tabReportes.Controls.Add(tabReservaciones);
            tabReportes.Controls.Add(tabPedidos);
            tabReportes.Dock = DockStyle.Fill;
            tabReportes.Location = new Point(0, 0);
            tabReportes.Name = "tabReportes";
            tabReportes.SelectedIndex = 0;
            tabReportes.Size = new Size(1036, 396);
            tabReportes.TabIndex = 0;
            // 
            // tabOcupacionPeriodo
            // 
            tabOcupacionPeriodo.Controls.Add(splitOcupacionPeriodo);
            tabOcupacionPeriodo.Controls.Add(lblResumenOcupacionPeriodo);
            tabOcupacionPeriodo.Location = new Point(4, 24);
            tabOcupacionPeriodo.Name = "tabOcupacionPeriodo";
            tabOcupacionPeriodo.Padding = new Padding(4);
            tabOcupacionPeriodo.Size = new Size(1028, 368);
            tabOcupacionPeriodo.TabIndex = 0;
            tabOcupacionPeriodo.Text = "Ocupación período";
            tabOcupacionPeriodo.UseVisualStyleBackColor = true;
            // 
            // lblResumenOcupacionPeriodo
            // 
            lblResumenOcupacionPeriodo.AutoEllipsis = true;
            lblResumenOcupacionPeriodo.Dock = DockStyle.Top;
            lblResumenOcupacionPeriodo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblResumenOcupacionPeriodo.Location = new Point(4, 4);
            lblResumenOcupacionPeriodo.Name = "lblResumenOcupacionPeriodo";
            lblResumenOcupacionPeriodo.Padding = new Padding(6, 6, 6, 4);
            lblResumenOcupacionPeriodo.Size = new Size(1020, 30);
            lblResumenOcupacionPeriodo.TabIndex = 0;
            lblResumenOcupacionPeriodo.Text = "Resumen de ocupación del período";
            // 
            // splitOcupacionPeriodo
            // 
            splitOcupacionPeriodo.Dock = DockStyle.Fill;
            splitOcupacionPeriodo.Location = new Point(4, 34);
            splitOcupacionPeriodo.Name = "splitOcupacionPeriodo";
            splitOcupacionPeriodo.Orientation = Orientation.Vertical;
            splitOcupacionPeriodo.Panel1.Controls.Add(dgvOcupacionDia);
            splitOcupacionPeriodo.Panel1MinSize = 0;
            splitOcupacionPeriodo.Panel2.Controls.Add(dgvOcupacionHab);
            splitOcupacionPeriodo.Panel2MinSize = 0;
            splitOcupacionPeriodo.Size = new Size(1020, 330);
            splitOcupacionPeriodo.SplitterDistance = 420;
            splitOcupacionPeriodo.SplitterWidth = 8;
            splitOcupacionPeriodo.TabIndex = 1;
            // 
            // dgvOcupacionDia
            // 
            dgvOcupacionDia.AllowUserToAddRows = false;
            dgvOcupacionDia.AllowUserToDeleteRows = false;
            dgvOcupacionDia.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOcupacionDia.BackgroundColor = Color.White;
            dgvOcupacionDia.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOcupacionDia.Dock = DockStyle.Fill;
            dgvOcupacionDia.Location = new Point(0, 0);
            dgvOcupacionDia.MultiSelect = false;
            dgvOcupacionDia.Name = "dgvOcupacionDia";
            dgvOcupacionDia.ReadOnly = true;
            dgvOcupacionDia.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOcupacionDia.Size = new Size(420, 330);
            dgvOcupacionDia.TabIndex = 0;
            // 
            // dgvOcupacionHab
            // 
            dgvOcupacionHab.AllowUserToAddRows = false;
            dgvOcupacionHab.AllowUserToDeleteRows = false;
            dgvOcupacionHab.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOcupacionHab.BackgroundColor = Color.White;
            dgvOcupacionHab.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOcupacionHab.Dock = DockStyle.Fill;
            dgvOcupacionHab.Location = new Point(0, 0);
            dgvOcupacionHab.MultiSelect = false;
            dgvOcupacionHab.Name = "dgvOcupacionHab";
            dgvOcupacionHab.ReadOnly = true;
            dgvOcupacionHab.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOcupacionHab.Size = new Size(592, 330);
            dgvOcupacionHab.TabIndex = 0;
            // 
            // tabMensual
            // 
            tabMensual.Controls.Add(dgvMensual);
            tabMensual.Location = new Point(4, 24);
            tabMensual.Name = "tabMensual";
            tabMensual.Padding = new Padding(4);
            tabMensual.Size = new Size(1028, 368);
            tabMensual.TabIndex = 1;
            tabMensual.Text = "Ocupación mensual";
            tabMensual.UseVisualStyleBackColor = true;
            // 
            // dgvMensual
            // 
            dgvMensual.AllowUserToAddRows = false;
            dgvMensual.AllowUserToDeleteRows = false;
            dgvMensual.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMensual.BackgroundColor = Color.White;
            dgvMensual.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMensual.Dock = DockStyle.Fill;
            dgvMensual.Location = new Point(4, 4);
            dgvMensual.MultiSelect = false;
            dgvMensual.Name = "dgvMensual";
            dgvMensual.ReadOnly = true;
            dgvMensual.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMensual.Size = new Size(1020, 360);
            dgvMensual.TabIndex = 0;
            // 
            // tabIngresos
            // 
            tabIngresos.Controls.Add(dgvIngresos);
            tabIngresos.Controls.Add(lblResumenIngresos);
            tabIngresos.Location = new Point(4, 24);
            tabIngresos.Name = "tabIngresos";
            tabIngresos.Padding = new Padding(4);
            tabIngresos.Size = new Size(1028, 368);
            tabIngresos.TabIndex = 2;
            tabIngresos.Text = "Ingresos y pagos";
            tabIngresos.UseVisualStyleBackColor = true;
            // 
            // lblResumenIngresos
            // 
            lblResumenIngresos.AutoEllipsis = true;
            lblResumenIngresos.Dock = DockStyle.Top;
            lblResumenIngresos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblResumenIngresos.Location = new Point(4, 4);
            lblResumenIngresos.Name = "lblResumenIngresos";
            lblResumenIngresos.Padding = new Padding(6, 6, 6, 4);
            lblResumenIngresos.Size = new Size(1020, 30);
            lblResumenIngresos.TabIndex = 0;
            lblResumenIngresos.Text = "Resumen de ingresos";
            // 
            // dgvIngresos
            // 
            dgvIngresos.AllowUserToAddRows = false;
            dgvIngresos.AllowUserToDeleteRows = false;
            dgvIngresos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvIngresos.BackgroundColor = Color.White;
            dgvIngresos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvIngresos.Dock = DockStyle.Fill;
            dgvIngresos.Location = new Point(4, 34);
            dgvIngresos.MultiSelect = false;
            dgvIngresos.Name = "dgvIngresos";
            dgvIngresos.ReadOnly = true;
            dgvIngresos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvIngresos.Size = new Size(1020, 330);
            dgvIngresos.TabIndex = 1;
            // 
            // tabPlatillos
            // 
            tabPlatillos.Controls.Add(dgvPlatillosTop);
            tabPlatillos.Location = new Point(4, 24);
            tabPlatillos.Name = "tabPlatillos";
            tabPlatillos.Padding = new Padding(4);
            tabPlatillos.Size = new Size(1028, 368);
            tabPlatillos.TabIndex = 3;
            tabPlatillos.Text = "Platillos top";
            tabPlatillos.UseVisualStyleBackColor = true;
            // 
            // dgvPlatillosTop
            // 
            dgvPlatillosTop.AllowUserToAddRows = false;
            dgvPlatillosTop.AllowUserToDeleteRows = false;
            dgvPlatillosTop.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPlatillosTop.BackgroundColor = Color.White;
            dgvPlatillosTop.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPlatillosTop.Dock = DockStyle.Fill;
            dgvPlatillosTop.Location = new Point(4, 4);
            dgvPlatillosTop.MultiSelect = false;
            dgvPlatillosTop.Name = "dgvPlatillosTop";
            dgvPlatillosTop.ReadOnly = true;
            dgvPlatillosTop.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPlatillosTop.Size = new Size(1020, 360);
            dgvPlatillosTop.TabIndex = 0;
            // 
            // tabReservaciones
            // 
            tabReservaciones.Controls.Add(dgvReservacionesRep);
            tabReservaciones.Controls.Add(lblResumenReservasRep);
            tabReservaciones.Location = new Point(4, 24);
            tabReservaciones.Name = "tabReservaciones";
            tabReservaciones.Padding = new Padding(4);
            tabReservaciones.Size = new Size(1028, 368);
            tabReservaciones.TabIndex = 4;
            tabReservaciones.Text = "Reservaciones";
            tabReservaciones.UseVisualStyleBackColor = true;
            // 
            // lblResumenReservasRep
            // 
            lblResumenReservasRep.AutoEllipsis = true;
            lblResumenReservasRep.Dock = DockStyle.Top;
            lblResumenReservasRep.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblResumenReservasRep.Location = new Point(4, 4);
            lblResumenReservasRep.Name = "lblResumenReservasRep";
            lblResumenReservasRep.Padding = new Padding(6, 6, 6, 4);
            lblResumenReservasRep.Size = new Size(1020, 30);
            lblResumenReservasRep.TabIndex = 0;
            lblResumenReservasRep.Text = "Reservaciones del período";
            // 
            // dgvReservacionesRep
            // 
            dgvReservacionesRep.AllowUserToAddRows = false;
            dgvReservacionesRep.AllowUserToDeleteRows = false;
            dgvReservacionesRep.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReservacionesRep.BackgroundColor = Color.White;
            dgvReservacionesRep.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReservacionesRep.Dock = DockStyle.Fill;
            dgvReservacionesRep.Location = new Point(4, 34);
            dgvReservacionesRep.MultiSelect = false;
            dgvReservacionesRep.Name = "dgvReservacionesRep";
            dgvReservacionesRep.ReadOnly = true;
            dgvReservacionesRep.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReservacionesRep.Size = new Size(1020, 330);
            dgvReservacionesRep.TabIndex = 1;
            // 
            // tabPedidos
            // 
            tabPedidos.Controls.Add(dgvPedidosRep);
            tabPedidos.Controls.Add(lblResumenPedidosRep);
            tabPedidos.Location = new Point(4, 24);
            tabPedidos.Name = "tabPedidos";
            tabPedidos.Padding = new Padding(4);
            tabPedidos.Size = new Size(1028, 368);
            tabPedidos.TabIndex = 5;
            tabPedidos.Text = "Pedidos restaurante";
            tabPedidos.UseVisualStyleBackColor = true;
            // 
            // lblResumenPedidosRep
            // 
            lblResumenPedidosRep.AutoEllipsis = true;
            lblResumenPedidosRep.Dock = DockStyle.Top;
            lblResumenPedidosRep.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblResumenPedidosRep.Location = new Point(4, 4);
            lblResumenPedidosRep.Name = "lblResumenPedidosRep";
            lblResumenPedidosRep.Padding = new Padding(6, 6, 6, 4);
            lblResumenPedidosRep.Size = new Size(1020, 30);
            lblResumenPedidosRep.TabIndex = 0;
            lblResumenPedidosRep.Text = "Pedidos de restaurante del período";
            // 
            // dgvPedidosRep
            // 
            dgvPedidosRep.AllowUserToAddRows = false;
            dgvPedidosRep.AllowUserToDeleteRows = false;
            dgvPedidosRep.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPedidosRep.BackgroundColor = Color.White;
            dgvPedidosRep.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPedidosRep.Dock = DockStyle.Fill;
            dgvPedidosRep.Location = new Point(4, 34);
            dgvPedidosRep.MultiSelect = false;
            dgvPedidosRep.Name = "dgvPedidosRep";
            dgvPedidosRep.ReadOnly = true;
            dgvPedidosRep.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPedidosRep.Size = new Size(1020, 330);
            dgvPedidosRep.TabIndex = 1;
            // 
            // pnlGrafico
            // 
            pnlGrafico.BackColor = Color.White;
            pnlGrafico.Dock = DockStyle.Fill;
            pnlGrafico.Location = new Point(0, 0);
            pnlGrafico.Name = "pnlGrafico";
            pnlGrafico.Size = new Size(1036, 188);
            pnlGrafico.TabIndex = 0;
            pnlGrafico.Tag = "NoAutoTheme";
            pnlGrafico.Paint += pnlGrafico_Paint;
            // 
            // FrmReportesOcupacion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 242, 236);
            ClientSize = new Size(1060, 660);
            Controls.Add(pnlContenido);
            Controls.Add(flpFiltros);
            Name = "FrmReportesOcupacion";
            Text = "Reportes Gerenciales y Exportación";
            Load += FrmReportesOcupacion_Load;

            flpFiltros.ResumeLayout(false);
            flpFiltros.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numAnio).EndInit();
            pnlContenido.ResumeLayout(false);
            splitPrincipal.Panel1.ResumeLayout(false);
            splitPrincipal.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitPrincipal).EndInit();
            splitPrincipal.ResumeLayout(false);
            tabReportes.ResumeLayout(false);
            tabOcupacionPeriodo.ResumeLayout(false);
            splitOcupacionPeriodo.Panel1.ResumeLayout(false);
            splitOcupacionPeriodo.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitOcupacionPeriodo).EndInit();
            splitOcupacionPeriodo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvOcupacionDia).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvOcupacionHab).EndInit();
            tabMensual.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMensual).EndInit();
            tabIngresos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvIngresos).EndInit();
            tabPlatillos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPlatillosTop).EndInit();
            tabReservaciones.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvReservacionesRep).EndInit();
            tabPedidos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPedidosRep).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel flpFiltros;
        private Label lblDesde;
        private DateTimePicker dtpInicio;
        private Label lblHasta;
        private DateTimePicker dtpFin;
        private Label lblAnio;
        private NumericUpDown numAnio;
        private Label lblEstadoReserva;
        private ComboBox cboEstadoReserva;
        private Label lblEstadoPedido;
        private ComboBox cboEstadoPedido;
        private Button btnGenerar;
        private Button btnExcel;
        private Button btnPdf;
        private Panel pnlContenido;
        private SplitContainer splitPrincipal;
        private TabControl tabReportes;
        private TabPage tabOcupacionPeriodo;
        private Label lblResumenOcupacionPeriodo;
        private SplitContainer splitOcupacionPeriodo;
        private DataGridView dgvOcupacionDia;
        private DataGridView dgvOcupacionHab;
        private TabPage tabMensual;
        private DataGridView dgvMensual;
        private TabPage tabIngresos;
        private Label lblResumenIngresos;
        private DataGridView dgvIngresos;
        private TabPage tabPlatillos;
        private DataGridView dgvPlatillosTop;
        private TabPage tabReservaciones;
        private Label lblResumenReservasRep;
        private DataGridView dgvReservacionesRep;
        private TabPage tabPedidos;
        private Label lblResumenPedidosRep;
        private DataGridView dgvPedidosRep;
        private Panel pnlGrafico;
    }
}
