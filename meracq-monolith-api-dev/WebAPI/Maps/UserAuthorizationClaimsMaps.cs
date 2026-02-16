using BusinessLayer.Commands;
using Mapster;
using Meracq.Net.Sdk.Auth;

namespace WebApi.Maps
{
    public class UserAuthorizationClaimsMaps : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.When((srcType, destType, _) =>
                    srcType == typeof(UserAuthorizationClaims) &&
                    typeof(OrganizationAdminCommandsBase).IsAssignableFrom(destType))
                .Map(nameof(OrganizationAdminCommandsBase.CommandAppUserId),
                     (UserAuthorizationClaims src) => src.AppUserId)
                .Map(nameof(OrganizationAdminCommandsBase.CommandOrganizationOwnerId),
                     (UserAuthorizationClaims src) => src.OrganizationOwnerId);
        }
    }
}
