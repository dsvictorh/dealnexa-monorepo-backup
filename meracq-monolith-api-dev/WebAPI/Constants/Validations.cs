using System.Text.RegularExpressions;

namespace WebApi.Constants
{
    public static partial class OrganizationValidations
    {
        public const short NAME_MAX_LENGTH = 50;
        public const short URL_MAX_LENGTH = 50;
        public const short INTERNAL_USERNAME_MAX_LENGTH = 50;

        [GeneratedRegex(@"^([a-z0-9]+-)*[a-z0-9]+$")]
        private static partial Regex UrlPolicyRegex();
        public static readonly Regex UrlPolicy = UrlPolicyRegex();

        [GeneratedRegex(@"^([a-z0-9]+\.)*[a-z0-9]+$")]
        private static partial Regex InternalUsernamePolicyRegex();
        public static readonly Regex InternalUsernamePolicy = InternalUsernamePolicyRegex();
    }
}
