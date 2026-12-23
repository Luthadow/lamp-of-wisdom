import React from 'react';
import GenericLaunchApproval from './GenericLaunchApproval';

export default function TutorPayoutApproval() {
  return (
    <GenericLaunchApproval
      title="Tutor Payout Readiness"
      description="Launch Gate pre-flight check for ZAR batch disbursements."
      checkType="Bank Settlement Integration"
      details="Verify that the platform can successfully generate the CSV batch disbursement file for Standard Bank / FNB integration, accurately reflecting R6/R7/R8 tier cuts."
    />
  );
}