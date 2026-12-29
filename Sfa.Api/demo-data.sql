-- SFA demo data. Every user has the password DemoPass123. For local development only.
-- Run on an empty database, after: dotnet ef database update
PRAGMA foreign_keys = ON;
BEGIN TRANSACTION;

INSERT INTO Territories (Id, Name) VALUES (1, 'North'), (2, 'South');

INSERT INTO Users (Id, Name, Email, PasswordHash, Role, TerritoryId) VALUES
  (1, 'Admin', 'admin@sfa.test', 'AQAAAAIAAYagAAAAEKX3eLoF9BNyrBQWQKdMKHxD1ys5OMI61NhludyuDX0/cxZAjhr1TArVldKletaAUw==', 'Admin', NULL),
  (2, 'Maya Manager', 'maya@sfa.test', 'AQAAAAIAAYagAAAAEEe9u7n/22q4Yx4oT1j8glYL2OuP6AgksTaNrl+vUsWcvB5dMmOS4pxORF5ds6OoMA==', 'Manager', NULL),
  (3, 'Rita Rep', 'rita@sfa.test', 'AQAAAAIAAYagAAAAEBjDBLt+GrJW0tk50DqHCC+muOmNvANu+qrByp5uY6a8yL+yCIGrZ3zJVOc1P/wULQ==', 'Rep', 1),
  (4, 'Harry Rep', 'harry@sfa.test', 'AQAAAAIAAYagAAAAEGK2CKVwsNXNfqXC1W0qc/Wy2l3fVdJET+bNy5Qeq5dnh1cwToS44w+pocQijxHF5g==', 'Rep', 2),
  (5, 'Anita Rep', 'anita@sfa.test', 'AQAAAAIAAYagAAAAEIJEO6e94Zc9VK5NdI87iZzFaok7uFd7nUEu1CwCR8yA8iO1wFvFPa4cLqZIREH5Xg==', 'Rep', 1);

INSERT INTO Leads (Id, Company, ContactName, Email, Value, Stage, OwnerId, TerritoryId) VALUES
  (1, 'Everest Traders', 'Sita Sharma', 'sita@example.com', 75000.0, 'Won', 3, 1),
  (2, 'Himal Coffee', 'Hari Thapa', 'hari@example.com', 30000.0, 'Contacted', 3, 1),
  (3, 'Mustang Apples', 'Pema Gurung', 'pema@example.com', 45000.0, 'New', 3, 1),
  (4, 'Lumbini Foods', 'Gita Rai', 'gita@example.com', 20000.0, 'Qualified', 3, 1),
  (5, 'Terai Textiles', 'Mina Jha', 'mina@example.com', 110000.0, 'Proposal', 3, 1),
  (6, 'Dolpa Outdoors', 'Karma Lama', 'karma@example.com', 12000.0, 'Lost', 3, 1),
  (7, 'Annapurna Lodges', 'Dil Gurung', 'dil@example.com', 140000.0, 'Won', 3, 1),
  (8, 'Pokhara Hotels', 'Anil KC', 'anil@example.com', 90000.0, 'Qualified', 4, 2),
  (9, 'Patan Crafts', 'Nima Shakya', 'nima@example.com', 55000.0, 'Contacted', 4, 2),
  (10, 'Koshi Transport', 'Dev Yadav', 'dev@example.com', 60000.0, 'Won', 4, 2),
  (11, 'Bhaktapur Pottery', 'Raju Prajapati', 'raju@example.com', 40000.0, 'Proposal', 4, 2),
  (12, 'Gandaki Builders', 'Suman Poudel', 'suman@example.com', 180000.0, 'New', 4, 2),
  (13, 'Janakpur Arts', 'Puja Mishra', 'puja@example.com', 25000.0, 'Lost', 4, 2),
  (14, 'Butwal Motors', 'Ramesh Kharel', 'ramesh@example.com', 95000.0, 'Contacted', 4, 2),
  (15, 'Ilam Tea House', 'Bina Limbu', 'bina@example.com', 35000.0, 'Won', 5, 1),
  (16, 'Chitwan Safaris', 'Binod Chaudhary', 'binod@example.com', 85000.0, 'Proposal', 5, 1),
  (17, 'Solu Honey', 'Ang Sherpa', 'ang@example.com', 18000.0, 'New', 5, 1),
  (18, 'Nagarkot Resort', 'Kiran Basnet', 'kiran@example.com', 130000.0, 'Qualified', 5, 1),
  (19, 'Birat Pharma', 'Sarita Koirala', 'sarita@example.com', 160000.0, 'Contacted', 5, 1),
  (20, 'Palpa Weaving', 'Laxmi Rana', 'laxmi@example.com', 28000.0, 'Lost', 5, 1),
  (21, 'Bandipur Cafe', 'Tika Magar', 'tika@example.com', 15000.0, 'Won', 5, 1),
  (22, 'Rara Water', 'Jeevan Shahi', 'jeevan@example.com', 50000.0, 'New', NULL, NULL),
  (23, 'Kirtipur Books', 'Asmita Maharjan', 'asmita@example.com', 22000.0, 'New', NULL, NULL),
  (24, 'Dharan Electronics', 'Nabin Subba', 'nabin@example.com', 70000.0, 'New', NULL, NULL);

INSERT INTO LeadNotes (LeadId, UserId, Text, CreatedAt) VALUES
  (1, 3, 'Called Sita. She wants a price by Friday.', '2026-12-21 05:15:00'),
  (1, 3, 'Sent the price and she agreed.', '2026-12-23 08:40:00'),
  (8, 4, 'Met Anil. He has a budget for this year.', '2026-12-24 06:30:00'),
  (19, 2, 'Large order. Please keep me updated.', '2026-12-28 09:05:00');

COMMIT;
