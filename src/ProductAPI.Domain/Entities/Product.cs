using ProductAPI.Domain.Common;

namespace ProductAPI.Domain.Entities;

/// <summary>
/// Product aggregate root.
/// </summary>
public class Product : BaseAuditableEntity
{
    public string ProductName { get; set; } = string.Empty;

    // Navigation property
    public ICollection<Item> Items { get; set; } = new List<Item>();
}
