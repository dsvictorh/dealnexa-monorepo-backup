using Meracq.Net.Sdk.Auth;

namespace WebApi.DataTransferObjects
{
    public class GetUserOrganizationDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Url { get; set; } = null!;
        public int AppUserId { get; set; }
        public OrganizationRoles OrganizationRole { get; set; }
    }

    public class InsertOrganizationDto
    {
        public string? Name { get; set; }
        public string? Url { get; set; }
    }

    public class UpdateOrganizationInfoDto
    {
        public string? Name { get; set; }
        public string? Url { get; set; }
    }
}
