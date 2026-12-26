
USE SafeHerDB;
GO

-- =============================================
-- 1. USERS TABLE
-- =============================================

IF OBJECT_ID('dbo.Users', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        UserId INT IDENTITY(1,1) PRIMARY KEY,
        FullName NVARCHAR(100) NOT NULL,
        Email NVARCHAR(150) NOT NULL,
        PhoneNumber NVARCHAR(20) NOT NULL,
        Address NVARCHAR(250) NULL,
        PasswordHash NVARCHAR(255) NOT NULL,

        -- Retained for compatibility; not an exclusive user role
        Role NVARCHAR(20) NOT NULL
            CONSTRAINT DF_Users_Role DEFAULT '',

        IsEmailVerified BIT NOT NULL
            CONSTRAINT DF_Users_IsEmailVerified DEFAULT 0,

        CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),

        CONSTRAINT UQ_Users_Email UNIQUE (Email)
    );
END
GO

IF COL_LENGTH('dbo.Users', 'IsBlocked') IS NULL
BEGIN
    ALTER TABLE dbo.Users
    ADD IsBlocked BIT NOT NULL
        CONSTRAINT DF_Users_IsBlocked DEFAULT 0 WITH VALUES;
END
GO

-- =============================================
-- 2. EMERGENCY CONTACTS TABLE
-- =============================================

IF OBJECT_ID('dbo.EmergencyContacts', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.EmergencyContacts
    (
        ContactId INT IDENTITY(1,1) PRIMARY KEY,
        UserId INT NOT NULL,
        ContactName NVARCHAR(100) NOT NULL,
        Relationship NVARCHAR(50) NULL,
        PhoneNumber NVARCHAR(20) NOT NULL,

        CONSTRAINT FK_EmergencyContacts_Users
            FOREIGN KEY (UserId)
            REFERENCES dbo.Users(UserId)
            ON DELETE CASCADE
    );
END
GO

-- =============================================
-- 3. HELP REQUESTS TABLE
-- =============================================

IF OBJECT_ID('dbo.HelpRequests', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.HelpRequests
    (
        RequestId INT IDENTITY(1,1) PRIMARY KEY,
        SeekerId INT NOT NULL,
        HelperId INT NULL,
        RequestType NVARCHAR(100) NOT NULL,
        Description NVARCHAR(500) NULL,
        Location NVARCHAR(200) NULL,
        RequestDate DATETIME2 NOT NULL DEFAULT GETDATE(),
        Status NVARCHAR(30) NOT NULL DEFAULT 'Pending',

        CONSTRAINT FK_HelpRequests_Seeker
            FOREIGN KEY (SeekerId)
            REFERENCES dbo.Users(UserId),

        CONSTRAINT FK_HelpRequests_Helper
            FOREIGN KEY (HelperId)
            REFERENCES dbo.Users(UserId)
    );
END
GO

IF COL_LENGTH('dbo.HelpRequests', 'Location') IS NULL
BEGIN
    ALTER TABLE dbo.HelpRequests
    ADD Location NVARCHAR(200) NULL;
END
GO

IF OBJECT_ID('dbo.RequestUpdates', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.RequestUpdates
    (
        RequestUpdateId INT IDENTITY(1,1) PRIMARY KEY,
        RequestId INT NOT NULL,
        HelperId INT NOT NULL,
        Status NVARCHAR(30) NOT NULL,
        [UpdateText] NVARCHAR(500) NOT NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),

        CONSTRAINT FK_RequestUpdates_HelpRequests
            FOREIGN KEY (RequestId)
            REFERENCES dbo.HelpRequests(RequestId)
            ON DELETE CASCADE,

        CONSTRAINT FK_RequestUpdates_Helper
            FOREIGN KEY (HelperId)
            REFERENCES dbo.Users(UserId)
    );
END
GO

-- =============================================
-- 4. FEEDBACK TABLE
-- =============================================

IF OBJECT_ID('dbo.Feedback', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Feedback
    (
        FeedbackId INT IDENTITY(1,1) PRIMARY KEY,
        RequestId INT NULL,
        FromUserId INT NOT NULL,
        ToUserId INT NOT NULL,
        Rating INT NOT NULL,
        Comment NVARCHAR(500) NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),

        CONSTRAINT CK_Feedback_Rating
            CHECK (Rating BETWEEN 1 AND 5),

        CONSTRAINT FK_Feedback_FromUser
            FOREIGN KEY (FromUserId)
            REFERENCES dbo.Users(UserId),

        CONSTRAINT FK_Feedback_ToUser
            FOREIGN KEY (ToUserId)
            REFERENCES dbo.Users(UserId),

        CONSTRAINT FK_Feedback_HelpRequests
            FOREIGN KEY (RequestId)
            REFERENCES dbo.HelpRequests(RequestId)
    );
END
GO

IF COL_LENGTH('dbo.Feedback', 'RequestId') IS NULL
BEGIN
    ALTER TABLE dbo.Feedback
    ADD RequestId INT NULL;
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.foreign_keys
    WHERE name = 'FK_Feedback_HelpRequests'
      AND parent_object_id = OBJECT_ID('dbo.Feedback')
)
BEGIN
    ALTER TABLE dbo.Feedback
    ADD CONSTRAINT FK_Feedback_HelpRequests
        FOREIGN KEY (RequestId)
        REFERENCES dbo.HelpRequests(RequestId);
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'UX_Feedback_RequestId'
      AND object_id = OBJECT_ID('dbo.Feedback')
)
BEGIN
    CREATE UNIQUE INDEX UX_Feedback_RequestId
    ON dbo.Feedback(RequestId)
    WHERE RequestId IS NOT NULL;
END
GO

-- =============================================
-- 5. EMAIL VERIFICATIONS TABLE
-- =============================================

IF OBJECT_ID('dbo.EmailVerifications', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.EmailVerifications
    (
        VerificationId INT IDENTITY(1,1) PRIMARY KEY,
        UserId INT NOT NULL,
        Method NVARCHAR(10) NOT NULL,
        Purpose NVARCHAR(20) NOT NULL,
        OTPHash NVARCHAR(255) NULL,
        TokenHash NVARCHAR(255) NULL,
        ExpiresAt DATETIME2 NOT NULL,
        IsUsed BIT NOT NULL DEFAULT 0,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),

        CONSTRAINT FK_EmailVerifications_Users
            FOREIGN KEY (UserId)
            REFERENCES dbo.Users(UserId)
            ON DELETE CASCADE
    );
END
GO

-- =============================================
-- 6. REPORTS / COMPLAINTS
-- =============================================

IF OBJECT_ID('dbo.Reports', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Reports
    (
        ReportId INT IDENTITY(1,1) PRIMARY KEY,
        ReporterId INT NOT NULL,
        ReportedUserId INT NULL,
        Category NVARCHAR(100) NOT NULL,
        Subject NVARCHAR(80) NULL,
        RequestReference NVARCHAR(50) NULL,
        Location NVARCHAR(250) NOT NULL,
        Description NVARCHAR(1000) NOT NULL,
        ReportDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        Status NVARCHAR(30) NOT NULL DEFAULT 'Pending',
        AdminRemarks NVARCHAR(500) NULL,
        ReviewedAt DATETIME2 NULL,
        CONSTRAINT FK_Reports_Reporter
            FOREIGN KEY (ReporterId) REFERENCES dbo.Users(UserId),
        CONSTRAINT FK_Reports_ReportedUser
            FOREIGN KEY (ReportedUserId) REFERENCES dbo.Users(UserId)
    );
END
GO

IF COL_LENGTH('dbo.Reports', 'ReportedUserId') IS NULL
BEGIN
    ALTER TABLE dbo.Reports ADD ReportedUserId INT NULL;
END
GO

IF COL_LENGTH('dbo.Reports', 'Subject') IS NULL
BEGIN
    ALTER TABLE dbo.Reports ADD Subject NVARCHAR(80) NULL;
END
GO

IF COL_LENGTH('dbo.Reports', 'RequestReference') IS NULL
BEGIN
    ALTER TABLE dbo.Reports ADD RequestReference NVARCHAR(50) NULL;
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.foreign_keys
    WHERE name = 'FK_Reports_ReportedUser'
      AND parent_object_id = OBJECT_ID('dbo.Reports')
)
BEGIN
    ALTER TABLE dbo.Reports
    ADD CONSTRAINT FK_Reports_ReportedUser
        FOREIGN KEY (ReportedUserId) REFERENCES dbo.Users(UserId);
END
GO

-- =============================================
-- 7. INDEXES
-- =============================================

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_EmergencyContacts_UserId'
      AND object_id = OBJECT_ID('dbo.EmergencyContacts')
)
BEGIN
    CREATE INDEX IX_EmergencyContacts_UserId
    ON dbo.EmergencyContacts(UserId);
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_EmailVerifications_UserId'
      AND object_id = OBJECT_ID('dbo.EmailVerifications')
)
BEGIN
    CREATE INDEX IX_EmailVerifications_UserId
    ON dbo.EmailVerifications(UserId);
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_HelpRequests_Status'
      AND object_id = OBJECT_ID('dbo.HelpRequests')
)
BEGIN
    CREATE INDEX IX_HelpRequests_Status
    ON dbo.HelpRequests(Status);
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_RequestUpdates_RequestId_CreatedAt'
      AND object_id = OBJECT_ID('dbo.RequestUpdates')
)
BEGIN
    CREATE INDEX IX_RequestUpdates_RequestId_CreatedAt
    ON dbo.RequestUpdates(RequestId, CreatedAt);
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_Feedback_ToUserId'
      AND object_id = OBJECT_ID('dbo.Feedback')
)
BEGIN
    CREATE INDEX IX_Feedback_ToUserId
    ON dbo.Feedback(ToUserId);
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_Reports_Status'
      AND object_id = OBJECT_ID('dbo.Reports')
)
BEGIN
    CREATE INDEX IX_Reports_Status ON dbo.Reports(Status);
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_Reports_ReporterId'
      AND object_id = OBJECT_ID('dbo.Reports')
)
BEGIN
    CREATE INDEX IX_Reports_ReporterId ON dbo.Reports(ReporterId);
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_Reports_ReportedUserId'
      AND object_id = OBJECT_ID('dbo.Reports')
)
BEGIN
    CREATE INDEX IX_Reports_ReportedUserId ON dbo.Reports(ReportedUserId);
END
GO

-- =============================================
-- 8. DISPLAY CREATED TABLES
-- =============================================

SELECT TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;
GO