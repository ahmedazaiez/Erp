using Erp.Users.Application.Dtos;

namespace Erp.Users.Application.Interfaces;

/// <summary>Obtains user tokens from Keycloak (password grant) so the SPA never redirects to Keycloak.</summary>
public interface IKeycloakTokenClient
{
    Task<(TokenDto? Tokens, string? Error)> LoginAsync(string username, string password, CancellationToken ct);
    Task<(TokenDto? Tokens, string? Error)> RefreshAsync(string refreshToken, CancellationToken ct);
    Task LogoutAsync(string refreshToken, CancellationToken ct);
}