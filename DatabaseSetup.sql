CREATE DATABASE ItemManagerDb;
GO

USE ItemManagerDb;
GO

CREATE TABLE Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Email NVARCHAR(MAX) NOT NULL,
    PasswordHash NVARCHAR(MAX) NOT NULL
);
GO

CREATE TABLE Items (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(MAX) NOT NULL,
    Weight DECIMAL(18,2) NOT NULL,
    UserId INT NULL,
    ParentId INT NULL,
    CONSTRAINT FK_Items_Users_UserId FOREIGN KEY (UserId) REFERENCES Users(Id),
    CONSTRAINT FK_Items_Items_ParentId FOREIGN KEY (ParentId) REFERENCES Items(Id)
);
GO

CREATE INDEX IX_Items_ParentId ON Items(ParentId);
CREATE INDEX IX_Items_UserId ON Items(UserId);
GO

-- Optional sample items
-- Do not seed users with plain-text passwords.
-- Register users through the application so passwords are hashed.

INSERT INTO Items (Name, Weight, ParentId) VALUES ('Item A', 100, NULL);
INSERT INTO Items (Name, Weight, ParentId) VALUES ('Item B', 40, 1);
INSERT INTO Items (Name, Weight, ParentId) VALUES ('Item C', 60, 1);
INSERT INTO Items (Name, Weight, ParentId) VALUES ('Item D', 10, 2);
INSERT INTO Items (Name, Weight, ParentId) VALUES ('Item E', 30, 2);
GO
