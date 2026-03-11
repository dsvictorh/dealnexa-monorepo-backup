using BusinessLayer.Commands;
using BusinessLayer.Results;
using DataLayer.Database.Entities;
using System.Linq.Expressions;

namespace BusinessLayer.Services
{
    public interface IOrganizationCompanyMemberService
    {
        Task<bool> OrganizationCompanyMemberExists(Expression<Func<OrganizationCompanyMember, bool>> query);
        Task<PaginatedResult<OrganizationCompanyMemberResult>> ListPaginatedOrganizationCompanyMembers(ListAuthorizedPaginatedCommand command);
        Task<OrganizationCompanyMemberResult?> InsertOrganizationCompanyMember(InsertOrganizationCompanyMember command, Dictionary<string, List<string>> forbiddenOperationMessages);
        Task<OrganizationCompanyMemberResult?> UpdateOrganizationCompanyMember(UpdateOrganizationCompanyMember command, Dictionary<string, List<string>> forbiddenOperationMessages);
        Task<OrganizationCompanyMemberResult?> DeleteOrganizationCompanyMember(DeleteOrganizationCompanyMember command);
    }
}
