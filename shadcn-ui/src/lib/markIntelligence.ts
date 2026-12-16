// Nkanyezi Lamp Examination Intelligence™ - Mark Intelligence Engine (Part 4)

export interface MarkAllocationRule {
  questionType: string;
  subject: string;
  steps: {
    stepName: string;
    recommendedMarks: number;
    description: string;
  }[];
}

export class MarkIntelligenceEngine {
  private static instance: MarkIntelligenceEngine;

  static getInstance(): MarkIntelligenceEngine {
    if (!MarkIntelligenceEngine.instance) {
      MarkIntelligenceEngine.instance = new MarkIntelligenceEngine();
    }
    return MarkIntelligenceEngine.instance;
  }

  /**
   * Evaluates and validates subject-specific mark allocation
   */
  allocateMarks(subject: string, questionType: string, complexityScore: number): number {
    switch (subject.toLowerCase()) {
      case 'mathematics':
        if (questionType === 'calculation') return Math.max(3, Math.round(complexityScore * 4));
        if (questionType === 'multiple_choice') return 1;
        return 4;
      case 'physical sciences':
      case 'life sciences':
        if (questionType === 'essay') return 10;
        if (questionType === 'calculation') return 4;
        return 2;
      case 'languages':
        if (questionType === 'essay') return 25;
        if (questionType === 'comprehension') return 2;
        return 1;
      default:
        return 3;
    }
  }

  generateMarkingRubric(subject: string, questionTitle: string, totalMarks: number): string[] {
    const rubric: string[] = [];
    if (subject.toLowerCase().includes('math')) {
      rubric.push('• Method / Formula identification (1 mark)');
      rubric.push('• Correct substitution of values (1 mark)');
      if (totalMarks > 3) rubric.push(`• Intermediate calculation steps (${totalMarks - 3} marks)`);
      rubric.push('• Final correct answer with proper units (1 mark)');
    } else {
      rubric.push(`• Identification of key scientific/historical concept (1 mark)`);
      rubric.push(`• Explanation and supporting evidence (${Math.max(1, totalMarks - 2)} marks)`);
      rubric.push(`• Conclusion or synthesis (1 mark)`);
    }
    return rubric;
  }
}

export const markIntelligence = MarkIntelligenceEngine.getInstance();
