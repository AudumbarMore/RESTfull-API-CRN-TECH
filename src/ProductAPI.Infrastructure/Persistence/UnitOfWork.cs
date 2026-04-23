using ProductAPI.Application.Interfaces;
using ProductAPI.Infrastructure.Persistence;
using ProductAPI.Infrastructure.Repositories;

namespace ProductAPI.Infrastructure.Persistence;

/// <summary>Unit of Work — wraps all repositories under one DbContext transaction.</summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _db;
    private IProductRepository? _products;
    private IItemRepository?    _items;

    public UnitOfWork(AppDbContext db) => _db = db;

    public IProductRepository Products => _products ??= new ProductRepository(_db);
    public IItemRepository    Items    => _items    ??= new ItemRepository(_db);

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        => await _db.SaveChangesAsync(ct);

    public void Dispose() => _db.Dispose();
}
