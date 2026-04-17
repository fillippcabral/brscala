using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.Domain.Users.Enums;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Commands;
using Conecti.Data;
using System.Linq.Expressions;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Application.UserDoctors.CommandHandlers;

public class AddUserDoctorProfessionalRecordCommandHandler(
    IUserRepository userRepository,
    IUnitOfWorkFactory unitOfWorkFactory) : ICommandHandler<AddUserDoctorProfessionalRecordCommand>
{
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;

    public async Task HandleAsync(AddUserDoctorProfessionalRecordCommand command)
    {
        var includes = new List<Expression<Func<UserDoctor, object>>>
        {
            i => i.ProfessionalRecords,
        };

        var userDoctor = await _userRepository.GetAsyncBy(u => u.AutenticatorId == command.Id && u.DeletedOn == null, includes)
            ?? throw new NotFoundException("AddUserDoctorProfessionalRecord", "Usuário não encontrado");

        if (userDoctor.UserType is not UserTypeEnum.Doctor)
        {
            throw new BusinessException("AddUserDoctorProfessionalRecord", "Tipo de usuário não pode adicionar dados profissionais");
        }

        var doctorProfessionalRecord = new DoctorProfessionalRecord(
            userDoctor.Id, 
            command.Type, 
            command.Course, 
            command.EducationalInstitution,
            command.RQE, 
            command.IsCompleted!.Value, 
            command.ProfessionalRecordName, 
            command.SpecialtyId, 
            command.YearCompleted,
            command.ResidencyPeriod);

        userDoctor.AddProfessionalRecord(doctorProfessionalRecord);

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);
        await _userRepository.UpdateAsync(userDoctor);
        unitOfWork.Complete();
    }
}

[AuditLog(
description: "Registro profissional adicionado.",
entityName: EntityNameConst.USER_DOCTOR,
eventName: EventNameConst.CREATE,
key: nameof(AddUserDoctorProfessionalRecordCommand),
keyFields: nameof(Id))]
public record AddUserDoctorProfessionalRecordCommand : ICommand
{
    [JsonIgnore]
    public string? Id { get; set; }

    public ProfessionalRecordTypeEnum Type { get; set; }
    public string Course { get; set; } = "Medicina";
    public string EducationalInstitution { get; set; }
    public string? RQE { get; set; }
    public bool? IsCompleted { get; set; } = true;
    public string? ProfessionalRecordName { get; set; }
    public int? SpecialtyId { get; set; }
    public long? YearCompleted { get; set; }
    public ResidencyPeriodEnum? ResidencyPeriod { get; set; }
}