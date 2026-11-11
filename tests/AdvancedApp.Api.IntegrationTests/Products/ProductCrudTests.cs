using System.Net;
using AdvancedApp.Api.IntegrationTests.Common;
using AdvancedApp.Contracts.Products.Response;

namespace AdvancedApp.Api.IntegrationTests.Products;

public sealed class ProductCrudTests(ApiFactory factory) : ApiTestBase(factory)
{
    [Fact]
    public async Task Create_ValidProduct_ReturnsCreatedProduct()
    {
        var request = TestData.Product(category: "Electronics", price: 1999.99m, quantity: 5);

        var response = await Products.CreateAsync(request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Content);
        Assert.NotEqual(Guid.Empty, response.Content.Id);
        Assert.Equal(request.Name, response.Content.Name);
        Assert.Equal("Electronics", response.Content.Category);
        Assert.Equal(1999.99m, response.Content.Price);
        Assert.Equal(5, response.Content.Quantity);
        Assert.EndsWith($"/api/v1/products/{response.Content.Id}", response.Headers?.Location?.ToString(), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Get_ExistingProduct_ReturnsProduct()
    {
        var created = (await Products.CreateAsync(TestData.Product())).Content!;

        var response = await Products.GetAsync(created.Id);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(created, response.Content);
    }

    [Fact]
    public async Task List_ReturnsSummaryOfCreatedProducts()
    {
        var first = (await Products.CreateAsync(TestData.Product())).Content!;
        var second = (await Products.CreateAsync(TestData.Product())).Content!;

        var response = await Products.ListAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains(new ProductListItemResponse(first.Id, first.Name, first.Price), response.Content!);
        Assert.Contains(new ProductListItemResponse(second.Id, second.Name, second.Price), response.Content!);
    }

    [Fact]
    public async Task Update_ValidProduct_ReturnsUpdatedProduct()
    {
        var created = (await Products.CreateAsync(TestData.Product())).Content!;
        var request = TestData.Product(category: "Clothing", price: 250m, quantity: 0);

        var response = await Products.UpdateAsync(created.Id, request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(new(created.Id, request.Name, "Clothing", 250m, 0), response.Content);
        Assert.Equal(response.Content, (await Products.GetAsync(created.Id)).Content);
    }

    [Fact]
    public async Task Update_KeepingOwnName_Succeeds()
    {
        var created = (await Products.CreateAsync(TestData.Product())).Content!;

        var response = await Products.UpdateAsync(created.Id, TestData.Product(name: created.Name, quantity: 99));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Delete_ExistingProduct_RemovesIt()
    {
        var created = (await Products.CreateAsync(TestData.Product())).Content!;

        var response = await Products.DeleteAsync(created.Id);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await Products.GetAsync(created.Id)).StatusCode);
    }

    [Fact]
    public async Task UnknownProduct_ReturnsNotFound()
    {
        var id = Guid.NewGuid();

        var get = await Products.GetAsync(id);
        var update = await Products.UpdateAsync(id, TestData.Product());
        var delete = await Products.DeleteAsync(id);

        Assert.All([get, update, delete], response => Assert.Equal(HttpStatusCode.NotFound, response.StatusCode));
        Assert.Equal("Product.NotFound", ProblemResponse.From(get).ErrorCode);
    }

    [Fact]
    public async Task Create_DuplicateName_ReturnsConflict()
    {
        var name = TestData.UniqueName();
        await Products.CreateAsync(TestData.Product(name: name));

        var response = await Products.CreateAsync(TestData.Product(name: name.ToLowerInvariant()));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("Product.NameTaken", ProblemResponse.From(response).ErrorCode);
    }

    [Fact]
    public async Task Update_ToNameOfOtherProduct_ReturnsConflict()
    {
        var existing = (await Products.CreateAsync(TestData.Product())).Content!;
        var updated = (await Products.CreateAsync(TestData.Product())).Content!;

        var response = await Products.UpdateAsync(updated.Id, TestData.Product(name: existing.Name));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("Product.NameTaken", ProblemResponse.From(response).ErrorCode);
    }

    [Fact]
    public async Task Create_SameNameConcurrently_CreatesExactlyOneProduct()
    {
        var request = TestData.Product();

        var responses = await Task.WhenAll(Enumerable.Range(0, 10).Select(_ => Products.CreateAsync(request)));

        Assert.Single(responses, response => response.StatusCode == HttpStatusCode.Created);
        Assert.All(
            responses.Where(response => response.StatusCode != HttpStatusCode.Created),
            response => Assert.Equal(HttpStatusCode.Conflict, response.StatusCode));
    }
}
