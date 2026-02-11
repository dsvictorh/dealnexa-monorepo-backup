namespace BusinessLayer.Commands
{
    public class AuthUserCommandsBase
    {
        public required string AuthId { get; set; }
        public required string AuthName { get; set; }
        public required string AuthEmail { get; set; }
    }
}
