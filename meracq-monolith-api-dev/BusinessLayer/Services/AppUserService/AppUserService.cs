using BusinessLayer.Commands;
using BusinessLayer.Results;
using DataLayer.Extensions;
using DataLayer.Repositories;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace BusinessLayer.Services
{
    internal class AppUserService : IAppUserService
    {
        private readonly IRepositoryContext _context;

        public AppUserService(IRepositoryContext context)
        {
            this._context = context;
        }

        public async Task<ServiceResponse<PaginatedResult<AppUserResult>>> ListPaginatedAppUsers(ListPaginatedAppUsers command)
        {
            var response = new ServiceResponse<PaginatedResult<AppUserResult>>();
            var search = command.Search?.ToLower();

            var (items, page) = await this._context.AppUser.Query
                    .Where(au => 
                        (!command.ExcludedOrganizationId.HasValue 
                        || !this._context.OrganizationMember.Query.Any(om => om.AppUserId == au.Id 
                            && om.OrganizationId == command.ExcludedOrganizationId))
                        && (string.IsNullOrEmpty(search) 
                        || (au.Username.ToLower().Contains(search)
                            || au.AuthName.ToLower().Contains(search)
                            || au.AuthEmail.ToLower().Contains(search))))
                    .OrderBy(au => au.AuthName)
                    .ThenBy(au => au.Username)
                    .ThenBy(au => au.AuthEmail)
                    .AsNoTracking()
                    .ToPaginatedResultAsync(command.Page, command.Size);

            response.Value = new PaginatedResult<AppUserResult>
            {
                Items = items.Select(om => om.Adapt<AppUserResult>()).ToList(),
                Page = page
            };
            return response;
        }
    }
}
