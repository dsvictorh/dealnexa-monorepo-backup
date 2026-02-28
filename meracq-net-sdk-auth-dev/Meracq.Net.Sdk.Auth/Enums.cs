namespace Meracq.Net.Sdk.Auth
{
    /// <summary>
    /// Defines organization-level roles used to evaluate authorization
    /// requirements and role hierarchy within an organization.
    /// </summary>
    public enum OrganizationRoles
    {
        /// <summary>
        /// No organization role
        /// </summary>
        None,

        /// <summary>
        /// Organization administrators.
        /// </summary>
        Admin,

        /// <summary>
        /// Allows access to standard organization members.
        /// </summary>
        Member
    }

    /// <summary>
    /// Defines organization-company-level roles used to evaluate authorization requirements
    /// and role hierarchy within a company context.
    /// </summary>
    public enum OrganizationCompanyRoles
    {
        /// <summary>
        /// No organization company role
        /// </summary>
        None,

        /// <summary>
        /// Organzation company members with write access.
        /// </summary>
        Write,

        /// <summary>
        /// Organization company member with read access.
        /// </summary>
        Read
    }

    /// <summary>
    /// Defines permissions used to evaluate authorization requirements
    /// within a deal context.
    /// </summary>
    public enum DealPermissions
    {
        /// <summary>
        /// No deal permission
        /// </summary>
        None = 0,
        OverviewView = 1,
        ApprovalsView = 2,
        ApprovalsCreateEdit = 3,
        ApprovalsDelete = 4,
        DueDiligenceView = 5,
        DueDiligenceCreateEdit = 6,
        DueDiligenceDelete = 7,
        DueDiligenceManageCategories = 8,
        DueDiligenceAnnotateDocuments = 9,
        DocumentsView = 10,
        DocumentsUpload = 11,
        DocumentsDelete = 12,
        FinancialView = 13,
        CommunicationView = 14,
        CommunicationComment = 15,
        AuditTrailView = 16,
        PostCloseView = 17
    }
}

