namespace Hotel.WindowsForms.Views
{
    partial class FrmLogin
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
            pnlMarca = new Panel();
            btnDemoCliente = new Button();
            btnDemoRecep = new Button();
            btnDemoAdmin = new Button();
            lblAccesosDemo = new Label();
            lblDescripcionMarca = new Label();
            pnlLineaDorada = new Panel();
            lblSubtituloMarca = new Label();
            lblNombreHotel = new Label();
            pnlDerecho = new Panel();
            tabAuth = new TabControl();
            tabLogin = new TabPage();
            lblEstadoApi = new Label();
            txtApiUrl = new TextBox();
            lblApiUrl = new Label();
            btnIngresar = new Button();
            txtPassword = new TextBox();
            lblPassword = new Label();
            txtUsuario = new TextBox();
            lblUsuario = new Label();
            lblBienvenida = new Label();
            tabRegistro = new TabPage();
            btnRegistrar = new Button();
            txtRegPass = new TextBox();
            txtRegUser = new TextBox();
            txtRegTel = new TextBox();
            txtRegEmail = new TextBox();
            txtRegApellidos = new TextBox();
            txtRegNombres = new TextBox();
            txtRegNumDoc = new TextBox();
            cboRegTipoDoc = new ComboBox();
            lblRegPass = new Label();
            lblRegUser = new Label();
            lblRegTel = new Label();
            lblRegEmail = new Label();
            lblRegApellidos = new Label();
            lblRegNombres = new Label();
            lblRegDoc = new Label();
            pnlMarca.SuspendLayout();
            pnlDerecho.SuspendLayout();
            tabAuth.SuspendLayout();
            tabLogin.SuspendLayout();
            tabRegistro.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMarca
            // 
            pnlMarca.BackColor = Color.FromArgb(26, 44, 38);
            pnlMarca.Controls.Add(btnDemoCliente);
            pnlMarca.Controls.Add(btnDemoRecep);
            pnlMarca.Controls.Add(btnDemoAdmin);
            pnlMarca.Controls.Add(lblAccesosDemo);
            pnlMarca.Controls.Add(lblDescripcionMarca);
            pnlMarca.Controls.Add(pnlLineaDorada);
            pnlMarca.Controls.Add(lblSubtituloMarca);
            pnlMarca.Controls.Add(lblNombreHotel);
            pnlMarca.Dock = DockStyle.Left;
            pnlMarca.Location = new Point(0, 0);
            pnlMarca.Name = "pnlMarca";
            pnlMarca.Size = new Size(460, 636);
            pnlMarca.TabIndex = 0;
            // 
            // btnDemoCliente
            // 
            btnDemoCliente.BackColor = Color.FromArgb(31, 53, 46);
            btnDemoCliente.FlatAppearance.BorderColor = Color.FromArgb(140, 160, 152);
            btnDemoCliente.FlatStyle = FlatStyle.Flat;
            btnDemoCliente.Font = new Font("Segoe UI", 8.5F);
            btnDemoCliente.ForeColor = Color.FromArgb(245, 242, 236);
            btnDemoCliente.Location = new Point(304, 574);
            btnDemoCliente.Name = "btnDemoCliente";
            btnDemoCliente.Size = new Size(122, 32);
            btnDemoCliente.TabIndex = 7;
            btnDemoCliente.Text = "Huésped";
            btnDemoCliente.UseVisualStyleBackColor = false;
            btnDemoCliente.Click += btnDemoCliente_Click;
            // 
            // btnDemoRecep
            // 
            btnDemoRecep.BackColor = Color.FromArgb(31, 53, 46);
            btnDemoRecep.FlatAppearance.BorderColor = Color.FromArgb(140, 160, 152);
            btnDemoRecep.FlatStyle = FlatStyle.Flat;
            btnDemoRecep.Font = new Font("Segoe UI", 8.5F);
            btnDemoRecep.ForeColor = Color.FromArgb(245, 242, 236);
            btnDemoRecep.Location = new Point(170, 574);
            btnDemoRecep.Name = "btnDemoRecep";
            btnDemoRecep.Size = new Size(124, 32);
            btnDemoRecep.TabIndex = 6;
            btnDemoRecep.Text = "Recepción";
            btnDemoRecep.UseVisualStyleBackColor = false;
            btnDemoRecep.Click += btnDemoRecep_Click;
            // 
            // btnDemoAdmin
            // 
            btnDemoAdmin.BackColor = Color.FromArgb(31, 53, 46);
            btnDemoAdmin.FlatAppearance.BorderColor = Color.FromArgb(186, 150, 108);
            btnDemoAdmin.FlatStyle = FlatStyle.Flat;
            btnDemoAdmin.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnDemoAdmin.ForeColor = Color.FromArgb(245, 242, 236);
            btnDemoAdmin.Location = new Point(34, 574);
            btnDemoAdmin.Name = "btnDemoAdmin";
            btnDemoAdmin.Size = new Size(126, 32);
            btnDemoAdmin.TabIndex = 5;
            btnDemoAdmin.Text = "Administrador";
            btnDemoAdmin.UseVisualStyleBackColor = false;
            btnDemoAdmin.Click += btnDemoAdmin_Click;
            // 
            // lblAccesosDemo
            // 
            lblAccesosDemo.AutoSize = true;
            lblAccesosDemo.BackColor = Color.Transparent;
            lblAccesosDemo.Font = new Font("Segoe UI", 8.25F);
            lblAccesosDemo.ForeColor = Color.FromArgb(224, 218, 206);
            lblAccesosDemo.Location = new Point(34, 550);
            lblAccesosDemo.Name = "lblAccesosDemo";
            lblAccesosDemo.Size = new Size(134, 15);
            lblAccesosDemo.TabIndex = 4;
            lblAccesosDemo.Text = "Cargar cuenta de prueba:";
            // 
            // lblDescripcionMarca
            // 
            lblDescripcionMarca.AutoSize = true;
            lblDescripcionMarca.BackColor = Color.Transparent;
            lblDescripcionMarca.Font = new Font("Segoe UI", 9.5F);
            lblDescripcionMarca.ForeColor = Color.FromArgb(236, 232, 224);
            lblDescripcionMarca.Location = new Point(34, 480);
            lblDescripcionMarca.MaximumSize = new Size(392, 0);
            lblDescripcionMarca.Name = "lblDescripcionMarca";
            lblDescripcionMarca.Size = new Size(380, 48);
            lblDescripcionMarca.TabIndex = 3;
            lblDescripcionMarca.Text = "Reservaciones, recepción, habitaciones y cocina costera en un mismo espacio.";
            // 
            // pnlLineaDorada
            // 
            pnlLineaDorada.BackColor = Color.FromArgb(196, 160, 118);
            pnlLineaDorada.Location = new Point(34, 466);
            pnlLineaDorada.Name = "pnlLineaDorada";
            pnlLineaDorada.Size = new Size(48, 2);
            pnlLineaDorada.TabIndex = 2;
            // 
            // lblSubtituloMarca
            // 
            lblSubtituloMarca.AutoSize = true;
            lblSubtituloMarca.BackColor = Color.Transparent;
            lblSubtituloMarca.Font = new Font("Segoe UI", 9.25F);
            lblSubtituloMarca.ForeColor = Color.FromArgb(232, 222, 206);
            lblSubtituloMarca.Location = new Point(34, 438);
            lblSubtituloMarca.Name = "lblSubtituloMarca";
            lblSubtituloMarca.Size = new Size(192, 17);
            lblSubtituloMarca.TabIndex = 1;
            lblSubtituloMarca.Text = "Playa Conchal · Guanacaste, Costa Rica";
            // 
            // lblNombreHotel
            // 
            lblNombreHotel.AutoSize = true;
            lblNombreHotel.BackColor = Color.Transparent;
            lblNombreHotel.Font = new Font("Georgia", 24F);
            lblNombreHotel.ForeColor = Color.White;
            lblNombreHotel.Location = new Point(30, 392);
            lblNombreHotel.Name = "lblNombreHotel";
            lblNombreHotel.Size = new Size(310, 40);
            lblNombreHotel.TabIndex = 0;
            lblNombreHotel.Text = "Hotel Costa Dorada";
            // 
            // pnlDerecho
            // 
            pnlDerecho.BackColor = Color.White;
            pnlDerecho.Controls.Add(tabAuth);
            pnlDerecho.Dock = DockStyle.Fill;
            pnlDerecho.Location = new Point(460, 0);
            pnlDerecho.Name = "pnlDerecho";
            pnlDerecho.Padding = new Padding(32, 24, 32, 24);
            pnlDerecho.Size = new Size(560, 636);
            pnlDerecho.TabIndex = 1;
            // 
            // tabAuth
            // 
            tabAuth.Controls.Add(tabLogin);
            tabAuth.Controls.Add(tabRegistro);
            tabAuth.Dock = DockStyle.Fill;
            tabAuth.Font = new Font("Segoe UI", 9.5F);
            tabAuth.Location = new Point(26, 26);
            tabAuth.Name = "tabAuth";
            tabAuth.SelectedIndex = 0;
            tabAuth.Size = new Size(498, 558);
            tabAuth.TabIndex = 0;
            // 
            // tabLogin
            // 
            tabLogin.AutoScroll = true;
            tabLogin.BackColor = Color.White;
            tabLogin.Controls.Add(lblEstadoApi);
            tabLogin.Controls.Add(txtApiUrl);
            tabLogin.Controls.Add(lblApiUrl);
            tabLogin.Controls.Add(btnIngresar);
            tabLogin.Controls.Add(txtPassword);
            tabLogin.Controls.Add(lblPassword);
            tabLogin.Controls.Add(txtUsuario);
            tabLogin.Controls.Add(lblUsuario);
            tabLogin.Controls.Add(lblBienvenida);
            tabLogin.Location = new Point(4, 25);
            tabLogin.Name = "tabLogin";
            tabLogin.Padding = new Padding(16);
            tabLogin.Size = new Size(490, 529);
            tabLogin.TabIndex = 0;
            tabLogin.Text = "Iniciar sesión";
            // 
            // lblEstadoApi
            // 
            lblEstadoApi.AutoSize = true;
            lblEstadoApi.Font = new Font("Segoe UI", 8.75F);
            lblEstadoApi.ForeColor = Color.FromArgb(109, 103, 94);
            lblEstadoApi.Location = new Point(36, 444);
            lblEstadoApi.MaximumSize = new Size(416, 0);
            lblEstadoApi.Name = "lblEstadoApi";
            lblEstadoApi.Size = new Size(140, 15);
            lblEstadoApi.TabIndex = 8;
            lblEstadoApi.Text = "Ingrese sus credenciales para continuar.";
            // 
            // txtApiUrl
            // 
            txtApiUrl.Location = new Point(36, 406);
            txtApiUrl.Name = "txtApiUrl";
            txtApiUrl.Size = new Size(416, 24);
            txtApiUrl.TabIndex = 7;
            txtApiUrl.Text = "http://localhost:5295";
            // 
            // lblApiUrl
            // 
            lblApiUrl.AutoSize = true;
            lblApiUrl.Font = new Font("Segoe UI", 8.5F);
            lblApiUrl.ForeColor = Color.FromArgb(109, 103, 94);
            lblApiUrl.Location = new Point(36, 384);
            lblApiUrl.Name = "lblApiUrl";
            lblApiUrl.Size = new Size(132, 15);
            lblApiUrl.TabIndex = 6;
            lblApiUrl.Text = "Dirección del servidor";
            // 
            // btnIngresar
            // 
            btnIngresar.BackColor = Color.FromArgb(31, 53, 46);
            btnIngresar.FlatAppearance.BorderSize = 0;
            btnIngresar.FlatStyle = FlatStyle.Flat;
            btnIngresar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnIngresar.ForeColor = Color.FromArgb(245, 242, 236);
            btnIngresar.Location = new Point(36, 290);
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Size = new Size(416, 44);
            btnIngresar.TabIndex = 5;
            btnIngresar.Text = "Entrar";
            btnIngresar.UseVisualStyleBackColor = false;
            btnIngresar.Click += btnIngresar_Click;
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 10.5F);
            txtPassword.Location = new Point(36, 224);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '•';
            txtPassword.Size = new Size(416, 26);
            txtPassword.TabIndex = 4;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPassword.ForeColor = Color.FromArgb(35, 33, 30);
            lblPassword.Location = new Point(36, 198);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(80, 17);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "Contraseña";
            // 
            // txtUsuario
            // 
            txtUsuario.Font = new Font("Segoe UI", 10.5F);
            txtUsuario.Location = new Point(36, 146);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(416, 26);
            txtUsuario.TabIndex = 2;
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUsuario.ForeColor = Color.FromArgb(35, 33, 30);
            lblUsuario.Location = new Point(36, 120);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(57, 17);
            lblUsuario.TabIndex = 1;
            lblUsuario.Text = "Usuario";
            // 
            // lblBienvenida
            // 
            lblBienvenida.AutoSize = true;
            lblBienvenida.Font = new Font("Georgia", 17F);
            lblBienvenida.ForeColor = Color.FromArgb(35, 33, 30);
            lblBienvenida.Location = new Point(34, 42);
            lblBienvenida.Name = "lblBienvenida";
            lblBienvenida.Size = new Size(200, 27);
            lblBienvenida.TabIndex = 0;
            lblBienvenida.Text = "Iniciar sesión";
            // 
            // tabRegistro
            // 
            tabRegistro.AutoScroll = true;
            tabRegistro.BackColor = Color.White;
            tabRegistro.Controls.Add(btnRegistrar);
            tabRegistro.Controls.Add(txtRegPass);
            tabRegistro.Controls.Add(txtRegUser);
            tabRegistro.Controls.Add(txtRegTel);
            tabRegistro.Controls.Add(txtRegEmail);
            tabRegistro.Controls.Add(txtRegApellidos);
            tabRegistro.Controls.Add(txtRegNombres);
            tabRegistro.Controls.Add(txtRegNumDoc);
            tabRegistro.Controls.Add(cboRegTipoDoc);
            tabRegistro.Controls.Add(lblRegPass);
            tabRegistro.Controls.Add(lblRegUser);
            tabRegistro.Controls.Add(lblRegTel);
            tabRegistro.Controls.Add(lblRegEmail);
            tabRegistro.Controls.Add(lblRegApellidos);
            tabRegistro.Controls.Add(lblRegNombres);
            tabRegistro.Controls.Add(lblRegDoc);
            tabRegistro.Location = new Point(4, 25);
            tabRegistro.Name = "tabRegistro";
            tabRegistro.Padding = new Padding(16);
            tabRegistro.Size = new Size(490, 529);
            tabRegistro.TabIndex = 1;
            tabRegistro.Text = "Crear cuenta";
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = Color.FromArgb(31, 53, 46);
            btnRegistrar.FlatAppearance.BorderSize = 0;
            btnRegistrar.FlatStyle = FlatStyle.Flat;
            btnRegistrar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRegistrar.ForeColor = Color.FromArgb(245, 242, 236);
            btnRegistrar.Location = new Point(28, 412);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(424, 44);
            btnRegistrar.TabIndex = 15;
            btnRegistrar.Text = "Crear cuenta de huésped";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // txtRegPass
            // 
            txtRegPass.Location = new Point(156, 354);
            txtRegPass.Name = "txtRegPass";
            txtRegPass.PasswordChar = '•';
            txtRegPass.Size = new Size(296, 24);
            txtRegPass.TabIndex = 14;
            // 
            // txtRegUser
            // 
            txtRegUser.Location = new Point(156, 310);
            txtRegUser.Name = "txtRegUser";
            txtRegUser.Size = new Size(296, 24);
            txtRegUser.TabIndex = 13;
            // 
            // txtRegTel
            // 
            txtRegTel.Location = new Point(156, 266);
            txtRegTel.Name = "txtRegTel";
            txtRegTel.Size = new Size(296, 24);
            txtRegTel.TabIndex = 12;
            // 
            // txtRegEmail
            // 
            txtRegEmail.Location = new Point(156, 222);
            txtRegEmail.Name = "txtRegEmail";
            txtRegEmail.Size = new Size(296, 24);
            txtRegEmail.TabIndex = 11;
            // 
            // txtRegApellidos
            // 
            txtRegApellidos.Location = new Point(156, 178);
            txtRegApellidos.Name = "txtRegApellidos";
            txtRegApellidos.Size = new Size(296, 24);
            txtRegApellidos.TabIndex = 10;
            // 
            // txtRegNombres
            // 
            txtRegNombres.Location = new Point(156, 134);
            txtRegNombres.Name = "txtRegNombres";
            txtRegNombres.Size = new Size(296, 24);
            txtRegNombres.TabIndex = 9;
            // 
            // txtRegNumDoc
            // 
            txtRegNumDoc.Location = new Point(276, 90);
            txtRegNumDoc.Name = "txtRegNumDoc";
            txtRegNumDoc.Size = new Size(176, 24);
            txtRegNumDoc.TabIndex = 8;
            // 
            // cboRegTipoDoc
            // 
            cboRegTipoDoc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRegTipoDoc.FormattingEnabled = true;
            cboRegTipoDoc.Items.AddRange(new object[] { "Cedula", "DNI", "Pasaporte" });
            cboRegTipoDoc.Location = new Point(156, 90);
            cboRegTipoDoc.Name = "cboRegTipoDoc";
            cboRegTipoDoc.Size = new Size(110, 24);
            cboRegTipoDoc.TabIndex = 7;
            // 
            // lblRegPass
            // 
            lblRegPass.AutoSize = true;
            lblRegPass.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRegPass.Location = new Point(28, 357);
            lblRegPass.Name = "lblRegPass";
            lblRegPass.Size = new Size(76, 15);
            lblRegPass.TabIndex = 6;
            lblRegPass.Text = "Contraseña:";
            // 
            // lblRegUser
            // 
            lblRegUser.AutoSize = true;
            lblRegUser.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRegUser.Location = new Point(28, 313);
            lblRegUser.Name = "lblRegUser";
            lblRegUser.Size = new Size(54, 15);
            lblRegUser.TabIndex = 5;
            lblRegUser.Text = "Usuario:";
            // 
            // lblRegTel
            // 
            lblRegTel.AutoSize = true;
            lblRegTel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRegTel.Location = new Point(28, 269);
            lblRegTel.Name = "lblRegTel";
            lblRegTel.Size = new Size(61, 15);
            lblRegTel.TabIndex = 4;
            lblRegTel.Text = "Teléfono:";
            // 
            // lblRegEmail
            // 
            lblRegEmail.AutoSize = true;
            lblRegEmail.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRegEmail.Location = new Point(28, 225);
            lblRegEmail.Name = "lblRegEmail";
            lblRegEmail.Size = new Size(49, 15);
            lblRegEmail.TabIndex = 3;
            lblRegEmail.Text = "Correo:";
            // 
            // lblRegApellidos
            // 
            lblRegApellidos.AutoSize = true;
            lblRegApellidos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRegApellidos.Location = new Point(28, 181);
            lblRegApellidos.Name = "lblRegApellidos";
            lblRegApellidos.Size = new Size(64, 15);
            lblRegApellidos.TabIndex = 2;
            lblRegApellidos.Text = "Apellidos:";
            // 
            // lblRegNombres
            // 
            lblRegNombres.AutoSize = true;
            lblRegNombres.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRegNombres.Location = new Point(28, 137);
            lblRegNombres.Name = "lblRegNombres";
            lblRegNombres.Size = new Size(64, 15);
            lblRegNombres.TabIndex = 1;
            lblRegNombres.Text = "Nombres:";
            // 
            // lblRegDoc
            // 
            lblRegDoc.AutoSize = true;
            lblRegDoc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRegDoc.Location = new Point(28, 93);
            lblRegDoc.Name = "lblRegDoc";
            lblRegDoc.Size = new Size(76, 15);
            lblRegDoc.TabIndex = 0;
            lblRegDoc.Text = "Documento:";
            // 
            // FrmLogin
            // 
            AcceptButton = btnIngresar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1020, 636);
            Controls.Add(pnlDerecho);
            Controls.Add(pnlMarca);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hotel Costa Dorada — Acceso";
            pnlMarca.ResumeLayout(false);
            pnlMarca.PerformLayout();
            pnlDerecho.ResumeLayout(false);
            tabAuth.ResumeLayout(false);
            tabLogin.ResumeLayout(false);
            tabLogin.PerformLayout();
            tabRegistro.ResumeLayout(false);
            tabRegistro.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMarca;
        private Button btnDemoCliente;
        private Button btnDemoRecep;
        private Button btnDemoAdmin;
        private Label lblAccesosDemo;
        private Label lblDescripcionMarca;
        private Panel pnlLineaDorada;
        private Label lblSubtituloMarca;
        private Label lblNombreHotel;
        private Panel pnlDerecho;
        private TabControl tabAuth;
        private TabPage tabLogin;
        private Label lblEstadoApi;
        private TextBox txtApiUrl;
        private Label lblApiUrl;
        private Button btnIngresar;
        private TextBox txtPassword;
        private Label lblPassword;
        private TextBox txtUsuario;
        private Label lblUsuario;
        private Label lblBienvenida;
        private TabPage tabRegistro;
        private Button btnRegistrar;
        private TextBox txtRegPass;
        private TextBox txtRegUser;
        private TextBox txtRegTel;
        private TextBox txtRegEmail;
        private TextBox txtRegApellidos;
        private TextBox txtRegNombres;
        private TextBox txtRegNumDoc;
        private ComboBox cboRegTipoDoc;
        private Label lblRegPass;
        private Label lblRegUser;
        private Label lblRegTel;
        private Label lblRegEmail;
        private Label lblRegApellidos;
        private Label lblRegNombres;
        private Label lblRegDoc;
    }
}
