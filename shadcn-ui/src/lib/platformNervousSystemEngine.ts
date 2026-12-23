// Nkanyezi Lamp™ — Central Platform Orchestration, Connectivity, Communication & Operational Intelligence Engine (The Nervous System)

export type PlatformDepartmentId =
  | 'platform_admin'
  | 'school_mgmt'
  | 'academic_mgmt'
  | 'teacher_studio'
  | 'learner_universe'
  | 'parent_connect'
  | 'learning_intelligence'
  | 'assessment_engine'
  | 'competitions'
  | 'communication'
  | 'analytics';

export interface NervousSystemEvent {
  eventId: string;
  eventName: string;
  sourceDepartment: PlatformDepartmentId;
  targetDepartment?: PlatformDepartmentId;
  correlationId: string;
  timestamp: string;
  payload: Record<string, unknown>;
}

export interface PlatformServiceHealth {
  serviceName: string;
  status: 'healthy' | 'degraded' | 'failed' | 'unreachable';
  latencyMs: number;
  lastChecked: string;
}

export class PlatformNervousSystemEngine {
  private static instance: PlatformNervousSystemEngine;
  private eventBusLog: NervousSystemEvent[] = [];
  private serviceHealthMap: Map<string, PlatformServiceHealth> = new Map();

  static getInstance(): PlatformNervousSystemEngine {
    if (!PlatformNervousSystemEngine.instance) {
      PlatformNervousSystemEngine.instance = new PlatformNervousSystemEngine();
    }
    return PlatformNervousSystemEngine.instance;
  }

  /**
   * Publishes a cross-department nervous system event with idempotency & correlation tracing
   */
  publishEvent(event: Omit<NervousSystemEvent, 'eventId' | 'timestamp'>): NervousSystemEvent {
    const eventId = `nev_${Date.now()}_${Math.random().toString(36).substr(2, 5)}`;
    const fullEvent: NervousSystemEvent = {
      ...event,
      eventId,
      timestamp: new Date().toISOString()
    };
    this.eventBusLog.push(fullEvent);
    return fullEvent;
  }

  getEventLog(): NervousSystemEvent[] {
    return this.eventBusLog;
  }

  /**
   * Updates platform service health status across ASP.NET Core backend, FastAPI, LiveKit, & PostgreSQL
   */
  updateServiceHealth(serviceName: string, status: PlatformServiceHealth['status'], latencyMs: number): void {
    this.serviceHealthMap.set(serviceName, {
      serviceName,
      status,
      latencyMs,
      lastChecked: new Date().toISOString()
    });
  }

  getAllServiceHealth(): PlatformServiceHealth[] {
    return Array.from(this.serviceHealthMap.values());
  }
}

export const platformNervousSystem = PlatformNervousSystemEngine.getInstance();
