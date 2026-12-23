import React from 'react';
import GenericFinanceSettings from './GenericFinanceSettings';

export default function RefundsCancellations() {
  return (
    <GenericFinanceSettings
      title="Refunds & Cancellations"
      description="Review disputed transactions, chargebacks, and process manual refund ledgers."
      metricLabel="Processed Refunds (30d)"
      metricValue="ZAR 18,500"
    />
  );
}