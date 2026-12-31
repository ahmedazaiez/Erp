using Erp.Users.Application.Dtos;
using Erp.Users.Application.Enums;
using Erp.Users.Domain.Entities;

namespace Erp.Users.Application.Interfaces;

public interface IKeycloakAdminClient
{
    Task<List<User>> ListUsersAsync(CancellationToken ct);
    Task<UserRoleInfo> GetRoleAsync(string name, CancellationToken ct);
    Task<string?> GetUserRoleAsync(string userId, CancellationToken ct);
    Task<(string? Id, UserCreateOutcome Outcome)> CreateUserAsync(NewUser user, CancellationToken ct);
    Task AssignRoleAsync(string userId, UserRoleInfo role, CancellationToken ct);
    Task ReplaceRoleAsync(string userId, UserRoleInfo role, CancellationToken ct);
    Task<UserUpdateOutcome> UpdateUserAsync(string userId, string email, string firstName, string lastName, bool enabled, CancellationToken ct);
    Task ResetPasswordAsync(string userId, string password, CancellationToken ct);
    Task<bool> SetEnabledAsync(string userId, bool enabled, CancellationToken ct);
    Task<bool> DeleteUserAsync(string userId, CancellationToken ct);
}