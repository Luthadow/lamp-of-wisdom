# Nkanyezi Lamp™ — LiveKit Infrastructure Deployment (Phase 2)

## 1. Executive Summary
This document defines the production deployment architecture for the **LiveKit SFU Media Server** supporting the Nkanyezi Lamp Live Video Teaching & Interactive Classroom Engine™.

## 2. Infrastructure Requirements
- **LiveKit Server**: Deployed on clustered Linux instances with public UDP port ranges (7880–7882 for WebRTC and media transport).
- **TLS Termination**: Secure WebSocket (`wss://`) enabled via automated TLS certificates.
- **TURN Relay**: Configured for restrictive corporate firewalls and mobile carrier networks.
- **Capacity Sizing**: Configured to support classrooms of up to 400 enrolled learners per session utilizing broadcast-first media distribution.
