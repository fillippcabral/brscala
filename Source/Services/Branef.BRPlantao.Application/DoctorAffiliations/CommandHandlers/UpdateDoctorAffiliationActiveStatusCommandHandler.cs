using Branef.BRPlantao.Domain.DoctorAffiliations.Repositories;
using Branef.BRPlantao.Domain.DutySchedules.Services;
using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Cqrs.Commands;
using Conecti.Data;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Application.DoctorAffiliations.CommandHandlers;

public class UpdateDoctorAffiliationActiveStatusCommandHandler(
    IInstitutionRepository institutionRepository,
    IUnitOfWorkFactory unitOfWorkFactory,
    IDoctorAffiliationRepository doctorAffiliationRepository,
    IValidateDoctorCommitmentsService validateDoctorCommitmentsService) : ICommandHandler<UpdateDoctorAffiliationActiveStatusCommand>
{
    private readonly IInstitutionRepository _institutionRepository = institutionRepository;
    private readonly IDoctorAffiliationRepository _doctorAffiliationRepository = doctorAffiliationRepository;
    private readonly IValidateDoctorCommitmentsService _validateDoctorCommitmentsService = validateDoctorCommitmentsService;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;

    public async Task HandleAsync(UpdateDoctorAffiliationActiveStatusCommand command)
    {
        var institution = await _institutionRepository.GetByAsync(i => i.Id == command.InstitutionId)
            ?? throw new NotFoundException(nameof(command), "Instituição não encontrada.");

        var doctorAffiliation = await _doctorAffiliationRepository.GetByAsync(i => i.Id == command.Id)
            ?? throw new NotFoundException(nameof(command), "Vínculo não encontrado.");

        if (command.Active is false)
            await _validateDoctorCommitmentsService.ExecuteAsync(institution.Id, doctorAffiliation.UserDoctorId);

        command.OldEntityJson = JsonSerializerUtils.SerializeEntity(doctorAffiliation);

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);
        doctorAffiliation.UpdateActiveStatus(command.Active);
        await _doctorAffiliationRepository.UpdateAsync(doctorAffiliation);
        unitOfWork.Complete();
    }
}

[AuditLog(
description: "Status da afiliação de profissional atualizada.",
entityName: EntityNameConst.DOCTOR_AFFILIATION,
eventName: EventNameConst.UPDATE,
key: nameof(UpdateDoctorAffiliationActiveStatusCommand),
keyFields: nameof(Id))]
public class UpdateDoctorAffiliationActiveStatusCommand : ICommand, IAuditableCommand
{
    [JsonIgnore]
    public Guid InstitutionId { get; private set; }

    [JsonIgnore]
    public Guid Id { get; private set; }
    public bool Active { get; init; }

    [JsonIgnore]
    public string? OldEntityJson { get; set; }

    public void SetIds(Guid institutionId, Guid id) => (InstitutionId, Id) = (institutionId, id);
}
