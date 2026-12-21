# Lamp of Wisdom™ — Enterprise Architecture and Dependency Map

## System Data Flow & Dependency Hierarchy

```
[React 18 SPA Frontend] (Nginx / Railway Static Edge)
        │
        ▼ (HTTPS / REST / JSON with Credentials)
[ASP.NET Core 8 Web API] (LampOfWisdom.Backend)
        │
        ├─► [Entity Framework Core] ──► [PostgreSQL 15 Database (NUMERIC(12,6))]
        ├─► [PayFast Integration Service] ──► [PayFast Payment Gateway]
        ├─► [Consolidated AI Service] ──► [OpenAI API / Cost Ledger]
        ├─► [LiveKit Integration Service] ──► [LiveKit Cloud SFU Media Server]
        └─► [Postmark Email Service] ──► [Postmark Transactional Delivery]
```

## Discovered Module Dependencies
- **Parent Connect**: Depends on `ParentChildController.cs`, `ParentLinkRelationshipDto`, and secure OTP store.
- **Learner Workspace**: Depends on `AcademicController.cs`, `AiController.cs`, and `ai_budget_accounts`.
- **Teacher & Examination Engine**: Depends on `ClassroomController.cs`, `PaperModerationController.cs`, and QuestPDF generation.
- **Tutor Command Centre**: Depends on `TutorPortalController.cs`, `tutor_qualifications`, and append-only wallet ledger.
- **Principal & School Admin**: Depends on `SchoolAdminController.cs` and institutional user management.
- **Super Admin & Owner**: Depends on `SuperAdminEnterpriseController.cs`, `PayFastController.cs`, and treasury reserves.
