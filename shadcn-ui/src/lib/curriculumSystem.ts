// Comprehensive Global Curriculum System for Lamp Of Wisdom

export type CurriculumSearchResult =
  | { type: 'curriculum'; item: CurriculumStandard; relevance: number }
  | { type: 'subject'; item: Subject; relevance: number }
  | { type: 'module'; item: Module; relevance: number }
  | { type: 'topic'; item: Topic; relevance: number };
export interface CurriculumStandard {
  id: string;
  name: string;
  country: string;
  description: string;
  grades: Grade[];
  subjects: Subject[];
  assessmentTypes: AssessmentType[];
}

export interface Grade {
  id: string;
  level: string;
  ageRange: string;
  description: string;
  subjects: string[];
  coreRequirements: string[];
  electiveOptions: string[];
}

export interface Subject {
  id: string;
  name: string;
  code: string;
  description: string;
  category: 'core' | 'elective' | 'specialization';
  modules: Module[];
  prerequisites: string[];
  assessmentWeighting: AssessmentWeighting[];
  language: string;
}

export interface Module {
  id: string;
  title: string;
  description: string;
  duration: number; // in weeks
  topics: Topic[];
  learningOutcomes: string[];
  assessments: Assessment[];
  resources: Resource[];
  difficulty: 'foundation' | 'intermediate' | 'advanced';
}

export interface Topic {
  id: string;
  title: string;
  description: string;
  content: TopicContent[];
  objectives: string[];
  keywords: string[];
  estimatedHours: number;
  prerequisites: string[];
  activities: Activity[];
}

export interface TopicContent {
  type: 'text' | 'video' | 'interactive' | 'simulation' | 'example' | 'exercise';
  title: string;
  content: string;
  metadata: Record<string, unknown>;
  difficulty: 'basic' | 'intermediate' | 'advanced';
}

export interface Activity {
  id: string;
  type: 'reading' | 'exercise' | 'project' | 'discussion' | 'experiment' | 'presentation';
  title: string;
  description: string;
  instructions: string[];
  estimatedTime: number;
  resources: string[];
  rubric?: AssessmentRubric;
}

export interface Assessment {
  id: string;
  type: AssessmentType;
  title: string;
  description: string;
  weight: number;
  duration: number;
  totalMarks: number;
  passingGrade: number;
  rubric: AssessmentRubric;
}

export interface AssessmentType {
  id: string;
  name: string;
  description: string;
  format: 'written' | 'oral' | 'practical' | 'project' | 'portfolio';
  gradingScale: GradingScale;
}

export interface GradingScale {
  type: 'percentage' | 'letter' | 'points' | 'levels';
  ranges: Array<{
    min: number;
    max: number;
    grade: string;
    description: string;
  }>;
}

export interface AssessmentRubric {
  criteria: Array<{
    name: string;
    description: string;
    levels: Array<{
      score: number;
      description: string;
      indicators: string[];
    }>;
  }>;
}

export interface AssessmentWeighting {
  type: string;
  weight: number;
  description: string;
}

export interface Resource {
  id: string;
  type: 'textbook' | 'article' | 'video' | 'website' | 'software' | 'dataset' | 'simulation';
  title: string;
  description: string;
  url?: string;
  author: string;
  publishedDate: string;
  language: string;
  accessLevel: 'free' | 'premium' | 'institutional';
  tags: string[];
}

export interface LearningPath {
  id: string;
  title: string;
  description: string;
  curriculum: string;
  grade: string;
  subject: string;
  estimatedDuration: number; // in weeks
  difficulty: 'beginner' | 'intermediate' | 'advanced';
  prerequisites: string[];
  modules: string[];
  assessments: string[];
  certification?: Certification;
}

export interface Certification {
  id: string;
  name: string;
  description: string;
  issuer: string;
  validityPeriod: number; // in months
  requirements: string[];
  credentialUrl?: string;
}

export class CurriculumSystem {
  private static instance: CurriculumSystem;
  private curricula: Map<string, CurriculumStandard> = new Map();
  private learningPaths: Map<string, LearningPath> = new Map();

  static getInstance(): CurriculumSystem {
    if (!CurriculumSystem.instance) {
      CurriculumSystem.instance = new CurriculumSystem();
    }
    return CurriculumSystem.instance;
  }

  constructor() {
    this.initializeCurricula();
  }

  private initializeCurricula(): void {
    // South African CAPS Curriculum
    this.createSouthAfricanCAPS();
    
    // International Curricula
    this.createCambridgeIGCSE();
    this.createIBProgramme();
    this.createAPCurriculum();
    
    // University Level
    this.createUniversityCurricula();
    
    // Professional Certifications
    this.createProfessionalCertifications();
  }

  private createSouthAfricanCAPS(): void {
    const southAfricanGrades: Grade[] = [
      {
        id: 'grade_r',
        level: 'Grade R',
        ageRange: '5-6 years',
        description: 'Foundation Phase - Reception Year',
        subjects: ['Home Language', 'First Additional Language', 'Mathematics', 'Life Skills'],
        coreRequirements: ['Literacy', 'Numeracy', 'Social Skills'],
        electiveOptions: []
      },
      // Grades 1-3: Foundation Phase
      ...Array.from({ length: 3 }, (_, i) => ({
        id: `grade_${i + 1}`,
        level: `Grade ${i + 1}`,
        ageRange: `${6 + i}-${7 + i} years`,
        description: 'Foundation Phase',
        subjects: ['Home Language', 'First Additional Language', 'Mathematics', 'Life Skills'],
        coreRequirements: ['Literacy', 'Numeracy', 'Life Skills'],
        electiveOptions: []
      })),
      // Grades 4-6: Intermediate Phase
      ...Array.from({ length: 3 }, (_, i) => ({
        id: `grade_${i + 4}`,
        level: `Grade ${i + 4}`,
        ageRange: `${9 + i}-${10 + i} years`,
        description: 'Intermediate Phase',
        subjects: ['Home Language', 'First Additional Language', 'Mathematics', 'Natural Sciences and Technology', 'Social Sciences', 'Life Skills'],
        coreRequirements: ['Languages', 'Mathematics', 'Natural Sciences', 'Social Sciences'],
        electiveOptions: ['Arts and Culture', 'Economic and Management Sciences']
      })),
      // Grades 7-9: Senior Phase
      ...Array.from({ length: 3 }, (_, i) => ({
        id: `grade_${i + 7}`,
        level: `Grade ${i + 7}`,
        ageRange: `${12 + i}-${13 + i} years`,
        description: 'Senior Phase',
        subjects: ['Home Language', 'First Additional Language', 'Mathematics', 'Natural Sciences', 'Social Sciences', 'Technology', 'Economic and Management Sciences', 'Life Orientation', 'Arts and Culture'],
        coreRequirements: ['Languages', 'Mathematics', 'Natural Sciences', 'Social Sciences', 'Life Orientation'],
        electiveOptions: ['Technology', 'Economic and Management Sciences', 'Arts and Culture']
      })),
      // Grades 10-12: Further Education and Training (FET) Phase
      ...Array.from({ length: 3 }, (_, i) => ({
        id: `grade_${i + 10}`,
        level: `Grade ${i + 10}`,
        ageRange: `${15 + i}-${16 + i} years`,
        description: 'Further Education and Training Phase',
        subjects: ['Home Language', 'First Additional Language', 'Mathematics/Mathematical Literacy', 'Life Orientation'],
        coreRequirements: ['Languages', 'Mathematics/Mathematical Literacy', 'Life Orientation'],
        electiveOptions: [
          'Physical Sciences', 'Life Sciences', 'Geography', 'History',
          'Accounting', 'Business Studies', 'Economics', 'Tourism',
          'Information Technology', 'Computer Applications Technology',
          'Engineering Graphics and Design', 'Civil Technology',
          'Electrical Technology', 'Mechanical Technology',
          'Visual Arts', 'Dramatic Arts', 'Music', 'Dance Studies',
          'Design', 'Consumer Studies', 'Hospitality Studies',
          'Agricultural Sciences', 'Agricultural Management Practices',
          'Agricultural Technology', 'Religion Studies'
        ]
      }))
    ];

    const southAfricanSubjects = this.createSouthAfricanSubjects();

    const southAfricanCAPS: CurriculumStandard = {
      id: 'sa_caps',
      name: 'South African Curriculum and Assessment Policy Statement (CAPS)',
      country: 'South Africa',
      description: 'The national curriculum for South African schools from Grade R to Grade 12',
      grades: southAfricanGrades,
      subjects: southAfricanSubjects,
      assessmentTypes: this.createSouthAfricanAssessmentTypes()
    };

    this.curricula.set('sa_caps', southAfricanCAPS);
  }

  private createSouthAfricanSubjects(): Subject[] {
    const subjects: Subject[] = [
      // Languages (All 11 Official Languages)
      {
        id: 'english_hl',
        name: 'English Home Language',
        code: 'ENG_HL',
        description: 'English as a home language with focus on literature, language skills, and communication',
        category: 'core',
        modules: this.createLanguageModules('English', 'home'),
        prerequisites: [],
        assessmentWeighting: [
          { type: 'Oral', weight: 25, description: 'Speaking and listening skills' },
          { type: 'Written', weight: 75, description: 'Reading, writing, and language use' }
        ],
        language: 'English'
      },
      {
        id: 'english_fal',
        name: 'English First Additional Language',
        code: 'ENG_FAL',
        description: 'English as a first additional language',
        category: 'core',
        modules: this.createLanguageModules('English', 'additional'),
        prerequisites: [],
        assessmentWeighting: [
          { type: 'Oral', weight: 25, description: 'Speaking and listening skills' },
          { type: 'Written', weight: 75, description: 'Reading, writing, and language use' }
        ],
        language: 'English'
      },
      {
        id: 'afrikaans_hl',
        name: 'Afrikaans Huistaal',
        code: 'AFR_HL',
        description: 'Afrikaans as a home language',
        category: 'core',
        modules: this.createLanguageModules('Afrikaans', 'home'),
        prerequisites: [],
        assessmentWeighting: [
          { type: 'Mondeling', weight: 25, description: 'Praat- en luistervaardighede' },
          { type: 'Geskrewe', weight: 75, description: 'Lees, skryf en taalgebruik' }
        ],
        language: 'Afrikaans'
      },
      {
        id: 'isizulu_hl',
        name: 'IsiZulu Ulimi Lwasekhaya',
        code: 'ZUL_HL',
        description: 'IsiZulu as a home language',
        category: 'core',
        modules: this.createLanguageModules('IsiZulu', 'home'),
        prerequisites: [],
        assessmentWeighting: [
          { type: 'Ukukhuluma', weight: 25, description: 'Amakhono okukhuluma nokulalela' },
          { type: 'Okubhaliwe', weight: 75, description: 'Ukufunda, ukubhala nokusetshenziswa kolimi' }
        ],
        language: 'IsiZulu'
      },
      // Add other SA languages...

      // Mathematics
      {
        id: 'mathematics',
        name: 'Mathematics',
        code: 'MATH',
        description: 'Pure mathematics covering algebra, geometry, trigonometry, calculus, and statistics',
        category: 'core',
        modules: this.createMathematicsModules(),
        prerequisites: [],
        assessmentWeighting: [
          { type: 'Examination', weight: 100, description: 'Written examination papers' }
        ],
        language: 'English'
      },
      {
        id: 'mathematical_literacy',
        name: 'Mathematical Literacy',
        code: 'MATH_LIT',
        description: 'Applied mathematics for everyday life and work situations',
        category: 'core',
        modules: this.createMathematicalLiteracyModules(),
        prerequisites: [],
        assessmentWeighting: [
          { type: 'Examination', weight: 75, description: 'Written examination papers' },
          { type: 'Assessment', weight: 25, description: 'School-based assessment' }
        ],
        language: 'English'
      },

      // Sciences
      {
        id: 'physical_sciences',
        name: 'Physical Sciences',
        code: 'PHYS_SCI',
        description: 'Physics and Chemistry combined',
        category: 'elective',
        modules: this.createPhysicalSciencesModules(),
        prerequisites: ['mathematics'],
        assessmentWeighting: [
          { type: 'Examination', weight: 75, description: 'Written examination papers' },
          { type: 'Practical', weight: 25, description: 'Practical assessment tasks' }
        ],
        language: 'English'
      },
      {
        id: 'life_sciences',
        name: 'Life Sciences',
        code: 'LIFE_SCI',
        description: 'Biology and related life sciences',
        category: 'elective',
        modules: this.createLifeSciencesModules(),
        prerequisites: [],
        assessmentWeighting: [
          { type: 'Examination', weight: 75, description: 'Written examination papers' },
          { type: 'Practical', weight: 25, description: 'Practical assessment tasks' }
        ],
        language: 'English'
      },

      // Social Sciences
      {
        id: 'history',
        name: 'History',
        code: 'HIST',
        description: 'South African and world history',
        category: 'elective',
        modules: this.createHistoryModules(),
        prerequisites: [],
        assessmentWeighting: [
          { type: 'Examination', weight: 75, description: 'Written examination papers' },
          { type: 'Assessment', weight: 25, description: 'School-based assessment' }
        ],
        language: 'English'
      },
      {
        id: 'geography',
        name: 'Geography',
        code: 'GEOG',
        description: 'Physical and human geography',
        category: 'elective',
        modules: this.createGeographyModules(),
        prerequisites: [],
        assessmentWeighting: [
          { type: 'Examination', weight: 75, description: 'Written examination papers' },
          { type: 'Assessment', weight: 25, description: 'School-based assessment' }
        ],
        language: 'English'
      },

      // Commercial Subjects
      {
        id: 'accounting',
        name: 'Accounting',
        code: 'ACC',
        description: 'Financial and management accounting principles',
        category: 'elective',
        modules: this.createAccountingModules(),
        prerequisites: [],
        assessmentWeighting: [
          { type: 'Examination', weight: 75, description: 'Written examination papers' },
          { type: 'Assessment', weight: 25, description: 'School-based assessment' }
        ],
        language: 'English'
      },
      {
        id: 'business_studies',
        name: 'Business Studies',
        code: 'BUS_STUD',
        description: 'Business management, entrepreneurship, and economics',
        category: 'elective',
        modules: this.createBusinessStudiesModules(),
        prerequisites: [],
        assessmentWeighting: [
          { type: 'Examination', weight: 75, description: 'Written examination papers' },
          { type: 'Assessment', weight: 25, description: 'School-based assessment' }
        ],
        language: 'English'
      },
      {
        id: 'economics',
        name: 'Economics',
        code: 'ECON',
        description: 'Microeconomics and macroeconomics principles',
        category: 'elective',
        modules: this.createEconomicsModules(),
        prerequisites: [],
        assessmentWeighting: [
          { type: 'Examination', weight: 75, description: 'Written examination papers' },
          { type: 'Assessment', weight: 25, description: 'School-based assessment' }
        ],
        language: 'English'
      },

      // Technology
      {
        id: 'information_technology',
        name: 'Information Technology',
        code: 'IT',
        description: 'Computer systems, programming, and digital solutions',
        category: 'elective',
        modules: this.createITModules(),
        prerequisites: [],
        assessmentWeighting: [
          { type: 'Examination', weight: 50, description: 'Written examination' },
          { type: 'Practical', weight: 50, description: 'Practical assessment tasks' }
        ],
        language: 'English'
      },
      {
        id: 'computer_applications_technology',
        name: 'Computer Applications Technology',
        code: 'CAT',
        description: 'Computer applications and digital literacy',
        category: 'elective',
        modules: this.createCATModules(),
        prerequisites: [],
        assessmentWeighting: [
          { type: 'Examination', weight: 40, description: 'Written examination' },
          { type: 'Practical', weight: 60, description: 'Practical assessment tasks' }
        ],
        language: 'English'
      },

      // Life Orientation (Compulsory)
      {
        id: 'life_orientation',
        name: 'Life Orientation',
        code: 'LO',
        description: 'Personal development, citizenship, and life skills',
        category: 'core',
        modules: this.createLifeOrientationModules(),
        prerequisites: [],
        assessmentWeighting: [
          { type: 'Assessment', weight: 100, description: 'Continuous assessment' }
        ],
        language: 'English'
      }
    ];

    return subjects;
  }

  private createLanguageModules(language: string, level: 'home' | 'additional'): Module[] {
    return [
      {
        id: `${language.toLowerCase()}_listening_speaking`,
        title: 'Listening and Speaking',
        description: 'Develop oral communication skills',
        duration: 10,
        topics: [
          {
            id: 'oral_communication',
            title: 'Oral Communication',
            description: 'Speaking and listening skills development',
            content: [],
            objectives: ['Communicate effectively', 'Listen actively', 'Present confidently'],
            keywords: ['speaking', 'listening', 'communication'],
            estimatedHours: 20,
            prerequisites: [],
            activities: []
          }
        ],
        learningOutcomes: ['Communicate effectively in various contexts'],
        assessments: [],
        resources: [],
        difficulty: 'intermediate'
      },
      {
        id: `${language.toLowerCase()}_reading_viewing`,
        title: 'Reading and Viewing',
        description: 'Develop reading comprehension and visual literacy',
        duration: 15,
        topics: [
          {
            id: 'reading_comprehension',
            title: 'Reading Comprehension',
            description: 'Understanding and analyzing texts',
            content: [],
            objectives: ['Read with understanding', 'Analyze texts', 'Make inferences'],
            keywords: ['reading', 'comprehension', 'analysis'],
            estimatedHours: 30,
            prerequisites: [],
            activities: []
          }
        ],
        learningOutcomes: ['Read and understand various text types'],
        assessments: [],
        resources: [],
        difficulty: 'intermediate'
      },
      {
        id: `${language.toLowerCase()}_writing_presenting`,
        title: 'Writing and Presenting',
        description: 'Develop writing skills and presentation abilities',
        duration: 15,
        topics: [
          {
            id: 'creative_writing',
            title: 'Creative Writing',
            description: 'Writing stories, poems, and creative texts',
            content: [],
            objectives: ['Write creatively', 'Use language effectively', 'Structure texts'],
            keywords: ['writing', 'creativity', 'structure'],
            estimatedHours: 25,
            prerequisites: [],
            activities: []
          }
        ],
        learningOutcomes: ['Write effectively for various purposes'],
        assessments: [],
        resources: [],
        difficulty: 'intermediate'
      },
      {
        id: `${language.toLowerCase()}_language_structures`,
        title: 'Language Structures and Conventions',
        description: 'Grammar, vocabulary, and language rules',
        duration: 10,
        topics: [
          {
            id: 'grammar_usage',
            title: 'Grammar and Usage',
            description: 'Understanding and applying grammar rules',
            content: [],
            objectives: ['Apply grammar rules', 'Use vocabulary effectively', 'Edit texts'],
            keywords: ['grammar', 'vocabulary', 'editing'],
            estimatedHours: 20,
            prerequisites: [],
            activities: []
          }
        ],
        learningOutcomes: ['Use language structures correctly'],
        assessments: [],
        resources: [],
        difficulty: 'foundation'
      }
    ];
  }

  private createMathematicsModules(): Module[] {
    return [
      {
        id: 'algebra',
        title: 'Algebra',
        description: 'Algebraic expressions, equations, and functions',
        duration: 12,
        topics: [
          {
            id: 'linear_equations',
            title: 'Linear Equations',
            description: 'Solving linear equations and inequalities',
            content: [],
            objectives: ['Solve linear equations', 'Graph linear functions', 'Apply to real problems'],
            keywords: ['equations', 'linear', 'graphing'],
            estimatedHours: 15,
            prerequisites: [],
            activities: []
          },
          {
            id: 'quadratic_functions',
            title: 'Quadratic Functions',
            description: 'Quadratic equations and parabolas',
            content: [],
            objectives: ['Solve quadratic equations', 'Graph parabolas', 'Find turning points'],
            keywords: ['quadratic', 'parabola', 'factoring'],
            estimatedHours: 20,
            prerequisites: ['linear_equations'],
            activities: []
          }
        ],
        learningOutcomes: ['Manipulate algebraic expressions and solve equations'],
        assessments: [],
        resources: [],
        difficulty: 'intermediate'
      },
      {
        id: 'geometry',
        title: 'Euclidean Geometry',
        description: 'Properties of geometric shapes and proofs',
        duration: 10,
        topics: [
          {
            id: 'triangles',
            title: 'Triangles',
            description: 'Properties and theorems of triangles',
            content: [],
            objectives: ['Apply triangle theorems', 'Prove geometric statements', 'Solve problems'],
            keywords: ['triangles', 'theorems', 'proofs'],
            estimatedHours: 18,
            prerequisites: [],
            activities: []
          }
        ],
        learningOutcomes: ['Apply geometric theorems and solve problems'],
        assessments: [],
        resources: [],
        difficulty: 'intermediate'
      },
      {
        id: 'trigonometry',
        title: 'Trigonometry',
        description: 'Trigonometric ratios and functions',
        duration: 8,
        topics: [
          {
            id: 'trig_ratios',
            title: 'Trigonometric Ratios',
            description: 'Sine, cosine, and tangent ratios',
            content: [],
            objectives: ['Calculate trig ratios', 'Solve right triangles', 'Apply to problems'],
            keywords: ['sine', 'cosine', 'tangent'],
            estimatedHours: 12,
            prerequisites: ['triangles'],
            activities: []
          }
        ],
        learningOutcomes: ['Apply trigonometric concepts to solve problems'],
        assessments: [],
        resources: [],
        difficulty: 'advanced'
      },
      {
        id: 'statistics',
        title: 'Statistics and Probability',
        description: 'Data analysis and probability theory',
        duration: 6,
        topics: [
          {
            id: 'data_analysis',
            title: 'Data Analysis',
            description: 'Collecting, organizing, and interpreting data',
            content: [],
            objectives: ['Analyze data sets', 'Calculate measures', 'Interpret results'],
            keywords: ['data', 'statistics', 'analysis'],
            estimatedHours: 10,
            prerequisites: [],
            activities: []
          }
        ],
        learningOutcomes: ['Analyze data and calculate probabilities'],
        assessments: [],
        resources: [],
        difficulty: 'intermediate'
      },
      {
        id: 'calculus',
        title: 'Differential Calculus',
        description: 'Limits, derivatives, and applications',
        duration: 8,
        topics: [
          {
            id: 'derivatives',
            title: 'Derivatives',
            description: 'Finding and applying derivatives',
            content: [],
            objectives: ['Calculate derivatives', 'Find rates of change', 'Optimize functions'],
            keywords: ['derivatives', 'limits', 'optimization'],
            estimatedHours: 15,
            prerequisites: ['quadratic_functions'],
            activities: []
          }
        ],
        learningOutcomes: ['Apply differential calculus to solve problems'],
        assessments: [],
        resources: [],
        difficulty: 'advanced'
      }
    ];
  }

  // Additional module creation methods would follow similar patterns
  private createMathematicalLiteracyModules(): Module[] { return []; }
  private createPhysicalSciencesModules(): Module[] { return []; }
  private createLifeSciencesModules(): Module[] { return []; }
  private createHistoryModules(): Module[] { return []; }
  private createGeographyModules(): Module[] { return []; }
  private createAccountingModules(): Module[] { return []; }
  private createBusinessStudiesModules(): Module[] { return []; }
  private createEconomicsModules(): Module[] { return []; }
  private createITModules(): Module[] { return []; }
  private createCATModules(): Module[] { return []; }
  private createLifeOrientationModules(): Module[] { return []; }

  private createSouthAfricanAssessmentTypes(): AssessmentType[] {
    return [
      {
        id: 'examination',
        name: 'Final Examination',
        description: 'Formal written examination',
        format: 'written',
        gradingScale: {
          type: 'percentage',
          ranges: [
            { min: 80, max: 100, grade: 'Level 7', description: 'Outstanding achievement' },
            { min: 70, max: 79, grade: 'Level 6', description: 'Meritorious achievement' },
            { min: 60, max: 69, grade: 'Level 5', description: 'Substantial achievement' },
            { min: 50, max: 59, grade: 'Level 4', description: 'Adequate achievement' },
            { min: 40, max: 49, grade: 'Level 3', description: 'Moderate achievement' },
            { min: 30, max: 39, grade: 'Level 2', description: 'Elementary achievement' },
            { min: 0, max: 29, grade: 'Level 1', description: 'Not achieved' }
          ]
        }
      },
      {
        id: 'sba',
        name: 'School-Based Assessment',
        description: 'Continuous assessment during the year',
        format: 'project',
        gradingScale: {
          type: 'percentage',
          ranges: [
            { min: 80, max: 100, grade: 'Level 7', description: 'Outstanding achievement' },
            { min: 70, max: 79, grade: 'Level 6', description: 'Meritorious achievement' },
            { min: 60, max: 69, grade: 'Level 5', description: 'Substantial achievement' },
            { min: 50, max: 59, grade: 'Level 4', description: 'Adequate achievement' },
            { min: 40, max: 49, grade: 'Level 3', description: 'Moderate achievement' },
            { min: 30, max: 39, grade: 'Level 2', description: 'Elementary achievement' },
            { min: 0, max: 29, grade: 'Level 1', description: 'Not achieved' }
          ]
        }
      }
    ];
  }

  private createCambridgeIGCSE(): void {
    // Cambridge IGCSE curriculum implementation
    const cambridgeIGCSE: CurriculumStandard = {
      id: 'cambridge_igcse',
      name: 'Cambridge International General Certificate of Secondary Education',
      country: 'International',
      description: 'International curriculum for students aged 14-16',
      grades: [
        {
          id: 'igcse_year_10',
          level: 'Year 10',
          ageRange: '14-15 years',
          description: 'First year of IGCSE programme',
          subjects: [],
          coreRequirements: ['English', 'Mathematics', 'Sciences'],
          electiveOptions: ['Languages', 'Humanities', 'Arts', 'Technology']
        },
        {
          id: 'igcse_year_11',
          level: 'Year 11',
          ageRange: '15-16 years',
          description: 'Second year of IGCSE programme',
          subjects: [],
          coreRequirements: ['English', 'Mathematics', 'Sciences'],
          electiveOptions: ['Languages', 'Humanities', 'Arts', 'Technology']
        }
      ],
      subjects: [],
      assessmentTypes: []
    };

    this.curricula.set('cambridge_igcse', cambridgeIGCSE);
  }

  private createIBProgramme(): void {
    // International Baccalaureate programme implementation
  }

  private createAPCurriculum(): void {
    // Advanced Placement curriculum implementation
  }

  private createUniversityCurricula(): void {
    // University-level curricula implementation
  }

  private createProfessionalCertifications(): void {
    // Professional certification programmes implementation
  }

  // Public API methods
  getCurriculum(id: string): CurriculumStandard | undefined {
    return this.curricula.get(id);
  }

  getAllCurricula(): CurriculumStandard[] {
    return Array.from(this.curricula.values());
  }

  getSubjectsByGrade(curriculumId: string, gradeId: string): Subject[] {
    const curriculum = this.getCurriculum(curriculumId);
    if (!curriculum) return [];

    const grade = curriculum.grades.find(g => g.id === gradeId);
    if (!grade) return [];

    return curriculum.subjects.filter(subject => 
      grade.subjects.includes(subject.name) || 
      grade.subjects.includes(subject.id)
    );
  }

  getModulesBySubject(curriculumId: string, subjectId: string): Module[] {
    const curriculum = this.getCurriculum(curriculumId);
    if (!curriculum) return [];

    const subject = curriculum.subjects.find(s => s.id === subjectId);
    return subject ? subject.modules : [];
  }

  getTopicsByModule(curriculumId: string, subjectId: string, moduleId: string): Topic[] {
    const modules = this.getModulesBySubject(curriculumId, subjectId);
    const module = modules.find(m => m.id === moduleId);
    return module ? module.topics : [];
  }

  searchContent(query: string, filters?: {
    curriculum?: string;
    grade?: string;
    subject?: string;
    difficulty?: string;
  }): Array<CurriculumSearchResult> {
    const results: CurriculumSearchResult[] = [];

    const lowerQuery = query.toLowerCase();

    for (const curriculum of this.curricula.values()) {
      if (filters?.curriculum && curriculum.id !== filters.curriculum) continue;

      // Search curricula
      if (curriculum.name.toLowerCase().includes(lowerQuery) || 
          curriculum.description.toLowerCase().includes(lowerQuery)) {
        results.push({
          type: 'curriculum',
          item: curriculum,
          relevance: this.calculateRelevance(lowerQuery, curriculum.name + ' ' + curriculum.description)
        });
      }

      // Search subjects
      for (const subject of curriculum.subjects) {
        if (filters?.subject && subject.id !== filters.subject) continue;

        if (subject.name.toLowerCase().includes(lowerQuery) || 
            subject.description.toLowerCase().includes(lowerQuery)) {
          results.push({
            type: 'subject',
            item: subject,
            relevance: this.calculateRelevance(lowerQuery, subject.name + ' ' + subject.description)
          });
        }

        // Search modules
        for (const module of subject.modules) {
          if (filters?.difficulty && module.difficulty !== filters.difficulty) continue;

          if (module.title.toLowerCase().includes(lowerQuery) || 
              module.description.toLowerCase().includes(lowerQuery)) {
            results.push({
              type: 'module',
              item: module,
              relevance: this.calculateRelevance(lowerQuery, module.title + ' ' + module.description)
            });
          }

          // Search topics
          for (const topic of module.topics) {
            if (topic.title.toLowerCase().includes(lowerQuery) || 
                topic.description.toLowerCase().includes(lowerQuery) ||
                topic.keywords.some(keyword => keyword.toLowerCase().includes(lowerQuery))) {
              results.push({
                type: 'topic',
                item: topic,
                relevance: this.calculateRelevance(lowerQuery, topic.title + ' ' + topic.description + ' ' + topic.keywords.join(' '))
              });
            }
          }
        }
      }
    }

    return results.sort((a, b) => b.relevance - a.relevance);
  }

  private calculateRelevance(query: string, text: string): number {
    const lowerText = text.toLowerCase();
    const lowerQuery = query.toLowerCase();
    
    if (lowerText === lowerQuery) return 1.0;
    if (lowerText.includes(lowerQuery)) return 0.8;
    
    const words = lowerQuery.split(' ');
    const matchingWords = words.filter(word => lowerText.includes(word));
    
    return matchingWords.length / words.length;
  }

  createPersonalizedLearningPath(userId: string, preferences: {
    curriculum: string;
    grade: string;
    subjects: string[];
    goals: string[];
    timeAvailable: number; // hours per week
    difficulty: 'beginner' | 'intermediate' | 'advanced';
  }): LearningPath {
    const curriculum = this.getCurriculum(preferences.curriculum);
    if (!curriculum) {
      throw new Error('Curriculum not found');
    }

    const selectedSubjects = curriculum.subjects.filter(s => 
      preferences.subjects.includes(s.id)
    );

    const modules = selectedSubjects.flatMap(subject => 
      subject.modules.filter(module => 
        module.difficulty === preferences.difficulty ||
        (preferences.difficulty === 'intermediate' && 
         ['foundation', 'intermediate'].includes(module.difficulty))
      )
    );

    const estimatedDuration = Math.ceil(
      modules.reduce((total, module) => total + module.duration, 0) / 
      (preferences.timeAvailable / 40) // Assuming 40 weeks per year
    );

    const learningPath: LearningPath = {
      id: `lp_${userId}_${Date.now()}`,
      title: `Personalized ${preferences.grade} Learning Path`,
      description: `Customized learning path for ${preferences.subjects.join(', ')}`,
      curriculum: preferences.curriculum,
      grade: preferences.grade,
      subject: preferences.subjects.join(', '),
      estimatedDuration,
      difficulty: preferences.difficulty,
      prerequisites: [],
      modules: modules.map(m => m.id),
      assessments: modules.flatMap(m => m.assessments.map(a => a.id))
    };

    this.learningPaths.set(learningPath.id, learningPath);
    return learningPath;
  }

  getLearningPath(id: string): LearningPath | undefined {
    return this.learningPaths.get(id);
  }

  updateLearningProgress(userId: string, pathId: string, moduleId: string, progress: number): void {
    // Implementation for tracking learning progress
    // This would integrate with the user progress system
  }
}

export const curriculumSystem = CurriculumSystem.getInstance();