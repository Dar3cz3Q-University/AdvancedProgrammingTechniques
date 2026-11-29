using ErrorOr;
using MediatR;
using ProductService.Domain.Reservations;
using Shared.Application.Behaviors;

namespace ProductService.Application.Reservations.Command.SetReservedQuantity;

public sealed record SetReservedQuantityCommand(Guid ReservationId, Guid ProductId, int Quantity)
    : IRequest<ErrorOr<Reservation>>, IRetriedOnConcurrencyConflict;
