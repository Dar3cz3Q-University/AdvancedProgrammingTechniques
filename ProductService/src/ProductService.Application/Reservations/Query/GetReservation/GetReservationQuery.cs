using ErrorOr;
using MediatR;
using ProductService.Domain.Reservations;

namespace ProductService.Application.Reservations.Query.GetReservation;

public sealed record GetReservationQuery(Guid ReservationId) : IRequest<ErrorOr<Reservation>>;
