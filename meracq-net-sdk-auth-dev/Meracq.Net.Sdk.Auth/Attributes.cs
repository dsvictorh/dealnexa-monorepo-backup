namespace Meracq.Net.Sdk.Auth
{
    /// <summary>
    /// Specifies organization-level authorization requirements for a controller or action
    /// based on the required organization role.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class AuthorizeOrganizationAttribute : Attribute
    {
        /// <summary>
        /// Minimum organization rank required.
        /// </summary>
        public OrganizationRoles OrganizationRole { get; }

        /// <param name="organizationRole">Minimum organization rank required.</param>
        public AuthorizeOrganizationAttribute(
            OrganizationRoles organizationRole = OrganizationRoles.Member
        )
        {
            this.OrganizationRole = organizationRole;
        }
    }

    /// <summary>
    /// Specifies company-level authorization requirements for a controller or action
    /// based on the required company role.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class AuthorizeCompanyAttribute : Attribute
    {
        /// <summary>
        /// Minimum company rank required.
        /// </summary>
        public CompanyRoles CompanyRole { get; }

        /// <summary>
        /// Minimum organization rank required.
        /// </summary>
        public OrganizationRoles OrganizationRole { get; }

        /// <param name="companyRole">Minimum company rank required.</param>
        /// <param name="organizationRole">Minimum organization rank required.</param>
        public AuthorizeCompanyAttribute(
            CompanyRoles companyRole = CompanyRoles.Read,
            OrganizationRoles organizationRole = OrganizationRoles.Member
        )
        {
            this.CompanyRole = companyRole;
            this.OrganizationRole = organizationRole;
        }
    }

    /// <summary>
    /// Specifies deal-level authorization requirements for a controller or action
    /// based on a deal permission.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class AuthorizeDealAttribute : Attribute
    {
        /// <summary>
        /// Deal permission.
        /// </summary>
        public DealPermissions DealPermission { get; }

        /// <summary>
        /// Minimum company rank required.
        /// </summary>
        public CompanyRoles CompanyRole { get; }

        /// <summary>
        /// Minimum organization rank required.
        /// </summary>
        public OrganizationRoles OrganizationRole { get; }

        /// <param name="dealPermission">Deal permission.</param>
        /// <param name="companyRole">Minimum company rank required.</param>
        /// <param name="organizationRole">Minimum organization rank required.</param>
        public AuthorizeDealAttribute(
            DealPermissions dealPermission = DealPermissions.None,
            CompanyRoles companyRole = CompanyRoles.Read,
            OrganizationRoles organizationRole = OrganizationRoles.Member
        )
        {
            this.DealPermission = dealPermission;
            this.CompanyRole = companyRole;
            this.OrganizationRole = organizationRole;
        }
    }

    /// <summary>
    /// Indicates that a controller or action requires a logged in user
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class AuthorizeAttribute : Attribute
    {
        /// <summary>
        /// Flag that marks if the action allows for unverified users.
        /// </summary>
        public bool AllowUnverified { get; }

        /// <param name="allowUnverified">Flag that marks if the action allows for unverified users.</param>
        public AuthorizeAttribute(bool allowUnverified = false)
        {
            this.AllowUnverified = allowUnverified;
        }
    }
}
