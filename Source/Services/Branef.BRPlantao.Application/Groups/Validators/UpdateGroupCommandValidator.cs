using Branef.BRPlantao.Application.Groups.CommandHandlers;
using Branef.BRPlantao.Domain.Institutions.Enums;
using Branef.BRPlantao.SharedKernel.Utils.Extensions;
using FluentValidation;

namespace Branef.BRPlantao.Application.Groups.Validators
{
    public class UpdateGroupCommandValidator : AbstractValidator<UpdateGroupCommand>
    {
        public UpdateGroupCommandValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(command => command.InstitutionId)
                .NotEmpty()
                .WithMessage("InstitutionId é obrigatório.");
            RuleFor(command => command.Id)
                .NotEmpty()
                .WithMessage("GroupId é obrigatório.");
            RuleFor(x => x.Name).NotEmpty();
            When(x => x.Type == GroupTypeEnum.Specialist, () =>
            {
                RuleFor(x => x.SpecialtyId)
                    .NotNull()
                    .WithMessage("Especialidade é obrigatória para grupos do tipo Especialista.");
            });
            When(x => x.Type == GroupTypeEnum.Generalist, () =>
            {
                RuleFor(x => x.SpecialtyId)
                    .Must(id => id == null)
                    .WithMessage("Grupos do tipo Generalista não devem possuir especialidade.");
            });
            RuleFor(x => x.Type)
                .IsInEnum()
                .WithMessage("Tipo de grupo inválido.");
            RuleFor(x => x.DoctorAffiliationIds)
                .Must(ids => ids.HasNoDuplicates())
                .WithMessage("Lista de médicos contém duplicados.")
                .Must(ids => ids.HasNoEmpty())
                .WithMessage("A lista de médicos contém IDs inválidos.");
            RuleFor(x => x.Description)
                .MaximumLength(300)
                .WithMessage("Descrição deve ter no máximo 300 caracteres.");
        }
    }
}
