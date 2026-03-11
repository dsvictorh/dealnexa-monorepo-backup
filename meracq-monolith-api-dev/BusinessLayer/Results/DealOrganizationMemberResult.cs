using DataLayer.Database.Entities;

namespace BusinessLayer.Results
{
    public class DealOrganizationMemberResult : AppUserResult
    {
        public required OrganizationRoleResult OrganizationRole { get; set; }
        public required OrganizationCompanyRoleResult OrganizationCompanyRole { get; set; }
        public required OrganizationTeam? OrganizationTeam { get; set; }
    }
}