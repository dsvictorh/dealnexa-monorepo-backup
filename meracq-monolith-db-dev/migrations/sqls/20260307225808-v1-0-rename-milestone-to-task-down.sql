ALTER TABLE deal_task_status RENAME CONSTRAINT pk_deal_task_status TO pk_deal_milestone_status;
ALTER TABLE deal_task RENAME CONSTRAINT pk_deal_task TO pk_deal_milestone;
ALTER TABLE deal_task RENAME CONSTRAINT fk_deal_task_updated_by_app_user TO fk_deal_milestone_app_user;
ALTER TABLE deal_task RENAME CONSTRAINT fk_deal_task_deal TO fk_deal_milestone_deal;
ALTER TABLE deal_task RENAME CONSTRAINT fk_deal_task_deal_task_status TO fk_deal_milestone_deal_milestone_status;
ALTER TABLE deal_task RENAME COLUMN deal_task_status_id TO deal_milestone_status_id;
ALTER TABLE deal_task_status RENAME TO deal_milestone_status;
ALTER TABLE deal_task RENAME TO deal_milestone;

ALTER TABLE deal_milestone DROP COLUMN app_user_id;