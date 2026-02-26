ALTER TABLE deal
ALTER COLUMN target_close_date TYPE TIMESTAMPTZ
USING target_close_date::TIMESTAMP AT TIME ZONE 'UTC',
ALTER COLUMN target_close_date SET DEFAULT now();