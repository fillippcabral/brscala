using Branef.BRPlantao.Application.Groups.CommandHandlers;
using FluentValidation;

namespace Branef.BRPlantao.Application.Groups.Validators
{
    public class RemoveGroupMemberCommandValidator : AbstractValidator<RemoveGroupMemberCommand>
    {
        public RemoveGroupMemberCommandValidator()
        {

            RuleFor(command => command.InstitutionId)
                .NotEmpty()
                .WithMessage("InstitutionId é obrigatório.");

            RuleFor(command => command.Id)
                .NotEmpty()
                .WithMessage("GroupId é obrigatório.");

            RuleFor(command => command.GroupMemberId)
                .NotEmpty()
                .WithMessage("GroupMemberId é obrigatório.");
        }
    }
}