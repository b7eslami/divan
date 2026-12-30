using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Divan.Core;
using Divan.UI;

namespace Divan.Forms.Pages
{
    /// <summary>
    /// داشبورد — کارت‌های آماری، دکمه‌های سریع و آخرین فاکتورها (مثل هیوا)
    /// </summary>
    internal class DashboardPage : UserControl
    {
        private readonly Action<string> _navigate;

        public DashboardPage(Action<string> navigate)
        {
            _navigate = navigate;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer, true);
            BackColor = UiTheme.ContentBg;

            // ── کارت‌های آماری (۳ در هر ردیف) ──
            var stats = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 224,
                BackColor = UiTheme.ContentBg,
                RightToLeft = RightToLeft.Yes,
                ColumnCount = 3,
                RowCount = 2
            };
            stats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            stats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34f));
            stats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            stats.RowStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            stats.RowStyles.Add(new ColumnStyle(SizeType.Percent, 50f));

            string today = UiTheme.FaDigits(PersianDate.Today());
            AddCard(stats, 0, 0, "فروش امروز", "۰ ریال", today, IconKind.SalesInvoice, UiTheme.Accent, UiTheme.AccentLight);
            AddCard(stats, 1, 0, "خرید امروز", "۰ ریال", today, IconKind.PurchaseInvoice, UiTheme.Warning, UiTheme.WarningBg);
            AddCard(stats, 2, 0, "فاکتورهای امروز", "۰ فاکتور", today, IconKind.Document, UiTheme.TextSecondary, UiTheme.NeutralBg);
            AddCard(stats, 0, 1, "مانده صندوق", "۰ ریال", today, IconKind.Cashbox, UiTheme.Teal, UiTheme.TealBg);
            AddCard(stats, 1, 1, "طلب از مشتریان", "۰ ریال", today, IconKind.Customers, UiTheme.Success, UiTheme.SuccessBg);
            AddCard(stats, 2, 1, "بدهی به تأمین‌کنندگان", "۰ ریال", today, IconKind.Wallet, UiTheme.Danger, UiTheme.DangerBg);

            // ── دکمه‌های سریع ──
            var actions = new Panel
            {
                Dock = DockStyle.Top,
                Height = 52,
                BackColor = UiTheme.ContentBg
            };
            var bSales = new FlatButton("فاکتور فروش جدید", true);
            bSales.Click += delegate { _navigate("sales"); };
            var bPurchase = new FlatButton("فاکتور خرید جدید", false);
            bPurchase.Click += delegate { _navigate("purchase"); };
            var bCustomer = new FlatButton("مشتری جدید", false);
            bCustomer.Click += delegate { _navigate("customers"); };
            var buttons = new List<FlatButton> { bSales, bPurchase, bCustomer };
            actions.Controls.Add(bSales);
            actions.Controls.Add(bPurchase);
            actions.Controls.Add(bCustomer);
            actions.Layout += delegate(object sender, LayoutEventArgs e)
            {
                int right = actions.ClientSize.Width;
                foreach (FlatButton btn in buttons)
                {
                    btn.Location = new Point(right - btn.Width, (actions.Height - btn.Height) / 2);
                    right -= btn.Width + 10;
                }
            };

            // ── کارت آخرین فاکتورها ──
            var card = new CardPanel { Dock = DockStyle.Fill };
            var title = new Label
            {
                Dock = DockStyle.Top,
                Height = 36,
                Text = "آخرین فاکتورها",
                Font = UiTheme.Get(10.5f, true),
                ForeColor = UiTheme.TextPrimary,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleRight,
                RightToLeft = RightToLeft.Yes
            };
            var empty = new EmptyState
            {
                Dock = DockStyle.Fill,
                Icon = IconKind.Document,
                Title = "هنوز فاکتوری ثبت نشده است",
                Hint = "از دکمه‌های بالا یا منوی کناری می‌توانید نخستین فاکتور خود را ثبت کنید"
            };
            card.Controls.Add(empty);
            card.Controls.Add(title);

            Controls.Add(card);      // Fill — اول اضافه می‌شود
            Controls.Add(actions);   // Top
            Controls.Add(stats);     // Top
        }

        private static void AddCard(TableLayoutPanel t, int col, int row,
            string caption, string value, string sub,
            IconKind icon, Color iconColor, Color iconBg)
        {
            var c = new StatCard(caption, value, sub, icon, iconColor, iconBg)
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(4, 4, 4, 10)
            };
            t.Controls.Add(c, col, row);
        }
    }
}
