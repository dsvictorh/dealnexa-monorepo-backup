using System.Text.RegularExpressions;

namespace WebApi.Constants
{
    public static partial class AppUserValidations
    {
        public const short USERNAME_MAX_LENGTH = 50;

        [GeneratedRegex(@"^([a-z0-9]+\.)*[a-z0-9]+$")]
        private static partial Regex UsernamePolicyRegex();
        public static readonly Regex UsernamePolicy = UsernamePolicyRegex();
    }

    public static partial class OrganizationValidations
    {
        public const short NAME_MAX_LENGTH = 50;
        public const short URL_MAX_LENGTH = 50;

        [GeneratedRegex(@"^([a-z0-9]+-)*[a-z0-9]+$")]
        private static partial Regex UrlPolicyRegex();
        public static readonly Regex UrlPolicy = UrlPolicyRegex();
    }

    public static partial class CompanyValidations
    {
        public const short NAME_MAX_LENGTH = 50;
    }

    public static partial class DealValidations
    {
        public const short NAME_MAX_LENGTH = 50;
        public const short SELLER_NAME_MAX_LENGTH = 50;
    }

    public static partial class DealMilestoneValidations
    {
        public const short NAME_MAX_LENGTH = 50;
        public const short NOTES_MAX_LENGTH = 500;
    }
}
