using Microsoft.EntityFrameworkCore;
using ProductAPI.Application.Interfaces;
using ProductAPI.Domain.Entities;
using ProductAPI.Infrastructure.Persistence;

namespace ProductAPI.Infrastructure.Repositories;

/// <summary>Product repository with eager-loaded Items.</summary>
public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(AppDbContext db) : base(db) { }

    public async Task<Product?> GetByIdWithItemsAsync(int id, CancellationToken ct = default)
        => await _db.Products
            .Include(p => p.Items)
            .FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPagedWithItemsAsync(
        int pageNumber, int pageSize, CancellationToken ct = default)
    {
        var query = _db.Products.AsNoTracking().Include(p => p.Items);
        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(p => p.CreatedOn)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items, total);
    }
}

/// <summary>Item repository.</summary>
public class ItemRepository : Repository<Item>, IItemRepository
{
    public ItemRepository(AppDbContext db) : base(db) { }
}
