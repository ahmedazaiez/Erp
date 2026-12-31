using System.Net;
using System.Net.Http.Json;
using Erp.Users.Application.Dtos;
using Erp.Users.Application.Enums;
using Erp.Users.Application.Interfaces;
using Erp.Users.Domain;
using Erp.Users.Domain.Entities;

namespace Erp.Users.Infrastructure.Keycloak;

public sealed class KeycloakAdminClient(IHttpClientFactory http) : IKeycloakAdminClient
{
    public async Task<List<User>> ListUsersAsync(CancellationToken ct) =>
        await http.CreateClient("keycloak").GetFromJsonAsync<List<User>>("users?max=100", ct) ?? [];

    public async Task<UserRoleInfo> GetRoleAsync(string name, CancellationToken ct)
    {
        var role = await http.CreateClient("keycloak").GetFromJsonAsync<KeycloakRole>($"roles/{name}", ct);
        return new UserRoleInfo(role!.Id, role.Name);
    }

    public async Task<string?> GetUserRoleAsync(string userId, CancellationToken ct)
    {
        var roles = await http.CreateClient("keycloak")
            .GetFromJsonAsync<List<KeycloakRole>>($"users/{userId}/role-mappings/realm", ct) ?? [];
        return roles.FirstOrDefault(r => Roles.Assignable.Contains(r.Name))?.Name;
    }

    public async Task<(string? Id, UserCreateOutcome Outcome)> CreateUserAsync(NewUser user, CancellationToken ct)
    {
        var created = await http.CreateClient("keycloak").PostAsJsonAsync("users", new
        {
            username = user.Username,
            email = user.Email,
            firstName = user.FirstName,
            lastName = user.LastName,
            enabled = true,
            credentials = new[] { new { type = "password", value = user.Password, temporary = false } }
        }, ct);
        if (created.StatusCode == HttpStatusCode.Conflict) return (null, UserCreateOutcome.Duplicate);
        if (created.StatusCode == HttpStatusCode.BadRequest) return (null, UserCreateOutcome.Rejected);
        created.EnsureSuccessStatusCode();

        return (created.Headers.Location!.Segments[^1], UserCreateOutcome.Created);
    }

    public async Task AssignRoleAsync(string userId, UserRoleInfo role, CancellationToken ct)
    {
        var assigned = await http.CreateClient("keycloak")
            .PostAsJsonAsync($"users/{userId}/role-mappings/realm",
                new[] { new { id = role.Id, name = role.Name } }, ct);
        assigned.EnsureSuccessStatusCode();
    }

    public async Task ReplaceRoleAsync(string userId, UserRoleInfo role, CancellationToken ct)
    {
        var client = http.CreateClient("keycloak");
        var current = await client.GetFromJsonAsync<List<KeycloakRole>>($"users/{userId}/role-mappings/realm", ct) ?? [];
        var removable = current.Where(r => Roles.Assignable.Contains(r.Name) && r.Name != role.Name)
            .Select(r => new { id = r.Id, name = r.Name }).ToList();
        if (removable.Count > 0)
        {
            var request = new HttpRequestMessage(HttpMethod.Delete, $"users/{userId}/role-mappings/realm")
            {
                Content = JsonContent.Create(removable)
            };
            var removed = await client.SendAsync(request, ct);
            removed.EnsureSuccessStatusCode();
        }
        if (current.All(r => r.Name != role.Name))
            await AssignRoleAsync(userId, role, ct);
    }

    public async Task<UserUpdateOutcome> UpdateUserAsync(
        string userId, string email, string firstName, string lastName, bool enabled, CancellationToken ct)
    {
        var response = await http.CreateClient("keycloak").PutAsJsonAsync($"users/{userId}",
            new { email, firstName, lastName, enabled }, ct);
        return response.StatusCode switch
        {
            HttpStatusCode.NoContent => UserUpdateOutcome.Updated,
            HttpStatusCode.NotFound => UserUpdateOutcome.NotFound,
            HttpStatusCode.Conflict => UserUpdateOutcome.Duplicate,
            _ => UserUpdateOutcome.Rejected
        };
    }

    public async Task ResetPasswordAsync(string userId, string password, CancellationToken ct)
    {
        var response = await http.CreateClient("keycloak").PutAsJsonAsync($"users/{userId}/reset-password",
            new { type = "password", value = password, temporary = false }, ct);
        response.EnsureSuccessStatusCode();
    }

    public async Task<bool> SetEnabledAsync(string userId, bool enabled, CancellationToken ct)
    {
        var response = await http.CreateClient("keycloak").PutAsJsonAsync($"users/{userId}", new { enabled }, ct);
        if (response.StatusCode == HttpStatusCode.NotFound) return false;
        response.EnsureSuccessStatusCode();
        return true;
    }

    public async Task<bool> DeleteUserAsync(string userId, CancellationToken ct)
    {
        var response = await http.CreateClient("keycloak").DeleteAsync($"users/{userId}", ct);
        if (response.StatusCode == HttpStatusCode.NotFound) return false;
        response.EnsureSuccessStatusCode();
        return true;
    }

    private sealed record KeycloakRole(string Id, string Name);
}