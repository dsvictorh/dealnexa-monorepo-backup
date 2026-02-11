using Meracq.Net.Sdk.Auth.Database;
using Microsoft.EntityFrameworkCore;

namespace Meracq.Net.Sdk.Auth
{
    /// <summary>
    /// Provides access control checks for organizations, companies, and deals
    /// based on ownership, membership, and role hierarchy.
    /// </summary>
    public class AccessChecks : IAccessChecks
    {
        private readonly MeracqOrganizationAuthDb _database;

        public AccessChecks(MeracqOrganizationAuthDb database)
        {
            this._database = database;
        }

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
        public async Task<bool> AccessOrganization(long organizationId, string authId, int organizationRoleId)
        {
            return await this._database.Organization.AnyAsync(o =>
                o.Id == organizationId
                && (
                    // User is the organizaton owner
                    o.AuthId == authId

                    // As organization member user is role of similar or greater rank
                    || this._database.OrganizationMember.Any(om =>
                        om.OrganizationId == o.Id
                        && om.AuthId == authId
                        && om.OrganizationRoleId <= organizationRoleId
                    )
                )
            );
        }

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
        /// Tuple containing <c>true</c> if the user has access to the company; otherwise, <c>false</c>
        /// and organizationId if access is granted.
        /// </returns>
        public async Task<(bool valid, long organizationId)> AccessCompany(long companyId, string authId, int organizationRoleId, int companyRoleId)
        {
            //This complex check for permissions results in a query weight on O(1) because of indexes in these tables
            var company = await this._database.Company
                .FirstOrDefaultAsync(c =>
                    c.Id == companyId
                    && (
                        // User is the organizaton owner
                        c.Organization.AuthId == authId

                        // User is an organization member
                        || this._database.OrganizationMember.Any(om =>
                            om.OrganizationId == c.OrganizationId
                            && om.AuthId == authId
                            && (
                                // As organization member user is role of similar or greater rank
                                om.OrganizationRoleId <= organizationRoleId

                                // As team member of team assigned to company user is role of similar or greater rank
                                || this._database.CompanyTeam.Any(ct =>
                                       ct.CompanyId == c.Id
                                        && this._database.OrganizationTeamMember.Any(otm =>
                                           otm.OrganizationTeamId == ct.OrganizationTeamId
                                            && otm.OrganizationMemberId == om.Id
                                            && otm.CompanyRoleId <= companyRoleId
                                    ))

                                // As member assigned to company user is role of similar or greater rank
                                || this._database.CompanyMember.Any(cm =>
                                    cm.CompanyId == c.Id
                                    && cm.OrganizationMemberId == om.Id
                                    && cm.CompanyRoleId <= companyRoleId
                                )
                            )
                        )
                    )
                );

            return (company != null, company?.OrganizationId ?? 0);
        }

        /// <summary>
        /// Determines whether a user has access to a specific action inside a deal.
        /// </summary>
        /// <param name="dealId">Deal identifier.</param>
        /// <param name="authId">User identifier.</param>
        /// <param name="organizationRoleId">Minimum organization rank required.</param>
        /// <param name="companyRoleId">Minimum company rank required.</param>
        /// <param name="dealPermissionId">Deal permission id.</param>
        /// <returns>
        /// Tuple containing <c>true</c> if the user has access to the deal; otherwise, <c>false</c>
        /// as well as organizationId and companyId if access is granted.
        /// </returns>
        public async Task<(bool valid, long organizationId, long companyId)> AccessDeal(long dealId, string authId, int organizationRoleId, int companyRoleId, int dealPermissionId)
        {
            //This complex check for permissions results in a query weight on O(1) because of indexes in these tables
            var deal = await this._database.Deal
                .Include(d => d.Company)
                .FirstOrDefaultAsync(d =>
                    d.Id == dealId
                    && (
                        // User is the organizaton owner
                        d.Company.Organization.AuthId == authId

                        // User is an organization member
                        || this._database.OrganizationMember.Any(om =>
                            om.OrganizationId == d.Company.OrganizationId
                            && om.AuthId == authId
                            && (
                                // As organization member user is role of similar or greater rank
                                om.OrganizationRoleId <= organizationRoleId

                                // As team member of team assigned to company user is role of similar or greater rank
                                || this._database.CompanyTeam.Any(ct =>
                                    ct.CompanyId == d.CompanyId
                                    && this._database.OrganizationTeamMember.Any(otm =>
                                        otm.OrganizationTeamId == ct.OrganizationTeamId
                                        && otm.OrganizationMemberId == om.Id
                                        && otm.CompanyRoleId <= companyRoleId
                                    )
                                )

                                // As member assigned to company user is role of similar or greater rank
                                || this._database.CompanyMember.Any(cm =>
                                    cm.CompanyId == d.CompanyId
                                    && cm.OrganizationMemberId == om.Id
                                    && cm.CompanyRoleId <= companyRoleId
                                )
                            )
                        )

                        // User is deal owner
                        || d.OrganizationMember.AuthId == authId

                        // User is a deal user
                        || (this._database.DealUser.Any(du =>
                            du.DealId == dealId
                            && du.AuthId == authId
                            // As user assigned to deal user has exact permission or no permission is specified
                            && this._database.DealUserPermission.Any(dup =>
                                dup.DealUserId == du.Id
                                && (dealPermissionId == 0 || dup.DealPermissionId == dealPermissionId)
                            ))
                        )
                    )
                );

            return (deal != null, deal?.Company.OrganizationId ?? 0, deal?.CompanyId ?? 0);
        }
    }
}
