import React from 'react';
import GenericFinanceSettings from './GenericFinanceSettings';

export default function OperatingExpenses() {
  return (
    <GenericFinanceSettings
      title="Operating Expenses"
      description="Track cloud infrastructure, LLM API inference costs (OpenAI/Gemini), and LiveKit streaming bandwidth."
      metricLabel="Total Operating Cost (30d)"
      metricValue="ZAR 112,800"
    />
  );
}