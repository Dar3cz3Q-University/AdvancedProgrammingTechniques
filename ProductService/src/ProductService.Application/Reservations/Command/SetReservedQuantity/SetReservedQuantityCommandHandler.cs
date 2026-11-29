using ErrorOr;
using MediatR;
using ProductService.Application.Common.Interfaces.Persistence;
using ProductService.Domain.Common.Errors;
using ProductService.Domain.Products.ValueObjects;
using ProductService.Domain.Reservations;
using ProductService.Domain.Reservations.ValueObjects;
using Shared.Application.Persistence;

namespace ProductService.Application.Reservations.Command.SetReservedQuantity;

public sealed class SetReservedQuantityCommandHandler(
    IReservationRepository reservations,
    IProductRepository products,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : IRequestHandler<SetReservedQuantityCommand, ErrorOr<Reservation>>
{
    public async Task<ErrorOr<Reservation>> Handle(SetReservedQuantityCommand request, CancellationToken cancellationToken)
    {
        var product = await products.GetByIdAsync(ProductId.Create(request.ProductId), cancellationToken);

        if (product is null)
        {
            return Errors.Product.NotFound;
        }

        var now = timeProvider.GetUtcNow();
        var id = ReservationId.Create(request.ReservationId);
        var reservation = await reservations.GetByIdAsync(id, cancellationToken);

        if (reservation is null)
        {
            reservation = Reservation.Create(id, now);
            reservations.Add(reservation);
        }

        var set = reservation.SetQuantity(product, request.Quantity, now);

        if (set.IsError)
        {
            return set.Errors;
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return reservation;
    }
}
