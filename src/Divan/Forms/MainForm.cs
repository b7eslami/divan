using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Divan.Core;
using Divan.UI;

namespace Divan.Forms
{
    /// <summary>
    /// پنجره اصلی دیوان — پوسته برنامه:
    /// منوی کناری سمت راست + هدر + محتوا + نوار وضعیت
    /// </summary>
    public class MainForm : Form
    {
        private readonly Panel _sidebar = new Panel();
        private readonly Panel _header = new Panel();
        private readonly Panel _content = new Panel();
        private readonly StatusBar _statusBar = new StatusBar();

        private readonly Label _headerTitle = new Label();
        private readonly Label _headerSub = new Label();
        private readonly Label _headerDate = new Label();
        private readonly Label _brandName = new Label();
        private readonly Label _brandSub = new Label();

        private readonly Dictionary<string, NavButton> _navButtons =
            new Dictionary<string, NavButton>();

        private NavButton _btnExit;
        private Font _logoFont;
        private int _nextY;
        private Control _currentPage;
        private string _currentKey;

        public MainForm()
        {
            Text = "دیوان — نرم‌افزار حسابداری";
            Font = UiTheme.Get(9f);
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1200, 720);
            MinimumSize = new Size(1100, 700);
            RightToLeft = RightToLeft.Yes;
            // RightToLeftLayout عمداً خاموش است — چیدمان راست‌به‌چپ به‌صورت دستی و دقیق انجام می‌شود
            BackColor = UiTheme.ContentBg;

            _logoFont = UiTheme.Get(14f, true);

            BuildSidebar();
            BuildHeader();
            _content.Dock = DockStyle.Fill;
            _content.BackColor = UiTheme.ContentBg;
            _content.Padding = new Padding(20, 16, 20, 12);

            Controls.Add(_content);     // Fill — اول اضافه می‌شود
            Controls.Add(_header);      // Top
            Controls.Add(_statusBar);   // Bottom
            Controls.Add(_sidebar);     // Right — آخر؛ تمام ارتفاع را می‌گیرد

            Navigate("dashboard");
        }

        // ──────────────────────────── منوی کناری ────────────────────────────

        private void BuildSidebar()
        {
            _sidebar.Dock = DockStyle.Right;
            _sidebar.Width = 230;
            _sidebar.BackColor = UiTheme.SidebarBg;
            _sidebar.Paint += SidebarPaint;

            _brandName.Text = "دیوان";
            _brandName.Font = UiTheme.Get(13f, true);
            _brandName.ForeColor = Color.White;
            _brandName.BackColor = Color.Transparent;
            _brandName.AutoSize = false;
            _brandName.Size = new Size(82, 24);
            _brandName.Location = new Point(88, 20);
            _brandName.TextAlign = ContentAlignment.MiddleRight;
            _brandName.RightToLeft = RightToLeft.Yes;

            _brandSub.Text = "نرم‌افزار حسابداری";
            _brandSub.Font = UiTheme.Get(8f);
            _brandSub.ForeColor = UiTheme.SidebarTextDim;
            _brandSub.BackColor = Color.Transparent;
            _brandSub.AutoSize = false;
            _brandSub.Size = new Size(110, 16);
            _brandSub.Location = new Point(60, 44);
            _brandSub.TextAlign = ContentAlignment.MiddleRight;
            _brandSub.RightToLeft = RightToLeft.Yes;

            _sidebar.Controls.Add(_brandName);
            _sidebar.Controls.Add(_brandSub);

            _nextY = 84;

            AddGroup("اصلی");
            AddNav("dashboard", "داشبورد", IconKind.Dashboard);
            AddNav("sales", "فاکتور فروش", IconKind.SalesInvoice);
            AddNav("purchase", "فاکتور خرید", IconKind.PurchaseInvoice);

            AddGroup("دفاتر و حساب‌ها");
            AddNav("ledgers", "دفاتر", IconKind.Ledger);
            AddNav("customers", "مشتریان", IconKind.Customers);
            AddNav("cashbox", "صندوق و بانک", IconKind.Cashbox);

            AddGroup("کالا و گزارش‌ها");
            AddNav("inventory", "انبار و کالا", IconKind.Inventory);
            AddNav("categories", "دسته‌بندی‌ها", IconKind.Categories);
            AddNav("reports", "گزارش‌های مالی", IconKind.Reports);
            AddNav("backup", "پشتیبان‌گیری", IconKind.Backup);

            AddGroup("سیستم");
            AddNav("settings", "تنظیمات", IconKind.Settings);
            AddNav("help", "راهنما", IconKind.Help);

            // دکمه خروج — پایین منو
            _btnExit = new NavButton("خروج از برنامه", IconKind.Power)
            {
                Danger = true,
                Size = new Size(214, 32),
                Location = new Point(8, 200)
            };
            _btnExit.Click += delegate { ExitProgram(); };
            _sidebar.Controls.Add(_btnExit);
            _sidebar.Layout += delegate(object sender, LayoutEventArgs e)
            {
                _btnExit.Location = new Point(8, _sidebar.Height - 44);
            };
        }

        private void SidebarPaint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // جداکننده لبه چپ سایدبار
            using (var pen = new Pen(UiTheme.SidebarBorder))
            {
                g.DrawLine(pen, 0, 0, 0, _sidebar.Height);
                // خط زیر برند
                g.DrawLine(pen, 16, 68, _sidebar.Width - 16, 68);
            }

            // نشان برند — مربع قرمز با حرف «د»
            var logo = new Rectangle(_sidebar.Width - 52, 18, 36, 36);
            using (var path = UiTheme.RoundedPath(logo, 9))
            using (var b = new SolidBrush(UiTheme.Accent))
                g.FillPath(b, path);
            TextRenderer.DrawText(g, "د", _logoFont, logo, Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
        }

        private void AddGroup(string title)
        {
            var lbl = new Label
            {
                Text = title,
                AutoSize = false,
                Size = new Size(198, 20),
                Location = new Point(16, _nextY),
                TextAlign = ContentAlignment.MiddleRight,
                RightToLeft = RightToLeft.Yes,
                Font = UiTheme.Get(8f, true),
                ForeColor = UiTheme.SidebarTextDim,
                BackColor = Color.Transparent
            };
            _sidebar.Controls.Add(lbl);
            _nextY += 26;
        }

        private void AddNav(string key, string text, IconKind icon)
        {
            var btn = new NavButton(text, icon)
            {
                Location = new Point(8, _nextY),
                Size = new Size(214, 32)
            };
            btn.Click += delegate { Navigate(key); };
            _sidebar.Controls.Add(btn);
            _navButtons[key] = btn;
            _nextY += 34;
        }

        private void ExitProgram()
        {
            DialogResult result = MessageBox.Show(this,
                "از دیوان خارج می‌شوید؟",
                "خروج از دیوان",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button1,
                MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
            if (result == DialogResult.Yes) Close();
        }

        // ──────────────────────────── هدر ────────────────────────────

        private void BuildHeader()
        {
            _header.Dock = DockStyle.Top;
            _header.Height = 66;
            _header.BackColor = UiTheme.CardBg;
            _header.Paint += delegate(object sender, PaintEventArgs e)
            {
                using (var pen = new Pen(UiTheme.CardBorder))
                    e.Graphics.DrawLine(pen, 0, _header.Height - 1, _header.Width - 1, _header.Height - 1);
            };

            _headerTitle.AutoSize = false;
            _headerTitle.Size = new Size(420, 26);
            _headerTitle.Font = UiTheme.Get(13f, true);
            _headerTitle.ForeColor = UiTheme.TextPrimary;
            _headerTitle.BackColor = Color.Transparent;
            _headerTitle.TextAlign = ContentAlignment.MiddleRight;
            _headerTitle.RightToLeft = RightToLeft.Yes;

            _headerSub.AutoSize = false;
            _headerSub.Size = new Size(420, 20);
            _headerSub.Font = UiTheme.Get(8.25f);
            _headerSub.ForeColor = UiTheme.TextSecondary;
            _headerSub.BackColor = Color.Transparent;
            _headerSub.TextAlign = ContentAlignment.MiddleRight;
            _headerSub.RightToLeft = RightToLeft.Yes;

            _headerDate.AutoSize = false;
            _headerDate.Size = new Size(240, 24);
            _headerDate.Font = UiTheme.Get(8.5f);
            _headerDate.ForeColor = UiTheme.TextSecondary;
            _headerDate.BackColor = Color.Transparent;
            _headerDate.TextAlign = ContentAlignment.MiddleLeft;
            _headerDate.RightToLeft = RightToLeft.Yes;
            _headerDate.Text = UiTheme.FaDigits(PersianDate.ToLongShamsi(DateTime.Now));

            _header.Controls.Add(_headerTitle);
            _header.Controls.Add(_headerSub);
            _header.Controls.Add(_headerDate);

            _header.Layout += delegate(object sender, LayoutEventArgs e)
            {
                _headerTitle.Location = new Point(_header.Width - 24 - 420, 12);
                _headerSub.Location = new Point(_header.Width - 24 - 420, 38);
                _headerDate.Location = new Point(24, 21);
            };
        }

        // ──────────────────────────── ناوبری ────────────────────────────

        private void Navigate(string key)
        {
            if (_currentKey == key) return;

            if (_currentPage != null)
                _content.Controls.Remove(_currentPage);

            _currentKey = key;

            string title, sub;
            IconKind icon;
            GetPageInfo(key, out title, out sub, out icon);

            Control page;
            if (key == "dashboard")
                page = new DashboardPage(Navigate);
            else
                page = new PlaceholderPage(title, sub, icon);

            page.Dock = DockStyle.Fill;
            _content.Controls.Add(page);
            _currentPage = page;

            _headerTitle.Text = title;
            _headerSub.Text = sub;

            foreach (KeyValuePair<string, NavButton> kv in _navButtons)
                kv.Value.SetActive(kv.Key == key);
        }

        private static void GetPageInfo(string key, out string title, out string sub, out IconKind icon)
        {
            switch (key)
            {
                case "sales":
                    title = "فاکتور فروش";
                    sub = "صدور و مدیریت فاکتورهای فروش";
                    icon = IconKind.SalesInvoice;
                    return;
                case "purchase":
                    title = "فاکتور خرید";
                    sub = "ثبت و مدیریت فاکتورهای خرید";
                    icon = IconKind.PurchaseInvoice;
                    return;
                case "ledgers":
                    title = "دفاتر حسابداری";
                    sub = "دفتر کل، روزنامه و دفاتر معین";
                    icon = IconKind.Ledger;
                    return;
                case "customers":
                    title = "مشتریان و تأمین‌کنندگان";
                    sub = "مدیریت حساب‌های دریافتنی و پرداختنی";
                    icon = IconKind.Customers;
                    return;
                case "cashbox":
                    title = "صندوق و بانک";
                    sub = "گردش نقدی و حساب‌های بانکی";
                    icon = IconKind.Cashbox;
                    return;
                case "inventory":
                    title = "انبار و کالا";
                    sub = "مدیریت کالاها و موجودی انبار";
                    icon = IconKind.Inventory;
                    return;
                case "categories":
                    title = "دسته‌بندی کالاها";
                    sub = "ساختار دسته‌بندی کالاها";
                    icon = IconKind.Categories;
                    return;
                case "reports":
                    title = "گزارش‌های مالی";
                    sub = "ترازنامه، سود و زیان و گزارش‌های تفصیلی";
                    icon = IconKind.Reports;
                    return;
                case "backup":
                    title = "پشتیبان‌گیری و بازیابی";
                    sub = "حفاظت از داده‌های شما";
                    icon = IconKind.Backup;
                    return;
                case "settings":
                    title = "تنظیمات";
                    sub = "پیکربندی برنامه";
                    icon = IconKind.Settings;
                    return;
                case "help":
                    title = "راهنما";
                    sub = "استفاده از دیوان و پرسش‌های رایج";
                    icon = IconKind.Help;
                    return;
                default:
                    title = "داشبورد";
                    sub = "نمای کلی کسب‌وکار شما در یک نگاه";
                    icon = IconKind.Dashboard;
                    return;
            }
        }
    }
}
