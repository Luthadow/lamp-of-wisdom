// Nkanyezi Lamp™ — Competition & Live-Class Credit Integration Engine (Phase 5)

export interface LiveClassSession {
  sessionId: string;
  title: string;
  subject: string;
  tutorId: string;
  tutorRating: number;
  scheduledTime: string;
  durationMinutes: number;
  maxCapacity: number; // 400 learners max
  enrolledCount: number;
  verifiedAttendeesCount: number;
  status: 'scheduled' | 'live' | 'completed' | 'cancelled';
}

export interface LiveAttendanceRecord {
  attendanceId: string;
  sessionId: string;
  learnerId: string;
  joinTime: string;
  leaveTime?: string;
  cumulativeMinutes: number;
  eligibleForCreditDeduction: boolean; // 30+ min threshold for 60-min session
  creditedToTutor: boolean;
}

export interface CompetitionEntry {
  entryId: string;
  competitionId: string;
  learnerId: string;
  entryType: 'match_entry' | 'practice_challenge';
  status: 'registered' | 'active' | 'completed' | 'cancelled';
  score?: number;
  timestamp: string;
}

export class LiveCompetitionEngine {
  private static instance: LiveCompetitionEngine;
  private sessions: Map<string, LiveClassSession> = new Map();
  private attendanceLedger: LiveAttendanceRecord[] = [];
  private competitionEntries: CompetitionEntry[] = [];

  static getInstance(): LiveCompetitionEngine {
    if (!LiveCompetitionEngine.instance) {
      LiveCompetitionEngine.instance = new LiveCompetitionEngine();
    }
    return LiveCompetitionEngine.instance;
  }

  /**
   * Enrolls a learner into a live class enforcing the 400-learner concurrency limit
   */
  enrolInLiveClass(sessionId: string, learnerId: string): { success: boolean; message: string } {
    let session = this.sessions.get(sessionId);
    if (!session) {
      // Create sample session if not found
      session = {
        sessionId,
        title: 'Masterclass: Advanced Calculus & Functions',
        subject: 'Mathematics',
        tutorId: 'tutor_01',
        tutorRating: 4.85,
        scheduledTime: new Date().toISOString(),
        durationMinutes: 60,
        maxCapacity: 400,
        enrolledCount: 150,
        verifiedAttendeesCount: 0,
        status: 'scheduled'
      };
      this.sessions.set(sessionId, session);
    }

    if (session.enrolledCount >= session.maxCapacity) {
      return { success: false, message: 'Live class session has reached maximum capacity of 400 learners.' };
    }

    session.enrolledCount += 1;
    return { success: true, message: 'Successfully enrolled in live class.' };
  }

  /**
   * Verifies learner attendance against the 30-minute threshold for credit consumption & tutor payment
   */
  verifyAttendance(sessionId: string, learnerId: string, cumulativeMinutes: number): LiveAttendanceRecord {
    const eligible = cumulativeMinutes >= 30; // 30 min threshold for 60 min session
    const record: LiveAttendanceRecord = {
      attendanceId: `att_${Date.now()}_${Math.random().toString(36).substr(2, 5)}`,
      sessionId,
      learnerId,
      joinTime: new Date().toISOString(),
      cumulativeMinutes,
      eligibleForCreditDeduction: eligible,
      creditedToTutor: eligible
    };

    this.attendanceLedger.push(record);
    return record;
  }

  /**
   * Creates a competition match entry or practice challenge
   */
  enterCompetition(competitionId: string, learnerId: string, entryType: 'match_entry' | 'practice_challenge'): { success: boolean; entryId?: string; message: string } {
    const entry: CompetitionEntry = {
      entryId: `comp_${Date.now()}_${Math.random().toString(36).substr(2, 5)}`,
      competitionId,
      learnerId,
      entryType,
      status: 'active',
      timestamp: new Date().toISOString()
    };

    this.competitionEntries.push(entry);
    return { success: true, entryId: entry.entryId, message: 'Successfully entered competition.' };
  }
}

export const liveCompetitionEngine = LiveCompetitionEngine.getInstance();
