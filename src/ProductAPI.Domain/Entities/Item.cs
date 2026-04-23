namespace ProductAPI.Domain.Entities;

/// <summary>
/// Item entity belonging to a Product.
/// </summary>
public class Item
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }

    // Navigation property
    public Product Product { get; set; } = null!;
}
