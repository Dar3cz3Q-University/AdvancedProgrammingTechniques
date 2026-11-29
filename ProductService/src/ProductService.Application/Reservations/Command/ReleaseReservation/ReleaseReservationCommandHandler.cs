using ErrorOr;
using MediatR;
using ProductService.Application.Common.Interfaces.Persistence;
using ProductService.Domain.Reservations.ValueObjects;
using Shared.Application.Persistence;

namespace ProductService.Application.Reservations.Command.ReleaseReservation;

public sealed class ReleaseReservationCommandHandler(
    IReservationRepository reservations,
    IProductRepository products,
    IUnitOfWork unitOfWork) : IRequestHandler<ReleaseReservationCommand, ErrorOr<Deleted>>
{
    public async Task<ErrorOr<Deleted>> Handle(ReleaseReservationCommand request, CancellationToken cancellationToken)
    {
        var reservation = await reservations.GetByIdAsync(ReservationId.Create(request.ReservationId), cancellationToken);

        // Already released (or never created): releasing again has nothing to do.
        if (reservation is null)
        {
            return Result.Deleted;
        }

        var reservedProducts = await products.ListByIdsAsync(
            reservation.Lines.Select(line => line.ProductId).ToList(),
            cancellationToken);
        var released = reservation.Release(reservedProducts);

        if (released.IsError)
        {
            return released.Errors;
        }

        reservations.Remove(reservation);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Deleted;
    }
}
