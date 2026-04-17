using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.Domain.Users.Enums;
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

public class UpdateUserDoctorProfessionalRecordCommandHandler(
    IUserRepository userRepository,
    IUnitOfWorkFactory unitOfWorkFactory) : ICommandHandler<UpdateUserDoctorProfessionalRecordCommand>
{
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;

    public async Task HandleAsync(UpdateUserDoctorProfessionalRecordCommand command)
    {
        var includes = new List<Expression<Func<UserDoctor, object>>>
        {
            i => i.ProfessionalRecords
        };

        var userDoctor = await _userRepository.GetAsyncBy(u => u.AutenticatorId == command.Id && !u.DeletedOn.HasValue, includes)
            ?? throw new NotFoundException("AddUserDoctorProfessionalRecord", "Usuário não encontrado");

        if (userDoctor.UserType is not UserTypeEnum.Doctor)
        {
            throw new BusinessException("AddUserDoctorProfessionalRecord", "Tipo de usuário não pode adicionar dados profissionais");
        }

        var doctorProfessionalRecord = userDoctor.ProfessionalRecords.FirstOrDefault(pr => pr.Id == command.ProfessionalRecordId)
            ?? throw new NotFoundException("UpdateUserDoctorProfessionalRecord", "Registro profissional não encontrado");

        command.OldEntityJson = JsonSerializerUtils.SerializeEntity(doctorProfessionalRecord);

        doctorProfessionalRecord.Update(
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
description: "Registro profissional atualizado.",
entityName: EntityNameConst.USER_DOCTOR,
eventName: EventNameConst.UPDATE,
key: nameof(UpdateUserDoctorProfessionalRecordCommand),
keyFields: nameof(Id))]
public record UpdateUserDoctorProfessionalRecordCommand : ICommand, IAuditableCommand
{
    [JsonIgnore]
    public string? Id { get; set; }

    public Guid ProfessionalRecordId { get; set; }
    public ProfessionalRecordTypeEnum Type { get; set; }
    public string Course { get; set; } = "Medicina";
    public string EducationalInstitution { get; set; }
    public string RQE { get; set; }
    public bool? IsCompleted { get; set; } = true;
    public string? ProfessionalRecordName { get; set; }
    public int? SpecialtyId { get; set; }
    public long? YearCompleted { get; set; }
    public ResidencyPeriodEnum? ResidencyPeriod { get; set; }

    [JsonIgnore]
    public string? OldEntityJson { get; set; }

    public void SetId(string id) => Id = id;
}