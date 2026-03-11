ALTER TABLE deal
ADD COLUMN potential_ev_range_low BIGINT,
ADD COLUMN potential_ev_range_high BIGINT,
ADD COLUMN estimated_revenue BIGINT,
ADD COLUMN estimated_ebitda BIGINT;  