using Branef.BRPlantao.Application.DoctorAffiliations.CommandHandlers;
using FluentValidation;

namespace Branef.BRPlantao.Application.DoctorAffiliations.Validators
{
    public class UpdateInstitutionDoctorAffiliationActiveStatusCommandValidator
        : AbstractValidator<UpdateDoctorAffiliationActiveStatusCommand>
    {
        public UpdateInstitutionDoctorAffiliationActiveStatusCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Id é obrigatório.");

            RuleFor(x => x.InstitutionId)
                .NotEmpty().WithMessage("InstitutionId é obrigatório.");
        }
    }
}
