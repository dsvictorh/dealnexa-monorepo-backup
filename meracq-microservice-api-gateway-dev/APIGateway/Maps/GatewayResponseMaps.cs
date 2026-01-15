using Mapster;
using System.Net;

namespace APIGateway.Maps
{
    public class GatewayResponseMaps : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<GatewayResponse, ApiResponse>()
                  .Map(dest => dest.StatusCode,
                       src => src.StatusCode ?? HttpStatusCode.OK);
        }

    }
}
