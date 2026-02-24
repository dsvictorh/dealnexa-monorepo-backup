ALTER TABLE company
ADD COLUMN url VARCHAR(50) NOT NULL,
ADD CONSTRAINT ux_company_url_organization_id UNIQUE (url, organization_id);