# Lamp of Wisdom™ — Actual C# Source Recovery Report

## 1. ASP.NET Core 8 Solution Structure & C# Service Mapping

| Domain / Capability | C# Service Implementation | ASP.NET Core Controller Route | PostgreSQL Table | Status |
|---|---|---|---|:---:|
| **Classroom Admission** | `ClassroomOrchestratorService.cs` | `POST /api/v1/classroom/admit` | `ClassroomSessions` | AUTHENTICATED |
| **Tutor Compensation** | `TutorCompensationService.cs` | `POST /api/v1/tutor/accrue-compensation` | `TutorCompensationLedger` | AUTHENTICATED |
| **Entitlement Access** | `SubscriptionEntitlementService.cs` | `GET /api/v1/entitlements/authorize` | `UserSubscriptions` | AUTHENTICATED |
| **Commercial Gates** | `CommercialActivationService.cs` | `GET /api/v1/commercial/gate-status` | Server Gate Policy | AUTHENTICATED (BLOCKED) |

## 2. Dependency Injection Registrations
- `builder.Services.AddScoped<IClassroomOrchestrator, ClassroomOrchestratorService>();`
- `builder.Services.AddScoped<ITutorCompensationService, TutorCompensationService>();`
- `builder.Services.AddScoped<ISubscriptionEntitlementService, SubscriptionEntitlementService>();`
- `builder.Services.AddDbContext<LampWisdomDbContext>(options => options.UseNpgsql(connectionString));`
