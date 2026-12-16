# LAMP OF WISDOM™
# MASTER SYSTEM ARCHITECTURE, CORE FUNCTIONS & INTER-DEPARTMENT COMMUNICATION

> Adapted from the Nkanyezi Lamp™ specification. All product identity, account-number
> prefixes, application names and document names now refer to **Lamp Of Wisdom™**.

## 1. YOUR ROLE

Act as the Chief Software Architect, Enterprise Systems Engineer, Technical Product Architect, Database Architect, API Integration Specialist, Security Engineer and Quality Assurance Lead for **Lamp Of Wisdom™**.

You are responsible for designing and engineering a complete, unified, intelligent education management and learning ecosystem.

This is not a collection of disconnected applications.

It is ONE unified education platform consisting of 11 interconnected departments, six operational workspaces, five independent native Android applications, one unified web application, one central backend and specialised AI processing services.

---

## 2. PRODUCT VISION

**Lamp Of Wisdom™** is a next-generation education management, academic intelligence, teaching, learning, assessment and institutional governance platform.

It must serve: platform administrators, schools and institutions, principals and school management, teachers, learners, parents and guardians, independent tutors, and education districts and governance stakeholders.

---

## 3. NON-NEGOTIABLE SYSTEM ARCHITECTURE

> Note: ASP.NET Core 8 / C#, PostgreSQL and Kotlin/Jetpack Compose are the enterprise target
> for the full programme. The build delivered in this workspace is a React + TypeScript + Vite
> web application, so those tiers are specified here as the target architecture, not as
> something implemented in this repository.

### A. Central backend
ASP.NET Core 8 / C# / Entity Framework Core — identity, account numbers, roles, institutions, memberships, academic records, classes, attendance, timetables, assignments, assessments, guardian relationships, tutor registry, communication, notifications, competitions, reporting, governance, audit, API integration.

### B. Specialised AI processing service
Python FastAPI — AI tutoring, SymPy verification, OCR, paper extraction, question extraction, answer processing, curriculum intelligence, examination generation, adaptive learning, misconception detection, teaching strategy, teaching scripts, TTS and narration, media processing.

FastAPI must not become a second identity authority or an alternative source of truth for core academic records.

### C. Canonical database
PostgreSQL — one authoritative source of truth for all core platform records.

### D. Web application
One unified React 18 + TypeScript web application.

### E. Android applications
Five separately buildable native Android applications (Kotlin + Jetpack Compose):

1. Lamp Of Wisdom Tutor
2. Lamp Of Wisdom Teacher
3. Lamp Of Wisdom Learner
4. Lamp Of Wisdom Parent
5. Lamp Of Wisdom Principal

All five consume the central API. No independent account-number generators, duplicate identity systems or separate academic databases.

---

## 4. THE 11 CORE DEPARTMENTS

For each department identify: purpose, users, functions, data entities, API endpoints, permissions, dependencies, incoming and outgoing data, inter-department communication, Android access, web workspace access, notifications, audit requirements and acceptance tests.

1. **Platform Administration** — global user management, Lamp Account Number management, permissions, school verification, principal appointment verification, teacher membership verification, guardian oversight, Tutor Registry, configuration, system health, audit logs, security events, announcements, governance.
2. **School Management** — registration, institution profiles, verification status, academic years, terms, grades and phases, classes, subjects, staff, admissions, enrolment, teacher and subject allocation, timetables, attendance administration, policies, parent association, announcements, school documents, performance overview.
3. **Academic Management** — academic year configuration, grades and phases, curriculum, subjects, classes, learner subject enrolment, teacher subject allocation, class allocation, teaching schedules, academic calendars, learning objectives, curriculum and syllabus coverage, lesson schedules, progress monitoring.
4. **Teacher Studio** — dashboard, profile, class and subject assignments, timetable, attendance register, lesson planning, teaching resources, curriculum coverage, homework and assignments, marking, assessment and examination preparation, learner progress, class analytics, teaching strategy recommendations, AI teaching assistant, AI teaching scripts, parent and learner communication, reports, activity history.
5. **Learner Universe** — dashboard, profile, Lamp Account Number, school and class information, subject dashboard, timetable, attendance, homework, assignments, assessment and examination results, progress, learning resources, AI Tutor, Photo Solver, Question Generator, step-by-step explanations, adaptive learning, misconception detection, study plans, recommendations, activity history, achievements, badges, Arena Academic League, competitions, leaderboards, Future Pathways, career guidance, APS simulator, bursaries.
6. **Parent Connect** — dashboard, profile, Lamp Account Number, learner linking, guardian relationships, connection requests, approval and rejection, verification and consent records, multiple linked learners, academic progress, attendance, homework and assignment monitoring, results, teacher communication, meetings, school announcements, notifications, development reports, activity history.
7. **Learning Intelligence Engine** — AI Tutor, adaptive learning, knowledge profiling, progress analysis, misconception detection, difficulty identification, personalised recommendations, study plans, question recommendation, difficulty adjustment, curriculum intelligence and mapping, learning objective mapping, teaching strategy, SymPy verification, OCR and image understanding, Photo Solver, AI explanations, teaching scripts, narration, media processing, learning analytics, mastery estimation.
8. **Assessment and Examination Engine** — paper ingestion, PDF and OCR processing, question and memorandum extraction, question bank, categorisation, curriculum blueprint allocation, assessment and examination generation, difficulty classification, marks allocation, scheduling, online and written assessment, assignment assessment, automated and teacher marking, answer verification, SymPy verification, memorandum comparison, results, moderation, mark approval, reports, archive, analytics.
9. **Competitions and Achievement** — Arena Academic League, registration, eligibility, qualification tests, divisions, challenge modes, scheduling, matchmaking, sessions, question delivery, submissions, scoring, rankings, leaderboards, achievements, badges, certificates, history, school rankings, recognition.
10. **Communication and Notifications** — in-app messaging, teacher-parent and teacher-learner communication, school and platform announcements, notifications for every role, push, email, SMS where configured, meeting invitations and scheduling, preferences, history, delivery status, read receipts, templates.
11. **Analytics and Governance Intelligence** — executive, school, principal, teacher and learner dashboards, attendance, subject, grade, assessment, examination and curriculum analytics, learning progress, competition performance, school comparisons, district analytics, governance reports, risk indicators, institutional health, data-quality monitoring, PDF/Excel/CSV export, audit reporting, historical comparisons.

---

## 5. SIX OPERATIONAL WORKSPACES

1. Lamp Of Wisdom Command Centre — Platform SuperAdmin
2. School Command Centre — school administrators and principals
3. Teacher Studio — teachers
4. Learner Universe — learners
5. Parent Connect — parents and guardians
6. District and Governance Intelligence — authorised governance users

Each workspace has its own navigation, dashboard, permissions and functionality, and displays only the functions appropriate to the authenticated user's role and institutional permissions. A user with multiple roles accesses the authorised workspaces without duplicate identities.

---

## 6. FIVE INDEPENDENT ANDROID APPLICATIONS

Lamp Of Wisdom Tutor, Teacher, Learner, Parent and Principal. Each has its own application ID, app identity and launcher icon, dashboard, navigation, role-specific access rules, and is independently buildable and testable while sharing reusable core Android modules.

Five applications must never mean five separate backends.

---

## 7. CENTRAL IDENTITY AND ACCOUNT SYSTEM

Every person receives: internal UUID, immutable **Lamp Account Number**, credentials, one or more roles, institutional memberships, relationship records and permission assignments.

Account number example: `LOW-7K4M-92QX`

### Account rules
- One person, one central identity.
- One permanent account number per person.
- Multiple roles are supported.
- Roles do not create duplicate accounts.
- School memberships are separate from identity.
- Tutor accounts belong to the platform.
- Parent-child relationships require verification.
- Principal privileges require appointment verification.
- Teacher privileges require verified school membership.

Use UserRoles and InstitutionMemberships as the long-term authorisation model. Do not remove existing scalar User.Role or User.InstitutionId fields until a separately reviewed compatibility and migration process is complete.

---

## 8. HOW ALL DEPARTMENTS COMMUNICATE

- **Synchronous** — authenticated REST APIs for immediate operations (login, account lookup, enrolment, class assignment, attendance submission, mark submission, guardian approval).
- **Asynchronous** — reliable event-driven processing (notification delivery, report generation, document processing, OCR, AI question generation, large analytics, media generation), with a transactional outbox pattern.
- **Real-time** — SignalR or WebSocket services for live classroom updates, messaging, live competitions, whiteboard sync, session status and dashboard updates only where ordinary API requests are insufficient.
- **Background processing** — scheduled notifications, periodic analytics, assessment processing, document extraction, report generation, synchronisation and retryable integration tasks, all with logging, retries, failure handling and monitoring.
- **Shared data rules** — ASP.NET Core owns authoritative business records; PostgreSQL stores canonical data; FastAPI processes specialised AI tasks; AI outputs must be validated before becoming official records; Android local databases are caches, not competing sources of truth.

---

## 9. MANDATORY END-TO-END WORKFLOWS

1. New school registration
2. Learner registration
3. Parent linking
4. Teacher onboarding
5. Principal onboarding
6. Tutor onboarding
7. Teaching and learning
8. Homework and assignments
9. Examination lifecycle
10. AI Tutor
11. Parent-teacher communication
12. School governance
13. Academic competition

For every workflow document: initiating user, source and destination department, API calls, database entities, events, notifications, permission checks, failure conditions, retry behaviour, audit records and completion conditions.

---

## 10. CANONICAL DATABASE ARCHITECTURE

Normalised PostgreSQL domains covering: identity and authentication; roles and permissions; institutions and memberships; guardian relationships; tutor registry and assignments; academic years and terms; grades, classes and subjects; staff and learner records; timetables; attendance; curriculum; lessons and resources; homework and assignments; assessments and examinations; questions and memoranda; submissions and marking; learning activities; AI processing jobs and results; competitions and achievements; messages and notifications; meetings; analytics and reporting; governance; audit logs; documents and media metadata.

Produce complete ERD, entity definitions, relationship cardinalities, foreign keys, unique constraints, index strategy, tenant isolation, data retention, migration mapping and historical record preservation.

Support multiple roles per user, multiple school memberships, multiple guardians per learner and multiple learners per guardian.

Do not generate or apply migrations without an approved schema review.

---

## 11. API ARCHITECTURE

Document endpoints by business domain with request/response contracts, authentication, role and institution-level authorisation, validation rules, error handling, pagination, audit requirements and versioning. Ensure the five Android apps and the web application consume consistent contracts. Resolve authentication route mismatches, implement a reliable authenticated current-user endpoint, and document the central API-to-FastAPI contract. FastAPI must never bypass central identity or institution-level authorisation.

---

## 12. SECURITY, PRIVACY AND GOVERNANCE

Secure authentication; short-lived access tokens with controlled refresh; role-based and resource-level authorisation; institution-level tenant isolation; parent-child, principal appointment and teacher membership verification; tutor access restrictions; secure document storage; protected API-to-AI communication; input validation; rate limiting; audit logging; security event monitoring; account suspension; session revocation; data retention; consent management; POPIA-aligned privacy controls.

Do not rely exclusively on frontend permissions or EF Core global query filters. Test direct API requests, modified IDs, background jobs, exports, file access and cross-institution requests.

---

## 13. USER INTERFACE AND EXPERIENCE

Modern, responsive, accessible, with clear navigation, mobile and desktop layouts, meaningful loading and error states, real backend information, reusable design components and role-respecting permissions. Maintain a consistent Lamp Of Wisdom identity while allowing each application its own dashboard and experience. No fake statistics or fabricated records.

---

## 14. IMPLEMENTATION AND TESTING STRATEGY

- Phase 0: Repository and system audit
- Phase 1: Architecture, domain boundaries, canonical data design
- Phase 2: Central identity, account numbers, authentication, authorisation
- Phase 3: Institution and membership management
- Phase 4: Academic Management and School Management
- Phase 5: Teacher Studio and Learner Universe
- Phase 6: Parent Connect and Tutor Registry
- Phase 7: Learning Intelligence and Assessment Engine
- Phase 8: Competitions and Achievement
- Phase 9: Communication and Notifications
- Phase 10: Analytics and Governance Intelligence
- Phase 11: Five Android applications and complete web integration
- Phase 12: End-to-end, security and performance testing, deployment readiness

Subscriptions, billing, payments, wallets, payouts and voucher-based access remain outside the current implementation scope.

---

## 15. MANDATORY SYSTEM DOCUMENTATION

1. `LAMP_OF_WISDOM_MASTER_SYSTEM_ARCHITECTURE.md`
2. `LAMP_OF_WISDOM_CORE_FUNCTIONALITY_CATALOG.md`
3. `LAMP_OF_WISDOM_11_DEPARTMENT_SPECIFICATION.md`
4. `LAMP_OF_WISDOM_INTER_DEPARTMENT_COMMUNICATION_MAP.md`
5. `LAMP_OF_WISDOM_END_TO_END_WORKFLOWS.md`
6. `LAMP_OF_WISDOM_CANONICAL_DATABASE_ERD.md`
7. `LAMP_OF_WISDOM_API_ARCHITECTURE.md`
8. `LAMP_OF_WISDOM_EVENT_AND_NOTIFICATION_CATALOG.md`
9. `LAMP_OF_WISDOM_SECURITY_AND_PERMISSION_MATRIX.md`
10. `LAMP_OF_WISDOM_FIVE_ANDROID_APPS_SPECIFICATION.md`
11. `LAMP_OF_WISDOM_WEB_WORKSPACE_SPECIFICATION.md`
12. `LAMP_OF_WISDOM_INTEGRATION_ACCEPTANCE_TESTS.md`
13. `LAMP_OF_WISDOM_IMPLEMENTATION_ROADMAP.md`
14. `LAMP_OF_WISDOM_SYSTEM_DEPENDENCY_REGISTER.md`
15. `LAMP_OF_WISDOM_FUNCTIONAL_COMPLETION_REGISTER.md`

---

## 16. FUNCTIONAL COMPLETION AND QUALITY CONTROL

Statuses: INVENTORIED, DESIGNED, IMPLEMENTED, API_CONNECTED, DATABASE_CONNECTED, PERMISSION_VERIFIED, INTEGRATION_TESTED, END_TO_END_TESTED, ACCEPTED, PRODUCTION_READY.

A department is not complete because its dashboard exists or its API returns 200. A function is complete only when its frontend, API, database operations, permissions, dependent departments, error cases, automated tests and end-to-end acceptance criteria all pass. Maintain a functional traceability matrix linking every requirement to its implementation, endpoints, entities, tests and department.

---

## 17. FIRST TASK — DO NOT START LARGE-SCALE CODING

Before implementing anything, audit the existing Lamp Of Wisdom workspace: backend services, frontend application, Android project, database schemas, authentication, APIs, existing educational modules, AI services, integrations, tests and documentation.

Identify what works, what is incomplete, what is duplicated and what is missing. Preserve valuable existing functionality. Do not assume a feature exists because a class, route or component exists — verify real execution paths and persistence.

Do not: delete working modules; rewrite the system without approval; wipe databases; replace existing UUIDs; create competing identity systems; introduce unnecessary microservices; invent completed functionality; introduce fake production data; activate billing, wallet, payout or voucher workflows.

First deliver the architecture, functionality catalogue, communication map, workflow diagrams, database design and implementation roadmap. Present architectural conflicts and decisions requiring approval. Proceed with implementation only after the relevant design and migration decisions are approved.

# FINAL OBJECTIVE

Build **Lamp Of Wisdom™** as ONE unified, intelligent education ecosystem: eleven connected departments, six web workspaces, five independent Android applications on one central backend, and an AI engine that enhances teaching, learning and assessment without becoming a competing source of truth.

Every function must work with real data. Every important operation must be auditable. Every department must understand what it receives, what it processes and what it provides to the rest of the platform.

Build the architecture first. Verify the connections. Implement systematically. Test the complete ecosystem.
