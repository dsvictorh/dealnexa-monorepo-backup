using ApiGateway.SchemaInterfaces;
using ApiGateway.Schemas;
using Mapster;
using Meracq.Net.Sdk.Auth;

namespace ApiGateway.Maps
{
    public class UserAuthorizationClaimsMaps : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.When((srcType, destType, _) =>
                    srcType == typeof(UserAuthorizationClaims)
                    && typeof(IPaymentCustomer).IsAssignableFrom(destType))
                .Map(nameof(IPaymentCustomer.CustomerId),
                     (UserAuthorizationClaims src) => src.OrganizationId);

            config.NewConfig<UserAuthorizationClaims, UserIdentifier>()
                  .Map(dest => dest.UserId,
                       src => src.AuthId);
        }
    }
}
