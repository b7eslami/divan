using System;
using System.Drawing;
using System.Windows.Forms;

namespace Divan.UI
{
    /// <summary>
    /// پنل کارت سفید با حاشیه — برای بخش‌های محتوایی مثل «آخرین فاکتورها»
    /// </summary>
    internal class CardPanel : Panel
    {
        public CardPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = UiTheme.CardBg;
            Padding = new Padding(16, 8, 16, 16);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            using (var pen = new Pen(UiTheme.CardBorder))
                e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
        }
    }
}
