namespace ProductAPI.Domain.Common;

/// <summary>
/// Base entity with common audit fields.
/// </summary>
public abstract class BaseAuditableEntity
{
    public int Id { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public string? ModifiedBy { get; set; }
    public DateTime? ModifiedOn { get; set; }
}
