using BusinessLayer.Models;
using BusinessLayer.Results;
using Mapster;

namespace BusinessLayer.Maps
{
    public class DealOrganizationMemberModelMaps : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<DealOrganizationMemberModel, DealOrganizationMemberResult>()
                  .Map(dest => dest, src => src.AppUser);
        }
    }
}