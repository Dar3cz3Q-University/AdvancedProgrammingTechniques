using Mapster;
using ProductService.Contracts.Reservations.Response;
using ProductService.Domain.Reservations;

namespace ProductService.Api.Common.Mapping;

public sealed class ReservationMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Reservation, ReservationResponse>()
            .Map(dest => dest.Id, src => src.Id.Value)
            .Map(dest => dest.Status, src => src.Status.ToString());

        config.NewConfig<ReservationLine, ReservationLineResponse>()
            .Map(dest => dest.ProductId, src => src.ProductId.Value);
    }
}
