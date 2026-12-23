import React from 'react';
import GenericFinanceSettings from './GenericFinanceSettings';

export default function AddonsAllowances() {
  return (
    <GenericFinanceSettings
      title="Add-ons & Allowances"
      description="Manage AI token packs, voice minutes, and one-off purchases."
      metricLabel="Total Add-on Revenue (30d)"
      metricValue="ZAR 42,500"
    />
  );
}