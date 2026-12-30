using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Divan.UI;

namespace Divan.Forms.Pages
{
    /// <summary>
    /// صفحه بخش‌هایی که هنوز ساخته نشده‌اند — مثل هیوا: کارت + نشان «در راه است»
    /// </summary>
    internal class PlaceholderPage : Control
    {
        private readonly string _title;
        private readonly string _hint;
        private readonly IconKind _icon;
        private readonly Font _titleFont;
        private readonly Font _hintFont;
        private readonly Font _chipFont;

        public PlaceholderPage(string title, string hint, IconKind icon)
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = UiTheme.ContentBg;
            _title = title;
            _hint = hint;
            _icon = icon;
            _titleFont = UiTheme.Get(12f, true);
            _hintFont = UiTheme.Get(8.75f);
            _chipFont = UiTheme.Get(8.5f, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int w = 460, h = 282;
            int x = (Width - w) / 2;
            int y = (Height - h) / 2;
            if (y < 20) y = 20;

            var card = new Rectangle(x, y, w, h);
            using (var path = UiTheme.RoundedPath(card, 10))
            {
                using (var b = new SolidBrush(UiTheme.CardBg))
                    g.FillPath(b, path);
                using (var p = new Pen(UiTheme.CardBorder))
                    g.DrawPath(p, path);
            }

            // آیکن در دایره رنگ برند
            int d = 76;
            var circle = new Rectangle(card.X + (card.Width - d) / 2, card.Y + 32, d, d);
            using (var b = new SolidBrush(UiTheme.AccentLight))
                g.FillEllipse(b, circle);
            VectorIcons.Draw(g, _icon, new RectangleF(circle.X + 22, circle.Y + 22, 32, 32), UiTheme.Accent);

            var titleRect = new Rectangle(card.X + 16, card.Y + 124, card.Width - 32, 32);
            TextRenderer.DrawText(g, _title, _titleFont, titleRect, UiTheme.TextPrimary,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                | TextFormatFlags.RightToLeft | TextFormatFlags.NoPrefix
                | TextFormatFlags.SingleLine);

            var hintRect = new Rectangle(card.X + 32, card.Y + 158, card.Width - 64, 24);
            TextRenderer.DrawText(g, _hint, _hintFont, hintRect, UiTheme.TextSecondary,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                | TextFormatFlags.RightToLeft | TextFormatFlags.NoPrefix
                | TextFormatFlags.SingleLine);

            // نشان «در راه است»
            int cw = 96, ch = 26;
            var chip = new Rectangle(card.X + (card.Width - cw) / 2, card.Y + 196, cw, ch);
            using (var path = UiTheme.RoundedPath(chip, 13))
            using (var b = new SolidBrush(UiTheme.AccentLight))
                g.FillPath(b, path);
            TextRenderer.DrawText(g, "در راه است", _chipFont, chip, UiTheme.Accent,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                | TextFormatFlags.RightToLeft | TextFormatFlags.NoPrefix
                | TextFormatFlags.SingleLine);
        }
    }
}
