using BusinessLayer.Commands;
using BusinessLayer.Constants;
using BusinessLayer.Extensions;
using BusinessLayer.Results;
using BusinessLayer.Utils;
using DataLayer.Constants;
using DataLayer.Database.Entities;
using DataLayer.Extensions;
using DataLayer.Repositories;
using Mapster;
using Meracq.Net.Sdk.Auth;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace BusinessLayer.Services
{
    internal class OrganizationMemberService : IOrganizationMemberService
    {
        private readonly IRepositoryContext _context;

        public OrganizationMemberService(IRepositoryContext context)
        {
            this._context = context;
        }

        public async Task<ServiceResponse<PaginatedResult<OrganizationMemberResult>>> ListPaginatedOrganizationMembers(ListPaginatedOrganizationMembers command)
        {
            var response = new ServiceResponse<PaginatedResult<OrganizationMemberResult>>();
            var search = command.Search?.ToLower();

            var (items, page) = await this._context.OrganizationMember.Query
                    .Include(om => om.AppUser)
                    .Include(om => om.OrganizationRole)
                    .Where(om => om.OrganizationId == command.OrganizationId
                        && (string.IsNullOrEmpty(search) 
                        || (om.AppUser.Username.ToLower().Contains(search)
                            || om.AppUser.AuthName.ToLower().Contains(search)
                            || om.AppUser.AuthEmail.ToLower().Contains(search))))
                    .OrderBy(om => om.AppUser.AuthName)
                    .ThenBy(om => om.AppUser.Username)
                    .ThenBy(om => om.AppUser.AuthEmail)
                    .AsNoTracking()
                    .ToPaginatedResultAsync(command.Page, command.Size);

            response.Value = new PaginatedResult<OrganizationMemberResult>
            {
                Items = items.Select(om => om.Adapt<OrganizationMemberResult>()).ToList(),
                Page = page
            };
            return response;
        }

        public async Task<ServiceResponse<OrganizationMemberResult>> InsertOrganizationMember(InsertOrganizationMember command)
        {
            var response = new ServiceResponse<OrganizationMemberResult>();

            var appUser = await this._context.AppUser.Query.FirstOrDefaultAsync(au => au.Id == command.AppUserId);
            if (appUser == null)
            {
                var (appUserKey, appUserLabel) = ValidationField.Set(nameof(command.AppUserId), "Id");
                response.Messages[appUserKey] = [$"{nameof(AppUser).SplitPascalCase()} does not exist in the system"];
                response.Success = false;
                return response;
            }

            if (!await this._context.Organization.Query.AnyAsync(o => o.Id == command.OrganizationId))
            {
                var (organizationKey, organizationLabel) = ValidationField.Set(nameof(command.OrganizationId), "Id");
                response.Messages[organizationKey] = [$"{nameof(Organization)} does not exist in the system"];
                response.Success = false;
                return response;
            }

            if (await this._context.OrganizationMember.Query
                .AnyAsync(om => om.OrganizationId == command.OrganizationId
                    && om.AppUserId == command.AppUserId)
            )
            {
                var (appUserKey, appUserLabel) = ValidationField.Set(nameof(command.AppUserId), "Id");
                response.Messages[appUserKey] = [$"{nameof(OrganizationMember).SplitPascalCase()} already exists in this organization"];
                response.Success = false;
                return response;
            }

            var organizationMember = command.Adapt<OrganizationMember>();

            this._context.OrganizationMember.Insert(organizationMember);
            await this._context.SaveChangesAsync();

            organizationMember.OrganizationRole = EntityValues.OrganizationRoles[organizationMember.OrganizationRoleId];
            organizationMember.AppUser = appUser;
            response.Value = organizationMember.Adapt<OrganizationMemberResult>();
            return response;
        }

        public async Task<ServiceResponse<OrganizationMemberResult>> UpdateOrganizationMember(UpdateOrganizationMember command)
        {
            var response = new ServiceResponse<OrganizationMemberResult>();

            if (command.OrganizationMemberId == command.CommandOrganizationOwnerId)
            {
                response.StatusCode = HttpStatusCode.Forbidden;
                response.Success = false;
                response.Messages.Add(Messages.GLOBAL_ERROR_KEY, ["Owner cannot be updated in the organization"]);
                return response;
            }

            var organizationMember = await this._context.OrganizationMember.Query
                .Include(om => om.AppUser)
                .FirstOrDefaultAsync(om => om.Id == command.OrganizationMemberId && om.OrganizationId == command.OrganizationId);

            if (organizationMember == null)
            {
                response.StatusCode = HttpStatusCode.NotFound;
                response.Success = false;
                response.Messages.Add(Messages.GLOBAL_ERROR_KEY, [$"{nameof(OrganizationMember).SplitPascalCase()} does not exist in the system"]);
                return response;
            }

            if (command.CommandAppUserId != command.CommandOrganizationOwnerId
                && organizationMember.AppUserId != command.CommandAppUserId
                && organizationMember.OrganizationRoleId == (int)OrganizationRoles.Admin)
            {
                response.StatusCode = HttpStatusCode.Forbidden;
                response.Success = false;
                response.Messages.Add(Messages.GLOBAL_ERROR_KEY, ["You cannot update the information from another admin"]);
                return response;
            }

            command.Adapt(organizationMember);
            this._context.OrganizationMember.Update(organizationMember);
            await this._context.SaveChangesAsync();

            organizationMember.OrganizationRole = EntityValues.OrganizationRoles[organizationMember.OrganizationRoleId];
            response.Value = organizationMember.Adapt<OrganizationMemberResult>();
            return response;
        }

        public async Task<ServiceResponse<OrganizationMemberResult>> DeleteOrganizationMember(DeleteOrganizationMember command)
        {
            var response = new ServiceResponse<OrganizationMemberResult>();

            var organizationMember = await this._context.OrganizationMember.Query
                .Include(om => om.AppUser)
                .Include(om => om.OrganizationRole)
                .FirstOrDefaultAsync(om => om.Id == command.OrganizationMemberId && om.OrganizationId == command.OrganizationId);

            if (organizationMember == null)
            {
                response.StatusCode = HttpStatusCode.NotFound;
                response.Success = false;
                response.Messages.Add(Messages.GLOBAL_ERROR_KEY, [$"{nameof(OrganizationMember).SplitPascalCase()} does not exist in the system"]);
                return response;
            }

            if (organizationMember.AppUserId == command.CommandOrganizationOwnerId)
            {
                response.StatusCode = HttpStatusCode.Forbidden;
                response.Success = false;
                response.Messages.Add(Messages.GLOBAL_ERROR_KEY, ["Owner cannot be removed from an organization"]);
                return response;
            }

            if (command.CommandAppUserId != command.CommandOrganizationOwnerId
                && organizationMember.AppUserId != command.CommandAppUserId
                && organizationMember.OrganizationRoleId == (int)OrganizationRoles.Admin)
            {
                response.StatusCode = HttpStatusCode.Forbidden;
                response.Success = false;
                response.Messages.Add(Messages.GLOBAL_ERROR_KEY, ["You cannot remove another admin"]);
                return response;
            }

            this._context.OrganizationMember.Delete(organizationMember);
            await this._context.SaveChangesAsync();

            response.Value = organizationMember.Adapt<OrganizationMemberResult>();
            return response;
        }
    }
}
