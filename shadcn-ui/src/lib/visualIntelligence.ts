// Nkanyezi Lamp Examination Intelligence™ - Visual Intelligence Engine (Part 7)

export interface VisualAsset {
  id: string;
  category: 'geometry' | 'circuit' | 'anatomy' | 'map' | 'graph' | 'chart';
  classification: 'REQUIRED' | 'BENEFICIAL' | 'OPTIONAL' | 'NOT_REQUIRED';
  title: string;
  svgContent?: string;
  description: string;
  validated: boolean;
}

export class VisualIntelligenceEngine {
  private static instance: VisualIntelligenceEngine;

  static getInstance(): VisualIntelligenceEngine {
    if (!VisualIntelligenceEngine.instance) {
      VisualIntelligenceEngine.instance = new VisualIntelligenceEngine();
    }
    return VisualIntelligenceEngine.instance;
  }

  classifyVisualNeed(subject: string, topic: string): 'REQUIRED' | 'BENEFICIAL' | 'OPTIONAL' | 'NOT_REQUIRED' {
    const s = subject.toLowerCase();
    const t = topic.toLowerCase();
    if (s.includes('math') && (t.includes('geometry') || t.includes('trigonometry') || t.includes('graph'))) {
      return 'REQUIRED';
    }
    if (s.includes('physical') && (t.includes('circuit') || t.includes('mechanics') || t.includes('wave'))) {
      return 'REQUIRED';
    }
    if (s.includes('life') && (t.includes('cell') || t.includes('anatomy') || t.includes('system'))) {
      return 'REQUIRED';
    }
    return 'OPTIONAL';
  }

  generateDeterministicSvg(category: string): string {
    switch (category) {
      case 'geometry':
        return `<svg viewBox="0 0 200 200" xmlns="http://www.w3.org/2000/svg"><polygon points="100,20 180,180 20,180" fill="none" stroke="black" stroke-width="2"/><text x="95" y="15">A</text><text x="185" y="190">B</text><text x="10" y="190">C</text></svg>`;
      case 'circuit':
        return `<svg viewBox="0 0 200 100" xmlns="http://www.w3.org/2000/svg"><rect x="40" y="30" width="120" height="40" fill="none" stroke="black" stroke-width="2"/><circle cx="100" cy="50" r="10" fill="none" stroke="black"/><text x="95" y="55">V</text></svg>`;
      default:
        return `<svg viewBox="0 0 200 200" xmlns="http://www.w3.org/2000/svg"><circle cx="100" cy="100" r="80" fill="none" stroke="black" stroke-width="2"/></svg>`;
    }
  }

  validateVisual(asset: VisualAsset): boolean {
    return asset.classification !== 'REQUIRED' || !!asset.svgContent;
  }
}

export const visualIntelligence = VisualIntelligenceEngine.getInstance();
