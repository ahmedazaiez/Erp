namespace Erp.Users.Application.Dtos;

public sealed record LoginInput(string Username, string Password);
public sealed record RefreshInput(string RefreshToken);

public sealed record TokenDto(string AccessToken, string RefreshToken, int ExpiresIn, int RefreshExpiresIn);