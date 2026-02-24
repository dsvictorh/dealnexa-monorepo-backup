ALTER TABLE organization RENAME COLUMN created_at TO created_on; 

ALTER TABLE organization 
ALTER COLUMN created_on SET NOT NULL; 

ALTER TABLE deal 
ADD COLUMN created_on TIMESTAMPTZ NOT NULL DEFAULT now(),
ADD COLUMN target_close_date TIMESTAMPTZ NOT NULL DEFAULT now(),
ADD COLUMN ev_range_low BIGINT NOT NULL,
ADD COLUMN ev_range_high BIGINT NOT NULL;   