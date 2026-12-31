namespace Erp.Users.Application.Dtos;

public sealed record UserInput(string Username, string Email, string FirstName, string LastName,
    string Password, string Role);

/// <summary>Password is optional: empty keeps the current one. Username cannot change
/// (Keycloak realm does not allow username edits).</summary>
public sealed record UserUpdateInput(string Email, string FirstName, string LastName,
    string? Password, string Role, bool Enabled);

public sealed record UserDto(string Id, string Username, string? Email, string? FirstName,
    string? LastName, bool Enabled, string? Role, DateTime CreatedAt);
public sealed record CreatedUserDto(string Id, string Username, string Role);
public sealed record NewUser(string Username, string Email, string FirstName, string LastName, string Password);
public sealed record UserRoleInfo(string Id, string Name);