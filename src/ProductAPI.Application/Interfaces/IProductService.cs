using ProductAPI.Application.Common;
using ProductAPI.Application.DTOs;

namespace ProductAPI.Application.Interfaces;

/// <summary>Service contract for Product CRUD operations.</summary>
public interface IProductService
{
    Task<PaginatedList<ProductDto>> GetAllAsync(PaginationParams pagination, CancellationToken ct = default);
    Task<ProductDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<ProductDto> CreateAsync(CreateProductRequest request, string createdBy, CancellationToken ct = default);
    Task<ProductDto> UpdateAsync(int id, UpdateProductRequest request, string modifiedBy, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}
