// Lamp of Wisdom™ — Enterprise Platform Brand Configuration

export interface BrandConfig {
  officialName: string;
  shortName: string;
  formalPlatformIdentity: string;
  brandTagline: string;
  logoUrl: string;
  supportEmail: string;
  workspaces: {
    commandCentre: string;
    schoolCommandCentre: string;
    teacherStudio: string;
    learnerUniverse: string;
    parentConnect: string;
    districtGovernance: string;
  };
  androidApps: {
    tutor: string;
    teacher: string;
    learner: string;
    parent: string;
    principal: string;
  };
}

export const BRAND_CONFIG: BrandConfig = {
  officialName: 'Lamp of Wisdom',
  shortName: 'Lamp of Wisdom',
  formalPlatformIdentity: 'Lamp of Wisdom™ — Unified Intelligent Learning Ecosystem',
  brandTagline: 'An integrated, AI-powered, internationally accessible education and learning intelligence platform.',
  logoUrl: '/images/lamp-of-wisdom-logo.png',
  supportEmail: 'support@lampofwisdom.edu.za',
  workspaces: {
    commandCentre: 'Lamp of Wisdom Command Centre',
    schoolCommandCentre: 'Lamp of Wisdom School Command Centre',
    teacherStudio: 'Lamp of Wisdom Teacher Studio',
    learnerUniverse: 'Lamp of Wisdom Learner Universe',
    parentConnect: 'Lamp of Wisdom Parent Connect',
    districtGovernance: 'Lamp of Wisdom District & Governance Intelligence'
  },
  androidApps: {
    tutor: 'Lamp of Wisdom Tutor',
    teacher: 'Lamp of Wisdom Teacher',
    learner: 'Lamp of Wisdom Learner',
    parent: 'Lamp of Wisdom Parent',
    principal: 'Lamp of Wisdom Principal'
  }
};
