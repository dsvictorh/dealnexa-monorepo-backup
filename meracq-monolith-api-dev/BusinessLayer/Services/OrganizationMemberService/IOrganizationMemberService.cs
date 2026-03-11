using BusinessLayer.Commands;
using BusinessLayer.Results;
using DataLayer.Database.Entities;
using System.Linq.Expressions;

namespace BusinessLayer.Services
{
    public interface IOrganizationMemberService
    {
        Task<bool> OrganizationMemberExists(Expression<Func<OrganizationMember, bool>> query);
        Task<PaginatedResult<OrganizationMemberResult>> ListPaginatedOrganizationMembers(ListPaginatedOrganizationMembers command);
        Task<OrganizationMemberResult?> GetOrganizationMember(GetOrganizationMember command);
        Task<OrganizationMemberResult?> InsertOrganizationMember(InsertOrganizationMember command, Dictionary<string, List<string>> forbiddenOperationMessages);
        Task<OrganizationMemberResult?> UpdateOrganizationMember(UpdateOrganizationMember command, Dictionary<string, List<string>> forbiddenOperationMessages);
        Task<OrganizationMemberResult?> DeleteOrganizationMember(DeleteOrganizationMember command, Dictionary<string, List<string>> forbiddenOperationMessages);
    }
}
