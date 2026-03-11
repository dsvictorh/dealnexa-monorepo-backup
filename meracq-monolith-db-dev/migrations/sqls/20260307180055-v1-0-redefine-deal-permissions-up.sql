DELETE FROM deal_permission;
DELETE FROM deal_permission_category;

INSERT INTO deal_permission_category
VALUES
   (1, 'Overview'),
   (2, 'Tasks'),
   (3, 'Documents'),
   (4, 'Approvals'),
   (5, 'Financials'),
   (6, 'Due Diligence'),
   (7, 'Post Close'),
   (8, 'Stakeholders'),
   (9, 'Members'),
   (10, 'AuditTrail');


INSERT INTO deal_permission
VALUES
   (1001, 'View', 1),
   (2001, 'View/Comment', 2),
   (2002, 'Create/Edit', 2),
   (2003, 'Delete', 2),
   (3001, 'View/Anotate', 3),
   (3002, 'Upload', 3),
   (3003, 'Delete', 3),
   (4001, 'View', 4),
   (4002, 'Create/Edit', 4),
   (4003, 'Delete', 4),
   (5001, 'View', 5),
   (5002, 'Edit', 5),
   (6001, 'View', 6),
   (7001, 'View', 7),
   (8001, 'View', 8),
   (9001, 'View', 9),
   (10001, 'View', 10);