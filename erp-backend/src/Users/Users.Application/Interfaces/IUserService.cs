using Erp.Users.Application.Dtos;
using Erp.Users.Application.Enums;

namespace Erp.Users.Application.Interfaces;

public interface IUserService
{
    Task<List<UserDto>> ListAsync(CancellationToken ct);
    Task<UserDto?> GetAsync(Guid id, CancellationToken ct);
    Task<(CreatedUserDto? User, string? Error, UserCreateOutcome Outcome)> CreateAsync(UserInput input, CancellationToken ct);
    Task<(UserDto? User, string? Error, UserUpdateOutcome Outcome)> UpdateAsync(Guid id, UserUpdateInput input, CancellationToken ct);
    Task<bool> DeleteAsync(Guid id, CancellationToken ct);
    Task<bool> DisableAsync(Guid id, CancellationToken ct);
}