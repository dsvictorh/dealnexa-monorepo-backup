namespace Meracq.Net.Sdk.Auth
{
    /// <summary>
    /// Represents resolved authorization claims extracted from a validated
    /// security token and enriched with organization, company and/or deal context.
    /// </summary>
    public class UserAuthorizationClaims
    {
        /// <summary>
        /// User's external account id.
        /// </summary>
        public required string AuthId { get; init; }

        /// <summary>
        /// User's external account name.
        /// </summary>
        public required string AuthName { get; init; }

        /// <summary>
        /// User's external account email.
        /// </summary>
        public required string AuthEmail { get; init; }

        /// <summary>
        /// User's external account verified status.
        /// </summary>
        public required bool AuthVerified { get; init; }

        /// <summary>
        /// App user's id.
        /// </summary>
        public required int AppUserId { get; init; }

        /// <summary>
        /// Organization owner's id
        /// </summary>
        public int? OrganizationAppUserId { get; internal set; }

        /// <summary>
        /// Organization identifier associated with the
        /// current authorization context, if applicable.
        /// </summary>
        public int? OrganizationId { get; internal set; }

        /// <summary>
        /// Organization company identifier associated with the
        /// current authorization context, if applicable.
        /// </summary>
        public int? OrganizationCompanyId { get; internal set; }

        /// <summary>
        /// Deal identifier associated with the
        /// current authorization context, if applicable.
        /// </summary>
        public long? DealId { get; internal set; }
    }
}
