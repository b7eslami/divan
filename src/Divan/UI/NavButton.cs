using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Divan.UI
{
    /// <summary>
    /// آیتم منوی کناری — آیکن برداری سمت راست + متن، با حالت فعال/هاور
    /// </summary>
    internal class NavButton : Control
    {
        private bool _hover;

        public IconKind Icon { get; }
        public bool IsActive { get; private set; }

        /// <summary>برای «خروج» — در هاور قرمز می‌شود</summary>
        public bool Danger { get; set; }

        public NavButton(string text, IconKind icon)
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Cursor = Cursors.Hand;
            TabStop = false;
            Text = text;
            Icon = icon;
            Font = UiTheme.Get(8.5f);
        }

        public void SetActive(bool active)
        {
            if (IsActive == active) return;
            IsActive = active;
            Invalidate();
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

            Color bg = IsActive ? UiTheme.SidebarActive
                : (_hover ? UiTheme.SidebarHover : UiTheme.SidebarBg);
            using (var b = new SolidBrush(bg))
                g.FillRectangle(b, ClientRectangle);

            // نوار تأکید لبه راست (کنار لبه پنجره)
            if (IsActive)
            {
                using (var b = new SolidBrush(UiTheme.Accent))
                    g.FillRectangle(b, Width - 4, 8, 3, Height - 16);
            }

            Color iconColor = IsActive ? Color.White
                : (Danger && _hover ? UiTheme.Danger : UiTheme.SidebarText);
            var iconArea = new RectangleF(Width - 32, (Height - 16) / 2f, 16, 16);
            VectorIcons.Draw(g, Icon, iconArea, iconColor);

            Color textColor = IsActive ? Color.White
                : (Danger && _hover ? UiTheme.Danger : UiTheme.SidebarText);
            var textRect = new Rectangle(10, 0, Width - 48, Height);
            TextRenderer.DrawText(g, Text, Font, textRect, textColor,
                TextFormatFlags.RightToLeft | TextFormatFlags.Right
                | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix
                | TextFormatFlags.SingleLine);
        }
    }
}
