namespace Meracq.Net.Sdk.Auth
{
    /// <summary>
    /// Defines organization-level roles used to evaluate authorization
    /// requirements and role hierarchy within an organization.
    /// </summary>
    public enum OrganizationRoles
    {
        /// <summary>
        /// Allows access only to the organization owner.
        /// </summary>
        OwnerOnly,

        /// <summary>
        /// Allows access to organization administrators.
        /// </summary>
        Admin,

        /// <summary>
        /// Allows access to standard organization members.
        /// </summary>
        Member
    }

    /// <summary>
    /// Defines company-level roles used to evaluate authorization requirements
    /// and role hierarchy within a company context.
    /// </summary>
    public enum CompanyRoles
    {
        /// <summary>
        /// Allows access only to organization administrators and owner.
        /// No access to company members
        /// </summary>
        AdminOnly,

        /// <summary>
        /// Allows read and write access to company resources.
        /// </summary>
        Write,

        /// <summary>
        /// Allows read-only access to company resources.
        /// </summary>
        Read
    }

    /// <summary>
    /// Defines permissions used to evaluate authorization requirements
    /// within a deal context.
    /// </summary>
    public enum DealPermissions
    {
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

