# Nkanyezi Lamp™ — LiveKit Media Token Security (Phase 2)

## 1. Security Mandate
The LiveKit API secret must **never** be exposed in client applications (React web or Kotlin Android). All media access tokens are generated exclusively on the trusted ASP.NET Core backend.

## 2. Token Properties
- **Short-Lived**: Tokens expire after 2 hours.
- **Room-Scoped**: Tied explicitly to a unique SFU room name.
- **Role-Aware & Permission-Scoped**: Tutors receive publishing permissions (`canPublish: true`), while learners receive subscription-only permissions (`canPublish: false`, `canSubscribe: true`).
- **Cryptographically Signed**: Signed securely using HMAC-SHA256 with the backend LiveKit API secret.
