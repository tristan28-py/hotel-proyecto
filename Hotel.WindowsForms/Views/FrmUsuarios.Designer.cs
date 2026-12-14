namespace Hotel.WindowsForms.Views
{
    partial class FrmUsuarios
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
            dgvUsuarios = new DataGridView();
            pnlCardFormulario = new Panel();
            pnlFormulario = new Panel();
            btnEliminar = new Button();
            btnDesactivar = new Button();
            btnActivar = new Button();
            btnCrear = new Button();
            cboCliente = new ComboBox();
            lblCliente = new Label();
            cboRol = new ComboBox();
            txtNombreCompleto = new TextBox();
            txtPassword = new TextBox();
            txtUsername = new TextBox();
            lblRol = new Label();
            lblNombreCompleto = new Label();
            lblPass = new Label();
            lblUser = new Label();
            lblSubtitulo = new Label();
            pnlEncabezado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitPrincipal).BeginInit();
            splitPrincipal.Panel1.SuspendLayout();
            splitPrincipal.Panel2.SuspendLayout();
            splitPrincipal.SuspendLayout();
            pnlListado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).BeginInit();
            pnlCardFormulario.SuspendLayout();
            pnlFormulario.SuspendLayout();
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
            lblTitulo.ForeColor = Color.FromArgb(15, 30, 54);
            lblTitulo.Location = new Point(0, 5);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(340, 26);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Administración de usuarios y roles";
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
            splitPrincipal.Size = new Size(996, 572);
            splitPrincipal.SplitterDistance = 604;
            splitPrincipal.SplitterWidth = 8;
            splitPrincipal.TabIndex = 1;
            // 
            // pnlListado
            // 
            pnlListado.BackColor = Color.White;
            pnlListado.BorderStyle = BorderStyle.FixedSingle;
            pnlListado.Controls.Add(dgvUsuarios);
            pnlListado.Dock = DockStyle.Fill;
            pnlListado.Location = new Point(0, 6);
            pnlListado.Name = "pnlListado";
            pnlListado.Padding = new Padding(8);
            pnlListado.Size = new Size(600, 566);
            pnlListado.TabIndex = 0;
            // 
            // dgvUsuarios
            // 
            dgvUsuarios.AllowUserToAddRows = false;
            dgvUsuarios.AllowUserToDeleteRows = false;
            dgvUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsuarios.BackgroundColor = Color.White;
            dgvUsuarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsuarios.Dock = DockStyle.Fill;
            dgvUsuarios.Location = new Point(8, 8);
            dgvUsuarios.MultiSelect = false;
            dgvUsuarios.Name = "dgvUsuarios";
            dgvUsuarios.ReadOnly = true;
            dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsuarios.Size = new Size(582, 548);
            dgvUsuarios.TabIndex = 0;
            dgvUsuarios.CellClick += dgvUsuarios_CellClick;
            dgvUsuarios.SelectionChanged += dgvUsuarios_SelectionChanged;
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
            pnlCardFormulario.Size = new Size(380, 566);
            pnlCardFormulario.TabIndex = 0;
            // 
            // pnlFormulario
            // 
            pnlFormulario.AutoScroll = true;
            pnlFormulario.AutoScrollMinSize = new Size(336, 380);
            pnlFormulario.BackColor = Color.White;
            pnlFormulario.BorderStyle = BorderStyle.None;
            pnlFormulario.Controls.Add(btnEliminar);
            pnlFormulario.Controls.Add(btnDesactivar);
            pnlFormulario.Controls.Add(btnActivar);
            pnlFormulario.Controls.Add(btnCrear);
            pnlFormulario.Controls.Add(cboCliente);
            pnlFormulario.Controls.Add(lblCliente);
            pnlFormulario.Controls.Add(cboRol);
            pnlFormulario.Controls.Add(txtNombreCompleto);
            pnlFormulario.Controls.Add(txtPassword);
            pnlFormulario.Controls.Add(txtUsername);
            pnlFormulario.Controls.Add(lblRol);
            pnlFormulario.Controls.Add(lblNombreCompleto);
            pnlFormulario.Controls.Add(lblPass);
            pnlFormulario.Controls.Add(lblUser);
            pnlFormulario.Controls.Add(lblSubtitulo);
            pnlFormulario.Dock = DockStyle.Fill;
            pnlFormulario.Location = new Point(2, 2);
            pnlFormulario.Name = "pnlFormulario";
            pnlFormulario.Padding = new Padding(10);
            pnlFormulario.Size = new Size(374, 560);
            pnlFormulario.TabIndex = 0;
            // 
            // btnEliminar
            // 
            btnEliminar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnEliminar.BackColor = Color.FromArgb(153, 27, 27);
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(16, 330);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(330, 34);
            btnEliminar.TabIndex = 14;
            btnEliminar.Text = "Eliminar seleccionado";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnDesactivar
            // 
            btnDesactivar.BackColor = Color.FromArgb(185, 28, 28);
            btnDesactivar.FlatAppearance.BorderSize = 0;
            btnDesactivar.FlatStyle = FlatStyle.Flat;
            btnDesactivar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDesactivar.ForeColor = Color.White;
            btnDesactivar.Location = new Point(178, 286);
            btnDesactivar.Name = "btnDesactivar";
            btnDesactivar.Size = new Size(156, 34);
            btnDesactivar.TabIndex = 13;
            btnDesactivar.Text = "Desactivar seleccionado";
            btnDesactivar.UseVisualStyleBackColor = false;
            btnDesactivar.Click += btnDesactivar_Click;
            // 
            // btnActivar
            // 
            btnActivar.BackColor = Color.FromArgb(21, 128, 61);
            btnActivar.FlatAppearance.BorderSize = 0;
            btnActivar.FlatStyle = FlatStyle.Flat;
            btnActivar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnActivar.ForeColor = Color.White;
            btnActivar.Location = new Point(16, 286);
            btnActivar.Name = "btnActivar";
            btnActivar.Size = new Size(154, 34);
            btnActivar.TabIndex = 12;
            btnActivar.Text = "Activar seleccionado";
            btnActivar.UseVisualStyleBackColor = false;
            btnActivar.Click += btnActivar_Click;
            // 
            // btnCrear
            // 
            btnCrear.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnCrear.BackColor = Color.FromArgb(15, 30, 54);
            btnCrear.FlatAppearance.BorderSize = 0;
            btnCrear.FlatStyle = FlatStyle.Flat;
            btnCrear.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCrear.ForeColor = Color.White;
            btnCrear.Location = new Point(16, 236);
            btnCrear.Name = "btnCrear";
            btnCrear.Size = new Size(330, 38);
            btnCrear.TabIndex = 11;
            btnCrear.Text = "Crear cuenta de usuario";
            btnCrear.UseVisualStyleBackColor = false;
            btnCrear.Click += btnCrear_Click;
            // 
            // cboCliente
            // 
            cboCliente.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCliente.FormattingEnabled = true;
            cboCliente.Location = new Point(140, 224);
            cboCliente.Name = "cboCliente";
            cboCliente.Size = new Size(206, 23);
            cboCliente.TabIndex = 10;
            cboCliente.Visible = false;
            cboCliente.SelectionChangeCommitted += cboCliente_SelectionChangeCommitted;
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCliente.Location = new Point(18, 227);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(55, 17);
            lblCliente.TabIndex = 9;
            lblCliente.Text = "Cliente:";
            lblCliente.Visible = false;
            // 
            // cboRol
            // 
            cboRol.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRol.FormattingEnabled = true;
            cboRol.Items.AddRange(new object[] { "Recepcionista", "Administrador", "Cliente" });
            cboRol.Location = new Point(140, 184);
            cboRol.Name = "cboRol";
            cboRol.Size = new Size(206, 23);
            cboRol.TabIndex = 8;
            cboRol.SelectedIndexChanged += cboRol_SelectedIndexChanged;
            // 
            // txtNombreCompleto
            // 
            txtNombreCompleto.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtNombreCompleto.Location = new Point(140, 144);
            txtNombreCompleto.Name = "txtNombreCompleto";
            txtNombreCompleto.Size = new Size(206, 23);
            txtNombreCompleto.TabIndex = 7;
            // 
            // txtPassword
            // 
            txtPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPassword.Location = new Point(140, 104);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(206, 23);
            txtPassword.TabIndex = 6;
            // 
            // txtUsername
            // 
            txtUsername.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtUsername.Location = new Point(140, 64);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(206, 23);
            txtUsername.TabIndex = 5;
            // 
            // lblRol
            // 
            lblRol.AutoSize = true;
            lblRol.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRol.Location = new Point(18, 187);
            lblRol.Name = "lblRol";
            lblRol.Size = new Size(33, 17);
            lblRol.TabIndex = 4;
            lblRol.Text = "Rol:";
            // 
            // lblNombreCompleto
            // 
            lblNombreCompleto.AutoSize = true;
            lblNombreCompleto.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblNombreCompleto.Location = new Point(18, 147);
            lblNombreCompleto.Name = "lblNombreCompleto";
            lblNombreCompleto.Size = new Size(62, 17);
            lblNombreCompleto.TabIndex = 3;
            lblNombreCompleto.Text = "Nombre:";
            // 
            // lblPass
            // 
            lblPass.AutoSize = true;
            lblPass.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPass.Location = new Point(18, 107);
            lblPass.Name = "lblPass";
            lblPass.Size = new Size(80, 17);
            lblPass.TabIndex = 2;
            lblPass.Text = "Contraseña:";
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblUser.Location = new Point(18, 67);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(57, 17);
            lblUser.TabIndex = 1;
            lblUser.Text = "Usuario:";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Georgia", 11.5F);
            lblSubtitulo.ForeColor = Color.FromArgb(15, 30, 54);
            lblSubtitulo.Location = new Point(18, 18);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(118, 20);
            lblSubtitulo.TabIndex = 0;
            lblSubtitulo.Text = "Nuevo usuario";
            // 
            // FrmUsuarios
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 242, 236);
            ClientSize = new Size(1024, 638);
            Controls.Add(splitPrincipal);
            Controls.Add(pnlEncabezado);
            Name = "FrmUsuarios";
            Padding = new Padding(14, 12, 14, 14);
            Text = "Administración de usuarios";
            Load += FrmUsuarios_Load;
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            splitPrincipal.Panel1.ResumeLayout(false);
            splitPrincipal.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitPrincipal).EndInit();
            splitPrincipal.ResumeLayout(false);
            pnlListado.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).EndInit();
            pnlCardFormulario.ResumeLayout(false);
            pnlFormulario.ResumeLayout(false);
            pnlFormulario.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblTitulo;
        private SplitContainer splitPrincipal;
        private Panel pnlListado;
        private DataGridView dgvUsuarios;
        private Panel pnlCardFormulario;
        private Panel pnlFormulario;
        private Button btnEliminar;
        private Button btnDesactivar;
        private Button btnActivar;
        private Button btnCrear;
        private ComboBox cboCliente;
        private Label lblCliente;
        private ComboBox cboRol;
        private TextBox txtNombreCompleto;
        private TextBox txtPassword;
        private TextBox txtUsername;
        private Label lblRol;
        private Label lblNombreCompleto;
        private Label lblPass;
        private Label lblUser;
        private Label lblSubtitulo;
    }
}
