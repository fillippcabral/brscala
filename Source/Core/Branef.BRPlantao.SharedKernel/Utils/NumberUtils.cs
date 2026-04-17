namespace Branef.BRPlantao.SharedKernel.Utils;

public static class NumberUtils
{
    public static int? GetNullableInt(object? value)
    {
        if (value == null || Convert.IsDBNull(value))
            return null;

        return Convert.ToInt32(value);
    }
}
