// Lamp of Wisdom™ — Student Career Guidance & APS (Admission Point Score) Calculator Engine (Phase II-E.1 Corrected)

export type QualificationFramework = 'NSC' | 'IEB';
export type MathType = 'MATHEMATICS' | 'MATHEMATICAL_LITERACY';
export type LanguageType = 'HOME_LANGUAGE' | 'FIRST_ADDITIONAL_LANGUAGE';

export interface SubjectMarkInput {
  subjectName: string;
  percentageMark: number;
  isLifeOrientation?: boolean;
  mathType?: MathType;
  languageType?: LanguageType;
  gradeLevel?: 'HG' | 'SG';
}

export type AdmissionEvaluationOutcome =
  | 'MEETS_REQUIREMENTS'
  | 'DOES_NOT_MEET_REQUIREMENTS'
  | 'PREREQUISITE_FAILURE'
  | 'PENDING_RESULTS'
  | 'UNVERIFIED';

export interface UniversityProgrammeRequirement {
  programmeId: string;
  universityName: string;
  facultyName: string;
  programName: string;
  minApsRequired: number;
  requiredSubjects: Array<{ subjectName: string; minLevel: number; mathTypeRequired?: MathType }>;
  disclaimerNote: string;
  verificationStatus: 'VERIFIED' | 'UNVERIFIED';
}

export interface DetailedProgrammeEvaluationResult {
  programme: UniversityProgrammeRequirement;
  outcome: AdmissionEvaluationOutcome;
  calculatedAps: number;
  requiredAps: number;
  apsDifference: number;
  failedPrerequisites: string[];
  explanation: string;
}

export interface ApsCalculationResult {
  totalApsScore: number;
  framework: QualificationFramework;
  evaluations: DetailedProgrammeEvaluationResult[];
  recommendedCareerPathways: string[];
  disclaimer: string;
  calculatedAt: string;
}

export class StudentCareerGuidanceEngine {
  private static instance: StudentCareerGuidanceEngine;

  static getInstance(): StudentCareerGuidanceEngine {
    if (!StudentCareerGuidanceEngine.instance) {
      StudentCareerGuidanceEngine.instance = new StudentCareerGuidanceEngine();
    }
    return StudentCareerGuidanceEngine.instance;
  }

  /**
   * Converts percentage mark (0-100%) to NSC / IEB Achievement Level (1-7) or Senior Certificate (HG/SG) points with boundary validation
   */
  calculateApsLevel(percentageMark: number, isLifeOrientation: boolean = false, gradeLevel?: 'HG' | 'SG'): number {
    // Validate boundary limits between 0 and 100
    if (percentageMark < 0 || percentageMark > 100 || isNaN(percentageMark)) {
      throw new Error(`Invalid percentage mark '${percentageMark}'. Marks must be between 0% and 100%.`);
    }

    if (isLifeOrientation) {
      // Life Orientation capped at 1 point in NSC standard calculation (or 0 if < 80%)
      return percentageMark >= 80 ? 1 : 0;
    }

    // Standard Grade (SG) Senior Certificate conversion scale (A=5, B=4, C=3, D=2, E=1, F=0)
    if (gradeLevel === 'SG') {
      if (percentageMark >= 80) return 5; // SG A
      if (percentageMark >= 70) return 4; // SG B
      if (percentageMark >= 60) return 3; // SG C
      if (percentageMark >= 50) return 2; // SG D
      if (percentageMark >= 40) return 1; // SG E
      return 0; // SG <40%
    }

    // Higher Grade (HG) / Standard NSC Level (1-7)
    if (percentageMark >= 80) return 7; // Level 7 (80-100%)
    if (percentageMark >= 70) return 6; // Level 6 (70-79%)
    if (percentageMark >= 60) return 5; // Level 5 (60-69%)
    if (percentageMark >= 50) return 4; // Level 4 (50-59%)
    if (percentageMark >= 40) return 3; // Level 3 (40-49%)
    if (percentageMark >= 30) return 2; // Level 2 (30-39%)
    return 1; // Level 1 (0-29%)
  }

  /**
   * Evaluates APS score across top 6 non-LO subjects and maps university degree entrance requirements
   */
  evaluateCareerPathways(subjectInputs: SubjectMarkInput[], framework: QualificationFramework = 'NSC'): ApsCalculationResult {
    // Validate inputs
    subjectInputs.forEach(s => {
      this.calculateApsLevel(s.percentageMark, s.isLifeOrientation, s.gradeLevel);
    });

    // Filter out Life Orientation from top 6 subject calculation
    const nonLoSubjects = subjectInputs.filter(s => !s.isLifeOrientation);
    const sortedSubjects = [...nonLoSubjects].sort((a, b) =>
      this.calculateApsLevel(b.percentageMark, false, b.gradeLevel) - this.calculateApsLevel(a.percentageMark, false, a.gradeLevel)
    );

    const top6 = sortedSubjects.slice(0, 6);
    let totalAps = 0;
    top6.forEach(s => {
      totalAps += this.calculateApsLevel(s.percentageMark, false, s.gradeLevel);
    });

    const universityCatalog: UniversityProgrammeRequirement[] = [
      {
        programmeId: 'wits_eng_01',
        universityName: 'University of the Witwatersrand (Wits)',
        facultyName: 'Faculty of Engineering & the Built Environment',
        programName: 'BSc Electrical / Mechanical Engineering',
        minApsRequired: 36,
        requiredSubjects: [
          { subjectName: 'Mathematics', minLevel: 6, mathTypeRequired: 'MATHEMATICS' },
          { subjectName: 'Physical Sciences', minLevel: 6 }
        ],
        disclaimerNote: 'Wits Engineering requires Pure Mathematics Level 6+ (70%+). Math Literacy is not accepted.',
        verificationStatus: 'VERIFIED'
      },
      {
        programmeId: 'uct_med_01',
        universityName: 'University of Cape Town (UCT)',
        facultyName: 'Faculty of Health Sciences',
        programName: 'MBChB Medicine & Surgery',
        minApsRequired: 38,
        requiredSubjects: [
          { subjectName: 'Mathematics', minLevel: 6, mathTypeRequired: 'MATHEMATICS' },
          { subjectName: 'Physical Sciences', minLevel: 6 },
          { subjectName: 'Life Sciences', minLevel: 6 }
        ],
        disclaimerNote: 'UCT Medicine requires Level 6+ in Pure Math, Physical Sciences, and Life Sciences plus NBTs.',
        verificationStatus: 'VERIFIED'
      },
      {
        programmeId: 'up_acc_01',
        universityName: 'University of Pretoria (UP)',
        facultyName: 'Faculty of Economic & Management Sciences',
        programName: 'BCom Accounting Sciences',
        minApsRequired: 34,
        requiredSubjects: [
          { subjectName: 'Mathematics', minLevel: 5, mathTypeRequired: 'MATHEMATICS' },
          { subjectName: 'English Home Language', minLevel: 5 }
        ],
        disclaimerNote: 'UP BCom Accounting requires Pure Mathematics Level 5+ (60%+).',
        verificationStatus: 'VERIFIED'
      },
      {
        programmeId: 'su_cs_01',
        universityName: 'Stellenbosch University (SU)',
        facultyName: 'Faculty of Science',
        programName: 'BSc Computer Science & Data Science',
        minApsRequired: 32,
        requiredSubjects: [
          { subjectName: 'Mathematics', minLevel: 6, mathTypeRequired: 'MATHEMATICS' }
        ],
        disclaimerNote: 'Stellenbosch CS requires Pure Mathematics Level 6+ (70%+).',
        verificationStatus: 'VERIFIED'
      }
    ];

    const evaluations: DetailedProgrammeEvaluationResult[] = universityCatalog.map(prog => {
      const failedPrereqs: string[] = [];

      const apsDiff = totalAps - prog.minApsRequired;
      const meetsAps = totalAps >= prog.minApsRequired;

      prog.requiredSubjects.forEach(req => {
        const matchingSubject = subjectInputs.find(s => s.subjectName.toLowerCase() === req.subjectName.toLowerCase());
        if (!matchingSubject) {
          failedPrereqs.push(`Missing required subject: ${req.subjectName}`);
        } else {
          const level = this.calculateApsLevel(matchingSubject.percentageMark, matchingSubject.isLifeOrientation, matchingSubject.gradeLevel);
          if (level < req.minLevel) {
            failedPrereqs.push(`${req.subjectName} Level ${level} achieved (Level ${req.minLevel} required)`);
          }
          if (req.mathTypeRequired === 'MATHEMATICS' && matchingSubject.mathType === 'MATHEMATICAL_LITERACY') {
            failedPrereqs.push(`${req.subjectName} requires Pure Mathematics (Mathematical Literacy provided)`);
          }
        }
      });

      let outcome: AdmissionEvaluationOutcome = 'MEETS_REQUIREMENTS';
      let explanation = `Your APS score of ${totalAps} meets the minimum requirement of ${prog.minApsRequired} points for ${prog.programName}.`;

      if (failedPrereqs.length > 0 && !meetsAps) {
        outcome = 'DOES_NOT_MEET_REQUIREMENTS';
        explanation = `APS score ${totalAps} is below the required ${prog.minApsRequired} points. Subject prerequisites also not met: ${failedPrereqs.join('; ')}.`;
      } else if (failedPrereqs.length > 0) {
        outcome = 'PREREQUISITE_FAILURE';
        explanation = `APS score ${totalAps} meets the ${prog.minApsRequired} points target, but specific subject prerequisites failed: ${failedPrereqs.join('; ')}.`;
      } else if (!meetsAps) {
        outcome = 'DOES_NOT_MEET_REQUIREMENTS';
        explanation = `APS score ${totalAps} is ${Math.abs(apsDiff)} points below the required ${prog.minApsRequired} points.`;
      }

      return {
        programme: prog,
        outcome,
        calculatedAps: totalAps,
        requiredAps: prog.minApsRequired,
        apsDifference: apsDiff,
        failedPrerequisites: failedPrereqs,
        explanation
      };
    });

    const recommendedCareerPathways: string[] = [];
    if (totalAps >= 35) {
      recommendedCareerPathways.push('Engineering & Technology', 'Medicine & Health Sciences', 'Computer Science & Software Architecture');
    } else if (totalAps >= 30) {
      recommendedCareerPathways.push('Financial Accounting & Actuarial Science', 'Biological & Physical Sciences', 'Information Technology');
    } else {
      recommendedCareerPathways.push('Humanities & Social Sciences', 'Diploma & Accredited Vocational Pathways');
    }

    return {
      totalApsScore: totalAps,
      framework,
      evaluations,
      recommendedCareerPathways,
      disclaimer: 'Official university admission decisions belong exclusively to the respective institutions upon final NSC/IEB exam verification.',
      calculatedAt: new Date().toISOString()
    };
  }
}

export const studentCareerGuidanceEngine = StudentCareerGuidanceEngine.getInstance();
