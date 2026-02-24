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
                   typeof(ListPaginatedDto).IsAssignableFrom(srcType)
                   && typeof(PaginationCommandsBase).IsAssignableFrom(destType))
               .Map(nameof(PaginationCommandsBase.Page),
                    (ListPaginatedDto src) => src.Page ?? 1)
               .Map(nameof(PaginationCommandsBase.Size),
                    (ListPaginatedDto src) => src.Size ?? 10);

            config.When((srcType, destType, _) =>
                   typeof(ListPaginatedDto).IsAssignableFrom(srcType)
                   && typeof(AuthorizedPaginationCommandsBase).IsAssignableFrom(destType))
               .Map(nameof(AuthorizedPaginationCommandsBase.Page),
                    (ListPaginatedDto src) => src.Page ?? 1)
               .Map(nameof(AuthorizedPaginationCommandsBase.Size),
                    (ListPaginatedDto src) => src.Size ?? 10);
        }
    }
}
