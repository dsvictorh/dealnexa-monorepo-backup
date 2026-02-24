using Meracq.Net.Sdk.Auth;

namespace BusinessLayer.Results
{
    public class UserOrganizationResult : OrganizationResult
    {
        public required OrganizationRoles? OrganizationRole { get; set; }
    }
}
