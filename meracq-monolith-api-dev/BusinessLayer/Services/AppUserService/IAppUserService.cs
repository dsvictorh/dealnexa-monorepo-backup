using BusinessLayer.Commands;
using BusinessLayer.Results;
using DataLayer.Database.Entities;
using System.Linq.Expressions;

namespace BusinessLayer.Services
{
    public interface IAppUserService
    {
        Task<bool> AppUserExists(Expression<Func<AppUser, bool>> query);
        Task<PaginatedResult<AppUserResult>> ListPaginatedAppUsers(ListPaginatedAppUsers command);
        Task<AppUserResult?> GetAppUser(GetAppUser command);
        Task<AppUserResult> UpdateAppUserInfo(UpdateAppUserInfo command);
        Task<AppUserResult?> UpdateAppUserUsername(UpdateAppUserUsername command);
    }
}
