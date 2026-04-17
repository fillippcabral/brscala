using System.ComponentModel;
using System.Reflection;

namespace Branef.BRPlantao.SharedKernel.Utils.CsvUtils;

public static class CsvReflectionHelper
{
    public static string GetHeader<T>()
    {
        return string.Join(";", GetOrderedProperties(typeof(T))
            .Select(p => CsvExportUtils.EscapeField(
                p.GetCustomAttribute<CsvColumnAttribute>()!.Name)));
    }

    public static string ToCsvRow<T>(T obj)
    {
        return string.Join(";", GetOrderedProperties(typeof(T))
            .Select(p =>
            {
                var attr = p.GetCustomAttribute<CsvColumnAttribute>()!;
                var value = p.GetValue(obj);
                var formatted = FormatValue(value, attr.Format, attr.EnumType);
                var withPrefix = !string.IsNullOrEmpty(formatted) && !string.IsNullOrEmpty(attr.Prefix)
                    ? $"{attr.Prefix}{formatted}"
                    : formatted;
                return CsvExportUtils.EscapeField(withPrefix);
            }));
    }

    private static PropertyInfo[] GetOrderedProperties(Type type)
        => [.. type
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.GetCustomAttribute<CsvColumnAttribute>() != null)
            .OrderBy(p => p.GetCustomAttribute<CsvColumnAttribute>()!.Order)];

    private static string FormatValue(object? value, string? format, Type? enumType)
    {
        if (value is null) return string.Empty;

        if (enumType is not null && value is string strValue && !string.IsNullOrEmpty(strValue))
        {
            var field = enumType.GetField(strValue);
            if (field is not null)
            {
                var desc = field.GetCustomAttribute<DescriptionAttribute>();
                if (desc is not null) return desc.Description;
            }
        }

        if (!string.IsNullOrEmpty(format) && value is IFormattable formattable)
            return formattable.ToString(format, null);

        return value.ToString() ?? string.Empty;
    }
}
