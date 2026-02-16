namespace BusinessLayer.Results
{
    public class AppUserResult : Result
    {
        public required int Id { get; set; }
        public required string Username { get; set; }
        public required string AuthId { get; set; }
        public required string AuthName { get; set; }
        public required string AuthEmail { get; set; }
    }
}
