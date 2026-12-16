// Lamp of Wisdom™ — Domain Authentication & Controlled Production Email Delivery Engine (Corrected DNS & Provider Integration)

import { emailCommunicationEngine, EmailDeliveryState } from './emailCommunicationEngine';

export interface ProductionEmailActivationGates {
  productionEmailDeliveryActivation: boolean; // default false (BLOCKED)
  emailDomainAuthenticationVerified: boolean; // default false (BLOCKED)
  emailProviderProductionVerified: boolean;   // default false (BLOCKED)
  emailOwnerApproval: boolean;                 // default false (BLOCKED)
}

export interface DnsAuthenticationWorksheetRecord {
  recordType: 'SPF' | 'DKIM' | 'DMARC' | 'MX' | 'Return-Path';
  hostName: string;
  exactProviderValue: string;
  ttlRecommendation: string;
  purpose: string;
  verificationStatus: 'NOT AVAILABLE — DOMAIN NOT PURCHASED' | 'VERIFIED' | 'BLOCKED';
}

export interface EmailProviderComparison {
  providerName: string;
  transactionalSuitabilityScore: number;
  deliveryEventCapabilities: string;
  dkimAlignmentSupport: string;
  recommendedRole: 'PRIMARY_TRANSACTIONAL' | 'SECONDARY_INFRASTRUCTURE';
}

export class EmailProductionDeliveryEngine {
  private static instance: EmailProductionDeliveryEngine;

  private activationGates: ProductionEmailActivationGates = {
    productionEmailDeliveryActivation: false,
    emailDomainAuthenticationVerified: false,
    emailProviderProductionVerified: false,
    emailOwnerApproval: false
  };

  static getInstance(): EmailProductionDeliveryEngine {
    if (!EmailProductionDeliveryEngine.instance) {
      EmailProductionDeliveryEngine.instance = new EmailProductionDeliveryEngine();
    }
    return EmailProductionDeliveryEngine.instance;
  }

  getActivationGates(): ProductionEmailActivationGates {
    return { ...this.activationGates };
  }

  /**
   * Retrieves provider comparison metrics (Postmark recommended primary vs Amazon SES)
   */
  getProviderComparison(): EmailProviderComparison[] {
    return [
      {
        providerName: 'Postmark (ActiveSoft)',
        transactionalSuitabilityScore: 98,
        deliveryEventCapabilities: 'Real-time open, click, bounce, & complaint webhooks',
        dkimAlignmentSupport: 'Automatic 2048-bit DKIM key rotation & custom return-path',
        recommendedRole: 'PRIMARY_TRANSACTIONAL'
      },
      {
        providerName: 'Amazon SES',
        transactionalSuitabilityScore: 92,
        deliveryEventCapabilities: 'Amazon SNS event notifications for bounce/complaint',
        dkimAlignmentSupport: 'Easy DKIM CNAME records with custom MAIL FROM',
        recommendedRole: 'SECONDARY_INFRASTRUCTURE'
      }
    ];
  }

  /**
   * Generates corrected DNS Authentication Worksheet for domain lampofwisdom.com
   */
  getCorrectedDnsWorksheet(): DnsAuthenticationWorksheetRecord[] {
    return [
      {
        recordType: 'SPF',
        hostName: 'mail.lampofwisdom.com',
        exactProviderValue: 'v=spf1 include:spf.postmarkapp.com ~all',
        ttlRecommendation: '3600 (1 Hour)',
        purpose: 'Single clean SPF authorization for transactional mail hostname',
        verificationStatus: 'NOT AVAILABLE — DOMAIN NOT PURCHASED'
      },
      {
        recordType: 'DKIM',
        hostName: 'pm._domainkey.mail.lampofwisdom.com',
        exactProviderValue: 'NOT AVAILABLE — DOMAIN NOT PURCHASED (Issued by Postmark console on domain addition)',
        ttlRecommendation: '3600 (1 Hour)',
        purpose: '2048-bit cryptographic DKIM signature verification',
        verificationStatus: 'NOT AVAILABLE — DOMAIN NOT PURCHASED'
      },
      {
        recordType: 'DMARC',
        hostName: '_dmarc.lampofwisdom.com',
        exactProviderValue: 'v=DMARC1; p=none; pct=100; rua=mailto:dmarc-reports@lampofwisdom.com',
        ttlRecommendation: '3600 (1 Hour)',
        purpose: 'DMARC monitoring policy and aggregate report destination',
        verificationStatus: 'NOT AVAILABLE — DOMAIN NOT PURCHASED'
      },
      {
        recordType: 'Return-Path',
        hostName: 'bounces.mail.lampofwisdom.com',
        exactProviderValue: 'pm.bounces.postmarkapp.com',
        ttlRecommendation: '3600 (1 Hour)',
        purpose: 'Postmark custom return-path for SPF alignment & automated bounce tracking',
        verificationStatus: 'NOT AVAILABLE — DOMAIN NOT PURCHASED'
      }
    ];
  }

  validateProductionDispatchExecution(): { isPermitted: boolean; reason: string } {
    if (!this.activationGates.productionEmailDeliveryActivation) {
      return {
        isPermitted: false,
        reason: 'Production Email Delivery Activation is BLOCKED. Domain acquisition for lampofwisdom.com and DNS setup are pending.'
      };
    }
    if (!this.activationGates.emailDomainAuthenticationVerified) {
      return {
        isPermitted: false,
        reason: 'Domain SPF/DKIM/DMARC authentication for lampofwisdom.com is BLOCKED (Unverified).'
      };
    }
    if (!this.activationGates.emailOwnerApproval) {
      return {
        isPermitted: false,
        reason: 'Platform Owner MFA reauthentication approval is required before production dispatch.'
      };
    }
    return { isPermitted: true, reason: 'Approved' };
  }
}

export const emailProductionEngine = EmailProductionDeliveryEngine.getInstance();
