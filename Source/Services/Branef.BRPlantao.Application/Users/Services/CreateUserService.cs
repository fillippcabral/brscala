using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.Domain.Users.DTOs;
using Branef.BRPlantao.Domain.Users.Enums;
using Branef.BRPlantao.Domain.Users.Services;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Common.Exceptions;
using Conecti.Data;

namespace Branef.BRPlantao.Application.Users.Services;

public interface ICreateUserService
{
    Task<User> CreateUserAsync(CreateUserDTO createUserDTO, UserTypeEnum userType);
}

public class CreateUserService(
    IUserRepository userRepository,
    IUnitOfWorkFactory unitOfWorkFactory,
    ICreateUserFactory createUserFactory,
    ICreateKeycloakUserService createKeycloakUserService,
    ISendFirstAccessEmailService sendFirstAccessEmailService) : ICreateUserService
{
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;
    private readonly ICreateUserFactory _createUserFactory = createUserFactory;
    private readonly ICreateKeycloakUserService _createKeycloakUserService = createKeycloakUserService;
    private readonly ISendFirstAccessEmailService _sendFirstAccessEmailService = sendFirstAccessEmailService;

    public async Task<User> CreateUserAsync(CreateUserDTO createUserDTO, UserTypeEnum userType)
    {
        await ValidateApplicationUser(userType, createUserDTO.Email, createUserDTO.CPF, createUserDTO.Password);

        if (userType == UserTypeEnum.Doctor)
        {
            if (string.IsNullOrEmpty(createUserDTO.Password))
                throw new BusinessException("CreateUser", "Senha obrigatória.");

            if (!PasswordUtils.IsValid(createUserDTO.Password))
                throw new BusinessException("CreateUser", $"Para sua segurança, crie uma senha com, no mínimo, {PasswordUtils.MinLength} caracteres, pelo menos uma letra maiúscula, uma letra minúscula, um numeral e um caractere especial.");
        }
        else
        {
            createUserDTO.Password = PasswordGenerator.Generate(11);
        }

        var keycloakUserId = await _createKeycloakUserService.CreateKeycloakUser(
            createUserDTO.Name,
            createUserDTO.Email,
            createUserDTO.Password,
            userType);

        var user = _createUserFactory.Create(createUserDTO, userType, keycloakUserId);

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);
        await _userRepository.AddAsync(user);
        unitOfWork.Complete();

        await _sendFirstAccessEmailService.SendNotification(user.UserType, user.Email, user.Name, user.Id, createUserDTO.Password);
        return user;
    }

    private async Task ValidateApplicationUser(UserTypeEnum userType, string email, string? cpf, string? password)
    {
        var hasUserEmail = await _userRepository.GetUserByEmail(email);

        if (hasUserEmail is not null && hasUserEmail.UserType == userType)
        {
            throw new BusinessException("CreateUser", "Já existe um usuário com este email para esta aplicação.");
        }

        if (!string.IsNullOrEmpty(cpf))
        {
            var hasUserCPF = await _userRepository.GetUserByCPFAsync(cpf);

            if (hasUserCPF is not null && hasUserCPF.UserType == userType)
            {
                throw new BusinessException("CreateUser", "Já existe um usuário com este CPF para esta aplicação.");
            }
        }
    }
}