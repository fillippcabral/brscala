using Branef.BRPlantao.Domain.Users.DTOs;
using Branef.BRPlantao.Domain.Users.Enums;

namespace Branef.BRPlantao.Domain.Users.Services;

public interface ICreateUserBackofficeStrategy : ICreateUserStrategy;

public class CreateUserBackofficeStrategy : ICreateUserBackofficeStrategy
{
    public User Create(CreateUserDTO createUserDTO, UserTypeEnum type, string keycloakUserId)
    {
        var user = new UserBackoffice(
              createUserDTO.IsAdmin!.Value,
              createUserDTO.Name,
              createUserDTO.Email,
              type,
              createUserDTO.Phone,
              keycloakUserId);

        return user;
    }
}