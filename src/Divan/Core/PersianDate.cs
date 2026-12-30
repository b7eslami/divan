using System;
using System.Globalization;

namespace Divan.Core
{
    /// <summary>
    /// ابزار کار با تاریخ شمسی (جلالی)
    /// </summary>
    public static class PersianDate
    {
        private static readonly PersianCalendar Calendar = new PersianCalendar();
        private static readonly CultureInfo FaCulture = new CultureInfo("fa-IR");

        // نام ماه‌های شمسی (تقویم fa-IR به‌صورت پیش‌فرض نام ماه‌های میلادی را برمی‌گرداند)
        private static readonly string[] ShamsiMonthNames =
        {
            "فروردین", "اردیبهشت", "خرداد",
            "تیر", "مرداد", "شهریور",
            "مهر", "آبان", "آذر",
            "دی", "بهمن", "اسفند"
        };

        /// <summary>
        /// تبدیل تاریخ میلادی به رشته شمسی، مثل «1405/10/09»
        /// </summary>
        public static string ToShamsi(DateTime date)
        {
            return string.Format(
                CultureInfo.InvariantCulture,
                "{0:0000}/{1:00}/{2:00}",
                Calendar.GetYear(date),
                Calendar.GetMonth(date),
                Calendar.GetDayOfMonth(date));
        }

        /// <summary>
        /// تاریخ امروز به شمسی
        /// </summary>
        public static string Today()
        {
            return ToShamsi(DateTime.Today);
        }

        /// <summary>
        /// تاریخ کامل شمسی، مثل «سه‌شنبه 9 دی 1405»
        /// </summary>
        public static string ToLongShamsi(DateTime date)
        {
            string weekday = FaCulture.DateTimeFormat.GetDayName(date.DayOfWeek);
            string monthName = ShamsiMonthNames[Calendar.GetMonth(date) - 1];

            return string.Format(
                FaCulture,
                "{0} {1} {2} {3}",
                weekday,
                Calendar.GetDayOfMonth(date),
                monthName,
                Calendar.GetYear(date));
        }
    }
}
