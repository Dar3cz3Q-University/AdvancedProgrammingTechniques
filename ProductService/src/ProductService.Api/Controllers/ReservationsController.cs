using Asp.Versioning;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProductService.Application.Reservations.Command.ConfirmReservation;
using ProductService.Application.Reservations.Command.ReleaseReservation;
using ProductService.Application.Reservations.Command.SetReservedQuantity;
using ProductService.Application.Reservations.Query.GetReservation;
using ProductService.Contracts.Reservations.Request;
using ProductService.Contracts.Reservations.Response;
using Shared.Api.Controllers;

namespace ProductService.Api.Controllers;

[ApiVersion(1)]
[Route("api/v{version:apiVersion}/reservations")]
public sealed class ReservationsController(ISender sender, IMapper mapper) : ApiController
{
    [HttpGet("{id:guid}")]
    [ProducesResponseType<ReservationResponse>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var reservation = await sender.Send(new GetReservationQuery(id), cancellationToken);

        return reservation.Match(value => Ok(mapper.Map<ReservationResponse>(value)), Problem);
    }

    [HttpPut("{id:guid}/products/{productId:guid}")]
    [ProducesResponseType<ReservationResponse>(StatusCodes.Status200OK)]
    public async Task<IActionResult> SetQuantity(
        Guid id,
        Guid productId,
        SetReservedQuantityRequest request,
        CancellationToken cancellationToken)
    {
        var reservation = await sender.Send(
            new SetReservedQuantityCommand(id, productId, request.Quantity!.Value),
            cancellationToken);

        return reservation.Match(value => Ok(mapper.Map<ReservationResponse>(value)), Problem);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Release(Guid id, CancellationToken cancellationToken)
    {
        var released = await sender.Send(new ReleaseReservationCommand(id), cancellationToken);

        return released.Match(_ => NoContent(), Problem);
    }

    [HttpPost("{id:guid}/confirm")]
    [ProducesResponseType<ReservationResponse>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Confirm(Guid id, CancellationToken cancellationToken)
    {
        var reservation = await sender.Send(new ConfirmReservationCommand(id), cancellationToken);

        return reservation.Match(value => Ok(mapper.Map<ReservationResponse>(value)), Problem);
    }
}
