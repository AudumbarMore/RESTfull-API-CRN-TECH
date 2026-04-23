using AutoMapper;
using ProductAPI.Application.DTOs;
using ProductAPI.Domain.Entities;

namespace ProductAPI.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Product → ProductDto
        CreateMap<Product, ProductDto>()
            .ConstructUsing(p => new ProductDto(
                p.Id,
                p.ProductName,
                p.CreatedBy,
                p.CreatedOn,
                p.ModifiedBy,
                p.ModifiedOn,
                p.Items.Select(i => new ItemDto(i.Id, i.ProductId, i.Quantity)).ToList()
            ));

        // Item → ItemDto
        CreateMap<Item, ItemDto>()
            .ConstructUsing(i => new ItemDto(i.Id, i.ProductId, i.Quantity));

        // CreateProductRequest → Product
        CreateMap<CreateProductRequest, Product>()
            .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.ProductName))
            .ForMember(dest => dest.Items, opt => opt.MapFrom(src =>
                src.Items == null
                    ? new List<Item>()
                    : src.Items.Select(r => new Item { Quantity = r.Quantity }).ToList()));

        // CreateItemRequest → Item
        CreateMap<CreateItemRequest, Item>()
            .ForMember(dest => dest.Quantity, opt => opt.MapFrom(src => src.Quantity));
    }
}
