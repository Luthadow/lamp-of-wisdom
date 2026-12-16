# Nkanyezi Lamp™ — AI Provider Architecture (Phase 4)

## 1. Overview
The AI Provider Architecture (`aiCostEngine.ts`) provides provider-independent abstraction for AI processing across Python FastAPI services and ASP.NET Core cost attribution engines.

## 2. Core Capabilities
- **Provider Agnostic**: Supports OpenAI, Anthropic, and custom AI providers without binding core application logic to a single vendor.
- **Model Registry**: Centralised tracking of model capabilities (text reasoning, vision OCR, speech recognition, and speech synthesis).
- **Cost Calculation**: Versioned pricing schedules calculate precise costs for token input/output, audio minutes, and image requests in ZAR.
- **Budget Alerts**: Implements 70%, 85%, and 100% budget thresholds with safe request completion rules.
