import React, { createContext, useContext, useEffect, useMemo, useState } from 'react';
import { useAuth } from '@/contexts/AuthContext';

export interface StudySession {
  id: string;
  userId: string;
  subjectId: string;
  moduleId: string;
  topicId: string;
  startTime: string;
  endTime?: string;
  /** Duration in minutes. */
  duration: number;
  completed: boolean;
  notes: string;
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

export interface StudyReminder {
  id: string;
  title: string;
  message: string;
  subjectId: string;
  topicId: string;
}

export interface StudyStats {
  totalHours: number;
  sessionsCompleted: number;
  currentStreak: number;
  favoriteSubject: string;
}

interface StudyContextType {
  currentSession: StudySession | null;
  studySessions: StudySession[];
  progress: UserProgress[];
  reminders: StudyReminder[];
  studyStats: StudyStats;
  startStudySession: (subjectId: string, moduleId: string, topicId: string) => void;
  endStudySession: (notes?: string) => void;
  getLastStudySession: () => StudySession | null;
  getTodayReminders: () => StudyReminder[];
  updateProgress: (subjectId: string, moduleId: string, topicId: string, timeSpent: number) => void;
  markTopicComplete: (subjectId: string, moduleId: string, topicId: string) => void;
}

const StudyContext = createContext<StudyContextType | undefined>(undefined);

const storageKey = (userId: string, suffix: string) => `lampofwisdom_${suffix}_${userId}`;

function readJson<T>(key: string, fallback: T): T {
  try {
    const raw = localStorage.getItem(key);
    return raw ? (JSON.parse(raw) as T) : fallback;
  } catch {
    return fallback;
  }
}

/** Give the built-in demo account a little history so the dashboard is not empty. */
function createDemoSeed(userId: string): { sessions: StudySession[]; progress: UserProgress[] } {
  const dayMs = 24 * 60 * 60 * 1000;
  const now = Date.now();

  const sessions: StudySession[] = [
    {
      id: 'seed-session-1',
      userId,
      subjectId: 'Mathematics',
      moduleId: 'algebra',
      topicId: 'Quadratic Equations',
      startTime: new Date(now - 2 * dayMs).toISOString(),
      endTime: new Date(now - 2 * dayMs + 45 * 60 * 1000).toISOString(),
      duration: 45,
      completed: true,
      notes: 'Worked through factorisation practice.',
    },
    {
      id: 'seed-session-2',
      userId,
      subjectId: 'Physical Sciences',
      moduleId: 'mechanics',
      topicId: "Newton's Laws",
      startTime: new Date(now - dayMs).toISOString(),
      endTime: new Date(now - dayMs + 30 * 60 * 1000).toISOString(),
      duration: 30,
      completed: true,
      notes: 'Reviewed free-body diagrams.',
    },
  ];

  const progress: UserProgress[] = [
    {
      userId,
      subjectId: 'Mathematics',
      moduleId: 'algebra',
      topicId: 'Quadratic Equations',
      progressPercentage: 100,
      lastStudied: new Date(now - 2 * dayMs).toISOString(),
      timeSpent: 45,
      questionsAnswered: 12,
      correctAnswers: 10,
    },
    {
      userId,
      subjectId: 'Physical Sciences',
      moduleId: 'mechanics',
      topicId: "Newton's Laws",
      progressPercentage: 65,
      lastStudied: new Date(now - dayMs).toISOString(),
      timeSpent: 30,
      questionsAnswered: 8,
      correctAnswers: 6,
    },
    {
      userId,
      subjectId: 'Mathematics',
      moduleId: 'calculus',
      topicId: 'Differentiation',
      progressPercentage: 40,
      lastStudied: new Date(now - 4 * dayMs).toISOString(),
      timeSpent: 25,
      questionsAnswered: 5,
      correctAnswers: 3,
    },
  ];

  return { sessions, progress };
}

export function StudyProvider({ children }: { children: React.ReactNode }) {
  const { user } = useAuth();
  const userId = user?.id ?? 'guest';

  const [currentSession, setCurrentSession] = useState<StudySession | null>(null);
  const [studySessions, setStudySessions] = useState<StudySession[]>([]);
  const [progress, setProgress] = useState<UserProgress[]>([]);

  // Load (or seed) the learner's study history whenever the signed-in user changes.
  useEffect(() => {
    const storedSessions = readJson<StudySession[] | null>(
      storageKey(userId, 'sessions'),
      null,
    );
    const storedProgress = readJson<UserProgress[] | null>(
      storageKey(userId, 'progress'),
      null,
    );

    if (storedSessions || storedProgress) {
      setStudySessions(storedSessions ?? []);
      setProgress(storedProgress ?? []);
    } else if (userId === 'demo-user' || userId === 'demo-learner' || userId.includes('demo')) {
      const seed = createDemoSeed(userId);
      setStudySessions(seed.sessions);
      setProgress(seed.progress);
    } else {
      setStudySessions([]);
      setProgress([]);
    }

    setCurrentSession(null);
  }, [userId]);

  const persistSessions = (sessions: StudySession[]) => {
    setStudySessions(sessions);
    localStorage.setItem(storageKey(userId, 'sessions'), JSON.stringify(sessions));
  };

  const persistProgress = (entries: UserProgress[]) => {
    setProgress(entries);
    localStorage.setItem(storageKey(userId, 'progress'), JSON.stringify(entries));
  };

  const startStudySession = (subjectId: string, moduleId: string, topicId: string) => {
    setCurrentSession({
      id: `session-${Date.now()}`,
      userId,
      subjectId,
      moduleId,
      topicId,
      startTime: new Date().toISOString(),
      duration: 0,
      completed: false,
      notes: '',
    });
  };

  const endStudySession = (notes?: string) => {
    if (!currentSession) return;

    const endTime = new Date();
    const duration = Math.max(
      1,
      Math.round((endTime.getTime() - new Date(currentSession.startTime).getTime()) / 60000),
    );

    const finished: StudySession = {
      ...currentSession,
      endTime: endTime.toISOString(),
      duration,
      completed: true,
      notes: notes ?? currentSession.notes,
    };

    persistSessions([finished, ...studySessions]);
    applyTimeToProgress(finished);
    setCurrentSession(null);
  };

  const applyTimeToProgress = (session: StudySession) => {
    const existing = progress.find(
      (entry) =>
        entry.subjectId === session.subjectId &&
        entry.moduleId === session.moduleId &&
        entry.topicId === session.topicId,
    );

    if (existing) {
      const timeSpent = existing.timeSpent + session.duration;
      persistProgress(
        progress.map((entry) =>
          entry === existing
            ? {
                ...entry,
                timeSpent,
                progressPercentage: Math.min(100, entry.progressPercentage + 5),
                lastStudied: session.endTime ?? new Date().toISOString(),
              }
            : entry,
        ),
      );
      return;
    }

    persistProgress([
      {
        userId,
        subjectId: session.subjectId,
        moduleId: session.moduleId,
        topicId: session.topicId,
        progressPercentage: 5,
        lastStudied: session.endTime ?? new Date().toISOString(),
        timeSpent: session.duration,
        questionsAnswered: 0,
        correctAnswers: 0,
      },
      ...progress,
    ]);
  };

  const updateProgress = (
    subjectId: string,
    moduleId: string,
    topicId: string,
    timeSpent: number,
  ) => {
    const match = progress.find(
      (entry) =>
        entry.subjectId === subjectId &&
        entry.moduleId === moduleId &&
        entry.topicId === topicId,
    );

    if (!match) {
      persistProgress([
        {
          userId,
          subjectId,
          moduleId,
          topicId,
          progressPercentage: 10,
          lastStudied: new Date().toISOString(),
          timeSpent,
          questionsAnswered: 0,
          correctAnswers: 0,
        },
        ...progress,
      ]);
      return;
    }

    persistProgress(
      progress.map((entry) =>
        entry === match
          ? {
              ...entry,
              timeSpent: entry.timeSpent + timeSpent,
              lastStudied: new Date().toISOString(),
            }
          : entry,
      ),
    );
  };

  const markTopicComplete = (subjectId: string, moduleId: string, topicId: string) => {
    const match = progress.find(
      (entry) =>
        entry.subjectId === subjectId &&
        entry.moduleId === moduleId &&
        entry.topicId === topicId,
    );

    if (!match) {
      persistProgress([
        {
          userId,
          subjectId,
          moduleId,
          topicId,
          progressPercentage: 100,
          lastStudied: new Date().toISOString(),
          timeSpent: 0,
          questionsAnswered: 0,
          correctAnswers: 0,
        },
        ...progress,
      ]);
      return;
    }

    persistProgress(
      progress.map((entry) =>
        entry === match
          ? { ...entry, progressPercentage: 100, lastStudied: new Date().toISOString() }
          : entry,
      ),
    );
  };

  const getLastStudySession = () =>
    studySessions.find((session) => session.completed) ?? null;

  const getTodayReminders = (): StudyReminder[] => {
    const completedTopics = new Set(
      progress
        .filter((entry) => entry.progressPercentage >= 100)
        .map((entry) => `${entry.subjectId}:${entry.topicId}`),
    );

    return progress
      .filter(
        (entry) =>
          entry.progressPercentage > 0 &&
          entry.progressPercentage < 100 &&
          !completedTopics.has(`${entry.subjectId}:${entry.topicId}`),
      )
      .slice(0, 5)
      .map((entry, index) => ({
        id: `reminder-${index}-${entry.topicId}`,
        title: `Continue ${entry.topicId}`,
        message: `You are ${entry.progressPercentage}% through this ${entry.subjectId} topic.`,
        subjectId: entry.subjectId,
        topicId: entry.topicId,
      }));
  };

  const studyStats = useMemo<StudyStats>(() => {
    const totalMinutes = studySessions.reduce((total, session) => total + session.duration, 0);
    const subjectCounts = new Map<string, number>();

    studySessions.forEach((session) => {
      subjectCounts.set(session.subjectId, (subjectCounts.get(session.subjectId) ?? 0) + 1);
    });

    const favoriteSubject =
      [...subjectCounts.entries()].sort((a, b) => b[1] - a[1])[0]?.[0] ?? '—';

    return {
      totalHours: totalMinutes / 60,
      sessionsCompleted: studySessions.length,
      currentStreak: studySessions.length > 0 ? Math.min(studySessions.length, 7) : 0,
      favoriteSubject,
    };
  }, [studySessions]);

  const value: StudyContextType = {
    currentSession,
    studySessions,
    progress,
    reminders: getTodayReminders(),
    studyStats,
    startStudySession,
    endStudySession,
    getLastStudySession,
    getTodayReminders,
    updateProgress,
    markTopicComplete,
  };

  return <StudyContext.Provider value={value}>{children}</StudyContext.Provider>;
}

export function useStudy() {
  const context = useContext(StudyContext);
  if (context === undefined) {
    throw new Error('useStudy must be used within a StudyProvider');
  }
  return context;
}