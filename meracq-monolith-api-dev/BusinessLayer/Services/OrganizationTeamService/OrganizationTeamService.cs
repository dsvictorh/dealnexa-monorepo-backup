using BusinessLayer.Commands;
using BusinessLayer.Constants;
using BusinessLayer.Extensions;
using BusinessLayer.Results;
using BusinessLayer.Utils;
using DataLayer.Database.Entities;
using DataLayer.Extensions;
using DataLayer.Repositories;
using Mapster;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace BusinessLayer.Services
{
    internal class OrganizationTeamService : IOrganizationTeamService
    {

        private readonly IRepositoryContext _context;

        public OrganizationTeamService(IRepositoryContext context)
        {
            this._context = context;
        }

        public async Task<ServiceResponse<PaginatedResult<OrganizationTeamResult>>> ListPaginatedOrganizationTeams(ListPaginatedOrganizationTeam command)
        {
            var response = new ServiceResponse<PaginatedResult<OrganizationTeamResult>>();
            var search = command.Search?.ToLower();

            var (items, page) = await _context.OrganizationTeam.Query
                .Where(ot => ot.OrganizationId == command.OrganizationId
                    && (string.IsNullOrEmpty(search)
                        || ot.Name.ToLower().Contains(search)))
                .OrderBy(ot => ot.Name)
                .AsNoTracking()
                .ToPaginatedResultAsync(command.Page, command.Size);

            response.Value = new PaginatedResult<OrganizationTeamResult>
            {
                Items = items.Select(ot => ot.Adapt<OrganizationTeamResult>()).ToList(),
                Page = page
            };

            return response;
        }

        public async Task<ServiceResponse<OrganizationTeamResult>> InsertOrganizationTeam(InsertOrganizationTeam command)
        {
            var response = new ServiceResponse<OrganizationTeamResult>();

            if (!await _context.Organization.Query.AnyAsync(o => o.Id == command.OrganizationId))
            {
                var (organizationKey, organizationLabel) = ValidationField.Set(nameof(command.OrganizationId), "Id");
                response.Messages[organizationKey] = [$"{nameof(Organization)} does not exist in the system"];
                response.Success = false;
                return response;
            }

            var organizationTeam = command.Adapt<OrganizationTeam>();

            _context.OrganizationTeam.Insert(organizationTeam);
            await _context.SaveChangesAsync();

            response.Value = organizationTeam.Adapt<OrganizationTeamResult>();
            return response;
        }

        public async Task<ServiceResponse<OrganizationTeamResult>> UpdateOrganizationTeam(UpdateOrganizationTeam command)
        {
            var response = new ServiceResponse<OrganizationTeamResult>();

            var organizationTeam = await _context.OrganizationTeam.Query
                .FirstOrDefaultAsync(ot => ot.Id == command.OrganizationTeamId && ot.OrganizationId == command.OrganizationId);

            if (organizationTeam == null)
            {
                response.StatusCode = HttpStatusCode.NotFound;
                response.Success = false;
                response.Messages.Add(Messages.GLOBAL_ERROR_KEY, [$"{nameof(OrganizationTeam).SplitPascalCase()} does not exist in the system"]);
                return response;
            }

            command.Adapt(organizationTeam);
            _context.OrganizationTeam.Update(organizationTeam);
            await _context.SaveChangesAsync();

            response.Value = organizationTeam.Adapt<OrganizationTeamResult>();
            return response;
        }

        public async Task<ServiceResponse<OrganizationTeamResult>> DeleteOrganizationTeam(DeleteOrganizationTeam command)
        {
            var response = new ServiceResponse<OrganizationTeamResult>();

            var organizationTeam = await _context.OrganizationTeam.Query
                .FirstOrDefaultAsync(ot => ot.Id == command.OrganizationTeamId && ot.OrganizationId == command.OrganizationId);

            if (organizationTeam == null)
            {
                response.StatusCode = HttpStatusCode.NotFound;
                response.Success = false;
                response.Messages.Add(Messages.GLOBAL_ERROR_KEY, [$"{nameof(OrganizationTeam).SplitPascalCase()} does not exist in the system"]);
                return response;
            }

            _context.OrganizationTeam.Delete(organizationTeam);
            await _context.SaveChangesAsync();

            response.Value = organizationTeam.Adapt<OrganizationTeamResult>();
            return response;
        }
    }
}
