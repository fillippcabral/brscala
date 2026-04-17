using Branef.BRPlantao.Domain.DoctorAffiliations.Repositories;
using Branef.BRPlantao.Domain.DutySchedules.Services;
using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Cqrs.Commands;
using Conecti.Data;

namespace Branef.BRPlantao.Application.DoctorAffiliations.CommandHandlers;

public class RemoveDoctorAffiliationCommandHandler(
    IInstitutionRepository institutionRepository,
    IUnitOfWorkFactory unitOfWorkFactory,
    IDoctorAffiliationRepository doctorAffiliationRepository,
    IValidateDoctorCommitmentsService validateDoctorCommitmentsService) : ICommandHandler<RemoveDoctorAffiliationCommand>
{
    private readonly IInstitutionRepository _institutionRepository = institutionRepository;
    private readonly IDoctorAffiliationRepository _doctorAffiliationRepository = doctorAffiliationRepository;
    private readonly IValidateDoctorCommitmentsService _validateDoctorCommitmentsService = validateDoctorCommitmentsService;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;

    public async Task HandleAsync(RemoveDoctorAffiliationCommand command)
    {
        var institution = await _institutionRepository.GetByAsync(i => i.Id == command.InstitutionId)
            ?? throw new NotFoundException(nameof(command), "Instituição não encontrada.");

        var doctorAffiliation = await _doctorAffiliationRepository.GetByAsync(da => da.Id == command.Id)
            ?? throw new NotFoundException(nameof(command), "Vínculo de médico com instituição não encontrado.");

        await _validateDoctorCommitmentsService.ExecuteAsync(institution.Id, doctorAffiliation.UserDoctorId);

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);

        doctorAffiliation.Remove();
        await _institutionRepository.UpdateAsync(institution);
        unitOfWork.Complete();
    }
}

[AuditLog(
description: "Afiliação de profissional removida.",
entityName: EntityNameConst.DOCTOR_AFFILIATION,
eventName: EventNameConst.DELETE,
key: nameof(RemoveDoctorAffiliationCommand),
keyFields: nameof(Id))]
public record RemoveDoctorAffiliationCommand(Guid InstitutionId, Guid Id) : ICommand;
