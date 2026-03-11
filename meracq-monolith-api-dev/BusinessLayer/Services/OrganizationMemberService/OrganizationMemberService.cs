using BusinessLayer.Commands;
using BusinessLayer.Constants;
using BusinessLayer.Results;
using DataLayer.Constants;
using DataLayer.Database.Entities;
using DataLayer.Extensions;
using DataLayer.Repositories;
using Mapster;
using Meracq.Net.Sdk.Auth;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace BusinessLayer.Services
{
    internal class OrganizationMemberService : IOrganizationMemberService
    {
        private readonly IRepositoryContext _context;

        public OrganizationMemberService(IRepositoryContext context)
        {
            this._context = context;
        }
        public async Task<bool> OrganizationMemberExists(Expression<Func<OrganizationMember, bool>> query)
        {
            return await this._context.OrganizationMember.Query.AnyAsync(query);
        }

        public async Task<PaginatedResult<OrganizationMemberResult>> ListPaginatedOrganizationMembers(ListPaginatedOrganizationMembers command)
        {
            var search = command.Search?.ToLower();

            var (items, page) = await this._context.OrganizationMember.Query
                    .Include(om => om.AppUser)
                    .Include(om => om.OrganizationRole)
                    .Where(om => om.OrganizationId == command.Claims.OrganizationId
                        && (!command.IsSuspended.HasValue
                            || om.IsSuspended == command.IsSuspended)
                        && (string.IsNullOrEmpty(search)
                            || (om.AppUser.Username.ToLower().Contains(search)
                                || om.AppUser.AuthName.ToLower().Contains(search)
                                || om.AppUser.AuthEmail.ToLower().Contains(search)))
                        && (!command.ExcludedCompanyId.HasValue
                            || !this._context.OrganizationCompanyMember.Query.Any(ocm => ocm.OrganizationMemberId == om.Id
                                && ocm.OrganizationCompanyId == command.ExcludedCompanyId))
                        && (!command.ExcludedOrganizationTeamId.HasValue
                            || !this._context.OrganizationTeamMember.Query.Any(otm => otm.OrganizationMemberId == om.Id
                                && otm.OrganizationTeamId == command.ExcludedOrganizationTeamId))
                    )
                    .OrderBy(om => om.AppUser.AuthName)
                    .ThenBy(om => om.AppUser.Username)
                    .ThenBy(om => om.AppUser.AuthEmail)
                    .AsNoTracking()
                    .ToPaginatedResultAsync(command.Page, command.Size);

            var result = new PaginatedResult<OrganizationMemberResult>
            {
                Items = items.Select(om => om.Adapt<OrganizationMemberResult>()).ToList(),
                Page = page
            };

            return result;
        }

        public async Task<OrganizationMemberResult?> GetOrganizationMember(GetOrganizationMember command)
        {
            var organizationMember = await this._context.OrganizationMember.Query
                .Include(om => om.AppUser)
                .Include(om => om.OrganizationRole)
                .AsNoTracking()
                .FirstOrDefaultAsync(ot => ot.Id == command.OrganizationMemberId
                    && ot.OrganizationId == command.OrganizationId);

            if (organizationMember == null)
            {
                return null;
            }

            var result = organizationMember.Adapt<OrganizationMemberResult>();
            return result;
        }

        public async Task<OrganizationMemberResult?> InsertOrganizationMember(InsertOrganizationMember command, Dictionary<string, List<string>> forbiddenOperationMessages)
        {
            var organizationMember = command.Adapt<OrganizationMember>();

            var organizationMemberExists = await this.OrganizationMemberExists(om => om.OrganizationId == command.OrganizationId && om.AppUserId == command.AppUserId);
            if (organizationMemberExists)
            {
                forbiddenOperationMessages.Add(Messages.GLOBAL_ERROR_KEY, ["User is already in organization"]);
                return null;
            }

            this._context.OrganizationMember.Insert(organizationMember);
            await this._context.SaveChangesAsync();

            organizationMember.OrganizationRole = EntityValues.OrganizationRoles[organizationMember.OrganizationRoleId];

            var result = organizationMember.Adapt<OrganizationMemberResult>();
            return result;
        }

        public async Task<OrganizationMemberResult?> UpdateOrganizationMember(UpdateOrganizationMember command, Dictionary<string, List<string>> forbiddenOperationMessages)
        {
            var organizationMember = await this._context.OrganizationMember.Query
                .Include(om => om.AppUser)
                .FirstOrDefaultAsync(om => om.Id == command.OrganizationMemberId
                    && om.OrganizationId == command.Claims.OrganizationId);

            if (organizationMember == null)
            {
                return null;
            }

            if (organizationMember.AppUserId == command.Claims.OrganizationAppUserId)
            {
                forbiddenOperationMessages.Add(Messages.GLOBAL_ERROR_KEY, ["Organization owner cannot be modified"]);
                return null;
            }

            if (command.Claims.AppUserId != command.Claims.OrganizationAppUserId
                && organizationMember.AppUserId != command.Claims.AppUserId
                && organizationMember.OrganizationRoleId == (int)OrganizationRoles.Admin)
            {
                forbiddenOperationMessages.Add(Messages.GLOBAL_ERROR_KEY, ["You cannot update the information from another admin"]);
                return null;
            }

            command.Adapt(organizationMember);
            this._context.OrganizationMember.Update(organizationMember);
            await this._context.SaveChangesAsync();

            organizationMember.OrganizationRole = EntityValues.OrganizationRoles[organizationMember.OrganizationRoleId];

            var result = organizationMember.Adapt<OrganizationMemberResult>();
            return result;
        }

        public async Task<OrganizationMemberResult?> DeleteOrganizationMember(DeleteOrganizationMember command, Dictionary<string, List<string>> forbiddenOperationMessages)
        {
            var organizationMember = await this._context.OrganizationMember.Query
                .Include(om => om.AppUser)
                .Include(om => om.OrganizationRole)
                .FirstOrDefaultAsync(om => om.Id == command.OrganizationMemberId
                    && om.OrganizationId == command.Claims.OrganizationId);

            if (organizationMember == null)
            {
                return null;
            }

            if (organizationMember.AppUserId == command.Claims.OrganizationAppUserId)
            {
                forbiddenOperationMessages.Add(Messages.GLOBAL_ERROR_KEY, ["Owner cannot be removed from an organization"]);
                return null;
            }

            if (command.Claims.AppUserId != command.Claims.OrganizationAppUserId
                && organizationMember.AppUserId != command.Claims.AppUserId
                && organizationMember.OrganizationRoleId == (int)OrganizationRoles.Admin)
            {
                forbiddenOperationMessages.Add(Messages.GLOBAL_ERROR_KEY, ["You cannot remove another admin"]);
                return null;
            }

            var organizationMemberIsOwnerOfDeals = await this._context.Deal.Query.AnyAsync(d => d.OrganizationMemberId == organizationMember.Id);
            if (organizationMemberIsOwnerOfDeals)
            {
                forbiddenOperationMessages.Add(Messages.GLOBAL_ERROR_KEY, ["Member is owner on one or more deals"]);
                return null;
            }

            await using var transaction = await _context.BeginTransactionAsync();

            await this._context.OrganizationTeamMember.Query.Where(otm => otm.OrganizationMemberId == organizationMember.Id).ExecuteDeleteAsync();
            await this._context.OrganizationCompanyMember.Query.Where(ocm => ocm.OrganizationMemberId == organizationMember.Id).ExecuteDeleteAsync();

            this._context.OrganizationMember.Delete(organizationMember);
            await this._context.SaveChangesAsync();

            await transaction.CommitAsync();

            var result = organizationMember.Adapt<OrganizationMemberResult>();
            return result;
        }
    }
}
