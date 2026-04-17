using Branef.BRPlantao.Application.UserDoctors.CommandHandlers;
using Branef.BRPlantao.Domain.Users.Enums;
using FluentValidation;

namespace Branef.BRPlantao.Application.UserDoctors.Validators;

public class UpdateUserDoctorProfessionalRecordValidator : AbstractValidator<UpdateUserDoctorProfessionalRecordCommand>
{
    public UpdateUserDoctorProfessionalRecordValidator()
    {
        //TODO: Mover toda essa lógica pro domínio

        RuleFor(command => command.Id).NotEmpty().WithMessage("Id do usuário obrigatório");
        RuleFor(command => command.Type).NotEmpty().WithMessage("Tipo é obrigatório");

        When((command) => command.Type == ProfessionalRecordTypeEnum.HigherEducation, () =>
        {
            RuleFor(command => command.EducationalInstitution).NotNull().WithMessage("Necessário informar a Instituição de ensino.");
            RuleFor(command => command.YearCompleted).NotNull().WithMessage("Necessário informar o Ano de conclusão.");
        });

        When((command) => command.Type == ProfessionalRecordTypeEnum.Specialization, () =>
        {
            RuleFor(command => command.EducationalInstitution).NotNull().WithMessage("Necessário informar a Instituição de ensino.");
            RuleFor(command => command.IsCompleted).NotNull().WithMessage("Necessário informar se a formação foi concluída ou esta em andamento.");
            RuleFor(command => command.SpecialtyId).NotNull().WithMessage("Necessário informar a Especialidade da formação.");

            When((command) => command.IsCompleted.HasValue && command.IsCompleted.Value, () =>
            {
                RuleFor(command => command.YearCompleted).NotNull().WithMessage("Necessário informar o Ano de conclusão.");
            });

            When((command) => command.IsCompleted.HasValue && !command.IsCompleted.Value, () =>
            {
                RuleFor(command => command.ResidencyPeriod).NotNull().WithMessage("Necessário informar o Período da residência.");
            });
        });

        When((command) => command.Type == ProfessionalRecordTypeEnum.Postgraduate, () =>
        {
            RuleFor(command => command.EducationalInstitution).NotNull().WithMessage("Necessário informar a Instituição de ensino.");
            RuleFor(command => command.IsCompleted).NotNull().WithMessage("Necessário informar se a formação foi concluída ou esta em andamento.");
            RuleFor(command => command.ProfessionalRecordName).NotNull().WithMessage("Necessário informar o nome da formação.");

            When((command) => command.IsCompleted.HasValue && command.IsCompleted.Value, () =>
            {
                RuleFor(command => command.YearCompleted).NotNull().WithMessage("Necessário informar o Ano de conclusão.");
            });
        });

        When((command) => command.Type == ProfessionalRecordTypeEnum.Certifications, () =>
        {
            RuleFor(command => command.EducationalInstitution).NotNull().WithMessage("Necessário informar a Instituição de ensino.");
            RuleFor(command => command.IsCompleted).NotNull().WithMessage("Necessário informar se a formação foi concluída ou esta em andamento.");
            RuleFor(command => command.ProfessionalRecordName).NotNull().WithMessage("Necessário informar o nome da formação.");

            When((command) => command.IsCompleted.HasValue && command.IsCompleted.Value, () =>
            {
                RuleFor(command => command.YearCompleted).NotNull().WithMessage("Necessário informar o Ano de conclusão.");
            });
        });
    }
}