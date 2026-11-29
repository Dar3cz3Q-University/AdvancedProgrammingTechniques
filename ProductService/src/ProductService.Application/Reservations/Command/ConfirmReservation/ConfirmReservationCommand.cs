using ErrorOr;
using MediatR;
using ProductService.Domain.Reservations;
using Shared.Application.Behaviors;

namespace ProductService.Application.Reservations.Command.ConfirmReservation;

public sealed record ConfirmReservationCommand(Guid ReservationId)
    : IRequest<ErrorOr<Reservation>>, IRetriedOnConcurrencyConflict;
