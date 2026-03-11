ALTER TABLE deal_milestone_status RENAME CONSTRAINT pk_deal_milestone_status TO pk_deal_task_status;   
ALTER TABLE deal_milestone RENAME CONSTRAINT pk_deal_milestone TO pk_deal_task;
ALTER TABLE deal_milestone RENAME CONSTRAINT fk_deal_milestone_app_user TO fk_deal_task_updated_by_app_user;
ALTER TABLE deal_milestone RENAME CONSTRAINT fk_deal_milestone_deal TO fk_deal_task_deal;
ALTER TABLE deal_milestone RENAME CONSTRAINT fk_deal_milestone_deal_milestone_status TO fk_deal_task_deal_task_status;
ALTER TABLE deal_milestone RENAME COLUMN deal_milestone_status_id TO deal_task_status_id;
ALTER TABLE deal_milestone_status RENAME TO deal_task_status;
ALTER TABLE deal_milestone RENAME TO deal_task;

ALTER TABLE deal_task ADD COLUMN app_user_id INT NULL;
ALTER TABLE deal_task ADD CONSTRAINT deal_task_app_user FOREIGN KEY (app_user_id) REFERENCES app_user (id);
