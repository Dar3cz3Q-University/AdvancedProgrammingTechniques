using AdvancedApp.Application.ForbiddenPhrases.Command.AddForbiddenPhrase;
using AdvancedApp.Contracts.ForbiddenPhrases.Request;
using AdvancedApp.Contracts.ForbiddenPhrases.Response;
using AdvancedApp.Domain.ForbiddenPhrases;
using Mapster;

namespace AdvancedApp.Api.Common.Mapping;

public sealed class ForbiddenPhraseMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<ForbiddenPhraseRequest, AddForbiddenPhraseCommand>();

        config.NewConfig<ForbiddenPhrase, ForbiddenPhraseResponse>()
            .Map(dest => dest.Id, src => src.Id.Value);
    }
}
