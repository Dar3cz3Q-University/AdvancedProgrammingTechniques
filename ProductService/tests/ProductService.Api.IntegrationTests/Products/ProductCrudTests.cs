using System.Net;
using ProductService.Api.IntegrationTests.Common;
using ProductService.Contracts.Products.Response;

namespace ProductService.Api.IntegrationTests.Products;

public sealed class ProductCrudTests(ApiFactory factory) : ApiTestBase(factory)
{
    [Fact]
    public async Task Create_ValidProduct_ReturnsCreatedProduct()
    {
        var request = TestData.Product(category: "Electronics", price: 1999.99m, quantity: 5);

        var response = await Products.CreateAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.Content.Should().BeEquivalentTo(new
        {
            request.Name,
            Category = "Electronics",
            Price = 1999.99m,
            Quantity = 5,
        });
        response.Content!.Id.Should().NotBeEmpty();
        var location = response.Headers?.Location?.ToString();
        location.Should().EndWithEquivalentOf($"/api/v1/products/{response.Content.Id}");
    }

    [Fact]
    public async Task Get_ExistingProduct_ReturnsProduct()
    {
        var created = (await Products.CreateAsync(TestData.Product())).Content!;

        var response = await Products.GetAsync(created.Id);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Should().Be(created);
    }

    [Fact]
    public async Task List_ReturnsSummaryOfCreatedProducts()
    {
        var first = (await Products.CreateAsync(TestData.Product())).Content!;
        var second = (await Products.CreateAsync(TestData.Product())).Content!;

        var response = await Products.ListAsync();

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Should().Contain(
        [
            new ProductListItemResponse(first.Id, first.Name, first.Price),
            new ProductListItemResponse(second.Id, second.Name, second.Price),
        ]);
    }

    [Fact]
    public async Task Update_ValidProduct_ReturnsUpdatedProduct()
    {
        var created = (await Products.CreateAsync(TestData.Product())).Content!;
        var request = TestData.Product(category: "Clothing", price: 250m, quantity: 0);

        var response = await Products.UpdateAsync(created.Id, request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Should().Be(new ProductResponse(created.Id, request.Name, "Clothing", 250m, 0));
        (await Products.GetAsync(created.Id)).Content.Should().Be(response.Content);
    }

    [Fact]
    public async Task Update_KeepingOwnName_Succeeds()
    {
        var created = (await Products.CreateAsync(TestData.Product())).Content!;

        var response = await Products.UpdateAsync(created.Id, TestData.Product(name: created.Name, quantity: 99));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Delete_ExistingProduct_RemovesIt()
    {
        var created = (await Products.CreateAsync(TestData.Product())).Content!;

        var response = await Products.DeleteAsync(created.Id);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        (await Products.GetAsync(created.Id)).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UnknownProduct_ReturnsNotFound()
    {
        var id = Guid.NewGuid();

        var get = await Products.GetAsync(id);
        var update = await Products.UpdateAsync(id, TestData.Product());
        var delete = await Products.DeleteAsync(id);

        new[] { get.StatusCode, update.StatusCode, delete.StatusCode }.Should().AllBeEquivalentTo(HttpStatusCode.NotFound);
        ProblemResponse.From(get).ErrorCode.Should().Be("Product.NotFound");
    }

    [Fact]
    public async Task Create_DuplicateName_ReturnsConflict()
    {
        var name = TestData.UniqueName();
        await Products.CreateAsync(TestData.Product(name: name));

        var response = await Products.CreateAsync(TestData.Product(name: name.ToLowerInvariant()));

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        ProblemResponse.From(response).ErrorCode.Should().Be("Product.NameTaken");
    }

    [Fact]
    public async Task Update_ToNameOfOtherProduct_ReturnsConflict()
    {
        var existing = (await Products.CreateAsync(TestData.Product())).Content!;
        var updated = (await Products.CreateAsync(TestData.Product())).Content!;

        var response = await Products.UpdateAsync(updated.Id, TestData.Product(name: existing.Name));

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        ProblemResponse.From(response).ErrorCode.Should().Be("Product.NameTaken");
    }

    [Fact]
    public async Task Create_SameNameConcurrently_CreatesExactlyOneProduct()
    {
        var request = TestData.Product();

        var responses = await Task.WhenAll(Enumerable.Range(0, 10).Select(_ => Products.CreateAsync(request)));

        var statusCodes = responses.Select(response => response.StatusCode).ToList();
        statusCodes.Should().ContainSingle(status => status == HttpStatusCode.Created);
        statusCodes.Should().OnlyContain(status => status == HttpStatusCode.Created || status == HttpStatusCode.Conflict);
    }
}
