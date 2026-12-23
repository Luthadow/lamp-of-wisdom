// Lamp of Wisdom™ — AI Teaching & Learning Material Intelligence Engine

import { GlobalAcademicContext } from './globalCurriculumIntegrationEngine';
import { aiCostEngine } from './aiCostEngine';

export type MaterialType =
  | 'LESSON_PLAN'
  | 'TEACHING_GUIDE'
  | 'STUDY_NOTES'
  | 'PRESENTATION_SLIDES'
  | 'WORKSHEET'
  | 'PRACTICE_EXERCISE'
  | 'FORMATIVE_ASSESSMENT'
  | 'FLASHCARDS'
  | 'HOMEWORK';

export type MaterialApprovalStatus =
  | 'DRAFT'
  | 'GENERATING'
  | 'VALIDATING'
  | 'NEEDS_REVISION'
  | 'APPROVED'
  | 'PUBLISHED'
  | 'ARCHIVED';

export interface TeachingMaterialItem {
  materialId: string;
  title: string;
  materialType: MaterialType;
  academicContext: GlobalAcademicContext;
  content: string;
  slidesOrPages?: string[];
  status: MaterialApprovalStatus;
  version: string;
  authorTutorId: string;
  targetClassIds: string[];
  createdAt: string;
  updatedAt: string;
}

export class TeachingMaterialService {
  private static instance: TeachingMaterialService;
  private materials: Map<string, TeachingMaterialItem> = new Map();

  static getInstance(): TeachingMaterialService {
    if (!TeachingMaterialService.instance) {
      TeachingMaterialService.instance = new TeachingMaterialService();
    }
    return TeachingMaterialService.instance;
  }

  /**
   * Generates a curriculum-aligned teaching material package with AI assistance and cost attribution
   */
  generateMaterialPackage(
    title: string,
    materialType: MaterialType,
    context: GlobalAcademicContext,
    tutorId: string,
    learnerIdForCostTracking: string = 'tutor_system'
  ): TeachingMaterialItem {
    const materialId = `mat_${Date.now()}_${Math.random().toString(36).substr(2, 5)}`;

    // Track AI generation usage via central cost engine
    aiCostEngine.recordUsage({
      requestId: `material_${materialId}`,
      learnerId: learnerIdForCostTracking,
      serviceType: 'STUDY_RESOURCES',
      provider: 'OpenAI',
      modelId: 'gpt-4o',
      inputTokens: 1500,
      outputTokens: 2500,
      success: true,
      timestamp: new Date().toISOString()
    });

    const material: TeachingMaterialItem = {
      materialId,
      title,
      materialType,
      academicContext: context,
      content: `AI-Generated Educational Material for ${title} (${context.subject} - ${context.gradeOrLevel})`,
      slidesOrPages: [
        `Slide 1: Introduction to ${context.topic}`,
        `Slide 2: Core Learning Objectives (${context.learningOutcomeDescription})`,
        `Slide 3: Worked Examples & Guided Demonstrations`,
        `Slide 4: Formative Practice & Check for Understanding`
      ],
      status: 'DRAFT',
      version: '1.0.0',
      authorTutorId: tutorId,
      targetClassIds: [],
      createdAt: new Date().toISOString(),
      updatedAt: new Date().toISOString()
    };

    this.materials.set(materialId, material);
    return material;
  }

  /**
   * Tutor approves material for learner publication
   */
  approveMaterial(materialId: string, tutorId: string): boolean {
    const material = this.materials.get(materialId);
    if (material && material.authorTutorId === tutorId) {
      material.status = 'APPROVED';
      material.updatedAt = new Date().toISOString();
      return true;
    }
    return false;
  }

  /**
   * Publishes approved material to target classes
   */
  publishMaterialToClasses(materialId: string, targetClassIds: string[]): boolean {
    const material = this.materials.get(materialId);
    if (material && material.status === 'APPROVED') {
      material.status = 'PUBLISHED';
      material.targetClassIds = targetClassIds;
      material.updatedAt = new Date().toISOString();
      return true;
    }
    return false;
  }

  getMaterial(materialId: string): TeachingMaterialItem | undefined {
    return this.materials.get(materialId);
  }
}

export const teachingMaterialService = TeachingMaterialService.getInstance();
