using Meracq.Net.Sdk.Auth.Database.Entities;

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
        /// ownership or organization membership.
        /// </summary>
        /// <param name="organizationId">Organization identifier.</param>
        /// <param name="appUserId">User unique id.</param>
        /// <param name="organizationRoleId">Minimum organization rank required.</param>
        /// <param name="allOrganization">Boolean flag that allows access to all users related to the organization.</param>
        /// <returns>
        /// Tuple with valid boolean flag and other relevant values.
        /// </returns>
        Task<(bool valid, int? organizationAppUserId)> AccessOrganization(int organizationId, int appUserId, int organizationRoleId, bool allOrganization);

        /// <summary>
        /// Determines whether a user has access to an organization company through organization
        /// ownership, organization membership, company team membership, or direct company membership.
        /// </summary>
        /// <param name="organizationId">Organization identifier.</param>
        /// <param name="organizationCompanyId">Company identifier.</param>
        /// <param name="appUserId">User unique id.</param>
        /// <param name="organizationRoleId">Minimum organization rank required.</param>
        /// <param name="organizationCompanyRoleId">Minimum company rank required.</param>
        /// <returns>
        /// Tuple with valid boolean flag and other relevant values.
        /// </returns>
        Task<(bool valid, int? organizationAppUserId)> AccessOrganizationCompany(int organizationId, int organizationCompanyId, int appUserId, int organizationRoleId, int organizationCompanyRoleId);

        /// <summary>
        /// Determines whether a user has access to deal through organization
        /// ownership, organization membership, company team membership, direct company membership,}
        /// deal ownership or specific deal permission.
        /// </summary>
        /// <param name="dealId">Deal identifier.</param>
        /// <param name="appUserId">User unique id.</param>
        /// <param name="organizationRoleId">Minimum organization rank required.</param>
        /// <param name="organizationCompanyRoleId">Minimum company rank required.</param>
        /// <param name="dealPermissionId">Deal permission id.</param>
        /// <returns>
        /// Tuple with valid boolean flag and other relevant values.
        /// </returns>
        Task<(bool valid, int? organizationId, int? organizationCompanyId, int? organizationAppUserId)> AccessDeal(long dealId, int appUserId, int organizationRoleId, int organizationCompanyRoleId, int dealPermissionId);
    }
}
