using System.Text.RegularExpressions;

namespace ApiGateway.Constants
{
    public static partial class UserValidations
    { 
        public const short EMAIL_MAX_LENGTH = 254;
        public const short FULL_NAME_MAX_LENGTH = 128;
        public const short PASSWORD_MIN_LENGTH = 8;
        public const short PASSWORD_MAX_LENGTH = 72;
        public const short ORGANIZATION_NAME_MIN_LENGTH = 3;
        public const short ORGANIZATION_NAME_MAX_LENGTH = 50;
        public const short ORGANIZATION_DISPLAY_NAME_MAX_LENGTH = 128;

        [GeneratedRegex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z\d]).{8,72}$")]
        private static partial Regex PasswordPolicyRegex();
        public static readonly Regex PasswordPolicy = PasswordPolicyRegex();

        [GeneratedRegex(@"^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$")]
        private static partial Regex EmailPolicyRegex();
        public static readonly Regex EmailPolicy = EmailPolicyRegex();

        [GeneratedRegex(@"^[a-z0-9]+(-[a-z0-9]+)*$")]
        private static partial Regex OrganizationNamePolicyRegex();
        public static readonly Regex OrganizationNamePolicy = OrganizationNamePolicyRegex();
    }
}
