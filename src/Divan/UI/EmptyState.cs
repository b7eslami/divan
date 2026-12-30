using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Divan.UI
{
    /// <summary>
    /// حالت خالی — آیکن در دایره + پیام + راهنما، وسط‌چین
    /// </summary>
    internal class EmptyState : Control
    {
        public IconKind Icon { get; set; }
        public string Title { get; set; }
        public string Hint { get; set; }

        private readonly Font _titleFont;
        private readonly Font _hintFont;

        public EmptyState()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = UiTheme.CardBg;
            _titleFont = UiTheme.Get(10f, true);
            _hintFont = UiTheme.Get(8.5f);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int d = 64;
            var circle = new Rectangle((Width - d) / 2, 14, d, d);
            using (var b = new SolidBrush(UiTheme.NeutralBg))
                g.FillEllipse(b, circle);
            VectorIcons.Draw(g, Icon, new RectangleF(circle.X + 18, circle.Y + 18, 28, 28), UiTheme.TextSecondary);

            var titleRect = new Rectangle(16, circle.Bottom + 10, Width - 32, 28);
            TextRenderer.DrawText(g, Title, _titleFont, titleRect, UiTheme.TextPrimary,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                | TextFormatFlags.RightToLeft | TextFormatFlags.NoPrefix
                | TextFormatFlags.SingleLine);

            var hintRect = new Rectangle(32, titleRect.Bottom, Width - 64, 24);
            TextRenderer.DrawText(g, Hint, _hintFont, hintRect, UiTheme.TextSecondary,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                | TextFormatFlags.RightToLeft | TextFormatFlags.NoPrefix
                | TextFormatFlags.SingleLine);
        }
    }
}
