namespace Branef.BRPlantao.SharedKernel.Utils;

public static class DateTimeUtils
{
    public static DateTime? GetNullableDateTime(object? value)
    {
        if (value == null || Convert.IsDBNull(value))
            return null;

        return (DateTime?)value;
    }

    public static IEnumerable<DateTime> GetAllDatesInMonth(int month, int year)
    {
        int daysInMonth = DateTime.DaysInMonth(year, month);

        for (int day = 1; day <= daysInMonth; day++)
            yield return new DateTime(year, month, day);
    }

    public static DateTime GetFirstDayOfWeek(DateTime date)
    {
        int diff = (7 + (date.DayOfWeek - DayOfWeek.Sunday)) % 7;

        return date.AddDays(-diff).Date;
    }

    public static DateTime GetLastDayOfWeek(DateTime date)
    {
        return GetFirstDayOfWeek(date).AddDays(6).Date;
    }
}
