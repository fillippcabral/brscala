using System.Text.RegularExpressions;

namespace Branef.BRPlantao.SharedKernel.Utils;

public static class ZipCodeUtils
{  
    public static string ReturnOnlyNumbers(this string value)
        => string.IsNullOrEmpty(value) ? value : new string(value.Where(a => char.IsDigit(a)).ToArray());

    public static string FormatZipCode(string text)
    {
        if (string.IsNullOrEmpty(text))
            return string.Empty;

        text = text.Replace(".", "").Replace("-", "");

        if (text.Length == 8)
            return Regex.Replace(text, @"(\d{5})(\d{3})", "$1-$2");

        return text;
    }    
}