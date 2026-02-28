using Meracq.Net.Sdk.Auth;

namespace WebApi.DataTransferObjects
{
    public class GetUserOrganizationDto : GetOrganizationDto
    {
        public OrganizationRoles? OrganizationRole { get; set; }
    }

    public class GetOrganizationDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Url { get; set; } = null!;
        public DateTime CreatedOn { get; set; }
        public GetAppUserDto AppUser { get; set; } = null!;
    }

    public class InsertUpdateOrganizationDto
    {
        public string? Name { get; set; }
        public string? Url { get; set; }
    }
}
