using System.Net;
using AdvancedApp.Api.IntegrationTests.Common;
using AdvancedApp.Contracts.Products.Response;

namespace AdvancedApp.Api.IntegrationTests.Products;

public sealed class ProductHistoryTests(ApiFactory factory) : ApiTestBase(factory)
{
    [Fact]
    public async Task Create_RecordsInitialValues()
    {
        var request = TestData.Product(category: "Books", price: 100m, quantity: 3);
        var product = (await Products.CreateAsync(request)).Content!;

        var history = await GetHistory(product.Id);

        Assert.Equivalent(
            new[]
            {
                ("Created", "Category", (string?)null, (string?)"Books"),
                ("Created", "Name", null, request.Name),
                ("Created", "Price", null, "100.00"),
                ("Created", "Quantity", null, "3"),
            },
            Simplify(history));
    }

    [Fact]
    public async Task Update_RecordsOnlyChangedValues()
    {
        var request = TestData.Product(price: 100m, quantity: 3);
        var product = (await Products.CreateAsync(request)).Content!;

        await Products.UpdateAsync(product.Id, request with { Price = 150m });

        var updates = (await GetHistory(product.Id)).Where(entry => entry.ChangeType == "Updated");
        Assert.Equivalent(new[] { ("Updated", "Price", (string?)"100.00", (string?)"150.00") }, Simplify(updates));
    }

    [Fact]
    public async Task RejectedUpdate_RecordsNothing()
    {
        var product = (await Products.CreateAsync(TestData.Product())).Content!;
        var before = await GetHistory(product.Id);

        await Products.UpdateAsync(product.Id, TestData.Product(quantity: -1));

        Assert.Equal(before.Count, (await GetHistory(product.Id)).Count);
    }

    [Fact]
    public async Task Delete_RecordsFinalValues_AndKeepsHistory()
    {
        var request = TestData.Product(category: "Clothing", price: 20m, quantity: 1);
        var product = (await Products.CreateAsync(request)).Content!;

        await Products.DeleteAsync(product.Id);

        var deletes = (await GetHistory(product.Id)).Where(entry => entry.ChangeType == "Deleted");
        Assert.Equivalent(
            new[]
            {
                ("Deleted", "Category", (string?)"Clothing", (string?)null),
                ("Deleted", "Name", request.Name, null),
                ("Deleted", "Price", "20.00", null),
                ("Deleted", "Quantity", "1", null),
            },
            Simplify(deletes));
    }

    [Fact]
    public async Task History_OfUnknownProduct_ReturnsNotFound()
    {
        var response = await Products.GetHistoryAsync(Guid.NewGuid());

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private async Task<List<ProductHistoryEntryResponse>> GetHistory(Guid productId)
    {
        var response = await Products.GetHistoryAsync(productId);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        return response.Content!;
    }

    private static IEnumerable<(string, string, string?, string?)> Simplify(IEnumerable<ProductHistoryEntryResponse> history) =>
        history.Select(entry => (entry.ChangeType, entry.PropertyName, entry.OldValue, entry.NewValue));
}
