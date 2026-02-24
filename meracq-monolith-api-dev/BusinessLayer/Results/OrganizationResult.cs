namespace BusinessLayer.Results
{
    public class OrganizationResult
    {
        public required int Id { get; set; }
        public required string Name { get; set; }
        public required string Url { get; set; }
        public required int AppUserId { get; set; }
    }
}
