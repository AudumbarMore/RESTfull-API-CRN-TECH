namespace ProductAPI.Application.DTOs;

public record ProductDto(
    int Id,
    string ProductName,
    string CreatedBy,
    DateTime CreatedOn,
    string? ModifiedBy,
    DateTime? ModifiedOn,
    IReadOnlyList<ItemDto> Items
);

public record ItemDto(int Id, int ProductId, int Quantity);

public record CreateProductRequest(string ProductName, List<CreateItemRequest>? Items);

public record UpdateProductRequest(string ProductName);

public record CreateItemRequest(int Quantity);

public record UpdateItemRequest(int Quantity);
