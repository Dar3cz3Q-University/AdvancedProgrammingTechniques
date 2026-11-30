using System.ComponentModel.DataAnnotations;
using Asp.Versioning;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using OrderService.Application.Orders.Query.GetOrder;
using OrderService.Application.Orders.Query.ListOrders;
using OrderService.Contracts.Orders.Response;
using Shared.Api.Controllers;

namespace OrderService.Api.Controllers;

[ApiVersion(1)]
[Route("api/v{version:apiVersion}/orders")]
public sealed class OrdersController(ISender sender, IMapper mapper) : ApiController
{
    private const string _userIdHeader = "X-User-Id";

    [HttpGet]
    [ProducesResponseType<List<OrderResponse>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(
        [FromHeader(Name = _userIdHeader), Required] Guid userId,
        CancellationToken cancellationToken)
    {
        var orders = await sender.Send(new ListOrdersQuery(userId), cancellationToken);

        return orders.Match(value => Ok(mapper.Map<List<OrderResponse>>(value)), Problem);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<OrderResponse>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(
        Guid id,
        [FromHeader(Name = _userIdHeader), Required] Guid userId,
        CancellationToken cancellationToken)
    {
        var order = await sender.Send(new GetOrderQuery(userId, id), cancellationToken);

        return order.Match(value => Ok(mapper.Map<OrderResponse>(value)), Problem);
    }
}
