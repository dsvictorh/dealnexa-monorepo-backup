using BusinessLayer.Commands;
using BusinessLayer.Results;

namespace BusinessLayer.Services
{
    public interface IOrganizationTeamService
    {
        Task<ServiceResponse<PaginatedResult<OrganizationTeamResult>>> ListPaginatedOrganizationTeams(ListPaginatedOrganizationTeam command);
        Task<ServiceResponse<OrganizationTeamResult>> InsertOrganizationTeam(InsertOrganizationTeam command);
        Task<ServiceResponse<OrganizationTeamResult>> UpdateOrganizationTeam(UpdateOrganizationTeam command);
        Task<ServiceResponse<OrganizationTeamResult>> DeleteOrganizationTeam(DeleteOrganizationTeam command);
    }
}
