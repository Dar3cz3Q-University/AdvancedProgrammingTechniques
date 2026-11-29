using Mapster;
using ProductService.Application.Products.Command.CreateProduct;
using ProductService.Application.Products.Command.UpdateProduct;
using ProductService.Contracts.Products.Request;
using ProductService.Contracts.Products.Response;
using ProductService.Domain.Products;

namespace ProductService.Api.Common.Mapping;

public sealed class ProductMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<ProductRequest, CreateProductCommand>();

        config.NewConfig<(Guid Id, ProductRequest Request), UpdateProductCommand>()
            .Map(dest => dest.Id, src => src.Id)
            .Map(dest => dest, src => src.Request);

        config.NewConfig<Product, ProductResponse>()
            .Map(dest => dest.Id, src => src.Id.Value)
            .Map(dest => dest.Category, src => src.Category.ToString());

        config.NewConfig<Product, ProductListItemResponse>()
            .Map(dest => dest.Id, src => src.Id.Value);

        config.NewConfig<ProductHistoryEntry, ProductHistoryEntryResponse>()
            .Map(dest => dest.Id, src => src.Id.Value)
            .Map(dest => dest.ChangeType, src => src.ChangeType.ToString());
    }
}
