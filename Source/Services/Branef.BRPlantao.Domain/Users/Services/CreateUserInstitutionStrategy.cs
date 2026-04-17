using Branef.BRPlantao.Domain.Users.DTOs;
using Branef.BRPlantao.Domain.Users.Enums;

namespace Branef.BRPlantao.Domain.Users.Services;

public interface ICreateUserInstitutionStrategy : ICreateUserStrategy;

public class CreateUserInstitutionStrategy : ICreateUserInstitutionStrategy
{
    public User Create(CreateUserDTO createUserDTO, UserTypeEnum type, string keycloakUserId)
    {
        var user = new UserInstitution(
                    createUserDTO.Name,
                    createUserDTO.Email,
                    type,
                    createUserDTO.Phone,
                    createUserDTO.CPF,
                    keycloakUserId);

        return user;
    }
}