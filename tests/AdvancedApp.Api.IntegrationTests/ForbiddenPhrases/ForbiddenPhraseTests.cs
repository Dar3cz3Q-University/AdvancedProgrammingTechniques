using System.Net;
using AdvancedApp.Api.IntegrationTests.Common;
using AdvancedApp.Contracts.ForbiddenPhrases.Request;
using AdvancedApp.Contracts.ForbiddenPhrases.Response;

namespace AdvancedApp.Api.IntegrationTests.ForbiddenPhrases;

public sealed class ForbiddenPhraseTests(ApiFactory factory) : ApiTestBase(factory)
{
    [Fact]
    public async Task Add_ValidPhrase_IsListedAndReturnedById()
    {
        var text = TestData.UniquePhrase();

        var response = await ForbiddenPhrases.AddAsync(new ForbiddenPhraseRequest(text));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(text, response.Content!.Text);
        Assert.Equal(response.Content, (await ForbiddenPhrases.GetAsync(response.Content.Id)).Content);
        Assert.Contains(response.Content, (await ForbiddenPhrases.ListAsync()).Content!);
    }

    [Fact]
    public async Task Add_DuplicatePhrase_ReturnsConflict()
    {
        var text = TestData.UniquePhrase();
        await ForbiddenPhrases.AddAsync(new ForbiddenPhraseRequest(text));

        var response = await ForbiddenPhrases.AddAsync(new ForbiddenPhraseRequest(text.ToUpperInvariant()));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("ForbiddenPhrase.AlreadyExists", ProblemResponse.From(response).ErrorCode);
    }

    [Theory]
    [InlineData("")]
    [InlineData("two words")]
    [InlineData("qrstuvwxyzqrstuvwxyzq")]
    public async Task Add_InvalidPhrase_ReturnsTextError(string text)
    {
        var response = await ForbiddenPhrases.AddAsync(new ForbiddenPhraseRequest(text));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(["Text"], ProblemResponse.From(response).Errors.Keys);
    }

    [Fact]
    public async Task Delete_ExistingPhrase_RemovesIt()
    {
        var phrase = await AddPhrase();

        var response = await ForbiddenPhrases.DeleteAsync(phrase.Id);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await ForbiddenPhrases.GetAsync(phrase.Id)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await ForbiddenPhrases.DeleteAsync(phrase.Id)).StatusCode);
    }

    [Fact]
    public async Task CreateProduct_WithForbiddenPhraseInName_ReturnsNameError()
    {
        var phrase = await AddPhrase();

        var response = await Products.CreateAsync(TestData.Product(name: $"Ab{phrase.Text.ToUpperInvariant()}1"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var errors = ProblemResponse.From(response).Errors;
        Assert.Equal(["Name"], errors.Keys);
        Assert.Contains(phrase.Text, errors["Name"].Single(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task UpdateProduct_ToNameWithForbiddenPhrase_ReturnsNameError()
    {
        var product = (await Products.CreateAsync(TestData.Product())).Content!;
        var phrase = await AddPhrase();

        var response = await Products.UpdateAsync(product.Id, TestData.Product(name: phrase.Text));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(["Name"], ProblemResponse.From(response).Errors.Keys);
    }

    [Fact]
    public async Task DeletedPhrase_NoLongerBlocksProductNames()
    {
        var phrase = await AddPhrase();
        var name = $"Ab{phrase.Text}";
        Assert.Equal(HttpStatusCode.BadRequest, (await Products.CreateAsync(TestData.Product(name: name))).StatusCode);

        await ForbiddenPhrases.DeleteAsync(phrase.Id);

        Assert.Equal(HttpStatusCode.Created, (await Products.CreateAsync(TestData.Product(name: name))).StatusCode);
    }

    private async Task<ForbiddenPhraseResponse> AddPhrase()
    {
        var response = await ForbiddenPhrases.AddAsync(new ForbiddenPhraseRequest(TestData.UniquePhrase()));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        return response.Content!;
    }
}
