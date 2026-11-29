using System.Net;
using ProductService.Api.IntegrationTests.Common;
using ProductService.Contracts.Products.Request;
using Refit;

namespace ProductService.Api.IntegrationTests.Products;

public sealed class ProductValidationTests(ApiFactory factory) : ApiTestBase(factory)
{
    [Theory]
    [InlineData("ab")]
    [InlineData("P12345678901234567890")]
    [InlineData("ab-cd")]
    [InlineData("ab cd")]
    [InlineData("abc!")]
    [InlineData("")]
    public async Task InvalidName_ReturnsNameError(string name)
    {
        await AssertRejectedOnCreateAndUpdate(TestData.Product(name: name), "Name");
    }

    [Theory]
    [InlineData(3)]
    [InlineData(20)]
    public async Task NameAtLengthLimit_IsAccepted(int length)
    {
        var response = await Products.CreateAsync(TestData.Product(name: TestData.UniqueName(length)));

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Theory]
    [InlineData("Toys")]
    [InlineData("1")]
    [InlineData("")]
    public async Task UnknownCategory_ReturnsCategoryError(string category)
    {
        await AssertRejectedOnCreateAndUpdate(TestData.Product(category: category), "Category");
    }

    [Theory]
    [InlineData("Electronics", 50)]
    [InlineData("Electronics", 50000)]
    [InlineData("Books", 5)]
    [InlineData("Books", 500)]
    [InlineData("Clothing", 10)]
    [InlineData("Clothing", 5000)]
    [InlineData("books", 20)]
    public async Task PriceWithinCategoryRange_IsAccepted(string category, decimal price)
    {
        var response = await Products.CreateAsync(TestData.Product(category: category, price: price));

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Theory]
    [InlineData("Electronics", 49.99)]
    [InlineData("Electronics", 50000.01)]
    [InlineData("Books", 4.99)]
    [InlineData("Books", 500.01)]
    [InlineData("Clothing", 9.99)]
    [InlineData("Clothing", 5000.01)]
    [InlineData("Books", 10.001)]
    public async Task PriceOutsideCategoryRange_ReturnsPriceError(string category, decimal price)
    {
        await AssertRejectedOnCreateAndUpdate(TestData.Product(category: category, price: price), "Price");
    }

    [Fact]
    public async Task ZeroQuantity_IsAccepted()
    {
        var response = await Products.CreateAsync(TestData.Product(quantity: 0));

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task NegativeQuantity_ReturnsQuantityError()
    {
        await AssertRejectedOnCreateAndUpdate(TestData.Product(quantity: -1), "Quantity");
    }

    [Fact]
    public async Task MissingFields_ReturnsErrorForEachField()
    {
        var response = await Products.CreateAsync(new ProductRequest(null!, null!, null, null));

        var problem = AssertValidationProblem(response);
        problem.Errors.Keys.Should().BeEquivalentTo("Name", "Category", "Price", "Quantity");
    }

    [Fact]
    public async Task SeveralInvalidFields_ReturnsErrorForEachField()
    {
        var response = await Products.CreateAsync(new ProductRequest("x", "Toys", 1m, -1));

        var problem = AssertValidationProblem(response);
        problem.Errors.Keys.Should().BeEquivalentTo("Name", "Category", "Quantity");
    }

    private async Task AssertRejectedOnCreateAndUpdate(ProductRequest request, string field)
    {
        var existing = (await Products.CreateAsync(TestData.Product())).Content!;

        var create = await Products.CreateAsync(request);
        var update = await Products.UpdateAsync(existing.Id, request);

        AssertValidationProblem(create).Errors.Keys.Should().Equal(field);
        AssertValidationProblem(update).Errors.Keys.Should().Equal(field);
        (await Products.GetAsync(existing.Id)).Content.Should().Be(existing);
    }

    private static ProblemResponse AssertValidationProblem(IApiResponse response)
    {
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var problem = ProblemResponse.From(response);
        problem.Errors.Values.SelectMany(messages => messages).Should().AllSatisfy(message => message.Should().NotBeNullOrWhiteSpace());

        return problem;
    }
}
