import React from 'react';
import GenericLaunchApproval from './GenericLaunchApproval';

export default function SecurityPrivacyApproval() {
  return (
    <GenericLaunchApproval
      title="Security & Privacy Approval"
      description="Launch Gate pre-flight check for POPIA compliance."
      checkType="Data Minimization & Encryption"
      details="Confirm that all PII (Learner Identity, Parent Banking Details) is encrypted at rest (AES-256) and that automated 365-day retention scrubbing scripts are active."
    />
  );
}