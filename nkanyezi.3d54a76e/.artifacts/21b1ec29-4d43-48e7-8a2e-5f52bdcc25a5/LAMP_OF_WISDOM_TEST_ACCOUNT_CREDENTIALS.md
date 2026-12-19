# Lamp of Wisdom™ — Test Account Credentials & Multi-Role Access Guide

**Parent Company:** Nkanyezi Tech Solutions (Pty) Ltd  
**Product:** Lamp of Wisdom™  
**Classification:** Secure Owner-Only Test Credentials Reference  
**Status:** ACTIVE_PROVISIONED_UNIFIED_PASSWORD

---

## 1. Executive Summary

Six dedicated staging accounts have been provisioned in the Lamp of Wisdom™ platform, sharing the secure unified staging password **`Rluthando@1234`**, allowing the platform owner and authorised testers to authenticate and test all six dashboards using the role-selection login page (`/login`).

---

## 2. Staging Account Credential Reference

| Role | Display Name | Email Address | Staging Password | Dashboard Destination | Status |
|---|---|---|---|---|---|
| **Parent** | Lamp Demo Parent | `demo.parent@lampofwisdom.com` | `Rluthando@1234` | `/parent-connect` | Active |
| **Learner** | Lamp Demo Learner | `demo.learner@lampofwisdom.com` | `Rluthando@1234` | `/learner/dashboard` | Active |
| **Teacher** | Lamp Demo Teacher | `demo.teacher@lampofwisdom.com` | `Rluthando@1234` | `/teacher/dashboard` | Active |
| **Principal** | Lamp Demo Principal | `demo.principal@lampofwisdom.com` | `Rluthando@1234` | `/principal/dashboard` | Active |
| **Tutor** | Lamp Demo Tutor | `demo.tutor@lampofwisdom.com` | `Rluthando@1234` | `/study-room` | Active |
| **Super Admin** | Lamp Demo Super Admin | `owner@lampofwisdom.com` | `Rluthando@1234` | `/admin` | Active |

---

## 3. Security Guidelines

- Unified staging password **`Rluthando@1234`** configured across all six staging accounts.
- Stored account records use secure hashed representations and prevent plaintext password exposure in session state.
- Production accounts remain untouched and secure.
