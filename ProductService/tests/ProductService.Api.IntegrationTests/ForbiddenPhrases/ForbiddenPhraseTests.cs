using System.Net;
using ProductService.Api.IntegrationTests.Common;
using ProductService.Contracts.ForbiddenPhrases.Request;
using ProductService.Contracts.ForbiddenPhrases.Response;

namespace ProductService.Api.IntegrationTests.ForbiddenPhrases;

public sealed class ForbiddenPhraseTests(ApiFactory factory) : ApiTestBase(factory)
{
    [Fact]
    public async Task Add_ValidPhrase_IsListedAndReturnedById()
    {
        var text = TestData.UniquePhrase();

        var response = await ForbiddenPhrases.AddAsync(new ForbiddenPhraseRequest(text));

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.Content!.Text.Should().Be(text);
        (await ForbiddenPhrases.GetAsync(response.Content.Id)).Content.Should().Be(response.Content);
        (await ForbiddenPhrases.ListAsync()).Content.Should().Contain(response.Content);
    }

    [Fact]
    public async Task Add_DuplicatePhrase_ReturnsConflict()
    {
        var text = TestData.UniquePhrase();
        await ForbiddenPhrases.AddAsync(new ForbiddenPhraseRequest(text));

        var response = await ForbiddenPhrases.AddAsync(new ForbiddenPhraseRequest(text.ToUpperInvariant()));

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        ProblemResponse.From(response).ErrorCode.Should().Be("ForbiddenPhrase.AlreadyExists");
    }

    [Theory]
    [InlineData("")]
    [InlineData("two words")]
    [InlineData("qrstuvwxyzqrstuvwxyzq")]
    public async Task Add_InvalidPhrase_ReturnsTextError(string text)
    {
        var response = await ForbiddenPhrases.AddAsync(new ForbiddenPhraseRequest(text));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        ProblemResponse.From(response).Errors.Keys.Should().Equal("Text");
    }

    [Fact]
    public async Task Delete_ExistingPhrase_RemovesIt()
    {
        var phrase = await AddPhrase();

        var response = await ForbiddenPhrases.DeleteAsync(phrase.Id);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        (await ForbiddenPhrases.GetAsync(phrase.Id)).StatusCode.Should().Be(HttpStatusCode.NotFound);
        (await ForbiddenPhrases.DeleteAsync(phrase.Id)).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateProduct_WithForbiddenPhraseInName_ReturnsNameError()
    {
        var phrase = await AddPhrase();

        var response = await Products.CreateAsync(TestData.Product(name: $"Ab{phrase.Text.ToUpperInvariant()}1"));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        ProblemResponse.From(response).Errors.Should().ContainSingle()
            .Which.Should().BeEquivalentTo(new { Key = "Name", Value = new[] { $"Name contains the forbidden phrase '{phrase.Text}'." } });
    }

    [Fact]
    public async Task UpdateProduct_ToNameWithForbiddenPhrase_ReturnsNameError()
    {
        var product = (await Products.CreateAsync(TestData.Product())).Content!;
        var phrase = await AddPhrase();

        var response = await Products.UpdateAsync(product.Id, TestData.Product(name: phrase.Text));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        ProblemResponse.From(response).Errors.Keys.Should().Equal("Name");
    }

    [Fact]
    public async Task DeletedPhrase_NoLongerBlocksProductNames()
    {
        var phrase = await AddPhrase();
        var name = $"Ab{phrase.Text}";
        (await Products.CreateAsync(TestData.Product(name: name))).StatusCode.Should().Be(HttpStatusCode.BadRequest);

        await ForbiddenPhrases.DeleteAsync(phrase.Id);

        (await Products.CreateAsync(TestData.Product(name: name))).StatusCode.Should().Be(HttpStatusCode.Created);
    }

    private async Task<ForbiddenPhraseResponse> AddPhrase()
    {
        var response = await ForbiddenPhrases.AddAsync(new ForbiddenPhraseRequest(TestData.UniquePhrase()));

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        return response.Content!;
    }
}
