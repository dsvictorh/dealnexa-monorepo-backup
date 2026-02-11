using BusinessLayer.Commands;
using BusinessLayer.Extensions;
using BusinessLayer.Models;
using BusinessLayer.Results;
using BusinessLayer.Utils;
using DataLayer.Database.Entities;
using DataLayer.Repositories;
using Mapster;
using Meracq.Net.Sdk.Auth;
using Microsoft.EntityFrameworkCore;

namespace BusinessLayer.Services
{
    internal class OrganizationService : IOrganizationService
    {
        private readonly IRepositoryContext _context;

        public OrganizationService(IRepositoryContext context)
        {
            this._context = context;
        }

        public async Task<ServiceResponse<ListResult<OrganizationResult>>> ListUserOrganizations(ListUserOrganizations command)
        {
            var response = new ServiceResponse<ListResult<OrganizationResult>>();

            var organizationUsersUnion = await this._context.OrganizationMember.Query
                .Where(om => om.AuthId == command.AuthId)
                .Select(om => new { om.Organization, OrganizationRole = (long?)om.OrganizationRoleId })
                .Union(this._context.DealUser.Query
                    .Where(du => du.AuthId == command.AuthId)
                    .Select(du => new { du.Deal.Company.Organization, OrganizationRole = (long?)null }))
                .AsNoTracking()
                .ToListAsync();

            var organizationUsers = organizationUsersUnion
                .GroupBy(g => g.Organization.Id)
                .Select(g => new
                {
                    g.First().Organization,
                    OrganizationRole = g.Max(x => x.OrganizationRole)
                }.Adapt<UserOrganizationModel>())
                .ToList();

            response.Value = organizationUsers.Adapt<ListResult<OrganizationResult>>();
            return response;
        }

        public async Task<ServiceResponse<OrganizationResult>> InsertOrganization(InsertOrganization command)
        {
            var response = new ServiceResponse<OrganizationResult>();

            if (this._context.Organization.Query.Any(u => u.Url == command.Url))
            {
                var (urlKey, urlLabel) = Validation.Set(nameof(command.Url));
                response.Messages[urlKey] = [$"{nameof(Organization).SplitPascalCase()} with {urlLabel.ToLower()} {command.Url} already exists in the system"];
                response.Success = false;
                return response;
            }

            var organization = command.Adapt<Organization>();
            var organizationMember = command.Adapt<OrganizationMember>();

            await using var transaction = await _context.BeginTransactionAsync();

            this._context.Organization.Insert(organization);
            await this._context.SaveChangesAsync();

            organizationMember.OrganizationRoleId = (int)OrganizationRoles.Admin;
            organizationMember.OrganizationId = organization.Id;

            this._context.OrganizationMember.Insert(organizationMember);
            await this._context.SaveChangesAsync();

            await transaction.CommitAsync();


            response.Value = organization.Adapt<OrganizationResult>();
            return response;
        }

        public async Task<ServiceResponse<OrganizationResult>> UpdateOrganization(UpdateOrganizationInfo command)
        {
            var response = new ServiceResponse<OrganizationResult>();

            if (this._context.Organization.Query.Any(u => u.Url == command.Url && u.Id != command.Id))
            {
                var (urlKey, urlLabel) = Validation.Set(nameof(command.Url));
                response.Messages[urlKey] = [$"{nameof(Organization).SplitPascalCase()} with {urlLabel} {command.Url} already exists in the system"];
                response.Success = false;
                return response;
            }

            var entity = command.Adapt<Organization>();
            this._context.Organization.Update(entity);
            await this._context.SaveChangesAsync();

            response.Value = entity.Adapt<OrganizationResult>();
            return response;
        }
    }
}
