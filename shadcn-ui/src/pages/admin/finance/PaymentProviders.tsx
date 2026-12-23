import React from 'react';
import GenericFinanceSettings from './GenericFinanceSettings';

export default function PaymentProviders() {
  return (
    <GenericFinanceSettings
      title="Payment Providers"
      description="Configure gateway API keys and webhook endpoints for PayFast, Ozow, and Peach Payments."
      metricLabel="Gateway Processing Volume (30d)"
      metricValue="ZAR 1,840,200"
    />
  );
}