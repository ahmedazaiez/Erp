namespace Erp.Shared;

public abstract class BaseEntity
{
    public string CreatorId { get; set; } = "system";
    public string UpdatorId { get; set; } = "system";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
}
