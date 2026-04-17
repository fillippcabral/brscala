namespace Branef.BRPlantao.SharedKernel.Utils;

public class FileExtensions
{
    public const string Pdf = ".pdf";
    public const string Jpg = ".jpg";
    public const string Png = ".png";
    public const string Jpeg = ".jpeg";
    public const string Mp4 = ".mp4";
    public const string Mov = ".mov";

    public static List<string> GetDefaultExtensions()
    {
        return new List<string>
            {
                Pdf,
                Png,
                Jpeg,
                Jpg,
            };
    }

    public static List<string> GetImageExtensions()
    {
        return new List<string>
        {
            Jpg,
            Png,
            Jpeg,
        };
    }
}
