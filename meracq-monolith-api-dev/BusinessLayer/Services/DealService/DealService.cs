using BusinessLayer.Commands;
using BusinessLayer.Constants;
using BusinessLayer.Enums;
using BusinessLayer.Results;
using DataLayer.Constants;
using DataLayer.Database.Entities;
using DataLayer.Repositories;
using Mapster;
using Meracq.Net.Sdk.Auth;
using Microsoft.EntityFrameworkCore;

namespace BusinessLayer.Services
{
    internal class DealService : IDealService
    {
        private readonly IRepositoryContext _context;

        public DealService(IRepositoryContext context)
        {
            this._context = context;
        }

        public async Task<List<UserDealResult>> ListUserDeals(ListUserDeals command)
        {
            var deals = await this._context.Deal.Query
                .Include(d => d.OrganizationMember.AppUser)
                .Include(d => d.OrganizationCompany)
                .Include(d => d.DealPriority)
                .Include(d => d.DealIndustry)
                .Include(d => d.DealProgress)
                .Include(d => d.DealStatus)
                .Where(d => d.OrganizationCompany.OrganizationId == command.Claims.OrganizationId
                    && !d.OrganizationCompany.IsDeleted
                    && (command.DealStatusId.Length == 0
                        || command.DealStatusId.Contains(d.DealStatusId))
                    &&
                    (
                        // User is organizaton owner
                        d.OrganizationCompany.Organization.AppUserId == command.Claims.AppUserId

                        // User is organization member
                        || this._context.OrganizationMember.Query.Any(om =>
                            om.OrganizationId == d.OrganizationCompany.OrganizationId
                            && om.AppUserId == command.Claims.AppUserId
                            && !om.IsSuspended
                            &&
                            (
                                //User is organization admin
                                om.OrganizationRoleId <= (int)OrganizationRoles.Admin

                                // User is deal owner
                                || d.OrganizationMemberId == om.Id

                                // As team member of team assigned to company
                                || this._context.OrganizationCompanyTeam.Query.Any(oct =>
                                    oct.OrganizationCompanyId == d.OrganizationCompanyId
                                    && this._context.OrganizationTeamMember.Query.Any(otm =>
                                        otm.OrganizationTeamId == oct.OrganizationTeamId
                                        && otm.OrganizationMemberId == om.Id))

                                // As member assigned to company
                                || this._context.OrganizationCompanyMember.Query.Any(ocm =>
                                    ocm.OrganizationCompanyId == d.OrganizationCompanyId
                                    && ocm.OrganizationMemberId == om.Id)
                             ))

                        // User is a deal user
                        || this._context.DealUser.Query.Any(du => du.DealId == d.Id
                                && du.AppUserId == command.Claims.AppUserId)
                    )
                )
                .ToListAsync();

            var result = deals.Adapt<List<UserDealResult>>();
            return result;
        }

        public async Task<WorkspaceDealResult?> GetWorkspaceDeal(GetWorkspaceDeal command)
        {
            var deal = await this._context.Deal.Query
                .Include(d => d.OrganizationMember.AppUser)
                .Include(d => d.OrganizationCompany)
                .Include(d => d.DealPriority)
                .Include(d => d.DealIndustry)
                .Include(d => d.DealProgress)
                .Include(d => d.DealStatus)
                .FirstOrDefaultAsync(d => d.Id == command.DealId
                    && d.OrganizationCompany.OrganizationId == command.Claims.OrganizationId
                    && d.DealStatusId != (int)DealStatuses.Archived);

            if (deal == null)
            {
                return null;
            }

            var companyRoleId = await this._context.OrganizationCompanyMember.Query
                .Where(ocm => ocm.OrganizationCompanyId == deal.OrganizationCompanyId
                    && ocm.OrganizationMember.AppUserId == command.AppUserId
                    && !ocm.OrganizationCompany.IsDeleted
                 )
                .Select(ocm => (int?)ocm.OrganizationCompanyRoleId)
                .Union(this._context.OrganizationTeamMember.Query
                    .Where(otm => otm.OrganizationMember.AppUserId == command.AppUserId
                        && this._context.OrganizationCompanyTeam.Query.Any(oct => oct.OrganizationTeamId == otm.Id))
                    .Select(otm => (int?)otm.OrganizationCompanyRoleId)
                 ).MaxAsync();

            var organizationCompanyRole = EntityValues.OrganizationCompanyRoles.GetValueOrDefault(companyRoleId ?? 0);

            var dealPermissions = await this._context.DealUserPermission.Query
                .Where(dup => dup.DealUser.DealId == command.DealId
                    && dup.DealUser.AppUserId == command.AppUserId
                 )
                .Select(dup => dup.DealPermissionId)
                .ToListAsync();

            var result = deal.Adapt<WorkspaceDealResult>();
            result.OrganizationCompanyRole = organizationCompanyRole.Adapt<OrganizationCompanyRoleResult>();
            result.DealPemissions = dealPermissions;

            return result;
        }

        public async Task<DealResult?> InsertDeal(InsertDeal command, Dictionary<string, List<string>> forbiddenOperationMessages)
        {
            var deal = command.Adapt<Deal>();

            var organizationCompany = this._context.OrganizationCompany.Query
                .FirstOrDefault(oc => oc.Id == deal.OrganizationCompanyId && oc.OrganizationId == command.Claims.OrganizationId);

            if (organizationCompany == null)
            {
                forbiddenOperationMessages.Add(Messages.GLOBAL_ERROR_KEY, ["Portfolio company needs to belong to the organization on which this deal is being created"]);
                return null;
            }

            var organizationMember = this._context.OrganizationMember.Query
                .Include(om => om.AppUser)
                .FirstOrDefault(om => om.Id == deal.OrganizationMemberId && om.OrganizationId == command.Claims.OrganizationId);

            if (organizationMember == null)
            {
                forbiddenOperationMessages.Add(Messages.GLOBAL_ERROR_KEY, ["Deal owner needs to belong to the organization on which this deal is being created"]);
                return null;
            }

            this._context.Deal.Insert(deal);
            await this._context.SaveChangesAsync();

            deal.OrganizationMember = organizationMember;
            deal.OrganizationCompany = organizationCompany;
            deal.DealPriority = EntityValues.DealPriorities[deal.DealPriorityId];
            deal.DealIndustry = EntityValues.DealIndustries[deal.DealIndustryId];
            deal.DealProgress = EntityValues.DealProgresses[deal.DealProgressId];
            deal.DealStatus = EntityValues.DealStatuses[deal.DealStatusId];

            var result = deal.Adapt<DealResult>();
            return result;
        }

        public async Task<DealResult?> UpdateDealInfo(UpdateDealInfo command, Dictionary<string, List<string>> forbiddenOperationMessages)
        {
            var deal = await _context.Deal.Query
                .Include(d => d.OrganizationMember.AppUser)
                .Include(d => d.OrganizationCompany)
                .FirstOrDefaultAsync(d => d.Id == command.DealId
                    && d.OrganizationCompany.OrganizationId == command.Claims.OrganizationId);

            if (deal == null)
            {
                return null;
            }

            if (Deals.NonUpdateStatusses.Contains(deal.DealStatusId))
            {
                var forbiddenStatus = EntityValues.DealStatuses[deal.DealStatusId];
                forbiddenOperationMessages.Add(Messages.GLOBAL_ERROR_KEY, [$"Deal cannot be updated while in its current status: {forbiddenStatus.Name.ToLower()}"]);
                return null;
            }

            if (deal.DealProgressId == EntityValues.DealProgresses.Count)
            {
                var forbiddenProgress = EntityValues.DealProgresses[deal.DealProgressId];
                forbiddenOperationMessages.Add(Messages.GLOBAL_ERROR_KEY, [$"Deal cannot be updated while in its current stage: {forbiddenProgress.Name}"]);
                return null;
            }

            command.Adapt(deal);
            if (command.OrganizationMemberId != deal.OrganizationMemberId)
            {
                var organizationMember = this._context.OrganizationMember.Query
                    .Include(om => om.AppUser)
                    .FirstOrDefault(om => om.Id == deal.OrganizationMemberId
                        && om.OrganizationId == command.Claims.OrganizationId);

                if (organizationMember == null)
                {
                    forbiddenOperationMessages.Add(Messages.GLOBAL_ERROR_KEY, ["Deal owner needs to belong to the deal's organization"]);
                    return null;
                }

                if (organizationMember.IsSuspended)
                {
                    forbiddenOperationMessages.Add(Messages.GLOBAL_ERROR_KEY, ["Organization member is suspended. Cannot add as deal owner"]);
                    return null;
                }

                deal.OrganizationMember = organizationMember;
            }

            this._context.Deal.Update(deal);
            await this._context.SaveChangesAsync();

            deal.DealPriority = EntityValues.DealPriorities[deal.DealPriorityId];
            deal.DealIndustry = EntityValues.DealIndustries[deal.DealIndustryId];
            deal.DealProgress = EntityValues.DealProgresses[deal.DealProgressId];
            deal.DealStatus = EntityValues.DealStatuses[deal.DealStatusId];

            var result = deal.Adapt<DealResult>();
            return result;
        }

        public async Task<DealStatusResult?> PauseDeal(TransitionDeal command, Dictionary<string, List<string>> forbiddenOperationMessages)
        {
            var deal = await _context.Deal.Query
                .FirstOrDefaultAsync(d => d.Id == command.DealId
                    && d.OrganizationCompany.OrganizationId == command.Claims.OrganizationId);

            if (deal == null)
            {
                return null;
            }

            if (Deals.NonPauseResumeStatusses.Contains(deal.DealStatusId))
            {
                var forbiddenStatus = EntityValues.DealStatuses[deal.DealStatusId];
                forbiddenOperationMessages.Add(Messages.GLOBAL_ERROR_KEY, [$"Deal cannot be paused while in its current status: {forbiddenStatus.Name.ToLower()}"]);
                return null;
            }

            if (deal.DealProgressId == EntityValues.DealProgresses.Count)
            {
                var forbiddenProgress = EntityValues.DealProgresses[deal.DealProgressId];
                forbiddenOperationMessages.Add(Messages.GLOBAL_ERROR_KEY, [$"Deal cannot be paused while in its current stage: {forbiddenProgress.Name}"]);
                return null;
            }

            deal.DealStatusId = (int)DealStatuses.Paused;
            this._context.Deal.Update(deal);
            await this._context.SaveChangesAsync();

            var result = EntityValues.DealStatuses[deal.DealStatusId];
            return result.Adapt<DealStatusResult>();
        }

        public async Task<DealStatusResult?> ResumeDeal(TransitionDeal command, Dictionary<string, List<string>> forbiddenOperationMessages)
        {
            var deal = await _context.Deal.Query
                .FirstOrDefaultAsync(d => d.Id == command.DealId
                    && d.OrganizationCompany.OrganizationId == command.Claims.OrganizationId);

            if (deal == null)
            {
                return null;
            }

            if (Deals.NonPauseResumeStatusses.Contains(deal.DealStatusId))
            {
                var forbiddenStatus = EntityValues.DealStatuses[deal.DealStatusId];
                forbiddenOperationMessages.Add(Messages.GLOBAL_ERROR_KEY, [$"Deal cannot be resumed while in its current status: {forbiddenStatus.Name.ToLower()}"]);
                return null;
            }

            deal.DealStatusId = (int)DealStatuses.Active;
            this._context.Deal.Update(deal);
            await this._context.SaveChangesAsync();

            var result = EntityValues.DealStatuses[deal.DealStatusId];
            return result.Adapt<DealStatusResult>();
        }

        public async Task<DealStatusResult?> DiscontinueDeal(TransitionDeal command, Dictionary<string, List<string>> forbiddenOperationMessages)
        {
            var deal = await _context.Deal.Query
                .FirstOrDefaultAsync(d => d.Id == command.DealId
                    && d.OrganizationCompany.OrganizationId == command.Claims.OrganizationId);

            if (deal == null)
            {
                return null;
            }

            if (Deals.NonDiscontinueStatusses.Contains(deal.DealStatusId))
            {
                var forbiddenStatus = EntityValues.DealStatuses[deal.DealStatusId];
                forbiddenOperationMessages.Add(Messages.GLOBAL_ERROR_KEY, [$"Deal cannot be discontinued while in its current status: {forbiddenStatus.Name.ToLower()}"]);
                return null;
            }

            if (deal.DealProgressId == EntityValues.DealProgresses.Count)
            {
                var forbiddenProgress = EntityValues.DealProgresses[deal.DealProgressId];
                forbiddenOperationMessages.Add(Messages.GLOBAL_ERROR_KEY, [$"Deal cannot be discontinued while in its current stage: {forbiddenProgress.Name}"]);
                return null;
            }

            deal.DealStatusId = (int)DealStatuses.Discontinued;
            this._context.Deal.Update(deal);
            await this._context.SaveChangesAsync();

            var result = EntityValues.DealStatuses[deal.DealStatusId];
            return result.Adapt<DealStatusResult>();
        }

        public async Task<DealStatusResult?> ArchiveDeal(TransitionDeal command, Dictionary<string, List<string>> forbiddenOperationMessages)
        {
            var deal = await _context.Deal.Query
                .FirstOrDefaultAsync(d => d.Id == command.DealId
                    && d.OrganizationCompany.OrganizationId == command.Claims.OrganizationId);

            if (deal == null)
            {
                return null;
            }

            if (deal.DealProgressId != EntityValues.DealProgresses.Count && Deals.NonArchiveStatusses.Contains(deal.DealStatusId))
            {
                var forbiddenStatus = EntityValues.DealStatuses[deal.DealStatusId];
                forbiddenOperationMessages.Add(Messages.GLOBAL_ERROR_KEY, [$"Deal cannot be archived while in its current status: {forbiddenStatus.Name.ToLower()}"]);
                return null;
            }

            await using var transaction = await _context.BeginTransactionAsync();

            await this._context.DealUserPermission.Query
                .Where(dup => dup.DealUser.DealId == deal.Id)
                .ExecuteDeleteAsync();

            await this._context.DealUser.Query
                .Where(dup => dup.DealId == deal.Id)
                .ExecuteDeleteAsync();

            deal.DealStatusId = (int)DealStatuses.Archived;
            this._context.Deal.Update(deal);
            await this._context.SaveChangesAsync();

            await transaction.CommitAsync();

            var result = EntityValues.DealStatuses[deal.DealStatusId];
            return result.Adapt<DealStatusResult>();
        }

        public async Task<DealProgressResult?> MoveDealToNextStage(TransitionDeal command, Dictionary<string, List<string>> forbiddenOperationMessages)
        {
            var deal = await _context.Deal.Query
                .FirstOrDefaultAsync(d => d.Id == command.DealId
                    && d.OrganizationCompany.OrganizationId == command.Claims.OrganizationId);

            if (deal == null)
            {
                return null;
            }

            if (Deals.NonUpdateStatusses.Contains(deal.DealStatusId))
            {
                var forbiddenStatus = EntityValues.DealStatuses[deal.DealStatusId];
                forbiddenOperationMessages.Add(Messages.GLOBAL_ERROR_KEY, [$"Deal cannot be updated while in its current status: {forbiddenStatus.Name.ToLower()}"]);
                return null;
            }

            if (deal.DealProgressId >= EntityValues.DealProgresses.Count)
            {
                forbiddenOperationMessages.Add(Messages.GLOBAL_ERROR_KEY, ["Deal is already in its final stage"]);
                return null;
            }

            deal.DealProgressId += 1;
            this._context.Deal.Update(deal);
            await this._context.SaveChangesAsync();

            var result = EntityValues.DealProgresses[deal.DealProgressId];
            return result.Adapt<DealProgressResult>();
        }

        public async Task<DealProgressResult?> MoveDealToPreviousStage(TransitionDeal command, Dictionary<string, List<string>> forbiddenOperationMessages)
        {
            var deal = await _context.Deal.Query
                .FirstOrDefaultAsync(d => d.Id == command.DealId
                    && d.OrganizationCompany.OrganizationId == command.Claims.OrganizationId);

            if (deal == null)
            {
                return null;
            }

            if (Deals.NonUpdateStatusses.Contains(deal.DealStatusId))
            {
                var forbiddenStatus = EntityValues.DealStatuses[deal.DealStatusId];
                forbiddenOperationMessages.Add(Messages.GLOBAL_ERROR_KEY, [$"Deal cannot be updated while in its current status: {forbiddenStatus.Name.ToLower()}"]);
                return null;
            }

            if (deal.DealProgressId <= 1)
            {
                forbiddenOperationMessages.Add(Messages.GLOBAL_ERROR_KEY, ["Deal is already in its initial stage"]);
                return null;
            }

            if (Deals.NonReversibleProgresses.Contains(deal.DealProgressId))
            {
                forbiddenOperationMessages.Add(Messages.GLOBAL_ERROR_KEY, ["Deal can no longer be reversed to the previous stage"]);
                return null;
            }

            deal.DealProgressId -= 1;
            this._context.Deal.Update(deal);
            await this._context.SaveChangesAsync();

            var result = EntityValues.DealProgresses[deal.DealProgressId];
            return result.Adapt<DealProgressResult>();
        }
    }
}
