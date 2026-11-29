using System.Net;
using ProductService.Api.IntegrationTests.Common;
using ProductService.Contracts.Products.Response;

namespace ProductService.Api.IntegrationTests.Products;

public sealed class ProductHistoryTests(ApiFactory factory) : ApiTestBase(factory)
{
    [Fact]
    public async Task Create_RecordsInitialValues()
    {
        var request = TestData.Product(category: "Books", price: 100m, quantity: 3);
        var product = (await Products.CreateAsync(request)).Content!;

        var history = await GetHistory(product.Id);

        history.Should().BeEquivalentTo(
        [
            Entry("Created", "Category", null, "Books"),
            Entry("Created", "Name", null, request.Name),
            Entry("Created", "Price", null, "100.00"),
            Entry("Created", "Quantity", null, "3"),
        ]);
    }

    [Fact]
    public async Task Update_RecordsOnlyChangedValues()
    {
        var request = TestData.Product(price: 100m, quantity: 3);
        var product = (await Products.CreateAsync(request)).Content!;

        await Products.UpdateAsync(product.Id, request with { Price = 150m });

        var updates = (await GetHistory(product.Id)).Where(entry => entry.ChangeType == "Updated");
        updates.Should().BeEquivalentTo([Entry("Updated", "Price", "100.00", "150.00")]);
    }

    [Fact]
    public async Task RejectedUpdate_RecordsNothing()
    {
        var product = (await Products.CreateAsync(TestData.Product())).Content!;
        var before = await GetHistory(product.Id);

        await Products.UpdateAsync(product.Id, TestData.Product(quantity: -1));

        (await GetHistory(product.Id)).Should().HaveSameCount(before);
    }

    [Fact]
    public async Task Delete_RecordsFinalValues_AndKeepsHistory()
    {
        var request = TestData.Product(category: "Clothing", price: 20m, quantity: 1);
        var product = (await Products.CreateAsync(request)).Content!;

        await Products.DeleteAsync(product.Id);

        var deletes = (await GetHistory(product.Id)).Where(entry => entry.ChangeType == "Deleted");
        deletes.Should().BeEquivalentTo(
        [
            Entry("Deleted", "Category", "Clothing", null),
            Entry("Deleted", "Name", request.Name, null),
            Entry("Deleted", "Price", "20.00", null),
            Entry("Deleted", "Quantity", "1", null),
        ]);
    }

    [Fact]
    public async Task History_OfUnknownProduct_ReturnsNotFound()
    {
        var response = await Products.GetHistoryAsync(Guid.NewGuid());

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    private async Task<List<ProductHistoryEntryResponse>> GetHistory(Guid productId)
    {
        var response = await Products.GetHistoryAsync(productId);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        return response.Content!;
    }

    private static object Entry(string changeType, string propertyName, string? oldValue, string? newValue) =>
        new { ChangeType = changeType, PropertyName = propertyName, OldValue = oldValue, NewValue = newValue };
}
