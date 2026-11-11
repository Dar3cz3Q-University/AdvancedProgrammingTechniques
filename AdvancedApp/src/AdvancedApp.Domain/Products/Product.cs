using AdvancedApp.Domain.Common.Errors;
using AdvancedApp.Domain.Common.Models;
using AdvancedApp.Domain.Products.ValueObjects;
using ErrorOr;

namespace AdvancedApp.Domain.Products;

public sealed class Product : Entity<ProductId>
{
    private Product(ProductId id, string name, ProductCategory category, decimal price, int quantity)
        : base(id)
    {
        Name = name;
        Category = category;
        Price = price;
        Quantity = quantity;
    }

    public string Name { get; private set; }

    public ProductCategory Category { get; private set; }

    public decimal Price { get; private set; }

    public int Quantity { get; private set; }

    public static ErrorOr<Product> Create(string name, string category, decimal price, int quantity)
    {
        var errors = Validate(name, category, price, quantity, out var parsedCategory);

        if (errors.Count != 0)
        {
            return errors;
        }

        return new Product(ProductId.CreateUnique(), name, parsedCategory, price, quantity);
    }

    public ErrorOr<Success> Update(string name, string category, decimal price, int quantity)
    {
        var errors = Validate(name, category, price, quantity, out var parsedCategory);

        if (errors.Count != 0)
        {
            return errors;
        }

        Name = name;
        Category = parsedCategory;
        Price = price;
        Quantity = quantity;

        return Result.Success;
    }

    private static List<Error> Validate(
        string name,
        string category,
        decimal price,
        int quantity,
        out ProductCategory parsedCategory)
    {
        var errors = new List<Error>();

        if (!ProductRules.HasValidNameLength(name))
        {
            errors.Add(Errors.Product.InvalidNameLength);
        }

        if (!ProductRules.HasValidNameCharacters(name))
        {
            errors.Add(Errors.Product.InvalidNameCharacters);
        }

        if (!ProductRules.TryParseCategory(category, out parsedCategory))
        {
            errors.Add(Errors.Product.UnknownCategory);
        }
        else if (!ProductRules.IsPriceInRange(parsedCategory, price))
        {
            errors.Add(Errors.Product.PriceOutOfRange(parsedCategory));
        }

        if (!ProductRules.HasValidPricePrecision(price))
        {
            errors.Add(Errors.Product.InvalidPricePrecision);
        }

        if (!ProductRules.HasValidQuantity(quantity))
        {
            errors.Add(Errors.Product.NegativeQuantity);
        }

        return errors;
    }
}
