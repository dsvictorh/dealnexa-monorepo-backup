using Meracq.Net.Sdk.Auth.Database;
using Meracq.Net.Sdk.Auth.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.RegularExpressions;

namespace Meracq.Net.Sdk.Auth
{
    /// <summary>
    /// Provides access control checks for organizations, companies, and deals
    /// based on ownership, membership, and role hierarchy.
    /// </summary>
    public class AccessChecks : IAccessChecks
    {
        private readonly MeracqOrganizationAuthDb _database;
        private readonly ILogger<AccessChecks> _logger;

        public AccessChecks(MeracqOrganizationAuthDb database, ILogger<AccessChecks> logger)
        {
            this._database = database;
            this._logger = logger;
        }

        /// <summary>
        /// Gets an existing app user record from the database or creates one to return if not existing
        /// </summary>
        /// <param name="authId">User's external identifer</param>
        /// <param name="authName">User's external name</param>
        /// <param name="authEmail">User's external email</param>
        /// <returns>App user id</returns>
        public async Task<int?> AccessAppUser(string authId, string authName, string authEmail)
        {
            var appUser = await this._database.AppUser
                .AsNoTracking()
                .FirstOrDefaultAsync(au => au.AuthId == authId);

            if (appUser != null)
            {
                return appUser.Id;
            }

            this._logger.LogInformation(
                "External user id {authId} not registered in the system. Creating user registry...",
                authId
            );

            //Get up to 40 characters from the authName property for the username
            var nameChunks = authName
                .Split(" ")
                .Select(nc => nc.Substring(0, Math.Min(nc.Length, 10)))
                .Take(4);

            var rand = new Random();
            //Replace all non username valid values
            var username = Regex.Replace(string.Join(".", nameChunks), @"[^a-zA-Z0-9\.]", "").ToLower();
            appUser = new AppUser
            {
                AuthId = authId,
                AuthName = authName,
                AuthEmail = authEmail
            };

            for (var i = 0; i < AccessChecksConfiguration.MAX_USER_CREATION_RETRIES; i++)
            {
                //Randomize name and try to add user if username doesn't exist
                appUser.Username = username + rand.Next(100000, 999999);
                bool usernameExists = await this._database.AppUser.AnyAsync(au => au.Username == appUser.Username);
                if (!usernameExists)
                {
                    this._database.AppUser.Add(appUser);
                    await this._database.SaveChangesAsync();

                    return appUser.Id;
                }
            }

            //If max tries exceeded fail operation 
            return null;
        }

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
        public async Task<(bool valid, int? organizationOwnerId)> AccessOrganization(int organizationId, int appUserId, int organizationRoleId)
        {
            var organization = await this._database.Organization
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.Id == organizationId
                    && !o.IsDeleted
                    && (
                        // User is the organizaton owner
                        o.AppUserId == appUserId

                        // As organization member user is role of similar or greater rank
                        || this._database.OrganizationMember.Any(om =>
                            om.OrganizationId == o.Id
                            && om.AppUserId == appUserId
                            && om.OrganizationRoleId <= organizationRoleId
                            && !om.IsSuspended
                        )
                    )
                );

            return (organization != null, organization?.AppUserId);
        }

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
        public async Task<(bool valid, int? organizationId, int? organizationOwnerId)> AccessCompany(int companyId, int appUserId, int organizationRoleId, int companyRoleId)
        {
            //This complex check for permissions results in a low weight query regardless of the subqueries because of indexes in these tables
            var company = await this._database.Company
                .AsNoTracking()
                .Include(c => c.Organization)
                .FirstOrDefaultAsync(c => c.Id == companyId
                    && !c.IsDeleted
                    && !c.Organization.IsDeleted
                    && (
                        // User is the organizaton owner
                        c.Organization.AppUserId == appUserId

                        // User is an organization member
                        || this._database.OrganizationMember.Any(om =>
                            om.OrganizationId == c.OrganizationId
                            && om.AppUserId == appUserId
                            && !om.IsSuspended
                            && (
                                // As organization member user is role of similar or greater rank
                                om.OrganizationRoleId <= organizationRoleId

                                // As team member of team assigned to company user is role of similar or greater rank
                                || this._database.CompanyTeam.Any(ct => ct.CompanyId == c.Id
                                    && this._database.OrganizationTeamMember.Any(otm =>
                                        otm.OrganizationTeamId == ct.OrganizationTeamId
                                        && otm.OrganizationMemberId == om.Id
                                        && otm.CompanyRoleId <= companyRoleId
                                    )
                                )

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

            return (company != null, company?.OrganizationId, company?.Organization.AppUserId);
        }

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
        public async Task<(bool valid, int? organizationId, int? companyId, int? organizationOwnerId)> AccessDeal(long dealId, int appUserId, int organizationRoleId, int companyRoleId, int dealPermissionId)
        {
            //This complex check for permissions results in a low weight query regardless of the subqueries because of indexes in these tables
            var deal = await this._database.Deal
                .Include(d => d.Company)
                .ThenInclude(c => c.Organization)
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == dealId
                    && !d.Company.IsDeleted
                    && !d.Company.Organization.IsDeleted
                    && (
                        // User is the organizaton owner
                        d.Company.Organization.AppUserId == appUserId

                        // User is an organization member
                        || this._database.OrganizationMember.Any(om =>
                            om.OrganizationId == d.Company.OrganizationId
                            && om.AppUserId == appUserId
                            && !om.IsSuspended
                            && (
                                // As organization member user is role of similar or greater rank
                                om.OrganizationRoleId <= organizationRoleId

                                // User is deal owner
                                || d.OrganizationMemberId == om.Id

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

                        // User is a deal user
                        || (this._database.DealUser.Any(du => du.DealId == dealId
                                && du.AppUserId == appUserId
                                // As user assigned to deal user has exact permission or no permission is specified
                                && this._database.DealUserPermission.Any(dup =>
                                    dup.DealUserId == du.Id
                                    && (dealPermissionId == 0 || dup.DealPermissionId == dealPermissionId)
                                )
                            )
                        )
                    )
                );

            return (deal != null, deal?.Company.OrganizationId, deal?.CompanyId, deal?.Company.Organization.AppUserId);
        }
    }
}
