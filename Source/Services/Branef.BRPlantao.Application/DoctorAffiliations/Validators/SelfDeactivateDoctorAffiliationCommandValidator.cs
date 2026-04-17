using Branef.BRPlantao.Application.DoctorAffiliations.CommandHandlers;
using FluentValidation;

namespace Branef.BRPlantao.Application.DoctorAffiliations.Validators
{
    public class SelfDeactivateDoctorAffiliationCommandValidator : AbstractValidator<SelfDeactivateDoctorAffiliationCommand>
    {
        public SelfDeactivateDoctorAffiliationCommandValidator()
        {
            RuleFor(x => x.AutenticatorId)
                .NotEmpty().WithMessage("O ID do autenticador é obrigatório.");

            RuleFor(x => x.InstitutionId)
                .NotEmpty().WithMessage("O ID da instituição é obrigatório.");
        }
    }
}
