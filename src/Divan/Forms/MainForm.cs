using System;
using System.Windows.Forms;
using Divan.Core;

namespace Divan.Forms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // نمایش تاریخ امروز در نوار وضعیت
            lblDate.Text = PersianDate.ToLongShamsi(DateTime.Now);
        }

        private void mnuExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void mnuAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "دیوان — نرم‌افزار حسابداری\nنسخه 0.1.0\nسازگار با ویندوز 7 SP1 و جدیدتر",
                "درباره دیوان",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information,
                MessageBoxDefaultButton.Button1,
                MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
        }

        private void NotImplemented_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "این بخش هنوز پیاده‌سازی نشده است.",
                "دیوان",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information,
                MessageBoxDefaultButton.Button1,
                MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
        }
    }
}
