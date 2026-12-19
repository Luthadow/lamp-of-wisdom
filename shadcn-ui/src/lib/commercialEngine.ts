// Lamp of Wisdom™ — Subscription Profitability, Cost Protection & Central Commercial Catalogue Engine

export type SubscriptionTier = 'essential' | 'plus' | 'premium';
export type BillingFrequency = 'monthly' | 'annual';

export type CommercialProductStatus =
  | 'DRAFT'
  | 'PENDING_APPROVAL'
  | 'APPROVED'
  | 'ACTIVE'
  | 'SUSPENDED'
  | 'WITHDRAWN'
  | 'EXPIRED';

export type CommercialProductCategory =
  | 'INDIVIDUAL_SUBSCRIPTION'
  | 'ADD_ON'
  | 'DIGITAL_BOOK_LICENCE'
  | 'INSTITUTIONAL_SUBSCRIPTION'
  | 'INSTITUTIONAL_ADD_ON'
  | 'PROMOTIONAL_PRODUCT'
  | 'OTHER_APPROVED_COMMERCIAL_PRODUCT';

export interface PriceVersion {
  versionId: string;
  productId: string;
  previousPriceZAR: number;
  newPriceZAR: number;
  currency: string;
  vatTreatment: string;
  effectiveDate: string;
  changeReason: string;
  authorizingAdministrator: string;
  approvalTimestamp: string;
  applicableTerritories: string[];
}

export interface CommercialProductRecord {
  productId: string;
  productName: string;
  productCategory: CommercialProductCategory;
  description: string;
  commercialStatus: CommercialProductStatus;
  pricingModel: 'FIXED' | 'MODEL_B_INDIVIDUAL_BOOK' | 'TIERED' | 'ADD_ON';
  currency: string;
  taxClassification: string;
  billingFrequency: BillingFrequency | 'once-off' | 'annual';
  priceZAR: number;
  minQuantity: number;
  maxQuantity: number;
  quantityIncrement: number;
  eligibilityRequirements?: string;
  compatiblePlans?: SubscriptionTier[];
  effectiveDate: string;
  expiryDate?: string;
  version: number;
  createdBy: string;
  approvedBy?: string;
  auditHistory: string[];
  priceVersions: PriceVersion[];
}

// Model B — Individual Book Commercial Record (Correction to Section 6: No universal R150 rule)
export interface BookCommercialRecord {
  bookId: string;
  isbn: string;
  title: string;
  author: string;
  publisher: string;
  rightsHolder: string;
  annualLicencePriceZAR: number;
  monthlyLicencePriceZAR?: number; // only where explicitly authorized
  currency: string;
  vatTreatment: string; // e.g. "VAT-inclusive 15%"
  licenceDurationMonths: number;
  effectiveDate: string;
  priceVersion: number;
  territoryRestrictions: string[];
  applicableDiscounts: number;
  renewalPriceZAR: number;
  renewalPermitted: boolean;
  availableForIndividualPurchase: boolean;
  availableForInstitutionalPurchase: boolean;
  commercialStatus: CommercialProductStatus;
  aiProcessingAuthorized: boolean;
  textExtractionAuthorized: boolean;
  summarizationAuthorized: boolean;
  ttsAuthorized: boolean;
}

export interface PlanPricing {
  tier: SubscriptionTier;
  name: string;
  monthlyPriceZAR: number; // VAT inclusive
  annualPriceZAR: number; // 5% discount against 12 months (R1,698.60 / R2,838.60 / R3,978.60)
  maxSubjects: number;
  aiSessionsPerSubject: number;
  totalAISessions: number;
  aiVoiceMinutes: number; // Essential: 0, Plus: 15, Premium: 30
  examPapersPerSubject: number;
  totalExamPapers: number;
  photoSolverRequests: number; // Essential: 0, Plus: 10, Premium: 25
  competitionEntries: number;
  liveClassCredits: number; // Essential: 2, Plus: 5, Premium: 8
  practiceSetsPerSubject: number;
  totalPracticeSets: number;
  estimatedDirectCost: number; // variable cost budget
  minContributionTarget: number; // R50 minimum target
}

export const RESTRUCTURED_SUBSCRIPTION_CATALOGUE: Record<SubscriptionTier, PlanPricing> = {
  essential: {
    tier: 'essential',
    name: 'Lamp Essential',
    monthlyPriceZAR: 149,
    annualPriceZAR: 1698.60,
    maxSubjects: 6,
    aiSessionsPerSubject: 0,
    totalAISessions: 0,
    aiVoiceMinutes: 0,
    examPapersPerSubject: 2,
    totalExamPapers: 12,
    photoSolverRequests: 0,
    competitionEntries: 4,
    liveClassCredits: 2,
    practiceSetsPerSubject: 4,
    totalPracticeSets: 24,
    estimatedDirectCost: 28.00,
    minContributionTarget: 50.00
  },
  plus: {
    tier: 'plus',
    name: 'Lamp Plus',
    monthlyPriceZAR: 249,
    annualPriceZAR: 2838.60,
    maxSubjects: 10,
    aiSessionsPerSubject: 8,
    totalAISessions: 80,
    aiVoiceMinutes: 15,
    examPapersPerSubject: 5,
    totalExamPapers: 30,
    photoSolverRequests: 10,
    competitionEntries: 12,
    liveClassCredits: 5,
    practiceSetsPerSubject: 12,
    totalPracticeSets: 80,
    estimatedDirectCost: 65.00,
    minContributionTarget: 50.00
  },
  premium: {
    tier: 'premium',
    name: 'Lamp Premium',
    monthlyPriceZAR: 349,
    annualPriceZAR: 3978.60,
    maxSubjects: 14,
    aiSessionsPerSubject: 15,
    totalAISessions: 150,
    aiVoiceMinutes: 30,
    examPapersPerSubject: 10,
    totalExamPapers: 60,
    photoSolverRequests: 25,
    competitionEntries: 30,
    liveClassCredits: 8,
    practiceSetsPerSubject: 25,
    totalPracticeSets: 200,
    estimatedDirectCost: 110.00,
    minContributionTarget: 50.00
  }
};

// Authoritative Model B Digital Library Book Catalogue (Actual configured prices per book)
export const AUTHORITATIVE_DIGITAL_LIBRARY_CATALOGUE: Record<string, BookCommercialRecord> = {
  book_math_101: {
    bookId: 'book_math_101',
    isbn: '978-0-620-00101-1',
    title: 'Mathematics Textbook Grade 12',
    author: 'Dr. A. van der Merwe',
    publisher: 'Nkanyezi Academic Press',
    rightsHolder: 'Nkanyezi Tech Solutions',
    annualLicencePriceZAR: 150.00,
    currency: 'ZAR',
    vatTreatment: 'VAT-inclusive 15%',
    licenceDurationMonths: 12,
    effectiveDate: '2025-01-01',
    priceVersion: 1,
    territoryRestrictions: ['ZA', 'NA', 'BW'],
    applicableDiscounts: 0,
    renewalPriceZAR: 150.00,
    renewalPermitted: true,
    availableForIndividualPurchase: true,
    availableForInstitutionalPurchase: true,
    commercialStatus: 'ACTIVE',
    aiProcessingAuthorized: true,
    textExtractionAuthorized: true,
    summarizationAuthorized: true,
    ttsAuthorized: true
  },
  book_phys_102: {
    bookId: 'book_phys_102',
    isbn: '978-0-620-00102-8',
    title: 'Physical Sciences Textbook Grade 12',
    author: 'Prof. S. Khumalo',
    publisher: 'Science Press SA',
    rightsHolder: 'Science Press SA',
    annualLicencePriceZAR: 185.00,
    currency: 'ZAR',
    vatTreatment: 'VAT-inclusive 15%',
    licenceDurationMonths: 12,
    effectiveDate: '2025-01-01',
    priceVersion: 1,
    territoryRestrictions: ['ZA', 'NA', 'BW'],
    applicableDiscounts: 0,
    renewalPriceZAR: 185.00,
    renewalPermitted: true,
    availableForIndividualPurchase: true,
    availableForInstitutionalPurchase: true,
    commercialStatus: 'ACTIVE',
    aiProcessingAuthorized: true,
    textExtractionAuthorized: true,
    summarizationAuthorized: true,
    ttsAuthorized: true
  },
  book_life_103: {
    bookId: 'book_life_103',
    isbn: '978-0-620-00103-5',
    title: 'Life Sciences Study Guide Grade 12',
    author: 'L. Mthembu',
    publisher: 'Curriculum Publishers',
    rightsHolder: 'Curriculum Publishers',
    annualLicencePriceZAR: 120.00,
    monthlyLicencePriceZAR: 15.00, // explicitly authorized optional monthly
    currency: 'ZAR',
    vatTreatment: 'VAT-inclusive 15%',
    licenceDurationMonths: 12,
    effectiveDate: '2025-01-01',
    priceVersion: 1,
    territoryRestrictions: ['ZA'],
    applicableDiscounts: 0,
    renewalPriceZAR: 120.00,
    renewalPermitted: true,
    availableForIndividualPurchase: true,
    availableForInstitutionalPurchase: true,
    commercialStatus: 'ACTIVE',
    aiProcessingAuthorized: true,
    textExtractionAuthorized: true,
    summarizationAuthorized: true,
    ttsAuthorized: true
  },
  book_acc_104: {
    bookId: 'book_acc_104',
    isbn: '978-0-620-00104-2',
    title: 'Accounting Textbook Grade 12',
    author: 'J. du Plessis',
    publisher: 'Financial Education SA',
    rightsHolder: 'Financial Education SA',
    annualLicencePriceZAR: 210.00,
    currency: 'ZAR',
    vatTreatment: 'VAT-inclusive 15%',
    licenceDurationMonths: 12,
    effectiveDate: '2025-01-01',
    priceVersion: 1,
    territoryRestrictions: ['ZA', 'BW'],
    applicableDiscounts: 0,
    renewalPriceZAR: 210.00,
    renewalPermitted: true,
    availableForIndividualPurchase: true,
    availableForInstitutionalPurchase: true,
    commercialStatus: 'ACTIVE',
    aiProcessingAuthorized: false, // Publisher restricted AI
    textExtractionAuthorized: false,
    summarizationAuthorized: false,
    ttsAuthorized: false
  }
};

export interface ContributionMarginReport {
  tier: SubscriptionTier;
  monthlyRevenueGross: number;
  vatAmount: number;
  revenueExcludingVat: number;
  paymentProcessingFee: number;
  estimatedDirectCost: number;
  netContribution: number;
  marginStatus: 'GREEN' | 'AMBER' | 'RED';
  meetsTarget: boolean;
}

export class CommercialEngine {
  private static instance: CommercialEngine;
  private products: Map<string, CommercialProductRecord> = new Map();
  private books: Map<string, BookCommercialRecord> = new Map(Object.entries(AUTHORITATIVE_DIGITAL_LIBRARY_CATALOGUE));

  static getInstance(): CommercialEngine {
    if (!CommercialEngine.instance) {
      CommercialEngine.instance = new CommercialEngine();
    }
    return CommercialEngine.instance;
  }

  getBookPrice(bookId: string): BookCommercialRecord | undefined {
    return this.books.get(bookId);
  }

  getAllBooks(): BookCommercialRecord[] {
    return Array.from(this.books.values()).filter(b => b.commercialStatus === 'ACTIVE');
  }

  calculateContribution(tier: SubscriptionTier, frequency: BillingFrequency = 'monthly'): ContributionMarginReport {
    const plan = RESTRUCTURED_SUBSCRIPTION_CATALOGUE[tier];
    const grossPrice = frequency === 'monthly' ? plan.monthlyPriceZAR : plan.annualPriceZAR / 12;

    const revenueExclVat = grossPrice / 1.15;
    const vatAmount = grossPrice - revenueExclVat;
    const paymentFee = grossPrice * 0.03;
    const netContribution = revenueExclVat - paymentFee - plan.estimatedDirectCost;

    let marginStatus: 'GREEN' | 'AMBER' | 'RED' = 'GREEN';
    if (netContribution >= 70.00) {
      marginStatus = 'GREEN';
    } else if (netContribution >= 50.00) {
      marginStatus = 'AMBER';
    } else {
      marginStatus = 'RED';
    }

    return {
      tier,
      monthlyRevenueGross: Number(grossPrice.toFixed(2)),
      vatAmount: Number(vatAmount.toFixed(2)),
      revenueExcludingVat: Number(revenueExclVat.toFixed(2)),
      paymentProcessingFee: Number(paymentFee.toFixed(2)),
      estimatedDirectCost: plan.estimatedDirectCost,
      netContribution: Number(netContribution.toFixed(2)),
      marginStatus,
      meetsTarget: netContribution >= plan.minContributionTarget
    };
  }
}

export const SUBSCRIPTION_CATALOGUE = RESTRUCTURED_SUBSCRIPTION_CATALOGUE;
export const commercialEngine = CommercialEngine.getInstance();
