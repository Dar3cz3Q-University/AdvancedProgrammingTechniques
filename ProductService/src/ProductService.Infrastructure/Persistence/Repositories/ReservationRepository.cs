using Microsoft.EntityFrameworkCore;
using ProductService.Application.Common.Interfaces.Persistence;
using ProductService.Domain.Reservations;
using ProductService.Domain.Reservations.ValueObjects;

namespace ProductService.Infrastructure.Persistence.Repositories;

internal sealed class ReservationRepository(AppDbContext context) : IReservationRepository
{
    public Task<Reservation?> GetByIdAsync(ReservationId id, CancellationToken cancellationToken) =>
        context.Reservations.FirstOrDefaultAsync(reservation => reservation.Id == id, cancellationToken);

    public void Add(Reservation reservation) => context.Reservations.Add(reservation);

    public void Remove(Reservation reservation) => context.Reservations.Remove(reservation);
}
