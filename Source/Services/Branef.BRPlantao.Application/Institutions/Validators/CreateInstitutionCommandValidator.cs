using Branef.BRPlantao.Application.Institutions.CommandHandlers;
using Branef.BRPlantao.Application.Institutions.Commands;
using Branef.BRPlantao.Domain.Institutions.Enums;
using FluentValidation;

namespace Branef.BRPlantao.Application.Institutions.Validators;

public class CreateInstitutionCommandValidator : AbstractValidator<CreateInstitutionCommand>
{
    public CreateInstitutionCommandValidator()
    {
        RuleFor(command => command.Name)
            .NotNull()
            .WithMessage("Necessário informar o nome da instituição.");

        ValidateManagementTypeSpecificRules();

        When(command => command.Responsible != null, () =>
        {
            RuleFor(command => command.Responsible!.Name)
                .NotEmpty()
                .WithMessage("O nome do responsável é obrigatório.");

            RuleFor(command => command.Responsible!.Email)
                .NotEmpty()
                .WithMessage("O e-mail do responsável é obrigatório.");

            RuleFor(command => command.Responsible!.Phone)
                .NotEmpty()
                .WithMessage("O telefone do responsável é obrigatório.");
        });
    }

    private void ValidateManagementTypeSpecificRules()
    {
        When(command => command.ManagementType == ManagementTypeEnum.Head, () =>
        {
            ValidateCNPJ();
            ValidateResponsibleRequired();
            ValidateAddressWithStateAndCity("Estado e Cidade devem ser informados.");
        });

        When(command => command.ManagementType == ManagementTypeEnum.Private, () =>
        {
            ValidateCNPJ();
            ValidateResponsibleRequired();
            ValidateAddressWithStateAndCity("Estado e Cidade devem ser informados.");
        });

        When(command => command.ManagementType == ManagementTypeEnum.Public, () =>
        {
            ValidateResponsibleRequired();

            RuleFor(command => command.Address)
            .NotNull()
            .WithMessage("Endereço deve ser informado para instituições públicas.");

            When(command => command.Address != null, () =>
            {
                RuleFor(command => command.Address!.StateId)
                    .NotNull()
                    .WithMessage("Estado obrigatório.");

                RuleFor(command => command.Address!.CityId)
                    .NotNull()
                    .WithMessage("Cidade obrigatória.");

                RuleFor(command => command.Address!.Zipcode)
                    .NotEmpty()
                    .WithMessage("O CEP é obrigatório.");

                RuleFor(command => command.Address!.Street)
                    .NotEmpty()
                    .WithMessage("A rua é obrigatória.");

                RuleFor(command => command.Address!.Neighborhood)
                    .NotEmpty()
                    .WithMessage("O bairro é obrigatório.");

                RuleFor(command => command.Address!.Number)
                    .GreaterThan(0)
                    .WithMessage("O número do endereço deve ser maior que zero.");
            });
        });

        When(command => command.ManagementType == ManagementTypeEnum.Unit, () =>
        {
            RuleFor(command => command.ParentInstitutionId)
                .NotNull()
                .WithMessage("Necessário informar a instituição gestora.");

            ValidateCNPJ();
        });
    }
    private void ValidateCNPJ()
    {
        RuleFor(command => command.CNPJ)
            .NotNull()
            .WithMessage("Necessário informar CNPJ da instituição.");
    }

    private void ValidateResponsibleRequired()
    {
        RuleFor(command => command.Responsible)
            .NotNull()
            .WithMessage("Necessário informar a pessoa responsável pela instituição.");
    }

    private void ValidateAddressWithStateAndCity(string addressRequiredMessage)
    {
        RuleFor(command => command.Address)
            .NotNull()
            .WithMessage(addressRequiredMessage);

        When(command => command.Address != null, () =>
        {
            RuleFor(command => command.Address!.StateId)
                .NotNull()
                .WithMessage("Estado obrigatório.");

            RuleFor(command => command.Address!.CityId)
                .NotNull()
                .WithMessage("Cidade obrigatória.");
        });
    }
}
