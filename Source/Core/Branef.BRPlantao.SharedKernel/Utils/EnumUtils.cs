using System.ComponentModel;

namespace Branef.BRPlantao.SharedKernel.Utils;

public static class EnumUtils
{
    public static string GetDescription<TEnum>(this TEnum value) where TEnum : struct, Enum
    {
        var fieldInfo = value.GetType().GetField(value.ToString());

        if (fieldInfo == null)
            return value.ToString();

        var attributes = fieldInfo.GetCustomAttributes(typeof(DescriptionAttribute), false);
        var descriptionAttribute = attributes.Length > 0 ? attributes[0] as DescriptionAttribute : null;

        return descriptionAttribute?.Description ?? value.ToString();
    }
}
