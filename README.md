# TravelMS

> Enterprise SaaS ERP for Travel Agencies

[![Language](https://img.shields.io/badge/language-C%23-blue)]()
[![Framework](https://img.shields.io/badge/framework-ASP.NET%20Core%208-green)]()
[![Architecture](https://img.shields.io/badge/architecture-Microservices-orange)]()
[![Database](https://img.shields.io/badge/database-SQL%20Server-red)]()

## Overview

TravelMS is a multi-tenant, microservices-based ERP platform built for travel agencies. Multiple agencies share the same application instances and databases, with every record isolated by `TenantId`. The platform covers the full agency workflow — from tenant onboarding and subscription management to tour packages, trip operations, traveler management, staff, vendors, inventory, and finance.

## Architecture

TravelMS follows **Clean Architecture** across all services, with strict layer separation.

```
TravelMS/
│
├── ApiGateway/                  ← Single entry point, YARP reverse proxy
│
├── CoreService/                 ← Platform-level: Auth, Tenants, Subscriptions, RBAC, Audit
│   ├── CoreService.WebAPI
│   ├── CoreService.Application
│   ├── CoreService.Domain
│   └── CoreService.Infrastructure
│
└── TenantService/               ← Per-tenant ERP: Packages, Trips, Travelers, Finance
    ├── TenantService.WebAPI
    ├── TenantService.Application
    ├── TenantService.Domain
    └── TenantService.Infrastructure
```

Each service has its own database (`CoreDB`, `TenantDB`) and is independently deployable. The **API Gateway** is the only public-facing entry point — it validates JWT once and forwards trusted headers (`X-UserId`, `X-TenantId`, `X-Role`) to downstream services.

### Layers (per service)

| Layer | Responsibility |
|---|---|
| **WebAPI** | Controllers, middleware pipeline, request/response |
| **Application** | Services, interfaces, DTOs, use cases |
| **Domain** | Entities, base types |
| **Infrastructure** | Dapper repositories, stored procedures, DB context, background jobs, email |

## Microservices

| Service | Port | Description |
|---|---|---|
| **ApiGateway** | 7144 / 5000 | YARP reverse proxy — routing, JWT validation, rate limiting, health checks |
| **CoreService** | 7050 | Auth, tenant management, subscriptions, RBAC, permissions, audit logs |
| **TenantService** | 7068 | Per-tenant ERP — packages, trips, travelers, employees, vendors, finance |

## Tech Stack

| Category | Technology |
|---|---|
| Language | C# 12 |
| Framework | ASP.NET Core 8 |
| Reverse Proxy | YARP (Yet Another Reverse Proxy) 2.3.0 |
| Database | SQL Server (SQL Express for local) |
| Data Access | Dapper — raw SQL + stored procedures, no EF |
| Auth | JWT Bearer + Refresh Tokens |
| OAuth | Google OAuth 2.0 (authorization code flow) |
| Password Hashing | BCrypt.Net |
| Email | SMTP via Gmail (`System.Net.Mail`) |
| API Docs | Swagger / OpenAPI (`Swashbuckle.AspNetCore`) |
| Caching | `Microsoft.Extensions.Caching.Memory` |
| Background Jobs | `IHostedService` / `BackgroundService` (subscription renewal) |
| Health Checks | `Microsoft.Extensions.Diagnostics.HealthChecks` |

## Dependencies

| Package | Version |
|---|---|
| `Yarp.ReverseProxy` | 2.3.0 |
| `Microsoft.AspNetCore.Authentication.JwtBearer` | 8.0.0 |
| `System.IdentityModel.Tokens.Jwt` | 7.7.1 |
| `Microsoft.IdentityModel.JsonWebTokens` | 8.0.1 |
| `Dapper` | 2.1.66 |
| `Microsoft.Data.SqlClient` | 6.1.4 |
| `BCrypt.Net-Next` | latest |
| `Swashbuckle.AspNetCore` | 6.6.2 |
| `Microsoft.Extensions.Caching.Memory` | 7.0.0 |
| `Microsoft.Extensions.Configuration.Abstractions` | 8.0.0 |

## Multi-Tenancy

Pooled model — all tenants share the same database with every table row carrying a `TenantId` column. Each tenant gets isolated data, their own roles, default permissions, and a subscription plan with limits (max users, max packages, max leads/month).

## Getting Started

### Prerequisites

- .NET 8 SDK
- SQL Server or SQL Express

### Setup

```bash
# Clone the repository
git clone https://github.com/your-username/TravelMS.git
cd TravelMS
```

Run the SQL scripts to create databases:
```
SQL_Current_Code_-_CoreDB   →  creates CoreDB
SQL_Current_Code_-_TenantDB →  creates TenantDB
```

Update connection strings in `appsettings.Development.json` for each service:

```json
// CoreService
"ConnectionStrings": {
  "Default": "Server=YOUR_SERVER;Database=CoreDB;Trusted_Connection=True;TrustServerCertificate=True;"
}

// TenantService
"ConnectionStrings": {
  "TenantDB": "Server=YOUR_SERVER;Database=TenantDB;Trusted_Connection=True;TrustServerCertificate=True"
}
```

### Run

```bash
# Terminal 1
cd CoreService/CoreService.WebAPI && dotnet run

# Terminal 2
cd TenantService/TenantService.WebAPI && dotnet run

# Terminal 3
cd ApiGateway/ApiGateway.WebApi && dotnet run
```

Swagger UI available at `https://localhost:7144/swagger`

## License

MIT © 2026
