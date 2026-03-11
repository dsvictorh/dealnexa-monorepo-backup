using BusinessLayer.Commands;
using BusinessLayer.Results;
using DataLayer.Database.Entities;
using DataLayer.Extensions;
using DataLayer.Repositories;
using Mapster;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace BusinessLayer.Services
{
    internal class AppUserService : IAppUserService
    {
        private readonly IRepositoryContext _context;

        public AppUserService(IRepositoryContext context)
        {
            this._context = context;
        }

        public async Task<bool> AppUserExists(Expression<Func<AppUser, bool>> query)
        {
            return await this._context.AppUser.Query.AnyAsync(query);
        }

        public async Task<PaginatedResult<AppUserResult>> ListPaginatedAppUsers(ListPaginatedAppUsers command)
        {
            var search = command.Search?.ToLower();

            var (items, page) = await this._context.AppUser.Query
                    .Where(au =>
                        (string.IsNullOrEmpty(search)
                        || (au.Username.ToLower().Contains(search)
                            || au.AuthName.ToLower().Contains(search)
                            || au.AuthEmail.ToLower().Contains(search)))
                        && (!command.ExcludedOrganizationId.HasValue
                            || !this._context.OrganizationMember.Query.Any(om => om.AppUserId == au.Id
                                && om.OrganizationId == command.ExcludedOrganizationId))
                        && (!command.ExcludedDealId.HasValue
                            || !this._context.DealUser.Query.Any(dm => dm.AppUserId == au.Id
                                && dm.DealId == command.ExcludedDealId))
                    )
                    .OrderBy(au => au.AuthName)
                    .ThenBy(au => au.Username)
                    .ThenBy(au => au.AuthEmail)
                    .AsNoTracking()
                    .ToPaginatedResultAsync(command.Page, command.Size);

            var result = new PaginatedResult<AppUserResult>
            {
                Items = items.Select(om => om.Adapt<AppUserResult>()).ToList(),
                Page = page
            };

            return result;
        }

        public async Task<AppUserResult?> GetAppUser(GetAppUser command)
        {
            var appUser = await this._context.AppUser.Query
                .AsNoTracking()
                .FirstOrDefaultAsync(au => au.Id == command.AppUserId);

            if (appUser == null)
            {
                return null;
            }

            var result = appUser.Adapt<AppUserResult>();
            return result;
        }

        public async Task<AppUserResult> UpdateAppUserInfo(UpdateAppUserInfo command)
        {
            var appUser = await this._context.AppUser.Query
                 .FirstOrDefaultAsync(au => au.Id == command.AppUserId)
                 ?? throw new InvalidOperationException($"AppUser synchronization error: User with AppUserId={command.AppUserId} does not exist in database. This indicates the user was authenticated but not synced to the local database.");

            var authEmailExists = await this._context.AppUser.Query
                .AnyAsync(au => au.AuthEmail == command.AuthEmail && au.Id != appUser.Id);
            if (authEmailExists)
            {
                throw new InvalidOperationException($"AppUser synchronization conflict: Email '{command.AuthEmail}' already exists for a different user (AppUserId={command.AppUserId}). Check authentication provider data consistency.");
            }

            command.Adapt(appUser);
            this._context.AppUser.Update(appUser);
            await this._context.SaveChangesAsync();

            var result = appUser.Adapt<AppUserResult>();
            return result;
        }

        public async Task<AppUserResult?> UpdateAppUserUsername(UpdateAppUserUsername command)
        {
            var appUser = await this._context.AppUser.Query
                .FirstOrDefaultAsync(au => au.Id == command.AppUserId);

            if (appUser == null)
            {
                return null;
            }

            command.Adapt(appUser);
            this._context.AppUser.Update(appUser);
            await this._context.SaveChangesAsync();

            var result = appUser.Adapt<AppUserResult>();
            return result;
        }
    }
}
