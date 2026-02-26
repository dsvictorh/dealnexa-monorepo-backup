namespace BusinessLayer.Results
{
    public class OrganizationResult
    {
        public required int Id { get; set; }
        public required string Name { get; set; }
        public required string Url { get; set; }
        public required DateTime CreatedOn { get; set; }
        public required AppUserResult AppUser { get; set; }
    }
}
