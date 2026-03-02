# Pinion Voting API

Anonymous voting API with Microsoft Entra External ID authentication.

## Tech Stack

- .NET 10.0 Web API
- Entity Framework Core 8.0
- SQLite (dev) / SQL Server (prod)
- Microsoft Entra External ID (OAuth 2.0 + OIDC)
- Azure Key Vault integration

## Quick Start

```bash
# Run API
dotnet run

# API runs on http://localhost:5170
# Swagger UI: http://localhost:5170
```

## Configuration

Authentication is already configured in `appsettings.json`:
- **Client ID:** 4e6d31ea-9f6d-4acc-97f3-e97c1332dcec
- **Tenant ID:** bc49d8a1-6f08-4396-851d-3facd8c23ed6
- **Authority:** https://bc49d8a1-6f08-4396-851d-3facd8c23ed6.ciamlogin.com/

## Key Features

- **JWT Authentication** - Microsoft Entra External ID with Google federation
- **Anonymous Voting** - Hash-based vote storage (no UserId in Votes table)
- **RBAC** - 7 roles with admin user management
- **Auto User Creation** - First user becomes Admin
- **Azure Key Vault** - Secure salt storage for vote hashing

## API Endpoints

**Authentication:**
- `GET /api/auth/me` - Get current user

**Voting:**
- `GET /api/voting/bills` - List active bills
- `POST /api/voting/vote` - Cast vote
- `GET /api/voting/bills/{id}/results` - Get results
- `GET /api/voting/bills/{id}/has-voted` - Check vote status

**Admin (Admin role required):**
- `GET /api/admin/users` - List all users
- `POST /api/admin/users/{id}/roles` - Assign role
- `DELETE /api/admin/users/{id}/roles/{role}` - Remove role
- `DELETE /api/admin/users/{id}` - Delete user

## Project Structure

```
Controllers/     # API endpoints
Services/        # Business logic (Voting, User, Hashing)
Models/          # Entities (User, Bill, Vote, etc.)
Data/            # EF Core DbContext
DTOs/            # Data transfer objects
```

## Database

SQLite database (`pinion-voting.db`) with 5 tables:
- Users, UserRoles (RBAC)
- Bills, BillOptions (voting content)
- Votes (anonymous - hash only, no UserId)

Database auto-seeds on first run.

## Documentation

See project root for comprehensive documentation:
- `../API_DOCUMENTATION.md` - Complete endpoint reference
- `../ARCHITECTURE.md` - System architecture & flows
- `../DATABASE_SCHEMA.md` - Database design & anonymization
- `../SECURITY_CONSIDERATIONS.md` - Security analysis
- `../AZURE_KEY_VAULT_SETUP.md` - Production Key Vault setup

## Testing

Test API with Swagger UI at http://localhost:5170 or see `api-tests.http` for example requests.
