using Mapster;
using ProductService.Application.ForbiddenPhrases.Command.AddForbiddenPhrase;
using ProductService.Contracts.ForbiddenPhrases.Request;
using ProductService.Contracts.ForbiddenPhrases.Response;
using ProductService.Domain.ForbiddenPhrases;

namespace ProductService.Api.Common.Mapping;

public sealed class ForbiddenPhraseMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<ForbiddenPhraseRequest, AddForbiddenPhraseCommand>();

        config.NewConfig<ForbiddenPhrase, ForbiddenPhraseResponse>()
            .Map(dest => dest.Id, src => src.Id.Value);
    }
}
