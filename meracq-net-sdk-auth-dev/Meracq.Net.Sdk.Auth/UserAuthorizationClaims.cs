namespace Meracq.Net.Sdk.Auth
{
    /// <summary>
    /// Represents resolved authorization claims extracted from a validated
    /// security token and enriched with organization and company context.
    /// </summary>
    public class UserAuthorizationClaims
    {
        /// <summary>
        /// Unique identifier of the authenticated user.
        /// </summary>
        public required string AuthId { get; init; }

        /// <summary>
        /// User's email address.
        /// </summary>
        public required string AuthEmail { get; init; }

        /// <summary>
        /// User's name.
        /// </summary>
        public required string AuthName { get; init; }

        /// <summary>
        /// Value indicating whether the user's email address is verified.
        /// </summary>
        public required bool AuthEmailVerified { get; init; }

        /// <summary>
        /// Organization identifier associated with the
        /// current authorization context, if applicable.
        /// </summary>
        public long? OrganizationId { get; set; }

        /// <summary>
        /// Company identifier associated with the
        /// current authorization context, if applicable.
        /// </summary>
        public long? CompanyId { get; set; }

        /// <summary>
        /// Deal identifier associated with the
        /// current authorization context, if applicable.
        /// </summary>
        public long? DealId { get; set; }
    }
}
