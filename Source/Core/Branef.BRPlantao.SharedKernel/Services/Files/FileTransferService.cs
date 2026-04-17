using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Common;
using Conecti.Common.Exceptions;
using Conecti.Storage.Files;
using Microsoft.AspNetCore.Http;

namespace Branef.BRPlantao.SharedKernel.Services.Files;

public interface IFileTransferService
{
    Task<string> SaveFile(IFormFile file, int fileSizeLimit, string typeFile = "arquivo", IList<string> fileExtensions = null);
}

public class FileTransferService(IFileService fileSystem) : IFileTransferService
{
    private readonly IFileService _fileSystem = fileSystem;

    public async Task<string> SaveFile(IFormFile file, int fileSizeLimit, string typeFile = "arquivo", IList<string> fileExtensions = null)
    {
        if (file == null)
        {
            throw new BusinessException("ValidateFile", $"Nenhum arquivo adicionado.");
        }

        var fileData = FileUtils.ToFileData(file);
        ValidateFile(fileData, fileSizeLimit, typeFile, fileExtensions);

        string fileName = Guid.NewGuid().ToString() + fileData.Extension;

        var result = await _fileSystem.SaveAsync(fileData.Stream, "br-scala-test/" + DateTime.Now.Year + DateTime.Now.Month.ToString("D2"), fileName, file.ContentType);
        return result.Url;
    }

    private static void ValidateFile(FileData file, int fileSizeLimit, string typeFile = null, IList<string> fileExtensions = null)
    {
        if (file.Stream.Length > fileSizeLimit)
            throw new BusinessException("ValidateFile", $"O {typeFile} que você tentou anexar excede o tamanho máximo permitido de {FileUtils.ConvertBytesToMebiBytes(fileSizeLimit)} MB. Por favor, selecione um arquivo menor para continuar.");

        var extensionsToCompare = (fileExtensions != null && fileExtensions.Any())
            ? fileExtensions
            : FileExtensions.GetDefaultExtensions();

        if (!extensionsToCompare.Contains(file.Extension.ToLowerInvariant()))
        {
            throw new BusinessException("ValidateFile", $"Tipo de arquivo inválido, somente permitido arquivos: {string.Join(", ", extensionsToCompare)}");
        }
    }

}
