using ErrorOr;
using ProductService.Domain.Common.Errors;
using ProductService.Domain.Products;
using ProductService.Domain.Products.ValueObjects;
using ProductService.Domain.Reservations.ValueObjects;
using Shared.Domain.Models;

namespace ProductService.Domain.Reservations;

public sealed class Reservation : Entity<ReservationId>
{
    private readonly List<ReservationLine> _lines = [];

    private Reservation(ReservationId id, DateTimeOffset createdAt)
        : base(id)
    {
        CreatedAt = createdAt;
        UpdatedAt = createdAt;
        Status = ReservationStatus.Active;
    }

    public ReservationStatus Status { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    // Set by every change, so the reservation row changes even when only its lines do.
    public DateTimeOffset UpdatedAt { get; private set; }

    public IReadOnlyList<ReservationLine> Lines => _lines.AsReadOnly();

    public static Reservation Create(ReservationId id, DateTimeOffset now) => new(id, now.ToUniversalTime());

    // Sets the reserved quantity rather than adding to it, so repeating the same request (e.g. when the
    // caller retries) never takes more pieces from stock.
    public ErrorOr<Success> SetQuantity(Product product, int quantity, DateTimeOffset now)
    {
        var active = EnsureActive();

        if (active.IsError)
        {
            return active.Errors;
        }

        if (quantity < 0)
        {
            return Errors.Reservation.NegativeQuantity;
        }

        var line = FindLine(product.Id);
        var difference = quantity - (line?.Quantity ?? 0);

        if (difference == 0)
        {
            return Result.Success;
        }

        if (difference > 0)
        {
            var reserved = product.Reserve(difference);

            if (reserved.IsError)
            {
                return reserved.Errors;
            }
        }
        else
        {
            product.Release(-difference);
        }

        if (line is null)
        {
            _lines.Add(new ReservationLine(product.Id, quantity));
        }
        else if (quantity == 0)
        {
            _lines.Remove(line);
        }
        else
        {
            line.SetQuantity(quantity);
        }

        UpdatedAt = now.ToUniversalTime();

        return Result.Success;
    }

    // Returns the reserved pieces to stock; products deleted in the meantime are skipped.
    public ErrorOr<Success> Release(IReadOnlyCollection<Product> products)
    {
        var active = EnsureActive();

        if (active.IsError)
        {
            return active.Errors;
        }

        foreach (var line in _lines)
        {
            products.FirstOrDefault(product => product.Id == line.ProductId)?.Release(line.Quantity);
        }

        _lines.Clear();

        return Result.Success;
    }

    public void Confirm(DateTimeOffset now)
    {
        if (Status == ReservationStatus.Confirmed)
        {
            return;
        }

        Status = ReservationStatus.Confirmed;
        UpdatedAt = now.ToUniversalTime();
    }

    private ErrorOr<Success> EnsureActive() =>
        Status == ReservationStatus.Active ? Result.Success : Errors.Reservation.Confirmed;

    private ReservationLine? FindLine(ProductId productId) => _lines.Find(line => line.ProductId == productId);
}
