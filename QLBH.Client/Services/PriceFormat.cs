using System.Globalization;

namespace QLBH.Client;

public static class PriceFormat
{
    // Keep Vietnamese separators even when the browser loads a different ICU subset.
    static readonly NumberFormatInfo Dong = new()
    {
        NumberGroupSeparator = ".",
        NumberDecimalSeparator = ","
    };

    public static string Money(decimal value) => value.ToString("#,0.##", Dong) + " ₫";
}
