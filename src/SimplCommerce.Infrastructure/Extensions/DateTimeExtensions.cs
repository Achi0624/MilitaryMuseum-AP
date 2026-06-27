using System;

namespace SimplCommerce.Infrastructure.Extensions
{
    public static class DateTimeExtensions
    {
        /// <summary>
        /// 呈現結果格式為 yyyy-MM-dd HH:mm:ss.fff
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public static string ToDateTimeFormat(this DateTime dateTime)
        {
            var dateTimeFormat = dateTime.ToString("yyyy-MM-dd HH:mm:ss.fff");

            return dateTimeFormat;
        }
    }
}
