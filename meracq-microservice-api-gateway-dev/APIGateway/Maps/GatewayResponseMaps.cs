using Mapster;
using System.Net;

namespace ApiGateway.Maps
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
