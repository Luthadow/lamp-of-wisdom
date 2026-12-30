import { StudySession, UserProgress } from '@/types';

export interface AnalyticsData {
  totalStudyHours: number;
  completedTopics: number;
  totalTopics: number;
  currentStreak: number;
  longestStreak: number;
  averageSessionMinutes: number;
  averageScore: number;
  weeklyProgress: { day: string; hours: number; score: number }[];
  topicStrengths: { topic: string; strength: number; sessions: number }[];
  studyPatterns: { hour: number; sessions: number }[];
  subjectDistribution: { subject: string; hours: number; percentage: number }[];
  performanceTrend: { date: string; score: number }[];
  challenges: { id: string; title: string; description: string; difficulty: 'easy' | 'medium' | 'hard' }[];
}

export function calculateAnalytics(sessions: StudySession[], progress: UserProgress[]): AnalyticsData {
  // Calculate total study hours
  const totalStudyHours = sessions.reduce((total, session) => {
    return total + (session.duration || 0);
  }, 0) / 60; // Convert minutes to hours

  // Calculate completed topics
  const completedTopics = progress.filter(p => p.progressPercentage >= 100).length;

  // Calculate current streak (simplified)
  const currentStreak = calculateStreak(sessions);
  const longestStreak = calculateLongestStreak(sessions);
  const averageSessionMinutes = sessions.length > 0
    ? sessions.reduce((total, session) => total + session.duration, 0) / sessions.length
    : 0;

  // Calculate average score
  const averageScore = progress.length > 0 
    ? Math.round(progress.reduce((sum, p) => sum + p.progressPercentage, 0) / progress.length)
    : 0;

  // Calculate weekly progress
  const weeklyProgress = calculateWeeklyProgress(sessions, progress);

  // Calculate topic strengths
  const topicStrengths = calculateTopicStrengths(sessions, progress);

  // Calculate study patterns
  const studyPatterns = calculateStudyPatterns(sessions);

  // Calculate subject distribution
  const subjectDistribution = calculateSubjectDistribution(sessions);

  // Calculate performance trend
  const performanceTrend = calculatePerformanceTrend(progress);

  // Generate personalized challenges
  const challenges = generateChallenges(progress, sessions);

  return {
    totalStudyHours: Math.round(totalStudyHours * 10) / 10,
    completedTopics,
    totalTopics: progress.length,
    currentStreak,
    longestStreak,
    averageSessionMinutes: Math.round(averageSessionMinutes),
    averageScore,
    weeklyProgress,
    topicStrengths,
    studyPatterns,
    subjectDistribution,
    performanceTrend,
    challenges
  };
}

function calculateLongestStreak(sessions: StudySession[]): number {
  const dates = [...new Set(sessions.map(session => new Date(session.startTime).toDateString()))]
    .map(date => new Date(date))
    .sort((a, b) => a.getTime() - b.getTime());

  let longest = 0;
  let current = 0;
  let previous: Date | undefined;

  for (const date of dates) {
    const consecutive = previous !== undefined
      && date.getTime() - previous.getTime() === 24 * 60 * 60 * 1000;
    current = consecutive ? current + 1 : 1;
    longest = Math.max(longest, current);
    previous = date;
  }

  return longest;
}

function calculateStreak(sessions: StudySession[]): number {
  if (sessions.length === 0) return 0;

  const today = new Date();
  const dates = sessions
    .map(s => new Date(s.startTime).toDateString())
    .filter((date, index, arr) => arr.indexOf(date) === index)
    .sort((a, b) => new Date(b).getTime() - new Date(a).getTime());

  let streak = 0;
  let currentDate = new Date(today);

  for (const dateStr of dates) {
    const sessionDate = new Date(dateStr);
    const diffDays = Math.floor((currentDate.getTime() - sessionDate.getTime()) / (1000 * 60 * 60 * 24));

    if (diffDays === streak) {
      streak++;
      currentDate = sessionDate;
    } else {
      break;
    }
  }

  return streak;
}

function calculateWeeklyProgress(sessions: StudySession[], progress: UserProgress[]): { day: string; hours: number; score: number }[] {
  const days = ['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun'];
  const weekData = days.map(day => ({ day, hours: 0, score: 0 }));

  const now = new Date();
  const weekAgo = new Date(now.getTime() - 7 * 24 * 60 * 60 * 1000);

  sessions.forEach(session => {
    const sessionDate = new Date(session.startTime);
    if (sessionDate >= weekAgo) {
      const dayIndex = (sessionDate.getDay() + 6) % 7; // Convert Sunday=0 to Monday=0
      weekData[dayIndex].hours += (session.duration || 0) / 60;
    }
  });

  // Calculate average scores for each day
  progress.forEach(p => {
    const progressDate = new Date(p.lastStudied);
    if (progressDate >= weekAgo) {
      const dayIndex = (progressDate.getDay() + 6) % 7;
      weekData[dayIndex].score = Math.max(weekData[dayIndex].score, p.progressPercentage);
    }
  });

  return weekData.map(d => ({
    ...d,
    hours: Math.round(d.hours * 10) / 10
  }));
}

function calculateTopicStrengths(sessions: StudySession[], progress: UserProgress[]): { topic: string; strength: number; sessions: number }[] {
  const topicMap = new Map<string, { totalScore: number; sessionCount: number; progressCount: number }>();

  sessions.forEach(session => {
    const key = `${session.subjectId} - ${session.topicId}`;
    const existing = topicMap.get(key) || { totalScore: 0, sessionCount: 0, progressCount: 0 };
    existing.sessionCount++;
    topicMap.set(key, existing);
  });

  progress.forEach(p => {
    const key = `${p.subjectId} - ${p.topicId}`;
    const existing = topicMap.get(key) || { totalScore: 0, sessionCount: 0, progressCount: 0 };
    existing.totalScore += p.progressPercentage;
    existing.progressCount++;
    topicMap.set(key, existing);
  });

  return Array.from(topicMap.entries())
    .map(([topic, data]) => ({
      topic,
      strength: data.progressCount > 0 ? Math.round(data.totalScore / data.progressCount) : 0,
      sessions: data.sessionCount
    }))
    .sort((a, b) => b.strength - a.strength)
    .slice(0, 10);
}

function calculateStudyPatterns(sessions: StudySession[]): { hour: number; sessions: number }[] {
  const hourCounts = new Array(24).fill(0);

  sessions.forEach(session => {
    const hour = new Date(session.startTime).getHours();
    hourCounts[hour]++;
  });

  return hourCounts.map((count, hour) => ({ hour, sessions: count }));
}

function calculateSubjectDistribution(sessions: StudySession[]): { subject: string; hours: number; percentage: number }[] {
  const subjectHours = new Map<string, number>();
  let totalHours = 0;

  sessions.forEach(session => {
    const hours = (session.duration || 0) / 60;
    totalHours += hours;
    subjectHours.set(session.subjectId, (subjectHours.get(session.subjectId) || 0) + hours);
  });

  return Array.from(subjectHours.entries())
    .map(([subject, hours]) => ({
      subject,
      hours: Math.round(hours * 10) / 10,
      percentage: totalHours > 0 ? Math.round((hours / totalHours) * 100) : 0
    }))
    .sort((a, b) => b.hours - a.hours);
}

function calculatePerformanceTrend(progress: UserProgress[]): { date: string; score: number }[] {
  const last30Days = progress
    .filter(p => {
      const progressDate = new Date(p.lastStudied);
      const thirtyDaysAgo = new Date(Date.now() - 30 * 24 * 60 * 60 * 1000);
      return progressDate >= thirtyDaysAgo;
    })
    .sort((a, b) => new Date(a.lastStudied).getTime() - new Date(b.lastStudied).getTime())
    .slice(-10); // Last 10 entries

  return last30Days.map(p => ({
    date: new Date(p.lastStudied).toLocaleDateString(),
    score: p.progressPercentage
  }));
}

function generateChallenges(progress: UserProgress[], sessions: StudySession[]): { id: string; title: string; description: string; difficulty: 'easy' | 'medium' | 'hard' }[] {
  const challenges = [];

  // Find weak topics
  const weakTopics = progress
    .filter(p => p.progressPercentage < 70)
    .sort((a, b) => a.progressPercentage - b.progressPercentage)
    .slice(0, 3);

  weakTopics.forEach((topic, index) => {
    challenges.push({
      id: `weak_topic_${index}`,
      title: `Master ${topic.topicId}`,
      description: `You've logged ${topic.progressPercentage}% progress in ${topic.subjectId} - ${topic.topicId}. Continue studying this topic.`,
      difficulty: topic.progressPercentage < 40 ? 'hard' as const : 'medium' as const
    });
  });

  // Study streak challenge
  const streak = calculateStreak(sessions);
  if (streak < 7) {
    challenges.push({
      id: 'study_streak',
      title: `Build a ${7 - streak} Day Study Streak`,
      description: `You're ${streak} days into your study streak. Keep going to reach 7 days!`,
      difficulty: 'easy' as const
    });
  }

  // Subject diversity challenge
  const subjects = new Set(sessions.map(s => s.subjectId));
  if (subjects.size < 3) {
    challenges.push({
      id: 'subject_diversity',
      title: 'Explore New Subjects',
      description: `You've studied ${subjects.size} subjects. Try exploring different areas to broaden your knowledge!`,
      difficulty: 'medium' as const
    });
  }

  return challenges.slice(0, 5);
}

export default calculateAnalytics;