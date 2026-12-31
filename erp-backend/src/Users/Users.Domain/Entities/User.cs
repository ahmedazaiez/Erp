namespace Erp.Users.Domain.Entities;

/// <summary>Application user. Keycloak remains the source of truth for authentication;
/// this entity is mirrored into the users database so the ERP owns a queryable user record.</summary>
public class User
{
    public string Id { get; set; } = "";
    public string Username { get; set; } = "";
    public string? Email { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public bool Enabled { get; set; }
    public string? Role { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}