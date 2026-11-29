using ProductService.Domain.Reservations;
using ProductService.Domain.Reservations.ValueObjects;

namespace ProductService.Application.Common.Interfaces.Persistence;

public interface IReservationRepository
{
    Task<Reservation?> GetByIdAsync(ReservationId id, CancellationToken cancellationToken);

    void Add(Reservation reservation);

    void Remove(Reservation reservation);
}
