using Branef.BRPlantao.Domain.DoctorAffiliations.Repositories;
using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Cqrs.Commands;
using Conecti.Data;
using System.Linq.Expressions;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Application.Groups.CommandHandlers
{
    public class SelfRemoveGroupMemberCommandHandler(
    IInstitutionRepository institutionRepository,
    IUserRepository userRepository,
    IDoctorAffiliationRepository doctorAffiliationRepository,
    IUnitOfWorkFactory unitOfWorkFactory) : ICommandHandler<SelfRemoveGroupMemberCommand>
    {
        private readonly IInstitutionRepository _institutionRepository = institutionRepository;
        private readonly IUserRepository _userRepository = userRepository;
        private readonly IDoctorAffiliationRepository _doctorAffiliationRepository = doctorAffiliationRepository;
        private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;

        public async Task HandleAsync(SelfRemoveGroupMemberCommand command)
        {
            var user = await _userRepository.GetUserByAutenticatorId(command.AutenticatorId!)
                ?? throw new NotFoundException("SelfRemoveGroupMemberUser.NotFound", "Usuário não encontrado.");

            var institution = await _institutionRepository.GetByAsync(i => i.Id == command.InstitutionId, [i => i.Groups])
                ?? throw new NotFoundException("SelfRemoveGroupMemberInstitution.NotFound", "Instituição não encontrada.");

            var doctorAffiliation = await _doctorAffiliationRepository.GetByInstitutionAndDoctorIdAsync(command.InstitutionId, user.Id)
                ?? throw new NotFoundException("SelfRemoveGroupMemberDoctorAffiliation.NotFound", "Vínculo do médico com instituição não encontrado.");

            var group = institution.GetGroupByIdOrThrow(command.GroupId);
            var member = group.GetMemberByIdOrThrow(doctorAffiliation.Id);

            command.SetAuditLogId(member.Id);

            using var unitOfWork = _unitOfWorkFactory.Get(true);

            member.Remove();
            await _institutionRepository.UpdateAsync(institution);

            unitOfWork.Complete();
        }
    }

    [AuditLog(
        description: "Membro do grupo auto-removido.",
        entityName: EntityNameConst.GROUP_MEMBER,
        eventName: EventNameConst.DELETE,
        key: nameof(SelfRemoveGroupMemberCommand),
        keyFields: nameof(Id))]
    public record SelfRemoveGroupMemberCommand(string? AutenticatorId, Guid GroupId, Guid InstitutionId) : ICommand
    {
        [JsonIgnore]
        public Guid? Id { get; set; }
        internal void SetAuditLogId(Guid id) => Id = id;
    }
}
