// Comprehensive Gamification System for Lamp Of Wisdom
export interface UserLevel {
  level: number;
  title: string;
  xpRequired: number;
  xpToNext: number;
  benefits: string[];
  icon: string;
}

export interface Achievement {
  id: string;
  title: string;
  description: string;
  icon: string;
  category: 'study' | 'social' | 'streak' | 'mastery' | 'special';
  rarity: 'common' | 'rare' | 'epic' | 'legendary';
  xpReward: number;
  requirements: AchievementRequirement[];
  unlockedAt?: string;
  progress?: number;
  maxProgress?: number;
}

export interface AchievementRequirement {
  type: 'study_hours' | 'streak_days' | 'questions_answered' | 'subjects_studied' | 'perfect_scores' | 'help_others';
  target: number;
  current?: number;
}

export interface StudyStreak {
  currentStreak: number;
  longestStreak: number;
  lastStudyDate: string;
  streakStartDate: string;
  streakHistory: Array<{
    date: string;
    studyMinutes: number;
    subjectsStudied: string[];
  }>;
}

export interface LeaderboardEntry {
  userId: string;
  username: string;
  avatar?: string;
  totalXP: number;
  level: number;
  weeklyXP: number;
  monthlyXP: number;
  achievements: number;
  streak: number;
  rank: number;
  badge?: string;
}

export interface StudyChallenge {
  id: string;
  title: string;
  description: string;
  type: 'daily' | 'weekly' | 'monthly' | 'special';
  category: 'time' | 'accuracy' | 'streak' | 'variety' | 'social';
  difficulty: 'easy' | 'medium' | 'hard';
  startDate: string;
  endDate: string;
  requirements: ChallengeRequirement[];
  rewards: ChallengeReward[];
  participants: number;
  completed: boolean;
  progress?: number;
  maxProgress?: number;
}

export interface ChallengeRequirement {
  type: 'study_minutes' | 'questions_correct' | 'subjects_covered' | 'streak_days' | 'help_peers';
  target: number;
  description: string;
}

export interface ChallengeReward {
  type: 'xp' | 'badge' | 'title' | 'avatar' | 'special';
  value: number | string;
  description: string;
}

export interface UserStats {
  totalXP: number;
  level: number;
  studyHours: number;
  questionsAnswered: number;
  correctAnswers: number;
  accuracy: number;
  subjectsStudied: string[];
  achievementsUnlocked: number;
  currentStreak: number;
  longestStreak: number;
  weeklyGoalProgress: number;
  monthlyGoalProgress: number;
  favoriteSubject: string;
  studyTimeToday: number;
  studyTimeThisWeek: number;
  studyTimeThisMonth: number;
}

export interface Reward {
  id: string;
  type: 'xp' | 'achievement' | 'badge' | 'title' | 'avatar' | 'special';
  title: string;
  description: string;
  value: number | string;
  icon: string;
  rarity: 'common' | 'rare' | 'epic' | 'legendary';
  earnedAt: string;
}

export class GamificationSystem {
  private static instance: GamificationSystem;
  private userStats: Map<string, UserStats> = new Map();
  private userAchievements: Map<string, Achievement[]> = new Map();
  private userStreaks: Map<string, StudyStreak> = new Map();
  private activeChallenges: StudyChallenge[] = [];
  private leaderboard: LeaderboardEntry[] = [];

  static getInstance(): GamificationSystem {
    if (!GamificationSystem.instance) {
      GamificationSystem.instance = new GamificationSystem();
    }
    return GamificationSystem.instance;
  }

  constructor() {
    this.initializeSystem();
  }

  private initializeSystem(): void {
    this.generateDailyChallenges();
    this.generateWeeklyChallenges();
    this.generateMonthlyChallenges();
  }

  // XP and Leveling System
  calculateUserLevel(totalXP: number): UserLevel {
    const levels: UserLevel[] = [
      { level: 1, title: 'Curious Learner', xpRequired: 0, xpToNext: 100, benefits: ['Basic features'], icon: '🌱' },
      { level: 2, title: 'Eager Student', xpRequired: 100, xpToNext: 200, benefits: ['Voice tutor access'], icon: '📚' },
      { level: 3, title: 'Dedicated Scholar', xpRequired: 300, xpToNext: 300, benefits: ['Custom study plans'], icon: '🎓' },
      { level: 4, title: 'Knowledge Seeker', xpRequired: 600, xpToNext: 400, benefits: ['Advanced analytics'], icon: '🔍' },
      { level: 5, title: 'Wisdom Apprentice', xpRequired: 1000, xpToNext: 500, benefits: ['Peer tutoring'], icon: '🧙‍♂️' },
      { level: 6, title: 'Study Master', xpRequired: 1500, xpToNext: 600, benefits: ['Question creation'], icon: '👨‍🏫' },
      { level: 7, title: 'Academic Guru', xpRequired: 2100, xpToNext: 700, benefits: ['Mentor status'], icon: '🏆' },
      { level: 8, title: 'Enlightened Mind', xpRequired: 2800, xpToNext: 800, benefits: ['Special challenges'], icon: '💡' },
      { level: 9, title: 'Wisdom Guardian', xpRequired: 3600, xpToNext: 900, benefits: ['Leadership roles'], icon: '🛡️' },
      { level: 10, title: 'Lamp Master', xpRequired: 4500, xpToNext: 1000, benefits: ['All features unlocked'], icon: '🏮' }
    ];

    for (let i = levels.length - 1; i >= 0; i--) {
      if (totalXP >= levels[i].xpRequired) {
        const currentLevel = levels[i];
        const nextLevel = levels[i + 1];
        
        return {
          ...currentLevel,
          xpToNext: nextLevel ? nextLevel.xpRequired - totalXP : 0
        };
      }
    }

    return levels[0];
  }

  awardXP(userId: string, amount: number, reason: string): Reward[] {
    const stats = this.getUserStats(userId);
    stats.totalXP += amount;
    
    const oldLevel = this.calculateUserLevel(stats.totalXP - amount);
    const newLevel = this.calculateUserLevel(stats.totalXP);
    
    const rewards: Reward[] = [{
      id: `xp_${Date.now()}`,
      type: 'xp',
      title: `+${amount} XP`,
      description: reason,
      value: amount,
      icon: '⭐',
      rarity: 'common',
      earnedAt: new Date().toISOString()
    }];

    // Level up reward
    if (newLevel.level > oldLevel.level) {
      rewards.push({
        id: `levelup_${Date.now()}`,
        type: 'badge',
        title: 'Level Up!',
        description: `Reached ${newLevel.title} (Level ${newLevel.level})`,
        value: newLevel.level,
        icon: '🎉',
        rarity: 'rare',
        earnedAt: new Date().toISOString()
      });
      
      stats.level = newLevel.level;
    }

    this.userStats.set(userId, stats);
    this.checkAchievements(userId);
    
    return rewards;
  }

  // Achievement System
  private getAvailableAchievements(): Achievement[] {
    return [
      // Study Achievements
      {
        id: 'first_study',
        title: 'First Steps',
        description: 'Complete your first study session',
        icon: '👶',
        category: 'study',
        rarity: 'common',
        xpReward: 50,
        requirements: [{ type: 'study_hours', target: 0.5 }]
      },
      {
        id: 'study_marathon',
        title: 'Study Marathon',
        description: 'Study for 10 hours total',
        icon: '🏃‍♂️',
        category: 'study',
        rarity: 'rare',
        xpReward: 200,
        requirements: [{ type: 'study_hours', target: 10 }]
      },
      {
        id: 'knowledge_hunter',
        title: 'Knowledge Hunter',
        description: 'Answer 100 questions correctly',
        icon: '🎯',
        category: 'study',
        rarity: 'rare',
        xpReward: 300,
        requirements: [{ type: 'questions_answered', target: 100 }]
      },
      
      // Streak Achievements
      {
        id: 'consistent_learner',
        title: 'Consistent Learner',
        description: 'Maintain a 7-day study streak',
        icon: '🔥',
        category: 'streak',
        rarity: 'rare',
        xpReward: 250,
        requirements: [{ type: 'streak_days', target: 7 }]
      },
      {
        id: 'dedication_master',
        title: 'Dedication Master',
        description: 'Maintain a 30-day study streak',
        icon: '💎',
        category: 'streak',
        rarity: 'epic',
        xpReward: 500,
        requirements: [{ type: 'streak_days', target: 30 }]
      },
      
      // Mastery Achievements
      {
        id: 'perfectionist',
        title: 'Perfectionist',
        description: 'Score 100% on 10 different quizzes',
        icon: '💯',
        category: 'mastery',
        rarity: 'epic',
        xpReward: 400,
        requirements: [{ type: 'perfect_scores', target: 10 }]
      },
      {
        id: 'subject_explorer',
        title: 'Subject Explorer',
        description: 'Study 5 different subjects',
        icon: '🗺️',
        category: 'mastery',
        rarity: 'rare',
        xpReward: 300,
        requirements: [{ type: 'subjects_studied', target: 5 }]
      },
      
      // Social Achievements
      {
        id: 'helpful_peer',
        title: 'Helpful Peer',
        description: 'Help 10 other students',
        icon: '🤝',
        category: 'social',
        rarity: 'rare',
        xpReward: 350,
        requirements: [{ type: 'help_others', target: 10 }]
      },
      
      // Special Achievements
      {
        id: 'early_bird',
        title: 'Early Bird',
        description: 'Study before 7 AM for 5 days',
        icon: '🌅',
        category: 'special',
        rarity: 'epic',
        xpReward: 300,
        requirements: [{ type: 'study_hours', target: 2.5 }] // Simplified for demo
      },
      {
        id: 'night_owl',
        title: 'Night Owl',
        description: 'Study after 10 PM for 5 days',
        icon: '🦉',
        category: 'special',
        rarity: 'epic',
        xpReward: 300,
        requirements: [{ type: 'study_hours', target: 2.5 }] // Simplified for demo
      },
      {
        id: 'lamp_master',
        title: 'Lamp Master',
        description: 'Unlock all features of Lamp Of Wisdom',
        icon: '🏮',
        category: 'special',
        rarity: 'legendary',
        xpReward: 1000,
        requirements: [
          { type: 'study_hours', target: 100 },
          { type: 'streak_days', target: 30 },
          { type: 'subjects_studied', target: 10 }
        ]
      }
    ];
  }

  checkAchievements(userId: string): Achievement[] {
    const stats = this.getUserStats(userId);
    const userAchievements = this.getUserAchievements(userId);
    const unlockedAchievementIds = userAchievements.map(a => a.id);
    const newAchievements: Achievement[] = [];

    for (const achievement of this.getAvailableAchievements()) {
      if (unlockedAchievementIds.includes(achievement.id)) continue;

      let requirementsMet = true;
      let totalProgress = 0;
      let maxProgress = 0;

      for (const requirement of achievement.requirements) {
        let currentValue = 0;
        
        switch (requirement.type) {
          case 'study_hours':
            currentValue = stats.studyHours;
            break;
          case 'streak_days':
            currentValue = stats.currentStreak;
            break;
          case 'questions_answered':
            currentValue = stats.correctAnswers;
            break;
          case 'subjects_studied':
            currentValue = stats.subjectsStudied.length;
            break;
          case 'perfect_scores':
            currentValue = Math.floor(stats.correctAnswers / 10); // Simplified
            break;
          case 'help_others':
            currentValue = 0; // Would track peer help
            break;
        }

        requirement.current = currentValue;
        totalProgress += Math.min(currentValue, requirement.target);
        maxProgress += requirement.target;

        if (currentValue < requirement.target) {
          requirementsMet = false;
        }
      }

      if (requirementsMet) {
        const unlockedAchievement = {
          ...achievement,
          unlockedAt: new Date().toISOString(),
          progress: maxProgress,
          maxProgress
        };
        
        newAchievements.push(unlockedAchievement);
        userAchievements.push(unlockedAchievement);
        
        // Award XP for achievement
        this.awardXP(userId, achievement.xpReward, `Achievement: ${achievement.title}`);
      } else {
        // Update progress for incomplete achievements
        achievement.progress = totalProgress;
        achievement.maxProgress = maxProgress;
      }
    }

    this.userAchievements.set(userId, userAchievements);
    return newAchievements;
  }

  // Study Streak System
  updateStudyStreak(userId: string, studyMinutes: number, subjectsStudied: string[]): StudyStreak {
    const today = new Date().toDateString();
    const streak = this.userStreaks.get(userId) || {
      currentStreak: 0,
      longestStreak: 0,
      lastStudyDate: '',
      streakStartDate: today,
      streakHistory: []
    };

    const yesterday = new Date();
    yesterday.setDate(yesterday.getDate() - 1);
    const yesterdayStr = yesterday.toDateString();

    if (streak.lastStudyDate === today) {
      // Already studied today, update the record
      const todayRecord = streak.streakHistory.find(h => h.date === today);
      if (todayRecord) {
        todayRecord.studyMinutes += studyMinutes;
        todayRecord.subjectsStudied = [...new Set([...todayRecord.subjectsStudied, ...subjectsStudied])];
      }
    } else if (streak.lastStudyDate === yesterdayStr || streak.lastStudyDate === '') {
      // Continue or start streak
      if (streak.lastStudyDate === yesterdayStr) {
        streak.currentStreak++;
      } else {
        streak.currentStreak = 1;
        streak.streakStartDate = today;
      }
      
      streak.lastStudyDate = today;
      streak.streakHistory.push({
        date: today,
        studyMinutes,
        subjectsStudied: [...subjectsStudied]
      });
      
      if (streak.currentStreak > streak.longestStreak) {
        streak.longestStreak = streak.currentStreak;
      }
    } else {
      // Streak broken, restart
      streak.currentStreak = 1;
      streak.lastStudyDate = today;
      streak.streakStartDate = today;
      streak.streakHistory.push({
        date: today,
        studyMinutes,
        subjectsStudied: [...subjectsStudied]
      });
    }

    // Keep only last 100 days of history
    streak.streakHistory = streak.streakHistory.slice(-100);

    this.userStreaks.set(userId, streak);
    
    // Update user stats
    const stats = this.getUserStats(userId);
    stats.currentStreak = streak.currentStreak;
    stats.longestStreak = streak.longestStreak;
    this.userStats.set(userId, stats);

    return streak;
  }

  // Challenge System
  private generateDailyChallenges(): void {
    const dailyChallenges: StudyChallenge[] = [
      {
        id: 'daily_study_30',
        title: 'Daily Dedication',
        description: 'Study for at least 30 minutes today',
        type: 'daily',
        category: 'time',
        difficulty: 'easy',
        startDate: new Date().toISOString(),
        endDate: new Date(Date.now() + 24 * 60 * 60 * 1000).toISOString(),
        requirements: [{ type: 'study_minutes', target: 30, description: 'Study for 30 minutes' }],
        rewards: [
          { type: 'xp', value: 50, description: '+50 XP' },
          { type: 'badge', value: 'Daily Achiever', description: 'Daily Achiever badge' }
        ],
        participants: 0,
        completed: false
      },
      {
        id: 'daily_accuracy_80',
        title: 'Accuracy Master',
        description: 'Achieve 80% accuracy on 10 questions',
        type: 'daily',
        category: 'accuracy',
        difficulty: 'medium',
        startDate: new Date().toISOString(),
        endDate: new Date(Date.now() + 24 * 60 * 60 * 1000).toISOString(),
        requirements: [{ type: 'questions_correct', target: 8, description: 'Answer 8 out of 10 questions correctly' }],
        rewards: [
          { type: 'xp', value: 75, description: '+75 XP' },
          { type: 'title', value: 'Sharp Shooter', description: 'Sharp Shooter title' }
        ],
        participants: 0,
        completed: false
      }
    ];

    this.activeChallenges.push(...dailyChallenges);
  }

  private generateWeeklyChallenges(): void {
    const weekStart = new Date();
    weekStart.setDate(weekStart.getDate() - weekStart.getDay());
    const weekEnd = new Date(weekStart);
    weekEnd.setDate(weekEnd.getDate() + 7);

    const weeklyChallenges: StudyChallenge[] = [
      {
        id: 'weekly_streak_7',
        title: 'Week Warrior',
        description: 'Maintain a 7-day study streak',
        type: 'weekly',
        category: 'streak',
        difficulty: 'hard',
        startDate: weekStart.toISOString(),
        endDate: weekEnd.toISOString(),
        requirements: [{ type: 'streak_days', target: 7, description: 'Study every day this week' }],
        rewards: [
          { type: 'xp', value: 200, description: '+200 XP' },
          { type: 'badge', value: 'Week Warrior', description: 'Week Warrior badge' },
          { type: 'avatar', value: 'flame_avatar', description: 'Flame avatar decoration' }
        ],
        participants: 0,
        completed: false
      },
      {
        id: 'weekly_subjects_5',
        title: 'Subject Explorer',
        description: 'Study 5 different subjects this week',
        type: 'weekly',
        category: 'variety',
        difficulty: 'medium',
        startDate: weekStart.toISOString(),
        endDate: weekEnd.toISOString(),
        requirements: [{ type: 'subjects_covered', target: 5, description: 'Study 5 different subjects' }],
        rewards: [
          { type: 'xp', value: 150, description: '+150 XP' },
          { type: 'title', value: 'Explorer', description: 'Explorer title' }
        ],
        participants: 0,
        completed: false
      }
    ];

    this.activeChallenges.push(...weeklyChallenges);
  }

  private generateMonthlyChallenges(): void {
    const monthStart = new Date();
    monthStart.setDate(1);
    const monthEnd = new Date(monthStart);
    monthEnd.setMonth(monthEnd.getMonth() + 1);

    const monthlyChallenges: StudyChallenge[] = [
      {
        id: 'monthly_hours_50',
        title: 'Study Champion',
        description: 'Study for 50 hours this month',
        type: 'monthly',
        category: 'time',
        difficulty: 'hard',
        startDate: monthStart.toISOString(),
        endDate: monthEnd.toISOString(),
        requirements: [{ type: 'study_minutes', target: 3000, description: 'Study for 50 hours (3000 minutes)' }],
        rewards: [
          { type: 'xp', value: 500, description: '+500 XP' },
          { type: 'badge', value: 'Study Champion', description: 'Study Champion badge' },
          { type: 'special', value: 'premium_features', description: '1 month premium features' }
        ],
        participants: 0,
        completed: false
      }
    ];

    this.activeChallenges.push(...monthlyChallenges);
  }

  // Leaderboard System
  updateLeaderboard(): LeaderboardEntry[] {
    const entries: LeaderboardEntry[] = [];
    
    for (const [userId, stats] of this.userStats) {
      const achievements = this.getUserAchievements(userId);
      
      entries.push({
        userId,
        username: `User${userId.slice(-4)}`, // Simplified username
        totalXP: stats.totalXP,
        level: stats.level,
        weeklyXP: stats.studyTimeThisWeek * 10, // Simplified calculation
        monthlyXP: stats.studyTimeThisMonth * 10,
        achievements: achievements.length,
        streak: stats.currentStreak,
        rank: 0 // Will be set after sorting
      });
    }

    // Sort by total XP and assign ranks
    entries.sort((a, b) => b.totalXP - a.totalXP);
    entries.forEach((entry, index) => {
      entry.rank = index + 1;
      
      // Assign special badges based on rank
      if (entry.rank === 1) entry.badge = '👑';
      else if (entry.rank === 2) entry.badge = '🥈';
      else if (entry.rank === 3) entry.badge = '🥉';
      else if (entry.rank <= 10) entry.badge = '⭐';
    });

    this.leaderboard = entries;
    return entries;
  }

  // Utility Methods
  getUserStats(userId: string): UserStats {
    if (!this.userStats.has(userId)) {
      this.userStats.set(userId, {
        totalXP: 0,
        level: 1,
        studyHours: 0,
        questionsAnswered: 0,
        correctAnswers: 0,
        accuracy: 0,
        subjectsStudied: [],
        achievementsUnlocked: 0,
        currentStreak: 0,
        longestStreak: 0,
        weeklyGoalProgress: 0,
        monthlyGoalProgress: 0,
        favoriteSubject: '',
        studyTimeToday: 0,
        studyTimeThisWeek: 0,
        studyTimeThisMonth: 0
      });
    }
    return this.userStats.get(userId)!;
  }

  getUserAchievements(userId: string): Achievement[] {
    return this.userAchievements.get(userId) || [];
  }

  getUserStreak(userId: string): StudyStreak {
    return this.userStreaks.get(userId) || {
      currentStreak: 0,
      longestStreak: 0,
      lastStudyDate: '',
      streakStartDate: new Date().toDateString(),
      streakHistory: []
    };
  }

  getActiveChallenges(): StudyChallenge[] {
    const now = new Date();
    return this.activeChallenges.filter(challenge => 
      new Date(challenge.startDate) <= now && new Date(challenge.endDate) >= now
    );
  }

  getLeaderboard(type: 'weekly' | 'monthly' | 'alltime' = 'alltime'): LeaderboardEntry[] {
    this.updateLeaderboard();
    
    switch (type) {
      case 'weekly':
        return [...this.leaderboard].sort((a, b) => b.weeklyXP - a.weeklyXP);
      case 'monthly':
        return [...this.leaderboard].sort((a, b) => b.monthlyXP - a.monthlyXP);
      default:
        return this.leaderboard;
    }
  }

  // Study Session Integration
  recordStudySession(userId: string, sessionData: {
    duration: number; // in minutes
    subject: string;
    questionsAnswered: number;
    correctAnswers: number;
    topicsStudied: string[];
  }): Reward[] {
    const stats = this.getUserStats(userId);
    
    // Update stats
    stats.studyHours += sessionData.duration / 60;
    stats.questionsAnswered += sessionData.questionsAnswered;
    stats.correctAnswers += sessionData.correctAnswers;
    stats.accuracy = stats.questionsAnswered > 0 ? (stats.correctAnswers / stats.questionsAnswered) * 100 : 0;
    
    if (!stats.subjectsStudied.includes(sessionData.subject)) {
      stats.subjectsStudied.push(sessionData.subject);
    }
    
    stats.studyTimeToday += sessionData.duration;
    stats.studyTimeThisWeek += sessionData.duration;
    stats.studyTimeThisMonth += sessionData.duration;

    // Update streak
    this.updateStudyStreak(userId, sessionData.duration, [sessionData.subject]);

    // Calculate XP rewards
    let xpEarned = 0;
    xpEarned += Math.floor(sessionData.duration / 5) * 10; // 10 XP per 5 minutes
    xpEarned += sessionData.correctAnswers * 5; // 5 XP per correct answer
    
    // Bonus XP for accuracy
    const sessionAccuracy = sessionData.questionsAnswered > 0 ? 
      (sessionData.correctAnswers / sessionData.questionsAnswered) * 100 : 0;
    
    if (sessionAccuracy >= 90) xpEarned += 50; // Bonus for high accuracy
    else if (sessionAccuracy >= 80) xpEarned += 25;

    // Award XP and check for achievements
    const rewards = this.awardXP(userId, xpEarned, 'Study session completed');
    const newAchievements = this.checkAchievements(userId);
    
    // Convert achievements to rewards
    for (const achievement of newAchievements) {
      rewards.push({
        id: achievement.id,
        type: 'achievement',
        title: achievement.title,
        description: achievement.description,
        value: achievement.title,
        icon: achievement.icon,
        rarity: achievement.rarity,
        earnedAt: achievement.unlockedAt!
      });
    }

    this.userStats.set(userId, stats);
    return rewards;
  }
}

export const gamificationSystem = GamificationSystem.getInstance();