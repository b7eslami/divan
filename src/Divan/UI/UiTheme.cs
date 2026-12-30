using System;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Divan.UI
{
    /// <summary>
    /// پالت رنگ، فونت و ابزارهای مشترک رابط کاربری دیوان
    /// </summary>
    internal static class UiTheme
    {
        // ── رنگ اصلی برند ──
        public static readonly Color Accent = FromHex("#EF394E");
        public static readonly Color AccentDark = FromHex("#D22237");
        public static readonly Color AccentLight = FromHex("#FDEBEE");

        // ── سایدبار ──
        public static readonly Color SidebarBg = FromHex("#262D3D");
        public static readonly Color SidebarHover = FromHex("#2A3142");
        public static readonly Color SidebarActive = FromHex("#3A2029");
        public static readonly Color SidebarText = FromHex("#AEB3C0");
        public static readonly Color SidebarTextDim = FromHex("#8B93A7");
        public static readonly Color SidebarBorder = FromHex("#181C26");

        // ── پس‌زمینه و کارت‌ها ──
        public static readonly Color ContentBg = FromHex("#F4F5F9");
        public static readonly Color CardBg = FromHex("#FCFCFE");
        public static readonly Color CardBorder = FromHex("#E9EBF1");
        public static readonly Color NeutralBg = FromHex("#F2F3F8");

        // ── متن ──
        public static readonly Color TextPrimary = FromHex("#252933");
        public static readonly Color TextSecondary = FromHex("#8A90A0");
        public static readonly Color TextFaint = FromHex("#AEB3C0");

        // ── رنگ‌های وضعیت ──
        public static readonly Color Success = FromHex("#16A34A");
        public static readonly Color SuccessBg = FromHex("#E6F6EC");
        public static readonly Color Warning = FromHex("#D97706");
        public static readonly Color WarningBg = FromHex("#FDF2E2");
        public static readonly Color Danger = FromHex("#DC2626");
        public static readonly Color DangerBg = FromHex("#FDECEC");
        public static readonly Color Teal = FromHex("#0F766E");
        public static readonly Color TealBg = FromHex("#D9F2EE");

        // ── فونت ──
        private static readonly PrivateFontCollection _pfc = new PrivateFontCollection();
        private static FontFamily _vazirRegular;
        private static FontFamily _vazirBold;
        private static bool _fontsLoaded;

        /// <summary>
        /// فونت رابط کاربری — اگر Vazirmatn-Regular.ttf یا Vazirmatn-Bold.ttf
        /// کنار فایل اجرایی باشد از وزیرمتن استفاده می‌شود، وگرنه Tahoma.
        /// </summary>
        public static Font Get(float size, bool bold = false)
        {
            EnsureFonts();
            try
            {
                if (bold)
                {
                    if (_vazirBold != null) return new Font(_vazirBold, size, FontStyle.Regular);
                    if (_vazirRegular != null) return new Font(_vazirRegular, size, FontStyle.Bold);
                }
                else if (_vazirRegular != null)
                {
                    return new Font(_vazirRegular, size, FontStyle.Regular);
                }
            }
            catch
            {
                // در صورت خطا به Tahoma برمی‌گردیم
            }
            return new Font("Tahoma", size, bold ? FontStyle.Bold : FontStyle.Regular);
        }

        private static void EnsureFonts()
        {
            if (_fontsLoaded) return;
            _fontsLoaded = true;
            try
            {
                string dir = Application.StartupPath;
                TryAddFont(Path.Combine(dir, "Vazirmatn-Regular.ttf"));
                TryAddFont(Path.Combine(dir, "Vazirmatn-Bold.ttf"));
                foreach (FontFamily family in _pfc.Families)
                {
                    string name = family.Name.ToUpperInvariant();
                    if (name.Contains("BOLD")) _vazirBold = family;
                    else if (_vazirRegular == null) _vazirRegular = family;
                }
            }
            catch
            {
                // بدون فونت وزیرمتن، Tahoma استفاده می‌شود
            }
        }

        private static void TryAddFont(string file)
        {
            try
            {
                if (File.Exists(file)) _pfc.AddFontFile(file);
            }
            catch
            {
                // فونت خراب نادیده گرفته می‌شود
            }
        }

        /// <summary>مسیر مستطیل با گوشه‌های گرد</summary>
        public static GraphicsPath RoundedPath(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            if (radius < 1)
            {
                path.AddRectangle(rect);
                return path;
            }
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        /// <summary>تبدیل ارقام لاتین به ارقام فارسی</summary>
        public static string FaDigits(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            var sb = new StringBuilder(text.Length);
            foreach (char ch in text)
            {
                if (ch >= '0' && ch <= '9') sb.Append((char)('۰' + (ch - '0')));
                else sb.Append(ch);
            }
            return sb.ToString();
        }

        private static Color FromHex(string hex)
        {
            return ColorTranslator.FromHtml(hex);
        }
    }
}
