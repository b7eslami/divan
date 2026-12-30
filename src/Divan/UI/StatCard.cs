using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Divan.UI
{
    /// <summary>
    /// کارت آماری داشبورد — آیکن رنگی + عنوان + مقدار + زیرنویس
    /// </summary>
    internal class StatCard : Control
    {
        private readonly string _caption;
        private readonly string _value;
        private readonly string _sub;
        private readonly IconKind _icon;
        private readonly Color _iconColor;
        private readonly Color _iconBg;
        private readonly Font _captionFont;
        private readonly Font _valueFont;
        private readonly Font _subFont;

        public StatCard(string caption, string value, string sub,
            IconKind icon, Color iconColor, Color iconBg)
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            _caption = caption;
            _value = value;
            _sub = sub;
            _icon = icon;
            _iconColor = iconColor;
            _iconBg = iconBg;
            _captionFont = UiTheme.Get(8.25f);
            _valueFont = UiTheme.Get(12.5f, true);
            _subFont = UiTheme.Get(8f);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var path = UiTheme.RoundedPath(rect, 10))
            {
                using (var b = new SolidBrush(UiTheme.CardBg))
                    g.FillPath(b, path);
                using (var p = new Pen(UiTheme.CardBorder))
                    g.DrawPath(p, path);
            }

            // کاشی آیکن (سمت راست)
            int tile = 30;
            var tileRect = new Rectangle(Width - 14 - tile, 12, tile, tile);
            using (var tp = UiTheme.RoundedPath(tileRect, 8))
            using (var b = new SolidBrush(_iconBg))
                g.FillPath(b, tp);
            VectorIcons.Draw(g, _icon, new RectangleF(tileRect.X + 7, tileRect.Y + 7, 16, 16), _iconColor);

            // عنوان — سمت چپِ کاشی آیکن
            var capRect = new Rectangle(14, 14, Width - 66, 24);
            TextRenderer.DrawText(g, _caption, _captionFont, capRect, UiTheme.TextSecondary,
                TextFormatFlags.RightToLeft | TextFormatFlags.Right
                | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix
                | TextFormatFlags.SingleLine);

            // مقدار
            var valRect = new Rectangle(14, 44, Width - 28, 28);
            TextRenderer.DrawText(g, _value, _valueFont, valRect, UiTheme.TextPrimary,
                TextFormatFlags.RightToLeft | TextFormatFlags.Right
                | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix
                | TextFormatFlags.SingleLine);

            // زیرنویس
            var subRect = new Rectangle(14, 72, Width - 28, 14);
            TextRenderer.DrawText(g, _sub, _subFont, subRect, UiTheme.TextFaint,
                TextFormatFlags.RightToLeft | TextFormatFlags.Right
                | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix
                | TextFormatFlags.SingleLine);
        }
    }
}
