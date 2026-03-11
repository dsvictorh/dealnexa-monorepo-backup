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
                "External user id {accountId} not registered in the system. Creating user registry...",
                authId
            );

            //Get up to 40 characters from the fullName property for the username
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
        /// ownership or organization membership.
        /// </summary>
        /// <param name="organizationId">Organization identifier.</param>
        /// <param name="appUserId">User unique id.</param>
        /// <param name="organizationRoleId">Minimum organization rank required.</param>
        /// <param name="allOrganization">Boolean flag that allows access to all users related to the organization.</param>
        /// <returns>
        /// Tuple with valid boolean flag and other relevant values.
        /// </returns>
        public async Task<(bool valid, int? organizationAppUserId)> AccessOrganization(int organizationId, int appUserId, int organizationRoleId, bool allOrganization)
        {
            var organization = await this._database.Organization
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.Id == organizationId
                    && !o.IsDeleted
                    &&
                    (
                        // User is the organizaton owner
                        o.AppUserId == appUserId

                        // As organization member user is role of similar or greater rank, or all organization is enabled
                        || this._database.OrganizationMember.Any(om =>
                                    om.OrganizationId == o.Id
                                    && om.AppUserId == appUserId
                                    && (allOrganization || om.OrganizationRoleId <= organizationRoleId)
                                    && !om.IsSuspended)
                        ||
                        (
                            //If all organization is enabled include deal users
                            allOrganization
                            && this._database.DealUser.Any(du =>
                                    du.Deal.OrganizationCompany.OrganizationId == o.Id
                                    && du.AppUserId == appUserId)
                        )
                    )
                );

            return (organization != null, organization?.AppUserId);
        }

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
        public async Task<(bool valid, int? organizationAppUserId)> AccessOrganizationCompany(int organizationId, int organizationCompanyId, int appUserId, int organizationRoleId, int organizationCompanyRoleId)
        {
            //This complex check for permissions results in a low weight query regardless of the subqueries because of indexes in these tables
            var company = await this._database.OrganizationCompany
                .AsNoTracking()
                .Include(oc => oc.Organization)
                .FirstOrDefaultAsync(oc => oc.Id == organizationCompanyId
                    && !oc.IsDeleted
                    && oc.OrganizationId == organizationId
                    && !oc.Organization.IsDeleted
                    &&
                    (
                        // User is the organizaton owner
                        oc.Organization.AppUserId == appUserId

                        // User is an organization member
                        || this._database.OrganizationMember.Any(om =>
                            om.OrganizationId == oc.OrganizationId
                            && om.AppUserId == appUserId
                            && !om.IsSuspended
                            &&
                            (
                                // As organization member user is role of similar or greater rank or role is not specified
                                om.OrganizationRoleId <= organizationRoleId

                                // As team member of team assigned to company user is role of similar or greater rank
                                || this._database.OrganizationCompanyTeam.Any(oct => oct.OrganizationCompanyId == oc.Id
                                        && this._database.OrganizationTeamMember.Any(otm =>
                                            otm.OrganizationTeamId == oct.OrganizationTeamId
                                            && otm.OrganizationMemberId == om.Id
                                            && otm.OrganizationCompanyRoleId <= organizationCompanyRoleId))

                                // As member assigned to company user is role of similar or greater rank
                                || this._database.OrganizationCompanyMember.Any(ocm =>
                                    ocm.OrganizationCompanyId == oc.Id
                                    && ocm.OrganizationMemberId == om.Id
                                    && ocm.OrganizationCompanyRoleId <= organizationCompanyRoleId)

                            ))
                    )
                );

            return (company != null, company?.Organization.AppUserId);
        }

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
        public async Task<(bool valid, int? organizationId, int? organizationCompanyId, int? organizationAppUserId)> AccessDeal(long dealId, int appUserId, int organizationRoleId, int organizationCompanyRoleId, int dealPermissionId)
        {
            //This complex check for permissions results in a low weight query regardless of the subqueries because of indexes in these tables
            var deal = await this._database.Deal
                .Include(d => d.OrganizationCompany)
                .ThenInclude(oc => oc.Organization)
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == dealId
                    && !d.OrganizationCompany.IsDeleted
                    && !d.OrganizationCompany.Organization.IsDeleted
                    &&
                    (
                        // User is the organizaton owner
                        d.OrganizationCompany.Organization.AppUserId == appUserId

                        // User is an organization member
                        || this._database.OrganizationMember.Any(om =>
                                om.OrganizationId == d.OrganizationCompany.OrganizationId
                                && om.AppUserId == appUserId
                                && !om.IsSuspended
                                &&
                                (
                                    // As organization member user is role of similar or greater rank or role
                                    om.OrganizationRoleId <= organizationRoleId

                                    // User is deal owner
                                    || d.OrganizationMemberId == om.Id

                                    // As team member of team assigned to company user is role of similar or greater rank or role is not specified
                                    || this._database.OrganizationCompanyTeam.Any(oct =>
                                        oct.OrganizationCompanyId == d.OrganizationCompanyId
                                        && this._database.OrganizationTeamMember.Any(otm =>
                                            otm.OrganizationTeamId == oct.OrganizationTeamId
                                            && otm.OrganizationMemberId == om.Id
                                            && (organizationCompanyRoleId == 0
                                                || otm.OrganizationCompanyRoleId <= organizationCompanyRoleId)))

                                    // As member assigned to company user is role of similar or greater rank or role is not specified
                                    || this._database.OrganizationCompanyMember.Any(ocm =>
                                        ocm.OrganizationCompanyId == d.OrganizationCompanyId
                                        && ocm.OrganizationMemberId == om.Id
                                        && (organizationCompanyRoleId == 0
                                            || ocm.OrganizationCompanyRoleId <= organizationCompanyRoleId))
                                ))

                        // User is a deal user
                        || this._database.DealUser.Any(du => du.DealId == dealId
                                && du.AppUserId == appUserId
                                // As user assigned to deal user has exact permission
                                && this._database.DealUserPermission.Any(dup =>
                                    dup.DealUserId == du.Id
                                    && dup.DealPermissionId == dealPermissionId))
                    )
                );

            return (deal != null, deal?.OrganizationCompany.OrganizationId, deal?.OrganizationCompanyId, deal?.OrganizationCompany.Organization.AppUserId);
        }
    }
}
