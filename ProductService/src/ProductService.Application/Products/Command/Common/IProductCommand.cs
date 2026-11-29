namespace ProductService.Application.Products.Command.Common;

public interface IProductCommand
{
    string Name { get; }

    string Category { get; }

    decimal Price { get; }

    int Quantity { get; }
}
