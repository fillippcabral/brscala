using Branef.BRPlantao.Domain.Users.DTOs;
using Branef.BRPlantao.Domain.Users.Enums;
using Conecti.Common.Exceptions;

namespace Branef.BRPlantao.Domain.Users.Services;

public interface ICreateUserStrategy
{
    User Create(CreateUserDTO createUserDTO, UserTypeEnum type, string keycloakUserId);
}

public interface ICreateUserFactory
{
    User Create(CreateUserDTO createUserDTO, UserTypeEnum type, string keycloakUserId);
}

public class CreateUserFactory(
    ICreateUserDoctorStrategy createUserDoctorStrategy,
    ICreateUserInstitutionStrategy createUserInstitutionStrategy,
    ICreateUserBackofficeStrategy createUserBackofficeStrategy) : ICreateUserFactory
{
    private readonly ICreateUserDoctorStrategy _createUserDoctorStrategy = createUserDoctorStrategy;
    private readonly ICreateUserInstitutionStrategy _createUserInstitutionStrategy = createUserInstitutionStrategy;
    private readonly ICreateUserBackofficeStrategy _createUserBackofficeStrategy = createUserBackofficeStrategy;

    public User Create(CreateUserDTO createUserDTO, UserTypeEnum type, string keycloakUserId)
    {
        var userStrategy = GetStrategy(type);
        var user = userStrategy.Create(createUserDTO, type, keycloakUserId);

        return user;
    }

    private ICreateUserStrategy GetStrategy(UserTypeEnum type)
    {
        return type switch
        {
            UserTypeEnum.BackOffice => _createUserBackofficeStrategy,
            UserTypeEnum.Institution => _createUserInstitutionStrategy,
            UserTypeEnum.Doctor => _createUserDoctorStrategy,
            _ => throw new BusinessException("Create", "Tipo de usuário inválido."),
        };
    }
}