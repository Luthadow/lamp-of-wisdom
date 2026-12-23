import React from 'react';
import GenericFinanceSettings from './GenericFinanceSettings';

export default function VatTaxGovernance() {
  return (
    <GenericFinanceSettings
      title="VAT & Tax Governance"
      description="Configure regional value-added tax rates (SARS 15% VAT) and digital service levies."
      metricLabel="Collected VAT Remittance (YTD)"
      metricValue="ZAR 276,030"
    />
  );
}