-- Run this in SSMS to add security question support
USE InventoryDB;
GO

ALTER TABLE Users
    ADD SecurityQuestion NVARCHAR(200) NULL,
        SecurityAnswer   NVARCHAR(200) NULL;
GO

-- Set default security question for existing admin account
UPDATE Users
SET SecurityQuestion = 'What is your pet name?',
    SecurityAnswer   = 'fluffy'
WHERE Username = 'admin';
GO
