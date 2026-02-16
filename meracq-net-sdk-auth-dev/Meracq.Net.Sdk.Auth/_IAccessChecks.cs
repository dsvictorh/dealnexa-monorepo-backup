namespace Meracq.Net.Sdk.Auth
{
    /// <summary>
    /// Defines the contract for access control checks for organizations, companies, and deals
    /// based on ownership, membership, and role hierarchy.
    /// </summary>
    public interface IAccessChecks
    {

        /// <summary>
        /// Gets an existing app user record from the database or creates one to return if not existing
        /// </summary>
        /// <param name="authId">User's external identifer</param>
        /// <param name="authName">User's external name</param>
        /// <param name="authEmail">User's external email</param>
        /// <returns>App user id</returns>
        Task<int?> AccessAppUser(string authId, string authName, string authEmail);

        /// <summary>
        /// Determines whether a user has access to an organization based on
        /// ownership or organization membership roleId rank.
        /// </summary>
        /// <param name="organizationId">Organization identifier.</param>
        /// <param name="appUserId">User unique id.</param>
        /// <param name="organizationRoleId">Minimum organization rank required.</param>
        /// <returns>
        /// Tuple with valid boolean flag and other relevant values.
        /// </returns>
        Task<(bool valid, int? organizationOwnerId)> AccessOrganization(int organizationId, int appUserId, int organizationRoleId);

        /// <summary>
        /// Determines whether a user has access to a company through organization
        /// ownership, organization admin membership, company team membership roleId rank, or direct company
        /// membership roleId rank.
        /// </summary>
        /// <param name="companyId">Company identifier.</param>
        /// <param name="appUserId">User unique id.</param>
        /// <param name="organizationRoleId">Minimum organization rank required.</param>
        /// <param name="companyRoleId">Minimum company rank required.</param>
        /// <returns>
        /// Tuple with valid boolean flag and other relevant values.
        /// </returns>
        Task<(bool valid, int? organizationId, int? organizationOwnerId)> AccessCompany(int companyId, int appUserId, int organizationRoleId, int companyRoleId);

        /// <summary>
        /// Determines whether a user has access to a specific action inside a deal.
        /// </summary>
        /// <param name="dealId">Deal identifier.</param>
        /// <param name="appUserId">User unique id.</param>
        /// <param name="organizationRoleId">Minimum organization rank required.</param>
        /// <param name="companyRoleId">Minimum company rank required.</param>
        /// <param name="dealPermissionId">Deal permission id.</param>
        /// <returns>
        /// Tuple with valid boolean flag and other relevant values.
        /// </returns>
        Task<(bool valid, int? organizationId, int? companyId, int? organizationOwnerId)> AccessDeal(long dealId, int appUserId, int organizationRoleId, int companyRoleId, int dealPermissionId);
    }
}
