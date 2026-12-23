// Lamp of Wisdom™ — Complete Automated Email Template Library (Version 1.0 Specification)

export type EmailTemplateOutcomeState =
  | 'ACCEPTED'
  | 'REJECTED'
  | 'PENDING'
  | 'ACTIVATED'
  | 'EXPIRED'
  | 'CANCELLED'
  | 'SUSPENDED'
  | 'REINSTATED'
  | 'REVOKED'
  | 'ISSUED';

export interface EmailTemplateDefinition {
  templateKey: string;
  categoryNumber: number;
  categoryName: string;
  subject: string;
  senderEmail: string;
  outcomeState: EmailTemplateOutcomeState;
  requiredVariables: string[];
}

export class EmailTemplateLibrary {
  private static instance: EmailTemplateLibrary;
  private templates: Map<string, EmailTemplateDefinition> = new Map();

  static getInstance(): EmailTemplateLibrary {
    if (!EmailTemplateLibrary.instance) {
      EmailTemplateLibrary.instance = new EmailTemplateLibrary();
      this.instance.initializeLibrary();
    }
    return EmailTemplateLibrary.instance;
  }

  private initializeLibrary(): void {
    const register = (t: EmailTemplateDefinition) => this.templates.set(t.templateKey, t);

    // Category 01: Registration & Account Creation
    register({ templateKey: 'ACCOUNT_REGISTRATION_ACCEPTED', categoryNumber: 1, categoryName: 'Registration & Account Creation', subject: 'Welcome to Lamp of Wisdom™ — Your Learning Journey Starts Here', senderEmail: 'accounts@lampofwisdom.com', outcomeState: 'ACCEPTED', requiredVariables: ['first_name', 'full_name', 'account_number', 'action_url'] });
    register({ templateKey: 'ACCOUNT_REGISTRATION_REJECTED', categoryNumber: 1, categoryName: 'Registration & Account Creation', subject: 'Update Regarding Your Lamp of Wisdom™ Registration', senderEmail: 'accounts@lampofwisdom.com', outcomeState: 'REJECTED', requiredVariables: ['first_name', 'reason', 'support_email'] });
    register({ templateKey: 'ACCOUNT_EMAIL_VERIFICATION', categoryNumber: 1, categoryName: 'Registration & Account Creation', subject: 'Verify Your Email Address — Lamp of Wisdom™', senderEmail: 'accounts@lampofwisdom.com', outcomeState: 'PENDING', requiredVariables: ['first_name', 'action_url', 'expiry_date'] });
    register({ templateKey: 'ACCOUNT_EMAIL_VERIFICATION_EXPIRED', categoryNumber: 1, categoryName: 'Registration & Account Creation', subject: 'Your Verification Link Has Expired', senderEmail: 'accounts@lampofwisdom.com', outcomeState: 'EXPIRED', requiredVariables: ['first_name', 'action_url', 'support_email'] });

    // Category 02: Welcome & Account Activation
    register({ templateKey: 'ACCOUNT_ACTIVATED', categoryNumber: 2, categoryName: 'Welcome & Account Activation', subject: 'Your Lamp of Wisdom™ Account Is Now Active', senderEmail: 'notifications@lampofwisdom.com', outcomeState: 'ACTIVATED', requiredVariables: ['first_name', 'action_url'] });
    register({ templateKey: 'ACCOUNT_ACTIVATION_REJECTED', categoryNumber: 2, categoryName: 'Welcome & Account Activation', subject: 'Account Activation Could Not Be Completed', senderEmail: 'accounts@lampofwisdom.com', outcomeState: 'REJECTED', requiredVariables: ['first_name', 'reason', 'support_email', 'application_reference'] });

    // Category 03: Password & Account Security
    register({ templateKey: 'PASSWORD_RESET_REQUESTED', categoryNumber: 3, categoryName: 'Password & Account Security', subject: 'Reset Your Lamp of Wisdom™ Password', senderEmail: 'security@lampofwisdom.com', outcomeState: 'PENDING', requiredVariables: ['first_name', 'action_url', 'expiry_date'] });
    register({ templateKey: 'PASSWORD_CHANGED', categoryNumber: 3, categoryName: 'Password & Account Security', subject: 'Your Lamp of Wisdom™ Password Has Been Changed', senderEmail: 'security@lampofwisdom.com', outcomeState: 'ACCEPTED', requiredVariables: ['first_name', 'support_email'] });
    register({ templateKey: 'SECURITY_SUSPICIOUS_LOGIN', categoryNumber: 3, categoryName: 'Password & Account Security', subject: 'Security Alert — Unusual Account Activity', senderEmail: 'security@lampofwisdom.com', outcomeState: 'PENDING', requiredVariables: ['first_name', 'date', 'time', 'reason', 'action_url'] });
    register({ templateKey: 'SECURITY_ACTION_REJECTED', categoryNumber: 3, categoryName: 'Password & Account Security', subject: 'Security Action Could Not Be Completed', senderEmail: 'security@lampofwisdom.com', outcomeState: 'REJECTED', requiredVariables: ['first_name', 'reason', 'support_email'] });

    // Category 04: Device & Session Notifications
    register({ templateKey: 'DEVICE_LOGIN_ACCEPTED', categoryNumber: 4, categoryName: 'Device & Session Notifications', subject: 'New Device Successfully Connected to Your Account', senderEmail: 'security@lampofwisdom.com', outcomeState: 'ACCEPTED', requiredVariables: ['first_name', 'date', 'time', 'reason'] });
    register({ templateKey: 'DEVICE_LOGIN_REJECTED', categoryNumber: 4, categoryName: 'Device & Session Notifications', subject: 'Unauthorised Device Access Attempt Blocked', senderEmail: 'security@lampofwisdom.com', outcomeState: 'REJECTED', requiredVariables: ['first_name'] });
    register({ templateKey: 'DEVICE_SESSIONS_REVOKED', categoryNumber: 4, categoryName: 'Device & Session Notifications', subject: 'Your Lamp of Wisdom™ Sessions Have Been Signed Out', senderEmail: 'security@lampofwisdom.com', outcomeState: 'CANCELLED', requiredVariables: ['first_name'] });

    // Category 05: Guardian & Learner Connections
    register({ templateKey: 'GUARDIAN_CONNECTION_ACCEPTED', categoryNumber: 5, categoryName: 'Guardian & Learner Connections', subject: 'Guardian Connection Approved — Lamp of Wisdom™', senderEmail: 'notifications@lampofwisdom.com', outcomeState: 'ACCEPTED', requiredVariables: ['first_name', 'learner_name', 'action_url'] });
    register({ templateKey: 'GUARDIAN_CONNECTION_REJECTED', categoryNumber: 5, categoryName: 'Guardian & Learner Connections', subject: 'Guardian Connection Request Not Approved', senderEmail: 'notifications@lampofwisdom.com', outcomeState: 'REJECTED', requiredVariables: ['first_name', 'learner_name', 'reason', 'support_email'] });
    register({ templateKey: 'GUARDIAN_CONNECTION_PENDING', categoryNumber: 5, categoryName: 'Guardian & Learner Connections', subject: 'Guardian Connection Awaiting Verification', senderEmail: 'notifications@lampofwisdom.com', outcomeState: 'PENDING', requiredVariables: ['first_name', 'learner_name'] });
    register({ templateKey: 'GUARDIAN_CONNECTION_REVOKED', categoryNumber: 5, categoryName: 'Guardian & Learner Connections', subject: 'Guardian Access Status Updated', senderEmail: 'notifications@lampofwisdom.com', outcomeState: 'REVOKED', requiredVariables: ['first_name', 'learner_name', 'support_email'] });

    // Category 06: School & Institution Onboarding
    register({ templateKey: 'INSTITUTION_APPLICATION_ACCEPTED', categoryNumber: 6, categoryName: 'School & Institution Onboarding', subject: 'Congratulations — Your Institution Has Been Approved', senderEmail: 'admissions@lampofwisdom.com', outcomeState: 'ACCEPTED', requiredVariables: ['first_name', 'institution_name', 'action_url'] });
    register({ templateKey: 'INSTITUTION_APPLICATION_REJECTED', categoryNumber: 6, categoryName: 'School & Institution Onboarding', subject: 'Institution Application — Decision Notification', senderEmail: 'admissions@lampofwisdom.com', outcomeState: 'REJECTED', requiredVariables: ['first_name', 'institution_name', 'reason', 'support_email'] });

    // Category 07: Teacher Registration & Verification
    register({ templateKey: 'TEACHER_VERIFICATION_ACCEPTED', categoryNumber: 7, categoryName: 'Teacher Registration & Verification', subject: 'Teacher Verification Approved — Lamp of Wisdom™', senderEmail: 'notifications@lampofwisdom.com', outcomeState: 'ACCEPTED', requiredVariables: ['first_name', 'action_url'] });
    register({ templateKey: 'TEACHER_VERIFICATION_REJECTED', categoryNumber: 7, categoryName: 'Teacher Registration & Verification', subject: 'Teacher Verification — Additional Action Required', senderEmail: 'notifications@lampofwisdom.com', outcomeState: 'REJECTED', requiredVariables: ['first_name', 'reason'] });

    // Category 08: Tutor Registration & Approval
    register({ templateKey: 'TUTOR_VERIFICATION_ACCEPTED', categoryNumber: 8, categoryName: 'Tutor Registration & Approval', subject: 'Congratulations — Your Tutor Application Has Been Approved', senderEmail: 'tutors@lampofwisdom.com', outcomeState: 'ACCEPTED', requiredVariables: ['first_name', 'action_url'] });
    register({ templateKey: 'TUTOR_VERIFICATION_REJECTED', categoryNumber: 8, categoryName: 'Tutor Registration & Approval', subject: 'Tutor Application — Not Approved', senderEmail: 'tutors@lampofwisdom.com', outcomeState: 'REJECTED', requiredVariables: ['first_name', 'reason'] });
    register({ templateKey: 'TUTOR_PROFILE_SUSPENDED', categoryNumber: 8, categoryName: 'Tutor Registration & Approval', subject: 'Important Notice Regarding Your Tutor Account', senderEmail: 'tutors@lampofwisdom.com', outcomeState: 'SUSPENDED', requiredVariables: ['first_name', 'reason', 'support_email'] });

    // Category 09: Subscription Activation & Changes
    register({ templateKey: 'SUBSCRIPTION_ACTIVATED', categoryNumber: 9, categoryName: 'Subscription Activation & Changes', subject: 'Your {{subscription_name}} Subscription Is Active', senderEmail: 'subscriptions@lampofwisdom.com', outcomeState: 'ACTIVATED', requiredVariables: ['first_name', 'subscription_name', 'currency', 'amount', 'expiry_date', 'action_url'] });
    register({ templateKey: 'SUBSCRIPTION_REJECTED', categoryNumber: 9, categoryName: 'Subscription Activation & Changes', subject: 'Your Subscription Could Not Be Activated', senderEmail: 'subscriptions@lampofwisdom.com', outcomeState: 'REJECTED', requiredVariables: ['first_name', 'reason', 'support_email'] });

    // Category 10: Payments & Transactions
    register({ templateKey: 'PAYMENT_SUCCESSFUL', categoryNumber: 10, categoryName: 'Payments & Transactions', subject: 'Payment Received — Lamp of Wisdom™', senderEmail: 'payments@lampofwisdom.com', outcomeState: 'ACCEPTED', requiredVariables: ['first_name', 'currency', 'amount', 'transaction_reference', 'date', 'action_url'] });
    register({ templateKey: 'PAYMENT_FAILED', categoryNumber: 10, categoryName: 'Payments & Transactions', subject: 'Payment Could Not Be Processed', senderEmail: 'payments@lampofwisdom.com', outcomeState: 'REJECTED', requiredVariables: ['first_name', 'currency', 'amount', 'transaction_reference', 'reason'] });
    register({ templateKey: 'REFUND_APPROVED', categoryNumber: 10, categoryName: 'Payments & Transactions', subject: 'Your Refund Has Been Approved', senderEmail: 'payments@lampofwisdom.com', outcomeState: 'ACCEPTED', requiredVariables: ['first_name', 'currency', 'amount', 'transaction_reference'] });

    // Category 11: Add-on Purchases
    register({ templateKey: 'ADDON_PURCHASE_ACCEPTED', categoryNumber: 11, categoryName: 'Add-on Purchases', subject: 'Your Lamp of Wisdom™ Add-on Is Available', senderEmail: 'subscriptions@lampofwisdom.com', outcomeState: 'ACCEPTED', requiredVariables: ['first_name', 'document_name', 'reason', 'currency', 'amount', 'action_url'] });
    register({ templateKey: 'ADDON_PURCHASE_REJECTED', categoryNumber: 11, categoryName: 'Add-on Purchases', subject: 'Your Add-on Purchase Could Not Be Completed', senderEmail: 'subscriptions@lampofwisdom.com', outcomeState: 'REJECTED', requiredVariables: ['first_name', 'reason'] });

    // Category 12: Live Classes & Classroom
    register({ templateKey: 'LIVE_CLASS_ADMISSION_ACCEPTED', categoryNumber: 12, categoryName: 'Live Classes & Classroom', subject: 'You Have Been Admitted to Your Live Learning Session', senderEmail: 'notifications@lampofwisdom.com', outcomeState: 'ACCEPTED', requiredVariables: ['first_name', 'class_name', 'date', 'time', 'action_url'] });
    register({ templateKey: 'LIVE_CLASS_ADMISSION_REJECTED', categoryNumber: 12, categoryName: 'Live Classes & Classroom', subject: 'Live Class Admission Could Not Be Completed', senderEmail: 'notifications@lampofwisdom.com', outcomeState: 'REJECTED', requiredVariables: ['first_name', 'class_name', 'reason'] });

    // Category 13: Examinations & Assessments
    register({ templateKey: 'EXAM_SUBMISSION_ACCEPTED', categoryNumber: 13, categoryName: 'Examinations & Assessments', subject: 'Examination Submission Confirmed — {{exam_name}}', senderEmail: 'notifications@lampofwisdom.com', outcomeState: 'ACCEPTED', requiredVariables: ['first_name', 'exam_name', 'date', 'application_reference'] });
    register({ templateKey: 'EXAM_SUBMISSION_REJECTED', categoryNumber: 13, categoryName: 'Examinations & Assessments', subject: 'Examination Submission Could Not Be Accepted', senderEmail: 'notifications@lampofwisdom.com', outcomeState: 'REJECTED', requiredVariables: ['first_name', 'exam_name', 'reason'] });

    // Category 14: Teaching Materials & Resources
    register({ templateKey: 'TEACHING_MATERIAL_APPROVED', categoryNumber: 14, categoryName: 'Teaching Materials & Resources', subject: 'Your Teaching Material Has Been Approved', senderEmail: 'notifications@lampofwisdom.com', outcomeState: 'ACCEPTED', requiredVariables: ['first_name', 'document_name', 'action_url'] });
    register({ templateKey: 'TEACHING_MATERIAL_REJECTED', categoryNumber: 14, categoryName: 'Teaching Materials & Resources', subject: 'Teaching Material Requires Revision', senderEmail: 'notifications@lampofwisdom.com', outcomeState: 'REJECTED', requiredVariables: ['first_name', 'document_name', 'reason'] });

    // Category 15: Competitions & Achievements
    register({ templateKey: 'COMPETITION_ENTRY_ACCEPTED', categoryNumber: 15, categoryName: 'Competitions & Achievements', subject: 'You\'re In! Competition Entry Confirmed', senderEmail: 'notifications@lampofwisdom.com', outcomeState: 'ACCEPTED', requiredVariables: ['first_name', 'competition_name', 'action_url'] });
    register({ templateKey: 'COMPETITION_ENTRY_REJECTED', categoryNumber: 15, categoryName: 'Competitions & Achievements', subject: 'Competition Entry Not Accepted', senderEmail: 'notifications@lampofwisdom.com', outcomeState: 'REJECTED', requiredVariables: ['first_name', 'competition_name', 'reason'] });

    // Category 16: Certificates & Recognition
    register({ templateKey: 'CERTIFICATE_ISSUED', categoryNumber: 16, categoryName: 'Certificates & Recognition', subject: 'Congratulations — Your Lamp of Wisdom™ Certificate Is Ready', senderEmail: 'notifications@lampofwisdom.com', outcomeState: 'ISSUED', requiredVariables: ['first_name', 'certificate_url'] });

    // Category 17: Parent Progress & Academic Reports
    register({ templateKey: 'PARENT_PROGRESS_REPORT_AVAILABLE', categoryNumber: 17, categoryName: 'Parent Progress & Reports', subject: 'Your Learner\'s Academic Progress Report Is Ready', senderEmail: 'notifications@lampofwisdom.com', outcomeState: 'ACCEPTED', requiredVariables: ['first_name', 'learner_name', 'reporting_period', 'action_url'] });

    // Category 18: Platform Announcements & Maintenance
    register({ templateKey: 'PLATFORM_ANNOUNCEMENT', categoryNumber: 18, categoryName: 'Platform Announcements', subject: 'Lamp of Wisdom™ — Important Platform Announcement', senderEmail: 'no-reply@lampofwisdom.com', outcomeState: 'ACCEPTED', requiredVariables: ['first_name', 'reason', 'action_url'] });

    // Category 19: Account Restrictions & Policy Enforcement
    register({ templateKey: 'ACCOUNT_RESTRICTION_APPLIED', categoryNumber: 19, categoryName: 'Account Restrictions', subject: 'Important Notice — Account Access Has Been Restricted', senderEmail: 'security@lampofwisdom.com', outcomeState: 'SUSPENDED', requiredVariables: ['first_name', 'reason', 'date'] });

    // Category 20: Legal Consent, Privacy & Data Requests
    register({ templateKey: 'LEGAL_CONSENT_ACCEPTED', categoryNumber: 20, categoryName: 'Legal Consent & Privacy', subject: 'Your Lamp of Wisdom™ Policy Acceptance Has Been Recorded', senderEmail: 'privacy@lampofwisdom.com', outcomeState: 'ACCEPTED', requiredVariables: ['first_name', 'document_name', 'date'] });
  }

  getTemplate(templateKey: string): EmailTemplateDefinition | undefined {
    return this.templates.get(templateKey);
  }

  getAllTemplates(): EmailTemplateDefinition[] {
    return Array.from(this.templates.values());
  }
}

export const emailTemplateLibrary = EmailTemplateLibrary.getInstance();
