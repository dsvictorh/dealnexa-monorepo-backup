using BusinessLayer.Commands;
using BusinessLayer.Results;
using DataLayer.Database.Entities;
using System.Linq.Expressions;

namespace BusinessLayer.Services
{
    public interface IOrganizationTeamService
    {
        Task<bool> OrganizationTeamExists(Expression<Func<OrganizationTeam, bool>> query);
        Task<PaginatedResult<OrganizationTeamResult>> ListPaginatedOrganizationTeams(ListPaginatedOrganizationTeam command);
        Task<OrganizationTeamResult?> GetOrganizationTeam(GetOrganizationTeam command);
        Task<OrganizationTeamResult> InsertOrganizationTeam(InsertOrganizationTeam command);
        Task<OrganizationTeamResult?> UpdateOrganizationTeam(UpdateOrganizationTeam command);
        Task<OrganizationTeamResult?> DeleteOrganizationTeam(DeleteOrganizationTeam command);
    }
}
