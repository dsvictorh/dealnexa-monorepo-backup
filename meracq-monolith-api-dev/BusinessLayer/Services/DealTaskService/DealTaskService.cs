using BusinessLayer.Commands;
using BusinessLayer.Constants;
using BusinessLayer.Results;
using DataLayer.Constants;
using DataLayer.Database.Entities;
using DataLayer.Repositories;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace BusinessLayer.Services
{
    internal class DealTaskService : IDealTaskService
    {
        private readonly IRepositoryContext _context;

        public DealTaskService(IRepositoryContext context)
        {
            this._context = context;
        }

        public async Task<List<DealTaskResult>> ListDealTasks(AuthorizeCommand command)
        {
            var dealTasks = await this._context.DealTask.Query
                    .Include(dm => dm.DealTaskStatus)
                    .Include(dm => dm.UpdatedByAppUser)
                    .Where(dm => dm.DealId == command.Claims.DealId)
                    .OrderBy(dm => dm.DueDate)
                    .ThenBy(dm => dm.DealTaskStatusId)
                    .AsNoTracking()
                    .ToListAsync();

            var result = dealTasks.Adapt<List<DealTaskResult>>();
            return result;
        }

        public async Task<DealTaskResult?> InsertDealTask(InsertDealTask command, Dictionary<string, List<string>> forbiddenOperationMessages)
        {
            var dealTask = command.Adapt<DealTask>();
            dealTask.DealId = command.Claims.DealId!.Value;
            dealTask.UpdatedByAppUserId = command.Claims.AppUserId;
            dealTask.UpdatedOn = DateTime.UtcNow;

            var nonUpdateDeal = await this._context.Deal.Query
                .FirstOrDefaultAsync(d => d.Id == command.Claims.DealId
                    && Deals.NonUpdateStatusses.Contains(d.DealStatusId));

            if (nonUpdateDeal != null)
            {
                var forbiddenStatus = EntityValues.DealStatuses[nonUpdateDeal.DealStatusId];
                forbiddenOperationMessages.Add(Messages.GLOBAL_ERROR_KEY, [$"Task cannot be created while deal is in its current status: {forbiddenStatus.Name.ToLower()}"]);
                return null;
            }

            var appUser = await this._context.AppUser.Query
                .FirstOrDefaultAsync(au => au.Id == command.Claims.AppUserId
                    && this._context.Deal.Query.Any(
                        d => d.OrganizationMember.AppUserId == au.Id && d.Id == command.Claims.DealId
                        || this._context.DealUser.Query.Any(du => du.AppUserId == au.Id && du.DealId == d.Id)
                        || this._context.OrganizationCompanyMember.Query.Any(ocm => ocm.OrganizationCompanyId == d.OrganizationCompanyId
                            && !ocm.OrganizationCompany.IsDeleted
                            && ocm.OrganizationMember.AppUserId == au.Id
                            && !ocm.OrganizationMember.IsSuspended)
                        || this._context.OrganizationCompanyTeam.Query.Any(oct => oct.OrganizationCompanyId == d.OrganizationCompanyId
                            && !oct.OrganizationCompany.IsDeleted
                            && this._context.OrganizationTeamMember.Query.Any(otm => otm.OrganizationTeamId == oct.OrganizationTeamId
                                && otm.OrganizationMember.AppUserId == au.Id
                                && !otm.OrganizationMember.IsSuspended))
                    )
                );

            if (appUser == null)
            {
                forbiddenOperationMessages.Add(Messages.GLOBAL_ERROR_KEY, [$"Assigned user does not exist"]);
                return null;
            }

            this._context.DealTask.Insert(dealTask);
            await this._context.SaveChangesAsync();

            await this._context.Entry(dealTask).Reference(dm => dm.UpdatedByAppUser).LoadAsync();
            dealTask.DealTaskStatus = EntityValues.DealTaskStatuses[dealTask.DealTaskStatusId];
            dealTask.AppUser = appUser;

            var result = dealTask.Adapt<DealTaskResult>();
            return result;
        }

        public async Task<DealTaskResult?> UpdateDealTask(UpdateDealTask command, Dictionary<string, List<string>> forbiddenOperationMessages)
        {
            var dealTask = await _context.DealTask.Query
                .Include(dt => dt.AppUser)
                .FirstOrDefaultAsync(dt => dt.Id == command.DealTaskId
                    && dt.DealId == command.Claims.DealId);

            if (dealTask == null)
            {
                return null;
            }

            var nonUpdateDeal = await this._context.Deal.Query
                .FirstOrDefaultAsync(d => d.Id == command.Claims.DealId
                    && Deals.NonUpdateStatusses.Contains(d.DealStatusId));

            if (nonUpdateDeal != null)
            {
                var forbiddenStatus = EntityValues.DealStatuses[nonUpdateDeal.DealStatusId];
                forbiddenOperationMessages.Add(Messages.GLOBAL_ERROR_KEY, [$"Task cannot be updated while deal is in its current status: {forbiddenStatus.Name.ToLower()}"]);
                return null;
            }



            command.Adapt(dealTask);
            dealTask.UpdatedByAppUserId = command.Claims.AppUserId;
            dealTask.UpdatedOn = DateTime.UtcNow;
            if (command.AppUserId != dealTask.AppUserId)
            {
                var appUser = await this._context.AppUser.Query
                    .FirstOrDefaultAsync(au => au.Id == command.Claims.AppUserId
                        && this._context.Deal.Query.Any(
                            d => d.OrganizationMember.AppUserId == au.Id && d.Id == command.Claims.DealId
                            || this._context.DealUser.Query.Any(du => du.AppUserId == au.Id && du.DealId == d.Id)
                            || this._context.OrganizationCompanyMember.Query.Any(ocm => ocm.OrganizationCompanyId == d.OrganizationCompanyId
                                && !ocm.OrganizationCompany.IsDeleted
                                && ocm.OrganizationMember.AppUserId == au.Id
                                && !ocm.OrganizationMember.IsSuspended)
                            || this._context.OrganizationCompanyTeam.Query.Any(oct => oct.OrganizationCompanyId == d.OrganizationCompanyId
                                && !oct.OrganizationCompany.IsDeleted
                                && this._context.OrganizationTeamMember.Query.Any(otm => otm.OrganizationTeamId == oct.OrganizationTeamId
                                    && otm.OrganizationMember.AppUserId == au.Id
                                    && !otm.OrganizationMember.IsSuspended))
                        )
                    );

                if (appUser == null)
                {
                    forbiddenOperationMessages.Add(Messages.GLOBAL_ERROR_KEY, [$"Assigned user does not exist"]);
                    return null;
                }

                dealTask.AppUser = appUser;
            }

            this._context.DealTask.Update(dealTask);
            await this._context.SaveChangesAsync();

            await this._context.Entry(dealTask).Reference(dm => dm.UpdatedByAppUser).LoadAsync();
            dealTask.DealTaskStatus = EntityValues.DealTaskStatuses[dealTask.DealTaskStatusId];

            var result = dealTask.Adapt<DealTaskResult>();
            return result;
        }

        public async Task<DealTaskResult?> DeleteDealTask(DeleteDealTask command, Dictionary<string, List<string>> forbiddenOperationMessages)
        {
            var dealTask = await _context.DealTask.Query
                .Include(dm => dm.DealTaskStatus)
                .Include(dm => dm.UpdatedByAppUser)
                .FirstOrDefaultAsync(dm => dm.Id == command.DealTaskId
                    && dm.DealId == command.Claims.DealId);

            if (dealTask == null)
            {
                return null;
            }

            var nonUpdateDeal = await this._context.Deal.Query
                .FirstOrDefaultAsync(d => d.Id == command.Claims.DealId
                    && Deals.NonUpdateStatusses.Contains(d.DealStatusId));

            if (nonUpdateDeal != null)
            {
                var forbiddenStatus = EntityValues.DealStatuses[nonUpdateDeal.DealStatusId];
                forbiddenOperationMessages.Add(Messages.GLOBAL_ERROR_KEY, [$"Task cannot be deleted while deal is in its current status: {forbiddenStatus.Name.ToLower()}"]);
                return null;
            }

            this._context.DealTask.Delete(dealTask);
            await this._context.SaveChangesAsync();

            var result = dealTask.Adapt<DealTaskResult>();
            return result;
        }
    }
}
