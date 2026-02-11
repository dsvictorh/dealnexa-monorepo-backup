using System.Text.Json.Serialization;

namespace Auth.Models
{
    public class TokenDataDto
    {
        public required string AccessToken { get; set; }
        
        public required string IdToken { get; set; }
        
        public required string RefreshToken { get; set; }
    }

    public class FollowupDto
    {
        public required string Code { get; set; }
        
        public required Dictionary<string, string>? Metadata { get; set; }
    }

    public class MfaChallengeDto
    {
        public required string Token { get; set; }
        public required string Oob { get; set; }
    }

}