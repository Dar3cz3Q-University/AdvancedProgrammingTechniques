namespace ProductService.Contracts.Reservations.Response;

public sealed record ReservationResponse(Guid Id, string Status, List<ReservationLineResponse> Lines);
