namespace Common.Core.Utilities.Helper
{
    public static class DateTimeHelper
    {
        public static string DateFormatString = "yyyy-MM-dd";

        public static string DateTimeFormatString = "yyyy-MM-dd HH:mm:ss";

        public static DateTime RoundUpToNearest(this DateTime datetime, int roundToMinutes)
        {
            double minutes = datetime.TimeOfDay.TotalMinutes % roundToMinutes;
            double minutesToAdd = roundToMinutes - minutes;
            return datetime.AddMinutes(minutesToAdd);
        }

        public static DateTime RoundDownToNearest(this DateTime datetime, int roundToMinutes)
        {
            double minutes = datetime.TimeOfDay.TotalMinutes % roundToMinutes;
            return datetime.AddMinutes(-minutes);
        }

        public static int GetDateAsInt(this DateTime theDate)
        {
            if (int.TryParse(theDate.ToString("yyyyMMdd"), out var createdDate))
            {
                return createdDate;
            }
            else
            {
                return theDate.Year * 10000 + theDate.Month * 100 + theDate.Day;
            }
        }

        public static DateTime UnixTimeStampToDateTime(double unixTimeStamp)
        {
            // Unix timestamp is seconds past epoch
            DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            dateTime = dateTime.AddSeconds(unixTimeStamp).ToUniversalTime();
            return dateTime;
        }

        public static DateTime StartOfWeek(this DateTime dt, DayOfWeek startOfWeek)
        {
            int diff = (7 + (dt.DayOfWeek - startOfWeek)) % 7;
            return dt.AddDays(-1 * diff).Date;
        }

        public static int GetWeeks(DateTime start, DateTime end)
        {
            start = StartOfWeek(start, DayOfWeek.Monday);
            end = StartOfWeek(end, DayOfWeek.Monday);
            int days = (int)(end - start).TotalDays;
            return (days / 7) + 1; // Adding 1 to be inclusive
        }

        public static DateTime ParseString(string dateTime)
        { return DateTime.ParseExact(dateTime, DateTimeHelper.DateTimeFormatString, CultureInfo.InvariantCulture); }
    }
}
