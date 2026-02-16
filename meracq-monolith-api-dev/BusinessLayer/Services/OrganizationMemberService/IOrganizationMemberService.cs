using BusinessLayer.Commands;
using BusinessLayer.Results;

namespace BusinessLayer.Services
{
    public interface IOrganizationMemberService
    {
        Task<ServiceResponse<PaginatedResult<OrganizationMemberResult>>> ListPaginatedOrganizationMembers(ListPaginatedOrganizationMembers command);
        Task<ServiceResponse<OrganizationMemberResult>> InsertOrganizationMember(InsertOrganizationMember command);
        Task<ServiceResponse<OrganizationMemberResult>> UpdateOrganizationMember(UpdateOrganizationMember command);
        Task<ServiceResponse<OrganizationMemberResult>> DeleteOrganizationMember(DeleteOrganizationMember command);
    }
}
