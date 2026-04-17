using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Branef.BRPlantao.SharedKernel.Services.Files;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Cqrs.Commands;
using Conecti.Data;
using Microsoft.AspNetCore.Http;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Application.Users.CommandHandlers;

public class UpdateUserProfilePictureCommandHandler(
    IUserRepository userRepository,
    IUnitOfWorkFactory unitOfWorkFactory,
    IFileTransferService fileTransferService) : ICommandHandler<UpdateUserProfilePictureCommand>
{
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;
    private readonly IFileTransferService _fileTransferService = fileTransferService;

    const int FileSizeLimitInBytes = 5 * (1024 * 1024);

    public async Task HandleAsync(UpdateUserProfilePictureCommand command)
    {
        if (string.IsNullOrEmpty(command.UserAutenticatorId))
        {
            throw new NotFoundException("AddUserProfilePicture", "Usuário não encontrado");
        }

        var user = (User)await _userRepository.GetAsyncBy<UserDoctor>(
                u => u.AutenticatorId == command.UserAutenticatorId && u.DeletedOn == null,
                [u => u.ProfessionalRecords])
            ?? await _userRepository.GetUserByAutenticatorId(command.UserAutenticatorId)
            ?? throw new NotFoundException("AddUserProfilePicture", "Usuário não encontrado");

        command.Id = user.Id;
        command.OldEntityJson = JsonSerializerUtils.SerializeEntity(user);

        var pictureUrl = await _fileTransferService.SaveFile(command.ProfilePicture, FileSizeLimitInBytes, "arquivo", FileExtensions.GetImageExtensions());

        user.SetProfilePictureUrl(pictureUrl);

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);
        await _userRepository.UpdateAsync(user);
        unitOfWork.Complete();

        command.ProfilePictureUrl = pictureUrl;
    }
}

public record UpdateUserProfilePictureRequest(IFormFile ProfilePicture);

[AuditLog(
description: "Foto de perfil do usuário atualizada.",
entityName: EntityNameConst.USER,
eventName: EventNameConst.UPDATE,
key: nameof(UpdateUserProfilePictureCommand),
keyFields: nameof(Id))]
public record UpdateUserProfilePictureCommand : ICommand, IAuditableCommand
{
    public string? UserAutenticatorId { get; set; }
    public string Id { get; set; }
    public IFormFile ProfilePicture { get; set; }
    public string ProfilePictureUrl { get; set; }

    [JsonIgnore]
    public string? OldEntityJson { get; set; } = string.Empty;
}

public record UpdateUserProfilePictureResponse(string ProfilePictureUrl);
