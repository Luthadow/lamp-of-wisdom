import { Subject, Question, Topic } from '@/types';

const createTopics = (names: string[]): Topic[] => names.map((name, index) => ({
  id: `topic-${index + 1}`,
  name,
  description: name,
  completed: false,
  timeSpent: 0,
  difficulty: 'easy'
}));

export const southAfricanSubjects: Subject[] = [
  {
    id: 'math',
    name: 'Mathematics',
    grade: 'Grade 12',
    color: '#44208C',
    modules: [
      {
        id: 'algebra',
        name: 'Algebra',
        description: 'Linear equations, quadratic functions, and algebraic manipulation',
        estimatedHours: 10,
        topics: createTopics(['Linear Equations', 'Quadratic Functions', 'Factoring', 'Graphing'])
      },
      {
        id: 'geometry',
        name: 'Geometry',
        description: 'Shapes, angles, area, and volume calculations',
        estimatedHours: 10,
        topics: createTopics(['Triangles', 'Circles', 'Polygons', 'Surface Area', 'Volume'])
      }
    ]
  },
  {
    id: 'english',
    name: 'English Home Language',
    grade: 'Grade 12',
    color: '#2563EB',
    modules: [
      {
        id: 'literature',
        name: 'Literature',
        description: 'Poetry, novels, and drama analysis',
        estimatedHours: 10,
        topics: createTopics(['Poetry Analysis', 'Novel Studies', 'Drama', 'Creative Writing'])
      },
      {
        id: 'language',
        name: 'Language Skills',
        description: 'Grammar, comprehension, and writing skills',
        estimatedHours: 10,
        topics: createTopics(['Grammar', 'Comprehension', 'Essay Writing', 'Oral Communication'])
      }
    ]
  },
  {
    id: 'afrikaans',
    name: 'Afrikaans',
    grade: 'Grade 12',
    color: '#059669',
    modules: [
      {
        id: 'taal',
        name: 'Taal',
        description: 'Afrikaanse taalvaardighede en grammatika',
        estimatedHours: 10,
        topics: createTopics(['Grammatika', 'Begrip', 'Opstel', 'Woordeskat'])
      }
    ]
  },
  {
    id: 'science',
    name: 'Physical Sciences',
    grade: 'Grade 12',
    color: '#DC2626',
    modules: [
      {
        id: 'physics',
        name: 'Physics',
        description: 'Mechanics, waves, electricity, and modern physics',
        estimatedHours: 10,
        topics: createTopics(['Mechanics', 'Waves', 'Electricity', 'Magnetism'])
      },
      {
        id: 'chemistry',
        name: 'Chemistry',
        description: 'Chemical reactions, organic chemistry, and analysis',
        estimatedHours: 10,
        topics: createTopics(['Chemical Bonding', 'Organic Chemistry', 'Acids and Bases', 'Electrochemistry'])
      }
    ]
  }
];

export const sampleQuestions: Question[] = [
  {
    id: '1',
    subject: 'Mathematics',
    module: 'Algebra',
    topic: 'Linear equations',
    question: 'Solve for x: 2x + 5 = 13',
    options: ['x = 4', 'x = 6', 'x = 8', 'x = 9'],
    correctAnswer: 'x = 4',
    explanation: 'Subtract 5 from both sides: 2x = 8, then divide by 2: x = 4',
    difficulty: 'easy',
    grade: 'Grade 12',
    marks: 2
  },
  {
    id: '2',
    subject: 'English Home Language',
    module: 'Literature',
    topic: 'Shakespeare',
    question: 'What is the main theme in Shakespeare\'s Romeo and Juliet?',
    explanation: 'The main themes include love vs. hate, fate vs. free will, and the consequences of family feuds.',
    difficulty: 'medium',
    grade: 'Grade 12',
    marks: 5
  }
];

export const mockAIResponses = [
  "I understand you're working on this problem. Let me break it down step by step for you.",
  "This is a great question! Let me explain the concept behind this.",
  "I can see from your photo that you're dealing with a complex problem. Here's how we can approach it:",
  "Based on the South African curriculum standards, this topic is important because...",
  "Let me reference the principles from Polya's 'How to Solve It' to help you understand this better."
];