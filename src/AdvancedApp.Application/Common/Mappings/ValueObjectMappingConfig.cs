using AdvancedApp.Domain.ForbiddenPhrases.ValueObjects;
using AdvancedApp.Domain.Products.ValueObjects;
using Mapster;

namespace AdvancedApp.Application.Common.Mappings;

public sealed class ValueObjectMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<ProductId, Guid>().MapWith(id => id.Value);
        config.NewConfig<ProductHistoryEntryId, Guid>().MapWith(id => id.Value);
        config.NewConfig<ForbiddenPhraseId, Guid>().MapWith(id => id.Value);
    }
}
