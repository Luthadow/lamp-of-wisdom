import { Subject } from '@/types';

export const internationalSubjects: Subject[] = [
  // Grade 8-12 (Secondary)
  {
    id: 'math_secondary',
    name: 'Mathematics',
    grade: 'Grade 8-12',
    color: 'bg-blue-500',
    modules: [
      {
        id: 'algebra',
        name: 'Algebra',
        description: 'Linear equations, quadratic functions, and algebraic manipulation',
        estimatedHours: 40,
        topics: [
          { id: 'linear_eq', name: 'Linear Equations', description: 'Solving equations with one variable', completed: false, timeSpent: 0, difficulty: 'easy' },
          { id: 'quadratic', name: 'Quadratic Functions', description: 'Parabolas and quadratic equations', completed: false, timeSpent: 0, difficulty: 'medium' },
          { id: 'systems', name: 'Systems of Equations', description: 'Solving multiple equations simultaneously', completed: false, timeSpent: 0, difficulty: 'hard' },
          { id: 'inequalities', name: 'Inequalities', description: 'Linear and quadratic inequalities', completed: false, timeSpent: 0, difficulty: 'medium' }
        ]
      },
      {
        id: 'geometry',
        name: 'Geometry',
        description: 'Shapes, angles, area, and volume calculations',
        estimatedHours: 35,
        topics: [
          { id: 'triangles', name: 'Triangles', description: 'Properties and theorems of triangles', completed: false, timeSpent: 0, difficulty: 'easy' },
          { id: 'circles', name: 'Circles', description: 'Circle theorems and properties', completed: false, timeSpent: 0, difficulty: 'medium' },
          { id: 'polygons', name: 'Polygons', description: 'Regular and irregular polygons', completed: false, timeSpent: 0, difficulty: 'medium' },
          { id: 'solid_geometry', name: 'Solid Geometry', description: '3D shapes and volume calculations', completed: false, timeSpent: 0, difficulty: 'hard' }
        ]
      },
      {
        id: 'calculus',
        name: 'Calculus',
        description: 'Differentiation and integration',
        estimatedHours: 50,
        topics: [
          { id: 'limits', name: 'Limits', description: 'Understanding limits and continuity', completed: false, timeSpent: 0, difficulty: 'medium' },
          { id: 'derivatives', name: 'Derivatives', description: 'Rules of differentiation', completed: false, timeSpent: 0, difficulty: 'hard' },
          { id: 'integrals', name: 'Integrals', description: 'Integration techniques and applications', completed: false, timeSpent: 0, difficulty: 'hard' }
        ]
      }
    ]
  },
  {
    id: 'english',
    name: 'English Language & Literature',
    grade: 'Grade 8-12',
    color: 'bg-green-500',
    modules: [
      {
        id: 'literature',
        name: 'Literature Analysis',
        description: 'Poetry, novels, and drama analysis',
        estimatedHours: 45,
        topics: [
          { id: 'poetry', name: 'Poetry Analysis', description: 'Understanding poetic devices and themes', completed: false, timeSpent: 0, difficulty: 'medium' },
          { id: 'novels', name: 'Novel Studies', description: 'Character development and plot analysis', completed: false, timeSpent: 0, difficulty: 'medium' },
          { id: 'drama', name: 'Drama & Theatre', description: 'Analyzing plays and dramatic techniques', completed: false, timeSpent: 0, difficulty: 'medium' },
          { id: 'comparative', name: 'Comparative Literature', description: 'Comparing themes across different works', completed: false, timeSpent: 0, difficulty: 'hard' }
        ]
      },
      {
        id: 'language_skills',
        name: 'Language Skills',
        description: 'Grammar, comprehension, and writing skills',
        estimatedHours: 40,
        topics: [
          { id: 'grammar', name: 'Advanced Grammar', description: 'Complex sentence structures and punctuation', completed: false, timeSpent: 0, difficulty: 'easy' },
          { id: 'comprehension', name: 'Reading Comprehension', description: 'Critical reading and analysis skills', completed: false, timeSpent: 0, difficulty: 'medium' },
          { id: 'essay_writing', name: 'Essay Writing', description: 'Argumentative and analytical essays', completed: false, timeSpent: 0, difficulty: 'hard' },
          { id: 'creative_writing', name: 'Creative Writing', description: 'Short stories and creative pieces', completed: false, timeSpent: 0, difficulty: 'medium' }
        ]
      }
    ]
  },
  {
    id: 'physics',
    name: 'Physics',
    grade: 'Grade 10-12',
    color: 'bg-purple-500',
    modules: [
      {
        id: 'mechanics',
        name: 'Mechanics',
        description: 'Motion, forces, and energy',
        estimatedHours: 50,
        topics: [
          { id: 'kinematics', name: 'Kinematics', description: 'Motion in one and two dimensions', completed: false, timeSpent: 0, difficulty: 'medium' },
          { id: 'dynamics', name: 'Dynamics', description: 'Newton\'s laws and applications', completed: false, timeSpent: 0, difficulty: 'hard' },
          { id: 'energy', name: 'Work & Energy', description: 'Conservation of energy principles', completed: false, timeSpent: 0, difficulty: 'medium' },
          { id: 'momentum', name: 'Momentum', description: 'Conservation of momentum and collisions', completed: false, timeSpent: 0, difficulty: 'hard' }
        ]
      },
      {
        id: 'waves',
        name: 'Waves & Sound',
        description: 'Wave properties and sound phenomena',
        estimatedHours: 35,
        topics: [
          { id: 'wave_properties', name: 'Wave Properties', description: 'Amplitude, frequency, and wavelength', completed: false, timeSpent: 0, difficulty: 'easy' },
          { id: 'sound_waves', name: 'Sound Waves', description: 'Sound propagation and Doppler effect', completed: false, timeSpent: 0, difficulty: 'medium' },
          { id: 'interference', name: 'Wave Interference', description: 'Constructive and destructive interference', completed: false, timeSpent: 0, difficulty: 'hard' }
        ]
      }
    ]
  },
  {
    id: 'chemistry',
    name: 'Chemistry',
    grade: 'Grade 10-12',
    color: 'bg-red-500',
    modules: [
      {
        id: 'atomic_structure',
        name: 'Atomic Structure',
        description: 'Atoms, electrons, and periodic table',
        estimatedHours: 40,
        topics: [
          { id: 'atomic_theory', name: 'Atomic Theory', description: 'Historical development of atomic models', completed: false, timeSpent: 0, difficulty: 'easy' },
          { id: 'electron_config', name: 'Electron Configuration', description: 'Orbital filling and electron arrangements', completed: false, timeSpent: 0, difficulty: 'medium' },
          { id: 'periodic_trends', name: 'Periodic Trends', description: 'Patterns in the periodic table', completed: false, timeSpent: 0, difficulty: 'medium' }
        ]
      },
      {
        id: 'chemical_bonding',
        name: 'Chemical Bonding',
        description: 'Ionic, covalent, and metallic bonds',
        estimatedHours: 45,
        topics: [
          { id: 'ionic_bonding', name: 'Ionic Bonding', description: 'Formation of ionic compounds', completed: false, timeSpent: 0, difficulty: 'easy' },
          { id: 'covalent_bonding', name: 'Covalent Bonding', description: 'Molecular structures and VSEPR theory', completed: false, timeSpent: 0, difficulty: 'medium' },
          { id: 'intermolecular', name: 'Intermolecular Forces', description: 'Van der Waals forces and hydrogen bonding', completed: false, timeSpent: 0, difficulty: 'hard' }
        ]
      }
    ]
  },
  {
    id: 'biology',
    name: 'Biology',
    grade: 'Grade 10-12',
    color: 'bg-emerald-500',
    modules: [
      {
        id: 'cell_biology',
        name: 'Cell Biology',
        description: 'Cell structure and function',
        estimatedHours: 40,
        topics: [
          { id: 'cell_structure', name: 'Cell Structure', description: 'Organelles and their functions', completed: false, timeSpent: 0, difficulty: 'easy' },
          { id: 'cell_division', name: 'Cell Division', description: 'Mitosis and meiosis processes', completed: false, timeSpent: 0, difficulty: 'medium' },
          { id: 'cellular_respiration', name: 'Cellular Respiration', description: 'ATP production and energy metabolism', completed: false, timeSpent: 0, difficulty: 'hard' }
        ]
      }
    ]
  },
  // Languages
  {
    id: 'afrikaans',
    name: 'Afrikaans',
    grade: 'Grade 8-12',
    color: 'bg-orange-500',
    modules: [
      {
        id: 'taal',
        name: 'Taalvaardighede',
        description: 'Afrikaanse taalvaardighede en grammatika',
        estimatedHours: 40,
        topics: [
          { id: 'grammatika', name: 'Grammatika', description: 'Sinsbou en woordsoorte', completed: false, timeSpent: 0, difficulty: 'easy' },
          { id: 'begrip', name: 'Begripstoets', description: 'Leesbegrip en interpretasie', completed: false, timeSpent: 0, difficulty: 'medium' },
          { id: 'opstel', name: 'Opstelskryf', description: 'Kreatiewe en argumenterende opstelle', completed: false, timeSpent: 0, difficulty: 'hard' }
        ]
      }
    ]
  },
  {
    id: 'french',
    name: 'French',
    grade: 'Grade 8-12',
    color: 'bg-indigo-500',
    modules: [
      {
        id: 'basic_french',
        name: 'Basic French',
        description: 'Fundamental French language skills',
        estimatedHours: 50,
        topics: [
          { id: 'vocabulary', name: 'Vocabulary Building', description: 'Essential French words and phrases', completed: false, timeSpent: 0, difficulty: 'easy' },
          { id: 'grammar', name: 'French Grammar', description: 'Verb conjugations and sentence structure', completed: false, timeSpent: 0, difficulty: 'medium' },
          { id: 'conversation', name: 'Conversation Skills', description: 'Speaking and listening practice', completed: false, timeSpent: 0, difficulty: 'hard' }
        ]
      }
    ]
  },
  {
    id: 'spanish',
    name: 'Spanish',
    grade: 'Grade 8-12',
    color: 'bg-yellow-500',
    modules: [
      {
        id: 'basic_spanish',
        name: 'Basic Spanish',
        description: 'Fundamental Spanish language skills',
        estimatedHours: 50,
        topics: [
          { id: 'vocabulary', name: 'Vocabulary Building', description: 'Essential Spanish words and phrases', completed: false, timeSpent: 0, difficulty: 'easy' },
          { id: 'grammar', name: 'Spanish Grammar', description: 'Verb conjugations and sentence structure', completed: false, timeSpent: 0, difficulty: 'medium' },
          { id: 'conversation', name: 'Conversation Skills', description: 'Speaking and listening practice', completed: false, timeSpent: 0, difficulty: 'hard' }
        ]
      }
    ]
  }
];

export const gradeOptions = [
  'Grade 8', 'Grade 9', 'Grade 10', 'Grade 11', 'Grade 12',
  'University Year 1', 'University Year 2', 'University Year 3', 'University Year 4'
];

export const getSubjectsForGrade = (grade: string): Subject[] => {
  if (grade.includes('University')) {
    return internationalSubjects.filter(s => 
      s.name.includes('Mathematics') || 
      s.name.includes('Physics') || 
      s.name.includes('Chemistry') || 
      s.name.includes('Biology') ||
      s.name.includes('English')
    );
  }
  
  const gradeNum = parseInt(grade.replace('Grade ', ''));
  if (gradeNum >= 10) {
    return internationalSubjects; // All subjects for senior grades
  } else {
    return internationalSubjects.filter(s => 
      !s.name.includes('Physics') && 
      !s.name.includes('Chemistry') && 
      !s.name.includes('Biology')
    ); // Basic subjects for junior grades
  }
};