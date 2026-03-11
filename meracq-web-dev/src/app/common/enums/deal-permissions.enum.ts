export enum DealPermissions {
   None = 0,

   // Overview (1xxx)
   OverviewView = 1001,

   // Tasks (2xxx)
   TasksViewComment = 2001,
   TasksCreateEdit = 2002,
   TasksDelete = 2003,

   // Documents (3xxx)
   DocumentsView = 3001,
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
