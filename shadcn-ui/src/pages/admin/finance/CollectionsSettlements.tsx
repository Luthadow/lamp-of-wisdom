import React from 'react';
import GenericFinanceSettings from './GenericFinanceSettings';

export default function CollectionsSettlements() {
  return (
    <GenericFinanceSettings
      title="Collections & Settlements"
      description="Monitor bank settlement ledgers, automated clearing house (ACH), and EFT batch transfers."
      metricLabel="Settled Funds (Current Cycle)"
      metricValue="ZAR 920,400"
    />
  );
}