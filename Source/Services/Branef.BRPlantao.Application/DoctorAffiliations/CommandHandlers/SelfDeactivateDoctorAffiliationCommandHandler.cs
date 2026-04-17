using Branef.BRPlantao.Domain.DoctorAffiliations.Repositories;
using Branef.BRPlantao.Domain.DutySchedules.Services;
using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Cqrs.Commands;
using Conecti.Data;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Application.DoctorAffiliations.CommandHandlers
{
    public class SelfDeactivateDoctorAffiliationCommandHandler(
        IDoctorAffiliationRepository doctorAffiliationRepository,
        IUserRepository userRepository,
        IValidateDoctorCommitmentsService validateDoctorCommitmentsService,
        IUnitOfWorkFactory unitOfWorkFactory) : ICommandHandler<SelfDeactivateDoctorAffiliationCommand>
    {
        private readonly IDoctorAffiliationRepository _doctorAffiliationRepository = doctorAffiliationRepository;
        private readonly IUserRepository _userRepository = userRepository;
        private readonly IValidateDoctorCommitmentsService _validateDoctorCommitmentsService = validateDoctorCommitmentsService;
        private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;

        public async Task HandleAsync(SelfDeactivateDoctorAffiliationCommand command)
        {
            var user = await _userRepository.GetUserByAutenticatorId(command.AutenticatorId!)
                ?? throw new NotFoundException("DeactivateDoctorAffiliation.UserNotFound", "Médico não encontrado.");

            var doctorAffiliation = await _doctorAffiliationRepository.GetByInstitutionAndDoctorIdAsync(command.InstitutionId, user.Id)
                    ?? throw new NotFoundException("DeactivateDoctorAffiliation.NotFound", "Vínculo do médico com instituição não encontrado.");

            await _validateDoctorCommitmentsService.ExecuteAsync(command.InstitutionId, user.Id);

            command.SetAuditLogId(doctorAffiliation.Id);

            using var unitOfWork = _unitOfWorkFactory.Get(true);

            doctorAffiliation.UpdateActiveStatus(false);
            await _doctorAffiliationRepository.UpdateAsync(doctorAffiliation);

            unitOfWork.Complete();
        }
    }

    [AuditLog(
        description: "Afiliação de profissional desativada pelo próprio médico.",
        entityName: EntityNameConst.DOCTOR_AFFILIATION,
        eventName: EventNameConst.UPDATE,
        key: nameof(SelfDeactivateDoctorAffiliationCommand),
        keyFields: nameof(Id))]
    public record SelfDeactivateDoctorAffiliationCommand(Guid InstitutionId, string? AutenticatorId) : ICommand
    {
        [JsonIgnore]
        public Guid? Id { get; set; }
        internal void SetAuditLogId(Guid id) => Id = id;
    }
}
