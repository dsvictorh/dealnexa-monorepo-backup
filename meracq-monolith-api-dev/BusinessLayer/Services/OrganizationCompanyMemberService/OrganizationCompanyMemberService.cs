using BusinessLayer.Commands;
using BusinessLayer.Constants;
using BusinessLayer.Results;
using DataLayer.Constants;
using DataLayer.Database.Entities;
using DataLayer.Extensions;
using DataLayer.Repositories;
using Mapster;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace BusinessLayer.Services
{
    internal class OrganizationCompanyMemberService : IOrganizationCompanyMemberService
    {
        private readonly IRepositoryContext _context;

        public OrganizationCompanyMemberService(IRepositoryContext context)
        {
            this._context = context;
        }

        public async Task<bool> OrganizationCompanyMemberExists(Expression<Func<OrganizationCompanyMember, bool>> query)
        {
            return await this._context.OrganizationCompanyMember.Query.AnyAsync(query);
        }

        public async Task<PaginatedResult<OrganizationCompanyMemberResult>> ListPaginatedOrganizationCompanyMembers(ListAuthorizedPaginatedCommand command)
        {
            var search = command.Search?.ToLower();

            var (items, page) = await this._context.OrganizationCompanyMember.Query
                    .Include(ocm => ocm.OrganizationMember.AppUser)
                    .Include(ocm => ocm.OrganizationMember.OrganizationRole)
                    .Include(ocm => ocm.OrganizationCompanyRole)
                    .Where(ocm => ocm.OrganizationCompanyId == command.Claims.OrganizationCompanyId
                        && !ocm.OrganizationMember.IsSuspended
                        && (string.IsNullOrEmpty(search)
                        || (ocm.OrganizationMember.AppUser.Username.ToLower().Contains(search)
                            || ocm.OrganizationMember.AppUser.AuthName.ToLower().Contains(search)
                            || ocm.OrganizationMember.AppUser.AuthEmail.ToLower().Contains(search)))
                    )
                    .OrderBy(ocm => ocm.OrganizationMember.AppUser.AuthName)
                    .ThenBy(ocm => ocm.OrganizationMember.AppUser.Username)
                    .ThenBy(ocm => ocm.OrganizationMember.AppUser.AuthEmail)
                    .AsNoTracking()
                    .ToPaginatedResultAsync(command.Page, command.Size);

            var result = new PaginatedResult<OrganizationCompanyMemberResult>
            {
                Items = items.Select(om => om.Adapt<OrganizationCompanyMemberResult>()).ToList(),
                Page = page
            };

            return result;
        }

        public async Task<OrganizationCompanyMemberResult?> InsertOrganizationCompanyMember(InsertOrganizationCompanyMember command, Dictionary<string, List<string>> forbiddenOperationMessages)
        {
            var organizationCompanyMember = command.Adapt<OrganizationCompanyMember>();

            var organizationCompanyMemberExists = await this.OrganizationCompanyMemberExists(ocm => ocm.OrganizationCompanyId == command.OrganizationCompanyId && ocm.OrganizationMemberId == command.OrganizationMemberId);
            if (organizationCompanyMemberExists)
            {
                forbiddenOperationMessages.Add(Messages.GLOBAL_ERROR_KEY, [$"User is already in portfolio company"]);
                return null;
            }

            var organizationMember = await this._context.OrganizationMember.Query
                .FirstOrDefaultAsync(om => om.Id == command.OrganizationMemberId 
                    && om.OrganizationId == command.Claims.OrganizationId);

            if (organizationMember == null)
            {
                forbiddenOperationMessages.Add(Messages.GLOBAL_ERROR_KEY, [$"User does not belong to organization"]);
                return null;
            }

            if (organizationMember.IsSuspended)
            {
                forbiddenOperationMessages.Add(Messages.GLOBAL_ERROR_KEY, [$"User is suspended from organization"]);
                return null;
            }

            this._context.OrganizationCompanyMember.Insert(organizationCompanyMember);
            await this._context.SaveChangesAsync();

            organizationCompanyMember.OrganizationCompanyRole = EntityValues.OrganizationCompanyRoles[organizationCompanyMember.OrganizationCompanyRoleId];
            
            var result = organizationCompanyMember.Adapt<OrganizationCompanyMemberResult>();
            return result;
        }

        public async Task<OrganizationCompanyMemberResult?> UpdateOrganizationCompanyMember(UpdateOrganizationCompanyMember command, Dictionary<string, List<string>> forbiddenOperationMessages)
        {
            var organizationCompanyMember = await this._context.OrganizationCompanyMember.Query
                .Include(ocm => ocm.OrganizationMember.AppUser)
                .FirstOrDefaultAsync(ocm => ocm.Id == command.OrganizationCompanyMemberId
                    && ocm.OrganizationCompanyId == command.Claims.OrganizationCompanyId);

            if (organizationCompanyMember == null)
            {
               return null;
            }

            if (organizationCompanyMember.OrganizationMember.IsSuspended)
            {
                forbiddenOperationMessages.Add(Messages.GLOBAL_ERROR_KEY, [$"User is suspended from organization"]);
                return null;
            }

            command.Adapt(organizationCompanyMember);
            this._context.OrganizationCompanyMember.Update(organizationCompanyMember);
            await this._context.SaveChangesAsync();

            organizationCompanyMember.OrganizationCompanyRole = EntityValues.OrganizationCompanyRoles[organizationCompanyMember.OrganizationCompanyRoleId];

            var result = organizationCompanyMember.Adapt<OrganizationCompanyMemberResult>();
            return result;
        }

        public async Task<OrganizationCompanyMemberResult?> DeleteOrganizationCompanyMember(DeleteOrganizationCompanyMember command)
        {
            var organizationCompanyMember = await this._context.OrganizationCompanyMember.Query
                .Include(ocm => ocm.OrganizationMember.AppUser)
                .Include(ocm => ocm.OrganizationMember.OrganizationRole)
                .FirstOrDefaultAsync(ocm => ocm.Id == command.OrganizationCompanyMemberId
                    && ocm.OrganizationCompanyId == command.Claims.OrganizationCompanyId);

            if (organizationCompanyMember == null)
            {
               return null;
            }

            this._context.OrganizationCompanyMember.Delete(organizationCompanyMember);
            await this._context.SaveChangesAsync();

            var result = organizationCompanyMember.Adapt<OrganizationCompanyMemberResult>();
            return result;
        }
    }
}
