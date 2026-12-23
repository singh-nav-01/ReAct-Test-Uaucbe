using System.ComponentModel;

namespace Petronas.Core.Common
{
    public static class EnumCommon
    {
        public enum SortDirection
        {
            Ascending,
            Descending
        }

        public enum ApplicationTypes
        {
            JavaScript = 0,
            NativeConfidential = 1
        }

        public enum EnumTimeFormat
        {
            [Description("12-hours (e.g. 9:00pm)")]
            TwelveHours = 12,
            [Description("24-hours (e.g. 21:00)")]
            TwentyFourHours = 24
        }

        public enum EnumTimeSlotInterval
        {
            [Description("5 Minutes")]
            FiveMinutes = 5,
            [Description("10 Minutes")]
            TenMinutes = 10,
            [Description("15 Minutes")]
            FifteenMinutes = 15,
            [Description("30 Minutes")]
            ThirtyMinutes = 30
        }

        public enum EnumDefaultCalendarViewType
        {
            [Description("Day")]
            Day = 1,
            [Description("Week")]
            Week = 7
        }

        public enum EnumWeekStartDay
        {
            [Description("Sunday")]
            Sunday = 1,
            [Description("Monday")]
            Monday,
            [Description("Tuesday")]
            Tuesday,
            [Description("Wednesday")]
            Wednesday,
            [Description("Thursday")]
            Thursday,

            [Description("Friday")]
            Friday,
            [Description("Saturday")]
            Saturday
        }

        public enum EnumDiscountType
        {
            [Description("% percentage")]
            Percentage = 0,
            [Description("amount")]
            Amount = 1,
        }

        public enum EnumSendNotificationBy
        {
            [Description("Don't send notifications")]
            DontSendNotifications = 0,
            [Description("Email")]
            Email = 1,
        }

        public enum EnumGender
        {
            [Description("Male")]
            Male = 1,
            [Description("Female")]
            Female = 2,
        }

        public enum EnumMonth
        {
            [Description("Jan")]
            Jan = 1,
            [Description("Feb")]
            Feb,
            [Description("Mar")]
            Mar,
            [Description("Apr")]
            Apr,
            [Description("May")]
            May,
            [Description("Jun")]
            Jun,
            [Description("Jul")]
            Jul,
            [Description("Aug")]
            Aug,
            [Description("Sep")]
            Sep,
            [Description("Oct")]
            Oct,
            [Description("Nov")]
            Nov,
            [Description("Dec")]
            Dec,
        }
    }
}