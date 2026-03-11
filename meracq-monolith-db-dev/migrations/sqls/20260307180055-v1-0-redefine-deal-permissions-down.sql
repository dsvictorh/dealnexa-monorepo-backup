DELETE FROM deal_permission;
DELETE FROM deal_permission_category;

INSERT INTO deal_permission_category
VALUES
   (1, 'Overview'),
   (2, 'Approvals'),
   (3, 'Documents'),
   (4, 'Financial'),
   (5, 'Due Diligence'),
   (6, 'Post Close'),
   (7, 'Audit Trail');


INSERT INTO deal_permission
VALUES
   (1001, 'View', 1),
   (1002, 'Create/Edit', 1),
   (1003, 'Delete', 1),
   (2001, 'View', 2),
   (2002, 'Create/Edit', 2),
   (2003, 'Delete', 2),
   (3001, 'View', 3),
   (3002, 'Upload', 3),
   (3003, 'Delete', 3),
   (4001, 'View', 4),
   (4002, 'Edit', 4),
   (5001, 'View', 5),
   (6001, 'View', 6),
   (7001, 'View', 7);