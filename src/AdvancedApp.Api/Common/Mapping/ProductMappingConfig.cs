using AdvancedApp.Application.Products.Command.CreateProduct;
using AdvancedApp.Application.Products.Command.UpdateProduct;
using AdvancedApp.Contracts.Products.Request;
using AdvancedApp.Contracts.Products.Response;
using AdvancedApp.Domain.Products;
using Mapster;

namespace AdvancedApp.Api.Common.Mapping;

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
