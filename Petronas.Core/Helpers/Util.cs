using Newtonsoft.Json;
using Petronas.Core.Common;
using System;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Net.Mail;
using System.Threading.Tasks;

namespace Petronas.Core.Helpers
{
    public static class Util
    {
        private static Random random = new Random();

        public static bool IsValidEmail(string email)
        {
            try
            {
                var addr = new MailAddress(email);

                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        public static DateTime FormatDate(string date)
        {
            string strDate = string.Empty;
            DateTime recdate = new DateTime();

            try
            {
                if (!string.IsNullOrEmpty(date.Trim()))
                {
                    recdate = DateTime.ParseExact(date, Constant.DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal);
                }
            }
            catch (System.Exception ex)
            {
                throw ex;
            }
            return recdate;
        }

        public static DateTime FormatDateTime(string datetime)
        {
            string strDate = string.Empty;
            DateTime recdate = new DateTime();

            try
            {
                if (!string.IsNullOrEmpty(datetime.Trim()))
                {
                    recdate = DateTime.ParseExact(datetime, Constant.DateTimeFormat, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal);
                }
            }
            catch (System.Exception ex)
            {
                throw ex;
            }
            return recdate;
        }

        public static bool IsExcelFile(string fileName, string contentType)
        {
            const string xlsContentType = "application/vnd.ms-excel";
            const string xlsxContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            if (fileName.EndsWith("xls", StringComparison.OrdinalIgnoreCase) && contentType == xlsContentType)
            {
                return true;
            }

            if (fileName.EndsWith("xlsx", StringComparison.OrdinalIgnoreCase) && contentType == xlsxContentType)
            {
                return true;
            }

            return false;
        }

        public static string RandomColor()
        {
            return string.Format("#{0:X6}", random.Next(0x1000000));
        }

        public static async Task<T> Deserialize<T>(Stream streamData) where T : class
        {
            using (var reader = new StreamReader(streamData))
            {
                using (var jsonReader = new JsonTextReader(reader))
                {
                    var data = new JsonSerializer().Deserialize<T>(jsonReader);
                    return data;
                }
            }
        }
    }
}