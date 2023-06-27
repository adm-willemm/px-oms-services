
namespace BuildingBlocks.Infrastructure.ExtensionsManager
{
    using System;


    public static class TimeSpanExtensions
    {
        public static string ToTimeString(this TimeSpan ts)
        {
            return ts.ToDateTime().ToString("h:mm tt");
        }

        public static DateTime ToDateTime(this TimeSpan ts)
        {
            return DateTime.Today.Add(ts);
        }

        public static DateTime ToDateTime(this TimeSpan ts, DateTime dateToUse)
        {
            return dateToUse.Add(ts);
        }

        /// <summary>
        /// Checks if a <see cref="TimeSpan"/> is between two <see cref="TimeSpan"/>s
        /// </summary>
        /// <param name="timeSpan">The <see cref="TimeSpan"/> to check</param>
        /// <param name="start">The starting <see cref="TimeSpan"/></param>
        /// <param name="end">The ending <see cref="TimeSpan"/></param>
        /// <param name="isInclusive">Whether or not to include boundry times as being between/equivalent</param>
        /// <returns></returns>
        public static bool IsBetween(this TimeSpan timeSpan, TimeSpan start, TimeSpan end, bool isInclusive = true)
        {
            if (start.Hours < end.Hours)
            {
                return isInclusive
                    ? timeSpan >= start && timeSpan <= end
                    : timeSpan > start && timeSpan < end;
            }
            else if (start.Hours > end.Hours) //overnight span, such as 17:00 - 02:00
            {
                return isInclusive
                    ? timeSpan >= start || timeSpan <= end.Add(new TimeSpan(-24, 0, 0))
                    : timeSpan > start || timeSpan < end.Add(new TimeSpan(-24, 0, 0));
            }
            else //start == end, or a zero timespan
            {
                return timeSpan == start && timeSpan == end;
            }
        }
    }
}
