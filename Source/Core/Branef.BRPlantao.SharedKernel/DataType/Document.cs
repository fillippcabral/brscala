using Conecti.Common;
using System.Text.RegularExpressions;

namespace Branef.BRPlantao.SharedKernel.DataType
{
    public static class Document
    {
        public static bool IsValid(string document)
        {
            return IsCpf(document) || IsCnpj(document);
        }

        public static bool IsCpf(string document)
        {
            int[] multiplierOne = new int[9] { 10, 9, 8, 7, 6, 5, 4, 3, 2 };
            int[] multiplierTwo = new int[10] { 11, 10, 9, 8, 7, 6, 5, 4, 3, 2 };

            document = document.Trim().Replace(".", "").Replace("-", "");
            if (document.Length != 11)
                return false;

            for (var j = 0; j < 10; j++)
                if (j.ToString().PadLeft(11, char.Parse(j.ToString())) == document)
                    return false;

            var hasDocument = document[..9];
            var sum = 0;

            for (int i = 0; i < 9; i++)
                sum += int.Parse(hasDocument[i].ToString()) * multiplierOne[i];

            var remnant = sum % 11;

            if (remnant < 2)
                remnant = 0;
            else
                remnant = 11 - remnant;

            var digit = remnant.ToString();
            hasDocument += digit;
            sum = 0;

            for (int i = 0; i < 10; i++)
                sum += int.Parse(hasDocument[i].ToString()) * multiplierTwo[i];

            remnant = sum % 11;

            if (remnant < 2)
                remnant = 0;
            else
                remnant = 11 - remnant;

            digit += remnant.ToString();

            return document.EndsWith(digit);
        }

        public static bool IsCnpj(string document)
        {
            int[] multiplierOne = new int[12] { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
            int[] multiplierTwo = new int[13] { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };

            document = document.Trim().Replace(".", "").Replace("-", "").Replace("/", "");
            if (document.Length != 14)
                return false;

            var hasDocument = document[..12];
            var sum = 0;

            for (int i = 0; i < 12; i++)
                sum += int.Parse(hasDocument[i].ToString()) * multiplierOne[i];

            var remnant = sum % 11;

            if (remnant < 2)
                remnant = 0;
            else
                remnant = 11 - remnant;

            var digit = remnant.ToString();
            hasDocument += digit;
            sum = 0;

            for (int i = 0; i < 13; i++)
                sum += int.Parse(hasDocument[i].ToString()) * multiplierTwo[i];

            remnant = sum % 11;

            if (remnant < 2)
                remnant = 0;
            else
                remnant = 11 - remnant;

            digit += remnant.ToString();

            return document.EndsWith(digit);
        }

        public static string OnlyNumbers(string document)
        {
            if (string.IsNullOrEmpty(document)) return string.Empty;

            document = document.Replace("-", "").Replace(".", "").Replace("/", "").Replace("%2F", "");

            return document;
        }

        public static string PutMask(string text)
        {
            if (string.IsNullOrEmpty(text))
                return string.Empty;

            text = text.Replace("-", "").Replace(".", "").Replace("/", "").Replace("%2F", "");

            Throw.IsTrue(text.Length != 11 && text.Length != 14, "Agent.Document", "Quantidade de caracteres do documento inválida.");

            if (text.Length == 11)
                return Regex.Replace(text, @"(\d{3})(\d{3})(\d{3})(\d{2})", "$1.$2.$3-$4");
            if (text.Length == 14)
                return Regex.Replace(text, @"(\d{2})(\d{3})(\d{3})(\d{4})(\d{2})", "$1.$2.$3/$4-$5");

            return text;
        }
    }
}