ALTER TABLE organization RENAME COLUMN created_on TO created_at; 

ALTER TABLE organization 
ALTER COLUMN created_at DROP NOT NULL; 

ALTER TABLE deal 
DROP COLUMN created_on,
DROP COLUMN target_close_date,
DROP COLUMN ev_range_low,
DROP COLUMN ev_range_high;   