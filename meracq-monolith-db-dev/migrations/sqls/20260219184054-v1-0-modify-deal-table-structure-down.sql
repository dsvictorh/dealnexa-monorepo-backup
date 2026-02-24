ALTER TABLE deal
DROP CONSTRAINT fk_deal_deal_priority,
DROP CONSTRAINT fk_deal_deal_industry,
DROP CONSTRAINT fk_deal_deal_progress,
DROP CONSTRAINT fk_deal_deal_status,
DROP COLUMN seller_name,
DROP COLUMN deal_priority_id,
DROP COLUMN deal_industry_id,
DROP COLUMN deal_progress_id,
DROP COLUMN deal_status_id,
ADD COLUMN is_deleted BOOLEAN DEFAULT FALSE;

DROP TABLE deal_status;
DROP TABLE deal_progress;
DROP TABLE deal_industry;
DROP TABLE deal_priority;



