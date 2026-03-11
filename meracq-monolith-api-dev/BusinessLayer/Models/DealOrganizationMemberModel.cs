using DataLayer.Database.Entities;

namespace BusinessLayer.Models
{
    public class DealOrganizationMemberModel
    {
        public required AppUser AppUser { get; set; }
        public required OrganizationRole OrganizationRole { get; set; }
        public required OrganizationCompanyRole OrganizationCompanyRole { get; set; }
        public required OrganizationTeam? OrganizationTeam { get; set; }

    }
}