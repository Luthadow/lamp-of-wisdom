import { apiFetch, apiUrl } from './api';
import { liveKitIntegrationService, type LiveKitAdmission } from './liveKitIntegrationService';

export interface ClassroomSessionActionResponse {
  sessionId: string;
  status: string;
}

function isClassroomSessionActionResponse(value: unknown): value is ClassroomSessionActionResponse {
  if (typeof value !== 'object' || value === null) {
    return false;
  }

  const session = value as Record<string, unknown>;
  return typeof session.sessionId === 'string' && typeof session.status === 'string';
}

export class LiveClassroomOrchestrator {
  private static instance: LiveClassroomOrchestrator;

  static getInstance(): LiveClassroomOrchestrator {
    if (!LiveClassroomOrchestrator.instance) {
      LiveClassroomOrchestrator.instance = new LiveClassroomOrchestrator();
    }
    return LiveClassroomOrchestrator.instance;
  }

  startSession(sessionId: string): Promise<ClassroomSessionActionResponse> {
    return this.postSessionAction(sessionId, 'start');
  }

  requestAdmission(sessionId: string): Promise<LiveKitAdmission> {
    return liveKitIntegrationService.requestAdmission(sessionId);
  }

  endSession(sessionId: string): Promise<ClassroomSessionActionResponse> {
    return this.postSessionAction(sessionId, 'end');
  }

  cancelSession(sessionId: string): Promise<ClassroomSessionActionResponse> {
    return this.postSessionAction(sessionId, 'cancel');
  }

  private async postSessionAction(
    sessionId: string,
    action: 'start' | 'end' | 'cancel'
  ): Promise<ClassroomSessionActionResponse> {
    if (!sessionId.trim()) {
      throw new Error('A classroom session ID is required.');
    }

    const response = await apiFetch(
      apiUrl(`/api/v1/classroom/sessions/${encodeURIComponent(sessionId)}/${action}`),
      { method: 'POST', headers: { Accept: 'application/json' } }
    );
    if (!response.ok) {
      throw new Error(`The classroom service rejected the ${action} request (${response.status}).`);
    }

    const payload: unknown = await response.json();
    if (!isClassroomSessionActionResponse(payload)
      || payload.sessionId.toLowerCase() !== sessionId.toLowerCase()) {
      throw new Error('The classroom service returned an invalid session response.');
    }

    return payload;
  }
}

export const liveClassroomOrchestrator = LiveClassroomOrchestrator.getInstance();
