import React from 'react';
import GenericLaunchApproval from './GenericLaunchApproval';

export default function RefundTests() {
  return (
    <GenericLaunchApproval
      title="Refund & Reconciliation Tests"
      description="Launch Gate pre-flight check for ledger atomicity."
      checkType="Double-Entry Ledger Atomicity"
      details="Ensure that an automated refund trigger successfully reverses the transaction at the payment provider AND simultaneously corrects the PostgreSQL double-entry accounting ledger without orphaned records."
    />
  );
}