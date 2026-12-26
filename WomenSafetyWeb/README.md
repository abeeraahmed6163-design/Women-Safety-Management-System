# WomenSafetyWeb

## Configure email verification

Login OTPs are sent to the user's registered email address. SMTP must be
configured before a login verification can be requested; the application does
not display or substitute a local development OTP.

For local development, set the SMTP values as .NET user secrets from this
directory:

```powershell
dotnet user-secrets set "EmailSettings:Email" "your-sender@example.com"
dotnet user-secrets set "EmailSettings:AppPassword" "your-smtp-app-password"
dotnet user-secrets set "EmailSettings:SmtpServer" "smtp.example.com"
dotnet user-secrets set "EmailSettings:Port" "587"
```

Use the SMTP host, port, and credentials provided by your email provider. For
Gmail, use `smtp.gmail.com`, port `587`, and a Google App Password (not the
account's regular password). Keep these secrets out of `appsettings*.json` and
source control.

For deployment, provide the same settings through the hosting platform's
secret/environment configuration. The corresponding environment variable names
are `EmailSettings__Email`, `EmailSettings__AppPassword`,
`EmailSettings__SmtpServer`, and `EmailSettings__Port`.

## Requests and ratings

The Helper dashboard accepts pending help requests, records progress updates,
and marks accepted requests complete. Seekers can rate their own completed
requests once, with a rating from 1 to 5. Helper dashboards and community
feedback show averages from saved ratings.

Development SQLite startup creates or updates the request, feedback, and
complaint schema automatically. For SQL Server, run
`Database/SafeHer_Database_Setup.sql` against the application database after
pulling schema changes. It adds the complaint target/subject fields and the
blocked-user flag as well as the request and feedback schema.
