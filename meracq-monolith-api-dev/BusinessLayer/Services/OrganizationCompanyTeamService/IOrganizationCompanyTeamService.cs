using BusinessLayer.Commands;
using BusinessLayer.Results;
using DataLayer.Database.Entities;
using System.Linq.Expressions;

namespace BusinessLayer.Services
{
    public interface IOrganizationCompanyTeamService
    {
        Task<bool> OrganizationCompanyTeamExists(Expression<Func<OrganizationCompanyTeam, bool>> query);
        Task<List<OrganizationCompanyTeamResult>> ListOrganizationCompanyTeams(AuthorizeCommand command);
        Task<OrganizationCompanyTeamResult?> InsertOrganizationCompanyTeam(InsertOrganizationCompanyTeam command, Dictionary<string, List<string>> forbiddenOperationMessages);
        Task<OrganizationCompanyTeamResult?> DeleteOrganizationCompanyTeam(DeleteOrganizationCompanyTeam command);
    }
}
