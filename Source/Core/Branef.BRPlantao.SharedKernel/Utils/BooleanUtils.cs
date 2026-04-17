namespace Branef.BRPlantao.SharedKernel.Utils;

public static class BooleanUtils
{
    public static bool GetBoolean(object? value)
    {
        if (value == null || Convert.IsDBNull(value))
            return false;

        if (value is int intValue)
            return intValue > 0;

        return Convert.ToBoolean(value);
    }
}
