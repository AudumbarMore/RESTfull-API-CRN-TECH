namespace ProductAPI.Application.Interfaces;

/// <summary>Unit of Work contract — commits all repo changes in one transaction.</summary>
public interface IUnitOfWork : IDisposable
{
    IProductRepository Products { get; }
    IItemRepository Items { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
