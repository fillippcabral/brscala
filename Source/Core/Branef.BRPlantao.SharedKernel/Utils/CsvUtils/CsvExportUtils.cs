using System.Text;

namespace Branef.BRPlantao.SharedKernel.Utils.CsvUtils;

public static class CsvExportUtils
{
    public const string ContentType = "text/csv; charset=utf-8";

    public static byte[] ToCsv<T>(
        IEnumerable<T> items,
        string[] headers,
        Func<T, string[]> rowMapper)
    {
        var sb = new StringBuilder();
        sb.AppendLine(string.Join(";", headers));

        foreach (var item in items)
            sb.AppendLine(string.Join(";", rowMapper(item).Select(EscapeField)));

        // Evita problemas de acentuação
        return Encoding.UTF8.GetPreamble()
            .Concat(Encoding.UTF8.GetBytes(sb.ToString()))
            .ToArray();
    }

    public static byte[] ToCsv<T>(IEnumerable<T> items)
    {
        var sb = new StringBuilder();
        sb.AppendLine(CsvReflectionHelper.GetHeader<T>());

        foreach (var item in items)
            sb.AppendLine(CsvReflectionHelper.ToCsvRow(item));

        // Evita problemas de acentuação
        return Encoding.UTF8.GetPreamble()
            .Concat(Encoding.UTF8.GetBytes(sb.ToString()))
            .ToArray();
    }

    internal static string EscapeField(string? value)
    {
        if (string.IsNullOrEmpty(value)) return string.Empty;
        if (value.Contains(';') || value.Contains('"') || value.Contains('\n'))
            return $"\"{value.Replace("\"", "\"\"")}\"";
        return value;
    }
}
