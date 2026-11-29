using ErrorOr;
using MediatR;
using ProductService.Application.Common.Interfaces.Persistence;
using ProductService.Domain.Common.Errors;
using ProductService.Domain.Reservations;
using ProductService.Domain.Reservations.ValueObjects;

namespace ProductService.Application.Reservations.Query.GetReservation;

public sealed class GetReservationQueryHandler(IReservationRepository reservations)
    : IRequestHandler<GetReservationQuery, ErrorOr<Reservation>>
{
    public async Task<ErrorOr<Reservation>> Handle(GetReservationQuery request, CancellationToken cancellationToken)
    {
        var reservation = await reservations.GetByIdAsync(ReservationId.Create(request.ReservationId), cancellationToken);

        return reservation is null ? Errors.Reservation.NotFound : reservation;
    }
}
