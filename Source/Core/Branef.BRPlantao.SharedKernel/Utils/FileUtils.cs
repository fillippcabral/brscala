using Conecti.Common;
using Microsoft.AspNetCore.Http;

namespace Branef.BRPlantao.SharedKernel.Utils;

public static class FileUtils
{
    public static FileData ToFileData(IFormFile fileData)
    {
        if (fileData == null)
            return null;

        var stream = new FileStream(Path.GetTempFileName(), FileMode.Create);

        fileData.CopyTo(stream);

        return new FileData()
        {
            ContentType = fileData.ContentType,
            Name = fileData.FileName,
            Stream = stream
        };
    }

    public static int ConvertBytesToMebiBytes(long bytes)
    {
        const int bytesInMebiByte = 1048576;
        return (int)(bytes / bytesInMebiByte);
    }
}
