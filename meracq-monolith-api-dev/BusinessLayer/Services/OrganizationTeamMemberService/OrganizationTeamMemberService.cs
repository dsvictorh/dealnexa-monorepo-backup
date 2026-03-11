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
    internal class OrganizationTeamMemberService : IOrganizationTeamMemberService
    {
        private readonly IRepositoryContext _context;

        public OrganizationTeamMemberService(IRepositoryContext context)
        {
            this._context = context;
        }

        public Task<bool> OrganizationTeamMemberExists(Expression<Func<OrganizationTeamMember, bool>> query)
        {
            return this._context.OrganizationTeamMember.Query.AnyAsync(query);
        }

        public async Task<PaginatedResult<OrganizationTeamMemberResult>> ListPaginatedOrganizationTeamMembers(ListPaginatedOrganizationTeamMembers command)
        {
            var search = command.Search?.ToLower();

            var (items, page) = await this._context.OrganizationTeamMember.Query
                    .Include(otm => otm.OrganizationCompanyRole)
                    .Include(otm => otm.OrganizationMember.AppUser)
                    .Where(otm => otm.OrganizationTeamId == command.OrganizationTeamId
                        && otm.OrganizationTeam.OrganizationId == command.Claims.OrganizationId
                        && (string.IsNullOrEmpty(search)
                            || (otm.OrganizationMember.AppUser.Username.ToLower().Contains(search)
                                || otm.OrganizationMember.AppUser.AuthName.ToLower().Contains(search)
                                || otm.OrganizationMember.AppUser.AuthEmail.ToLower().Contains(search))))
                    .ToPaginatedResultAsync(command.Page, command.Size);

            var result = new PaginatedResult<OrganizationTeamMemberResult>
            {
                Items = items.Select(otm => otm.Adapt<OrganizationTeamMemberResult>()).ToList(),
                Page = page
            };

            return result;
        }

        public async Task<OrganizationTeamMemberResult?> InsertOrganizationTeamMember(InsertOrganizationTeamMember command, Dictionary<string, List<string>> forbiddenOperationMessages)
        {
            var organizationTeamMember = command.Adapt<OrganizationTeamMember>();

            var organizationTeamMemberExists = await this.OrganizationTeamMemberExists(otm => otm.OrganizationTeamId == command.OrganizationTeamId
                && otm.OrganizationMemberId == command.OrganizationMemberId);

            if (organizationTeamMemberExists)
            {
                forbiddenOperationMessages.Add(nameof(command.OrganizationMemberId), [$"User is already in team"]);
                return null;
            }

            var organizationMember = await this._context.OrganizationMember.Query
                .Include(om => om.AppUser)
                .FirstOrDefaultAsync(om => om.Id == command.OrganizationMemberId
                    && om.OrganizationId == command.Claims.OrganizationId);

            if (organizationMember == null)
            {
                forbiddenOperationMessages.Add(nameof(command.OrganizationMemberId), [$"User does not belong to organization"]);
                return null;
            }

            if (organizationMember.IsSuspended)
            {
                forbiddenOperationMessages.Add(nameof(command.OrganizationMemberId), [$"User is suspended from organization"]);
                return null;
            }

            this._context.OrganizationTeamMember.Insert(organizationTeamMember);
            await this._context.SaveChangesAsync(); ;

            organizationTeamMember.OrganizationCompanyRole = EntityValues.OrganizationCompanyRoles[organizationTeamMember.OrganizationCompanyRoleId];

            var result = organizationTeamMember.Adapt<OrganizationTeamMemberResult>();
            return result;
        }

        public async Task<OrganizationTeamMemberResult?> UpdateOrganizationTeamMember(UpdateOrganizationTeamMember command)
        {
            var organizationTeamMember = await this._context.OrganizationTeamMember.Query
                .Include(otm => otm.OrganizationMember.AppUser)
                .FirstOrDefaultAsync(otm => otm.Id == command.OrganizationTeamMemberId
                    && otm.OrganizationTeamId == command.OrganizationTeamId
                    && otm.OrganizationTeam.OrganizationId == command.Claims.OrganizationId);

            if (organizationTeamMember == null)
            {
                return null;
            }

            command.Adapt(organizationTeamMember);
            this._context.OrganizationTeamMember.Update(organizationTeamMember);
            await this._context.SaveChangesAsync();

            organizationTeamMember.OrganizationCompanyRole = EntityValues.OrganizationCompanyRoles[organizationTeamMember.OrganizationCompanyRoleId];

            var result = organizationTeamMember.Adapt<OrganizationTeamMemberResult>();
            return result;
        }

        public async Task<OrganizationTeamMemberResult?> DeleteOrganizationTeamMember(DeleteOrganizationTeamMember command)
        {
            var organizationTeamMember = await this._context.OrganizationTeamMember.Query
                .Include(otm => otm.OrganizationCompanyRole)
                .Include(otm => otm.OrganizationMember.AppUser)
                .FirstOrDefaultAsync(otm => otm.Id == command.OrganizationTeamMemberId
                    && otm.OrganizationTeamId == command.OrganizationTeamId
                    && otm.OrganizationTeam.OrganizationId == command.Claims.OrganizationId);

            if (organizationTeamMember == null)
            {
                return null;
            }

            this._context.OrganizationTeamMember.Delete(organizationTeamMember);
            await this._context.SaveChangesAsync();

            var result = organizationTeamMember.Adapt<OrganizationTeamMemberResult>();
            return result;
        }
    }
}