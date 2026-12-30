using System;
using System.Drawing;
using System.Windows.Forms;

namespace Divan.UI
{
    /// <summary>
    /// نوار وضعیت ثابت پایین پنجره — مثل هیوا:
    /// وضعیت اتصال (آفلاین/متصل/قطع) و نسخه برنامه
    /// </summary>
    internal class StatusBar : Control
    {
        public enum ConnectionState
        {
            Offline,
            Online,
            Disconnected
        }

        private ConnectionState _state = ConnectionState.Offline;

        public ConnectionState State
        {
            get { return _state; }
            set { _state = value; Invalidate(); }
        }

        public StatusBar()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Dock = DockStyle.Bottom;
            Height = 34;
            Font = UiTheme.Get(8.25f);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;

            using (var b = new SolidBrush(UiTheme.CardBg))
                g.FillRectangle(b, ClientRectangle);

            using (var pen = new Pen(UiTheme.CardBorder))
                g.DrawLine(pen, 0, 0, Width - 1, 0);

            string message;
            Color dotColor;
            switch (_state)
            {
                case ConnectionState.Online:
                    message = "متصل";
                    dotColor = UiTheme.Success;
                    break;
                case ConnectionState.Disconnected:
                    message = "قطع ارتباط — اتصال اینترنت را بررسی کنید";
                    dotColor = UiTheme.Danger;
                    break;
                default:
                    message = "حالت آفلاین — داده‌ها روی همین کامپیوتر ذخیره می‌شود";
                    dotColor = UiTheme.Success;
                    break;
            }

            // نقطه وضعیت سمت راست
            int cy = Height / 2;
            using (var b = new SolidBrush(dotColor))
                g.FillEllipse(b, Width - 20, cy - 4, 8, 8);

            var msgRect = new Rectangle(140, 0, Width - 172, Height);
            TextRenderer.DrawText(g, message, Font, msgRect, UiTheme.TextSecondary,
                TextFormatFlags.RightToLeft | TextFormatFlags.Right
                | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix
                | TextFormatFlags.SingleLine);

            // نسخه سمت چپ
            string ver = "دیوان · نسخه " + UiTheme.FaDigits(ShortVersion()).Replace(".", "٫");
            var verRect = new Rectangle(16, 0, 220, Height);
            TextRenderer.DrawText(g, ver, Font, verRect, UiTheme.TextFaint,
                TextFormatFlags.RightToLeft | TextFormatFlags.Left
                | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix
                | TextFormatFlags.SingleLine);
        }

        private static string ShortVersion()
        {
            try
            {
                string[] parts = Application.ProductVersion.Split('.');
                if (parts.Length >= 2) return parts[0] + "." + parts[1];
                return Application.ProductVersion;
            }
            catch
            {
                return "0.1";
            }
        }
    }
}
