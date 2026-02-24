using BusinessLayer.Models;
using BusinessLayer.Results;
using Mapster;

namespace BusinessLayer.Maps
{
    public class UserOrganizationModelMaps : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<UserOrganizationModel, UserOrganizationResult>()
                  .Map(dest => dest,
                       src => src.Organization)
                  .Map(dest => dest.OrganizationRole,
                       src => src.OrganizationRole);
        }
    }
}
