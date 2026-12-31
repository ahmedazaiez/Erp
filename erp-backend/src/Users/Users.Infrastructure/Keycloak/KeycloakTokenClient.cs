using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Erp.Users.Application.Dtos;
using Erp.Users.Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Erp.Users.Infrastructure.Keycloak;

/// <summary>Password / refresh grants against the public "erp-web" client.
/// The SPA posts credentials to our own API instead of redirecting to Keycloak.</summary>
public sealed class KeycloakTokenClient(IConfiguration config) : IKeycloakTokenClient
{
    private static readonly HttpClient Http = new();

    private string TokenEndpoint => $"{config["Auth:Authority"]!.TrimEnd('/')}/protocol/openid-connect/token";
    private string LogoutEndpoint => $"{config["Auth:Authority"]!.TrimEnd('/')}/protocol/openid-connect/logout";
    private string ClientId => config["Auth:WebClientId"] ?? "erp-web";

    public async Task<(TokenDto? Tokens, string? Error)> LoginAsync(string username, string password, CancellationToken ct)
    {
        var response = await Http.PostAsync(TokenEndpoint, new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["grant_type"] = "password",
            ["client_id"] = ClientId,
            ["scope"] = "openid profile email",
            ["username"] = username,
            ["password"] = password
        }), ct);
        return await ReadTokensAsync(response, ct);
    }

    public async Task<(TokenDto? Tokens, string? Error)> RefreshAsync(string refreshToken, CancellationToken ct)
    {
        var response = await Http.PostAsync(TokenEndpoint, new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["grant_type"] = "refresh_token",
            ["client_id"] = ClientId,
            ["refresh_token"] = refreshToken
        }), ct);
        return await ReadTokensAsync(response, ct);
    }

    public async Task LogoutAsync(string refreshToken, CancellationToken ct)
    {
        var response = await Http.PostAsync(LogoutEndpoint, new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["client_id"] = ClientId,
            ["refresh_token"] = refreshToken
        }), ct);
        // An already-expired token is still a successful logout.
        if (response.StatusCode is not (HttpStatusCode.NoContent or HttpStatusCode.BadRequest))
            response.EnsureSuccessStatusCode();
    }

    private static async Task<(TokenDto? Tokens, string? Error)> ReadTokensAsync(HttpResponseMessage response, CancellationToken ct)
    {
        if (response.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.Unauthorized)
            return (null, "Invalid username or password.");
        response.EnsureSuccessStatusCode();

        var body = (await response.Content.ReadFromJsonAsync<KeycloakTokenResponse>(ct))!;
        return (new TokenDto(body.AccessToken, body.RefreshToken, body.ExpiresIn, body.RefreshExpiresIn), null);
    }

    private sealed record KeycloakTokenResponse(
        [property: JsonPropertyName("access_token")] string AccessToken,
        [property: JsonPropertyName("refresh_token")] string RefreshToken,
        [property: JsonPropertyName("expires_in")] int ExpiresIn,
        [property: JsonPropertyName("refresh_expires_in")] int RefreshExpiresIn);
}