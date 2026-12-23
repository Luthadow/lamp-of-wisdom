import React from 'react';
import GenericLaunchApproval from './GenericLaunchApproval';

export default function BackupRecoveryApproval() {
  return (
    <GenericLaunchApproval
      title="Backup & Recovery Approval"
      description="Launch Gate pre-flight check for disaster recovery."
      checkType="Point-In-Time Restore (PITR)"
      details="Platform Owner must verify that the PostgreSQL Write-Ahead Logs (WAL) are successfully archiving to AWS S3, and a test restoration achieved zero data loss."
    />
  );
}