using DataLayer.Database.Entities;
using Meracq.Net.Sdk.Auth;

namespace BusinessLayer.Models
{
    internal class UserOrganizationModel
    {
        public required Organization Organization { get; set; }
        public required AppUser AppUser { get; set; }
        public required OrganizationRoles? OrganizationRole { get; set; }

    }
}
