using BusinessLayer.Commands;
using BusinessLayer.Results;

namespace BusinessLayer.Services
{
    public interface IOrganizationService
    {
        Task<ServiceResponse<OrganizationResult>> InsertOrganization(InsertOrganization command);
        Task<ServiceResponse<OrganizationResult>> UpdateOrganization(UpdateOrganizationInfo command);
        Task<ServiceResponse<ListResult<OrganizationResult>>> ListUserOrganizations(ListUserOrganizations command);
    }
}
