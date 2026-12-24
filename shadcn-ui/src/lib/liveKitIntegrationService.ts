import { apiFetch, apiUrl } from './api';

export interface LiveKitAdmission {
  sessionId: string;
  roomName: string;
  wsUrl: string;
  token: string;
  role: 'tutor' | 'moderator' | 'learner';
  expiresAtUtc: string;
  participantIdentity: string;
}

function isLiveKitAdmission(value: unknown): value is LiveKitAdmission {
  if (typeof value !== 'object' || value === null) {
    return false;
  }

  const admission = value as Record<string, unknown>;
  return typeof admission.sessionId === 'string'
    && typeof admission.roomName === 'string'
    && typeof admission.wsUrl === 'string'
    && typeof admission.token === 'string'
    && (admission.role === 'tutor' || admission.role === 'moderator' || admission.role === 'learner')
    && typeof admission.expiresAtUtc === 'string'
    && typeof admission.participantIdentity === 'string';
}

export class LiveKitIntegrationService {
  private static instance: LiveKitIntegrationService;

  static getInstance(): LiveKitIntegrationService {
    if (!LiveKitIntegrationService.instance) {
      LiveKitIntegrationService.instance = new LiveKitIntegrationService();
    }
    return LiveKitIntegrationService.instance;
  }

  async requestAdmission(sessionId: string): Promise<LiveKitAdmission> {
    if (!sessionId.trim()) {
      throw new Error('A classroom session ID is required for LiveKit admission.');
    }

    const response = await apiFetch(
      apiUrl(`/api/v1/classroom/sessions/${encodeURIComponent(sessionId)}/admission`),
      { method: 'POST', headers: { Accept: 'application/json' } }
    );
    if (!response.ok) {
      throw new Error(`LiveKit admission was rejected by the classroom service (${response.status}).`);
    }

    const payload: unknown = await response.json();
    const expiresAt = isLiveKitAdmission(payload) ? Date.parse(payload.expiresAtUtc) : Number.NaN;
    if (!isLiveKitAdmission(payload)
      || payload.sessionId.toLowerCase() !== sessionId.toLowerCase()
      || !payload.roomName.trim()
      || !payload.token.trim()
      || !payload.participantIdentity.trim()
      || !Number.isFinite(expiresAt)
      || expiresAt <= Date.now()) {
      throw new Error('The classroom service returned an invalid or expired LiveKit admission.');
    }

    let wsUrl: URL;
    try {
      wsUrl = new URL(payload.wsUrl);
    } catch {
      throw new Error('The classroom service returned an invalid LiveKit URL.');
    }

    if (wsUrl.protocol !== 'wss:' && !(import.meta.env.DEV && wsUrl.protocol === 'ws:')) {
      throw new Error('The classroom service returned an unsupported LiveKit URL.');
    }

    return payload;
  }
}

export const liveKitIntegrationService = LiveKitIntegrationService.getInstance();
