using BusinessLayer.Commands;
using BusinessLayer.Results;
using DataLayer.Database.Entities;
using DataLayer.Extensions;
using DataLayer.Repositories;
using Mapster;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace BusinessLayer.Services
{
    internal class OrganizationTeamService : IOrganizationTeamService
    {

        private readonly IRepositoryContext _context;

        public OrganizationTeamService(IRepositoryContext context)
        {
            this._context = context;
        }

        public Task<bool> OrganizationTeamExists(Expression<Func<OrganizationTeam, bool>> query)
        {
            return this._context.OrganizationTeam.Query.AnyAsync(query);
        }

        public async Task<PaginatedResult<OrganizationTeamResult>> ListPaginatedOrganizationTeams(ListPaginatedOrganizationTeam command)
        {
            var search = command.Search?.ToLower();

            var (items, page) = await _context.OrganizationTeam.Query
                .Where(ot => ot.OrganizationId == command.Claims.OrganizationId
                    && (string.IsNullOrEmpty(search)
                        || ot.Name.ToLower().Contains(search))
                    && (!command.ExcludedCompanyId.HasValue
                            || !this._context.OrganizationCompanyTeam.Query.Any(oct => oct.OrganizationTeamId == ot.Id
                                && oct.OrganizationCompanyId == command.ExcludedCompanyId))
                )
                .OrderBy(ot => ot.Name)
                .AsNoTracking()
                .ToPaginatedResultAsync(command.Page, command.Size);

            var result = new PaginatedResult<OrganizationTeamResult>
            {
                Items = items.Select(ot => ot.Adapt<OrganizationTeamResult>()).ToList(),
                Page = page
            };

            return result;
        }

        public async Task<OrganizationTeamResult?> GetOrganizationTeam(GetOrganizationTeam command)
        {
            var organizationTeam = await this._context.OrganizationTeam.Query
                .AsNoTracking()
                .FirstOrDefaultAsync(ot => ot.Id == command.OrganizationTeamId && ot.OrganizationId == command.OrganizationId);

            if (organizationTeam == null)
            {
                return null;
            }

            var result = organizationTeam.Adapt<OrganizationTeamResult>();
            return result;
        }

        public async Task<OrganizationTeamResult> InsertOrganizationTeam(InsertOrganizationTeam command)
        {
            var organizationTeam = command.Adapt<OrganizationTeam>();

            _context.OrganizationTeam.Insert(organizationTeam);
            await _context.SaveChangesAsync();

            var result = organizationTeam.Adapt<OrganizationTeamResult>();
            return result;
        }

        public async Task<OrganizationTeamResult?> UpdateOrganizationTeam(UpdateOrganizationTeam command)
        {
            var organizationTeam = await _context.OrganizationTeam.Query
                .FirstOrDefaultAsync(ot => ot.Id == command.OrganizationTeamId
                    && ot.OrganizationId == command.Claims.OrganizationId);

            if (organizationTeam == null)
            {
                return null;
            }

            command.Adapt(organizationTeam);
            _context.OrganizationTeam.Update(organizationTeam);
            await _context.SaveChangesAsync();

            var result = organizationTeam.Adapt<OrganizationTeamResult>();
            return result;
        }

        public async Task<OrganizationTeamResult?> DeleteOrganizationTeam(DeleteOrganizationTeam command)
        {

            var organizationTeam = await _context.OrganizationTeam.Query
                .FirstOrDefaultAsync(ot => ot.Id == command.OrganizationTeamId
                    && ot.OrganizationId == command.Claims.OrganizationId);

            if (organizationTeam == null)
            {
                return null;
            }

            _context.OrganizationTeam.Delete(organizationTeam);
            await _context.SaveChangesAsync();

            var result = organizationTeam.Adapt<OrganizationTeamResult>();
            return result;
        }
    }
}
