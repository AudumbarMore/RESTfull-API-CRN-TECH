using ProductAPI.Domain.Entities;

namespace ProductAPI.Application.Interfaces;

/// <summary>Generic repository contract.</summary>
public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default);
    Task<(IReadOnlyList<T> Items, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize, CancellationToken ct = default);
    Task AddAsync(T entity, CancellationToken ct = default);
    void Update(T entity);
    void Delete(T entity);
}

/// <summary>Product-specific repository with eager loading.</summary>
public interface IProductRepository : IRepository<Product>
{
    Task<Product?> GetByIdWithItemsAsync(int id, CancellationToken ct = default);
    Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPagedWithItemsAsync(int pageNumber, int pageSize, CancellationToken ct = default);
}

/// <summary>Item-specific repository.</summary>
public interface IItemRepository : IRepository<Item> { }
