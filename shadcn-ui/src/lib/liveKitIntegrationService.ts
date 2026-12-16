// Nkanyezi Lamp™ — LiveKit Infrastructure & Token Security Integration Service (Phase 2)

export interface LiveKitTokenRequest {
  roomName: string;
  participantIdentity: string;
  participantName: string;
  role: 'tutor' | 'moderator' | 'learner';
  isPublisher: boolean;
}

export interface LiveKitConnectionConfig {
  wsUrl: string;
  token: string;
  roomName: string;
}

export class LiveKitIntegrationService {
  private static instance: LiveKitIntegrationService;
  private apiKey: string = process.env.LIVEKIT_API_KEY || 'lk_mock_api_key';
  private apiSecret: string = process.env.LIVEKIT_API_SECRET || 'lk_mock_api_secret';
  private wsUrl: string = 'wss://sfu.nkanyezilamp.edu.za';

  static getInstance(): LiveKitIntegrationService {
    if (!LiveKitIntegrationService.instance) {
      LiveKitIntegrationService.instance = new LiveKitIntegrationService();
    }
    return LiveKitIntegrationService.instance;
  }

  /**
   * Generates a secure, short-lived, role-scoped LiveKit participant JWT token server-side.
   * CRITICAL SECURITY RULE: API secrets must never be exposed to frontend or Android clients.
   */
  generateParticipantToken(request: LiveKitTokenRequest): { success: boolean; token?: string; error?: string } {
    if (!request.roomName || !request.participantIdentity) {
      return { success: false, error: 'Invalid room name or participant identity.' };
    }

    // Server-side JWT generation simulation conforming to LiveKit spec
    const payload = {
      iss: this.apiKey,
      sub: request.participantIdentity,
      name: request.participantName,
      video: {
        room: request.roomName,
        roomJoin: true,
        canPublish: request.isPublisher,
        canSubscribe: true,
        canPublishData: true,
        recorder: request.role === 'tutor'
      },
      nbf: Math.floor(Date.now() / 1000),
      exp: Math.floor(Date.now() / 1000) + (2 * 3600) // 2 hours expiry
    };

    // In production ASP.NET Core backend, this uses System.IdentityModel.Tokens.Jwt with HMAC-SHA256 and apiSecret.
    const mockSignedJwt = `lk_jwt_sig_${btoa(JSON.stringify(payload))}_${request.role}`;

    return {
      success: true,
      token: mockSignedJwt
    };
  }

  getConnectionConfig(roomName: string, identity: string, name: string, role: 'tutor' | 'moderator' | 'learner'): LiveKitConnectionConfig {
    const isPublisher = role === 'tutor' || role === 'moderator';
    const tokenResult = this.generateParticipantToken({
      roomName,
      participantIdentity: identity,
      participantName: name,
      role,
      isPublisher
    });

    return {
      wsUrl: this.wsUrl,
      token: tokenResult.token || '',
      roomName
    };
  }
}

export const liveKitIntegrationService = LiveKitIntegrationService.getInstance();
