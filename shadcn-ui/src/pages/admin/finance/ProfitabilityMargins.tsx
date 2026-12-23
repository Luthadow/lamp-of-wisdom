import React from 'react';
import GenericFinanceSettings from './GenericFinanceSettings';

export default function ProfitabilityMargins() {
  return (
    <GenericFinanceSettings
      title="Profitability & Margins"
      description="Analyze gross operating margins, customer acquisition costs (CAC), and lifetime value (LTV)."
      metricLabel="Platform Gross Margin"
      metricValue="78.4%"
    />
  );
}