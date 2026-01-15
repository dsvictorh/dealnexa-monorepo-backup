using Auth.Models;
using DealNexa.Net.Sdk.Topic.Core;
using Newtonsoft.Json;

namespace Auth.Schemas
{
    public class UserRegistration : Schema
    {
        public required string Email { get; set; }
        public required string FullName { get; set; }
        public required string Password { get; set; }

        [JsonProperty("app_metadata")]
        public RegisterAppMetadata AppMetadata { get; private set; }

        public UserRegistration()
        {
            this.AppMetadata = new RegisterAppMetadata();
        }
    }

    public class RegisterAppMetadata
    {
        [JsonProperty("created_on_service")]
        public bool CreatedOnService { get; private set; } = true;
    }
}
