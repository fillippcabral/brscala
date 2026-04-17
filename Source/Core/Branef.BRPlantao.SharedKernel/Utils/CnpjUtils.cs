namespace Branef.BRPlantao.SharedKernel.Utils;

public static class CnpjUtils
{
    private static readonly int[] FirstDigitWeights = [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
    private static readonly int[] SecondDigitWeights = [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];

    public static bool IsValid(string? cnpj)
    {
        if (string.IsNullOrWhiteSpace(cnpj))
            return false;

        var digits = new string(cnpj.Where(char.IsDigit).ToArray());

        if (digits.Length != 14)
            return false;

        if (digits.Distinct().Count() == 1)
            return false;

        return CalculateDigit(digits, FirstDigitWeights) == (digits[12] - '0')
            && CalculateDigit(digits, SecondDigitWeights) == (digits[13] - '0');
    }

    private static int CalculateDigit(string digits, int[] weights)
    {
        var sum = weights.Select((weight, i) => (digits[i] - '0') * weight).Sum();
        var remainder = sum % 11;
        return remainder < 2 ? 0 : 11 - remainder;
    }
}