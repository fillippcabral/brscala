using System.Globalization;

namespace Branef.BRPlantao.SharedKernel.Utils.Extensions;
public static class StringExtensions
{
    public static bool EqualsIgnoreCaseAndAccent(string? source, string? target)
    {
        if (source == null || target == null)
            return source == target;

        return string.Compare(
            source,
            target,
            CultureInfo.InvariantCulture,
            CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) == 0;
    }
}