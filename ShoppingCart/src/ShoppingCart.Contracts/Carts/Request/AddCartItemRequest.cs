using System.ComponentModel.DataAnnotations;

namespace ShoppingCart.Contracts.Carts.Request;

public sealed record AddCartItemRequest([Required] Guid? ProductId, int Quantity = 1);
