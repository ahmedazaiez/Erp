using Erp.Shared;

namespace Erp.Clients.Domain.Entities;

public class Client : BaseEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Email { get; set; }
    public string? Phone { get; set; }
}
