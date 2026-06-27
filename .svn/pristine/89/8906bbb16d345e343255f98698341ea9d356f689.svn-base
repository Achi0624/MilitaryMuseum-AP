using System;
using System.Globalization;

namespace SimplCommerce.Module.Core.Services.Util
{
    public static class DateTimeUtil
    {
        /// <summary>
        /// 民國字串轉DateTime
        /// </summary>
        /// <param name="str">字串</param>
        /// <param name="format">日期格式</param>
        public static DateTime? ParseTwDateTime(this string str, string format)
        {
            if (string.IsNullOrWhiteSpace(str))
            {
                return default;
            }

            try
            {
                CultureInfo culture = new CultureInfo("zh-TW", true);
                culture.DateTimeFormat.Calendar = new TaiwanCalendar();
                // yyyy-MM-dd = y-MM-dd
                // yyyyMMdd = yMMdd
                if (string.Equals("yMMdd", format) && str.Length != 8)
                {
                    str = str.PadLeft(8, '0');
                }
                return DateTime.ParseExact(str, format, culture);
            }
            catch (Exception)
            {
                return default;
            }
        }

        /// <summary>
        /// 西元字串轉DateTime
        /// </summary>
        /// <param name="str">字串</param>
        /// <param name="format">日期格式</param>
        public static DateTime? ParseDateTime(this string str, string format)
        {
            if (DateTime.TryParseExact(str, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt))
            {
                return dt;
            }
            return null;
        }

        /// <summary>
        /// 轉民國日期
        /// </summary>
        /// <param name="dateTime">日期</param>
        /// <param name="separator">分隔符號</param>
        /// <param name="zeroPadding">是否補零</param>
        /// <returns></returns>
        public static string FormatTwDate(this DateTime? dateTime, string separator = null, bool zeroPadding = false)
        {
            if (!dateTime.HasValue)
            {
                return string.Empty;
            }

            DateTime dt = dateTime.Value;
            string format;
            if (separator == null)
            {
                format = "{0}年{1}月{2}日";
                if (zeroPadding)
                {
                    format = "{0}年{1:00}月{2:00}日";
                }
            }
            else
            {
                format = "{0}/{1}/{2}";
                if (zeroPadding)
                {
                    format = "{0}/{1:00}/{2:00}";
                }
                if (!string.Equals("/", separator))
                {
                    format = format.Replace("/", separator);
                }
            }
            return string.Format(format, new TaiwanCalendar().GetYear(dt), dt.Month, dt.Day);
        }
    }
}
