using BusinessLayer.Commands;
using BusinessLayer.Results;
using DataLayer.Database.Entities;
using DataLayer.Repositories;
using Mapster;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace BusinessLayer.Services
{
    internal class OrganizationCompanyTeamService : IOrganizationCompanyTeamService
    {

        private readonly IRepositoryContext _context;

        public OrganizationCompanyTeamService(IRepositoryContext context)
        {
            this._context = context;
        }

        public async Task<bool> OrganizationCompanyTeamExists(Expression<Func<OrganizationCompanyTeam, bool>> query)
        {
            return await this._context.OrganizationCompanyTeam.Query.AnyAsync(query);
        }

        public async Task<List<OrganizationCompanyTeamResult>> ListOrganizationCompanyTeams(ListOrganizationCompanyTeams command)
        {
            var organizationCompanyTeams = await _context.OrganizationCompanyTeam.Query
                .Include(oct => oct.OrganizationTeam)
                .Where(oct => oct.OrganizationCompanyId == command.OrganizationCompanyId)
                .OrderBy(oct => oct.OrganizationTeam.Name)
                .AsNoTracking()
                .ToListAsync();

            var result = organizationCompanyTeams.Adapt<List<OrganizationCompanyTeamResult>>();
            return result;
        }

        public async Task<OrganizationCompanyTeamResult> InsertOrganizationCompanyTeam(InsertOrganizationCompanyTeam command)
        {
            var organizationCompanyTeam = command.Adapt<OrganizationCompanyTeam>();

            this._context.OrganizationCompanyTeam.Insert(organizationCompanyTeam);
            await _context.SaveChangesAsync();

            var result = organizationCompanyTeam.Adapt<OrganizationCompanyTeamResult>();
            return result;
        }

        public async Task<OrganizationCompanyTeamResult?> DeleteOrganizationCompanyTeam(DeleteOrganizationCompanyTeam command)
        {
            var organizationCompanyTeam = await _context.OrganizationCompanyTeam.Query
                .Include(otm => otm.OrganizationTeam)
                .FirstOrDefaultAsync(oct => oct.Id == command.OrganizationCompanyTeamId 
                    && oct.OrganizationCompanyId == command.Claims.OrganizationCompanyId);

            if (organizationCompanyTeam == null)
            {
                return null;
            }

            _context.OrganizationCompanyTeam.Delete(organizationCompanyTeam);
            await _context.SaveChangesAsync();

            var result = organizationCompanyTeam.Adapt<OrganizationCompanyTeamResult>();
            return result;
        }
    }
}
