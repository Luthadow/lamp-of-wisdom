# Lamp of Wisdom™ — Email Provider Selection & Comparison Report

## 1. Executive Provider Comparison Overview
This report evaluates transactional email providers for Lamp of Wisdom™, comparing **Postmark** and **Amazon SES**.

## 2. Evaluation Matrix

| Evaluation Criteria | Postmark (Recommended Primary) | Amazon SES (Secondary Infrastructure) |
|---|---|---|
| **Primary Focus** | 100% Transactional Email Delivery | Bulk & System Event Infrastructure |
| **Delivery Speed & Latency** | Sub-second delivery SLA (< 1.2s) | 2–5 second average delivery time |
| **DKIM & SPF Alignment** | Automatic 2048-bit DKIM & custom return-path | CNAME Easy DKIM & custom MAIL FROM |
| **Bounce & Complaint Webhooks**| Dedicated JSON webhooks per message | Amazon SNS topic subscription mapping |
| **Operational Complexity** | Low (Turnkey transactional APIs) | Moderate (AWS IAM, SNS, & SES policies) |
| **Recommendation** | **PRIMARY TRANSACTIONAL PROVIDER** | **SECONDARY BACKUP INFRASTRUCTURE** |

## 3. Provider Decision Verdict
**Postmark** is recommended as the primary transactional email provider for all 20 email categories due to its dedicated transactional IP reputation, sub-second delivery speed, and clean DKIM alignment. Amazon SES is retained as secondary backup infrastructure.
