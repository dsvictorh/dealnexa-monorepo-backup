using BusinessLayer.Commands;
using BusinessLayer.Results;
using DataLayer.Database.Entities;
using System.Linq.Expressions;

namespace BusinessLayer.Services
{
    public interface IOrganizationCompanyTeamService
    {
        Task<bool> OrganizationCompanyTeamExists(Expression<Func<OrganizationCompanyTeam, bool>> query);
        Task<List<OrganizationCompanyTeamResult>> ListOrganizationCompanyTeams(ListOrganizationCompanyTeams command);
        Task<OrganizationCompanyTeamResult> InsertOrganizationCompanyTeam(InsertOrganizationCompanyTeam command);
        Task<OrganizationCompanyTeamResult?> DeleteOrganizationCompanyTeam(DeleteOrganizationCompanyTeam command);
    }
}
