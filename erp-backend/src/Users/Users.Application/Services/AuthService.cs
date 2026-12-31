using Erp.Users.Application.Dtos;
using Erp.Users.Application.Interfaces;

namespace Erp.Users.Application.Services;

public sealed class AuthService(IKeycloakTokenClient tokens) : IAuthService
{
    public Task<(TokenDto? Tokens, string? Error)> LoginAsync(LoginInput input, CancellationToken ct) =>
        string.IsNullOrWhiteSpace(input.Username) || string.IsNullOrWhiteSpace(input.Password)
            ? Task.FromResult<(TokenDto?, string?)>((null, "Username and password are required."))
            : tokens.LoginAsync(input.Username, input.Password, ct);

    public Task<(TokenDto? Tokens, string? Error)> RefreshAsync(RefreshInput input, CancellationToken ct) =>
        string.IsNullOrWhiteSpace(input.RefreshToken)
            ? Task.FromResult<(TokenDto?, string?)>((null, "Refresh token is required."))
            : tokens.RefreshAsync(input.RefreshToken, ct);

    public Task LogoutAsync(RefreshInput input, CancellationToken ct) =>
        string.IsNullOrWhiteSpace(input.RefreshToken) ? Task.CompletedTask : tokens.LogoutAsync(input.RefreshToken, ct);
}