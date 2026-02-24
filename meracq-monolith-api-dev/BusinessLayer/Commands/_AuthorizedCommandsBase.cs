using Meracq.Net.Sdk.Auth;

namespace BusinessLayer.Commands
{
    /// <summary>
    /// This base class ensures that user authorization claims are attached to the command
    /// </summary>
    public class AuthorizedCommandsBase
    {
        public required UserAuthorizationClaims Claims {  get; set; }
    }
}
