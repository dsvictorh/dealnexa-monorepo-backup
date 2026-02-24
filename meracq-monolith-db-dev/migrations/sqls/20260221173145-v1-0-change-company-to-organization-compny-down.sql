ALTER TABLE organization_company RENAME TO company;

ALTER TABLE organization_company_role RENAME TO company_role;

ALTER TABLE organization_company_member RENAME TO company_member;
ALTER TABLE company_member RENAME CONSTRAINT fk_organization_company_member_organization_company TO fk_company_member_company;
ALTER TABLE company_member RENAME CONSTRAINT fk_organization_company_member_organization_company_role TO fk_company_member_company_role;
ALTER TABLE company_member RENAME COLUMN organization_company_id TO company_id;
ALTER TABLE company_member RENAME COLUMN organization_company_role_id TO company_role_id;

ALTER TABLE organization_company_team RENAME TO company_team;
ALTER TABLE company_team RENAME CONSTRAINT fk_organization_company_team_organization_company TO fk_company_team_company;
ALTER TABLE company_team RENAME COLUMN organization_company_id TO company_id;   

ALTER TABLE deal RENAME CONSTRAINT fk_deal_organization_company TO fk_deal_company;
ALTER TABLE deal RENAME COLUMN organization_company_id TO company_id;

ALTER TABLE organization_team_member RENAME CONSTRAINT fk_organization_team_member_organization_company_role TO fk_organization_team_member_company_role;
ALTER TABLE organization_team_member RENAME COLUMN organization_company_role_id TO company_role_id;

ALTER TABLE deal ALTER COLUMN target_close_date SET DEFAULT now();