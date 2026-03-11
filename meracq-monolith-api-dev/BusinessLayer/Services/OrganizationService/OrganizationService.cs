using BusinessLayer.Commands;
using BusinessLayer.Models;
using BusinessLayer.Results;
using DataLayer.Database.Entities;
using DataLayer.Repositories;
using Mapster;
using Meracq.Net.Sdk.Auth;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace BusinessLayer.Services
{
    internal class OrganizationService : IOrganizationService
    {
        private readonly IRepositoryContext _context;

        public OrganizationService(IRepositoryContext context)
        {
            this._context = context;
        }

        public async Task<bool> OrganizationExists(Expression<Func<Organization, bool>> query)
        {
            return await this._context.Organization.Query.AnyAsync(query);
        }

        public async Task<List<UserOrganizationResult>> ListUserOrganizations(AuthorizeCommand command)
        {
            var organizations = await this._context.OrganizationMember.Query
                .Where(om => om.AppUserId == command.Claims.AppUserId
                    && !om.IsSuspended
                    && !om.Organization.IsDeleted
                )
                .Select(om => new
                {
                    om.Organization,
                    om.Organization.AppUser,
                    OrganizationRole = (int?)om.OrganizationRoleId
                })
                .Union(this._context.DealUser.Query
                    .Where(du => du.AppUserId == command.Claims.AppUserId)
                    .Select(du => new
                    {
                        du.Deal.OrganizationCompany.Organization,
                        du.Deal.OrganizationCompany.Organization.AppUser,
                        OrganizationRole = (int?)null
                    })
                )
                .OrderBy(u => u.Organization.Name)
                .AsNoTracking()
                .ToListAsync();

            var result = organizations
                .GroupBy(g => g.Organization.Id)
                .Select(g => new
                {
                    g.First().Organization,
                    g.First().AppUser,
                    OrganizationRole = g.Min(x => x.OrganizationRole)
                }.Adapt<UserOrganizationModel>())
                .ToList()
                .Adapt<List<UserOrganizationResult>>();

            return result;
        }

        public async Task<OrganizationResult> InsertOrganization(InsertOrganization command)
        {
            var organization = command.Adapt<Organization>();

            await using var transaction = await _context.BeginTransactionAsync();

            this._context.Organization.Insert(organization);
            await this._context.SaveChangesAsync();

            var organizationMember = command.Adapt<OrganizationMember>();
            organizationMember.OrganizationRoleId = (int)OrganizationRoles.Admin;
            organizationMember.OrganizationId = organization.Id;

            this._context.OrganizationMember.Insert(organizationMember);
            await this._context.SaveChangesAsync();

            await transaction.CommitAsync();

            var result = organization.Adapt<OrganizationResult>();
            return result;
        }

        public async Task<OrganizationResult?> UpdateOrganization(UpdateOrganization command)
        {
            var organization = await this._context.Organization.Query.FirstOrDefaultAsync(o => o.Id == command.Claims.OrganizationId
                && !o.IsDeleted);
            if (organization == null)
            {
                return null;
            }

            command.Adapt(organization);
            this._context.Organization.Update(organization);
            await this._context.SaveChangesAsync();

            var result = organization.Adapt<OrganizationResult>();
            return result;
        }
    }
}
