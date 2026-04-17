using System.Text;

namespace Branef.BRPlantao.SharedKernel.DataType
{
    public static class Base64
    {
        public static string Encode(string text)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(text);

            string result = Convert.ToBase64String(bytes);

            return result;
        }

        public static string Encode(MemoryStream ms)
        {
            var fileBytes = ms.ToArray();
            return Convert.ToBase64String(fileBytes);
        }

        public static string Encode(Stream stream)
        {
            byte[] bytes;
            using (var memoryStream = new MemoryStream())
            {
                stream.CopyTo(memoryStream);
                bytes = memoryStream.ToArray();
            }

            return Convert.ToBase64String(bytes);
        }

        public static string Encode(byte[] array)
        {
            return Convert.ToBase64String(array);
        }

        public static StreamContent Decode(string text)
        {
            if (text == null)
                return null;

            var bytes = Convert.FromBase64String(text);
            var content = new StreamContent(new MemoryStream(bytes));

            return content;
        }

        public static string DecodeToString(string text)
        {
            if (text == null)
                return null;

            byte[] bytes = Convert.FromBase64String(text);

            var decodedString = Encoding.UTF8.GetString(bytes);

            return decodedString;
        }
    }
}