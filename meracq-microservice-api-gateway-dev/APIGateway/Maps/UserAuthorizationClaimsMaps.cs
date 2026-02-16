using ApiGateway.Schemas;
using Mapster;
using Meracq.Net.Sdk.Auth;

namespace ApiGateway.Maps
{
    public class UserAuthorizationClaimsMaps : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<UserAuthorizationClaims, UserIdentifier>()
                  .Map(dest => dest.UserId,
                       src => src.AuthId)
                  .Map(dest => dest.Email,
                       src => src.AuthEmail);
        }
    }
}
