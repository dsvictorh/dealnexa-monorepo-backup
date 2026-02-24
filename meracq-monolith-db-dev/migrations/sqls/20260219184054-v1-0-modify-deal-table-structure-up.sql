CREATE TABLE deal_priority (
   id INT,
   name VARCHAR(50) NOT NULL,
   CONSTRAINT pk_deal_priority PRIMARY KEY (id)
);

CREATE TABLE deal_industry (
   id INT,
   name VARCHAR(50) NOT NULL,
   CONSTRAINT pk_deal_industry PRIMARY KEY (id)
);

CREATE TABLE deal_progress (
   id INT,
   name VARCHAR(50) NOT NULL,
   CONSTRAINT pk_deal_progress PRIMARY KEY (id)
);

CREATE TABLE deal_status (
   id INT,
   name VARCHAR(50) NOT NULL,
   CONSTRAINT pk_deal_status PRIMARY KEY (id)
);

ALTER TABLE deal
DROP COLUMN is_deleted,
ADD COLUMN seller_name VARCHAR(50),
ADD COLUMN deal_priority_id INT NOT NULL,
ADD COLUMN deal_industry_id INT NOT NULL,
ADD COLUMN deal_progress_id INT NOT NULL DEFAULT 1,
ADD COLUMN deal_status_id INT NOT NULL DEFAULT 1,
ADD CONSTRAINT fk_deal_deal_priority FOREIGN KEY (deal_priority_id) REFERENCES deal_priority (id),
ADD CONSTRAINT fk_deal_deal_industry FOREIGN KEY (deal_industry_id) REFERENCES deal_industry (id),
ADD CONSTRAINT fk_deal_deal_progress FOREIGN KEY (deal_progress_id) REFERENCES deal_progress (id),
ADD CONSTRAINT fk_deal_deal_status FOREIGN KEY (deal_status_id) REFERENCES deal_status (id);

INSERT INTO deal_priority VALUES
(1, 'P1'),
(2, 'P2'),
(3, 'P3');

INSERT INTO deal_industry VALUES
(1, 'AI & Machine Learning'),
(2, 'Analytics & Business Intelligence'),
(3, 'Augmented Reality & Virtual Reality'),
(4, 'Cloud Infrastructure'),
(5, 'Cybersecurity'),
(6, 'Data & Digital Platforms'),
(7, 'Developer Tools & DevOps'),
(8, 'Enterprise SaaS'),
(9, 'Fintech Software'),
(10, 'HealthTech Software'),
(11, 'Martech & AdTech'),
(12, 'Mobile Apps'),
(13, 'Networking & Communications Software'),
(14, 'Open Source Platforms'),
(15, 'PropTech Software'),
(16, 'RegTech'),
(17, 'Robotics & Automation Software'),
(18, 'Security Software'),
(19, 'Supply Chain & Logistics Tech'),
(20, 'Vertical SaaS'),
(21, 'Consumer Goods'),
(22, 'Consumer Products'),
(23, 'Biotech & Pharmaceuticals'),
(24, 'Healthcare Services'),
(25, 'HealthTech'),
(26, 'Medical Devices & Equipment'),
(27, 'Diagnostics & Testing'),
(28, 'Senior Care & Assisted Living'),
(29, 'Specialty Clinics'),
(30, 'Aerospace & Defense Manufacturing'),
(31, 'Chemicals & Advanced Materials'),
(32, 'Construction & Building Products'),
(33, 'Industrial Automation & Robotics'),
(34, 'Machinery & Equipment'),
(35, 'Packaging & Components'),
(36, 'Specialty Manufacturing'),
(37, 'Accounting & Finance Services'),
(38, 'Advertising & Marketing Services'),
(39, 'Architecture & Engineering Services'),
(40, 'Business Process Outsourcing'),
(41, 'Consulting & Advisory'),
(42, 'Human Capital Tech & Services'),
(43, 'Legal Services & LegalTech'),
(44, 'Consumer Services'),
(45, 'Asset Management'),
(46, 'Banking Services'),
(47, 'Corporate Finance & Advisory'),
(48, 'Insurance & InsurTech'),
(49, 'Lending & Credit Platforms'),
(50, 'Payments & Fintech'),
(51, 'Wealth & Investment Tech'),
(52, 'Clean & Renewable Energy'),
(53, 'Energy Services'),
(54, 'Environmental Services & Sustainability'),
(55, 'Waste Management & Recycling'),
(56, 'E-Commerce Retail'),
(57, '3PL & Supply Chain Services'),
(58, 'Freight & Shipping'),
(59, 'Transportation Tech'),
(60, 'Warehousing & Distribution'),
(61, 'Commercial Real Estate'), 
(62, 'Construction Services'),
(63, 'Development & Property Management'),
(64, 'PropTech Platform'),
(65, 'Food & Beverage'),
(66, 'Telecommunications Services'),
(67, 'Broadband & Wireless Services'),
(68, 'IoT & Connectivity Platforms'),
(69, 'Digital Media'),
(70, 'Entertainment Content Production'),
(71, 'Gaming & eSports'),
(72, 'Streaming Platforms'),
(73, 'Hospitality & Leisure'),
(74, 'AgriTech'),
(75, 'Farming & Agribusiness'),
(76, 'Food Production & Processing'),
(77, 'Other'),
(78, 'Personal Care & Wellness');

INSERT INTO deal_progress VALUES
(1, 'Initial Assesment'),
(2, 'Level 2 Assesment'),
(3, 'LOI / Exclusivity'),
(4, 'Final Agreements'),
(5, 'Closing'),
(6, 'Post-Close Integration'),
(7, 'Closed Won');

INSERT INTO deal_status VALUES
(1, 'Active'),
(2, 'Paused'),
(3, 'Discontinued'),
(4, 'Archived');

