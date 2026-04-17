using Branef.BRPlantao.Domain.Users.DTOs;
using Branef.BRPlantao.Domain.Users.Enums;

namespace Branef.BRPlantao.Domain.Users.Services;

public interface ICreateUserDoctorStrategy : ICreateUserStrategy;

public class CreateUserDoctorStrategy : ICreateUserDoctorStrategy
{
    public User Create(CreateUserDTO createUserDTO, UserTypeEnum type, string keycloakUserId)
    {
        var user = new UserDoctor(
                   createUserDTO.CRM!,
                   createUserDTO.StateId!.Value,
                   createUserDTO.CityId!.Value,
                   createUserDTO.Name,
                   createUserDTO.Email,
                   createUserDTO.CPF!,
                   type,
                   createUserDTO.Phone,
                   keycloakUserId);

        return user;
    }
}