using System.Security.Cryptography;
using System.Text;

namespace Branef.BRPlantao.SharedKernel.Utils;

public class PasswordGenerator
{
    public static string Generate(int size)
    {
        const string uppercases = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        const string lowercases = "abcdefghijklmnopqrstuvwxyz";
        const string numbers = "0123456789";
        const string specialCharacters = "@#$%&*!";

        string characters = uppercases + lowercases + numbers + specialCharacters;

        var password = new StringBuilder();
        password.Append(uppercases[RandomNumberGenerator.GetInt32(uppercases.Length)]);
        password.Append(lowercases[RandomNumberGenerator.GetInt32(lowercases.Length)]);
        password.Append(numbers[RandomNumberGenerator.GetInt32(numbers.Length)]);
        password.Append(specialCharacters[RandomNumberGenerator.GetInt32(specialCharacters.Length)]);

        for (int i = password.Length; i < size; i++)
        {
            int index = RandomNumberGenerator.GetInt32(characters.Length);
            password.Append(characters[index]);
        }

        var randomPassword = new string(password.ToString().OrderBy(c => RandomNumberGenerator.GetInt32(100)).ToArray());
        return randomPassword;
    }
}
