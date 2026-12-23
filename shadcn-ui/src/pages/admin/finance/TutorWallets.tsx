import React from 'react';
import GenericFinanceSettings from './GenericFinanceSettings';

export default function TutorWallets() {
  return (
    <GenericFinanceSettings
      title="Tutor Wallets & Compensation"
      description="Manage tutor compensation tiers (R6/R7/R8 per live minute) and payout disbursement logs."
      metricLabel="Disbursed Tutor Earnings (30d)"
      metricValue="ZAR 310,000"
    />
  );
}