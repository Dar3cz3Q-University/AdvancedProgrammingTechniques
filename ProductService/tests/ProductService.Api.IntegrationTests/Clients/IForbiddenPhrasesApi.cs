using ProductService.Contracts.ForbiddenPhrases.Request;
using ProductService.Contracts.ForbiddenPhrases.Response;
using Refit;

namespace ProductService.Api.IntegrationTests.Clients;

public interface IForbiddenPhrasesApi
{
    [Get("/api/v1/forbidden-phrases")]
    Task<IApiResponse<List<ForbiddenPhraseResponse>>> ListAsync();

    [Get("/api/v1/forbidden-phrases/{id}")]
    Task<IApiResponse<ForbiddenPhraseResponse>> GetAsync(Guid id);

    [Post("/api/v1/forbidden-phrases")]
    Task<IApiResponse<ForbiddenPhraseResponse>> AddAsync([Body] ForbiddenPhraseRequest request);

    [Delete("/api/v1/forbidden-phrases/{id}")]
    Task<IApiResponse> DeleteAsync(Guid id);
}
