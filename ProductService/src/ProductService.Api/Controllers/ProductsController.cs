using ProductService.Application.Products.Command.CreateProduct;
using ProductService.Application.Products.Command.DeleteProduct;
using ProductService.Application.Products.Command.UpdateProduct;
using ProductService.Application.Products.Query.GetProduct;
using ProductService.Application.Products.Query.GetProductHistory;
using ProductService.Application.Products.Query.ListProducts;
using ProductService.Contracts.Products.Request;
using ProductService.Contracts.Products.Response;
using Asp.Versioning;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Shared.Api.Controllers;

namespace ProductService.Api.Controllers;

[ApiVersion(1)]
[Route("api/v{version:apiVersion}/products")]
public sealed class ProductsController(ISender sender, IMapper mapper) : ApiController
{
    [HttpGet]
    [ProducesResponseType<List<ProductListItemResponse>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        var products = await sender.Send(new ListProductsQuery(), cancellationToken);

        return Ok(mapper.Map<List<ProductListItemResponse>>(products));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<ProductResponse>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var product = await sender.Send(new GetProductQuery(id), cancellationToken);

        return product.Match(value => Ok(mapper.Map<ProductResponse>(value)), Problem);
    }

    [HttpGet("{id:guid}/history")]
    [ProducesResponseType<List<ProductHistoryEntryResponse>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetHistory(Guid id, CancellationToken cancellationToken)
    {
        var history = await sender.Send(new GetProductHistoryQuery(id), cancellationToken);

        return history.Match(value => Ok(mapper.Map<List<ProductHistoryEntryResponse>>(value)), Problem);
    }

    [HttpPost]
    [ProducesResponseType<ProductResponse>(StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(ProductRequest request, CancellationToken cancellationToken)
    {
        var command = mapper.Map<CreateProductCommand>(request);
        var product = await sender.Send(command, cancellationToken);

        return product.Match(
            value => CreatedAtAction(nameof(GetById), new { id = value.Id.Value }, mapper.Map<ProductResponse>(value)),
            Problem);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType<ProductResponse>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(Guid id, ProductRequest request, CancellationToken cancellationToken)
    {
        var command = mapper.Map<UpdateProductCommand>((id, request));
        var product = await sender.Send(command, cancellationToken);

        return product.Match(value => Ok(mapper.Map<ProductResponse>(value)), Problem);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeleteProductCommand(id), cancellationToken);

        return result.Match(_ => NoContent(), Problem);
    }
}
