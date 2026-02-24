using BusinessLayer.Commands;
using BusinessLayer.Results;
using DataLayer.Database.Entities;
using System.Linq.Expressions;

namespace BusinessLayer.Services
{
    public interface IOrganizationCompanyMemberService
    {
        Task<bool> OrganizationCompanyMemberExists(Expression<Func<OrganizationCompanyMember, bool>> query);
        Task<PaginatedResult<OrganizationCompanyMemberResult>> ListPaginatedOrganizationCompanyMembers(ListPaginatedOrganizationCompanyMembers command);
        Task<OrganizationCompanyMemberResult> InsertOrganizationCompanyMember(InsertOrganizationCompanyMember command);
        Task<OrganizationCompanyMemberResult?> UpdateOrganizationCompanyMember(UpdateOrganizationCompanyMember command);
        Task<OrganizationCompanyMemberResult?> DeleteOrganizationCompanyMember(DeleteOrganizationCompanyMember command);
    }
}
