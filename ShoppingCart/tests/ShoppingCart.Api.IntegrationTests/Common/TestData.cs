namespace ShoppingCart.Api.IntegrationTests.Common;

public static class TestData
{
    public static string UniqueName() => "P" + Guid.NewGuid().ToString("N")[..11];
}
