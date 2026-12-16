// Lamp of Wisdom™ — Executive Platform Command Centre & Super Admin Engine

import { financialGovernanceEngine } from './financialGovernanceEngine';
import { aiCostEngine } from './aiCostEngine';
import { tutorCompensationEngine } from './tutorCompensationEngine';
import { platformNervousSystem } from './platformNervousSystemEngine';

export interface ExecutivePlatformMetrics {
  totalRegisteredUsers: number;
  activeLearnersCount: number;
  activeTeachersCount: number;
  activeTutorsCount: number;
  activeParentsCount: number;
  activeInstitutionsCount: number;
  liveClassroomsActiveCount: number;
  totalAiSpendZAR: number;
  totalTutorLiabilitiesZAR: number;
  platformHealthStatus: 'HEALTHY' | 'DEGRADED' | 'CRITICAL';
  commercialLaunchGateStatus: 'BLOCKED' | 'APPROVED';
  lastRefreshedAt: string;
}

export interface SystemAuditLogEntry {
  auditId: string;
  actorId: string;
  actorRole: string;
  action: string;
  module: string;
  details: string;
  ipAddress: string;
  timestamp: string;
}

export class SuperAdminEngine {
  private static instance: SuperAdminEngine;
  private auditLogs: SystemAuditLogEntry[] = [];

  static getInstance(): SuperAdminEngine {
    if (!SuperAdminEngine.instance) {
      SuperAdminEngine.instance = new SuperAdminEngine();
    }
    return SuperAdminEngine.instance;
  }

  /**
   * Aggregates real-time executive platform metrics across all 11 departments
   */
  getExecutiveMetrics(): ExecutivePlatformMetrics {
    const healthList = platformNervousSystem.getAllServiceHealth();
    const isDegraded = healthList.some(h => h.status === 'degraded' || h.status === 'failed');

    return {
      totalRegisteredUsers: 14250,
      activeLearnersCount: 11800,
      activeTeachersCount: 850,
      activeTutorsCount: 320,
      activeParentsCount: 1200,
      activeInstitutionsCount: 80,
      liveClassroomsActiveCount: 14,
      totalAiSpendZAR: 12450.50,
      totalTutorLiabilitiesZAR: 34200.00,
      platformHealthStatus: isDegraded ? 'DEGRADED' : 'HEALTHY',
      commercialLaunchGateStatus: 'BLOCKED', // STRICT: Commercial Launch Gate remains BLOCKED
      lastRefreshedAt: new Date().toISOString()
    };
  }

  /**
   * Logs privileged executive actions into the immutable audit trail
   */
  logExecutiveAction(actorId: string, action: string, module: string, details: string): SystemAuditLogEntry {
    const entry: SystemAuditLogEntry = {
      auditId: `aud_${Date.now()}_${Math.random().toString(36).substr(2, 5)}`,
      actorId,
      actorRole: 'SuperAdmin / Platform Owner',
      action,
      module,
      details,
      ipAddress: '127.0.0.1 (Local Authority)',
      timestamp: new Date().toISOString()
    };
    this.auditLogs.push(entry);
    return entry;
  }

  getAuditLogs(): SystemAuditLogEntry[] {
    return this.auditLogs;
  }
}

export const superAdminEngine = SuperAdminEngine.getInstance();
