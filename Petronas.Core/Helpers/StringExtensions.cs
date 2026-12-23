using Petronas.Core.Common;
using RazorEngine;
using RazorEngine.Templating;
using System;
using System.Linq;

namespace Petronas.Core.Helpers
{
    public static class StringExtensions
    {
        /// <summary>
        ///     Get root URL of client app
        /// </summary>
        /// <returns></returns>
        public static string GetRootURL()
        {
            // TODO : Get from appsetting
            return CommonHelper.GetAppSetting("ClientURL");
        }

        public static string GetStringBodyFromTemplete(string bodyTemplate, dynamic model, string cacheName = null)
        {
            var result = Engine.Razor.RunCompile(bodyTemplate, cacheName, null, (object)model);
            return result;
        }

        public static void RazorCompileTemplete(string templeteBody, string templeteName)
        {
            Engine.Razor.Compile(templeteBody, templeteName);
        }

        public static string RazorRunCompileText(string body, string templateName, object model)
        {
            var result = Engine.Razor.RunCompile(body, templateName, null, model);

            return result;
        }

        public static string ToDateString(this DateTime? dateTime)
        {
            return dateTime.HasValue ? dateTime.Value.ToDateString() : null;
        }

        public static string ToDateString(this DateTime dateTime)
        {
            return dateTime.ToString(Constant.DateFormatDdMmmYyyy);
        }

        public static string ToShortDateString(this DateTime? dateTime)
        {
            return dateTime.HasValue ? dateTime.Value.ToShortDateString() : null;
        }

        public static int[] ReadSla(this string str)
        {
            return str.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray();
        }

        /// <summary>
        ///     Convert any object to a string and remove any new lines characters
        /// </summary>
        /// <param name="o"></param>
        /// <returns></returns>
        public static string ForceToString(this object o)
        {
            if (o == null) return string.Empty;

            var s = o.ToString().SplitAndTrim(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            return string.Join(" ", s).Trim();
        }

        /// <summary>
        ///     Force the string representation of an object to its 32-bit signed integer equivalent. If the object is null or
        ///     empty string, returns 0.
        /// </summary>
        /// <param name="o">A string containing a number to convert. </param>
        /// <returns>A 32-bit signed integer equivalent to the number contained in <paramref name="o" />.</returns>
        /// <exception cref="T:System.ArgumentNullException">
        ///     <paramref name="o" /> is null.
        /// </exception>
        /// <exception cref="T:System.FormatException">
        ///     <paramref name="o" /> is not in the correct format.
        /// </exception>
        /// <exception cref="T:System.OverflowException">
        ///     <paramref name="o" /> represents a number less than <see cref="F:System.Int32.MinValue" /> or greater than
        ///     <see cref="F:System.Int32.MaxValue" />.
        /// </exception>
        public static int ForceToInt(this object o)
        {
            var s = o.ForceToString();

            return s == string.Empty ? default(int) : int.Parse(s);
        }

        public static string[] SplitAndTrim(this string text, char[] separators, StringSplitOptions options)
        {
            if (string.IsNullOrWhiteSpace(text)) return new string[0];

            return text.Split(separators, options).Select(t => t.Trim()).ToArray();
        }
    }
}