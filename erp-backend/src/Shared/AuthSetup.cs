using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.Shared;

public static class AuthSetup
{
    /// <summary>Validates Keycloak JWTs and exposes realm roles to [Authorize] / RequireRole.</summary>
    public static WebApplicationBuilder AddErpAuth(this WebApplicationBuilder builder)
    {
        var auth = builder.Configuration.GetSection("Auth");

        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(o =>
            {
                // Authority: internal Docker URL. Issuer: public URL written in the token.
                o.Authority = auth["Authority"];
                o.RequireHttpsMetadata = false; // development only
                o.MapInboundClaims = false;
                o.TokenValidationParameters.ValidIssuer = auth["Issuer"];
                o.TokenValidationParameters.ValidAudience = "erp-api";
                o.TokenValidationParameters.RoleClaimType = "roles";
                o.TokenValidationParameters.NameClaimType = "preferred_username";
                o.Events = new JwtBearerEvents
                {
                    OnTokenValidated = ctx =>
                    {
                        // Keycloak nests roles: { "realm_access": { "roles": [...] } }
                        var raw = ctx.Principal?.FindFirst("realm_access")?.Value;
                        if (raw is null || ctx.Principal?.Identity is not ClaimsIdentity id)
                            return Task.CompletedTask;

                        using var doc = JsonDocument.Parse(raw);
                        if (doc.RootElement.TryGetProperty("roles", out var roles))
                            foreach (var role in roles.EnumerateArray())
                                id.AddClaim(new Claim("roles", role.GetString()!));

                        return Task.CompletedTask;
                    }
                };
            });

        builder.Services.AddAuthorization();
        return builder;
    }
}
