using Branef.BRPlantao.Application.Groups.CommandHandlers;
using FluentValidation;

namespace Branef.BRPlantao.Application.Groups.Validators
{
    public class SelfRemoveGroupMemberCommandValidator : AbstractValidator<SelfRemoveGroupMemberCommand>
    {
        public SelfRemoveGroupMemberCommandValidator()
        {
            RuleFor(x => x.AutenticatorId)
                .NotEmpty().WithMessage("O ID do autenticador é obrigatório.");

            RuleFor(x => x.GroupId)
                .NotEmpty().WithMessage("O ID do grupo é obrigatório.");

            RuleFor(x => x.InstitutionId)
                .NotEmpty().WithMessage("O ID da instituição é obrigatório.");
        }
    }
}
