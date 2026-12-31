using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.Shared;

public static class ServiceClientSetup
{
    /// <summary>Typed HttpClient that authenticates as this service (client credentials).</summary>
    public static IHttpClientBuilder AddServiceClient(
        this WebApplicationBuilder builder, string name, string baseUrl)
    {
        builder.Services.AddSingleton<ServiceTokenCache>();
        builder.Services.AddTransient<ServiceTokenHandler>();
        return builder.Services
            .AddHttpClient(name, c => c.BaseAddress = new Uri(baseUrl))
            .AddHttpMessageHandler<ServiceTokenHandler>();
    }
}

public sealed class ServiceTokenCache(IConfiguration config)
{
    private static readonly HttpClient Http = new();
    private readonly SemaphoreSlim _lock = new(1, 1);
    private string? _token;
    private DateTime _expiresAt;

    public async Task<string> GetAsync(CancellationToken ct)
    {
        await _lock.WaitAsync(ct);
        try
        {
            if (_token is not null && DateTime.UtcNow < _expiresAt) return _token;

            var response = await Http.PostAsync(
                $"{config["Auth:Authority"]}/protocol/openid-connect/token",
                new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["grant_type"] = "client_credentials",
                    ["client_id"] = config["ServiceAuth:ClientId"]!,
                    ["client_secret"] = config["ServiceAuth:ClientSecret"]!
                }), ct);
            response.EnsureSuccessStatusCode();

            var body = (await response.Content.ReadFromJsonAsync<TokenResponse>(ct))!;
            _token = body.AccessToken;
            _expiresAt = DateTime.UtcNow.AddSeconds(body.ExpiresIn - 30);
            return _token;
        }
        finally { _lock.Release(); }
    }

    private sealed record TokenResponse(
        [property: JsonPropertyName("access_token")] string AccessToken,
        [property: JsonPropertyName("expires_in")] int ExpiresIn);
}

public sealed class ServiceTokenHandler(ServiceTokenCache cache) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken ct)
    {
        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", await cache.GetAsync(ct));
        return await base.SendAsync(request, ct);
    }
}
