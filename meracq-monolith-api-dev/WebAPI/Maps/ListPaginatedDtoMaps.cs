using BusinessLayer.Commands;
using Mapster;
using WebApi.DataTransferObjects;

namespace WebApi.Maps
{
    public class ListPaginatedDtoClaimsMaps : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.When((srcType, destType, _) =>
                   typeof(FilterPaginatedDto).IsAssignableFrom(srcType)
                   && typeof(ListPaginatedCommand).IsAssignableFrom(destType))
               .Map(nameof(ListPaginatedCommand.Page),
                    (FilterPaginatedDto src) => src.Page ?? 1)
               .Map(nameof(ListPaginatedCommand.Size),
                    (FilterPaginatedDto src) => src.Size ?? 10);

            config.When((srcType, destType, _) =>
                   typeof(FilterPaginatedDto).IsAssignableFrom(srcType)
                   && typeof(ListAuthorizedPaginatedCommand).IsAssignableFrom(destType))
               .Map(nameof(ListAuthorizedPaginatedCommand.Page),
                    (FilterPaginatedDto src) => src.Page ?? 1)
               .Map(nameof(ListAuthorizedPaginatedCommand.Size),
                    (FilterPaginatedDto src) => src.Size ?? 10);
        }
    }
}
