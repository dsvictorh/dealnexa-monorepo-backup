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
        None,
        OverviewView,
        ApprovalsView,
        ApprovalsCreateEdit,
        ApprovalsDelete,
        DueDiligenceView,
        DueDiligenceCreateEdit,
        DueDiligenceDelete,
        DueDiligenceManageCategories,
        DueDiligenceAnnotateDocuments,
        DocumentsView,
        DocumentsUpload,
        DocumentsDelete,
        FinancialView,
        CommunicationView,
        CommunicationComment,
        AuditTrailView,
        PostCloseView
    }
}

