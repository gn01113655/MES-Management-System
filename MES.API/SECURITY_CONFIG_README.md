# MES.API security configuration patch

## Files
- `MES.API/Program.cs`: validates JWT configuration and SQL Server connection string at startup.
- `MES.API/appsettings.example.json`: sanitized configuration template; contains placeholders only.
- `MES.API/.gitignore`: ignores local secret files, build output, and runtime logs.

## Required configuration keys

ASP.NET Core maps double underscores (`__`) in environment variable names to `:` in configuration keys.

### Development
Use .NET User Secrets rather than committing real values:

```powershell
cd MES.API
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:MESConnection" "YOUR_CONNECTION_STRING"
dotnet user-secrets set "Jwt:Key" "YOUR_RANDOM_SECRET_AT_LEAST_32_UTF8_BYTES"
dotnet user-secrets set "Jwt:Issuer" "MES.API"
dotnet user-secrets set "Jwt:Audience" "MES.Web"
```

### Production environment variables

```text
ConnectionStrings__MESConnection=YOUR_PRODUCTION_CONNECTION_STRING
Jwt__Key=YOUR_RANDOM_SECRET_AT_LEAST_32_UTF8_BYTES
Jwt__Issuer=MES.API
Jwt__Audience=MES.Web
```

Use your hosting provider's secret/environment-variable manager. Do not put real credentials in source control.

## JWT key
The updated startup validation requires at least 32 UTF-8 bytes. Generate a cryptographically random secret, for example with PowerShell:

```powershell
$bytes = New-Object byte[] 48
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
[Convert]::ToBase64String($bytes)
```

The generated Base64 text is suitable as the configuration value.

## Important migration note
The original `appsettings.json` in your project contains a connection string and JWT key. This patch deliberately does not overwrite that file automatically, to avoid breaking your currently working local setup. Before publishing to GitHub:
1. Move development values to User Secrets.
2. Remove real credentials from tracked `appsettings.json`.
3. Keep only safe defaults or placeholders in tracked settings.
4. Rotate the database password and JWT key if the original ZIP has been shared or uploaded anywhere public.

## Bootstrap administrator concurrency
`MESDbContext.OnModelCreating` already configures a unique index on `SystemUser.UserName`. This database constraint prevents duplicate usernames even if two first-setup requests race. The losing request may still need a friendly conflict response; this is a follow-up refinement, not a missing uniqueness constraint.
