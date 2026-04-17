using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Branef.BRPlantao.SharedKernel.Utils;

public static class ColorHexValidator
{
    private static readonly Regex HexColorRegex = new Regex(
        @"^#[0-9A-Fa-f]{6}$",
        RegexOptions.Compiled);

    public static bool IsValid(string? colorHex)
    {
        if (string.IsNullOrWhiteSpace(colorHex))
            return false;

        return HexColorRegex.IsMatch(colorHex);
    }
}

