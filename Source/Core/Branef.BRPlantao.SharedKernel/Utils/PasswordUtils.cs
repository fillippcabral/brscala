namespace Branef.BRPlantao.SharedKernel.Utils;

public static class PasswordUtils
{
    public const int MinLength = 8;

    public static bool IsValid(string? password)
    {
        if (string.IsNullOrEmpty(password))
            return false;

        if (password.Length < MinLength)
            return false;

        if (!password.Any(char.IsUpper))
            return false;

        if (!password.Any(char.IsLower))
            return false;

        if (!password.Any(char.IsDigit))
            return false;

        if (!password.Any(IsSpecialCharacter))
            return false;

        return true;
    }

    private static bool IsSpecialCharacter(char c) =>
        !char.IsLetterOrDigit(c) && !char.IsWhiteSpace(c);
}
