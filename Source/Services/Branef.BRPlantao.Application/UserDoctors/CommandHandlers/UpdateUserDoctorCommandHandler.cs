using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Commands;
using Conecti.Data;
using System.Linq.Expressions;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Application.UserDoctors.CommandHandlers;

public class UpdateUserDoctorCommandHandler(
    IUserRepository userRepository,
    IUnitOfWorkFactory unitOfWorkFactory) : ICommandHandler<UpdateUserDoctorCommand>
{
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;

    public async Task HandleAsync(UpdateUserDoctorCommand command)
    {
        if (string.IsNullOrEmpty(command.Id))
            throw new BusinessException("UpdateUserDoctor", "Necessário informar o Id do usuário.");

        var includes = new List<Expression<Func<UserDoctor, object>>>
        {
            i => i.ProfessionalRecords
        };

        var userDoctor = await _userRepository.GetAsyncBy<UserDoctor>(u => u.AutenticatorId == command.Id && !u.DeletedOn.HasValue, includes)
            ?? throw new NotFoundException("UpdateUserDoctor", "Usuário não encontrado");

        var existingCpfUser = await _userRepository.GetUserByCPFAsync(command.CPF);
        if (existingCpfUser is not null && existingCpfUser.Id != userDoctor.Id)
            throw new BusinessException("UpdateUserDoctor", "CPF já cadastrado para outro usuário.");

        command.OldEntityJson = JsonSerializerUtils.SerializeEntity(userDoctor);

        userDoctor.Update(command.Name, command.Phone, command.CPF, command.CRM, command.StateId, command.CityId);

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);
        await _userRepository.UpdateAsync(userDoctor);
        unitOfWork.Complete();
    }
}

[AuditLog(
description: "Médico atualizado.",
entityName: EntityNameConst.USER_DOCTOR,
eventName: EventNameConst.UPDATE,
key: nameof(UpdateUserDoctorCommand),
keyFields: nameof(Id))]
public record UpdateUserDoctorCommand : ICommand, IAuditableCommand
{
    [JsonIgnore]
    public string? Id { get; set; }

    public string Name { get; set; }
    public string? Phone { get; set; }
    public string CPF { get; set; }
    public string CRM { get; set; }
    public int StateId { get; set; }
    public int CityId { get; set; }

    [JsonIgnore]
    public string? OldEntityJson { get; set; }
}
