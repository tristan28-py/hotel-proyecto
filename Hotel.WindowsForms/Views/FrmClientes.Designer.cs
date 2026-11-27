namespace Hotel.WindowsForms.Views
{
    partial class FrmClientes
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
            flpBusqueda = new FlowLayoutPanel();
            lblBuscar = new Label();
            txtBuscar = new TextBox();
            btnBuscar = new Button();
            btnLimpiarBusqueda = new Button();
            splitPrincipal = new SplitContainer();
            splitIzquierdo = new SplitContainer();
            pnlListadoClientes = new Panel();
            dgvClientes = new DataGridView();
            pnlHistorial = new Panel();
            dgvHistorial = new DataGridView();
            lblResumenHist = new Label();
            pnlCardFormulario = new Panel();
            pnlFormulario = new Panel();
            btnGuardar = new Button();
            btnNuevo = new Button();
            chkFrecuente = new CheckBox();
            txtPreferencias = new TextBox();
            dtpFechaNacimiento = new DateTimePicker();
            txtDireccion = new TextBox();
            txtTelEmergencia = new TextBox();
            txtTelefono = new TextBox();
            txtEmail = new TextBox();
            txtNacionalidad = new TextBox();
            txtApellidos = new TextBox();
            txtNombres = new TextBox();
            txtDoc = new TextBox();
            cboTipoDoc = new ComboBox();
            lblPreferencias = new Label();
            lblFechaNacimiento = new Label();
            lblDireccion = new Label();
            lblTelEmergencia = new Label();
            lblTelefono = new Label();
            lblEmail = new Label();
            lblNacionalidad = new Label();
            lblApellidos = new Label();
            lblNombres = new Label();
            lblNumDoc = new Label();
            lblTipoDoc = new Label();
            lblTituloForm = new Label();
            flpBusqueda.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitPrincipal).BeginInit();
            splitPrincipal.Panel1.SuspendLayout();
            splitPrincipal.Panel2.SuspendLayout();
            splitPrincipal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitIzquierdo).BeginInit();
            splitIzquierdo.Panel1.SuspendLayout();
            splitIzquierdo.Panel2.SuspendLayout();
            splitIzquierdo.SuspendLayout();
            pnlListadoClientes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            pnlHistorial.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistorial).BeginInit();
            pnlCardFormulario.SuspendLayout();
            pnlFormulario.SuspendLayout();
            SuspendLayout();
            // 
            // flpBusqueda
            // 
            flpBusqueda.AutoSize = true;
            flpBusqueda.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpBusqueda.Controls.Add(lblBuscar);
            flpBusqueda.Controls.Add(txtBuscar);
            flpBusqueda.Controls.Add(btnBuscar);
            flpBusqueda.Controls.Add(btnLimpiarBusqueda);
            flpBusqueda.Dock = DockStyle.Top;
            flpBusqueda.Location = new Point(14, 12);
            flpBusqueda.Name = "flpBusqueda";
            flpBusqueda.Padding = new Padding(10, 8, 10, 8);
            flpBusqueda.Size = new Size(996, 46);
            flpBusqueda.TabIndex = 0;
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBuscar.Location = new Point(13, 15);
            lblBuscar.Margin = new Padding(3, 7, 6, 4);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(230, 15);
            lblBuscar.TabIndex = 0;
            lblBuscar.Text = "Buscar por documento, nombre o correo:";
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(252, 11);
            txtBuscar.Margin = new Padding(3, 3, 8, 4);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(256, 23);
            txtBuscar.TabIndex = 1;
            txtBuscar.KeyDown += txtBuscar_KeyDown;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.FromArgb(37, 99, 235);
            btnBuscar.FlatAppearance.BorderSize = 0;
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBuscar.ForeColor = Color.White;
            btnBuscar.Location = new Point(519, 9);
            btnBuscar.Margin = new Padding(3, 1, 6, 3);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(92, 28);
            btnBuscar.TabIndex = 2;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnLimpiarBusqueda
            // 
            btnLimpiarBusqueda.BackColor = Color.FromArgb(100, 116, 139);
            btnLimpiarBusqueda.FlatAppearance.BorderSize = 0;
            btnLimpiarBusqueda.FlatStyle = FlatStyle.Flat;
            btnLimpiarBusqueda.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLimpiarBusqueda.ForeColor = Color.White;
            btnLimpiarBusqueda.Location = new Point(620, 9);
            btnLimpiarBusqueda.Margin = new Padding(3, 1, 3, 3);
            btnLimpiarBusqueda.Name = "btnLimpiarBusqueda";
            btnLimpiarBusqueda.Size = new Size(94, 28);
            btnLimpiarBusqueda.TabIndex = 3;
            btnLimpiarBusqueda.Text = "Ver todos";
            btnLimpiarBusqueda.UseVisualStyleBackColor = false;
            btnLimpiarBusqueda.Click += btnLimpiarBusqueda_Click;
            // 
            // splitPrincipal
            // 
            splitPrincipal.BackColor = Color.FromArgb(245, 242, 236);
            splitPrincipal.Dock = DockStyle.Fill;
            splitPrincipal.Location = new Point(14, 58);
            splitPrincipal.Name = "splitPrincipal";
            // 
            // splitPrincipal.Panel1
            // 
            splitPrincipal.Panel1.Controls.Add(splitIzquierdo);
            splitPrincipal.Panel1.Padding = new Padding(0, 8, 4, 0);
            // 
            // splitPrincipal.Panel2
            // 
            splitPrincipal.Panel2.Controls.Add(pnlCardFormulario);
            splitPrincipal.Panel2.Padding = new Padding(4, 8, 0, 0);
            splitPrincipal.Size = new Size(996, 566);
            splitPrincipal.SplitterDistance = 600;
            splitPrincipal.SplitterWidth = 8;
            splitPrincipal.TabIndex = 1;
            // 
            // splitIzquierdo
            // 
            splitIzquierdo.BackColor = Color.FromArgb(245, 242, 236);
            splitIzquierdo.Dock = DockStyle.Fill;
            splitIzquierdo.Location = new Point(0, 8);
            splitIzquierdo.Name = "splitIzquierdo";
            splitIzquierdo.Orientation = Orientation.Horizontal;
            // 
            // splitIzquierdo.Panel1
            // 
            splitIzquierdo.Panel1.Controls.Add(pnlListadoClientes);
            // 
            // splitIzquierdo.Panel2
            // 
            splitIzquierdo.Panel2.Controls.Add(pnlHistorial);
            splitIzquierdo.Size = new Size(596, 558);
            splitIzquierdo.SplitterDistance = 312;
            splitIzquierdo.SplitterWidth = 8;
            splitIzquierdo.TabIndex = 0;
            // 
            // pnlListadoClientes
            // 
            pnlListadoClientes.BackColor = Color.White;
            pnlListadoClientes.BorderStyle = BorderStyle.FixedSingle;
            pnlListadoClientes.Controls.Add(dgvClientes);
            pnlListadoClientes.Dock = DockStyle.Fill;
            pnlListadoClientes.Location = new Point(0, 0);
            pnlListadoClientes.Name = "pnlListadoClientes";
            pnlListadoClientes.Padding = new Padding(8);
            pnlListadoClientes.Size = new Size(596, 312);
            pnlListadoClientes.TabIndex = 0;
            // 
            // dgvClientes
            // 
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.AllowUserToDeleteRows = false;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.BackgroundColor = Color.White;
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClientes.Dock = DockStyle.Fill;
            dgvClientes.Location = new Point(8, 8);
            dgvClientes.MultiSelect = false;
            dgvClientes.Name = "dgvClientes";
            dgvClientes.ReadOnly = true;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.Size = new Size(578, 294);
            dgvClientes.TabIndex = 0;
            dgvClientes.CellClick += dgvClientes_CellClick;
            // 
            // pnlHistorial
            // 
            pnlHistorial.BackColor = Color.White;
            pnlHistorial.BorderStyle = BorderStyle.FixedSingle;
            pnlHistorial.Controls.Add(dgvHistorial);
            pnlHistorial.Controls.Add(lblResumenHist);
            pnlHistorial.Dock = DockStyle.Fill;
            pnlHistorial.Location = new Point(0, 0);
            pnlHistorial.Name = "pnlHistorial";
            pnlHistorial.Padding = new Padding(8);
            pnlHistorial.Size = new Size(596, 238);
            pnlHistorial.TabIndex = 0;
            // 
            // dgvHistorial
            // 
            dgvHistorial.AllowUserToAddRows = false;
            dgvHistorial.AllowUserToDeleteRows = false;
            dgvHistorial.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistorial.BackgroundColor = Color.White;
            dgvHistorial.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHistorial.Dock = DockStyle.Fill;
            dgvHistorial.Location = new Point(8, 36);
            dgvHistorial.MultiSelect = false;
            dgvHistorial.Name = "dgvHistorial";
            dgvHistorial.ReadOnly = true;
            dgvHistorial.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHistorial.Size = new Size(578, 192);
            dgvHistorial.TabIndex = 1;
            // 
            // lblResumenHist
            // 
            lblResumenHist.AutoEllipsis = true;
            lblResumenHist.Dock = DockStyle.Top;
            lblResumenHist.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblResumenHist.Location = new Point(8, 8);
            lblResumenHist.Name = "lblResumenHist";
            lblResumenHist.Padding = new Padding(4, 4, 4, 4);
            lblResumenHist.Size = new Size(578, 28);
            lblResumenHist.TabIndex = 0;
            lblResumenHist.Text = "Historial de estadías del huésped";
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
            pnlCardFormulario.Size = new Size(384, 558);
            pnlCardFormulario.TabIndex = 0;
            // 
            // pnlFormulario
            // 
            pnlFormulario.AutoScroll = true;
            pnlFormulario.AutoScrollMinSize = new Size(334, 556);
            pnlFormulario.BackColor = Color.White;
            pnlFormulario.BorderStyle = BorderStyle.None;
            pnlFormulario.Controls.Add(btnGuardar);
            pnlFormulario.Controls.Add(btnNuevo);
            pnlFormulario.Controls.Add(chkFrecuente);
            pnlFormulario.Controls.Add(txtPreferencias);
            pnlFormulario.Controls.Add(dtpFechaNacimiento);
            pnlFormulario.Controls.Add(txtDireccion);
            pnlFormulario.Controls.Add(txtTelEmergencia);
            pnlFormulario.Controls.Add(txtTelefono);
            pnlFormulario.Controls.Add(txtEmail);
            pnlFormulario.Controls.Add(txtNacionalidad);
            pnlFormulario.Controls.Add(txtApellidos);
            pnlFormulario.Controls.Add(txtNombres);
            pnlFormulario.Controls.Add(txtDoc);
            pnlFormulario.Controls.Add(cboTipoDoc);
            pnlFormulario.Controls.Add(lblPreferencias);
            pnlFormulario.Controls.Add(lblFechaNacimiento);
            pnlFormulario.Controls.Add(lblDireccion);
            pnlFormulario.Controls.Add(lblTelEmergencia);
            pnlFormulario.Controls.Add(lblTelefono);
            pnlFormulario.Controls.Add(lblEmail);
            pnlFormulario.Controls.Add(lblNacionalidad);
            pnlFormulario.Controls.Add(lblApellidos);
            pnlFormulario.Controls.Add(lblNombres);
            pnlFormulario.Controls.Add(lblNumDoc);
            pnlFormulario.Controls.Add(lblTipoDoc);
            pnlFormulario.Controls.Add(lblTituloForm);
            pnlFormulario.Dock = DockStyle.Fill;
            pnlFormulario.Location = new Point(2, 2);
            pnlFormulario.Name = "pnlFormulario";
            pnlFormulario.Padding = new Padding(10);
            pnlFormulario.Size = new Size(378, 552);
            pnlFormulario.TabIndex = 0;
            // 
            // btnGuardar
            // 
            btnGuardar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnGuardar.BackColor = Color.FromArgb(37, 99, 235);
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(128, 504);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(228, 36);
            btnGuardar.TabIndex = 25;
            btnGuardar.Text = "Guardar cliente";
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
            btnNuevo.Location = new Point(16, 504);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(104, 36);
            btnNuevo.TabIndex = 24;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = false;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // chkFrecuente
            // 
            chkFrecuente.AutoSize = true;
            chkFrecuente.Location = new Point(138, 466);
            chkFrecuente.Name = "chkFrecuente";
            chkFrecuente.Size = new Size(192, 19);
            chkFrecuente.TabIndex = 23;
            chkFrecuente.Text = "Cliente frecuente (10% desc.)";
            chkFrecuente.UseVisualStyleBackColor = true;
            // 
            // txtPreferencias
            // 
            txtPreferencias.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPreferencias.Location = new Point(138, 428);
            txtPreferencias.Name = "txtPreferencias";
            txtPreferencias.Size = new Size(218, 23);
            txtPreferencias.TabIndex = 22;
            // 
            // dtpFechaNacimiento
            // 
            dtpFechaNacimiento.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dtpFechaNacimiento.Checked = false;
            dtpFechaNacimiento.Format = DateTimePickerFormat.Short;
            dtpFechaNacimiento.Location = new Point(138, 392);
            dtpFechaNacimiento.Name = "dtpFechaNacimiento";
            dtpFechaNacimiento.ShowCheckBox = true;
            dtpFechaNacimiento.Size = new Size(218, 23);
            dtpFechaNacimiento.TabIndex = 21;
            // 
            // txtDireccion
            // 
            txtDireccion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDireccion.Location = new Point(138, 356);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(218, 23);
            txtDireccion.TabIndex = 19;
            // 
            // txtTelEmergencia
            // 
            txtTelEmergencia.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTelEmergencia.Location = new Point(138, 320);
            txtTelEmergencia.Name = "txtTelEmergencia";
            txtTelEmergencia.Size = new Size(218, 23);
            txtTelEmergencia.TabIndex = 18;
            // 
            // txtTelefono
            // 
            txtTelefono.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTelefono.Location = new Point(138, 284);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(218, 23);
            txtTelefono.TabIndex = 17;
            // 
            // txtEmail
            // 
            txtEmail.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtEmail.Location = new Point(138, 248);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(218, 23);
            txtEmail.TabIndex = 16;
            // 
            // txtNacionalidad
            // 
            txtNacionalidad.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtNacionalidad.Location = new Point(138, 212);
            txtNacionalidad.Name = "txtNacionalidad";
            txtNacionalidad.Size = new Size(218, 23);
            txtNacionalidad.TabIndex = 15;
            txtNacionalidad.Text = "Costarricense";
            // 
            // txtApellidos
            // 
            txtApellidos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtApellidos.Location = new Point(138, 176);
            txtApellidos.Name = "txtApellidos";
            txtApellidos.Size = new Size(218, 23);
            txtApellidos.TabIndex = 14;
            // 
            // txtNombres
            // 
            txtNombres.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtNombres.Location = new Point(138, 140);
            txtNombres.Name = "txtNombres";
            txtNombres.Size = new Size(218, 23);
            txtNombres.TabIndex = 13;
            // 
            // txtDoc
            // 
            txtDoc.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDoc.Location = new Point(138, 104);
            txtDoc.Name = "txtDoc";
            txtDoc.Size = new Size(218, 23);
            txtDoc.TabIndex = 12;
            // 
            // cboTipoDoc
            // 
            cboTipoDoc.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboTipoDoc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipoDoc.FormattingEnabled = true;
            cboTipoDoc.Items.AddRange(new object[] { "Cedula", "DNI", "Pasaporte" });
            cboTipoDoc.Location = new Point(138, 68);
            cboTipoDoc.Name = "cboTipoDoc";
            cboTipoDoc.Size = new Size(218, 23);
            cboTipoDoc.TabIndex = 11;
            // 
            // lblPreferencias
            // 
            lblPreferencias.AutoSize = true;
            lblPreferencias.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPreferencias.Location = new Point(16, 431);
            lblPreferencias.Name = "lblPreferencias";
            lblPreferencias.Size = new Size(84, 15);
            lblPreferencias.TabIndex = 11;
            lblPreferencias.Text = "Preferencias:";
            // 
            // lblFechaNacimiento
            // 
            lblFechaNacimiento.AutoSize = true;
            lblFechaNacimiento.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFechaNacimiento.Location = new Point(16, 395);
            lblFechaNacimiento.Name = "lblFechaNacimiento";
            lblFechaNacimiento.Size = new Size(74, 15);
            lblFechaNacimiento.TabIndex = 10;
            lblFechaNacimiento.Text = "Fecha nac.:";
            // 
            // lblDireccion
            // 
            lblDireccion.AutoSize = true;
            lblDireccion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDireccion.Location = new Point(16, 359);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(65, 15);
            lblDireccion.TabIndex = 9;
            lblDireccion.Text = "Dirección:";
            // 
            // lblTelEmergencia
            // 
            lblTelEmergencia.AutoSize = true;
            lblTelEmergencia.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTelEmergencia.Location = new Point(16, 323);
            lblTelEmergencia.Name = "lblTelEmergencia";
            lblTelEmergencia.Size = new Size(105, 15);
            lblTelEmergencia.TabIndex = 8;
            lblTelEmergencia.Text = "Tel. emergencia:";
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTelefono.Location = new Point(16, 287);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(61, 15);
            lblTelefono.TabIndex = 7;
            lblTelefono.Text = "Teléfono:";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEmail.Location = new Point(16, 251);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(49, 15);
            lblEmail.TabIndex = 6;
            lblEmail.Text = "Correo:";
            // 
            // lblNacionalidad
            // 
            lblNacionalidad.AutoSize = true;
            lblNacionalidad.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNacionalidad.Location = new Point(16, 215);
            lblNacionalidad.Name = "lblNacionalidad";
            lblNacionalidad.Size = new Size(88, 15);
            lblNacionalidad.TabIndex = 5;
            lblNacionalidad.Text = "Nacionalidad:";
            // 
            // lblApellidos
            // 
            lblApellidos.AutoSize = true;
            lblApellidos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblApellidos.Location = new Point(16, 179);
            lblApellidos.Name = "lblApellidos";
            lblApellidos.Size = new Size(64, 15);
            lblApellidos.TabIndex = 4;
            lblApellidos.Text = "Apellidos:";
            // 
            // lblNombres
            // 
            lblNombres.AutoSize = true;
            lblNombres.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNombres.Location = new Point(16, 143);
            lblNombres.Name = "lblNombres";
            lblNombres.Size = new Size(64, 15);
            lblNombres.TabIndex = 3;
            lblNombres.Text = "Nombres:";
            // 
            // lblNumDoc
            // 
            lblNumDoc.AutoSize = true;
            lblNumDoc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNumDoc.Location = new Point(16, 107);
            lblNumDoc.Name = "lblNumDoc";
            lblNumDoc.Size = new Size(99, 15);
            lblNumDoc.TabIndex = 2;
            lblNumDoc.Text = "No. documento:";
            // 
            // lblTipoDoc
            // 
            lblTipoDoc.AutoSize = true;
            lblTipoDoc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTipoDoc.Location = new Point(16, 71);
            lblTipoDoc.Name = "lblTipoDoc";
            lblTipoDoc.Size = new Size(66, 15);
            lblTipoDoc.TabIndex = 1;
            lblTipoDoc.Text = "Tipo doc.:";
            // 
            // lblTituloForm
            // 
            lblTituloForm.AutoSize = true;
            lblTituloForm.Font = new Font("Georgia", 12F);
            lblTituloForm.ForeColor = Color.FromArgb(30, 41, 59);
            lblTituloForm.Location = new Point(16, 18);
            lblTituloForm.Name = "lblTituloForm";
            lblTituloForm.Size = new Size(138, 20);
            lblTituloForm.TabIndex = 0;
            lblTituloForm.Text = "Datos del cliente";
            // 
            // FrmClientes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 242, 236);
            ClientSize = new Size(1024, 638);
            Controls.Add(splitPrincipal);
            Controls.Add(flpBusqueda);
            Name = "FrmClientes";
            Padding = new Padding(14, 12, 14, 14);
            Text = "Gestión de clientes y huéspedes";
            Load += FrmClientes_Load;
            flpBusqueda.ResumeLayout(false);
            flpBusqueda.PerformLayout();
            splitPrincipal.Panel1.ResumeLayout(false);
            splitPrincipal.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitPrincipal).EndInit();
            splitPrincipal.ResumeLayout(false);
            splitIzquierdo.Panel1.ResumeLayout(false);
            splitIzquierdo.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitIzquierdo).EndInit();
            splitIzquierdo.ResumeLayout(false);
            pnlListadoClientes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            pnlHistorial.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHistorial).EndInit();
            pnlCardFormulario.ResumeLayout(false);
            pnlFormulario.ResumeLayout(false);
            pnlFormulario.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel flpBusqueda;
        private Button btnLimpiarBusqueda;
        private Button btnBuscar;
        private TextBox txtBuscar;
        private Label lblBuscar;
        private SplitContainer splitPrincipal;
        private SplitContainer splitIzquierdo;
        private Panel pnlListadoClientes;
        private DataGridView dgvClientes;
        private Panel pnlHistorial;
        private DataGridView dgvHistorial;
        private Label lblResumenHist;
        private Panel pnlCardFormulario;
        private Panel pnlFormulario;
        private Button btnGuardar;
        private Button btnNuevo;
        private CheckBox chkFrecuente;
        private TextBox txtPreferencias;
        private DateTimePicker dtpFechaNacimiento;
        private TextBox txtDireccion;
        private TextBox txtTelEmergencia;
        private TextBox txtTelefono;
        private TextBox txtEmail;
        private TextBox txtNacionalidad;
        private TextBox txtApellidos;
        private TextBox txtNombres;
        private TextBox txtDoc;
        private ComboBox cboTipoDoc;
        private Label lblPreferencias;
        private Label lblFechaNacimiento;
        private Label lblDireccion;
        private Label lblTelEmergencia;
        private Label lblTelefono;
        private Label lblEmail;
        private Label lblNacionalidad;
        private Label lblApellidos;
        private Label lblNombres;
        private Label lblNumDoc;
        private Label lblTipoDoc;
        private Label lblTituloForm;
    }
}
