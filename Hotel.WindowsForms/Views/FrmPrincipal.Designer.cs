namespace Hotel.WindowsForms.Views
{
    partial class FrmPrincipal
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
            pnlSuperior = new Panel();
            lblEstadoRealtime = new Label();
            lblUsuarioRol = new Label();
            btnAsistente = new Button();
            btnCerrarSesion = new Button();
            lblTituloApp = new Label();
            btnMenuToggle = new Button();
            pnlMenuLateral = new Panel();
            btnUsuarios = new Button();
            btnAuditoria = new Button();
            btnReportes = new Button();
            btnPlatillos = new Button();
            btnRestaurante = new Button();
            btnClientes = new Button();
            btnCheckInOut = new Button();
            btnNuevaReserva = new Button();
            btnTiposHabitacion = new Button();
            btnHabitaciones = new Button();
            btnMisReservas = new Button();
            btnExplorarSuites = new Button();
            btnInicio = new Button();
            pnlContenedor = new Panel();
            pnlDashboard = new Panel();
            flpAccesos = new FlowLayoutPanel();
            btnAccesoMapa = new Button();
            btnAccesoReserva = new Button();
            btnAccesoCheckIn = new Button();
            btnAccesoRestaurante = new Button();
            tlpKpis = new TableLayoutPanel();
            pnlCardOcupacion = new Panel();
            lblKpiOcupacion = new Label();
            lblTitOcupacion = new Label();
            pnlBordeOcupacion = new Panel();
            pnlCardLlegadas = new Panel();
            lblKpiLlegadas = new Label();
            lblTitLlegadas = new Label();
            pnlBordeLlegadas = new Panel();
            pnlCardSalidas = new Panel();
            lblKpiSalidas = new Label();
            lblTitSalidas = new Label();
            pnlBordeSalidas = new Panel();
            pnlCardIngresos = new Panel();
            lblKpiIngresos = new Label();
            lblTitIngresos = new Label();
            pnlBordeIngresos = new Panel();
            pnlAlertaLimpieza = new Panel();
            lblAlertaLimpieza = new Label();
            pnlHero = new Panel();
            lblHeroSubtitulo = new Label();
            lblHeroTitulo = new Label();
            pnlLineaHero = new Panel();
            pnlSuperior.SuspendLayout();
            pnlMenuLateral.SuspendLayout();
            pnlContenedor.SuspendLayout();
            pnlDashboard.SuspendLayout();
            flpAccesos.SuspendLayout();
            tlpKpis.SuspendLayout();
            pnlCardOcupacion.SuspendLayout();
            pnlCardLlegadas.SuspendLayout();
            pnlCardSalidas.SuspendLayout();
            pnlCardIngresos.SuspendLayout();
            pnlAlertaLimpieza.SuspendLayout();
            pnlHero.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSuperior
            // 
            pnlSuperior.BackColor = Color.White;
            pnlSuperior.Controls.Add(lblEstadoRealtime);
            pnlSuperior.Controls.Add(lblUsuarioRol);
            pnlSuperior.Controls.Add(btnAsistente);
            pnlSuperior.Controls.Add(btnCerrarSesion);
            pnlSuperior.Controls.Add(lblTituloApp);
            pnlSuperior.Controls.Add(btnMenuToggle);
            pnlSuperior.Dock = DockStyle.Top;
            pnlSuperior.Location = new Point(0, 0);
            pnlSuperior.Name = "pnlSuperior";
            pnlSuperior.Padding = new Padding(12, 10, 12, 10);
            pnlSuperior.Size = new Size(1320, 58);
            pnlSuperior.TabIndex = 0;
            // 
            // lblEstadoRealtime
            // 
            lblEstadoRealtime.AutoEllipsis = true;
            lblEstadoRealtime.BackColor = Color.FromArgb(251, 241, 220);
            lblEstadoRealtime.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblEstadoRealtime.ForeColor = Color.FromArgb(132, 85, 22);
            lblEstadoRealtime.Location = new Point(772, 13);
            lblEstadoRealtime.Name = "lblEstadoRealtime";
            lblEstadoRealtime.Padding = new Padding(10, 4, 10, 4);
            lblEstadoRealtime.Size = new Size(112, 32);
            lblEstadoRealtime.TabIndex = 2;
            lblEstadoRealtime.Text = "Conectando...";
            lblEstadoRealtime.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblUsuarioRol
            // 
            lblUsuarioRol.AutoEllipsis = true;
            lblUsuarioRol.BackColor = Color.FromArgb(245, 242, 236);
            lblUsuarioRol.Font = new Font("Segoe UI", 8.75F);
            lblUsuarioRol.ForeColor = Color.FromArgb(35, 33, 30);
            lblUsuarioRol.Location = new Point(894, 13);
            lblUsuarioRol.Name = "lblUsuarioRol";
            lblUsuarioRol.Padding = new Padding(10, 4, 10, 4);
            lblUsuarioRol.Size = new Size(210, 32);
            lblUsuarioRol.TabIndex = 3;
            lblUsuarioRol.Text = "Usuario";
            lblUsuarioRol.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnAsistente
            // 
            btnAsistente.BackColor = Color.White;
            btnAsistente.FlatAppearance.BorderColor = Color.FromArgb(212, 204, 192);
            btnAsistente.FlatAppearance.BorderSize = 1;
            btnAsistente.FlatStyle = FlatStyle.Flat;
            btnAsistente.Font = new Font("Segoe UI", 8.75F);
            btnAsistente.ForeColor = Color.FromArgb(35, 33, 30);
            btnAsistente.Location = new Point(1098, 13);
            btnAsistente.Name = "btnAsistente";
            btnAsistente.Size = new Size(106, 32);
            btnAsistente.TabIndex = 4;
            btnAsistente.Text = "Asistente";
            btnAsistente.UseVisualStyleBackColor = false;
            btnAsistente.Click += btnAsistente_Click;
            // 
            // btnCerrarSesion
            // 
            btnCerrarSesion.BackColor = Color.White;
            btnCerrarSesion.FlatAppearance.BorderColor = Color.FromArgb(223, 193, 190);
            btnCerrarSesion.FlatAppearance.BorderSize = 1;
            btnCerrarSesion.FlatStyle = FlatStyle.Flat;
            btnCerrarSesion.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnCerrarSesion.ForeColor = Color.FromArgb(139, 50, 44);
            btnCerrarSesion.Location = new Point(1214, 13);
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Size = new Size(92, 32);
            btnCerrarSesion.TabIndex = 5;
            btnCerrarSesion.Text = "Salir";
            btnCerrarSesion.UseVisualStyleBackColor = false;
            btnCerrarSesion.Click += btnCerrarSesion_Click;
            // 
            // lblTituloApp
            // 
            lblTituloApp.AutoEllipsis = true;
            lblTituloApp.Font = new Font("Georgia", 13.5F);
            lblTituloApp.ForeColor = Color.FromArgb(31, 53, 46);
            lblTituloApp.Location = new Point(64, 13);
            lblTituloApp.Name = "lblTituloApp";
            lblTituloApp.Size = new Size(260, 32);
            lblTituloApp.TabIndex = 1;
            lblTituloApp.Text = "Hotel Costa Dorada";
            lblTituloApp.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnMenuToggle
            // 
            btnMenuToggle.BackColor = Color.White;
            btnMenuToggle.FlatAppearance.BorderColor = Color.FromArgb(212, 204, 192);
            btnMenuToggle.FlatAppearance.BorderSize = 1;
            btnMenuToggle.FlatStyle = FlatStyle.Flat;
            btnMenuToggle.Font = new Font("Segoe UI", 8.75F);
            btnMenuToggle.ForeColor = Color.FromArgb(35, 33, 30);
            btnMenuToggle.Location = new Point(14, 13);
            btnMenuToggle.Name = "btnMenuToggle";
            btnMenuToggle.Size = new Size(58, 32);
            btnMenuToggle.TabIndex = 0;
            btnMenuToggle.Text = "Menú";
            btnMenuToggle.UseVisualStyleBackColor = false;
            btnMenuToggle.Click += btnMenuToggle_Click;
            // 
            // pnlMenuLateral
            // 
            pnlMenuLateral.AutoScroll = true;
            pnlMenuLateral.BackColor = Color.FromArgb(31, 53, 46);
            pnlMenuLateral.Controls.Add(btnUsuarios);
            pnlMenuLateral.Controls.Add(btnAuditoria);
            pnlMenuLateral.Controls.Add(btnReportes);
            pnlMenuLateral.Controls.Add(btnPlatillos);
            pnlMenuLateral.Controls.Add(btnRestaurante);
            pnlMenuLateral.Controls.Add(btnClientes);
            pnlMenuLateral.Controls.Add(btnCheckInOut);
            pnlMenuLateral.Controls.Add(btnNuevaReserva);
            pnlMenuLateral.Controls.Add(btnTiposHabitacion);
            pnlMenuLateral.Controls.Add(btnHabitaciones);
            pnlMenuLateral.Controls.Add(btnMisReservas);
            pnlMenuLateral.Controls.Add(btnExplorarSuites);
            pnlMenuLateral.Controls.Add(btnInicio);
            pnlMenuLateral.Dock = DockStyle.Left;
            pnlMenuLateral.Location = new Point(0, 58);
            pnlMenuLateral.Name = "pnlMenuLateral";
            pnlMenuLateral.Size = new Size(236, 722);
            pnlMenuLateral.TabIndex = 1;
            // 
            // btnUsuarios
            // 
            btnUsuarios.BackColor = Color.FromArgb(31, 53, 46);
            btnUsuarios.Dock = DockStyle.Top;
            btnUsuarios.FlatAppearance.BorderSize = 0;
            btnUsuarios.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 70, 61);
            btnUsuarios.FlatStyle = FlatStyle.Flat;
            btnUsuarios.Font = new Font("Segoe UI", 9.25F);
            btnUsuarios.ForeColor = Color.FromArgb(228, 223, 214);
            btnUsuarios.Location = new Point(0, 484);
            btnUsuarios.Name = "btnUsuarios";
            btnUsuarios.Padding = new Padding(18, 0, 8, 0);
            btnUsuarios.Size = new Size(236, 44);
            btnUsuarios.TabIndex = 11;
            btnUsuarios.Text = "Usuarios y roles";
            btnUsuarios.TextAlign = ContentAlignment.MiddleLeft;
            btnUsuarios.UseVisualStyleBackColor = false;
            btnUsuarios.Click += btnUsuarios_Click;
            // 
            // btnAuditoria
            // 
            btnAuditoria.BackColor = Color.FromArgb(31, 53, 46);
            btnAuditoria.Dock = DockStyle.Top;
            btnAuditoria.FlatAppearance.BorderSize = 0;
            btnAuditoria.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 70, 61);
            btnAuditoria.FlatStyle = FlatStyle.Flat;
            btnAuditoria.Font = new Font("Segoe UI", 9.25F);
            btnAuditoria.ForeColor = Color.FromArgb(228, 223, 214);
            btnAuditoria.Location = new Point(0, 484);
            btnAuditoria.Name = "btnAuditoria";
            btnAuditoria.Padding = new Padding(18, 0, 8, 0);
            btnAuditoria.Size = new Size(236, 44);
            btnAuditoria.TabIndex = 12;
            btnAuditoria.Text = "Auditoría en vivo";
            btnAuditoria.TextAlign = ContentAlignment.MiddleLeft;
            btnAuditoria.UseVisualStyleBackColor = false;
            btnAuditoria.Click += btnAuditoria_Click;
            // 
            // btnReportes
            // 
            btnReportes.BackColor = Color.FromArgb(31, 53, 46);
            btnReportes.Dock = DockStyle.Top;
            btnReportes.FlatAppearance.BorderSize = 0;
            btnReportes.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 70, 61);
            btnReportes.FlatStyle = FlatStyle.Flat;
            btnReportes.Font = new Font("Segoe UI", 9.25F);
            btnReportes.ForeColor = Color.FromArgb(228, 223, 214);
            btnReportes.Location = new Point(0, 440);
            btnReportes.Name = "btnReportes";
            btnReportes.Padding = new Padding(18, 0, 8, 0);
            btnReportes.Size = new Size(236, 44);
            btnReportes.TabIndex = 10;
            btnReportes.Text = "Reportes";
            btnReportes.TextAlign = ContentAlignment.MiddleLeft;
            btnReportes.UseVisualStyleBackColor = false;
            btnReportes.Click += btnReportes_Click;
            // 
            // btnPlatillos
            // 
            btnPlatillos.BackColor = Color.FromArgb(31, 53, 46);
            btnPlatillos.Dock = DockStyle.Top;
            btnPlatillos.FlatAppearance.BorderSize = 0;
            btnPlatillos.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 70, 61);
            btnPlatillos.FlatStyle = FlatStyle.Flat;
            btnPlatillos.Font = new Font("Segoe UI", 9.25F);
            btnPlatillos.ForeColor = Color.FromArgb(228, 223, 214);
            btnPlatillos.Location = new Point(0, 396);
            btnPlatillos.Name = "btnPlatillos";
            btnPlatillos.Padding = new Padding(18, 0, 8, 0);
            btnPlatillos.Size = new Size(236, 44);
            btnPlatillos.TabIndex = 9;
            btnPlatillos.Text = "Menú y platillos";
            btnPlatillos.TextAlign = ContentAlignment.MiddleLeft;
            btnPlatillos.UseVisualStyleBackColor = false;
            btnPlatillos.Click += btnPlatillos_Click;
            // 
            // btnRestaurante
            // 
            btnRestaurante.BackColor = Color.FromArgb(31, 53, 46);
            btnRestaurante.Dock = DockStyle.Top;
            btnRestaurante.FlatAppearance.BorderSize = 0;
            btnRestaurante.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 70, 61);
            btnRestaurante.FlatStyle = FlatStyle.Flat;
            btnRestaurante.Font = new Font("Segoe UI", 9.25F);
            btnRestaurante.ForeColor = Color.FromArgb(228, 223, 214);
            btnRestaurante.Location = new Point(0, 352);
            btnRestaurante.Name = "btnRestaurante";
            btnRestaurante.Padding = new Padding(18, 0, 8, 0);
            btnRestaurante.Size = new Size(236, 44);
            btnRestaurante.TabIndex = 8;
            btnRestaurante.Text = "Restaurante y servicio a habitación";
            btnRestaurante.TextAlign = ContentAlignment.MiddleLeft;
            btnRestaurante.UseVisualStyleBackColor = false;
            btnRestaurante.Click += btnRestaurante_Click;
            // 
            // btnClientes
            // 
            btnClientes.BackColor = Color.FromArgb(31, 53, 46);
            btnClientes.Dock = DockStyle.Top;
            btnClientes.FlatAppearance.BorderSize = 0;
            btnClientes.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 70, 61);
            btnClientes.FlatStyle = FlatStyle.Flat;
            btnClientes.Font = new Font("Segoe UI", 9.25F);
            btnClientes.ForeColor = Color.FromArgb(228, 223, 214);
            btnClientes.Location = new Point(0, 308);
            btnClientes.Name = "btnClientes";
            btnClientes.Padding = new Padding(18, 0, 8, 0);
            btnClientes.Size = new Size(236, 44);
            btnClientes.TabIndex = 7;
            btnClientes.Text = "Huéspedes y clientes";
            btnClientes.TextAlign = ContentAlignment.MiddleLeft;
            btnClientes.UseVisualStyleBackColor = false;
            btnClientes.Click += btnClientes_Click;
            // 
            // btnCheckInOut
            // 
            btnCheckInOut.BackColor = Color.FromArgb(31, 53, 46);
            btnCheckInOut.Dock = DockStyle.Top;
            btnCheckInOut.FlatAppearance.BorderSize = 0;
            btnCheckInOut.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 70, 61);
            btnCheckInOut.FlatStyle = FlatStyle.Flat;
            btnCheckInOut.Font = new Font("Segoe UI", 9.25F);
            btnCheckInOut.ForeColor = Color.FromArgb(228, 223, 214);
            btnCheckInOut.Location = new Point(0, 264);
            btnCheckInOut.Name = "btnCheckInOut";
            btnCheckInOut.Padding = new Padding(18, 0, 8, 0);
            btnCheckInOut.Size = new Size(236, 44);
            btnCheckInOut.TabIndex = 6;
            btnCheckInOut.Text = "Recepción y salidas";
            btnCheckInOut.TextAlign = ContentAlignment.MiddleLeft;
            btnCheckInOut.UseVisualStyleBackColor = false;
            btnCheckInOut.Click += btnCheckInOut_Click;
            // 
            // btnNuevaReserva
            // 
            btnNuevaReserva.BackColor = Color.FromArgb(31, 53, 46);
            btnNuevaReserva.Dock = DockStyle.Top;
            btnNuevaReserva.FlatAppearance.BorderSize = 0;
            btnNuevaReserva.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 70, 61);
            btnNuevaReserva.FlatStyle = FlatStyle.Flat;
            btnNuevaReserva.Font = new Font("Segoe UI", 9.25F);
            btnNuevaReserva.ForeColor = Color.FromArgb(228, 223, 214);
            btnNuevaReserva.Location = new Point(0, 220);
            btnNuevaReserva.Name = "btnNuevaReserva";
            btnNuevaReserva.Padding = new Padding(18, 0, 8, 0);
            btnNuevaReserva.Size = new Size(236, 44);
            btnNuevaReserva.TabIndex = 5;
            btnNuevaReserva.Text = "Nueva reservación";
            btnNuevaReserva.TextAlign = ContentAlignment.MiddleLeft;
            btnNuevaReserva.UseVisualStyleBackColor = false;
            btnNuevaReserva.Click += btnNuevaReserva_Click;
            // 
            // btnTiposHabitacion
            // 
            btnTiposHabitacion.BackColor = Color.FromArgb(31, 53, 46);
            btnTiposHabitacion.Dock = DockStyle.Top;
            btnTiposHabitacion.FlatAppearance.BorderSize = 0;
            btnTiposHabitacion.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 70, 61);
            btnTiposHabitacion.FlatStyle = FlatStyle.Flat;
            btnTiposHabitacion.Font = new Font("Segoe UI", 9.25F);
            btnTiposHabitacion.ForeColor = Color.FromArgb(228, 223, 214);
            btnTiposHabitacion.Location = new Point(0, 176);
            btnTiposHabitacion.Name = "btnTiposHabitacion";
            btnTiposHabitacion.Padding = new Padding(18, 0, 8, 0);
            btnTiposHabitacion.Size = new Size(236, 44);
            btnTiposHabitacion.TabIndex = 4;
            btnTiposHabitacion.Text = "Tipos de habitación";
            btnTiposHabitacion.TextAlign = ContentAlignment.MiddleLeft;
            btnTiposHabitacion.UseVisualStyleBackColor = false;
            btnTiposHabitacion.Click += btnTiposHabitacion_Click;
            // 
            // btnHabitaciones
            // 
            btnHabitaciones.BackColor = Color.FromArgb(31, 53, 46);
            btnHabitaciones.Dock = DockStyle.Top;
            btnHabitaciones.FlatAppearance.BorderSize = 0;
            btnHabitaciones.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 70, 61);
            btnHabitaciones.FlatStyle = FlatStyle.Flat;
            btnHabitaciones.Font = new Font("Segoe UI", 9.25F);
            btnHabitaciones.ForeColor = Color.FromArgb(228, 223, 214);
            btnHabitaciones.Location = new Point(0, 132);
            btnHabitaciones.Name = "btnHabitaciones";
            btnHabitaciones.Padding = new Padding(18, 0, 8, 0);
            btnHabitaciones.Size = new Size(236, 44);
            btnHabitaciones.TabIndex = 3;
            btnHabitaciones.Text = "Habitaciones";
            btnHabitaciones.TextAlign = ContentAlignment.MiddleLeft;
            btnHabitaciones.UseVisualStyleBackColor = false;
            btnHabitaciones.Click += btnHabitaciones_Click;
            // 
            // btnMisReservas
            // 
            btnMisReservas.BackColor = Color.FromArgb(31, 53, 46);
            btnMisReservas.Dock = DockStyle.Top;
            btnMisReservas.FlatAppearance.BorderSize = 0;
            btnMisReservas.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 70, 61);
            btnMisReservas.FlatStyle = FlatStyle.Flat;
            btnMisReservas.Font = new Font("Segoe UI", 9.25F);
            btnMisReservas.ForeColor = Color.FromArgb(228, 223, 214);
            btnMisReservas.Location = new Point(0, 88);
            btnMisReservas.Name = "btnMisReservas";
            btnMisReservas.Padding = new Padding(18, 0, 8, 0);
            btnMisReservas.Size = new Size(236, 44);
            btnMisReservas.TabIndex = 2;
            btnMisReservas.Text = "Mis reservaciones";
            btnMisReservas.TextAlign = ContentAlignment.MiddleLeft;
            btnMisReservas.UseVisualStyleBackColor = false;
            btnMisReservas.Click += btnMisReservas_Click;
            // 
            // btnExplorarSuites
            // 
            btnExplorarSuites.BackColor = Color.FromArgb(31, 53, 46);
            btnExplorarSuites.Dock = DockStyle.Top;
            btnExplorarSuites.FlatAppearance.BorderSize = 0;
            btnExplorarSuites.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 70, 61);
            btnExplorarSuites.FlatStyle = FlatStyle.Flat;
            btnExplorarSuites.Font = new Font("Segoe UI", 9.25F);
            btnExplorarSuites.ForeColor = Color.FromArgb(228, 223, 214);
            btnExplorarSuites.Location = new Point(0, 44);
            btnExplorarSuites.Name = "btnExplorarSuites";
            btnExplorarSuites.Padding = new Padding(18, 0, 8, 0);
            btnExplorarSuites.Size = new Size(236, 44);
            btnExplorarSuites.TabIndex = 1;
            btnExplorarSuites.Text = "Explorar suites";
            btnExplorarSuites.TextAlign = ContentAlignment.MiddleLeft;
            btnExplorarSuites.UseVisualStyleBackColor = false;
            btnExplorarSuites.Click += btnExplorarSuites_Click;
            // 
            // btnInicio
            // 
            btnInicio.BackColor = Color.FromArgb(49, 80, 70);
            btnInicio.Dock = DockStyle.Top;
            btnInicio.FlatAppearance.BorderSize = 0;
            btnInicio.FlatAppearance.MouseOverBackColor = Color.FromArgb(49, 80, 70);
            btnInicio.FlatStyle = FlatStyle.Flat;
            btnInicio.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnInicio.ForeColor = Color.FromArgb(245, 242, 236);
            btnInicio.Location = new Point(0, 0);
            btnInicio.Name = "btnInicio";
            btnInicio.Padding = new Padding(18, 0, 8, 0);
            btnInicio.Size = new Size(236, 44);
            btnInicio.TabIndex = 0;
            btnInicio.Text = "Inicio";
            btnInicio.TextAlign = ContentAlignment.MiddleLeft;
            btnInicio.UseVisualStyleBackColor = false;
            btnInicio.Click += btnInicio_Click;
            // 
            // pnlContenedor
            // 
            pnlContenedor.BackColor = Color.FromArgb(245, 242, 236);
            pnlContenedor.Controls.Add(pnlDashboard);
            pnlContenedor.Dock = DockStyle.Fill;
            pnlContenedor.Location = new Point(236, 58);
            pnlContenedor.Name = "pnlContenedor";
            pnlContenedor.Size = new Size(1084, 722);
            pnlContenedor.TabIndex = 2;
            // 
            // pnlDashboard
            // 
            pnlDashboard.AutoScroll = true;
            pnlDashboard.BackColor = Color.FromArgb(245, 242, 236);
            pnlDashboard.Controls.Add(flpAccesos);
            pnlDashboard.Controls.Add(tlpKpis);
            pnlDashboard.Controls.Add(pnlAlertaLimpieza);
            pnlDashboard.Controls.Add(pnlHero);
            pnlDashboard.Dock = DockStyle.Fill;
            pnlDashboard.Location = new Point(0, 0);
            pnlDashboard.Name = "pnlDashboard";
            pnlDashboard.Padding = new Padding(28, 22, 28, 24);
            pnlDashboard.Size = new Size(1084, 722);
            pnlDashboard.TabIndex = 0;
            // 
            // flpAccesos
            // 
            flpAccesos.AutoSize = true;
            flpAccesos.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpAccesos.Controls.Add(btnAccesoReserva);
            flpAccesos.Controls.Add(btnAccesoMapa);
            flpAccesos.Controls.Add(btnAccesoCheckIn);
            flpAccesos.Controls.Add(btnAccesoRestaurante);
            flpAccesos.Dock = DockStyle.Top;
            flpAccesos.Location = new Point(28, 356);
            flpAccesos.Name = "flpAccesos";
            flpAccesos.Padding = new Padding(0, 14, 0, 6);
            flpAccesos.TabIndex = 3;
            flpAccesos.WrapContents = true;
            // 
            // btnAccesoMapa
            // 
            btnAccesoMapa.BackColor = Color.White;
            btnAccesoMapa.FlatAppearance.BorderColor = Color.FromArgb(212, 204, 192);
            btnAccesoMapa.FlatAppearance.BorderSize = 1;
            btnAccesoMapa.FlatStyle = FlatStyle.Flat;
            btnAccesoMapa.Font = new Font("Segoe UI", 9.5F);
            btnAccesoMapa.ForeColor = Color.FromArgb(35, 33, 30);
            btnAccesoMapa.Location = new Point(214, 20);
            btnAccesoMapa.Margin = new Padding(0, 0, 12, 10);
            btnAccesoMapa.Name = "btnAccesoMapa";
            btnAccesoMapa.Size = new Size(192, 42);
            btnAccesoMapa.TabIndex = 1;
            btnAccesoMapa.Text = "Ver habitaciones";
            btnAccesoMapa.UseVisualStyleBackColor = false;
            btnAccesoMapa.Click += btnAccesoMapa_Click;
            // 
            // btnAccesoReserva
            // 
            btnAccesoReserva.BackColor = Color.FromArgb(31, 53, 46);
            btnAccesoReserva.FlatAppearance.BorderSize = 0;
            btnAccesoReserva.FlatStyle = FlatStyle.Flat;
            btnAccesoReserva.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAccesoReserva.ForeColor = Color.FromArgb(245, 242, 236);
            btnAccesoReserva.Location = new Point(0, 20);
            btnAccesoReserva.Margin = new Padding(0, 0, 12, 10);
            btnAccesoReserva.Name = "btnAccesoReserva";
            btnAccesoReserva.Size = new Size(202, 42);
            btnAccesoReserva.TabIndex = 0;
            btnAccesoReserva.Text = "Nueva reservación";
            btnAccesoReserva.UseVisualStyleBackColor = false;
            btnAccesoReserva.Click += btnAccesoReserva_Click;
            // 
            // btnAccesoCheckIn
            // 
            btnAccesoCheckIn.BackColor = Color.White;
            btnAccesoCheckIn.FlatAppearance.BorderColor = Color.FromArgb(212, 204, 192);
            btnAccesoCheckIn.FlatAppearance.BorderSize = 1;
            btnAccesoCheckIn.FlatStyle = FlatStyle.Flat;
            btnAccesoCheckIn.Font = new Font("Segoe UI", 9.5F);
            btnAccesoCheckIn.ForeColor = Color.FromArgb(35, 33, 30);
            btnAccesoCheckIn.Location = new Point(418, 20);
            btnAccesoCheckIn.Margin = new Padding(0, 0, 12, 10);
            btnAccesoCheckIn.Name = "btnAccesoCheckIn";
            btnAccesoCheckIn.Size = new Size(192, 42);
            btnAccesoCheckIn.TabIndex = 2;
            btnAccesoCheckIn.Text = "Recepción y pagos";
            btnAccesoCheckIn.UseVisualStyleBackColor = false;
            btnAccesoCheckIn.Click += btnAccesoCheckIn_Click;
            // 
            // btnAccesoRestaurante
            // 
            btnAccesoRestaurante.BackColor = Color.White;
            btnAccesoRestaurante.FlatAppearance.BorderColor = Color.FromArgb(212, 204, 192);
            btnAccesoRestaurante.FlatAppearance.BorderSize = 1;
            btnAccesoRestaurante.FlatStyle = FlatStyle.Flat;
            btnAccesoRestaurante.Font = new Font("Segoe UI", 9.5F);
            btnAccesoRestaurante.ForeColor = Color.FromArgb(35, 33, 30);
            btnAccesoRestaurante.Location = new Point(622, 20);
            btnAccesoRestaurante.Margin = new Padding(0, 0, 12, 10);
            btnAccesoRestaurante.Name = "btnAccesoRestaurante";
            btnAccesoRestaurante.Size = new Size(216, 42);
            btnAccesoRestaurante.TabIndex = 3;
            btnAccesoRestaurante.Text = "Restaurante y servicio a habitación";
            btnAccesoRestaurante.UseVisualStyleBackColor = false;
            btnAccesoRestaurante.Click += btnAccesoRestaurante_Click;
            // 
            // tlpKpis
            // 
            tlpKpis.ColumnCount = 4;
            tlpKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpis.Controls.Add(pnlCardOcupacion, 0, 0);
            tlpKpis.Controls.Add(pnlCardLlegadas, 1, 0);
            tlpKpis.Controls.Add(pnlCardSalidas, 2, 0);
            tlpKpis.Controls.Add(pnlCardIngresos, 3, 0);
            tlpKpis.Dock = DockStyle.Top;
            tlpKpis.Location = new Point(24, 212);
            tlpKpis.Name = "tlpKpis";
            tlpKpis.Padding = new Padding(0, 14, 0, 0);
            tlpKpis.RowCount = 1;
            tlpKpis.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpKpis.Size = new Size(1030, 170);
            tlpKpis.TabIndex = 2;
            // 
            // pnlCardOcupacion
            // 
            pnlCardOcupacion.BackColor = Color.White;
            pnlCardOcupacion.BorderStyle = BorderStyle.None;
            pnlCardOcupacion.Controls.Add(lblKpiOcupacion);
            pnlCardOcupacion.Controls.Add(lblTitOcupacion);
            pnlCardOcupacion.Controls.Add(pnlBordeOcupacion);
            pnlCardOcupacion.Dock = DockStyle.Fill;
            pnlCardOcupacion.Location = new Point(0, 14);
            pnlCardOcupacion.Margin = new Padding(0, 0, 14, 0);
            pnlCardOcupacion.Name = "pnlCardOcupacion";
            pnlCardOcupacion.Size = new Size(243, 156);
            pnlCardOcupacion.TabIndex = 0;
            // 
            // lblKpiOcupacion
            // 
            lblKpiOcupacion.AutoEllipsis = true;
            lblKpiOcupacion.Dock = DockStyle.Fill;
            lblKpiOcupacion.Font = new Font("Georgia", 18F);
            lblKpiOcupacion.ForeColor = Color.FromArgb(35, 33, 30);
            lblKpiOcupacion.Location = new Point(0, 42);
            lblKpiOcupacion.Name = "lblKpiOcupacion";
            lblKpiOcupacion.Padding = new Padding(16, 4, 16, 8);
            lblKpiOcupacion.Size = new Size(241, 106);
            lblKpiOcupacion.TabIndex = 2;
            lblKpiOcupacion.Text = "0%";
            // 
            // lblTitOcupacion
            // 
            lblTitOcupacion.AutoEllipsis = true;
            lblTitOcupacion.Dock = DockStyle.Top;
            lblTitOcupacion.Font = new Font("Segoe UI", 9F);
            lblTitOcupacion.ForeColor = Color.FromArgb(109, 103, 94);
            lblTitOcupacion.Location = new Point(0, 6);
            lblTitOcupacion.Name = "lblTitOcupacion";
            lblTitOcupacion.Padding = new Padding(16, 14, 16, 0);
            lblTitOcupacion.Size = new Size(241, 36);
            lblTitOcupacion.TabIndex = 1;
            lblTitOcupacion.Text = "Ocupación actual";
            // 
            // pnlBordeOcupacion
            // 
            pnlBordeOcupacion.BackColor = Color.White;
            pnlBordeOcupacion.Dock = DockStyle.Top;
            pnlBordeOcupacion.Location = new Point(0, 0);
            pnlBordeOcupacion.Name = "pnlBordeOcupacion";
            pnlBordeOcupacion.Size = new Size(241, 1);
            pnlBordeOcupacion.TabIndex = 0;
            pnlBordeOcupacion.Visible = false;
            // 
            // pnlCardLlegadas
            // 
            pnlCardLlegadas.BackColor = Color.White;
            pnlCardLlegadas.BorderStyle = BorderStyle.None;
            pnlCardLlegadas.Controls.Add(lblKpiLlegadas);
            pnlCardLlegadas.Controls.Add(lblTitLlegadas);
            pnlCardLlegadas.Controls.Add(pnlBordeLlegadas);
            pnlCardLlegadas.Dock = DockStyle.Fill;
            pnlCardLlegadas.Location = new Point(257, 14);
            pnlCardLlegadas.Margin = new Padding(0, 0, 14, 0);
            pnlCardLlegadas.Name = "pnlCardLlegadas";
            pnlCardLlegadas.Size = new Size(243, 148);
            pnlCardLlegadas.TabIndex = 1;
            // 
            // lblKpiLlegadas
            // 
            lblKpiLlegadas.AutoEllipsis = true;
            lblKpiLlegadas.Dock = DockStyle.Fill;
            lblKpiLlegadas.Font = new Font("Georgia", 21F);
            lblKpiLlegadas.ForeColor = Color.FromArgb(35, 33, 30);
            lblKpiLlegadas.Location = new Point(0, 42);
            lblKpiLlegadas.Name = "lblKpiLlegadas";
            lblKpiLlegadas.Padding = new Padding(16, 4, 16, 8);
            lblKpiLlegadas.Size = new Size(241, 106);
            lblKpiLlegadas.TabIndex = 2;
            lblKpiLlegadas.Text = "0";
            // 
            // lblTitLlegadas
            // 
            lblTitLlegadas.AutoEllipsis = true;
            lblTitLlegadas.Dock = DockStyle.Top;
            lblTitLlegadas.Font = new Font("Segoe UI", 9F);
            lblTitLlegadas.ForeColor = Color.FromArgb(109, 103, 94);
            lblTitLlegadas.Location = new Point(0, 6);
            lblTitLlegadas.Name = "lblTitLlegadas";
            lblTitLlegadas.Padding = new Padding(16, 14, 16, 0);
            lblTitLlegadas.Size = new Size(241, 36);
            lblTitLlegadas.TabIndex = 1;
            lblTitLlegadas.Text = "Llegadas de hoy";
            // 
            // pnlBordeLlegadas
            // 
            pnlBordeLlegadas.BackColor = Color.White;
            pnlBordeLlegadas.Dock = DockStyle.Top;
            pnlBordeLlegadas.Location = new Point(0, 0);
            pnlBordeLlegadas.Name = "pnlBordeLlegadas";
            pnlBordeLlegadas.Size = new Size(241, 1);
            pnlBordeLlegadas.TabIndex = 0;
            pnlBordeLlegadas.Visible = false;
            // 
            // pnlCardSalidas
            // 
            pnlCardSalidas.BackColor = Color.White;
            pnlCardSalidas.BorderStyle = BorderStyle.None;
            pnlCardSalidas.Controls.Add(lblKpiSalidas);
            pnlCardSalidas.Controls.Add(lblTitSalidas);
            pnlCardSalidas.Controls.Add(pnlBordeSalidas);
            pnlCardSalidas.Dock = DockStyle.Fill;
            pnlCardSalidas.Location = new Point(514, 14);
            pnlCardSalidas.Margin = new Padding(0, 0, 14, 0);
            pnlCardSalidas.Name = "pnlCardSalidas";
            pnlCardSalidas.Size = new Size(243, 148);
            pnlCardSalidas.TabIndex = 2;
            // 
            // lblKpiSalidas
            // 
            lblKpiSalidas.AutoEllipsis = true;
            lblKpiSalidas.Dock = DockStyle.Fill;
            lblKpiSalidas.Font = new Font("Georgia", 21F);
            lblKpiSalidas.ForeColor = Color.FromArgb(35, 33, 30);
            lblKpiSalidas.Location = new Point(0, 42);
            lblKpiSalidas.Name = "lblKpiSalidas";
            lblKpiSalidas.Padding = new Padding(16, 4, 16, 8);
            lblKpiSalidas.Size = new Size(241, 106);
            lblKpiSalidas.TabIndex = 2;
            lblKpiSalidas.Text = "0";
            // 
            // lblTitSalidas
            // 
            lblTitSalidas.AutoEllipsis = true;
            lblTitSalidas.Dock = DockStyle.Top;
            lblTitSalidas.Font = new Font("Segoe UI", 9F);
            lblTitSalidas.ForeColor = Color.FromArgb(109, 103, 94);
            lblTitSalidas.Location = new Point(0, 6);
            lblTitSalidas.Name = "lblTitSalidas";
            lblTitSalidas.Padding = new Padding(16, 14, 16, 0);
            lblTitSalidas.Size = new Size(241, 36);
            lblTitSalidas.TabIndex = 1;
            lblTitSalidas.Text = "Salidas programadas";
            // 
            // pnlBordeSalidas
            // 
            pnlBordeSalidas.BackColor = Color.White;
            pnlBordeSalidas.Dock = DockStyle.Top;
            pnlBordeSalidas.Location = new Point(0, 0);
            pnlBordeSalidas.Name = "pnlBordeSalidas";
            pnlBordeSalidas.Size = new Size(241, 1);
            pnlBordeSalidas.TabIndex = 0;
            pnlBordeSalidas.Visible = false;
            // 
            // pnlCardIngresos
            // 
            pnlCardIngresos.BackColor = Color.White;
            pnlCardIngresos.BorderStyle = BorderStyle.None;
            pnlCardIngresos.Controls.Add(lblKpiIngresos);
            pnlCardIngresos.Controls.Add(lblTitIngresos);
            pnlCardIngresos.Controls.Add(pnlBordeIngresos);
            pnlCardIngresos.Dock = DockStyle.Fill;
            pnlCardIngresos.Location = new Point(771, 14);
            pnlCardIngresos.Margin = new Padding(0);
            pnlCardIngresos.Name = "pnlCardIngresos";
            pnlCardIngresos.Size = new Size(259, 148);
            pnlCardIngresos.TabIndex = 3;
            // 
            // lblKpiIngresos
            // 
            lblKpiIngresos.AutoEllipsis = true;
            lblKpiIngresos.Dock = DockStyle.Fill;
            lblKpiIngresos.Font = new Font("Georgia", 19F);
            lblKpiIngresos.ForeColor = Color.FromArgb(31, 53, 46);
            lblKpiIngresos.Location = new Point(0, 42);
            lblKpiIngresos.Name = "lblKpiIngresos";
            lblKpiIngresos.Padding = new Padding(16, 4, 16, 8);
            lblKpiIngresos.Size = new Size(257, 106);
            lblKpiIngresos.TabIndex = 2;
            lblKpiIngresos.Text = "₡0.00";
            // 
            // lblTitIngresos
            // 
            lblTitIngresos.AutoEllipsis = true;
            lblTitIngresos.Dock = DockStyle.Top;
            lblTitIngresos.Font = new Font("Segoe UI", 9F);
            lblTitIngresos.ForeColor = Color.FromArgb(109, 103, 94);
            lblTitIngresos.Location = new Point(0, 6);
            lblTitIngresos.Name = "lblTitIngresos";
            lblTitIngresos.Padding = new Padding(16, 14, 16, 0);
            lblTitIngresos.Size = new Size(257, 36);
            lblTitIngresos.TabIndex = 1;
            lblTitIngresos.Text = "Ingresos del mes";
            // 
            // pnlBordeIngresos
            // 
            pnlBordeIngresos.BackColor = Color.White;
            pnlBordeIngresos.Dock = DockStyle.Top;
            pnlBordeIngresos.Location = new Point(0, 0);
            pnlBordeIngresos.Name = "pnlBordeIngresos";
            pnlBordeIngresos.Size = new Size(257, 1);
            pnlBordeIngresos.TabIndex = 0;
            pnlBordeIngresos.Visible = false;
            // 
            // pnlAlertaLimpieza
            // 
            pnlAlertaLimpieza.BackColor = Color.White;
            pnlAlertaLimpieza.BorderStyle = BorderStyle.None;
            pnlAlertaLimpieza.Controls.Add(lblAlertaLimpieza);
            pnlAlertaLimpieza.Dock = DockStyle.Top;
            pnlAlertaLimpieza.Location = new Point(28, 126);
            pnlAlertaLimpieza.Name = "pnlAlertaLimpieza";
            pnlAlertaLimpieza.Size = new Size(1028, 48);
            pnlAlertaLimpieza.TabIndex = 1;
            // 
            // lblAlertaLimpieza
            // 
            lblAlertaLimpieza.AutoEllipsis = true;
            lblAlertaLimpieza.Dock = DockStyle.Fill;
            lblAlertaLimpieza.Font = new Font("Segoe UI", 9.25F);
            lblAlertaLimpieza.ForeColor = Color.FromArgb(35, 33, 30);
            lblAlertaLimpieza.Location = new Point(0, 0);
            lblAlertaLimpieza.Name = "lblAlertaLimpieza";
            lblAlertaLimpieza.Padding = new Padding(28, 6, 16, 6);
            lblAlertaLimpieza.Size = new Size(1028, 48);
            lblAlertaLimpieza.TabIndex = 0;
            lblAlertaLimpieza.Text = "Consultando el estado del hotel...";
            lblAlertaLimpieza.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlHero
            // 
            pnlHero.BackColor = Color.FromArgb(245, 242, 236);
            pnlHero.Controls.Add(lblHeroSubtitulo);
            pnlHero.Controls.Add(lblHeroTitulo);
            pnlHero.Controls.Add(pnlLineaHero);
            pnlHero.Dock = DockStyle.Top;
            pnlHero.Location = new Point(28, 22);
            pnlHero.Name = "pnlHero";
            pnlHero.Padding = new Padding(0, 0, 0, 12);
            pnlHero.Size = new Size(1028, 96);
            pnlHero.TabIndex = 0;
            // 
            // lblHeroSubtitulo
            // 
            lblHeroSubtitulo.AutoSize = true;
            lblHeroSubtitulo.Font = new Font("Segoe UI", 9.75F);
            lblHeroSubtitulo.ForeColor = Color.FromArgb(109, 103, 94);
            lblHeroSubtitulo.Location = new Point(2, 46);
            lblHeroSubtitulo.MaximumSize = new Size(920, 0);
            lblHeroSubtitulo.Name = "lblHeroSubtitulo";
            lblHeroSubtitulo.Size = new Size(280, 17);
            lblHeroSubtitulo.TabIndex = 2;
            lblHeroSubtitulo.Text = "Resumen del día en Hotel Costa Dorada";
            // 
            // lblHeroTitulo
            // 
            lblHeroTitulo.AutoSize = true;
            lblHeroTitulo.Font = new Font("Georgia", 20F);
            lblHeroTitulo.ForeColor = Color.FromArgb(35, 33, 30);
            lblHeroTitulo.Location = new Point(0, 6);
            lblHeroTitulo.Name = "lblHeroTitulo";
            lblHeroTitulo.Size = new Size(260, 31);
            lblHeroTitulo.TabIndex = 1;
            lblHeroTitulo.Text = "Hotel Costa Dorada";
            // 
            // pnlLineaHero
            // 
            pnlLineaHero.BackColor = Color.FromArgb(228, 223, 214);
            pnlLineaHero.Dock = DockStyle.Bottom;
            pnlLineaHero.Location = new Point(0, 83);
            pnlLineaHero.Name = "pnlLineaHero";
            pnlLineaHero.Size = new Size(1028, 1);
            pnlLineaHero.TabIndex = 0;
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1320, 780);
            Controls.Add(pnlContenedor);
            Controls.Add(pnlMenuLateral);
            Controls.Add(pnlSuperior);
            MinimumSize = new Size(960, 620);
            Name = "FrmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hotel Costa Dorada";
            WindowState = FormWindowState.Maximized;
            FormClosing += FrmPrincipal_FormClosing;
            Load += FrmPrincipal_Load;
            pnlSuperior.ResumeLayout(false);
            pnlSuperior.PerformLayout();
            pnlMenuLateral.ResumeLayout(false);
            pnlContenedor.ResumeLayout(false);
            pnlDashboard.ResumeLayout(false);
            pnlDashboard.PerformLayout();
            flpAccesos.ResumeLayout(false);
            tlpKpis.ResumeLayout(false);
            pnlCardOcupacion.ResumeLayout(false);
            pnlCardLlegadas.ResumeLayout(false);
            pnlCardSalidas.ResumeLayout(false);
            pnlCardIngresos.ResumeLayout(false);
            pnlAlertaLimpieza.ResumeLayout(false);
            pnlHero.ResumeLayout(false);
            pnlHero.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSuperior;
        private Label lblEstadoRealtime;
        private Label lblUsuarioRol;
        private Button btnAsistente;
        private Button btnCerrarSesion;
        private Label lblTituloApp;
        private Button btnMenuToggle;
        private Panel pnlMenuLateral;
        private Button btnUsuarios;
        private Button btnAuditoria;
        private Button btnReportes;
        private Button btnPlatillos;
        private Button btnRestaurante;
        private Button btnClientes;
        private Button btnCheckInOut;
        private Button btnNuevaReserva;
        private Button btnTiposHabitacion;
        private Button btnHabitaciones;
        private Button btnMisReservas;
        private Button btnExplorarSuites;
        private Button btnInicio;
        private Panel pnlContenedor;
        private Panel pnlDashboard;
        private FlowLayoutPanel flpAccesos;
        private Button btnAccesoMapa;
        private Button btnAccesoReserva;
        private Button btnAccesoCheckIn;
        private Button btnAccesoRestaurante;
        private TableLayoutPanel tlpKpis;
        private Panel pnlCardOcupacion;
        private Label lblKpiOcupacion;
        private Label lblTitOcupacion;
        private Panel pnlBordeOcupacion;
        private Panel pnlCardLlegadas;
        private Label lblKpiLlegadas;
        private Label lblTitLlegadas;
        private Panel pnlBordeLlegadas;
        private Panel pnlCardSalidas;
        private Label lblKpiSalidas;
        private Label lblTitSalidas;
        private Panel pnlBordeSalidas;
        private Panel pnlCardIngresos;
        private Label lblKpiIngresos;
        private Label lblTitIngresos;
        private Panel pnlBordeIngresos;
        private Panel pnlAlertaLimpieza;
        private Label lblAlertaLimpieza;
        private Panel pnlHero;
        private Label lblHeroSubtitulo;
        private Label lblHeroTitulo;
        private Panel pnlLineaHero;
    }
}
