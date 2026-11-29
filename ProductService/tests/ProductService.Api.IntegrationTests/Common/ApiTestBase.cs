using ProductService.Api.IntegrationTests.Clients;
using Refit;

namespace ProductService.Api.IntegrationTests.Common;

public abstract class ApiTestBase(ApiFactory factory)
{
    protected IProductsApi Products { get; } = RestService.For<IProductsApi>(factory.CreateClient());

    protected IForbiddenPhrasesApi ForbiddenPhrases { get; } = RestService.For<IForbiddenPhrasesApi>(factory.CreateClient());
}
