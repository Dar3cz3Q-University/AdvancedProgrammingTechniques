using ProductService.Contracts.Products.Request;

namespace ProductService.Api.IntegrationTests.Common;

public static class TestData
{
    // Product names use only 'P', digits and the letters a-f, forbidden phrases only the letters q-z,
    // so phrases created by one test never block product names used by another.
    public static string UniqueName(int length = 12) => "P" + Guid.NewGuid().ToString("N")[..(length - 1)];

    public static string UniquePhrase() =>
        string.Concat(Guid.NewGuid().ToString("N")[..8].Select(digit => (char)('q' + (Convert.ToInt32(digit.ToString(), 16) % 10))));

    public static ProductRequest Product(
        string? name = null,
        string category = "Books",
        decimal? price = 100m,
        int? quantity = 10) => new(name ?? UniqueName(), category, price, quantity);
}
