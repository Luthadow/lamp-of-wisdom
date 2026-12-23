import React from 'react';
import GenericLaunchApproval from './GenericLaunchApproval';

export default function RecurringPaymentTests() {
  return (
    <GenericLaunchApproval
      title="Recurring Payment Tests"
      description="Launch Gate pre-flight check for monthly subscription chron jobs."
      checkType="Subscription Chron Verification"
      details="Ensure that the backend background worker successfully schedules and triggers simulated tokenized rebills against the Sandbox gateway before unlocking production rebilling."
    />
  );
}