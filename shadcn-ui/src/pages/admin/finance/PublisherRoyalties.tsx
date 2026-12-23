import React from 'react';
import GenericFinanceSettings from './GenericFinanceSettings';

export default function PublisherRoyalties() {
  return (
    <GenericFinanceSettings
      title="Publisher Royalties"
      description="Calculate and disburse textbook & curriculum content royalties to publishing houses."
      metricLabel="Accrued Publisher Royalties"
      metricValue="ZAR 145,200"
    />
  );
}