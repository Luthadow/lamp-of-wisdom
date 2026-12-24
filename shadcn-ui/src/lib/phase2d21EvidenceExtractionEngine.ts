// Lamp of Wisdom™ — Phase II-D.2.1 Independent Technical Evidence Extraction Engine

import { platformTestRunner, TestResult } from './platformTestRunner';

export interface ForensicSourceManifestRecord {
  artifactId: string;
  sourceRelativePath: string;
  fileSizeBytes: number | null;
  sha256Digest: string | null;
  evidenceClassification: 'Classification 1 — Not verified' | 'Classification 3 — Browser self-test incomplete';
  inspectionNotes: string;
}

export class Phase2d21EvidenceExtractionEngine {
  private static instance: Phase2d21EvidenceExtractionEngine;

  static getInstance(): Phase2d21EvidenceExtractionEngine {
    if (!Phase2d21EvidenceExtractionEngine.instance) {
      Phase2d21EvidenceExtractionEngine.instance = new Phase2d21EvidenceExtractionEngine();
    }
    return Phase2d21EvidenceExtractionEngine.instance;
  }

  /**
   * Reports evidence without claiming source-file hashes or sizes that were not collected.
   */
  getForensicSourceManifest(): ForensicSourceManifestRecord[] {
    const timestamp = Date.now();
    const testResults: TestResult[] = platformTestRunner.runAllTests();
    const passedCount = testResults.filter(result => result.passed).length;

    return [
      {
        artifactId: `mani_01_${timestamp}`,
        sourceRelativePath: 'shadcn-ui/src/lib/platformTestRunner.ts',
        fileSizeBytes: null,
        sha256Digest: null,
        evidenceClassification: 'Classification 3 — Browser self-test incomplete',
        inspectionNotes: `Browser self-tests: ${passedCount}/${testResults.length} passed. The classroom integration check is blocked; source size and digest were not collected.`
      },
      {
        artifactId: `mani_02_${timestamp}`,
        sourceRelativePath: 'shadcn-ui/src/lib/liveClassroomOrchestrator.ts',
        fileSizeBytes: null,
        sha256Digest: null,
        evidenceClassification: 'Classification 1 — Not verified',
        inspectionNotes: 'The frontend delegates session actions and admission to the backend. This manifest does not verify PostgreSQL concurrency or a LiveKit participant join.'
      },
      {
        artifactId: `mani_03_${timestamp}`,
        sourceRelativePath: 'shadcn-ui/src/lib/tutorCompensationEngine.ts',
        fileSizeBytes: null,
        sha256Digest: null,
        evidenceClassification: 'Classification 1 — Not verified',
        inspectionNotes: 'A frontend calculation is not evidence of durable PostgreSQL compensation accrual; source size and digest were not collected.'
      },
      {
        artifactId: `mani_04_${timestamp}`,
        sourceRelativePath: 'shadcn-ui/src/lib/enterpriseCommercialInfrastructureEngine.ts',
        fileSizeBytes: null,
        sha256Digest: null,
        evidenceClassification: 'Classification 1 — Not verified',
        inspectionNotes: 'Commercial activation state is not dynamically inspected by this manifest; source size and digest were not collected.'
      }
    ];
  }
}

export const phase2d21Engine = Phase2d21EvidenceExtractionEngine.getInstance();
