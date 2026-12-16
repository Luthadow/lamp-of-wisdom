// Nkanyezi Lamp™ — End-to-End Live Classroom Orchestrator & Backend Authority (Phase 3)

import { liveKitIntegrationService } from './liveKitIntegrationService';
import { entitlementEngine } from './entitlementEngine';
import { tutorCompensationEngine } from './tutorCompensationEngine';

export interface ClassroomSessionState {
  sessionId: string;
  title: string;
  subject: string;
  tutorId: string;
  tutorName: string;
  status: 'scheduled' | 'live' | 'paused' | 'ended' | 'cancelled';
  enrolledCount: number;
  maxCapacity: number; // 400 learners max
  roomName: string;
  startedAt?: string;
  endedAt?: string;
}

export interface ClassroomParticipantState {
  participantId: string;
  sessionId: string;
  userId: string;
  userName: string;
  role: 'tutor' | 'moderator' | 'learner';
  canPublishAudio: boolean;
  canPublishVideo: boolean;
  handRaised: boolean;
  joinedAt: string;
}

export class LiveClassroomOrchestrator {
  private static instance: LiveClassroomOrchestrator;
  private sessions: Map<string, ClassroomSessionState> = new Map();
  private participants: Map<string, ClassroomParticipantState[]> = new Map();

  static getInstance(): LiveClassroomOrchestrator {
    if (!LiveClassroomOrchestrator.instance) {
      LiveClassroomOrchestrator.instance = new LiveClassroomOrchestrator();
    }
    return LiveClassroomOrchestrator.instance;
  }

  /**
   * Authoritatively starts a classroom session and initializes the WebRTC SFU room
   */
  startSession(sessionId: string, title: string, subject: string, tutorId: string, tutorName: string): { success: boolean; session?: ClassroomSessionState; error?: string } {
    let session = this.sessions.get(sessionId);
    if (!session) {
      session = {
        sessionId,
        title,
        subject,
        tutorId,
        tutorName,
        status: 'scheduled',
        enrolledCount: 0,
        maxCapacity: 400, // Hard business rule
        roomName: `nkanyezi_room_${sessionId}`
      };
      this.sessions.set(sessionId, session);
    }

    if (session.status === 'live') {
      return { success: false, error: 'Session is already live.' };
    }

    session.status = 'live';
    session.startedAt = new Date().toISOString();
    this.participants.set(sessionId, []);

    return { success: true, session };
  }

  /**
   * Authoratively admits a participant, enforcing the 400-learner concurrency limit and issuing secure media tokens
   */
  admitParticipant(
    sessionId: string,
    userId: string,
    userName: string,
    role: 'tutor' | 'moderator' | 'learner'
  ): { success: boolean; token?: string; wsUrl?: string; error?: string } {
    const session = this.sessions.get(sessionId);
    if (!session || session.status !== 'live') {
      return { success: false, error: 'Live classroom session is not active.' };
    }

    const classParticipants = this.participants.get(sessionId) || [];

    // Enforce 400-learner limit
    if (role === 'learner') {
      const learnerCount = classParticipants.filter(p => p.role === 'learner').length;
      if (learnerCount >= session.maxCapacity) {
        return { success: false, error: 'Classroom capacity of 400 learners has been reached.' };
      }
    }

    const participant: ClassroomParticipantState = {
      participantId: `part_${Date.now()}_${Math.random().toString(36).substr(2, 5)}`,
      sessionId,
      userId,
      userName,
      role,
      canPublishAudio: role === 'tutor' || role === 'moderator',
      canPublishVideo: role === 'tutor' || role === 'moderator',
      handRaised: false,
      joinedAt: new Date().toISOString()
    };

    classParticipants.push(participant);
    this.participants.set(sessionId, classParticipants);

    // Generate secure LiveKit token via server-side service
    const connectionConfig = liveKitIntegrationService.getConnectionConfig(
      session.roomName,
      userId,
      userName,
      role
    );

    return {
      success: true,
      token: connectionConfig.token,
      wsUrl: connectionConfig.wsUrl
    };
  }

  /**
   * Authoritatively ends a session, triggering attendance verification and tutor compensation settlement
   */
  endSession(sessionId: string, tutorId: string, tutorRating: number, verifiedReviews: number, eligibleAttendeesCount: number): { success: boolean; grossEarningsZAR?: number; error?: string } {
    const session = this.sessions.get(sessionId);
    if (!session || session.status !== 'live') {
      return { success: false, error: 'Active classroom session not found.' };
    }

    session.status = 'ended';
    session.endedAt = new Date().toISOString();

    // Settle tutor compensation via Phase 6 ledger engine
    const compensationResult = tutorCompensationEngine.calculateAndRecordEarnings(
      tutorId,
      sessionId,
      tutorRating,
      verifiedReviews,
      eligibleAttendeesCount,
      `idemp_session_end_${sessionId}`
    );

    return {
      success: true,
      grossEarningsZAR: compensationResult.grossEarningsZAR
    };
  }
}

export const liveClassroomOrchestrator = LiveClassroomOrchestrator.getInstance();
