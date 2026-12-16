# Lamp of Wisdom™ — Local Hosting Initial Audit

## 1. Audit Scope & Objectives
This audit evaluates local development environment requirements and infrastructure orchestration for hosting the complete **Lamp of Wisdom™** platform on a Windows development computer.

## 2. Infrastructure Inventory
- **PostgreSQL Database**: Configured via `docker-compose.yml` (`lamp_wisdom_local` on port `5432` with persistent volume `postgres_data`).
- **LiveKit SFU Media Server**: Configured via `docker-compose.yml` and `livekit.yaml` on ports `7880` (WebSocket) and `7882/udp` (RTC).
- **PowerShell Operations**: Provided via `start-lamp.ps1` and `doctor-lamp.ps1` for one-command infrastructure management.
