using Erp.Users.Application.Dtos;
using Erp.Users.Domain.Entities;

namespace Erp.Users.Application.Mappers;

public static class UserMapper
{
    public static UserDto ToDto(this User user) =>
        new(user.Id, user.Username, user.Email, user.FirstName, user.LastName, user.Enabled, user.Role, user.CreatedAt);

    public static NewUser ToNewUser(this UserInput input) =>
        new(input.Username, input.Email, input.FirstName, input.LastName, input.Password);
}