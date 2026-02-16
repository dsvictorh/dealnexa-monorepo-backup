using BusinessLayer.Commands;
using BusinessLayer.Results;

namespace BusinessLayer.Services
{
    public interface IOrganizationService
    {
        Task<ServiceResponse<ListResult<UserOrganizationResult>>> ListUserOrganizations(ListUserOrganizations command);
        Task<ServiceResponse<UserOrganizationResult>> InsertOrganization(InsertOrganization command);
        Task<ServiceResponse<UserOrganizationResult>> UpdateOrganization(UpdateOrganizationInfo command);
    }
}
