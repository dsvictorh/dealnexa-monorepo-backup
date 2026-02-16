namespace BusinessLayer.Results
{
    public class OrganizationMemberResult : Result
    {
        public required int Id { get; set; }
        public required AppUserResult AppUser { get; set; }
        public required OrganizationRoleResult OrganizationRole { get; set; }
        public required bool IsSuspended { get; set; }
    }
}
