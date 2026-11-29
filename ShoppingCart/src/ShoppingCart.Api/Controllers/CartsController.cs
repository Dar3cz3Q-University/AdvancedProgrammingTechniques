using System.ComponentModel.DataAnnotations;
using Asp.Versioning;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Shared.Api.Controllers;
using ShoppingCart.Application.Carts.Command.AddCartItem;
using ShoppingCart.Application.Carts.Command.CheckOutCart;
using ShoppingCart.Application.Carts.Command.CreateCart;
using ShoppingCart.Application.Carts.Command.RemoveCartItem;
using ShoppingCart.Application.Carts.Query.GetCart;
using ShoppingCart.Contracts.Carts.Request;
using ShoppingCart.Contracts.Carts.Response;

namespace ShoppingCart.Api.Controllers;

[ApiVersion(1)]
[Route("api/v{version:apiVersion}/carts")]
public sealed class CartsController(ISender sender, IMapper mapper) : ApiController
{
    private const string _userIdHeader = "X-User-Id";

    [HttpPost]
    [ProducesResponseType<CartResponse>(StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(
        [FromHeader(Name = _userIdHeader), Required] Guid userId,
        CancellationToken cancellationToken)
    {
        var cart = await sender.Send(new CreateCartCommand(userId), cancellationToken);

        return cart.Match(
            value => CreatedAtAction(nameof(GetById), new { id = value.Id.Value }, mapper.Map<CartResponse>(value)),
            Problem);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<CartResponse>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(
        Guid id,
        [FromHeader(Name = _userIdHeader), Required] Guid userId,
        CancellationToken cancellationToken)
    {
        var cart = await sender.Send(new GetCartQuery(userId, id), cancellationToken);

        return cart.Match(value => Ok(mapper.Map<CartResponse>(value)), Problem);
    }

    [HttpPost("{id:guid}/items")]
    [ProducesResponseType<CartResponse>(StatusCodes.Status200OK)]
    public async Task<IActionResult> AddItem(
        Guid id,
        [FromHeader(Name = _userIdHeader), Required] Guid userId,
        AddCartItemRequest request,
        CancellationToken cancellationToken)
    {
        var cart = await sender.Send(new AddCartItemCommand(userId, id, request.ProductId!.Value, request.Quantity), cancellationToken);

        return cart.Match(value => Ok(mapper.Map<CartResponse>(value)), Problem);
    }

    [HttpDelete("{id:guid}/items/{productId:guid}")]
    [ProducesResponseType<CartResponse>(StatusCodes.Status200OK)]
    public async Task<IActionResult> RemoveItem(
        Guid id,
        Guid productId,
        [FromHeader(Name = _userIdHeader), Required] Guid userId,
        CancellationToken cancellationToken)
    {
        var cart = await sender.Send(new RemoveCartItemCommand(userId, id, productId), cancellationToken);

        return cart.Match(value => Ok(mapper.Map<CartResponse>(value)), Problem);
    }

    [HttpPost("{id:guid}/checkout")]
    [ProducesResponseType<CartResponse>(StatusCodes.Status200OK)]
    public async Task<IActionResult> CheckOut(
        Guid id,
        [FromHeader(Name = _userIdHeader), Required] Guid userId,
        CancellationToken cancellationToken)
    {
        var cart = await sender.Send(new CheckOutCartCommand(userId, id), cancellationToken);

        return cart.Match(value => Ok(mapper.Map<CartResponse>(value)), Problem);
    }
}
