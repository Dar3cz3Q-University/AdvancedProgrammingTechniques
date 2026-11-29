using ErrorOr;
using MediatR;
using ProductService.Application.Common.Interfaces.Persistence;
using ProductService.Domain.Common.Errors;
using ProductService.Domain.Reservations;
using ProductService.Domain.Reservations.ValueObjects;
using Shared.Application.Persistence;

namespace ProductService.Application.Reservations.Command.ConfirmReservation;

public sealed class ConfirmReservationCommandHandler(
    IReservationRepository reservations,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : IRequestHandler<ConfirmReservationCommand, ErrorOr<Reservation>>
{
    public async Task<ErrorOr<Reservation>> Handle(ConfirmReservationCommand request, CancellationToken cancellationToken)
    {
        var reservation = await reservations.GetByIdAsync(ReservationId.Create(request.ReservationId), cancellationToken);

        if (reservation is null)
        {
            return Errors.Reservation.NotFound;
        }

        reservation.Confirm(timeProvider.GetUtcNow());
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return reservation;
    }
}
