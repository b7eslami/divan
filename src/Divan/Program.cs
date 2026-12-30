using System;
using System.Globalization;
using System.Windows.Forms;

namespace Divan
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            // تنظیم فرهنگ فارسی و تقویم شمسی برای کل برنامه
            CultureInfo persianCulture = new CultureInfo("fa-IR");
            persianCulture.DateTimeFormat.Calendar = new PersianCalendar();

            Application.CurrentCulture = persianCulture;
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Forms.MainForm());
        }
    }
}
