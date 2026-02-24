using BusinessLayer.Commands;
using BusinessLayer.Results;
using DataLayer.Database.Entities;
using System.Linq.Expressions;

namespace BusinessLayer.Services
{
    public interface IOrganizationTeamMemberService
    {
        Task<bool> OrganizationTeamMemberExists(Expression<Func<OrganizationTeamMember, bool>> query);
        Task<PaginatedResult<OrganizationTeamMemberResult>> ListPaginatedOrganizationTeamMembers(ListPaginatedOrganizationTeamMembers command);
        Task<OrganizationTeamMemberResult?> InsertOrganizationTeamMember(InsertOrganizationTeamMember command, Dictionary<string, List<string>> forbiddenOperationMessages);
        Task<OrganizationTeamMemberResult?> UpdateOrganizationTeamMember(UpdateOrganizationTeamMember command);
        Task<OrganizationTeamMemberResult?> DeleteOrganizationTeamMember(DeleteOrganizationTeamMember command);
    }
}