INSERT INTO organization_role 
VALUES 
   (1, 'Admin'),
   (2, 'Member');

INSERT INTO company_role 
VALUES 
   (1, 'Write'),
   (2, 'Read');

INSERT INTO deal_permission_category
VALUES
   (1, 'Overview'),
   (2, 'Approvals'),
   (3, 'Due Diligence'),
   (4, 'Documents'),
   (5, 'Financial'),
   (6, 'Communication'),
   (7, 'Audit Trail'),
   (8, 'Post Close');

INSERT INTO deal_permission
VALUES
   (1, 'View', 1),
   (2, 'View', 2),
   (3, 'Create/Edit', 2),
   (4, 'Delete', 2),
   (5, 'View', 3),
   (6, 'Create/Edit', 3),
   (7, 'Delete', 3),
   (8, 'Manage Categories', 3),
   (9, 'Annotate Documents', 3),
   (10, 'View', 4),
   (11, 'Upload', 4),
   (12, 'Delete', 4),
   (13, 'View', 5),
   (14, 'View', 6),
   (15, 'Comment', 6),
   (16, 'View', 7),
   (17, 'View', 8);