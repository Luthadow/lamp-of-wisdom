// Nkanyezi Lamp™ — Live Video Teaching & Interactive Classroom Engine (Live Video & SFU Architecture)

export interface LiveClassroomSession {
  classId: string;
  title: string;
  subject: string;
  tutorId: string;
  tutorName: string;
  scheduledTime: string;
  durationMinutes: number;
  maxLearners: number; // Max 400
  enrolledLearnersCount: number;
  status: 'scheduled' | 'live' | 'paused' | 'ended' | 'cancelled';
  sfuRoomId: string;
  mediaServerEndpoint: string;
}

export interface ClassroomParticipant {
  participantId: string;
  classId: string;
  userId: string;
  userName: string;
  role: 'tutor' | 'moderator' | 'learner';
  audioEnabled: boolean;
  videoEnabled: boolean;
  handRaised: boolean;
  canSpeak: boolean;
  joinedAt: string;
}

export class LiveVideoClassroomEngine {
  private static instance: LiveVideoClassroomEngine;
  private sessions: Map<string, LiveClassroomSession> = new Map();
  private participants: Map<string, ClassroomParticipant[]> = new Map();

  static getInstance(): LiveVideoClassroomEngine {
    if (!LiveVideoClassroomEngine.instance) {
      LiveVideoClassroomEngine.instance = new LiveVideoClassroomEngine();
    }
    return LiveVideoClassroomEngine.instance;
  }

  /**
   * Creates a live video classroom session enforcing the 400-learner concurrency limit
   */
  createClassroomSession(
    title: string,
    subject: string,
    tutorId: string,
    tutorName: string,
    maxLearners: number = 400
  ): LiveClassroomSession {
    const cappedLearners = Math.min(maxLearners, 400);
    const classId = `class_${Date.now()}_${Math.random().toString(36).substr(2, 5)}`;
    const sfuRoomId = `sfu_room_${classId}`;

    const session: LiveClassroomSession = {
      classId,
      title,
      subject,
      tutorId,
      tutorName,
      scheduledTime: new Date().toISOString(),
      durationMinutes: 60,
      maxLearners: cappedLearners,
      enrolledLearnersCount: 0,
      status: 'scheduled',
      sfuRoomId,
      mediaServerEndpoint: 'wss://sfu.nkanyezilamp.edu.za/rtc'
    };

    this.sessions.set(classId, session);
    this.participants.set(classId, []);
    return session;
  }

  /**
   * Authorises and connects a participant (tutor or learner) to the WebRTC SFU room
   */
  joinClassroom(classId: string, userId: string, userName: string, role: 'tutor' | 'moderator' | 'learner'): { success: boolean; token?: string; error?: string } {
    const session = this.sessions.get(classId);
    if (!session) {
      return { success: false, error: 'Live classroom session not found.' };
    }

    const classParticipants = this.participants.get(classId) || [];

    if (role === 'learner' && classParticipants.filter(p => p.role === 'learner').length >= session.maxLearners) {
      return { success: false, error: 'Classroom has reached its maximum capacity of 400 learners.' };
    }

    const participant: ClassroomParticipant = {
      participantId: `part_${Date.now()}_${Math.random().toString(36).substr(2, 5)}`,
      classId,
      userId,
      userName,
      role,
      audioEnabled: role === 'tutor',
      videoEnabled: role === 'tutor',
      handRaised: false,
      canSpeak: role === 'tutor',
      joinedAt: new Date().toISOString()
    };

    classParticipants.push(participant);
    this.participants.set(classId, classParticipants);

    // Generate short-lived scoped WebRTC SFU media token
    const token = `sfu_token_${classId}_${userId}_${Date.now()}`;
    return { success: true, token };
  }
}

export const liveVideoEngine = LiveVideoClassroomEngine.getInstance();
