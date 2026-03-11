using Auth.Schemas;
using System.Net;

using Errors = Auth.Constants.Messages;

namespace Auth.Constants
{
    public static class HttpClients
    {
        public const string AUTHENTICATION_API_CLIENT = "AuthenticationApiClient";
    }

    public static class ChallengeTypes
    {
        public const string OOB = "oob";
    }

    public class MessageCodes : Dictionary<HttpStatusCode, Dictionary<string, (string key, List<string>? messages)>>
    { }

    public class Followups : HashSet<string>
    { }

    public static class UserRegisterResponses
    {
        public static readonly MessageCodes MessageCodes = new()
        {
            [HttpStatusCode.BadRequest] = new()
            {
                ["invalid_password"] = (
                    nameof(UserRegistration.Password),
                    [
                        "Password does not meet the strength requirements"
                    ]
                )
            },
            [HttpStatusCode.Conflict] = new()
            {
                ["auth0_idp_error"] = (
                    nameof(UserRegistration.Email),
                    [
                        "Email is already registered in the system"
                    ]
                )
            }
        };
    }

    public static class UserUpdateResponses
    {
        public static readonly MessageCodes MessageCodes = new()
        {
            [HttpStatusCode.Conflict] = new()
            {
                ["auth0_idp_error"] = (
                    nameof(UserUpdate.Email),
                    [
                        "Email is already registered in the system"
                    ]
                )
            }
        };
    }
    public static class UserUpdatePasswordResponses
    {
        public static readonly MessageCodes MessageCodes = new()
        {
            [HttpStatusCode.BadRequest] = new()
            {
                ["invalid_password"] = (
                    nameof(UserRegistration.Password),
                    [
                        "Password does not meet the strength requirements"
                    ]
                )
            }
        };
    }


    public static class SessionLoginResponses
    {
        public static readonly MessageCodes MessageCodes = new()
        {
            [HttpStatusCode.Forbidden] = new()
            {
                ["blocked_user"] = (
                    Errors.GLOBAL_ERROR_KEY,
                    [
                        "This account is blocked"
                    ]
                ),
                ["too_many_attempts"] = (
                    Errors.GLOBAL_ERROR_KEY,
                    [
                        "This account has attempted to log in with the wrong credentials too many times"
                    ]
                ),
                ["invalid_grant"] = (
                    nameof(UserRegistration.Password),
                    null
                )
            }
        };

        public static readonly Followups Followups =
        [
            "mfa_required"
        ];
    }

    public static class MfaCompleteResponses
    {
        public static readonly MessageCodes MessageCodes = new()
        {
            [HttpStatusCode.Forbidden] = new()
            {
                ["invalid_grant"] = (
                    nameof(MfaInfo.Code),
                    [
                        "Wrong or expired verification code"
                    ]
                ),
                ["expired_token"] = (
                    nameof(MfaInfo.Code),
                    [
                        "Wrong or expired verification code"
                    ]
                )
            },
            [HttpStatusCode.Unauthorized] = new()
            {
                ["invalid_token"] = (
                    nameof(MfaInfo.Code),
                    [
                        "This operation is not valid or has expired. Please login in again"
                    ]
                )
            },
            [HttpStatusCode.TooManyRequests] = new()
            {
                ["too_many_attempts"] = (
                    nameof(MfaInfo.Code),
                    [
                        "You attempted to perform this action too many times. Please wait a moment before trying again"
                    ]
                )
            }
        };
    }
}
