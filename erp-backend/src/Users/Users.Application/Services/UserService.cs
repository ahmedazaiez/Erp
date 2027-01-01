using Erp.Users.Application.Dtos;
using Erp.Users.Application.Enums;
using Erp.Users.Application.Interfaces;
using Erp.Users.Application.Mappers;
using Erp.Users.Domain;
using Erp.Users.Domain.Entities;

namespace Erp.Users.Application.Services;

/// <summary>Keycloak owns authentication; the users database mirrors every profile
/// so the ERP has a queryable, persisted user record. Writes go to Keycloak first,
/// then to the database, so a Keycloak rejection never leaves a ghost row.</summary>
public sealed class UserService(
    IKeycloakAdminClient keycloak,
    IUserRepository repository,
    IUnitOfWork unitOfWork) : IUserService
{
    public async Task<List<UserDto>> ListAsync(CancellationToken ct) =>
        (await repository.ListAsync(ct)).Select(u => u.ToDto()).ToList();

    public async Task<UserDto?> GetAsync(Guid id, CancellationToken ct) =>
        (await repository.FindAsync(id.ToString(), ct))?.ToDto();

    public async Task<(CreatedUserDto? User, string? Error, UserCreateOutcome Outcome)> CreateAsync(
        UserInput input, CancellationToken ct)
    {
        if (!Roles.Assignable.Contains(input.Role))
            return (null, $"Role must be one of: {string.Join(", ", Roles.Assignable)}", UserCreateOutcome.InvalidRole);

        // Read the role first, so a failure here does not leave a user without a role.
        var role = await keycloak.GetRoleAsync(input.Role, ct);

        var (id, outcome) = await keycloak.CreateUserAsync(input.ToNewUser(), ct);
        if (outcome == UserCreateOutcome.Duplicate)
            return (null, "Username or email already exists.", outcome);
        if (outcome == UserCreateOutcome.Rejected)
            return (null, "Keycloak rejected the user data.", outcome);

        await keycloak.AssignRoleAsync(id!, role, ct);

        repository.Add(new User
        {
            Id = id!,
            Username = input.Username,
            Email = input.Email,
            FirstName = input.FirstName,
            LastName = input.LastName,
            Enabled = true,
            Role = input.Role
        });
        await unitOfWork.SaveChangesAsync(ct);

        return (new CreatedUserDto(id!, input.Username, input.Role), null, UserCreateOutcome.Created);
    }

    public async Task<(UserDto? User, string? Error, UserUpdateOutcome Outcome)> UpdateAsync(
        Guid id, UserUpdateInput input, CancellationToken ct)
    {
        if (!Roles.Assignable.Contains(input.Role))
            return (null, $"Role must be one of: {string.Join(", ", Roles.Assignable)}", UserUpdateOutcome.InvalidRole);
        if (await repository.FindAsync(id.ToString(), ct) is not { } user)
            return (null, null, UserUpdateOutcome.NotFound);

        var role = await keycloak.GetRoleAsync(input.Role, ct);
        var outcome = await keycloak.UpdateUserAsync(id.ToString(), input.Email, input.FirstName, input.LastName, input.Enabled, ct);
        if (outcome == UserUpdateOutcome.Duplicate)
            return (null, "Email already exists.", outcome);
        if (outcome != UserUpdateOutcome.Updated)
            return (null, "Keycloak rejected the user data.", outcome);

        if (!string.IsNullOrWhiteSpace(input.Password))
            await keycloak.ResetPasswordAsync(id.ToString(), input.Password, ct);
        await keycloak.ReplaceRoleAsync(id.ToString(), role, ct);

        (user.Email, user.FirstName, user.LastName, user.Enabled, user.Role) =
            (input.Email, input.FirstName, input.LastName, input.Enabled, input.Role);
        await unitOfWork.SaveChangesAsync(ct);
        return (user.ToDto(), null, UserUpdateOutcome.Updated);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct)
    {
        if (!await keycloak.SetEnabledAsync(id.ToString(), false, ct)) return false;

        if (await repository.FindAsync(id.ToString(), ct) is { } user)
        {
            user.Enabled = false;
            repository.SoftDelete(user);
            await unitOfWork.SaveChangesAsync(ct);
        }
        return true;
    }

    public async Task<bool> DisableAsync(Guid id, CancellationToken ct)
    {
        if (!await keycloak.SetEnabledAsync(id.ToString(), false, ct)) return false;

        if (await repository.FindAsync(id.ToString(), ct) is { } user)
        {
            user.Enabled = false;
            await unitOfWork.SaveChangesAsync(ct);
        }
        return true;
    }
}