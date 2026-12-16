# Lamp of Wisdom™ — Enterprise Commercial Infrastructure Initial Audit

## 1. Audit Scope & Master Directive Context
This audit evaluates the commercial infrastructure, payment provider abstractions, tax/VAT invoicing, recurring billing state machine, tutor payout security, disaster recovery, and server-side launch switches for **Lamp of Wisdom™**.

## 2. Updated Catalogue & Commercial Pricing Baseline
- **Approved Monthly Subscriptions**: Essential (R149), Plus (R249), Premium (R349), Custom Premium (R349 base + unit add-ons).
- **Approved 5% Annual Discount**: Essential (R1,698.60/yr), Plus (R2,838.60/yr), Premium (R3,978.60/yr).
- **Official Product Owner Unit Add-on Prices**:
  - Exam Paper: **R12.00 / paper**
  - Group Tutor Class: **R20.00 / class credit**
  - AI Voice Tutor: **R3.00 / minute**
  - Photo Solver: **R3.00 / scan**
  - Practice Set: **R8.00 / set**
  - AI Text Tutoring: **R5.00 / session**
- **Commercial Activation Switches**: All 5 server-side switches (`subscriptionPaymentActivation`, `recurringBillingActivation`, `addOnPurchaseActivation`, `tutorPayoutActivation`, `bankTransferActivation`) maintain **BLOCKED** status.
