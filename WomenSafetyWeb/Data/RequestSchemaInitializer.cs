using Microsoft.EntityFrameworkCore;

namespace WomenSafetyWeb.Data;

public static class RequestSchemaInitializer
{
    public static async Task EnsureSqliteAsync(ApplicationDbContext context)
    {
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

        if (!await HasHelpRequestLocationColumnAsync(context))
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

        if (!await HasFeedbackRequestIdColumnAsync(context))
        {
            await context.Database.ExecuteSqlRawAsync(
                "ALTER TABLE Feedback ADD COLUMN RequestId INTEGER NULL;");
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
            """);
    }

    private static async Task<bool> HasFeedbackRequestIdColumnAsync(
        ApplicationDbContext context)
    {
        var connection = context.Database.GetDbConnection();
        bool openedConnection = connection.State != System.Data.ConnectionState.Open;

        if (openedConnection)
            await context.Database.OpenConnectionAsync();

        try
        {
            await using var command = connection.CreateCommand();
            command.CommandText = "PRAGMA table_info('Feedback');";

            await using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                if (string.Equals(
                    reader.GetString(1),
                    "RequestId",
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

    private static async Task<bool> HasHelpRequestLocationColumnAsync(
        ApplicationDbContext context)
    {
        var connection = context.Database.GetDbConnection();
        bool openedConnection = connection.State != System.Data.ConnectionState.Open;

        if (openedConnection)
            await context.Database.OpenConnectionAsync();

        try
        {
            await using var command = connection.CreateCommand();
            command.CommandText = "PRAGMA table_info('HelpRequests');";

            await using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                if (string.Equals(
                    reader.GetString(1),
                    "Location",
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
