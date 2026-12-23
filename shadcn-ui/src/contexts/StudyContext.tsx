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

export interface ScheduledStudySession {
  id: string;
  userId: string;
  day: 'Monday' | 'Tuesday' | 'Wednesday' | 'Thursday' | 'Friday' | 'Saturday' | 'Sunday';
  subject: string;
  topic: string;
  startTime: string;
  durationMinutes: number;
  completed: boolean;
}

export interface GroupStudyRoom {
  id: string;
  name: string;
  subject: string;
  topic: string;
  phase: string;
  code: string;
  membersCount: number;
  status: 'Active' | 'Scheduled' | 'Archived';
  description: string;
  createdBy: string;
}

export interface GroupStudyChatMessage {
  id: string;
  groupId: string;
  senderName: string;
  senderRole: 'student' | 'ai_tutor' | 'educator' | 'system';
  timestamp: string;
  content: string;
  likes: number;
  likedByMe?: boolean;
}

export interface GroupStudyMember {
  id: string;
  groupId: string;
  name: string;
  accountCode: string;
  role: string;
  status: 'Online' | 'Active' | 'Invited';
  avatarInitials: string;
}

export interface GroupStudyMaterial {
  id: string;
  groupId: string;
  name: string;
  uploadedBy: string;
  fileSize: string;
  type: string;
}

interface StudyContextType {
  currentSession: StudySession | null;
  studySessions: StudySession[];
  progress: UserProgress[];
  reminders: StudyReminder[];
  studyStats: StudyStats;

  // Scheduled Sessions
  scheduledSessions: ScheduledStudySession[];
  userXp: number;
  addScheduledSession: (session: Omit<ScheduledStudySession, 'id' | 'userId'>) => ScheduledStudySession;
  toggleScheduledSessionComplete: (id: string) => boolean;
  deleteScheduledSession: (id: string) => void;
  setAllScheduledSessions: (sessions: ScheduledStudySession[]) => void;

  // Group Study Hub
  groupRooms: GroupStudyRoom[];
  groupMessages: GroupStudyChatMessage[];
  groupMembers: GroupStudyMember[];
  groupMaterials: GroupStudyMaterial[];
  createGroupRoom: (name: string, subject: string, topic: string, description?: string) => GroupStudyRoom;
  joinGroupRoom: (code: string) => GroupStudyRoom | null;
  sendGroupMessage: (groupId: string, content: string, senderRole?: 'student' | 'ai_tutor' | 'system') => GroupStudyChatMessage;
  likeGroupMessage: (messageId: string) => void;
  inviteGroupMember: (groupId: string, accountCode: string, name?: string) => GroupStudyMember;
  uploadGroupMaterial: (groupId: string, name: string, fileSize: string) => GroupStudyMaterial;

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
  ];

  return { sessions, progress };
}

const DEFAULT_GROUPS: GroupStudyRoom[] = [
  {
    id: 'grp-1',
    name: 'Mathematics Study Group',
    subject: 'Mathematics',
    topic: 'Calculus - Derivatives',
    phase: 'studying',
    code: 'MATH2024',
    membersCount: 3,
    status: 'Active',
    description: 'Collaborative Grade 12 NSC Mathematics problem solving and derivatives practice.',
    createdBy: 'system'
  },
  {
    id: 'grp-2',
    name: 'Physical Sciences Circle',
    subject: 'Physical Sciences',
    topic: "Newton's Laws of Motion",
    phase: 'reviewing',
    code: 'PHYS2024',
    membersCount: 5,
    status: 'Active',
    description: 'Grade 12 Physics exam preparation and vector mechanics calculations.',
    createdBy: 'system'
  },
  {
    id: 'grp-3',
    name: 'Accounting Mastery Group',
    subject: 'Accounting',
    topic: 'Financial Statements Analysis',
    phase: 'practice',
    code: 'ACC2024',
    membersCount: 4,
    status: 'Active',
    description: 'Balance sheets, cash flow statements, and ledger reconciliations.',
    createdBy: 'system'
  }
];

const DEFAULT_MESSAGES: GroupStudyChatMessage[] = [
  {
    id: 'msg-1',
    groupId: 'grp-1',
    senderName: 'Sarah M.',
    senderRole: 'student',
    timestamp: '9:14:01 PM',
    content: "Hi everyone! I'm excited to learn derivatives together 🚀",
    likes: 2,
    likedByMe: true
  },
  {
    id: 'msg-2',
    groupId: 'grp-1',
    senderName: 'AI Tutor',
    senderRole: 'ai_tutor',
    timestamp: '9:15:41 PM',
    content: "Great! Let me explain derivatives step by step. A derivative represents the rate of change of a function with respect to a variable. For example, if f(x) = x², then its derivative f'(x) = 2x using the power rule.",
    likes: 4
  }
];

const DEFAULT_MEMBERS: GroupStudyMember[] = [
  {
    id: 'mem-1',
    groupId: 'grp-1',
    name: 'Sarah M.',
    accountCode: 'LW-LRN-9F8A2B4C1D6E',
    role: 'Grade 12 Learner',
    status: 'Online',
    avatarInitials: 'S'
  },
  {
    id: 'mem-2',
    groupId: 'grp-1',
    name: 'AI Tutor',
    accountCode: 'LW-SYS-AI-CO-PILOT',
    role: 'Lamp Automated Co-Pilot',
    status: 'Active',
    avatarInitials: 'AI'
  }
];

const DEFAULT_MATERIALS: GroupStudyMaterial[] = [
  {
    id: 'mat-1',
    groupId: 'grp-1',
    name: 'Calculus Derivatives Notes.pdf',
    uploadedBy: 'Sarah M.',
    fileSize: '1.2 MB',
    type: 'pdf'
  },
  {
    id: 'mat-2',
    groupId: 'grp-1',
    name: 'Grade 12 NSC Prelim Paper 1.pdf',
    uploadedBy: 'CAPS Library',
    fileSize: '2.4 MB',
    type: 'pdf'
  }
];

export function StudyProvider({ children }: { children: React.ReactNode }) {
  const { user } = useAuth();
  const userId = user?.id ?? 'guest';

  const [currentSession, setCurrentSession] = useState<StudySession | null>(null);
  const [studySessions, setStudySessions] = useState<StudySession[]>([]);
  const [progress, setProgress] = useState<UserProgress[]>([]);

  // Scheduled Sessions state & XP
  const [scheduledSessions, setScheduledSessions] = useState<ScheduledStudySession[]>([]);
  const [userXp, setUserXp] = useState<number>(0);

  // Group Study Hub state
  const [groupRooms, setGroupRooms] = useState<GroupStudyRoom[]>([]);
  const [groupMessages, setGroupMessages] = useState<GroupStudyChatMessage[]>([]);
  const [groupMembers, setGroupMembers] = useState<GroupStudyMember[]>([]);
  const [groupMaterials, setGroupMaterials] = useState<GroupStudyMaterial[]>([]);

  // Load user data on mount / user change
  useEffect(() => {
    const storedSessions = readJson<StudySession[] | null>(storageKey(userId, 'sessions'), null);
    const storedProgress = readJson<UserProgress[] | null>(storageKey(userId, 'progress'), null);
    const storedScheduled = readJson<ScheduledStudySession[] | null>(storageKey(userId, 'scheduled_sessions'), null);
    const storedXp = readJson<number>(storageKey(userId, 'xp'), 0);

    const storedGroups = readJson<GroupStudyRoom[] | null>(storageKey(userId, 'groups'), null);
    const storedMsgs = readJson<GroupStudyChatMessage[] | null>(storageKey(userId, 'group_messages'), null);
    const storedMems = readJson<GroupStudyMember[] | null>(storageKey(userId, 'group_members'), null);
    const storedMats = readJson<GroupStudyMaterial[] | null>(storageKey(userId, 'group_materials'), null);

    if (storedSessions || storedProgress) {
      setStudySessions(storedSessions ?? []);
      setProgress(storedProgress ?? []);
    } else if (userId.includes('demo') || userId === 'guest') {
      const seed = createDemoSeed(userId);
      setStudySessions(seed.sessions);
      setProgress(seed.progress);
    } else {
      setStudySessions([]);
      setProgress([]);
    }

    setScheduledSessions(storedScheduled ?? []);
    setUserXp(storedXp);

    setGroupRooms(storedGroups ?? DEFAULT_GROUPS);
    setGroupMessages(storedMsgs ?? DEFAULT_MESSAGES);
    setGroupMembers(storedMems ?? DEFAULT_MEMBERS);
    setGroupMaterials(storedMats ?? DEFAULT_MATERIALS);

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

  const persistScheduled = (items: ScheduledStudySession[]) => {
    setScheduledSessions(items);
    localStorage.setItem(storageKey(userId, 'scheduled_sessions'), JSON.stringify(items));
  };

  const persistXp = (xp: number) => {
    setUserXp(xp);
    localStorage.setItem(storageKey(userId, 'xp'), JSON.stringify(xp));
  };

  const persistGroups = (groups: GroupStudyRoom[]) => {
    setGroupRooms(groups);
    localStorage.setItem(storageKey(userId, 'groups'), JSON.stringify(groups));
  };

  const persistGroupMessages = (msgs: GroupStudyChatMessage[]) => {
    setGroupMessages(msgs);
    localStorage.setItem(storageKey(userId, 'group_messages'), JSON.stringify(msgs));
  };

  const persistGroupMembers = (mems: GroupStudyMember[]) => {
    setGroupMembers(mems);
    localStorage.setItem(storageKey(userId, 'group_members'), JSON.stringify(mems));
  };

  const persistGroupMaterials = (mats: GroupStudyMaterial[]) => {
    setGroupMaterials(mats);
    localStorage.setItem(storageKey(userId, 'group_materials'), JSON.stringify(mats));
  };

  // Scheduled Sessions API
  const addScheduledSession = (input: Omit<ScheduledStudySession, 'id' | 'userId'>): ScheduledStudySession => {
    const created: ScheduledStudySession = {
      ...input,
      id: `sched-${Date.now()}`,
      userId
    };
    const updated = [...scheduledSessions, created];
    persistScheduled(updated);
    return created;
  };

  const toggleScheduledSessionComplete = (id: string): boolean => {
    let nowCompleted = false;
    const updated = scheduledSessions.map(s => {
      if (s.id === id) {
        nowCompleted = !s.completed;
        return { ...s, completed: nowCompleted };
      }
      return s;
    });
    persistScheduled(updated);
    if (nowCompleted) {
      persistXp(userXp + 20);
    }
    return nowCompleted;
  };

  const deleteScheduledSession = (id: string) => {
    const updated = scheduledSessions.filter(s => s.id !== id);
    persistScheduled(updated);
  };

  const setAllScheduledSessions = (items: ScheduledStudySession[]) => {
    persistScheduled(items);
  };

  // Group Study API
  const createGroupRoom = (name: string, subject: string, topic: string, description?: string): GroupStudyRoom => {
    const code = `${subject.slice(0, 4).toUpperCase()}${Math.floor(1000 + Math.random() * 9000)}`;
    const created: GroupStudyRoom = {
      id: `grp-${Date.now()}`,
      name,
      subject,
      topic,
      phase: 'studying',
      code,
      membersCount: 1,
      status: 'Active',
      description: description ?? `Group for ${subject} ${topic}`,
      createdBy: userId
    };
    const updated = [created, ...groupRooms];
    persistGroups(updated);

    // Add user as member
    const newMember: GroupStudyMember = {
      id: `mem-${Date.now()}`,
      groupId: created.id,
      name: user?.name || 'Learner',
      accountCode: `LW-LRN-${userId.slice(0, 8).toUpperCase()}`,
      role: 'Group Creator',
      status: 'Active',
      avatarInitials: (user?.name?.charAt(0) || 'L').toUpperCase()
    };
    persistGroupMembers([...groupMembers, newMember]);
    return created;
  };

  const joinGroupRoom = (code: string): GroupStudyRoom | null => {
    const matched = groupRooms.find(g => g.code.toLowerCase() === code.trim().toLowerCase());
    if (matched) {
      const updatedRooms = groupRooms.map(g => g.id === matched.id ? { ...g, membersCount: g.membersCount + 1 } : g);
      persistGroups(updatedRooms);
      return matched;
    }
    return null;
  };

  const sendGroupMessage = (groupId: string, content: string, senderRole: 'student' | 'ai_tutor' | 'system' = 'student'): GroupStudyChatMessage => {
    const newMsg: GroupStudyChatMessage = {
      id: `msg-${Date.now()}-${Math.random().toString(36).substring(2, 6)}`,
      groupId,
      senderName: senderRole === 'ai_tutor' ? 'AI Tutor' : senderRole === 'system' ? 'System Notice' : (user?.name || 'Student'),
      senderRole,
      timestamp: new Date().toLocaleTimeString([], { hour: '2-digit', minute: '2-digit', second: '2-digit' }),
      content,
      likes: 0
    };
    persistGroupMessages([...groupMessages, newMsg]);
    return newMsg;
  };

  const likeGroupMessage = (messageId: string) => {
    const updated = groupMessages.map(m => {
      if (m.id === messageId) {
        const likedByMe = !m.likedByMe;
        return {
          ...m,
          likedByMe,
          likes: likedByMe ? m.likes + 1 : Math.max(0, m.likes - 1)
        };
      }
      return m;
    });
    persistGroupMessages(updated);
  };

  const inviteGroupMember = (groupId: string, accountCode: string, name?: string): GroupStudyMember => {
    const invitedName = name || `Learner (${accountCode.slice(0, 8).toUpperCase()})`;
    const created: GroupStudyMember = {
      id: `mem-${Date.now()}`,
      groupId,
      name: invitedName,
      accountCode: accountCode.toUpperCase(),
      role: 'Invited Classmate',
      status: 'Invited',
      avatarInitials: invitedName.charAt(0).toUpperCase()
    };
    persistGroupMembers([...groupMembers, created]);
    const updatedRooms = groupRooms.map(g => g.id === groupId ? { ...g, membersCount: g.membersCount + 1 } : g);
    persistGroups(updatedRooms);
    return created;
  };

  const uploadGroupMaterial = (groupId: string, name: string, fileSize: string): GroupStudyMaterial => {
    const created: GroupStudyMaterial = {
      id: `mat-${Date.now()}`,
      groupId,
      name,
      uploadedBy: user?.name || 'Student',
      fileSize,
      type: name.endsWith('.pdf') ? 'pdf' : 'doc'
    };
    persistGroupMaterials([...groupMaterials, created]);
    return created;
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
    scheduledSessions,
    userXp,
    addScheduledSession,
    toggleScheduledSessionComplete,
    deleteScheduledSession,
    setAllScheduledSessions,
    groupRooms,
    groupMessages,
    groupMembers,
    groupMaterials,
    createGroupRoom,
    joinGroupRoom,
    sendGroupMessage,
    likeGroupMessage,
    inviteGroupMember,
    uploadGroupMaterial,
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
