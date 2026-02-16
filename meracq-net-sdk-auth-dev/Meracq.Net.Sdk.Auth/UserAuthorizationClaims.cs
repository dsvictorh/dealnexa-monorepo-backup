namespace Meracq.Net.Sdk.Auth
{
    /// <summary>
    /// Represents resolved authorization claims extracted from a validated
    /// security token and enriched with organization, company and/or deal context.
    /// </summary>
    public class UserAuthorizationClaims
    {
        /// <summary>
        /// User's unique numeric id.
        /// </summary>
        public required int AppUserId { get; init; }

        /// <summary>
        /// User's external identifier.
        /// </summary>
        public required string AuthId { get; init; }

        /// <summary>
        /// User's external name.
        /// </summary>
        public required string AuthName { get; init; }

        /// <summary>
        /// User's external email address.
        /// </summary>
        public required string AuthEmail { get; init; }


        /// <summary>
        /// Value indicating whether the user's email address is verified.
        /// </summary>
        public required bool AuthEmailVerified { get; init; }

        /// <summary>
        /// Organization's owner id
        /// </summary>
        public int? OrganizationOwnerId { get; internal set; }

        /// <summary>
        /// Organization identifier associated with the
        /// current authorization context, if applicable.
        /// </summary>
        public int? OrganizationId { get; internal set; }

        /// <summary>
        /// Company identifier associated with the
        /// current authorization context, if applicable.
        /// </summary>
        public int? CompanyId { get; internal set; }

        /// <summary>
        /// Deal identifier associated with the
        /// current authorization context, if applicable.
        /// </summary>
        public long? DealId { get; internal set; }
    }
}
