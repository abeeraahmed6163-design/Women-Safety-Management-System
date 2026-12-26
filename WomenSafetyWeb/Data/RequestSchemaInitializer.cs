using Microsoft.EntityFrameworkCore;

namespace WomenSafetyWeb.Data;

public static class RequestSchemaInitializer
{
    public static async Task EnsureSqliteAsync(ApplicationDbContext context)
    {
        if (!await HasColumnAsync(context, "Users", "IsBlocked"))
        {
            await context.Database.ExecuteSqlRawAsync(
                "ALTER TABLE Users ADD COLUMN IsBlocked INTEGER NOT NULL DEFAULT 0;");
        }

        await context.Database.ExecuteSqlRawAsync(
            """
            CREATE TABLE IF NOT EXISTS HelpRequests (
                RequestId INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                SeekerId INTEGER NOT NULL,
                HelperId INTEGER NULL,
                RequestType TEXT NOT NULL,
                Description TEXT NULL,
                Location TEXT NULL,
                RequestDate TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
                Status TEXT NOT NULL DEFAULT 'Pending',
                FOREIGN KEY (SeekerId) REFERENCES Users (UserId),
                FOREIGN KEY (HelperId) REFERENCES Users (UserId)
            );
            """);

        if (!await HasColumnAsync(context, "HelpRequests", "Location"))
        {
            await context.Database.ExecuteSqlRawAsync(
                "ALTER TABLE HelpRequests ADD COLUMN Location TEXT NULL;");
        }

        await context.Database.ExecuteSqlRawAsync(
            """
            CREATE TABLE IF NOT EXISTS RequestUpdates (
                RequestUpdateId INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                RequestId INTEGER NOT NULL,
                HelperId INTEGER NOT NULL,
                Status TEXT NOT NULL,
                UpdateText TEXT NOT NULL,
                CreatedAt TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
                FOREIGN KEY (RequestId) REFERENCES HelpRequests (RequestId) ON DELETE CASCADE,
                FOREIGN KEY (HelperId) REFERENCES Users (UserId)
            );
            """);

        await context.Database.ExecuteSqlRawAsync(
            """
            CREATE TABLE IF NOT EXISTS Feedback (
                FeedbackId INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                RequestId INTEGER NULL,
                FromUserId INTEGER NOT NULL,
                ToUserId INTEGER NOT NULL,
                Rating INTEGER NOT NULL CHECK (Rating BETWEEN 1 AND 5),
                Comment TEXT NULL,
                CreatedAt TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
                FOREIGN KEY (RequestId) REFERENCES HelpRequests (RequestId),
                FOREIGN KEY (FromUserId) REFERENCES Users (UserId),
                FOREIGN KEY (ToUserId) REFERENCES Users (UserId)
            );
            """);

        if (!await HasColumnAsync(context, "Feedback", "RequestId"))
        {
            await context.Database.ExecuteSqlRawAsync(
                "ALTER TABLE Feedback ADD COLUMN RequestId INTEGER NULL;");
        }

        await context.Database.ExecuteSqlRawAsync(
            """
            CREATE TABLE IF NOT EXISTS Reports (
                ReportId INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                ReporterId INTEGER NOT NULL,
                ReportedUserId INTEGER NULL,
                Category TEXT NOT NULL,
                Subject TEXT NULL,
                RequestReference TEXT NULL,
                Location TEXT NOT NULL,
                Description TEXT NOT NULL,
                ReportDate TEXT NOT NULL,
                Status TEXT NOT NULL DEFAULT 'Pending',
                AdminRemarks TEXT NULL,
                ReviewedAt TEXT NULL,
                FOREIGN KEY (ReporterId) REFERENCES Users (UserId) ON DELETE RESTRICT,
                FOREIGN KEY (ReportedUserId) REFERENCES Users (UserId) ON DELETE RESTRICT
            );
            """);

        if (!await HasColumnAsync(context, "Reports", "ReportedUserId"))
        {
            await context.Database.ExecuteSqlRawAsync(
                "ALTER TABLE Reports ADD COLUMN ReportedUserId INTEGER NULL REFERENCES Users (UserId);");
        }

        if (!await HasColumnAsync(context, "Reports", "Subject"))
        {
            await context.Database.ExecuteSqlRawAsync(
                "ALTER TABLE Reports ADD COLUMN Subject TEXT NULL;");
        }

        if (!await HasColumnAsync(context, "Reports", "RequestReference"))
        {
            await context.Database.ExecuteSqlRawAsync(
                "ALTER TABLE Reports ADD COLUMN RequestReference TEXT NULL;");
        }

        await context.Database.ExecuteSqlRawAsync(
            """
            CREATE UNIQUE INDEX IF NOT EXISTS UX_Feedback_RequestId
            ON Feedback (RequestId)
            WHERE RequestId IS NOT NULL;
            CREATE INDEX IF NOT EXISTS IX_HelpRequests_Status
            ON HelpRequests (Status);
            CREATE INDEX IF NOT EXISTS IX_RequestUpdates_RequestId_CreatedAt
            ON RequestUpdates (RequestId, CreatedAt);
            CREATE INDEX IF NOT EXISTS IX_Feedback_ToUserId
            ON Feedback (ToUserId);
            CREATE INDEX IF NOT EXISTS IX_Reports_Status
            ON Reports (Status);
            CREATE INDEX IF NOT EXISTS IX_Reports_ReporterId
            ON Reports (ReporterId);
            CREATE INDEX IF NOT EXISTS IX_Reports_ReportedUserId
            ON Reports (ReportedUserId);
            """);
    }

    private static async Task<bool> HasColumnAsync(
        ApplicationDbContext context,
        string tableName,
        string columnName)
    {
        var connection = context.Database.GetDbConnection();
        bool openedConnection = connection.State != System.Data.ConnectionState.Open;

        if (openedConnection)
            await context.Database.OpenConnectionAsync();

        try
        {
            await using var command = connection.CreateCommand();
            command.CommandText = $"PRAGMA table_info('{tableName}');";

            await using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                if (string.Equals(
                    reader.GetString(1),
                    columnName,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
        finally
        {
            if (openedConnection)
                await context.Database.CloseConnectionAsync();
        }
    }
}
