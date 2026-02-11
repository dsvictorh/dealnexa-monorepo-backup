namespace Meracq.Net.Sdk.Auth
{
    /// <summary>
    /// Defines the contract for access control checks for organizations, companies, and deals
    /// based on ownership, membership, and role hierarchy.
    /// </summary>
    public interface IAccessChecks
    {
        /// <summary>
        /// Determines whether a user has access to an organization based on
        /// ownership or organization membership roleId rank.
        /// </summary>
        /// <param name="organizationId">Organization identifier.</param>
        /// <param name="authId">User identifier.</param>
        /// <param name="organizationRoleId">Minimum organization rank required.</param>
        /// <returns>
        /// <c>true</c> if the user has access to the organization; otherwise, <c>false</c>.
        /// </returns>
        Task<bool> AccessOrganization(long organizationId, string authId, int organizationRoleId);

        /// <summary>
        /// Determines whether a user has access to a company through organization
        /// ownership, organization admin membership, company team membership roleId rank, or direct company
        /// membership roleId rank.
        /// </summary>
        /// <param name="companyId">Company identifier.</param>
        /// <param name="authId">User identifier.</param>
        /// <param name="organizationRoleId">Minimum organization rank required.</param>
        /// <param name="companyRoleId">Minimum company rank required.</param>
        /// <returns>
        /// <c>true</c> if the user has access to the company; otherwise, <c>false</c>.
        /// </returns>
        Task<(bool valid, long organizationId)> AccessCompany(long companyId, string authId, int organizationRoleId, int companyRoleId);

        /// <summary>
        /// Determines whether a user has access to a specific action inside a deal.
        /// </summary>
        /// <param name="dealId">Deal identifier.</param>
        /// <param name="authId">User identifier.</param>
        /// <param name="organizationRoleId">Minimum organization rank required.</param>
        /// <param name="companyRoleId">Minimum company rank required.</param>
        /// <param name="dealPermissionId">Deal permission id.</param>
        /// <returns>
         /// <c>true</c> if the user has access to the deal action; otherwise, <c>false</c>.
        /// </returns>
        Task<(bool valid, long organizationId, long companyId)> AccessDeal(long dealId, string authId, int organizationRoleId, int companyRoleId, int dealPermissionId);
    }
}
