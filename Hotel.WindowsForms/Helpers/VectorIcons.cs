using System.Drawing.Drawing2D;

namespace Hotel.WindowsForms.Helpers
{
    public enum IconKind
    {
        None,
        Home,
        Compass,
        Calendar,
        Bed,
        Layers,
        PlusCircle,
        Key,
        Users,
        Utensils,
        BookOpen,
        BarChart,
        Shield,
        LogOut,
        Menu,
        Clock,
        TrendingUp,
        Sparkles,
        CheckCircle,
        MessageCircle,
        Send
    }

    public static class VectorIcons
    {
        public static void Draw(Graphics g, IconKind kind, RectangleF rect, Color color, float strokeWidth = 1.55f)
        {
            if (kind == IconKind.None) return;

            var prevSmooth = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float x = rect.X;
            float y = rect.Y;
            float w = rect.Width;
            float h = rect.Height;
            float u = Math.Min(w, h) / 16f;

            using var pen = new Pen(color, strokeWidth)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            };
            using var brush = new SolidBrush(color);

            switch (kind)
            {
                case IconKind.Home:
                    g.DrawLines(pen, [
                        new PointF(x + 2 * u, y + 7.5f * u),
                        new PointF(x + 8 * u, y + 2.2f * u),
                        new PointF(x + 14 * u, y + 7.5f * u)
                    ]);
                    g.DrawLines(pen, [
                        new PointF(x + 3.5f * u, y + 6.5f * u),
                        new PointF(x + 3.5f * u, y + 13.5f * u),
                        new PointF(x + 12.5f * u, y + 13.5f * u),
                        new PointF(x + 12.5f * u, y + 6.5f * u)
                    ]);
                    g.DrawRectangle(pen, x + 6.7f * u, y + 9.5f * u, 2.6f * u, 4 * u);
                    break;

                case IconKind.Compass:
                    g.DrawEllipse(pen, x + 1.8f * u, y + 1.8f * u, 12.4f * u, 12.4f * u);
                    g.DrawPolygon(pen, [
                        new PointF(x + 10.6f * u, y + 5.4f * u),
                        new PointF(x + 9.1f * u, y + 9.1f * u),
                        new PointF(x + 5.4f * u, y + 10.6f * u),
                        new PointF(x + 6.9f * u, y + 6.9f * u)
                    ]);
                    break;

                case IconKind.Calendar:
                    g.DrawRectangle(pen, x + 2 * u, y + 3.5f * u, 12 * u, 10.5f * u);
                    g.DrawLine(pen, x + 2 * u, y + 6.8f * u, x + 14 * u, y + 6.8f * u);
                    g.DrawLine(pen, x + 5.2f * u, y + 1.8f * u, x + 5.2f * u, y + 4.5f * u);
                    g.DrawLine(pen, x + 10.8f * u, y + 1.8f * u, x + 10.8f * u, y + 4.5f * u);
                    break;

                case IconKind.Bed:
                    g.DrawLine(pen, x + 1.8f * u, y + 4.5f * u, x + 1.8f * u, y + 13 * u);
                    g.DrawLine(pen, x + 1.8f * u, y + 10.2f * u, x + 14.2f * u, y + 10.2f * u);
                    g.DrawLine(pen, x + 14.2f * u, y + 7.5f * u, x + 14.2f * u, y + 13 * u);
                    g.DrawRectangle(pen, x + 3.5f * u, y + 6.8f * u, 3.3f * u, 2.2f * u);
                    g.DrawLine(pen, x + 7.5f * u, y + 7.5f * u, x + 14.2f * u, y + 7.5f * u);
                    break;

                case IconKind.Layers:
                    g.DrawPolygon(pen, [
                        new PointF(x + 8 * u, y + 2.2f * u),
                        new PointF(x + 14 * u, y + 5.5f * u),
                        new PointF(x + 8 * u, y + 8.8f * u),
                        new PointF(x + 2 * u, y + 5.5f * u)
                    ]);
                    g.DrawLines(pen, [
                        new PointF(x + 2 * u, y + 8.8f * u),
                        new PointF(x + 8 * u, y + 12.1f * u),
                        new PointF(x + 14 * u, y + 8.8f * u)
                    ]);
                    g.DrawLines(pen, [
                        new PointF(x + 2 * u, y + 11.4f * u),
                        new PointF(x + 8 * u, y + 14.3f * u),
                        new PointF(x + 14 * u, y + 11.4f * u)
                    ]);
                    break;

                case IconKind.PlusCircle:
                    g.DrawEllipse(pen, x + 1.8f * u, y + 1.8f * u, 12.4f * u, 12.4f * u);
                    g.DrawLine(pen, x + 8 * u, y + 5.2f * u, x + 8 * u, y + 10.8f * u);
                    g.DrawLine(pen, x + 5.2f * u, y + 8 * u, x + 10.8f * u, y + 8 * u);
                    break;

                case IconKind.Key:
                    g.DrawEllipse(pen, x + 2.2f * u, y + 5 * u, 5.2f * u, 5.2f * u);
                    g.DrawLine(pen, x + 7.4f * u, y + 7.6f * u, x + 14 * u, y + 7.6f * u);
                    g.DrawLine(pen, x + 11.5f * u, y + 7.6f * u, x + 11.5f * u, y + 10.4f * u);
                    g.DrawLine(pen, x + 13.8f * u, y + 7.6f * u, x + 13.8f * u, y + 9.8f * u);
                    break;

                case IconKind.Users:
                    g.DrawEllipse(pen, x + 4 * u, y + 2.6f * u, 4.4f * u, 4.4f * u);
                    g.DrawArc(pen, x + 1.8f * u, y + 8.6f * u, 8.8f * u, 6.4f * u, 180, 180);
                    g.DrawArc(pen, x + 9.2f * u, y + 3.4f * u, 3.6f * u, 3.6f * u, -90, 180);
                    g.DrawArc(pen, x + 9.5f * u, y + 9 * u, 4.8f * u, 5.4f * u, 210, 140);
                    break;

                case IconKind.Utensils:
                    g.DrawLine(pen, x + 4.5f * u, y + 2.2f * u, x + 4.5f * u, y + 13.8f * u);
                    g.DrawLine(pen, x + 2.8f * u, y + 2.2f * u, x + 2.8f * u, y + 6.2f * u);
                    g.DrawLine(pen, x + 6.2f * u, y + 2.2f * u, x + 6.2f * u, y + 6.2f * u);
                    g.DrawLine(pen, x + 2.8f * u, y + 6.2f * u, x + 6.2f * u, y + 6.2f * u);
                    g.DrawLine(pen, x + 11.5f * u, y + 2.2f * u, x + 11.5f * u, y + 13.8f * u);
                    g.DrawArc(pen, x + 9.4f * u, y + 2.2f * u, 4.2f * u, 6.2f * u, -90, 180);
                    break;

                case IconKind.BookOpen:
                    g.DrawArc(pen, x + 1.8f * u, y + 3 * u, 6.2f * u, 3.2f * u, 180, 180);
                    g.DrawArc(pen, x + 8 * u, y + 3 * u, 6.2f * u, 3.2f * u, 180, 180);
                    g.DrawLine(pen, x + 1.8f * u, y + 4.6f * u, x + 1.8f * u, y + 12.6f * u);
                    g.DrawLine(pen, x + 8 * u, y + 4.6f * u, x + 8 * u, y + 13.2f * u);
                    g.DrawLine(pen, x + 14.2f * u, y + 4.6f * u, x + 14.2f * u, y + 12.6f * u);
                    g.DrawLine(pen, x + 1.8f * u, y + 12.6f * u, x + 8 * u, y + 13.2f * u);
                    g.DrawLine(pen, x + 14.2f * u, y + 12.6f * u, x + 8 * u, y + 13.2f * u);
                    break;

                case IconKind.BarChart:
                    g.DrawLine(pen, x + 2 * u, y + 13.5f * u, x + 14 * u, y + 13.5f * u);
                    g.DrawLine(pen, x + 4.2f * u, y + 13.5f * u, x + 4.2f * u, y + 8.2f * u);
                    g.DrawLine(pen, x + 8 * u, y + 13.5f * u, x + 8 * u, y + 3.5f * u);
                    g.DrawLine(pen, x + 11.8f * u, y + 13.5f * u, x + 11.8f * u, y + 6.2f * u);
                    break;

                case IconKind.Shield:
                    g.DrawPolygon(pen, [
                        new PointF(x + 8 * u, y + 1.8f * u),
                        new PointF(x + 13.4f * u, y + 4.2f * u),
                        new PointF(x + 12.8f * u, y + 9.4f * u),
                        new PointF(x + 8 * u, y + 14.2f * u),
                        new PointF(x + 3.2f * u, y + 9.4f * u),
                        new PointF(x + 2.6f * u, y + 4.2f * u)
                    ]);
                    break;

                case IconKind.LogOut:
                    g.DrawLines(pen, [
                        new PointF(x + 6.5f * u, y + 2.5f * u),
                        new PointF(x + 2.5f * u, y + 2.5f * u),
                        new PointF(x + 2.5f * u, y + 13.5f * u),
                        new PointF(x + 6.5f * u, y + 13.5f * u)
                    ]);
                    g.DrawLine(pen, x + 6.5f * u, y + 8 * u, x + 13.5f * u, y + 8 * u);
                    g.DrawLines(pen, [
                        new PointF(x + 10.8f * u, y + 5.2f * u),
                        new PointF(x + 13.5f * u, y + 8 * u),
                        new PointF(x + 10.8f * u, y + 10.8f * u)
                    ]);
                    break;

                case IconKind.Menu:
                    g.DrawLine(pen, x + 2.2f * u, y + 4.4f * u, x + 13.8f * u, y + 4.4f * u);
                    g.DrawLine(pen, x + 2.2f * u, y + 8 * u, x + 13.8f * u, y + 8 * u);
                    g.DrawLine(pen, x + 2.2f * u, y + 11.6f * u, x + 13.8f * u, y + 11.6f * u);
                    break;

                case IconKind.Clock:
                    g.DrawEllipse(pen, x + 2 * u, y + 2 * u, 12 * u, 12 * u);
                    g.DrawLine(pen, x + 8 * u, y + 4.8f * u, x + 8 * u, y + 8 * u);
                    g.DrawLine(pen, x + 8 * u, y + 8 * u, x + 10.6f * u, y + 9.5f * u);
                    break;

                case IconKind.TrendingUp:
                    g.DrawLines(pen, [
                        new PointF(x + 2 * u, y + 11.5f * u),
                        new PointF(x + 6.2f * u, y + 7.2f * u),
                        new PointF(x + 9.2f * u, y + 9.5f * u),
                        new PointF(x + 14 * u, y + 4.2f * u)
                    ]);
                    g.DrawLines(pen, [
                        new PointF(x + 10.6f * u, y + 4.2f * u),
                        new PointF(x + 14 * u, y + 4.2f * u),
                        new PointF(x + 14 * u, y + 7.5f * u)
                    ]);
                    break;

                case IconKind.Sparkles:
                    g.DrawLines(pen, [
                        new PointF(x + 8 * u, y + 2 * u),
                        new PointF(x + 9.5f * u, y + 6.5f * u),
                        new PointF(x + 14 * u, y + 8 * u),
                        new PointF(x + 9.5f * u, y + 9.5f * u),
                        new PointF(x + 8 * u, y + 14 * u),
                        new PointF(x + 6.5f * u, y + 9.5f * u),
                        new PointF(x + 2 * u, y + 8 * u),
                        new PointF(x + 6.5f * u, y + 6.5f * u),
                        new PointF(x + 8 * u, y + 2 * u)
                    ]);
                    break;

                case IconKind.CheckCircle:
                    g.DrawEllipse(pen, x + 1.8f * u, y + 1.8f * u, 12.4f * u, 12.4f * u);
                    g.DrawLines(pen, [
                        new PointF(x + 5.2f * u, y + 8.1f * u),
                        new PointF(x + 7.2f * u, y + 10.2f * u),
                        new PointF(x + 11.2f * u, y + 5.8f * u)
                    ]);
                    break;

                case IconKind.MessageCircle:
                    using (var bubblePath = new GraphicsPath())
                    {
                        bubblePath.AddArc(x + 2.4f * u, y + 2f * u, 11.2f * u, 11.2f * u, 160f, 310f);
                        bubblePath.AddLine(x + 6.08f * u, y + 12.86f * u, x + 2.2f * u, y + 13.8f * u);
                        bubblePath.CloseFigure();
                        g.DrawPath(pen, bubblePath);
                    }
                    break;

                case IconKind.Send:
                    g.DrawPolygon(pen, [
                        new PointF(x + 14f * u, y + 2f * u),
                        new PointF(x + 9.6f * u, y + 14f * u),
                        new PointF(x + 7.2f * u, y + 8.8f * u),
                        new PointF(x + 2f * u, y + 6.4f * u)
                    ]);
                    g.DrawLine(pen, x + 14f * u, y + 2f * u, x + 7.2f * u, y + 8.8f * u);
                    break;
            }

            g.SmoothingMode = prevSmooth;
        }
    }
}
