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
    /// Defines permission categories used to group deal permissions.
    /// </summary>
    public enum DealPermissionCategories
    {
        Overview = 1,
        Tasks = 2,
        Documents = 3,
        Approvals = 4,
        Financials = 5,
        DueDiligence = 6,
        PostClose = 7,
        Stakeholders = 8,
        Members = 9,
        AuditTrail = 10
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

        // Overview (1xxx)
        OverviewView = 1001,

        // Tasks (2xxx)
        TasksViewComment = 2001,
        TasksCreateEdit = 2002,
        TasksDelete = 2003,

        // Documents (3xxx)
        DocumentsViewAnotate = 3001,
        DocumentsUpload = 3002,
        DocumentsDelete = 3003,

        // Approvals (4xxx)
        ApprovalsView = 4001,
        ApprovalsCreateEdit = 4002,
        ApprovalsDelete = 4003,

        // Financials (5xxx)
        FinancialsView = 5001,
        FinancialsEdit = 5002,

        // Due Diligence (6xxx)
        DueDiligenceView = 6001,

        // Post Close (7xxx)
        PostCloseView = 7001,

        // Stakeholders (8xxx)
        StakeholdersView = 8001,

        // Members (9xxx)
        MembersView = 9001,

        // Audit Trail (10xxx)
        AuditTrailView = 10001
    }
}

