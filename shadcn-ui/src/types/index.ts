export interface User {
  id: string;
  email: string;
  name: string;
  grade: string;
  subjects: string[];
  createdAt: string;
  lastActive: string;
  studyStreak: number;
  totalStudyTime: number;
}

export interface Subject {
  id: string;
  name: string;
  grade: string;
  modules: Module[];
  color: string;
}

export interface Module {
  id: string;
  name: string;
  description: string;
  topics: Topic[];
  estimatedHours: number;
}

export interface Topic {
  id: string;
  name: string;
  description: string;
  completed: boolean;
  completedAt?: string;
  timeSpent: number;
  difficulty: 'easy' | 'medium' | 'hard';
}

export interface StudySession {
  id: string;
  userId: string;
  subjectId: string;
  moduleId: string;
  topicId: string;
  startTime: string;
  endTime?: string;
  duration: number;
  completed: boolean;
  notes: string;
}

export interface StudyTimetable {
  id: string;
  userId: string;
  schedule: TimetableSlot[];
  createdAt: string;
  isActive: boolean;
}

export interface TimetableSlot {
  id: string;
  day: 'monday' | 'tuesday' | 'wednesday' | 'thursday' | 'friday' | 'saturday' | 'sunday';
  startTime: string;
  endTime: string;
  subjectId: string;
  moduleId: string;
  topicId: string;
  completed: boolean;
}

export interface AIMessage {
  id: string;
  type: 'user' | 'ai';
  content: string;
  timestamp: string;
  imageUrl?: string;
  audioUrl?: string;
  emotion?: 'encouraging' | 'congratulatory' | 'supportive' | 'motivational';
}

export interface Question {
  id: string;
  subject: string;
  module: string;
  topic: string;
  question: string;
  options?: string[];
  correctAnswer?: string;
  explanation: string;
  difficulty: 'easy' | 'medium' | 'hard';
  grade: string;
  marks: number;
}

export interface StudyReminder {
  id: string;
  userId: string;
  title: string;
  message: string;
  scheduledTime: string;
  subjectId: string;
  topicId: string;
  isActive: boolean;
  dismissed: boolean;
}

export interface UserProgress {
  userId: string;
  subjectId: string;
  moduleId: string;
  topicId: string;
  progressPercentage: number;
  lastStudied: string;
  timeSpent: number;
  questionsAnswered: number;
  correctAnswers: number;
}

export interface AuthContextType {
  user: User | null;
  login: (email: string, password: string) => Promise<boolean>;
  register: (email: string, password: string, name: string, grade: string, subjectIds: string[]) => Promise<boolean>;
  logout: () => void;
  updateProfile: (updates: Partial<User>) => void;
  isLoading: boolean;
}

export interface StudyContextType {
  currentSession: StudySession | null;
  timetable: StudyTimetable | null;
  progress: UserProgress[];
  reminders: StudyReminder[];
  startStudySession: (subjectId: string, moduleId: string, topicId: string) => void;
  endStudySession: (notes?: string) => void;
  createTimetable: (schedule: Omit<TimetableSlot, 'id' | 'completed'>[]) => void;
  updateProgress: (subjectId: string, moduleId: string, topicId: string, timeSpent: number) => void;
  getLastStudySession: () => StudySession | null;
  getTodaySchedule: () => TimetableSlot[];
  markTopicComplete: (subjectId: string, moduleId: string, topicId: string) => void;
}