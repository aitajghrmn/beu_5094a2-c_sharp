using System.Data;
using System.Globalization;

namespace HospitalSystem;

public static class Util
{
    public const string DateFormat = "yyyy-MM-dd";
    public const string DateTimeFormat = "yyyy-MM-dd HH:mm";

    public static string Str(DataRow row, string column)
    {
        return Convert.ToString(row[column], CultureInfo.InvariantCulture) ?? "";
    }

    public static string FormatDate(DateTime value)
    {
        return value.ToString(DateFormat, CultureInfo.InvariantCulture);
    }

    public static string FormatDateTime(DateTime value)
    {
        return value.ToString(DateTimeFormat, CultureInfo.InvariantCulture);
    }

    public static DateTime ParseDate(string text)
    {
        return DateTime.TryParseExact(text, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var result)
            ? result
            : DateTime.Today;
    }

    public static DateTime ParseDateTime(string text)
    {
        return DateTime.TryParseExact(text, DateTimeFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var result)
            ? result
            : DateTime.Now;
    }
}
