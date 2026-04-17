using Branef.BRPlantao.Application.Institutions.Commands;
using Branef.BRPlantao.Application.Institutions.Services;
using Branef.BRPlantao.Application.Users.Services;
using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.Domain.Institutions.Enums;
using Branef.BRPlantao.Domain.Institutions.Services;
using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.Domain.Users.DTOs;
using Branef.BRPlantao.Domain.Users.Enums;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Commands;
using Conecti.Data;
using Mapster;

namespace Branef.BRPlantao.Application.Institutions.CommandHandlers;

public class CreateInstitutionCommandHandler(
    IInstitutionRepository institutionRepository,
    IUnitOfWorkFactory unitOfWorkFactory,
    ICreateUserService createUserService,
    ICreateInstitutionFactory createInstitutionFactory,
    IValidateCNPJService validateCNPJService,
    IUserRepository userRepository) : ICommandHandler<CreateInstitutionCommand>
{
    private readonly IInstitutionRepository _institutionRepository = institutionRepository;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;
    private readonly ICreateUserService _createUserService = createUserService;
    private readonly ICreateInstitutionFactory _createInstitutionFactory = createInstitutionFactory;
    private readonly IValidateCNPJService _validateCNPJService = validateCNPJService;
    private readonly IUserRepository _userRepository = userRepository;

    public async Task HandleAsync(CreateInstitutionCommand command)
    {
        await _validateCNPJService.ValidateCNPJNotExistsAsync(command.CNPJ);

        var institution = await CreateInstitution(command);

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);
        await _institutionRepository.AddAsync(institution);

        if (command.ManagementType is not ManagementTypeEnum.Unit && command.Responsible is not null)
        {
            await AddResponsible(institution, command);
        }

        unitOfWork.Complete();
        command.SetIdLog(institution.Id);
    }

    private async Task AddResponsible(Institution institution, CreateInstitutionCommand command)
    {
        if (command.Responsible is null)
            return;

        var cpf = command.Responsible.CPF?.ReturnOnlyNumbers();
        var phone = command.Responsible.Phone?.ReturnOnlyNumbers();

        await ValidateCPFNotExistsAsync(cpf);

        var createUserDTO = new CreateUserDTO
        {
            Name = command.Responsible.Name,
            Email = command.Responsible.Email,
            Phone = phone,
            IsResponsible = true,
            InstitutionId = institution.Id,
            CPF = cpf,
        };

        var userInstitution = await _createUserService.CreateUserAsync(createUserDTO, UserTypeEnum.Institution);

        var responsible = CreateResponsible(institution.Id, userInstitution.Id);
        institution.AddMember(responsible);

        await _institutionRepository.UpdateAsync(institution);
    }

    private async Task<Institution> CreateInstitution(CreateInstitutionCommand command)
    {
        var createInstitutionDto = command.Adapt<CreateInstitutionDTO>();
        return await _createInstitutionFactory.Create(createInstitutionDto);
    }

    private static Member CreateResponsible(Guid institutionId, string userInstitutionId)
        => new(institutionId, userInstitutionId, true);

    private async Task ValidateCPFNotExistsAsync(string? cpf)
    {
        if (string.IsNullOrWhiteSpace(cpf))
            return;

        var existingUser = await _userRepository.GetUserByCPFAsync(cpf);
        if (existingUser != null)
            throw new BusinessException("CreateInstitution", "CPF já cadastrado no sistema.");
    }
}