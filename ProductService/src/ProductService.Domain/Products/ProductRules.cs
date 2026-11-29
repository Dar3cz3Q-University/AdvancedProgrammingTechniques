namespace ProductService.Domain.Products;

public static class ProductRules
{
    public const int MinNameLength = 3;
    public const int MaxNameLength = 20;
    private const int _priceDecimalPlaces = 2;

    private static readonly Dictionary<ProductCategory, (decimal Min, decimal Max)> _priceRanges = new()
    {
        [ProductCategory.Electronics] = (50m, 50_000m),
        [ProductCategory.Books] = (5m, 500m),
        [ProductCategory.Clothing] = (10m, 5_000m),
    };

    public static bool HasValidNameLength(string name) => name.Length is >= MinNameLength and <= MaxNameLength;

    public static bool HasValidNameCharacters(string name) => name.All(char.IsLetterOrDigit);

    public static bool TryParseCategory(string category, out ProductCategory parsedCategory)
    {
        parsedCategory = default;

        return Enum.GetNames<ProductCategory>().Contains(category, StringComparer.OrdinalIgnoreCase)
            && Enum.TryParse(category, ignoreCase: true, out parsedCategory);
    }

    public static (decimal Min, decimal Max) GetPriceRange(ProductCategory category) => _priceRanges[category];

    public static bool IsPriceInRange(ProductCategory category, decimal price)
    {
        var (min, max) = GetPriceRange(category);

        return price >= min && price <= max;
    }

    public static bool HasValidPricePrecision(decimal price) => decimal.Round(price, _priceDecimalPlaces) == price;

    public static bool HasValidQuantity(int quantity) => quantity >= 0;
}
