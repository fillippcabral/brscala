using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Branef.BRPlantao.SharedKernel.Utils.Extensions
{
    public static class MaskedFieldExtensions
    {
        public const string MaskedValue = "**********";

        public static string MaskField(this string text, string field)
        {
            return !string.IsNullOrWhiteSpace(text) ?
                Regex.Replace(text, $"(\"{field}\":\\s*\"?)([^\"]*)([\",}}\\s]+)", $"$1{MaskedValue}$3", RegexOptions.IgnoreCase) :
                text;
        }

        public static string MaskFields(this string text, string[] fields)
        {
            if ((fields?.Any()).GetValueOrDefault())
            {
                foreach (var field in fields)
                {
                    text = text.MaskField(field);
                }
            }

            return text;
        }
    }
}
