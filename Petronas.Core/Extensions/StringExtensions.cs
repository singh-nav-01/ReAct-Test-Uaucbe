using System;
using System.Text.RegularExpressions;
using System.Web;

namespace Petronas.Core.Extensions
{
    public static class StringExtensions
    {
        public static string ReplaceFirst(this string text, string search, string replace)
        {
            int pos = text.IndexOf(search);
            if (pos < 0)
            {
                return text;
            }
            return text.Substring(0, pos) + replace + text.Substring(pos + search.Length);
        }

        public static string ReplaceSpecialCharacters(this string text)
        {
            return Regex.Replace(text, @"[^0-9a-zA-Z]+", "_");
        }

        public static string ConvertToLocalTimeString(this DateTime dateTime, string format = "dd MMMM yyyy h:mm tt")
        {
            try
            {
                return dateTime.AddMinutes(DifMinutes()).ToString(format);
            }
            catch
            {
                return dateTime.ToString(format);
            }
        }

        public static DateTime? ConvertToLocalTime(this DateTime? dateTime)
        {
            try
            {
                if (dateTime.HasValue)
                {
                    return dateTime.Value.AddMinutes(DifMinutes());
                }

                return null;
            }
            catch
            {
                return dateTime;
            }
        }

        public static DateTime ConvertToLocalTime(this DateTime dateTime)
        {
            try
            {
                return dateTime.AddMinutes(DifMinutes());
            }
            catch
            {
                return dateTime;
            }
        }

        private static int DifMinutes()
        {
            if (HttpContext.Current.Request.Headers["UserTimeZone"] != null)
            {
                var difMinutes = Convert.ToInt32(HttpContext.Current.Request.Headers["UserTimeZone"]);
                var offset = TimeZoneInfo.Local.GetUtcOffset(DateTime.UtcNow);
                return (difMinutes + (int)offset.TotalMinutes) * -1;
            }

            return 0;
        }
    }
}
