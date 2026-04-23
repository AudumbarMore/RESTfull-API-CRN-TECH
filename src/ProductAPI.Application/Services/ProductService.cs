using AutoMapper;
using Microsoft.Extensions.Logging;
using ProductAPI.Application.Common;
using ProductAPI.Application.DTOs;
using ProductAPI.Application.Interfaces;
using ProductAPI.Domain.Entities;
using ProductAPI.Domain.Exceptions;

namespace ProductAPI.Application.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<ProductService> _logger;

    public ProductService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<ProductService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper     = mapper;
        _logger     = logger;
    }

    public async Task<PaginatedList<ProductDto>> GetAllAsync(PaginationParams pagination, CancellationToken ct = default)
    {
        _logger.LogInformation("Fetching products - Page {Page}, Size {Size}", pagination.PageNumber, pagination.PageSize);

        var (items, totalCount) = await _unitOfWork.Products
            .GetPagedWithItemsAsync(pagination.PageNumber, pagination.PageSize, ct);

        var dtos = items.Select(p => _mapper.Map<ProductDto>(p)).ToList();
        return new PaginatedList<ProductDto>(dtos, totalCount, pagination.PageNumber, pagination.PageSize);
    }

    public async Task<ProductDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        _logger.LogInformation("Fetching product with Id {Id}", id);

        var product = await _unitOfWork.Products.GetByIdWithItemsAsync(id, ct)
            ?? throw new NotFoundException(nameof(Product), id);

        return _mapper.Map<ProductDto>(product);
    }

    public async Task<ProductDto> CreateAsync(CreateProductRequest request, string createdBy, CancellationToken ct = default)
    {
        _logger.LogInformation("Creating product '{Name}' by {User}", request.ProductName, createdBy);

        var product = _mapper.Map<Product>(request);
        product.CreatedBy = createdBy;
        product.CreatedOn = DateTime.UtcNow;

        // Ensure FK is set on each item after product is tracked
        await _unitOfWork.Products.AddAsync(product, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Product created with Id {Id}", product.Id);
        return _mapper.Map<ProductDto>(product);
    }

    public async Task<ProductDto> UpdateAsync(int id, UpdateProductRequest request, string modifiedBy, CancellationToken ct = default)
    {
        _logger.LogInformation("Updating product {Id} by {User}", id, modifiedBy);

        var product = await _unitOfWork.Products.GetByIdWithItemsAsync(id, ct)
            ?? throw new NotFoundException(nameof(Product), id);

        product.ProductName = request.ProductName;
        product.ModifiedBy  = modifiedBy;
        product.ModifiedOn  = DateTime.UtcNow;

        _unitOfWork.Products.Update(product);
        await _unitOfWork.SaveChangesAsync(ct);

        return _mapper.Map<ProductDto>(product);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        _logger.LogInformation("Deleting product {Id}", id);

        var product = await _unitOfWork.Products.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(Product), id);

        _unitOfWork.Products.Delete(product);
        await _unitOfWork.SaveChangesAsync(ct);
    }
}
