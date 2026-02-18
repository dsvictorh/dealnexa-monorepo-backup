using BusinessLayer.Commands;
using BusinessLayer.Constants;
using BusinessLayer.Extensions;
using BusinessLayer.Models;
using BusinessLayer.Results;
using BusinessLayer.Utils;
using DataLayer.Database.Entities;
using DataLayer.Repositories;
using Mapster;
using Meracq.Net.Sdk.Auth;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace BusinessLayer.Services
{
    internal class OrganizationService : IOrganizationService
    {
        private readonly IRepositoryContext _context;

        public OrganizationService(IRepositoryContext context)
        {
            this._context = context;
        }

        public async Task<ServiceResponse<ListResult<UserOrganizationResult>>> ListUserOrganizations(ListUserOrganizations command)
        {
            var response = new ServiceResponse<ListResult<UserOrganizationResult>>();

            var organizationUsersUnion = await this._context.OrganizationMember.Query
                .Where(om => om.AppUserId == command.AppUserId && !om.IsSuspended && !om.Organization.IsDeleted)
                .Select(om => new { om.Organization, OrganizationRole = (int?)om.OrganizationRoleId })
                .Union(this._context.DealUser.Query
                    .Where(du => du.AppUserId == command.AppUserId)
                    .Select(du => new { du.Deal.Company.Organization, OrganizationRole = (int?)null }))
                .AsNoTracking()
                .ToListAsync();

            var organizationUsers = organizationUsersUnion
                .GroupBy(g => g.Organization.Id)
                .Select(g => new
                {
                    g.First().Organization,
                    OrganizationRole = g.Max(x => x.OrganizationRole)
                }.Adapt<UserOrganizationModel>())
                .OrderBy(g => g.Organization.Name)
                .ToList();

            response.Value = organizationUsers.Adapt<ListResult<UserOrganizationResult>>();
            return response;
        }

        public async Task<ServiceResponse<UserOrganizationResult>> InsertOrganization(InsertOrganization command)
        {
            var response = new ServiceResponse<UserOrganizationResult>();

            var organizationUrlExists = await this._context.Organization.Query.AnyAsync(o => o.Url == command.Url);
            if (organizationUrlExists)
            {
                var (urlKey, urlLabel) = ValidationField.Set(nameof(command.Url));
                response.Messages[urlKey] = [$"{nameof(Organization)} with {urlLabel.ToLower()} {command.Url} already exists in the system"];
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


            response.Value = organization.Adapt<UserOrganizationResult>();
            return response;
        }

        public async Task<ServiceResponse<UserOrganizationResult>> UpdateOrganization(UpdateOrganization command)
        {
            var response = new ServiceResponse<UserOrganizationResult>();

            var organizationUrlExists = await this._context.Organization.Query.AnyAsync(o => o.Url == command.Url && o.Id != command.OrganizationId && !o.IsDeleted);
            if (organizationUrlExists)
            {
                var (urlKey, urlLabel) = ValidationField.Set(nameof(command.Url));
                response.Messages[urlKey] = [$"{nameof(Organization)} with {urlLabel} {command.Url} already exists in the system"];
                response.Success = false;
                return response;
            }

            var organization = await this._context.Organization.Query.FirstOrDefaultAsync(o => o.Id == command.OrganizationId && !o.IsDeleted);
            if (organization == null)
            {
                response.StatusCode = HttpStatusCode.NotFound;
                response.Success = false;
                response.Messages.Add(Messages.GLOBAL_ERROR_KEY, [$"{nameof(Organization)} does not exist in the system"]);
                return response;
            }

            command.Adapt(organization);
            this._context.Organization.Update(organization);
            await this._context.SaveChangesAsync();

            response.Value = organization.Adapt<UserOrganizationResult>();
            return response;
        }
    }
}
