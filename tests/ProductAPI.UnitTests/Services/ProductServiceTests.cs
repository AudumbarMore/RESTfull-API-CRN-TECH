using AutoMapper;
using Microsoft.Extensions.Logging;
using Moq;
using ProductAPI.Application.Common;
using ProductAPI.Application.DTOs;
using ProductAPI.Application.Interfaces;
using ProductAPI.Application.Mappings;
using ProductAPI.Application.Services;
using ProductAPI.Domain.Entities;
using ProductAPI.Domain.Exceptions;

namespace ProductAPI.UnitTests.Services;

public class ProductServiceTests
{
    private readonly Mock<IUnitOfWork> _uowMock;
    private readonly Mock<IProductRepository> _repoMock;
    private readonly IMapper _mapper;
    private readonly Mock<ILogger<ProductService>> _loggerMock;
    private readonly ProductService _sut;

    public ProductServiceTests()
    {
        _uowMock    = new Mock<IUnitOfWork>();
        _repoMock   = new Mock<IProductRepository>();
        _loggerMock = new Mock<ILogger<ProductService>>();

        var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
        _mapper = config.CreateMapper();

        _uowMock.Setup(u => u.Products).Returns(_repoMock.Object);

        _sut = new ProductService(_uowMock.Object, _mapper, _loggerMock.Object);
    }

    // ── GetAllAsync ───────────────────────────────────────────────────────────
    [Fact]
    public async Task GetAllAsync_ReturnsPaginatedList()
    {
        var products = new List<Product>
        {
            new() { Id = 1, ProductName = "Alpha", CreatedBy = "admin", CreatedOn = DateTime.UtcNow, Items = [] },
            new() { Id = 2, ProductName = "Beta",  CreatedBy = "admin", CreatedOn = DateTime.UtcNow, Items = [] }
        };

        _repoMock
            .Setup(r => r.GetPagedWithItemsAsync(1, 10, default))
            .ReturnsAsync((products.AsReadOnly() as IReadOnlyList<Product>, 2));

        var pagination = new PaginationParams { PageNumber = 1, PageSize = 10 };
        var result     = await _sut.GetAllAsync(pagination);

        Assert.Equal(2, result.TotalCount);
        Assert.Equal(2, result.Items.Count);
        Assert.Equal("Alpha", result.Items[0].ProductName);
    }

    // ── GetByIdAsync ──────────────────────────────────────────────────────────
    [Fact]
    public async Task GetByIdAsync_ReturnsProduct_WhenExists()
    {
        var product = new Product { Id = 1, ProductName = "Test", CreatedBy = "admin", CreatedOn = DateTime.UtcNow, Items = [] };

        _repoMock.Setup(r => r.GetByIdWithItemsAsync(1, default)).ReturnsAsync(product);

        var result = await _sut.GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal("Test", result!.ProductName);
    }

    [Fact]
    public async Task GetByIdAsync_ThrowsNotFoundException_WhenNotExists()
    {
        _repoMock.Setup(r => r.GetByIdWithItemsAsync(99, default)).ReturnsAsync((Product?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _sut.GetByIdAsync(99));
    }

    // ── CreateAsync ───────────────────────────────────────────────────────────
    [Fact]
    public async Task CreateAsync_CreatesAndReturnsProduct()
    {
        var request = new CreateProductRequest("New Product", null);

        _repoMock.Setup(r => r.AddAsync(It.IsAny<Product>(), default)).Returns(Task.CompletedTask);
        _uowMock.Setup(u => u.SaveChangesAsync(default)).ReturnsAsync(1);

        var result = await _sut.CreateAsync(request, "testuser");

        Assert.Equal("New Product", result.ProductName);
        Assert.Equal("testuser", result.CreatedBy);
        _repoMock.Verify(r => r.AddAsync(It.IsAny<Product>(), default), Times.Once);
        _uowMock.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }

    // ── UpdateAsync ───────────────────────────────────────────────────────────
    [Fact]
    public async Task UpdateAsync_UpdatesAndReturnsProduct_WhenExists()
    {
        var product = new Product { Id = 1, ProductName = "Old", CreatedBy = "admin", CreatedOn = DateTime.UtcNow, Items = [] };

        _repoMock.Setup(r => r.GetByIdWithItemsAsync(1, default)).ReturnsAsync(product);
        _uowMock.Setup(u => u.SaveChangesAsync(default)).ReturnsAsync(1);

        var result = await _sut.UpdateAsync(1, new UpdateProductRequest("New Name"), "editor");

        Assert.Equal("New Name", result.ProductName);
        Assert.Equal("editor", result.ModifiedBy);
    }

    [Fact]
    public async Task UpdateAsync_ThrowsNotFoundException_WhenNotExists()
    {
        _repoMock.Setup(r => r.GetByIdWithItemsAsync(99, default)).ReturnsAsync((Product?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _sut.UpdateAsync(99, new UpdateProductRequest("X"), "user"));
    }

    // ── DeleteAsync ───────────────────────────────────────────────────────────
    [Fact]
    public async Task DeleteAsync_CallsDeleteAndSave_WhenExists()
    {
        var product = new Product { Id = 1, ProductName = "Del", CreatedBy = "admin", CreatedOn = DateTime.UtcNow, Items = [] };

        _repoMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(product);
        _uowMock.Setup(u => u.SaveChangesAsync(default)).ReturnsAsync(1);

        await _sut.DeleteAsync(1);

        _repoMock.Verify(r => r.Delete(product), Times.Once);
        _uowMock.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }
}
