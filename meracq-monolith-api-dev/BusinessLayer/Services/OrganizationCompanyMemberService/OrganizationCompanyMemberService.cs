using BusinessLayer.Commands;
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

        public async Task<PaginatedResult<OrganizationCompanyMemberResult>> ListPaginatedOrganizationCompanyMembers(ListPaginatedOrganizationCompanyMembers command)
        {
            var search = command.Search?.ToLower();

            var (items, page) = await this._context.OrganizationCompanyMember.Query
                    .Include(ocm => ocm.OrganizationMember.AppUser)
                    .Include(ocm => ocm.OrganizationMember.OrganizationRole)
                    .Include(ocm => ocm.OrganizationCompanyRole)
                    .Where(ocm => ocm.OrganizationCompanyId == command.OrganizationCompanyId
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

        public async Task<OrganizationCompanyMemberResult> InsertOrganizationCompanyMember(InsertOrganizationCompanyMember command)
        {
            var organizationCompanyMember = command.Adapt<OrganizationCompanyMember>();

            this._context.OrganizationCompanyMember.Insert(organizationCompanyMember);
            await this._context.SaveChangesAsync();

            organizationCompanyMember.OrganizationCompanyRole = EntityValues.OrganizationCompanyRoles[organizationCompanyMember.OrganizationCompanyRoleId];
            
            var result = organizationCompanyMember.Adapt<OrganizationCompanyMemberResult>();
            return result;
        }

        public async Task<OrganizationCompanyMemberResult?> UpdateOrganizationCompanyMember(UpdateOrganizationCompanyMember command)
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
