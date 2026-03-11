using BusinessLayer.Commands;
using BusinessLayer.Constants;
using BusinessLayer.Enums;
using BusinessLayer.Models;
using BusinessLayer.Results;
using DataLayer.Constants;
using DataLayer.Database.Entities;
using DataLayer.Extensions;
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

        public async Task<PaginatedResult<DealUserResult>> ListPaginatedDealUsers(ListPaginatedDealUsers command)
        {
            var search = command.Search?.ToLower();

            var (items, page) = await this._context.DealUser.Query
                .Include(du => du.AppUser)
                .Where(du => du.DealId == command.DealId
                    && du.Deal.OrganizationCompany.OrganizationId == command.Claims.OrganizationId
                    && (string.IsNullOrEmpty(search)
                        || du.AppUser.Username.ToLower().Contains(search)
                        || du.AppUser.AuthName.ToLower().Contains(search)
                        || du.AppUser.AuthEmail.ToLower().Contains(search)))
                .OrderBy(du => du.AppUser.AuthName)
                .AsNoTracking()
                .ToPaginatedResultAsync(command.Page, command.Size);

            return new PaginatedResult<DealUserResult>
            {
                Items = items.Adapt<List<DealUserResult>>(),
                Page = page
            };
        }

        public async Task<DealUserResult?> InsertDealUser(InsertDealUser command)
        {
            var deal = await this._context.Deal.Query
                .FirstOrDefaultAsync(d => d.Id == command.DealId
                    && d.OrganizationCompany.OrganizationId == command.Claims.OrganizationId
                    && d.DealStatusId != (int)DealStatuses.Archived);

            if (deal == null)
            {
                return null;
            }

            var dealUser = command.Adapt<DealUser>();
            this._context.DealUser.Insert(dealUser);
            await this._context.SaveChangesAsync();

            var appUser = await this._context.AppUser.Query
                .FirstOrDefaultAsync(au => au.Id == command.AppUserId);

            dealUser.AppUser = appUser!;

            return dealUser.Adapt<DealUserResult>();
        }

        public async Task<DealUserResult?> DeleteDealUser(DeleteDealUser command)
        {
            var dealUser = await this._context.DealUser.Query
                .Include(du => du.AppUser)
                .FirstOrDefaultAsync(du => du.Id == command.DealUserId
                    && du.DealId == command.DealId
                    && du.Deal.OrganizationCompany.OrganizationId == command.Claims.OrganizationId);

            if (dealUser == null)
            {
                return null;
            }

            this._context.DealUser.Delete(dealUser);
            await this._context.SaveChangesAsync();

            return dealUser.Adapt<DealUserResult>();
        }

        public async Task<PaginatedResult<AppUserResult>> ListPaginatedDealUsersAndMembers(ListAuthorizedPaginatedCommand command)
        {
            var search = command.Search?.ToLower();

            var (items, page) = await this._context.Deal.Query
                .Where(d => d.Id == command.Claims.DealId)
                .SelectMany(d => d.DealUser)
                .Where(du => (string.IsNullOrEmpty(search)
                    || (du.AppUser.Username.ToLower().Contains(search)
                        || du.AppUser.AuthName.ToLower().Contains(search)
                        || du.AppUser.AuthEmail.ToLower().Contains(search))))
                .Select(du => du.AppUser)
                .Union(this._context.Deal.Query
                    .Where(d => d.Id == command.Claims.DealId)
                    .SelectMany(d => d.OrganizationCompany.OrganizationCompanyMember)
                    .Where(ocm => !ocm.OrganizationMember.IsSuspended
                        && (string.IsNullOrEmpty(search)
                            || (ocm.OrganizationMember.AppUser.Username.ToLower().Contains(search)
                                || ocm.OrganizationMember.AppUser.AuthName.ToLower().Contains(search)
                                || ocm.OrganizationMember.AppUser.AuthEmail.ToLower().Contains(search))))
                    .Select(ocm => ocm.OrganizationMember.AppUser))
                .Union(this._context.Deal.Query
                    .Where(d => d.Id == command.Claims.DealId)
                    .SelectMany(d => d.OrganizationCompany.OrganizationCompanyTeam)
                    .SelectMany(oct => oct.OrganizationTeam.OrganizationTeamMember)
                    .Where(otm => !otm.OrganizationMember.IsSuspended
                        && (string.IsNullOrEmpty(search)
                            || (otm.OrganizationMember.AppUser.Username.ToLower().Contains(search)
                                || otm.OrganizationMember.AppUser.AuthName.ToLower().Contains(search)
                                || otm.OrganizationMember.AppUser.AuthEmail.ToLower().Contains(search))))
                    .Select(otm => otm.OrganizationMember.AppUser))
                .ToPaginatedResultAsync(command.Page, command.Size);

            var result = new PaginatedResult<AppUserResult>
            {
                Items = items.Select(om => om.Adapt<AppUserResult>()).ToList(),
                Page = page
            };

            return result;
        }

        public async Task<PaginatedResult<DealOrganizationMemberResult>> ListPaginatedWorkspaceDealOrganizationMembers(ListAuthorizedPaginatedCommand command)
        {
            var search = command.Search?.ToLower();

            var query = this._context.OrganizationCompanyMember.Query
                .Where(ocm => ocm.OrganizationCompanyId == command.Claims.OrganizationCompanyId
                    && !ocm.OrganizationCompany.IsDeleted
                    && !ocm.OrganizationMember.IsSuspended
                )
                .Select(ocm => new
                {
                    ocm.OrganizationMember.AppUser,
                    ocm.OrganizationMember.OrganizationRole,
                    ocm.OrganizationCompanyRole,
                    OrganizationTeamId = (int?)null,
                    OrganizationTeamName = (string?)null
                })
                .Union(this._context.OrganizationTeamMember.Query
                    .Where(otm => !otm.OrganizationMember.IsSuspended
                        && !otm.OrganizationMember.Organization.IsDeleted
                        && this._context.OrganizationCompanyTeam.Query.Any(oct => oct.OrganizationCompanyId == command.Claims.OrganizationCompanyId
                            && oct.OrganizationTeamId == otm.OrganizationTeamId)
                    )
                    .OrderBy(otm => otm.OrganizationTeam.Name)
                    .Select(otm => new
                    {
                        otm.OrganizationMember.AppUser,
                        otm.OrganizationMember.OrganizationRole,
                        otm.OrganizationCompanyRole,
                        OrganizationTeamId = (int?)otm.OrganizationTeam.Id,
                        OrganizationTeamName = (string?)otm.OrganizationTeam.Name,
                    })
                )
                .Where(m => string.IsNullOrEmpty(search)
                    || m.AppUser.Username.ToLower().Contains(search)
                    || m.AppUser.AuthName.ToLower().Contains(search)
                    || m.AppUser.AuthEmail.ToLower().Contains(search))
                .OrderBy(m => m.AppUser.AuthName)
                .AsNoTracking();

            var (items, page) = await query.ToPaginatedResultAsync(command.Page, command.Size);

            var result = new PaginatedResult<DealOrganizationMemberResult>
            {
                Items = items
                    .GroupBy(m => m.AppUser.Id)
                    .Select(g =>
                    {
                        var higherOrganizationMember = g.OrderBy(x => x.OrganizationCompanyRole.Id)
                            .ThenBy(x => x.OrganizationTeamName == null)
                            .ThenBy(x => x.OrganizationTeamName)
                            .First();

                        return new
                        {
                            g.First().AppUser,
                            g.First().OrganizationRole,
                            higherOrganizationMember.OrganizationCompanyRole,
                            OrganizationTeam = higherOrganizationMember.OrganizationTeamId.HasValue
                            ? new OrganizationTeam
                            {
                                Id = higherOrganizationMember.OrganizationTeamId!.Value,
                                Name = higherOrganizationMember.OrganizationTeamName
                            }
                            : null
                        }.Adapt<DealOrganizationMemberModel>();
                    })
                    .ToList()
                    .Adapt<List<DealOrganizationMemberResult>>(),
                Page = page
            };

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
            result.IsDealOwner = deal.OrganizationMember.AppUserId == command.Claims.AppUserId;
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
                forbiddenOperationMessages.Add(nameof(command.OrganizationCompanyId), ["Portfolio company does not belong to organization"]);
                return null;
            }

            var organizationMember = this._context.OrganizationMember.Query
                .Include(om => om.AppUser)
                .FirstOrDefault(om => om.Id == deal.OrganizationMemberId && om.OrganizationId == command.Claims.OrganizationId);

            if (organizationMember == null)
            {
                forbiddenOperationMessages.Add(nameof(command.OrganizationMemberId), ["User does not to organization"]);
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
                forbiddenOperationMessages.Add(Messages.GLOBAL_ERROR_KEY, [$"Deal cannot be updated while in its current stage: {forbiddenProgress.Name.ToLower()}"]);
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
                    forbiddenOperationMessages.Add(Messages.GLOBAL_ERROR_KEY, ["User does not belong to organization"]);
                    return null;
                }

                if (organizationMember.IsSuspended)
                {
                    forbiddenOperationMessages.Add(Messages.GLOBAL_ERROR_KEY, ["User is suspended from organization"]);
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

        public async Task<DealResult?> UpdateDealFinancials(UpdateDealFinancials command, Dictionary<string, List<string>> forbiddenOperationMessages)
        {
            var deal = await _context.Deal.Query
                .Include(d => d.OrganizationMember.AppUser)
                .Include(d => d.OrganizationCompany)
                .Include(d => d.DealPriority)
                .Include(d => d.DealIndustry)
                .Include(d => d.DealProgress)
                .Include(d => d.DealStatus)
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
                forbiddenOperationMessages.Add(Messages.GLOBAL_ERROR_KEY, [$"Deal cannot be updated while in its current stage: {forbiddenProgress.Name.ToLower()}"]);
                return null;
            }

            command.Adapt(deal);

            this._context.Deal.Update(deal);
            await this._context.SaveChangesAsync();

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
                forbiddenOperationMessages.Add(Messages.GLOBAL_ERROR_KEY, [$"Deal cannot be paused while in its current stage: {forbiddenProgress.Name.ToLower()}"]);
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
                forbiddenOperationMessages.Add(Messages.GLOBAL_ERROR_KEY, [$"Deal cannot be discontinued while in its current stage: {forbiddenProgress.Name.ToLower()}"]);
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
                forbiddenOperationMessages.Add(Messages.GLOBAL_ERROR_KEY, ["Deal cannot be reversed to the previous stage"]);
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
