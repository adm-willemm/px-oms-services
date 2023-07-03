namespace BuildingBlocks.Infrastructure.ExtensionsManager;

using System;
using System.Globalization;

public static class DateTimeExtensions
{
    private static readonly DateTime MinDate = new DateTime(1700, 1, 1);
    public static readonly DateTime MaxDate = new DateTime(9999, 12, 31, 23, 59, 59, 0);

    public static bool IsValid(this DateTime target)
    {
        return target.Date >= MinDate.Date && target.Date < MaxDate.Date;
    }

    public static bool IsValid(this DateTime target, DateTime time)
    {
        return target >= time && target < MaxDate;
    }

    public static bool IsWeekend(this DateTime target)
    {
        return target.DayOfWeek is DayOfWeek.Sunday or DayOfWeek.Saturday;
    }

    public static bool IsInPast(this DateTime target)
    {
        if (target.IsValid())
        {
            return DateTime.Today.Date > target.Date;
        }
        return false;
    }

    public static string ToZeroFilled(this string target)
    {
        if (string.IsNullOrEmpty(target))
        {
            return DateTime.Parse(target).ToDateFormat();
        }
        return string.Empty;
    }

    public static int ToInteger(this DateTime target)
    {
        int integer = 0;
        if (target.IsValid())
        {
            integer = int.Parse(target.ToString("hhmmss"));
        }
        return integer;
    }

    public static string ToZeroFilled(this DateTime target)
    {
        if (target.IsValid())
        {
            return target.ToDateFormat();
        }
        return string.Empty;
    }

    public static string ToHourMinTime(this DateTime target)
    {
        if (target.Hour > 0 && target.Minute > 0)
        {
            return target.ToString("H:mm");
        }
        return string.Empty;
    }

    public static string ToMySqlDate(this DateTime target)
    {
        if (target.IsValid())
        {
            return target.ToString("yyyy-MM-dd");
        }
        return string.Empty;
    }

    public static string ToDateAndTimeAt(this DateTime target)
    {
        if (target.IsValid())
        {
            return target.ToString(DateTimeFormatInfo.CurrentInfo.LongDatePattern) + " @ " + target.ToString(DateTimeFormatInfo.CurrentInfo.LongTimePattern);
        }
        return string.Empty;
    }

    public static string ToDateAndTime(this DateTime target)
    {
        if (target.IsValid())
        {
            return target.ToString(DateTimeFormatInfo.CurrentInfo.FullDateTimePattern);
        }
        return string.Empty;
    }

    public static string ToPdfDateAndTime(this DateTime target)
    {
        if (target.IsValid())
        {
            return target.ToString(DateTimeFormatInfo.CurrentInfo.FullDateTimePattern);
        }
        return string.Empty;
    }

    public static string ToExternalIntegrationDateAndTime(this DateTime target)
    {
        if (target.IsValid())
        {
            return target.ToString("yyyy-MM-dd HH:mm");
        }
        return string.Empty;
    }

    public static DateTime ToDateTimeOrMin(this string target)
    {
        DateTime result = DateTime.MinValue;
        if (!string.IsNullOrEmpty(target))
        {
            DateTime.TryParse(target, out result);
        }
        return result;
    }

    public static string ToJavascriptFormat(this DateTime dateTime)
    {
        return dateTime.ToString("MMM d, yyyy");
    }

    public static string ToJavascriptUTC(this DateTime dateTime)
    {
        var utcDateParam = dateTime.AddMonths(-1);
        return "Date.UTC(" + utcDateParam.Year + "," + utcDateParam.Month + "," + utcDateParam.Day + "," + utcDateParam.Hour + "," + utcDateParam.Minute + ")";
    }

    public static bool IsBetween(this DateTime dateTime, DateTime startDate, DateTime endDate)
    {
        if (dateTime.IsValid())
        {
            return dateTime.Ticks >= startDate.Ticks && dateTime.Ticks <= endDate.Ticks;
        }
        return false;
    }

    public static string ToHourMin(this DateTime dateTime)
    {
        if (dateTime.IsValid())
        {
            return dateTime.ToString("hh:mm tt", CultureInfo.InvariantCulture);
        }
        return string.Empty;
    }

    public static string ToDateFormat(this DateTime dateTime)
    {
        if (dateTime.IsValid())
        {
            return dateTime.ToString(DateTimeFormatInfo.CurrentInfo.ShortDatePattern);
        }
        return string.Empty;
    }

    public static string ToPdfReportDateFormat(this DateTime dateTime)
    {
        if (dateTime.IsValid())
        {
            return dateTime.ToString("MMMM dd, yyyy");
        }
        return string.Empty;
    }

    public static bool TryParseToDateTimeHour(this DateTime dateTime, string minSec, out DateTime dateTimeOut)
    {
        dateTimeOut = dateTime;
        try
        {
            dateTime = DateTime.ParseExact(dateTime.ToDateFormat() + " " + minSec, DateTimeFormatInfo.CurrentInfo + " hh:mm tt", CultureInfo.CurrentCulture);
            dateTimeOut = dateTime;
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public static DateTime ToAvailablityDate(this DateTime dateTime)
    {
        return new DateTime(1, 1, (int)dateTime.DayOfWeek + 1, dateTime.Hour, dateTime.Minute, 0);
    }

    public static string ToTinyTimeFormat(this DateTime time)
    {
        return time.ToString(time.Minute > 0 ? "h:mm tt" : "h tt");
    }

    public static DateTime RoundToNearest(this DateTime dt, TimeSpan d)
    {
        return new DateTime((dt.Ticks + d.Ticks / 2) / d.Ticks * d.Ticks, dt.Kind);
    }

    public static string ToISO(this DateTime dateTime)
    {
        if (dateTime.IsValid())
        {
            return dateTime.Kind == DateTimeKind.Utc
                ? dateTime.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture)
                : dateTime.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
        }
        return string.Empty;
    }

    public static DateTime SetToIsoAndChangeToLocal(this DateTime? datetime)
    {
        return datetime != null && datetime.Value != DateTime.MinValue ? DateTime.Parse(datetime.Value.ToISO()) : DateTime.MinValue;
    }

    public static string ToISONumbers(this DateTime dateTime)
    {
        if (dateTime.IsValid())
        {
            return dateTime.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);
        }
        return string.Empty;
    }

    public static string ToAccountingReportFormat(this DateTime dateTime)
    {
        if (dateTime.IsValid())
        {
            return dateTime.ToString("MM.dd.yy", CultureInfo.InvariantCulture);
        }
        return string.Empty;
    }

    public static string ToDateAndFullTime(this DateTime target)
    {
        if (target.IsValid())
        {
            return target.ToString(DateTimeFormatInfo.CurrentInfo.LongDatePattern) + " " + target.ToString(DateTimeFormatInfo.CurrentInfo.LongTimePattern);
        }
        return string.Empty;
    }

    public static string ToHourMinute(this DateTime target)
    {
        if (target.IsValid())
        {
            return target.ToString("HH:mm");
        }

        return string.Empty;
    }

    public static string ToHourMinuteWithAMPM(this DateTime target)
    {
        if (target.IsValid())
        {
            return target.ToString("hh:mm tt").ToUpper();
        }

        return string.Empty;
    }

    public static string ToANSIDate(this DateTime target)
    {
        if (target.IsValid())
        {
            return target.ToString("MMddyyyy");
        }

        return string.Empty;
    }

    public static DateTime ToEndOfDay(this DateTime target)
    {
        return target.Date.AddHours(23).AddMinutes(59).AddSeconds(59).AddMilliseconds(999);
    }

    public static DateTime ToDateAndTimeWithNoSeconds(this DateTime target)
    {
        return target.Date + new TimeSpan(target.TimeOfDay.Hours, target.TimeOfDay.Minutes, 0);
    }

    public static string ToFileNameString(this DateTime target, int minutes)
    {
        return target.AddMinutes(minutes).ToString("yyyyMMddHHmmss");
    }

    public static bool IsAtMidnight(this DateTime target)
    {
        return target.Hour == 0 && target.Minute == 0 && target.Second == 0 && target.Millisecond == 0;
    }

    /// <summary>
    /// Convert the datetime into date in the format "MM/dd/yyyy"
    /// Input : 14-06-2020 08:03:00 => Output : 06/14/2020
    /// </summary>
    public static string ToMMddyyyy(this DateTime target)
    {
        if (target.IsValid())
        {
            return target.ToString("MM/dd/yyyy", CultureInfo.InvariantCulture);
        }

        return string.Empty;
    }
    /// <summary>
    /// Convert the datetime into date in the format "MM/dd/yy"
    /// Input : 14-06-2022 08:03:00 => Output : 06/14/22
    /// </summary>
    public static string ToMMddyy(this DateTime target)
    {
        if (target.IsValid())
        {
            return target.ToString("MM/dd/yy", CultureInfo.InvariantCulture);
        }

        return string.Empty;
    }
}

