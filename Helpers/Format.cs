using System.Globalization;

namespace FinalExam.Helpers;

public static class Format
{
    private static readonly NumberFormatInfo IndonesianNumber = new()
    {
        NumberGroupSeparator = ".",
        NumberDecimalSeparator = ",",
        NumberDecimalDigits = 0
    };

    public static string Idr(decimal value) => "IDR " + value.ToString("N0", IndonesianNumber);

    public static string Number(decimal value) => value.ToString("N0", IndonesianNumber);

    public static string Date(DateOnly value) => value.ToString("dd MMM yyyy", CultureInfo.InvariantCulture);

    public static string Date(DateTime value) => value.ToString("dd MMM yyyy", CultureInfo.InvariantCulture);
}
