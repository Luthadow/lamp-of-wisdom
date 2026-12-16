// Lamp of Wisdom™ — Enterprise Automated Email Communication, Templates & Correspondence Engine

export type EmailDeliveryState =
  | 'CREATED'
  | 'VALIDATED'
  | 'QUEUED'
  | 'PROCESSING'
  | 'PROVIDER_ACCEPTED'
  | 'DELIVERED'
  | 'BOUNCED'
  | 'FAILED'
  | 'SUPPRESSED'
  | 'CANCELLED';

export interface EmailTemplateDefinition {
  templateId: string;
  categoryNumber: number;
  categoryName: string;
  subjectTemplate: string;
  senderAddress: string;
  requiredVariables: string[];
  templateVersion: string;
}

export interface RenderedEmailOutput {
  emailLogId: string;
  templateId: string;
  recipientEmail: string;
  senderAddress: string;
  subject: string;
  bodyHtml: string;
  bodyPlainText: string;
  deliveryState: EmailDeliveryState;
  createdAt: string;
}

export class EmailCommunicationEngine {
  private static instance: EmailCommunicationEngine;

  private productionEmailDeliveryActivation: boolean = false; // DOMAIN PENDING: lampofwisdom.com not yet acquired (BLOCKED)
  private emailLogs: RenderedEmailOutput[] = [];

  static getInstance(): EmailCommunicationEngine {
    if (!EmailCommunicationEngine.instance) {
      EmailCommunicationEngine.instance = new EmailCommunicationEngine();
    }
    return EmailCommunicationEngine.instance;
  }

  /**
   * Renders an email template with Prestige & Excellence design system styling
   */
  renderTemplate(
    templateId: string,
    recipientEmail: string,
    senderAddress: string,
    subject: string,
    heading: string,
    bodyContentText: string,
    actionButtonText?: string,
    actionButtonUrl?: string
  ): RenderedEmailOutput {
    const emailLogId = `eml_${Date.now()}_${Math.random().toString(36).substr(2, 5)}`;

    const buttonHtml = actionButtonText && actionButtonUrl ? `
      <div style="margin: 24px 0; text-align: center;">
        <a href="${actionButtonUrl}" style="background-color: #44208C; color: #FFFFFF; font-weight: bold; text-decoration: none; padding: 12px 28px; border-radius: 6px; display: inline-block;">
          ${actionButtonText}
        </a>
      </div>
    ` : '';

    const bodyHtml = `
      <!DOCTYPE html>
      <html>
      <head>
        <meta charset="utf-8">
        <style>
          body { font-family: 'Inter', Helvetica, Arial, sans-serif; background-color: #F8F6F1; color: #25213A; margin: 0; padding: 20px; }
          .container { max-width: 600px; margin: 0 auto; background: #FFFFFF; border-radius: 8px; border-top: 6px solid #44208C; padding: 32px; border-bottom: 2px solid #C9A34E; }
          .brand { color: #44208C; font-size: 20px; font-weight: 800; margin-bottom: 20px; }
          .heading { color: #11152B; font-size: 22px; font-weight: 700; margin-bottom: 16px; }
          .content { font-size: 14px; line-height: 1.6; color: #25213A; }
          .footer { font-size: 11px; color: #777386; margin-top: 32px; border-top: 1px solid #E8E3F0; padding-top: 16px; }
        </style>
      </head>
      <body>
        <div class="container">
          <div class="brand">Lamp of Wisdom™</div>
          <div class="heading">${heading}</div>
          <div class="content">
            ${bodyContentText.replace(/\n/g, '<br/>')}
            ${buttonHtml}
          </div>
          <div class="footer">
            <p>Lamp of Wisdom™ — Your journey to knowledge, excellence and limitless possibilities.</p>
            <p>Support: <a href="https://support.lampofwisdom.com" style="color: #7351B8;">support.lampofwisdom.com</a></p>
          </div>
        </div>
      </body>
      </html>
    `;

    const bodyPlainText = `${heading}\n\n${bodyContentText}\n\n${actionButtonText ? `${actionButtonText}: ${actionButtonUrl}\n\n` : ''}Lamp of Wisdom™`;

    const output: RenderedEmailOutput = {
      emailLogId,
      templateId,
      recipientEmail,
      senderAddress,
      subject,
      bodyHtml,
      bodyPlainText,
      deliveryState: 'CREATED',
      createdAt: new Date().toISOString()
    };

    this.emailLogs.push(output);
    return output;
  }

  /**
   * Dispatches email with strict domain-pending delivery gate protection
   */
  dispatchEmail(emailLogId: string): { success: boolean; deliveryState: EmailDeliveryState; reason?: string } {
    const log = this.emailLogs.find(e => e.emailLogId === emailLogId);
    if (!log) {
      return { success: false, deliveryState: 'FAILED', reason: 'Email log record not found.' };
    }

    if (!this.productionEmailDeliveryActivation) {
      log.deliveryState = 'SUPPRESSED';
      return {
        success: false,
        deliveryState: 'SUPPRESSED',
        reason: 'Domain lampofwisdom.com is pending purchase and DNS verification. Production email dispatch is BLOCKED.'
      };
    }

    log.deliveryState = 'QUEUED';
    return { success: true, deliveryState: 'QUEUED' };
  }

  getEmailLogs(): RenderedEmailOutput[] {
    return this.emailLogs;
  }
}

export const emailCommunicationEngine = EmailCommunicationEngine.getInstance();
