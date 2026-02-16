using BusinessLayer.Commands;
using BusinessLayer.Results;

namespace BusinessLayer.Services
{
    public interface IAppUserService
    {
        Task<ServiceResponse<PaginatedResult<AppUserResult>>> ListPaginatedAppUsers(ListPaginatedAppUsers command);
    }
}
