using Erp.Users.Application.Dtos;

namespace Erp.Users.Application.Interfaces;

public interface IAuthService
{
    Task<(TokenDto? Tokens, string? Error)> LoginAsync(LoginInput input, CancellationToken ct);
    Task<(TokenDto? Tokens, string? Error)> RefreshAsync(RefreshInput input, CancellationToken ct);
    Task LogoutAsync(RefreshInput input, CancellationToken ct);
}