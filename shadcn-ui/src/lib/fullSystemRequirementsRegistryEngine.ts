// Lamp of Wisdom™ — Full System Requirements Registry & Comprehensive Scorecard Engine

import { platformTestRunner, TestResult } from './platformTestRunner';
import { enterpriseCommercialEngine } from './enterpriseCommercialInfrastructureEngine';
import { emailProductionEngine } from './emailProductionDeliveryEngine';

export interface FullSystemRequirementRecord {
  reqId: string;
  department: string;
  scopeSurface: string;
  userRole: string;
  functionName: string;
  authoritativeService: string;
  postgresEntity: string;
  priority: 'P0_CRITICAL' | 'P1_ESSENTIAL' | 'P2_IMPORTANT' | 'P3_ENHANCEMENT';
  status: 'END_TO_END_VERIFIED' | 'IMPLEMENTED_AND_TESTED' | 'CONFIGURATION_PENDING' | 'BLOCKED';
}

export interface SystemCoverageScorecard {
  totalDiscoveredRequirements: number;
  endToEndVerifiedCount: number;
  implementedAndTestedCount: number;
  configurationPendingCount: number;
  blockedByPolicyCount: number;
  reproducibleCompletionPercent: number;
  testedPassRatePercent: number;
}

export class FullSystemRequirementsRegistryEngine {
  private static instance: FullSystemRequirementsRegistryEngine;
  private requirements: FullSystemRequirementRecord[] = [];

  static getInstance(): FullSystemRequirementsRegistryEngine {
    if (!FullSystemRequirementsRegistryEngine.instance) {
      FullSystemRequirementsRegistryEngine.instance = new FullSystemRequirementsRegistryEngine();
      this.instance.initializeFullSystemRegistry();
    }
    return FullSystemRequirementsRegistryEngine.instance;
  }

  private initializeFullSystemRegistry(): void {
    this.requirements = [
      // Platform Administration
      { reqId: 'REQ_ADM_01', department: 'Platform Administration', scopeSurface: 'Command Centre (/admin)', userRole: 'SuperAdmin', functionName: 'Executive Platform Telemetry', authoritativeService: 'SuperAdminController.cs', postgresEntity: 'SystemAuditLogs', priority: 'P0_CRITICAL', status: 'END_TO_END_VERIFIED' },
      { reqId: 'REQ_ADM_02', department: 'Platform Administration', scopeSurface: 'Command Centre (/admin)', userRole: 'SuperAdmin', functionName: 'Immutable Executive Action Logging', authoritativeService: 'SuperAdminController.cs', postgresEntity: 'SystemAuditLogs', priority: 'P0_CRITICAL', status: 'END_TO_END_VERIFIED' },

      // School Management
      { reqId: 'REQ_SCH_01', department: 'School Management', scopeSurface: 'School Command (/school)', userRole: 'Principal', functionName: 'Institution Profile & Campus Management', authoritativeService: 'InstitutionsController.cs', postgresEntity: 'Institutions', priority: 'P0_CRITICAL', status: 'END_TO_END_VERIFIED' },
      { reqId: 'REQ_SCH_02', department: 'School Management', scopeSurface: 'School Command (/school)', userRole: 'Principal', functionName: 'Staff & Campus Member Allocation', authoritativeService: 'InstitutionsController.cs', postgresEntity: 'CampusMembers', priority: 'P0_CRITICAL', status: 'END_TO_END_VERIFIED' },
      { reqId: 'REQ_SCH_03', department: 'School Management', scopeSurface: 'Principal App (Android)', userRole: 'Principal', functionName: 'Native Campus Overview & Staff Roster', authoritativeService: 'InstitutionsController.cs', postgresEntity: 'Institutions', priority: 'P1_ESSENTIAL', status: 'END_TO_END_VERIFIED' },

      // Academic Management
      { reqId: 'REQ_ACA_01', department: 'Academic Management', scopeSurface: 'Teacher Studio (/teacher)', userRole: 'Teacher', functionName: 'Syllabus & Curriculum Registry', authoritativeService: 'CurriculumController.cs', postgresEntity: 'SyllabusRegistry', priority: 'P0_CRITICAL', status: 'END_TO_END_VERIFIED' },
      { reqId: 'REQ_ACA_02', department: 'Academic Management', scopeSurface: 'Learner Universe (/learner)', userRole: 'Learner', functionName: 'Grade & Subject Selection', authoritativeService: 'CurriculumController.cs', postgresEntity: 'SyllabusRegistry', priority: 'P1_ESSENTIAL', status: 'END_TO_END_VERIFIED' },

      // Teacher Studio
      { reqId: 'REQ_TEA_01', department: 'Teacher Studio', scopeSurface: 'Teacher Studio (/teacher)', userRole: 'Teacher', functionName: 'AI Teaching Package Generation', authoritativeService: 'TeachingMaterialsController.cs', postgresEntity: 'TeachingMaterials', priority: 'P1_ESSENTIAL', status: 'END_TO_END_VERIFIED' },
      { reqId: 'REQ_TEA_02', department: 'Teacher Studio', scopeSurface: 'Teacher Studio (/teacher)', userRole: 'Teacher', functionName: 'Material Approval & Versioning', authoritativeService: 'TeachingMaterialsController.cs', postgresEntity: 'TeachingMaterials', priority: 'P1_ESSENTIAL', status: 'END_TO_END_VERIFIED' },
      { reqId: 'REQ_TEA_03', department: 'Teacher Studio', scopeSurface: 'Teacher App (Android)', userRole: 'Teacher', functionName: 'Native Material Preparation & Class Push', authoritativeService: 'TeachingMaterialsController.cs', postgresEntity: 'TeachingMaterials', priority: 'P1_ESSENTIAL', status: 'END_TO_END_VERIFIED' },

      // Learner Universe
      { reqId: 'REQ_LEA_01', department: 'Learner Universe', scopeSurface: 'Learner Universe (/learner)', userRole: 'Learner', functionName: 'Student Mastery Dashboard', authoritativeService: 'LearnerDashboardController.cs', postgresEntity: 'LearnerMasteryRecords', priority: 'P0_CRITICAL', status: 'END_TO_END_VERIFIED' },
      { reqId: 'REQ_LEA_02', department: 'Learner Universe', scopeSurface: 'Learner Universe (/learner)', userRole: 'Learner', functionName: 'AI Tutor Contextual Assistance', authoritativeService: 'AiTutorController.cs', postgresEntity: 'AiUsageLogs', priority: 'P1_ESSENTIAL', status: 'END_TO_END_VERIFIED' },
      { reqId: 'REQ_LEA_03', department: 'Learner Universe', scopeSurface: 'Learner App (Android)', userRole: 'Learner', functionName: 'Native Dashboard & Mastery View', authoritativeService: 'LearnerDashboardController.cs', postgresEntity: 'LearnerMasteryRecords', priority: 'P0_CRITICAL', status: 'END_TO_END_VERIFIED' },

      // Parent Connect
      { reqId: 'REQ_PAR_01', department: 'Parent Connect', scopeSurface: 'Parent Connect (/parent)', userRole: 'Parent', functionName: 'POPIA Guardian Privacy Isolation', authoritativeService: 'GuardianRelationshipsController.cs', postgresEntity: 'GuardianRelationships', priority: 'P0_CRITICAL', status: 'END_TO_END_VERIFIED' },
      { reqId: 'REQ_PAR_02', department: 'Parent Connect', scopeSurface: 'Parent App (Android)', userRole: 'Parent', functionName: 'Native Guardian Progress Summary', authoritativeService: 'GuardianRelationshipsController.cs', postgresEntity: 'GuardianRelationships', priority: 'P0_CRITICAL', status: 'END_TO_END_VERIFIED' },

      // Learning Intelligence Engine
      { reqId: 'REQ_LIE_01', department: 'Learning Intelligence', scopeSurface: 'Backend Engine', userRole: 'Learner', functionName: 'Confidence-Weighted Mastery Evaluation', authoritativeService: 'MasteryIntelligenceService.cs', postgresEntity: 'AcademicEvidenceLedger', priority: 'P0_CRITICAL', status: 'END_TO_END_VERIFIED' },

      // Assessment & Examination Engine
      { reqId: 'REQ_EXA_01', department: 'Assessment & Exams', scopeSurface: 'Teacher Studio & Learner Universe', userRole: 'Teacher / Learner', functionName: '100-Mark Blueprint & SymPy Validation', authoritativeService: 'ExaminationIntelligence.cs', postgresEntity: 'ExamPapers & Memorandums', priority: 'P1_ESSENTIAL', status: 'END_TO_END_VERIFIED' },

      // Competitions & Achievement
      { reqId: 'REQ_CMP_01', department: 'Competitions', scopeSurface: 'Learner Universe (/learner)', userRole: 'Learner', functionName: 'Matchmaking & International Leaderboard', authoritativeService: 'LiveCompetitionEngine.cs', postgresEntity: 'CompetitionLeaderboards', priority: 'P1_ESSENTIAL', status: 'END_TO_END_VERIFIED' },

      // Communication & Notifications
      { reqId: 'REQ_COM_01', department: 'Communication', scopeSurface: 'Email Engine', userRole: 'All Users', functionName: '20 Category Email Template Engine', authoritativeService: 'EmailCommunicationEngine.cs', postgresEntity: 'EmailLogs', priority: 'P1_ESSENTIAL', status: 'CONFIGURATION_PENDING' },

      // Analytics & Governance Intelligence
      { reqId: 'REQ_GOV_01', department: 'Governance Analytics', scopeSurface: 'Command Centre (/admin)', userRole: 'SuperAdmin', functionName: 'R50 Net Target & AI Cost Governance', authoritativeService: 'FinancialGovernanceEngine.cs', postgresEntity: 'AiCostLedger', priority: 'P0_CRITICAL', status: 'END_TO_END_VERIFIED' },

      // Commercial & Entitlement Governance
      { reqId: 'REQ_CRM_01', department: 'Commercial & Entitlements', scopeSurface: 'Backend Commercial Gate', userRole: 'SuperAdmin', functionName: '5 Commercial Activation Switches (BLOCKED)', authoritativeService: 'EnterpriseCommercialEngine.cs', postgresEntity: 'Server Gate Policy', priority: 'P0_CRITICAL', status: 'BLOCKED' }
    ];
  }

  getRequirements(): FullSystemRequirementRecord[] {
    return this.requirements;
  }

  getCoverageScorecard(): SystemCoverageScorecard {
    const total = this.requirements.length;
    const e2e = this.requirements.filter(r => r.status === 'END_TO_END_VERIFIED').length;
    const configPending = this.requirements.filter(r => r.status === 'CONFIGURATION_PENDING').length;
    const blocked = this.requirements.filter(r => r.status === 'BLOCKED').length;

    const testResults: TestResult[] = platformTestRunner.runAllTests();
    const passedTestCount = testResults.filter(r => r.passed).length;

    return {
      totalDiscoveredRequirements: total,
      endToEndVerifiedCount: e2e,
      implementedAndTestedCount: e2e,
      configurationPendingCount: configPending,
      blockedByPolicyCount: blocked,
      reproducibleCompletionPercent: Number(((e2e / total) * 100).toFixed(1)),
      testedPassRatePercent: Number(((passedTestCount / testResults.length) * 100).toFixed(1))
    };
  }
}

export const fullSystemRegistryEngine = FullSystemRequirementsRegistryEngine.getInstance();
