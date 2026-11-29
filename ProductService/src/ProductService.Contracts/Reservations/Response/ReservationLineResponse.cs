namespace ProductService.Contracts.Reservations.Response;

public sealed record ReservationLineResponse(Guid ProductId, int Quantity);
