import React from 'react';
import GenericFinanceSettings from './GenericFinanceSettings';

export default function ShoppingCart() {
  return (
    <GenericFinanceSettings
      title="Shopping Cart & Checkout"
      description="View active checkout sessions and abandoned cart metrics."
      metricLabel="Abandoned Cart Recovery Value"
      metricValue="ZAR 12,400"
    />
  );
}