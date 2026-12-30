using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Divan.UI
{
    internal enum IconKind
    {
        Dashboard,
        SalesInvoice,
        PurchaseInvoice,
        Ledger,
        Customers,
        Cashbox,
        Inventory,
        Categories,
        Reports,
        Backup,
        Settings,
        Help,
        Power,
        Document,
        Wallet
    }

    /// <summary>
    /// آیکن‌های برداری — همه با کد و GDI+ رسم می‌شوند؛
    /// بدون هیچ وابستگی به فونت آیکن ویندوز (سازگار با ویندوز ۷)
    /// </summary>
    internal static class VectorIcons
    {
        public static void Draw(Graphics g, IconKind kind, RectangleF a, Color color)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float w = Math.Max(1.3f, a.Width / 12f);
            using (var pen = new Pen(color, w))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;

                float x = a.X, y = a.Y, wS = a.Width, hS = a.Height;

                switch (kind)
                {
                    case IconKind.Dashboard:
                        DrawRoundedRect(g, pen, x, y, wS * 0.46f, hS * 0.46f, wS * 0.09f);
                        DrawRoundedRect(g, pen, x + wS * 0.54f, y, wS * 0.46f, hS * 0.46f, wS * 0.09f);
                        DrawRoundedRect(g, pen, x, y + hS * 0.54f, wS * 0.46f, hS * 0.46f, wS * 0.09f);
                        DrawRoundedRect(g, pen, x + wS * 0.54f, y + hS * 0.54f, wS * 0.46f, hS * 0.46f, wS * 0.09f);
                        break;

                    case IconKind.SalesInvoice:
                        // سند + پیکان رو به بالا (فروش)
                        DrawRoundedRect(g, pen, x, y, wS * 0.64f, hS, wS * 0.08f);
                        g.DrawLine(pen, x + wS * 0.12f, y + hS * 0.26f, x + wS * 0.48f, y + hS * 0.26f);
                        g.DrawLine(pen, x + wS * 0.12f, y + hS * 0.5f, x + wS * 0.48f, y + hS * 0.5f);
                        g.DrawLine(pen, x + wS * 0.12f, y + hS * 0.74f, x + wS * 0.34f, y + hS * 0.74f);
                        DrawArrowUp(g, pen, x + wS * 0.84f, y + hS * 0.28f, hS * 0.72f, wS * 0.12f);
                        break;

                    case IconKind.PurchaseInvoice:
                        // سند + پیکان رو به پایین (خرید)
                        DrawRoundedRect(g, pen, x, y, wS * 0.64f, hS, wS * 0.08f);
                        g.DrawLine(pen, x + wS * 0.12f, y + hS * 0.26f, x + wS * 0.48f, y + hS * 0.26f);
                        g.DrawLine(pen, x + wS * 0.12f, y + hS * 0.5f, x + wS * 0.48f, y + hS * 0.5f);
                        g.DrawLine(pen, x + wS * 0.12f, y + hS * 0.74f, x + wS * 0.34f, y + hS * 0.74f);
                        DrawArrowDown(g, pen, x + wS * 0.84f, y + hS * 0.28f, hS * 0.72f, wS * 0.12f);
                        break;

                    case IconKind.Ledger:
                        // کتاب حساب
                        DrawRoundedRect(g, pen, x, y, wS, hS, wS * 0.08f);
                        g.DrawLine(pen, x + wS * 0.72f, y + hS * 0.1f, x + wS * 0.72f, y + hS * 0.9f);
                        g.DrawLine(pen, x + wS * 0.1f, y + hS * 0.3f, x + wS * 0.58f, y + hS * 0.3f);
                        g.DrawLine(pen, x + wS * 0.1f, y + hS * 0.55f, x + wS * 0.58f, y + hS * 0.55f);
                        break;

                    case IconKind.Customers:
                        // دو نفر
                        g.DrawEllipse(pen, x + wS * 0.04f, y + hS * 0.04f, wS * 0.32f, wS * 0.32f);
                        g.DrawEllipse(pen, x + wS * 0.6f, y + hS * 0.1f, wS * 0.26f, wS * 0.26f);
                        g.DrawArc(pen, x - wS * 0.04f, y + hS * 0.5f, wS * 0.64f, wS * 0.64f, 180, 180);
                        g.DrawArc(pen, x + wS * 0.5f, y + hS * 0.56f, wS * 0.54f, hS * 0.5f, 200, 140);
                        break;

                    case IconKind.Cashbox:
                        // اسکناس
                        DrawRoundedRect(g, pen, x, y + hS * 0.2f, wS, hS * 0.6f, wS * 0.1f);
                        g.DrawEllipse(pen, x + wS * 0.39f, y + hS * 0.39f, wS * 0.22f, hS * 0.22f);
                        break;

                    case IconKind.Inventory:
                        // جعبه سه‌بعدی
                        g.DrawLines(pen, new[]
                        {
                            new PointF(x + wS * 0.5f, y),
                            new PointF(x + wS * 0.94f, y + hS * 0.28f),
                            new PointF(x + wS * 0.5f, y + hS * 0.56f),
                            new PointF(x + wS * 0.06f, y + hS * 0.28f),
                            new PointF(x + wS * 0.5f, y)
                        });
                        g.DrawLine(pen, x + wS * 0.06f, y + hS * 0.28f, x + wS * 0.06f, y + hS * 0.78f);
                        g.DrawLine(pen, x + wS * 0.94f, y + hS * 0.28f, x + wS * 0.94f, y + hS * 0.78f);
                        g.DrawLine(pen, x + wS * 0.5f, y + hS * 0.56f, x + wS * 0.5f, y + hS * 0.98f);
                        g.DrawLines(pen, new[]
                        {
                            new PointF(x + wS * 0.06f, y + hS * 0.78f),
                            new PointF(x + wS * 0.5f, y + hS * 0.98f),
                            new PointF(x + wS * 0.94f, y + hS * 0.78f)
                        });
                        break;

                    case IconKind.Categories:
                        // برچسب کالا
                        using (var path = new GraphicsPath())
                        {
                            path.AddLine(x + wS * 0.98f, y + hS * 0.2f, x + wS * 0.42f, y + hS * 0.2f);
                            path.AddLine(x + wS * 0.42f, y + hS * 0.2f, x + wS * 0.04f, y + hS * 0.5f);
                            path.AddLine(x + wS * 0.04f, y + hS * 0.5f, x + wS * 0.42f, y + hS * 0.8f);
                            path.AddLine(x + wS * 0.42f, y + hS * 0.8f, x + wS * 0.98f, y + hS * 0.8f);
                            path.CloseFigure();
                            g.DrawPath(pen, path);
                        }
                        g.DrawEllipse(pen, x + wS * 0.66f, y + hS * 0.4f, wS * 0.16f, wS * 0.16f);
                        break;

                    case IconKind.Reports:
                        // نمودار ستونی
                        g.DrawLine(pen, x, y + hS * 0.9f, x + wS, y + hS * 0.9f);
                        g.DrawLine(pen, x + wS * 0.16f, y + hS * 0.88f, x + wS * 0.16f, y + hS * 0.52f);
                        g.DrawLine(pen, x + wS * 0.5f, y + hS * 0.88f, x + wS * 0.5f, y + hS * 0.28f);
                        g.DrawLine(pen, x + wS * 0.84f, y + hS * 0.88f, x + wS * 0.84f, y + hS * 0.6f);
                        break;

                    case IconKind.Backup:
                        // پایگاه داده
                        g.DrawEllipse(pen, x + wS * 0.14f, y, wS * 0.72f, hS * 0.22f);
                        g.DrawLine(pen, x + wS * 0.14f, y + hS * 0.11f, x + wS * 0.14f, y + hS * 0.79f);
                        g.DrawLine(pen, x + wS * 0.86f, y + hS * 0.11f, x + wS * 0.86f, y + hS * 0.79f);
                        g.DrawArc(pen, x + wS * 0.14f, y + hS * 0.68f, wS * 0.72f, hS * 0.22f, 0, 180);
                        g.DrawArc(pen, x + wS * 0.14f, y + hS * 0.4f, wS * 0.72f, hS * 0.22f, 0, 180);
                        break;

                    case IconKind.Settings:
                    {
                        // چرخ‌دنده
                        float cx = x + wS / 2f, cy = y + hS / 2f;
                        float r1 = wS * 0.16f, r2 = wS * 0.32f, r3 = wS * 0.44f;
                        g.DrawEllipse(pen, cx - r3, cy - r3, r3 * 2, r3 * 2);
                        g.DrawEllipse(pen, cx - r1, cy - r1, r1 * 2, r1 * 2);
                        for (int i = 0; i < 8; i++)
                        {
                            double ang = i * Math.PI / 4.0;
                            float sx = (float)Math.Cos(ang), sy = (float)Math.Sin(ang);
                            g.DrawLine(pen, cx + sx * r2, cy + sy * r2, cx + sx * r3, cy + sy * r3);
                        }
                        break;
                    }

                    case IconKind.Help:
                        // علامت سؤال در دایره
                        g.DrawEllipse(pen, x + wS * 0.02f, y + hS * 0.02f, wS * 0.96f, hS * 0.96f);
                        g.DrawArc(pen, x + wS * 0.3f, y + hS * 0.12f, wS * 0.4f, hS * 0.38f, 20, 200);
                        g.DrawLine(pen, x + wS * 0.68f, y + hS * 0.34f, x + wS * 0.5f, y + hS * 0.58f);
                        using (var b = new SolidBrush(color))
                            g.FillEllipse(b, x + wS * 0.43f, y + hS * 0.7f, wS * 0.13f, wS * 0.13f);
                        break;

                    case IconKind.Power:
                    {
                        // نماد خروج
                        float cx = x + wS / 2f;
                        g.DrawArc(pen, x + wS * 0.08f, y + hS * 0.08f, wS * 0.84f, hS * 0.84f, 300, 240);
                        g.DrawLine(pen, cx, y + hS * 0.04f, cx, y + hS * 0.48f);
                        break;
                    }

                    case IconKind.Document:
                        // برگه
                        DrawRoundedRect(g, pen, x + wS * 0.16f, y, wS * 0.68f, hS, wS * 0.06f);
                        g.DrawLine(pen, x + wS * 0.28f, y + hS * 0.26f, x + wS * 0.72f, y + hS * 0.26f);
                        g.DrawLine(pen, x + wS * 0.28f, y + hS * 0.5f, x + wS * 0.72f, y + hS * 0.5f);
                        g.DrawLine(pen, x + wS * 0.28f, y + hS * 0.74f, x + wS * 0.56f, y + hS * 0.74f);
                        break;

                    case IconKind.Wallet:
                        // کیف پول
                        DrawRoundedRect(g, pen, x, y + hS * 0.24f, wS, hS * 0.56f, wS * 0.1f);
                        g.DrawLine(pen, x + wS * 0.62f, y + hS * 0.24f, x + wS * 0.62f, y + hS * 0.8f);
                        g.DrawEllipse(pen, x + wS * 0.72f, y + hS * 0.44f, wS * 0.16f, hS * 0.16f);
                        break;
                }
            }
        }

        private static void DrawArrowUp(Graphics g, Pen pen, float cx, float top, float len, float head)
        {
            g.DrawLine(pen, cx, top + head, cx, top + len);
            g.DrawLine(pen, cx - head, top + head * 1.9f, cx, top);
            g.DrawLine(pen, cx + head, top + head * 1.9f, cx, top);
        }

        private static void DrawArrowDown(Graphics g, Pen pen, float cx, float top, float len, float head)
        {
            g.DrawLine(pen, cx, top, cx, top + len - head);
            g.DrawLine(pen, cx - head, top + len - head * 1.9f, cx, top + len);
            g.DrawLine(pen, cx + head, top + len - head * 1.9f, cx, top + len);
        }

        private static void DrawRoundedRect(Graphics g, Pen pen, float x, float y, float w, float h, float r)
        {
            using (var path = new GraphicsPath())
            {
                if (r * 2 > w) r = w / 2f;
                if (r * 2 > h) r = h / 2f;
                path.AddArc(x, y, r * 2, r * 2, 180, 90);
                path.AddArc(x + w - r * 2, y, r * 2, r * 2, 270, 90);
                path.AddArc(x + w - r * 2, y + h - r * 2, r * 2, r * 2, 0, 90);
                path.AddArc(x, y + h - r * 2, r * 2, r * 2, 90, 90);
                path.CloseFigure();
                g.DrawPath(pen, path);
            }
        }
    }
}
