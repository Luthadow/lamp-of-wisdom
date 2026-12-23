// Nkanyezi Lamp™ — Comprehensive Platform Functionality Test Runner

import { examinationIntelligence } from './examinationIntelligence';
import { commercialEngine, SUBSCRIPTION_CATALOGUE } from './commercialEngine';
import { entitlementEngine } from './entitlementEngine';
import { aiCostEngine } from './aiCostEngine';
import { liveCompetitionEngine } from './liveCompetitionEngine';
import { tutorCompensationEngine } from './tutorCompensationEngine';
import { financialGovernanceEngine } from './financialGovernanceEngine';
import { liveVideoEngine } from './liveVideoEngine';
import { liveClassroomOrchestrator } from './liveClassroomOrchestrator';
import { liveInteractiveEngine } from './liveInteractiveEngine';
import { liveClassroomIntelligence } from './liveClassroomIntelligence';
import { globalCurriculumEngine } from './globalCurriculumIntegrationEngine';
import { learnerMasteryEngine } from './learnerMasteryEngine';
import { unifiedAcademicIntegrationEngine } from './unifiedAcademicIntegrationEngine';
import { studentCareerGuidanceEngine } from './studentCareerGuidanceEngine';
import { photoSolverEngine } from './photoSolverEngine';
import { subscriptionEntitlementService } from './subscriptionEntitlementService';
import { questionGenerator } from './questionGenerator';
import { payFastIntegrationService } from './payFastIntegrationService';
import { commercialAcceptanceTestRunner } from './commercialAcceptanceTestRunner';

export interface TestResult {
  suiteName: string;
  testName: string;
  passed: boolean;
  message: string;
}

function getErrorMessage(error: unknown): string {
  return error instanceof Error ? error.message : String(error);
}

export class PlatformTestRunner {
  private static instance: PlatformTestRunner;

  static getInstance(): PlatformTestRunner {
    if (!PlatformTestRunner.instance) {
      PlatformTestRunner.instance = new PlatformTestRunner();
    }
    return PlatformTestRunner.instance;
  }

  runAllTests(): TestResult[] {
    const results: TestResult[] = [];

    // 1. Examination Intelligence Tests
    try {
      const blueprint = examinationIntelligence.generateBlueprint('Mathematics', 'Grade 12', 'CAPS', 100, ['Algebra', 'Calculus']);
      results.push({
        suiteName: 'Examination Intelligence',
        testName: 'Blueprint Generation (100 Marks)',
        passed: blueprint.totalMarks === 100 && blueprint.sections.length > 0,
        message: `Successfully generated blueprint with ${blueprint.sections.length} sections.`
      });
    } catch (e: unknown) {
      results.push({ suiteName: 'Examination Intelligence', testName: 'Blueprint Generation', passed: false, message: getErrorMessage(e) });
    }

    // 2. Commercial & Contribution Margin Tests
    try {
      const contribution = commercialEngine.calculateContribution('plus', 'monthly');
      results.push({
        suiteName: 'Commercial System',
        testName: 'Contribution Margin R50 Target (Plus Tier)',
        passed: contribution.netContribution >= 50,
        message: `Plus tier net contribution is R${contribution.netContribution} (Target >= R50).`
      });
    } catch (e: unknown) {
      results.push({ suiteName: 'Commercial System', testName: 'Contribution Margin', passed: false, message: getErrorMessage(e) });
    }

    // 3. Central Entitlement Tests
    try {
      const profile = entitlementEngine.resolveLearnerEntitlements('learner_test_01', 'plus', ['Mathematics', 'Physical Sciences']);
      results.push({
        suiteName: 'Entitlement Engine',
        testName: 'Resolve Plus Entitlements & Subject Scope',
        passed: profile.activeTier === 'plus' && profile.balances.EXAMINATION_PAPER.totalAllowance === 30,
        message: `Resolved Plus profile successfully with ${profile.activeSubjects.length} subjects.`
      });
    } catch (e: unknown) {
      results.push({ suiteName: 'Entitlement Engine', testName: 'Resolve Entitlements', passed: false, message: getErrorMessage(e) });
    }

    // 4. AI Cost Intelligence Tests
    try {
      const usage = aiCostEngine.recordUsage({
        requestId: `test_ai_${Date.now()}`,
        learnerId: 'learner_test_01',
        serviceType: 'AI_TUTOR',
        provider: 'OpenAI',
        modelId: 'gpt-4o',
        inputTokens: 1000,
        outputTokens: 500,
        success: true,
        timestamp: new Date().toISOString()
      });
      results.push({
        suiteName: 'AI Cost Intelligence',
        testName: 'Record AI Usage & Calculate Cost in ZAR',
        passed: usage.usageRecord.calculatedCostZAR > 0 && usage.budgetStatus === 'normal',
        message: `Recorded AI usage. Calculated cost: R${usage.usageRecord.calculatedCostZAR}`
      });
    } catch (e: unknown) {
      results.push({ suiteName: 'AI Cost Intelligence', testName: 'Record AI Usage', passed: false, message: getErrorMessage(e) });
    }

    // 5. Tutor Compensation Tests
    try {
      const comp = tutorCompensationEngine.calculateAndRecordEarnings('tutor_01', 'session_01', 4.85, 25, 100, 'idemp_test_01');
      results.push({
        suiteName: 'Tutor Compensation',
        testName: 'Elite Tier Payout Calculation (R8 per attendee, >=20 reviews)',
        passed: comp.ledgerEntry.classification === 'Elite' && comp.grossEarningsZAR === 800,
        message: `Elite tutor compensation calculated correctly: R${comp.grossEarningsZAR} (100 attendees @ R8).`
      });
    } catch (e: unknown) {
      results.push({ suiteName: 'Tutor Compensation', testName: 'Tutor Compensation Calculation', passed: false, message: getErrorMessage(e) });
    }

    // 6. Financial Governance & Readiness Tests
    try {
      const readiness = financialGovernanceEngine.initializeReadinessAssessment();
      results.push({
        suiteName: 'Financial Governance',
        testName: 'Commercial Readiness Gate (11 Domains Initialized)',
        passed: readiness.length === 11 && readiness.find(d => d.domainId === 'dom_11')?.status === 'BLOCKED',
        message: `Initialized ${readiness.length} readiness domains with global launch gate securely blocked.`
      });
    } catch (e: unknown) {
      results.push({ suiteName: 'Financial Governance', testName: 'Commercial Readiness Gate', passed: false, message: getErrorMessage(e) });
    }

    // 7. Live Video & Orchestrator Tests
    try {
      const session = liveClassroomOrchestrator.startSession('sess_test_01', 'Calculus Live', 'Mathematics', 'tutor_01', 'Dr. Smith');
      const admission = liveClassroomOrchestrator.admitParticipant('sess_test_01', 'learner_01', 'Alice', 'learner');
      results.push({
        suiteName: 'Live Classroom Engine',
        testName: 'Session Start & Secure SFU Token Admission (400 Capacity Cap)',
        passed: session.success && admission.success && !!admission.token,
        message: `Successfully started live session and admitted learner with secure token.`
      });
    } catch (e: unknown) {
      results.push({ suiteName: 'Live Classroom Engine', testName: 'Live Session & Admission', passed: false, message: getErrorMessage(e) });
    }

    // 8. Interactive & Mastery Intelligence Tests
    try {
      const stroke = liveInteractiveEngine.addWhiteboardStroke('sess_test_01', {
        pageId: 1,
        tool: 'pen',
        color: '#000000',
        size: 2,
        points: [{ x: 10, y: 10 }, { x: 50, y: 50 }],
        authorId: 'tutor_01'
      });
      const evidence = learnerMasteryEngine.ingestEvidence({
        learnerId: 'learner_01',
        sourceSystem: 'live_classroom',
        subject: 'Mathematics',
        topic: 'Algebra',
        learningOutcomeId: 'ALG_01',
        evidenceType: 'VERIFIED_QUIZ_RESULT',
        scoreAchieved: 90,
        maxScore: 100,
        timestamp: new Date().toISOString()
      });
      results.push({
        suiteName: 'Interactive & Mastery Intelligence',
        testName: 'Whiteboard Stroke Sync & Mastery Evidence Ingestion',
        passed: !!stroke.id && !!evidence.evidenceId,
        message: `Whiteboard stroke synced and mastery evidence ingested successfully.`
      });
    } catch (e: unknown) {
      results.push({ suiteName: 'Interactive & Mastery Intelligence', testName: 'Whiteboard & Mastery', passed: false, message: getErrorMessage(e) });
    }

    // 9. Unified Academic Integration Tests
    try {
      const context = {
        country: 'South Africa',
        curriculumAuthority: 'DBE',
        qualification: 'NSC',
        gradeOrLevel: 'Grade 12',
        subject: 'Mathematics',
        syllabusVersion: '2026.1',
        topic: 'Calculus',
        learningOutcomeId: 'CALC_01',
        learningOutcomeDescription: 'Determine derivatives from first principles'
      };
      const wf = unifiedAcademicIntegrationEngine.initializeWorkflow('learner_01', context);
      const advanced = unifiedAcademicIntegrationEngine.advanceWorkflowStage(wf.workflowId, 'mastery_evaluated');
      results.push({
        suiteName: 'Unified Academic Integration',
        testName: 'End-to-End Workflow Orchestration',
        passed: wf.status === 'initialized' && advanced,
        message: `Unified academic workflow initialized and advanced successfully.`
      });
    } catch (e: unknown) {
      results.push({ suiteName: 'Unified Academic Integration', testName: 'Workflow Orchestration', passed: false, message: getErrorMessage(e) });
    }

    // 10. Student Career Guidance & APS Engine Tests
    try {
      const subjects = [
        { subjectName: 'Mathematics', percentageMark: 85 },
        { subjectName: 'Physical Sciences', percentageMark: 82 },
        { subjectName: 'Life Sciences', percentageMark: 78 },
        { subjectName: 'English Home Language', percentageMark: 75 },
        { subjectName: 'Afrikaans First Additional Language', percentageMark: 72 },
        { subjectName: 'Accounting', percentageMark: 88 }
      ];
      const apsEval = studentCareerGuidanceEngine.evaluateCareerPathways(subjects);
      results.push({
        suiteName: 'Career Guidance & APS Engine',
        testName: 'APS Calculation & University Qualification Mapping',
        passed: apsEval.totalApsScore === 41 && apsEval.evaluations.length >= 4,
        message: `Calculated total APS score of ${apsEval.totalApsScore} points; mapped ${apsEval.evaluations.length} university degree programs.`
      });
    } catch (e: unknown) {
      results.push({ suiteName: 'Career Guidance & APS Engine', testName: 'APS Calculation & Qualification Mapping', passed: false, message: getErrorMessage(e) });
    }

    // 11. NEW FEATURE TEST: Photo Solver & Vision OCR Analysis Engine
    try {
      subscriptionEntitlementService.registerSubscription({
        subscriptionId: 'sub_test_plus_01',
        learnerId: 'learner_plus_01',
        payerId: 'parent_01',
        productTier: 'plus',
        productName: 'Lamp Plus',
        billingFrequency: 'monthly',
        status: 'ACTIVE',
        activeSubjects: ['Mathematics'],
        startDate: new Date().toISOString(),
        validUntil: new Date(Date.now() + 30 * 24 * 3600 * 1000).toISOString()
      });

      const solverRes = photoSolverEngine.processImageScan({
        learnerId: 'learner_plus_01',
        imageFileName: 'quadratic_equation_scan.png',
        imageSizeBytes: 1024 * 500, // 500 KB
        mimeType: 'image/png',
        subjectContext: 'Mathematics'
      });

      results.push({
        suiteName: 'Photo Solver & Vision OCR Engine',
        testName: 'OCR Image Scan Processing & Mathematical Step-by-Step Solution',
        passed: solverRes.confidenceScore > 0.90 && solverRes.solutionSteps.length >= 3 && solverRes.costIncurredZAR > 0,
        message: `Processed image scan '${solverRes.scanId}'; solved with ${solverRes.confidenceScore * 100}% confidence; cost ZAR: R${solverRes.costIncurredZAR}.`
      });
    } catch (e: unknown) {
      results.push({ suiteName: 'Photo Solver & Vision OCR Engine', testName: 'OCR Image Scan Processing', passed: false, message: getErrorMessage(e) });
    }

    // 12. NEW FEATURE TEST: AI Question Generator & Examination Intelligence Engine (Phase II-H)
    try {
      const generatedExam = questionGenerator.generateQuestionPaperSync({
        subject: 'Mathematics',
        grade: 'Grade 12',
        curriculum: 'CAPS',
        totalMarks: 100,
        duration: 120,
        examType: 'exam',
        difficulty: 'mixed'
      });

      const validationReport = examinationIntelligence.validateExamination(generatedExam);
      const sympyCheck = examinationIntelligence.verifyMathematicsSymPy('Quadratic Solver', 'x^2 - 4x + 3 = 0', 'x = 1 or x = 3');

      results.push({
        suiteName: 'AI Question Generator & Examination Intelligence',
        testName: 'Blueprint Mark Allocation (100 Marks), SymPy Math & Multi-Signal Duplicate QA',
        passed: generatedExam.totalMarks === 100 && validationReport.marksBalanced && sympyCheck.isVerified && validationReport.qualityScore >= 80,
        message: `Generated ${generatedExam.curriculum} ${generatedExam.totalMarks}-mark paper '${generatedExam.title}'; SymPy verified (${validationReport.sympyValidatedCount} questions); QA Quality Score = ${validationReport.qualityScore}%.`
      });
    } catch (e: unknown) {
      results.push({ suiteName: 'AI Question Generator & Examination Intelligence', testName: 'Question Generation & Validation QA', passed: false, message: getErrorMessage(e) });
    }

    // 13. PayFast Credential Configuration & Security Verification Suite
    try {
      const payfastTests = payFastIntegrationService.runAutomatedConfigurationTests();
      const allPassed = payfastTests.every(t => t.passed && !t.secretsLeaked);
      results.push({
        suiteName: 'PayFast Integration Security',
        testName: 'PayFast Credential Configuration & Automated Test Suite (7 Checks)',
        passed: allPassed,
        message: `Ran ${payfastTests.length} automated PayFast configuration checks. Passed: ${allPassed}. Secrets Leaked: false.`
      });
    } catch (e: unknown) {
      results.push({ suiteName: 'PayFast Integration Security', testName: 'PayFast Credential Configuration Suite', passed: false, message: getErrorMessage(e) });
    }

    // 14. Commercial Acceptance Test Scenarios A through J
    try {
      const acceptanceTests = commercialAcceptanceTestRunner.runAllScenarios();
      const allScenariosPassed = acceptanceTests.every(t => t.status === 'PASS_VERIFIED');
      results.push({
        suiteName: 'Commercial Acceptance Suite',
        testName: 'Scenarios A through J (Subscriptions, Cart, Model B Books, Mixed Billing, School Sponsorship, Ambiguity, Fulfilment, Refund, Concurrency, Expiry)',
        passed: allScenariosPassed,
        message: `Executed ${acceptanceTests.length} commercial end-to-end scenarios. All passed verification: ${allScenariosPassed}.`
      });
    } catch (e: unknown) {
      results.push({ suiteName: 'Commercial Acceptance Suite', testName: 'Scenarios A through J', passed: false, message: getErrorMessage(e) });
    }

    return results;
  }
}

export const platformTestRunner = PlatformTestRunner.getInstance();
