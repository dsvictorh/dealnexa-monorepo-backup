ALTER TABLE deal
ALTER COLUMN target_close_date DROP DEFAULT,
ALTER COLUMN target_close_date TYPE DATE
USING target_close_date::DATE;