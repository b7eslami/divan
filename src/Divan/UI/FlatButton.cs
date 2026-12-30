using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Divan.UI
{
    /// <summary>
    /// دکمه تخت با گوشه گرد — پررنگ (رنگ برند) یا خط‌دار (سفید با حاشیه)
    /// </summary>
    internal class FlatButton : Control
    {
        private readonly bool _primary;
        private bool _hover;

        public FlatButton(string text, bool primary)
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Cursor = Cursors.Hand;
            TabStop = false;
            Text = text;
            _primary = primary;
            Font = UiTheme.Get(8.75f, true);
            Size = new Size(170, 36);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _hover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hover = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var path = UiTheme.RoundedPath(rect, 8))
            {
                if (_primary)
                {
                    using (var b = new SolidBrush(_hover ? UiTheme.AccentDark : UiTheme.Accent))
                        g.FillPath(b, path);
                }
                else
                {
                    using (var b = new SolidBrush(_hover ? UiTheme.AccentLight : Color.White))
                        g.FillPath(b, path);
                    using (var p = new Pen(UiTheme.Accent))
                        g.DrawPath(p, path);
                }
            }

            Color fore = _primary ? Color.White : UiTheme.AccentDark;
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, fore,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                | TextFormatFlags.RightToLeft | TextFormatFlags.NoPrefix
                | TextFormatFlags.SingleLine);
        }
    }
}
