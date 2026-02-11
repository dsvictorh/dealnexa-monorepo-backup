DELETE FROM organization_role WHERE id in (1, 2);
DELETE FROM company_role WHERE id in (1, 2);
DELETE FROM deal_permission WHERE id BETWEEN 1 AND 17;
DELETE FROM deal_permission_category WHERE id BETWEEN 1 AND 8;