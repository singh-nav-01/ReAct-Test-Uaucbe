using System;
using System.Collections.Generic;
using System.Globalization;

namespace Petronas.Core.Helpers
{
    public static class DateTimeHelper
    {
        public static string GetMonthName(int month)
        {
            if (month < 1 || month > 12) return null;

            return CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(month);
        }

        public static List<int> GetListMonthOfQuarterByMonth(int month)
        {
            switch (month)
            {
                case 1:
                case 2:
                case 3:
                    return new List<int> { 1, 2, 3 };
                case 4:
                case 5:
                case 6:
                    return new List<int> { 4, 5, 6 };
                case 7:
                case 8:
                case 9:
                    return new List<int> { 7, 8, 9 };
                case 10:
                case 11:
                case 12:
                    return new List<int> { 10, 11, 12 };
            }

            return new List<int>();
        }

        public static string DateFormat
        {
            get { return "dd/MM/yyyy"; }
        }

        public static string ConvertToString(this DateTime date)
        {
            return date.ConvertToString(DateFormat);
        }

        public static string ConvertToString(this DateTime date, string format)
        {
            return date.ToString(format);
        }

        public static IEnumerable<DateTime> EachDay(DateTime from, DateTime to, int numberDay = 1)
        {
            var toDate = to.Date;
            if (numberDay > 1) toDate = toDate.AddDays(1 * numberDay - numberDay / 2);
            for (var day = from.Date; day.Date <= toDate; day = day.AddDays(1 * numberDay))
                yield return day;
        }

        public static IEnumerable<DateTime> EachWeek(DateTime from, DateTime to, int numberWeek = 1)
        {
            var toDate = to.Date;
            if (numberWeek > 1) toDate = toDate.AddDays(7 * numberWeek - (7 * numberWeek) / 2);
            for (var day = from.Date; day.Date <= toDate; day = day.AddDays(7 * numberWeek))
                yield return day;
        }

        public static IEnumerable<DateTime> EachMonth(DateTime from, DateTime to, int numberMonth = 1)
        {
            var toDate = to.Date;
            if (numberMonth > 1) toDate = toDate.AddMonths(1 * numberMonth).AddDays(30 * numberMonth / 2);
            for (var day = from.Date; day.Date <= toDate; day = day.AddMonths(1 * numberMonth))
                yield return day;
        }

        public static List<KeyValuePair<DateTime, DateTime>> SplitDateRange(DateTime start, DateTime end, int dayChunkSize = 1)
        {
            var listDateRange = new List<KeyValuePair<DateTime, DateTime>>();

            DateTime chunkEnd;
            while ((chunkEnd = start.AddDays(dayChunkSize)) < end)
            {
                listDateRange.Add(new KeyValuePair<DateTime, DateTime>(start, chunkEnd));
                start = chunkEnd;
            }
            listDateRange.Add(new KeyValuePair<DateTime, DateTime>(start, end));

            return listDateRange;
        }

        public static List<KeyValuePair<DateTime, DateTime>> SplitMonthRange(DateTime start, DateTime end, int monthChunkSize = 1)
        {
            var listDateRange = new List<KeyValuePair<DateTime, DateTime>>();

            DateTime chunkEnd;
            while ((chunkEnd = start.AddMonths(monthChunkSize)) < end)
            {
                listDateRange.Add(new KeyValuePair<DateTime, DateTime>(start, chunkEnd));
                start = chunkEnd;
            }
            listDateRange.Add(new KeyValuePair<DateTime, DateTime>(start, end));

            return listDateRange;
        }

        public static List<KeyValuePair<DateTime, DateTime>> SplitYearRange(DateTime start, DateTime end, int yearChunkSize = 1)
        {
            var listDateRange = new List<KeyValuePair<DateTime, DateTime>>();

            DateTime chunkEnd;
            while ((chunkEnd = start.AddYears(yearChunkSize)) < end)
            {
                listDateRange.Add(new KeyValuePair<DateTime, DateTime>(start, chunkEnd));
                start = chunkEnd;
            }
            listDateRange.Add(new KeyValuePair<DateTime, DateTime>(start, end));

            return listDateRange;
        }

        public static DateTime CombineDateAndTimeToDateTime(string date, string time)
        {
            try
            {
                return DateTime.ParseExact(date + " " + time, "MM/dd/yyyy hh:mm:ss tt", System.Globalization.CultureInfo.InvariantCulture);
            }
            catch
            {
                return DateTime.ParseExact(date + " " + time, "dd/MM/yyyy hh:mm:ss tt", System.Globalization.CultureInfo.InvariantCulture);
            }
        }

        public static DateTime GetFirstDayOfPreviousQuarter(DateTime date)
        {
            int quarterNumber = (date.Month - 1) / 3 + 1;
            int yearNumber = date.Year;
            if (quarterNumber == 1)
            {
                yearNumber = yearNumber - 1;
                quarterNumber = quarterNumber + 4;
            }

            return new DateTime(yearNumber, (quarterNumber - 2) * 3 + 1, 1);
        }
    }
}