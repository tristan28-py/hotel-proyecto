using System.Drawing.Drawing2D;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Hotel.WindowsForms.Helpers
{
    public static class UiTheme
    {
        // =====================================================================
        // CAPA 1: TOKENS PRIMITIVOS (Paleta Costa Dorada — valores crudos)
        // =====================================================================
        public static class Primitivos
        {
            public static readonly Color Arena100 = Color.FromArgb(246, 244, 239);      // #F6F4EF Arena serena
            public static readonly Color Lino200 = Color.FromArgb(243, 241, 236);       // #F3F1EC Lino sutil integrado
            public static readonly Color Piedra300 = Color.FromArgb(228, 223, 214);     // #E4DFD6 Piedra fina
            public static readonly Color Piedra400 = Color.FromArgb(208, 200, 188);     // #D0C8BC Piedra control
            public static readonly Color Piedra600 = Color.FromArgb(101, 95, 86);       // #655F56 Piedra texto (>= 5.7:1 WCAG AA)
            public static readonly Color Carbon900 = Color.FromArgb(35, 33, 30);        // #23211E Carbón cálido
            public static readonly Color Blanco = Color.White;                          // #FFFFFF

            public static readonly Color Cipres900 = Color.FromArgb(26, 44, 38);        // #1A2C26 Ciprés profundo
            public static readonly Color Cipres800 = Color.FromArgb(31, 53, 46);        // #1F352E Ciprés primario
            public static readonly Color Cipres700 = Color.FromArgb(42, 70, 61);        // #2A463D Ciprés hover
            public static readonly Color Cipres600 = Color.FromArgb(46, 76, 66);        // #2E4C42 Ciprés activo
            public static readonly Color Cipres950 = Color.FromArgb(20, 36, 31);        // #14241F Ciprés presionado
            public static readonly Color TecaBronce500 = Color.FromArgb(166, 124, 82);  // #A67C52 Teca / bronce

            public static readonly Color CremaClara = Color.FromArgb(247, 244, 238);    // #F7F4EE Texto sobre oscuro
            public static readonly Color SalviaSuave = Color.FromArgb(182, 196, 189);   // #B6C4BD Texto secundario oscuro

            // Semánticos suaves (baja saturación, legibilidad alta)
            public static readonly Color ExitoFondo = Color.FromArgb(230, 242, 236);
            public static readonly Color ExitoTexto = Color.FromArgb(26, 84, 60);
            public static readonly Color ExitoPunto = Color.FromArgb(45, 122, 89);

            public static readonly Color AvisoFondo = Color.FromArgb(251, 241, 220);
            public static readonly Color AvisoTexto = Color.FromArgb(132, 85, 22);
            public static readonly Color AvisoPunto = Color.FromArgb(192, 125, 36);

            public static readonly Color InfoFondo = Color.FromArgb(230, 238, 242);
            public static readonly Color InfoTexto = Color.FromArgb(38, 75, 94);
            public static readonly Color InfoPunto = Color.FromArgb(58, 111, 138);

            public static readonly Color TerracotaFondo = Color.FromArgb(249, 232, 230); // #F9E8E6
            public static readonly Color TerracotaBorde = Color.FromArgb(224, 194, 190); // #E0C2BE
            public static readonly Color TerracotaTexto = Color.FromArgb(146, 52, 46);   // #92342E
            public static readonly Color TerracotaPunto = Color.FromArgb(184, 71, 63);
        }

        // =====================================================================
        // CAPA 2: TOKENS SEMÁNTICOS (Superficies, texto, bordes, escala 4/8px)
        // =====================================================================
        public static readonly Color SuperficieBase = Primitivos.Arena100;
        public static readonly Color SuperficieElevada = Primitivos.Blanco;
        public static readonly Color SuperficieSuave = Primitivos.Lino200;
        public static readonly Color SuperficieBarraFiltros = SuperficieSuave; // Plana e integrada, sin tarjeta pesada
        public static readonly Color SuperficieSeleccion = Color.FromArgb(241, 246, 243);

        public static readonly Color BordeSutil = Primitivos.Piedra300;
        public static readonly Color BordeControl = Primitivos.Piedra400;

        public static readonly Color TextoPrimario = Primitivos.Carbon900;
        public static readonly Color TextoSecundario = Primitivos.Piedra600;
        public static readonly Color AccionPrimaria = Primitivos.Cipres800;
        public static readonly Color AccionPrimariaHover = Primitivos.Cipres700;
        public static readonly Color AcentoMarca = Primitivos.TecaBronce500;

        public static class Espaciado
        {
            public const int XSmall = 4;
            public const int Small = 8;
            public const int Medium = 12;
            public const int Base = 16;
            public const int Large = 24;
            public const int XLarge = 32;
        }

        // Alias compatibles con vistas existentes
        public static readonly Color FondoPrincipal = SuperficieBase;
        public static readonly Color SuperficieLino = SuperficieSuave;
        public static readonly Color SidebarFondo = Primitivos.Cipres900;
        public static readonly Color SidebarHover = Color.FromArgb(37, 61, 53);
        public static readonly Color SidebarActivo = Primitivos.Cipres600;
        public static readonly Color DoradoHotel = AcentoMarca;
        public static readonly Color Primario = AccionPrimaria;
        public static readonly Color PrimarioHover = AccionPrimariaHover;
        public static readonly Color BordeSuave = BordeSutil;
        public static readonly Color TextoOscuro = TextoPrimario;
        public static readonly Color TextoSuave = TextoSecundario;
        public static readonly Color TextoSobreOscuro = Primitivos.CremaClara;
        public static readonly Color TextoSuaveOscuro = Primitivos.SalviaSuave;
        public static readonly Color Blanco = Primitivos.Blanco;

        public static readonly Color PeligroTexto = Primitivos.TerracotaTexto;
        public static readonly Color PeligroFondo = Primitivos.TerracotaFondo;
        public static readonly Color PeligroBorde = Primitivos.TerracotaBorde;

        // Escala tipográfica disciplinada: Georgia solo para 1 encabezado ancla; Segoe UI para operación
        public static readonly Font FuenteAnclaVista = new("Georgia", 19f, FontStyle.Regular);
        public static readonly Font FuenteSeccion = new("Segoe UI", 10.25f, FontStyle.Bold);
        public static readonly Font FuenteKpiValor = new("Segoe UI", 18.5f, FontStyle.Bold);
        public static readonly Font FuenteCuerpo = new("Segoe UI", 9f, FontStyle.Regular);
        public static readonly Font FuenteCuerpoFuerte = new("Segoe UI", 9f, FontStyle.Bold);
        public static readonly Font FuenteMeta = new("Segoe UI", 8.25f, FontStyle.Regular);
        public static readonly Font FuenteMetaFuerte = new("Segoe UI", 8.25f, FontStyle.Bold);

        // =====================================================================
        // CAPA 3: TOKENS DE COMPONENTE (Botones en 4 niveles, tarjetas, barras)
        // =====================================================================
        private static readonly Font _fontBotonPrimario = new("Segoe UI", 9f, FontStyle.Bold);
        private static readonly Font _fontBotonSecundario = new("Segoe UI", 9f, FontStyle.Regular);
        private static readonly Font _fontBotonTerciario = new("Segoe UI", 8.75f, FontStyle.Regular);

        private sealed class ButtonVisualState
        {
            public string Variant { get; set; } = "Secondary";
            public bool Hovered { get; set; }
            public bool Pressed { get; set; }
            public IconKind Icon { get; set; } = IconKind.None;
        }

        public static (Color Fondo, Color Texto, Color Punto) ColoresEstado(string? estado) => (estado ?? string.Empty) switch
        {
            "Disponible" or "Confirmada" or "Entregado" or "Completada" =>
                (Color.FromArgb(230, 242, 236), Color.FromArgb(26, 84, 60), Color.FromArgb(45, 122, 89)),
            "Ocupada" or "Cancelada" or "Cancelado" or "Critica" or "Crítica" =>
                (Color.FromArgb(249, 232, 230), Color.FromArgb(139, 50, 44), Color.FromArgb(184, 71, 63)),
            "EnLimpieza" or "PendientePago" or "Recibido" or "EnCocina" or "Alerta" =>
                (Color.FromArgb(251, 241, 220), Color.FromArgb(132, 85, 22), Color.FromArgb(192, 125, 36)),
            "Reservada" or "EnCurso" or "EnCamino" or "Info" =>
                (Color.FromArgb(230, 238, 242), Color.FromArgb(38, 75, 94), Color.FromArgb(58, 111, 138)),
            "Bloqueada" =>
                (Color.FromArgb(242, 232, 240), Color.FromArgb(104, 52, 92), Color.FromArgb(138, 74, 122)),
            "Inactiva" =>
                (Color.FromArgb(235, 234, 231), Color.FromArgb(108, 105, 100), Color.FromArgb(148, 144, 138)),
            _ =>
                (Color.FromArgb(239, 236, 230), Color.FromArgb(89, 83, 74), Color.FromArgb(122, 114, 103))
        };

        public static string EtiquetaEstadoLegible(string? estado) => (estado ?? string.Empty) switch
        {
            "EnLimpieza" => "En limpieza",
            "EnMantenimiento" => "Mantenimiento",
            "PendientePago" => "Pendiente",
            "Confirmada" => "En espera de llegada",
            "EnCurso" => "En curso",
            "EnCocina" => "En cocina",
            "EnCamino" => "En camino",
            "Bloqueada" => "Bloqueada",
            "Inactiva" => "Inactiva",
            "Critica" => "Crítica",
            "Alerta" => "Alerta",
            "Info" => "Info",
            _ => estado ?? string.Empty
        };

        public static string EtiquetaMetodoPagoLegible(string? metodo) => (metodo?.Trim() ?? string.Empty) switch
        {
            "TarjetaCredito" => "Tarjeta de crédito",
            "TarjetaDebito" => "Tarjeta de débito",
            "Transferencia" or "TransferenciaBancaria" => "Transferencia bancaria",
            "Efectivo" => "Efectivo",
            var otro => otro
        };

        public static void ConfigurarFormatoMetodoPago(ComboBox cbo)
        {
            ArgumentNullException.ThrowIfNull(cbo);
            cbo.FormattingEnabled = true;
            cbo.Format += (_, e) =>
            {
                if (e.ListItem is string s)
                    e.Value = EtiquetaMetodoPagoLegible(s);
            };
        }

        public static void ConfigurarFormatoEstado(ComboBox cbo)
        {
            ArgumentNullException.ThrowIfNull(cbo);
            cbo.FormattingEnabled = true;
            cbo.Format += (_, e) =>
            {
                if (e.ListItem is string s && !string.IsNullOrWhiteSpace(s))
                    e.Value = EtiquetaEstadoLegible(s);
            };
        }

        public static Color ColorEstadoHabitacion(string estado) => ColoresEstado(estado).Punto;

        public static void HabilitarDoubleBuffer(Control ctrl)
        {
            typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(ctrl, true, null);
        }

        public static GraphicsPath CrearRutaRedondeada(RectangleF rect, float radio)
        {
            var path = new GraphicsPath();
            float d = Math.Min(radio * 2f, Math.Min(rect.Width, rect.Height));
            if (d <= 0.5f)
            {
                path.AddRectangle(rect);
                return path;
            }
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static GraphicsPath CrearRutaRedondeadaSuperior(RectangleF rect, float radio)
        {
            var path = new GraphicsPath();
            float d = Math.Min(radio * 2f, Math.Min(rect.Width, rect.Height));
            if (d <= 0.5f)
            {
                path.AddRectangle(rect);
                return path;
            }
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddLine(rect.Right, rect.Bottom, rect.X, rect.Bottom);
            path.CloseFigure();
            return path;
        }

        public static void DibujarImagenCover(Graphics g, Image img, Rectangle dest, float radioSuperior = 0f)
        {
            if (dest.Width <= 0 || dest.Height <= 0) return;

            var state = g.Save();
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            if (radioSuperior > 0f)
            {
                using var clipPath = CrearRutaRedondeadaSuperior(dest, radioSuperior);
                g.SetClip(clipPath, CombineMode.Intersect);
            }
            else
            {
                g.SetClip(dest, CombineMode.Intersect);
            }

            float imgRatio = (float)img.Width / Math.Max(1, img.Height);
            float destRatio = (float)dest.Width / Math.Max(1, dest.Height);

            RectangleF src;
            if (imgRatio > destRatio)
            {
                float newW = img.Height * destRatio;
                src = new RectangleF((img.Width - newW) / 2f, 0, newW, img.Height);
            }
            else
            {
                float newH = img.Width / destRatio;
                src = new RectangleF(0, (img.Height - newH) / 2f, img.Width, newH);
            }

            g.DrawImage(img, dest, src, GraphicsUnit.Pixel);
            g.Restore(state);
        }

        public static void EstilizarBoton(Button btn, Color fondo, Color? texto = null)
        {
            btn.BackColor = fondo;
            btn.ForeColor = texto ?? Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            btn.Font = new Font("Segoe UI", 9.25f, FontStyle.Bold);
            btn.UseVisualStyleBackColor = false;
        }

        public static void EstilizarBotonPrimario(Button btn, IconKind icon = IconKind.None) =>
            ConfigurarBotonRedondeado(btn, "Primary", icon);

        public static void EstilizarBotonSecundario(Button btn, IconKind icon = IconKind.None) =>
            ConfigurarBotonRedondeado(btn, "Secondary", icon);

        public static void EstilizarBotonTerciario(Button btn, IconKind icon = IconKind.None) =>
            ConfigurarBotonRedondeado(btn, "Tertiary", icon);

        public static void EstilizarBotonGhost(Button btn, IconKind icon = IconKind.None) =>
            ConfigurarBotonRedondeado(btn, "Tertiary", icon);

        public static void EstilizarBotonPeligro(Button btn, IconKind icon = IconKind.None) =>
            ConfigurarBotonRedondeado(btn, "Danger", icon);

        private static void ConfigurarBotonRedondeado(Button btn, string variant, IconKind icon)
        {
            var st = btn.Tag as ButtonVisualState ?? new ButtonVisualState();
            st.Variant = variant;
            st.Icon = icon;
            btn.Tag = st;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
            Font fuente = variant switch
            {
                "Primary" => _fontBotonPrimario,
                "Tertiary" => _fontBotonTerciario,
                _ => _fontBotonSecundario
            };
            if (!ReferenceEquals(btn.Font, fuente))
                btn.Font = fuente;
            HabilitarDoubleBuffer(btn);

            btn.Paint -= BotonRedondeado_Paint;
            btn.Paint += BotonRedondeado_Paint;
            btn.MouseEnter -= BotonRedondeado_MouseEnter;
            btn.MouseEnter += BotonRedondeado_MouseEnter;
            btn.MouseLeave -= BotonRedondeado_MouseLeave;
            btn.MouseLeave += BotonRedondeado_MouseLeave;
            btn.MouseDown -= BotonRedondeado_MouseDown;
            btn.MouseDown += BotonRedondeado_MouseDown;
            btn.MouseUp -= BotonRedondeado_MouseUp;
            btn.MouseUp += BotonRedondeado_MouseUp;
            btn.Invalidate();
        }

        private static void BotonRedondeado_MouseEnter(object? sender, EventArgs e)
        {
            if (sender is Button b && b.Tag is ButtonVisualState st) { st.Hovered = true; b.Invalidate(); }
        }

        private static void BotonRedondeado_MouseLeave(object? sender, EventArgs e)
        {
            if (sender is Button b && b.Tag is ButtonVisualState st) { st.Hovered = false; st.Pressed = false; b.Invalidate(); }
        }

        private static void BotonRedondeado_MouseDown(object? sender, MouseEventArgs e)
        {
            if (sender is Button b && b.Tag is ButtonVisualState st) { st.Pressed = true; b.Invalidate(); }
        }

        private static void BotonRedondeado_MouseUp(object? sender, MouseEventArgs e)
        {
            if (sender is Button b && b.Tag is ButtonVisualState st) { st.Pressed = false; b.Invalidate(); }
        }

        private static void BotonRedondeado_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Button btn || btn.Tag is not ButtonVisualState st) return;

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Color parentBg = btn.Parent?.BackColor ?? FondoPrincipal;
            if (parentBg == Color.Transparent) parentBg = FondoPrincipal;
            g.Clear(parentBg);

            Color fill, border, text;
            bool dibujarBorde = true;
            if (!btn.Enabled)
            {
                fill = st.Variant == "Tertiary" ? parentBg : SuperficieSuave;
                border = st.Variant == "Tertiary" ? Color.Transparent : BordeSutil;
                dibujarBorde = st.Variant != "Tertiary";
                text = Color.FromArgb(148, TextoSecundario);
            }
            else if (st.Variant == "Primary")
            {
                fill = st.Pressed ? Primitivos.Cipres950 : st.Hovered ? AccionPrimariaHover : AccionPrimaria;
                border = fill;
                dibujarBorde = false;
                text = TextoSobreOscuro;
            }
            else if (st.Variant == "Tertiary")
            {
                fill = st.Pressed ? BordeSutil : st.Hovered ? SuperficieSuave : parentBg;
                border = st.Hovered ? BordeSutil : Color.Transparent;
                dibujarBorde = st.Hovered || st.Pressed;
                text = st.Hovered || st.Pressed ? TextoPrimario : TextoSecundario;
            }
            else if (st.Variant == "Danger")
            {
                // Discreto en reposo, explícito al pasar el cursor o presionar
                fill = st.Pressed ? Color.FromArgb(241, 212, 209) : st.Hovered ? PeligroFondo : parentBg;
                border = st.Hovered || st.Pressed ? PeligroBorde : Color.FromArgb(228, 208, 205);
                text = PeligroTexto;
            }
            else
            {
                fill = st.Pressed ? BordeSutil : st.Hovered ? SuperficieSuave : SuperficieElevada;
                border = st.Hovered ? Color.FromArgb(186, 177, 164) : BordeControl;
                text = TextoPrimario;
            }

            var rect = new RectangleF(0.5f, 0.5f, btn.Width - 2f, btn.Height - 2f);
            using var path = CrearRutaRedondeada(rect, 7f);
            using var bFill = new SolidBrush(fill);
            g.FillPath(bFill, path);

            if (dibujarBorde)
            {
                using var pBorder = new Pen(border, 1f);
                g.DrawPath(pBorder, path);
            }

            var textSize = TextRenderer.MeasureText(btn.Text, btn.Font);
            int iconSize = st.Icon != IconKind.None ? 14 : 0;
            int gap = st.Icon != IconKind.None ? 7 : 0;
            int totalW = iconSize + gap + textSize.Width;
            int startX = Math.Max(8, (btn.Width - totalW) / 2);

            if (st.Icon != IconKind.None)
            {
                var iconRect = new RectangleF(startX, (btn.Height - iconSize) / 2f, iconSize, iconSize);
                VectorIcons.Draw(g, st.Icon, iconRect, text, 1.5f);
            }

            var textRect = new Rectangle(
                st.Icon != IconKind.None ? startX + iconSize + gap : 4,
                0,
                st.Icon != IconKind.None ? btn.Width - (startX + iconSize + gap) - 6 : btn.Width - 8,
                btn.Height);

            TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
                (st.Icon != IconKind.None ? TextFormatFlags.Left : TextFormatFlags.HorizontalCenter);
            TextRenderer.DrawText(g, btn.Text, btn.Font, textRect, text, flags);
        }

        public static void EstilizarPanelTarjeta(Panel panel, bool seleccionado = false)
        {
            panel.BorderStyle = BorderStyle.None;
            panel.BackColor = Blanco;
            panel.Tag = seleccionado ? "CardSelected" : "CardHairline";
            HabilitarDoubleBuffer(panel);
            panel.Paint -= PanelTarjeta_Paint;
            panel.Paint += PanelTarjeta_Paint;
            panel.Resize -= PanelTarjeta_Resize;
            panel.Resize += PanelTarjeta_Resize;
            panel.Invalidate();
        }

        private static void PanelTarjeta_Resize(object? sender, EventArgs e)
        {
            if (sender is Control ctrl) ctrl.Invalidate();
        }

        private static void PanelTarjeta_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Control ctrl) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color parentBg = ctrl.Parent?.BackColor ?? FondoPrincipal;
            if (parentBg == Color.Transparent) parentBg = FondoPrincipal;

            // Esquinas redondeadas limpias y silenciosas (sin sombras pesadas en cada caja)
            const float radio = 8f;
            var fullRect = new RectangleF(0, 0, ctrl.Width, ctrl.Height);
            var cardRect = new RectangleF(0.5f, 0.5f, Math.Max(1f, ctrl.Width - 2f), Math.Max(1f, ctrl.Height - 2f));

            using var outerPath = new GraphicsPath();
            outerPath.AddRectangle(fullRect);
            using var cardPath = CrearRutaRedondeada(cardRect, radio);
            outerPath.AddPath(cardPath, false);

            using var cornerBrush = new SolidBrush(parentBg);
            g.FillPath(cornerBrush, outerPath);

            bool sel = Equals(ctrl.Tag, "CardSelected");
            if (sel)
            {
                var shadowRect = new RectangleF(1f, 1.5f, Math.Max(1f, ctrl.Width - 2.5f), Math.Max(1f, ctrl.Height - 2.5f));
                using var shadowPath = CrearRutaRedondeada(shadowRect, radio);
                using var shadowPen = new Pen(Color.FromArgb(26, 31, 53, 46), 2f);
                g.DrawPath(shadowPen, shadowPath);
            }

            using var borderPen = new Pen(sel ? AccionPrimaria : BordeSutil, sel ? 2f : 1f);
            g.DrawPath(borderPen, cardPath);
        }

        public static void EstilizarTabControl(TabControl tab) =>
            EstilizarTabControl(tab, 206);

        public static void EstilizarTabControl(TabControl tab, int anchoTab)
        {
            tab.DrawMode = TabDrawMode.OwnerDrawFixed;
            tab.SizeMode = TabSizeMode.Fixed;
            tab.ItemSize = new Size(Math.Max(90, anchoTab), 38);
            tab.Padding = new Point(14, 6);
            tab.DrawItem -= TabControl_DrawItem;
            tab.DrawItem += TabControl_DrawItem;
        }

        private static void TabControl_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (sender is not TabControl tab || e.Index < 0 || e.Index >= tab.TabPages.Count) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            bool selected = e.Index == tab.SelectedIndex;
            var bounds = tab.GetTabRect(e.Index);

            using var bgBrush = new SolidBrush(selected ? Blanco : FondoPrincipal);
            g.FillRectangle(bgBrush, bounds);

            using var baseLine = new Pen(BordeSuave, 1f);
            g.DrawLine(baseLine, bounds.Left, bounds.Bottom - 1, bounds.Right, bounds.Bottom - 1);

            if (selected)
            {
                using var activeBrush = new SolidBrush(Primario);
                g.FillRectangle(activeBrush, bounds.Left + 8, bounds.Bottom - 3, bounds.Width - 16, 3);
            }

            using var font = new Font("Segoe UI", 9.25f, selected ? FontStyle.Bold : FontStyle.Regular);
            Color fg = selected ? Primario : TextoSuave;
            TextRenderer.DrawText(
                g,
                tab.TabPages[e.Index].Text,
                font,
                bounds,
                fg,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        public static void EstilizarGrid(DataGridView grid)
        {
            HabilitarDoubleBuffer(grid);
            grid.BackgroundColor = Blanco;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Color.FromArgb(240, 236, 229);
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 246, 241);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = TextoSuave;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 6, 10, 6);
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(248, 246, 241);
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = TextoSuave;
            grid.ColumnHeadersHeight = 40;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(252, 251, 248);
            grid.DefaultCellStyle.BackColor = Blanco;
            grid.DefaultCellStyle.ForeColor = TextoOscuro;
            grid.DefaultCellStyle.Padding = new Padding(10, 4, 10, 4);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(236, 231, 221);
            grid.DefaultCellStyle.SelectionForeColor = TextoOscuro;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9f);
            grid.RowTemplate.Height = 40;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        public static void ConfigurarColumnas(
            DataGridView grid,
            params (string Propiedad, string Titulo, float Peso, int MinAncho, string? Formato)[] columnas)
        {
            EstilizarGrid(grid);
            grid.AutoGenerateColumns = false;
            grid.Columns.Clear();

            foreach (var col in columnas)
            {
                var c = new DataGridViewTextBoxColumn
                {
                    DataPropertyName = col.Propiedad,
                    Name = col.Propiedad,
                    HeaderText = col.Titulo,
                    FillWeight = col.Peso,
                    MinimumWidth = col.MinAncho
                };
                if (!string.IsNullOrEmpty(col.Formato))
                    c.DefaultCellStyle.Format = col.Formato;
                grid.Columns.Add(c);
            }

            grid.CellPainting -= Grid_EstadoCellPainting;
            grid.CellPainting += Grid_EstadoCellPainting;
        }

        private static void Grid_EstadoCellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (sender is not DataGridView grid || e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string colName = grid.Columns[e.ColumnIndex].DataPropertyName;
            if (colName is not ("Estado" or "EstadoOperativo" or "EstadoOperativoActual" or "EstadoPedido" or "Severidad")) return;

            string raw = e.Value?.ToString() ?? string.Empty;
            if (string.IsNullOrEmpty(raw)) return;

            e.PaintBackground(e.CellBounds, true);

            var (fondo, texto, punto) = ColoresEstado(raw);
            string label = EtiquetaEstadoLegible(raw);

            var g = e.Graphics!;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            using var fBadge = new Font("Segoe UI", 8f, FontStyle.Bold);
            var textSize = TextRenderer.MeasureText(label, fBadge);
            int pillW = Math.Min(e.CellBounds.Width - 12, textSize.Width + 22);
            int pillH = 24;
            int pillX = e.CellBounds.X + 8;
            int pillY = e.CellBounds.Y + (e.CellBounds.Height - pillH) / 2;

            var pillRect = new RectangleF(pillX, pillY, pillW, pillH);
            using var path = CrearRutaRedondeada(pillRect, 12f);
            using var bgBrush = new SolidBrush(fondo);
            g.FillPath(bgBrush, path);

            using var dotBrush = new SolidBrush(punto);
            g.FillEllipse(dotBrush, pillX + 8, pillY + (pillH - 6) / 2f, 6, 6);

            var textRect = new Rectangle(pillX + 17, pillY, pillW - 20, pillH);
            TextRenderer.DrawText(g, label, fBadge, textRect, texto,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);

            e.Handled = true;
        }

        public static void AplicarEstiloFormulario(Form form)
        {
            HabilitarDoubleBuffer(form);
            form.BackColor = FondoPrincipal;
            form.ForeColor = TextoOscuro;
            AplicarEstiloControles(form.Controls);
        }

        private static void AplicarEstiloControles(Control.ControlCollection controls)
        {
            foreach (Control ctrl in controls)
            {
                if (Equals(ctrl.Tag, "NoAutoTheme"))
                    continue;

                switch (ctrl)
                {
                    case TabControl tab:
                        EstilizarTabControl(tab);
                        break;

                    case TabPage tabPage:
                        tabPage.BackColor = FondoPrincipal;
                        tabPage.ForeColor = TextoOscuro;
                        break;

                    case FlowLayoutPanel flp:
                        HabilitarDoubleBuffer(flp);
                        if (flp.BackColor == Color.FromArgb(243, 246, 250) || flp.BackColor == Color.FromArgb(247, 245, 240))
                            flp.BackColor = FondoPrincipal;
                        break;

                    case Panel pnl:
                        HabilitarDoubleBuffer(pnl);
                        if (pnl.BackColor == Color.FromArgb(243, 246, 250) || pnl.BackColor == Color.FromArgb(247, 245, 240))
                            pnl.BackColor = FondoPrincipal;

                        if (pnl.BorderStyle == BorderStyle.FixedSingle)
                            EstilizarPanelTarjeta(pnl);
                        break;

                    case TextBox txt:
                        txt.BorderStyle = BorderStyle.FixedSingle;
                        txt.BackColor = Blanco;
                        txt.ForeColor = TextoOscuro;
                        break;

                    case ComboBox cbo:
                        cbo.FlatStyle = FlatStyle.Standard;
                        cbo.BackColor = Blanco;
                        cbo.ForeColor = TextoOscuro;
                        break;

                    case NumericUpDown num:
                        num.BorderStyle = BorderStyle.FixedSingle;
                        num.BackColor = Blanco;
                        num.ForeColor = TextoOscuro;
                        break;

                    case GroupBox grp:
                        grp.ForeColor = TextoOscuro;
                        grp.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
                        break;

                    case Label lbl:
                        if (lbl.BorderStyle == BorderStyle.FixedSingle)
                        {
                            // Evitar tarjeta anidada dentro de otra tarjeta: bloque plano y limpio
                            EstilizarBloqueResumen(lbl);
                        }
                        else if (lbl.ForeColor == Color.FromArgb(15, 30, 54) || lbl.ForeColor == Color.FromArgb(30, 41, 59))
                        {
                            lbl.ForeColor = TextoPrimario;
                        }
                        else if (lbl.ForeColor == Color.FromArgb(100, 116, 139))
                        {
                            lbl.ForeColor = TextoSecundario;
                        }
                        break;

                    case Button btn:
                        NormalizarBoton(btn);
                        break;

                    case DataGridView dgv:
                        EstilizarGrid(dgv);
                        break;
                }

                if (ctrl.HasChildren)
                    AplicarEstiloControles(ctrl.Controls);
            }
        }

        public static void EstilizarBloqueResumen(Label lbl)
        {
            lbl.BorderStyle = BorderStyle.None;
            lbl.BackColor = SuperficieBase;
            lbl.ForeColor = TextoPrimario;
            lbl.Font = FuenteCuerpo;
            lbl.Padding = new Padding(Espaciado.Medium, Espaciado.Small, Espaciado.Medium, Espaciado.Small);
            lbl.Paint -= PanelTarjeta_Paint;
            lbl.Paint -= BloqueResumen_Paint;
            lbl.Paint += BloqueResumen_Paint;
        }

        private static void BloqueResumen_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Control ctrl || ctrl.Width <= 2 || ctrl.Height <= 2) return;
            using var pen = new Pen(BordeSutil, 1f);
            e.Graphics.DrawLine(pen, 0, 0, ctrl.Width, 0);
            e.Graphics.DrawLine(pen, 0, ctrl.Height - 1, ctrl.Width, ctrl.Height - 1);
        }

        private static void NormalizarBoton(Button btn)
        {
            if (btn.Tag is ButtonVisualState) return;
            Color c = btn.BackColor;
            string txt = (btn.Text ?? string.Empty).Trim();

            if (c == Color.FromArgb(220, 38, 38) || c == Color.FromArgb(185, 28, 28))
            {
                EstilizarBotonPeligro(btn);
                return;
            }

            if (txt.StartsWith("Limpiar", StringComparison.OrdinalIgnoreCase) ||
                txt.StartsWith("Refrescar", StringComparison.OrdinalIgnoreCase) ||
                txt.StartsWith("Actualizar", StringComparison.OrdinalIgnoreCase) ||
                txt.StartsWith("Vaciar", StringComparison.OrdinalIgnoreCase))
            {
                EstilizarBotonTerciario(btn);
                return;
            }

            if (c == Color.FromArgb(100, 116, 139) ||
                c == Color.FromArgb(234, 179, 8) ||
                c == Color.FromArgb(200, 157, 84) ||
                c == Color.FromArgb(217, 119, 6))
            {
                EstilizarBotonSecundario(btn);
                return;
            }

            if (c == Color.FromArgb(37, 99, 235) ||
                c == Color.FromArgb(30, 64, 175) ||
                c == Color.FromArgb(22, 163, 74) ||
                c == Color.FromArgb(21, 128, 61) ||
                c == Color.FromArgb(15, 30, 54) ||
                c == Primario)
            {
                EstilizarBotonPrimario(btn);
                return;
            }
        }

        public static void AplicarBordeRedondeado(Control ctrl, int radio = 10)
        {
            using var path = CrearRutaRedondeada(new RectangleF(0, 0, ctrl.Width, ctrl.Height), radio);
            ctrl.Region = new Region(path);
        }

        private static readonly ConditionalWeakTable<FlowLayoutPanel, BarraFiltrosBinding> _barrasFiltros = new();

        private sealed class BarraFiltrosBinding
        {
            private readonly FlowLayoutPanel _flp;
            private Control? _parentActual;

            public BarraFiltrosBinding(FlowLayoutPanel flp)
            {
                _flp = flp;
                _flp.ParentChanged += OnParentChanged;
                _flp.Disposed += OnDisposed;
                VincularParent(_flp.Parent);
            }

            public void ActualizarMaximo()
            {
                if (_flp.IsDisposed || _parentActual == null || _parentActual.IsDisposed)
                    return;

                int anchoDisponible = Math.Max(200, _parentActual.ClientSize.Width - _parentActual.Padding.Horizontal);
                var nuevoMax = new Size(anchoDisponible, 0);
                if (_flp.MaximumSize != nuevoMax)
                    _flp.MaximumSize = nuevoMax;
            }

            private void VincularParent(Control? nuevoParent)
            {
                if (ReferenceEquals(_parentActual, nuevoParent))
                {
                    ActualizarMaximo();
                    return;
                }

                if (_parentActual != null)
                    _parentActual.Resize -= OnParentResize;

                _parentActual = nuevoParent;

                if (_parentActual != null)
                {
                    _parentActual.Resize += OnParentResize;
                    ActualizarMaximo();
                }
            }

            private void OnParentChanged(object? sender, EventArgs e) =>
                VincularParent(_flp.Parent);

            private void OnParentResize(object? sender, EventArgs e) =>
                ActualizarMaximo();

            private void OnDisposed(object? sender, EventArgs e)
            {
                _flp.ParentChanged -= OnParentChanged;
                _flp.Disposed -= OnDisposed;
                if (_parentActual != null)
                {
                    _parentActual.Resize -= OnParentResize;
                    _parentActual = null;
                }
                _barrasFiltros.Remove(_flp);
            }
        }

        public static void ConfigurarBarraFiltros(FlowLayoutPanel flp)
        {
            ArgumentNullException.ThrowIfNull(flp);
            if (flp.IsDisposed)
                return;

            HabilitarDoubleBuffer(flp);
            flp.Dock = DockStyle.Top;
            flp.AutoSize = true;
            flp.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flp.WrapContents = true;
            flp.FlowDirection = FlowDirection.LeftToRight;
            flp.BackColor = SuperficieBarraFiltros;
            flp.Padding = new Padding(Espaciado.Medium, Espaciado.Small, Espaciado.Medium, Espaciado.Small);
            flp.Paint -= BarraFiltros_Paint;
            flp.Paint += BarraFiltros_Paint;

            var binding = _barrasFiltros.GetValue(flp, panel => new BarraFiltrosBinding(panel));
            binding.ActualizarMaximo();
        }

        private static void BarraFiltros_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Control ctrl || ctrl.Width <= 0 || ctrl.Height <= 0) return;
            using var pen = new Pen(BordeSutil, 1f);
            e.Graphics.DrawLine(pen, 0, ctrl.Height - 1, ctrl.Width, ctrl.Height - 1);
        }

        public static void LimpiarControlesConDispose(Control contenedor)
        {
            ArgumentNullException.ThrowIfNull(contenedor);
            if (contenedor.IsDisposed)
                return;

            contenedor.SuspendLayout();
            try
            {
                Control[] hijos = contenedor.Controls.Cast<Control>().ToArray();
                contenedor.Controls.Clear();
                foreach (Control hijo in hijos)
                {
                    if (!hijo.IsDisposed)
                        hijo.Dispose();
                }
            }
            finally
            {
                contenedor.ResumeLayout(true);
            }
        }

        public static void AjustarSplitSeguro(SplitContainer split, int distanciaDeseada, int min1, int min2)
        {
            ArgumentNullException.ThrowIfNull(split);
            if (split.IsDisposed || split.Panel1Collapsed || split.Panel2Collapsed)
                return;

            int total = split.Orientation == Orientation.Vertical ? split.Width : split.Height;
            int disponible = total - split.SplitterWidth;
            if (disponible <= 0)
                return;

            int reqMin1 = Math.Max(0, min1);
            int reqMin2 = Math.Max(0, min2);
            int effMin1;
            int effMin2;

            if ((long)reqMin1 + reqMin2 <= disponible)
            {
                effMin1 = reqMin1;
                effMin2 = reqMin2;
            }
            else
            {
                long suma = (long)reqMin1 + reqMin2;
                effMin1 = (int)(disponible * (long)reqMin1 / suma);
                effMin2 = disponible - effMin1;
            }

            int maxDistancia = Math.Max(effMin1, disponible - effMin2);
            int distanciaFinal = Math.Clamp(distanciaDeseada, effMin1, maxDistancia);

            if (split.Panel1MinSize == effMin1 &&
                split.Panel2MinSize == effMin2 &&
                split.SplitterDistance == distanciaFinal)
            {
                return;
            }

            split.Panel1MinSize = 0;
            split.Panel2MinSize = 0;
            split.SplitterDistance = distanciaFinal;
            split.Panel1MinSize = effMin1;
            split.Panel2MinSize = effMin2;
        }
    }
}
