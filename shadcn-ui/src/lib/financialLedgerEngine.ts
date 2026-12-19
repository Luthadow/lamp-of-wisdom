// Lamp of Wisdom™ — Double-Entry Financial Ledger, Chart of Accounts, VAT, Invoices & Refund Control Engine

export type LedgerAccountCategory = 'ASSET' | 'LIABILITY' | 'REVENUE' | 'EXPENSE';

export interface LedgerAccount {
  accountCode: string;
  accountName: string;
  category: LedgerAccountCategory;
  balanceZAR: number;
}

export interface JournalLine {
  accountCode: string;
  debitZAR: number;
  creditZAR: number;
}

export interface FinancialJournalEntry {
  journalId: string;
  referenceId: string;
  description: string;
  timestamp: string;
  lines: JournalLine[];
  isBalanced: boolean;
}

export interface InvoiceRecord {
  invoiceId: string;
  orderReference: string;
  customerName: string;
  customerEmail: string;
  issueDate: string;
  dueDate: string;
  lineItems: { description: string; quantity: number; unitPriceZAR: number; vatZAR: number; totalZAR: number }[];
  subtotalZAR: number;
  vatZAR: number;
  totalZAR: number;
  isCreditNote: boolean;
  originalInvoiceReference?: string;
  status: 'ISSUED' | 'PAID' | 'CREDITED' | 'CANCELLED';
}

export interface RefundRecord {
  refundId: string;
  orderId: string;
  paymentReference: string;
  amountZAR: number;
  reason: string;
  status: 'REQUESTED' | 'UNDER_REVIEW' | 'APPROVED' | 'REJECTED' | 'PROVIDER_PENDING' | 'REFUND_CONFIRMED' | 'PARTIALLY_REFUNDED' | 'FULLY_REFUNDED';
  approvedBy?: string;
  timestamp: string;
}

export class FinancialLedgerEngine {
  private static instance: FinancialLedgerEngine;
  private accounts: Map<string, LedgerAccount> = new Map();
  private journals: FinancialJournalEntry[] = [];
  private invoices: Map<string, InvoiceRecord> = new Map();
  private refunds: Map<string, RefundRecord> = new Map();

  static getInstance(): FinancialLedgerEngine {
    if (!FinancialLedgerEngine.instance) {
      FinancialLedgerEngine.instance = new FinancialLedgerEngine();
    }
    return FinancialLedgerEngine.instance;
  }

  constructor() {
    this.initializeChartOfAccounts();
  }

  private initializeChartOfAccounts() {
    const defaultAccounts: LedgerAccount[] = [
      { accountCode: '1010', accountName: 'Payment Provider Clearing Account', category: 'ASSET', balanceZAR: 0 },
      { accountCode: '1020', accountName: 'Bank Settlement Account', category: 'ASSET', balanceZAR: 0 },
      { accountCode: '2010', accountName: 'VAT Payable (15%)', category: 'LIABILITY', balanceZAR: 0 },
      { accountCode: '2020', accountName: 'Deferred Subscription Revenue', category: 'LIABILITY', balanceZAR: 0 },
      { accountCode: '2030', accountName: 'Deferred Book Licence Revenue', category: 'LIABILITY', balanceZAR: 0 },
      { accountCode: '2040', accountName: 'Tutor Compensation Payable', category: 'LIABILITY', balanceZAR: 0 },
      { accountCode: '2050', accountName: 'Customer Refunds Payable', category: 'LIABILITY', balanceZAR: 0 },
      { accountCode: '3010', accountName: 'Subscription Revenue', category: 'REVENUE', balanceZAR: 0 },
      { accountCode: '3020', accountName: 'Add-on Revenue', category: 'REVENUE', balanceZAR: 0 },
      { accountCode: '3030', accountName: 'Digital Library Book Revenue', category: 'REVENUE', balanceZAR: 0 },
      { accountCode: '4010', accountName: 'Payment Processing Fees', category: 'EXPENSE', balanceZAR: 0 },
      { accountCode: '4020', accountName: 'Tutor Compensation Expense', category: 'EXPENSE', balanceZAR: 0 }
    ];
    defaultAccounts.forEach(acc => this.accounts.set(acc.accountCode, acc));
  }

  calculateVatInclusive(grossZAR: number): { netZAR: number; vatZAR: number } {
    const vatZAR = grossZAR - (grossZAR / 1.15);
    const netZAR = grossZAR / 1.15;
    return {
      netZAR: Number(netZAR.toFixed(2)),
      vatZAR: Number(vatZAR.toFixed(2))
    };
  }

  postJournalEntry(referenceId: string, description: string, lines: JournalLine[]): FinancialJournalEntry {
    const totalDebits = lines.reduce((sum, l) => sum + l.debitZAR, 0);
    const totalCredits = lines.reduce((sum, l) => sum + l.creditZAR, 0);
    const isBalanced = Math.abs(totalDebits - totalCredits) < 0.01;

    if (!isBalanced) {
      throw new Error(`Double-entry ledger journal unbalanced: Total Debits (R${totalDebits.toFixed(2)}) != Total Credits (R${totalCredits.toFixed(2)})`);
    }

    // Update account balances
    lines.forEach(l => {
      const acc = this.accounts.get(l.accountCode);
      if (acc) {
        if (acc.category === 'ASSET' || acc.category === 'EXPENSE') {
          acc.balanceZAR += (l.debitZAR - l.creditZAR);
        } else {
          acc.balanceZAR += (l.creditZAR - l.debitZAR);
        }
      }
    });

    const journal: FinancialJournalEntry = {
      journalId: `jnl_${Date.now()}_${Math.random().toString(36).substr(2, 5)}`,
      referenceId,
      description,
      timestamp: new Date().toISOString(),
      lines,
      isBalanced
    };

    this.journals.push(journal);
    return journal;
  }

  generateTaxInvoice(
    orderReference: string,
    customerName: string,
    customerEmail: string,
    items: { description: string; quantity: number; unitPriceZAR: number }[]
  ): InvoiceRecord {
    const invoiceId = `INV-${new Date().getFullYear()}-${Math.floor(1000 + Math.random() * 9000)}`;
    const lineRecords = items.map(i => {
      const gross = i.quantity * i.unitPriceZAR;
      const vat = gross - (gross / 1.15);
      return {
        description: i.description,
        quantity: i.quantity,
        unitPriceZAR: i.unitPriceZAR,
        vatZAR: Number(vat.toFixed(2)),
        totalZAR: Number(gross.toFixed(2))
      };
    });

    const totalZAR = lineRecords.reduce((sum, l) => sum + l.totalZAR, 0);
    const vatZAR = lineRecords.reduce((sum, l) => sum + l.vatZAR, 0);
    const subtotalZAR = totalZAR - vatZAR;

    const invoice: InvoiceRecord = {
      invoiceId,
      orderReference,
      customerName,
      customerEmail,
      issueDate: new Date().toISOString(),
      dueDate: new Date(Date.now() + 7 * 86400000).toISOString(),
      lineItems: lineRecords,
      subtotalZAR: Number(subtotalZAR.toFixed(2)),
      vatZAR: Number(vatZAR.toFixed(2)),
      totalZAR: Number(totalZAR.toFixed(2)),
      isCreditNote: false,
      status: 'ISSUED'
    };

    this.invoices.set(invoiceId, invoice);
    return invoice;
  }

  requestRefund(orderId: string, paymentReference: string, amountZAR: number, reason: string): RefundRecord {
    const refundId = `ref_${Date.now()}_${Math.random().toString(36).substr(2, 5)}`;
    const refund: RefundRecord = {
      refundId,
      orderId,
      paymentReference,
      amountZAR,
      reason,
      status: 'REQUESTED',
      timestamp: new Date().toISOString()
    };
    this.refunds.set(refundId, refund);
    return refund;
  }

  approveRefund(refundId: string, approverAdminId: string): RefundRecord | undefined {
    const refund = this.refunds.get(refundId);
    if (!refund) return undefined;
    refund.status = 'APPROVED';
    refund.approvedBy = approverAdminId;
    return refund;
  }
}

export const financialLedgerEngine = FinancialLedgerEngine.getInstance();
