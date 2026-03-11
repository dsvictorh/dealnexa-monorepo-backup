using BusinessLayer.Results;
using DataLayer.Database.Entities;
using Mapster;

namespace BusinessLayer.Maps
{
    public class DealUserMaps : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<DealUser, DealUserResult>()
                  .Map(dest => dest.DealUserId, src => src.Id)
                  .Map(dest => dest, src => src.AppUser);
        }
    }
}