using System.ComponentModel.DataAnnotations;

namespace ProductService.Contracts.Reservations.Request;

public sealed record SetReservedQuantityRequest([Required] int? Quantity);
