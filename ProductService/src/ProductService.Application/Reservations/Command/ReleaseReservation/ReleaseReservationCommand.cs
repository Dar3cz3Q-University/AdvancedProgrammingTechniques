using ErrorOr;
using MediatR;
using Shared.Application.Behaviors;

namespace ProductService.Application.Reservations.Command.ReleaseReservation;

public sealed record ReleaseReservationCommand(Guid ReservationId) : IRequest<ErrorOr<Deleted>>, IRetriedOnConcurrencyConflict;
