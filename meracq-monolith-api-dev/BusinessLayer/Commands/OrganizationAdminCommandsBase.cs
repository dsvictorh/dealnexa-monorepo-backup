namespace BusinessLayer.Commands
{
    /// <summary>
    /// This base class ensures that user authorization claims AppUserId and OrganizationOwnerId are attached to the command
    /// </summary>
    public class OrganizationAdminCommandsBase
    {
        public required int CommandAppUserId { get; init; }
        public required int CommandOrganizationOwnerId { get; init; }
    }
}
