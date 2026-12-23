// OCR Processing System for Lamp Of Wisdom
import { toast } from 'sonner';

export interface OCRResult {
  text: string;
  confidence: number;
  boundingBoxes: Array<{
    text: string;
    x: number;
    y: number;
    width: number;
    height: number;
  }>;
  language: string;
  processingTime: number;
}

export interface MathProblem {
  id: string;
  originalImage: string;
  extractedText: string;
  problemType: 'algebra' | 'geometry' | 'calculus' | 'statistics' | 'arithmetic' | 'trigonometry';
  difficulty: 'easy' | 'medium' | 'hard';
  subject: string;
  grade: string;
  solution: MathSolution;
  createdAt: string;
}

export interface MathSolution {
  steps: Array<{
    stepNumber: number;
    description: string;
    equation?: string;
    explanation: string;
    image?: string;
  }>;
  finalAnswer: string;
  alternativeMethods?: string[];
  relatedConcepts: string[];
  practiceProblems: string[];
}

export class OCRProcessor {
  private static instance: OCRProcessor;
  private worker: Awaited<ReturnType<typeof import('tesseract.js').createWorker>> | null = null;
  private isInitialized = false;

  static getInstance(): OCRProcessor {
    if (!OCRProcessor.instance) {
      OCRProcessor.instance = new OCRProcessor();
    }
    return OCRProcessor.instance;
  }

  async initialize(): Promise<void> {
    if (this.isInitialized) return;

    try {
      // Initialize Tesseract.js for OCR
      const { createWorker } = await import('tesseract.js');
      this.worker = await createWorker('eng+afr+nld+fra+deu+spa+por');
      
      this.isInitialized = true;
      console.log('OCR Processor initialized successfully');
    } catch (error) {
      console.error('Failed to initialize OCR processor:', error);
      throw new Error('OCR initialization failed');
    }
  }

  async processImage(imageFile: File | string): Promise<OCRResult> {
    if (!this.isInitialized) {
      await this.initialize();
    }

    const startTime = Date.now();

    try {
      if (!this.worker) {
        throw new Error('OCR engine is not ready');
      }

      const { data } = await this.worker.recognize(imageFile);
      
      return {
        text: data.text,
        confidence: data.confidence,
        boundingBoxes: (data.blocks ?? []).flatMap(block =>
          block.paragraphs.flatMap(paragraph =>
            paragraph.lines.flatMap(line =>
              line.words.map(word => ({
                text: word.text,
                x: word.bbox.x0,
                y: word.bbox.y0,
                width: word.bbox.x1 - word.bbox.x0,
                height: word.bbox.y1 - word.bbox.y0
              }))
            )
          )
        ),
        language: data.text.length > 0 ? this.detectLanguage(data.text) : 'en',
        processingTime: Date.now() - startTime
      };
    } catch (error) {
      console.error('OCR processing failed:', error);
      throw new Error('Failed to process image with OCR');
    }
  }

  async processMathProblem(imageFile: File): Promise<MathProblem> {
    const ocrResult = await this.processImage(imageFile);
    const mathText = this.cleanMathText(ocrResult.text);
    
    const problemType = this.identifyMathProblemType(mathText);
    const difficulty = this.assessDifficulty(mathText, problemType);
    const solution = await this.generateMathSolution(mathText, problemType);

    return {
      id: `math_${Date.now()}_${Math.random().toString(36).substr(2, 9)}`,
      originalImage: URL.createObjectURL(imageFile),
      extractedText: mathText,
      problemType,
      difficulty,
      subject: this.identifySubject(mathText, problemType),
      grade: this.estimateGradeLevel(mathText, problemType, difficulty),
      solution,
      createdAt: new Date().toISOString()
    };
  }

  private cleanMathText(text: string): string {
    // Clean and normalize mathematical expressions
    return text
      .replace(/[|]/g, '1')  // Common OCR mistake
      .replace(/[O]/g, '0')  // O to 0
      .replace(/[l]/g, '1')  // l to 1
      .replace(/×/g, '*')    // Multiplication symbol
      .replace(/÷/g, '/')    // Division symbol
      .replace(/−/g, '-')    // Minus sign
      .replace(/\s+/g, ' ')  // Multiple spaces to single
      .trim();
  }

  private identifyMathProblemType(text: string): MathProblem['problemType'] {
    const lowerText = text.toLowerCase();
    
    if (lowerText.includes('sin') || lowerText.includes('cos') || lowerText.includes('tan') || 
        lowerText.includes('angle') || lowerText.includes('triangle')) {
      return 'trigonometry';
    }
    
    if (lowerText.includes('derivative') || lowerText.includes('integral') || 
        lowerText.includes('limit') || lowerText.includes('dx') || lowerText.includes('dy')) {
      return 'calculus';
    }
    
    if (lowerText.includes('mean') || lowerText.includes('median') || 
        lowerText.includes('standard deviation') || lowerText.includes('probability')) {
      return 'statistics';
    }
    
    if (lowerText.includes('area') || lowerText.includes('perimeter') || 
        lowerText.includes('volume') || lowerText.includes('circle') || lowerText.includes('rectangle')) {
      return 'geometry';
    }
    
    if (text.includes('x') || text.includes('y') || text.includes('=') || 
        lowerText.includes('solve') || lowerText.includes('equation')) {
      return 'algebra';
    }
    
    return 'arithmetic';
  }

  private assessDifficulty(text: string, type: MathProblem['problemType']): MathProblem['difficulty'] {
    const complexityIndicators = [
      'derivative', 'integral', 'matrix', 'logarithm', 'exponential',
      'trigonometric', 'polynomial', 'quadratic', 'cubic', 'factorial'
    ];
    
    const complexCount = complexityIndicators.filter(indicator => 
      text.toLowerCase().includes(indicator)
    ).length;
    
    if (complexCount >= 3 || type === 'calculus') return 'hard';
    if (complexCount >= 1 || type === 'trigonometry' || type === 'algebra') return 'medium';
    return 'easy';
  }

  private identifySubject(text: string, type: MathProblem['problemType']): string {
    const subjectMap: Record<MathProblem['problemType'], string> = {
      'algebra': 'Mathematics',
      'geometry': 'Mathematics',
      'calculus': 'Advanced Mathematics',
      'statistics': 'Statistics',
      'arithmetic': 'Basic Mathematics',
      'trigonometry': 'Trigonometry'
    };
    
    return subjectMap[type];
  }

  private estimateGradeLevel(text: string, type: MathProblem['problemType'], difficulty: MathProblem['difficulty']): string {
    const gradeMap: Record<MathProblem['problemType'], Record<MathProblem['difficulty'], string>> = {
      'arithmetic': { easy: 'Grade 4-6', medium: 'Grade 7-8', hard: 'Grade 9' },
      'algebra': { easy: 'Grade 8-9', medium: 'Grade 10-11', hard: 'Grade 12' },
      'geometry': { easy: 'Grade 7-9', medium: 'Grade 10-11', hard: 'Grade 12' },
      'trigonometry': { easy: 'Grade 10', medium: 'Grade 11', hard: 'Grade 12' },
      'statistics': { easy: 'Grade 10-11', medium: 'Grade 12', hard: 'University' },
      'calculus': { easy: 'Grade 12', medium: 'University', hard: 'Advanced University' }
    };
    
    return gradeMap[type][difficulty];
  }

  private async generateMathSolution(text: string, type: MathProblem['problemType']): Promise<MathSolution> {
    // This would integrate with an AI service for step-by-step solutions
    // For now, providing a structured template
    
    const steps = await this.generateSolutionSteps(text, type);
    const finalAnswer = this.extractOrGenerateAnswer(text, steps);
    
    return {
      steps,
      finalAnswer,
      alternativeMethods: this.generateAlternativeMethods(type),
      relatedConcepts: this.getRelatedConcepts(type),
      practiceProblems: this.generatePracticeProblems(type)
    };
  }

  private async generateSolutionSteps(text: string, type: MathProblem['problemType']): Promise<MathSolution['steps']> {
    // AI-powered step generation would go here
    // For now, providing example steps based on problem type
    
    const stepTemplates: Record<MathProblem['problemType'], MathSolution['steps']> = {
      'algebra': [
        {
          stepNumber: 1,
          description: 'Identify the equation and variables',
          explanation: 'Look for the unknown variable (usually x or y) and the given equation.',
          equation: text.includes('=') ? text.split('=')[0].trim() + ' = ' + text.split('=')[1].trim() : text
        },
        {
          stepNumber: 2,
          description: 'Isolate the variable',
          explanation: 'Use algebraic operations to get the variable by itself on one side.',
        },
        {
          stepNumber: 3,
          description: 'Solve for the variable',
          explanation: 'Perform the final calculations to find the value of the variable.',
        }
      ],
      'geometry': [
        {
          stepNumber: 1,
          description: 'Identify the geometric shape and given measurements',
          explanation: 'Determine what shape we\'re working with and what measurements are provided.',
        },
        {
          stepNumber: 2,
          description: 'Apply the appropriate formula',
          explanation: 'Use the correct geometric formula for the calculation needed.',
        },
        {
          stepNumber: 3,
          description: 'Calculate the result',
          explanation: 'Substitute the values into the formula and compute the answer.',
        }
      ],
      'arithmetic': [
        {
          stepNumber: 1,
          description: 'Set up the calculation',
          explanation: 'Organize the numbers and identify the operation needed.',
        },
        {
          stepNumber: 2,
          description: 'Perform the calculation',
          explanation: 'Execute the mathematical operation step by step.',
        }
      ],
      'calculus': [
        {
          stepNumber: 1,
          description: 'Identify the calculus operation',
          explanation: 'Determine if this is a derivative, integral, or limit problem.',
        },
        {
          stepNumber: 2,
          description: 'Apply calculus rules',
          explanation: 'Use the appropriate calculus rules and formulas.',
        },
        {
          stepNumber: 3,
          description: 'Simplify the result',
          explanation: 'Reduce the expression to its simplest form.',
        }
      ],
      'trigonometry': [
        {
          stepNumber: 1,
          description: 'Identify the trigonometric function',
          explanation: 'Determine which trig functions (sin, cos, tan) are involved.',
        },
        {
          stepNumber: 2,
          description: 'Apply trigonometric identities',
          explanation: 'Use the appropriate trig identities and formulas.',
        },
        {
          stepNumber: 3,
          description: 'Calculate the final value',
          explanation: 'Compute the numerical result using a calculator if needed.',
        }
      ],
      'statistics': [
        {
          stepNumber: 1,
          description: 'Organize the data',
          explanation: 'Arrange the given data in order or appropriate format.',
        },
        {
          stepNumber: 2,
          description: 'Apply statistical formula',
          explanation: 'Use the correct statistical formula for the required calculation.',
        },
        {
          stepNumber: 3,
          description: 'Interpret the result',
          explanation: 'Explain what the calculated value means in context.',
        }
      ]
    };
    
    return stepTemplates[type] || stepTemplates['arithmetic'];
  }

  private extractOrGenerateAnswer(text: string, steps: MathSolution['steps']): string {
    // Try to extract answer from text or generate based on problem type
    const answerMatch = text.match(/=\s*([0-9.,-]+)/);
    if (answerMatch) {
      return answerMatch[1];
    }
    
    return 'Solution completed - refer to step-by-step process above';
  }

  private generateAlternativeMethods(type: MathProblem['problemType']): string[] {
    const methodMap: Record<MathProblem['problemType'], string[]> = {
      'algebra': ['Substitution method', 'Elimination method', 'Graphical method'],
      'geometry': ['Coordinate geometry approach', 'Trigonometric approach', 'Similar triangles method'],
      'calculus': ['Integration by parts', 'Substitution method', 'Numerical approximation'],
      'trigonometry': ['Unit circle approach', 'Right triangle method', 'Trigonometric identities'],
      'statistics': ['Formula method', 'Calculator method', 'Software calculation'],
      'arithmetic': ['Mental math', 'Long division', 'Estimation method']
    };
    
    return methodMap[type] || [];
  }

  private getRelatedConcepts(type: MathProblem['problemType']): string[] {
    const conceptMap: Record<MathProblem['problemType'], string[]> = {
      'algebra': ['Linear equations', 'Quadratic equations', 'Systems of equations', 'Factoring'],
      'geometry': ['Area and perimeter', 'Volume and surface area', 'Similarity and congruence', 'Coordinate geometry'],
      'calculus': ['Limits', 'Derivatives', 'Integrals', 'Chain rule', 'Product rule'],
      'trigonometry': ['Unit circle', 'Trigonometric identities', 'Law of sines', 'Law of cosines'],
      'statistics': ['Mean and median', 'Standard deviation', 'Probability', 'Normal distribution'],
      'arithmetic': ['Order of operations', 'Fractions and decimals', 'Percentages', 'Ratios and proportions']
    };
    
    return conceptMap[type] || [];
  }

  private generatePracticeProblems(type: MathProblem['problemType']): string[] {
    const practiceMap: Record<MathProblem['problemType'], string[]> = {
      'algebra': [
        'Solve: 2x + 5 = 13',
        'Find x: x² - 4x + 3 = 0',
        'Simplify: (x + 2)(x - 3)'
      ],
      'geometry': [
        'Find the area of a circle with radius 5cm',
        'Calculate the volume of a cube with side length 4m',
        'Find the perimeter of a rectangle 6cm × 8cm'
      ],
      'arithmetic': [
        'Calculate: 15 × 23',
        'Find: 144 ÷ 12',
        'Solve: 25% of 80'
      ],
      'calculus': [
        'Find the derivative of x³ + 2x² - 5x + 1',
        'Evaluate: ∫(2x + 3)dx',
        'Find the limit of (x² - 1)/(x - 1) as x approaches 1'
      ],
      'trigonometry': [
        'Find sin(30°)',
        'Solve: cos(x) = 0.5 for 0° ≤ x ≤ 360°',
        'Calculate the height of a building using angle of elevation'
      ],
      'statistics': [
        'Find the mean of: 5, 8, 12, 15, 20',
        'Calculate the standard deviation of the dataset',
        'What is the probability of rolling a 6 on a fair die?'
      ]
    };
    
    return practiceMap[type] || [];
  }

  private detectLanguage(text: string): string {
    // Simple language detection based on common words
    const languagePatterns = {
      'af': ['en', 'die', 'van', 'is', 'wat', 'met', 'vir'],
      'zu': ['ngi', 'ku', 'uma', 'nge', 'uku', 'nga'],
      'xh': ['ndi', 'uku', 'nge', 'nga', 'uma', 'oko'],
      'en': ['the', 'and', 'is', 'in', 'to', 'of', 'a']
    };
    
    const lowerText = text.toLowerCase();
    let maxMatches = 0;
    let detectedLang = 'en';
    
    for (const [lang, patterns] of Object.entries(languagePatterns)) {
      const matches = patterns.filter(pattern => lowerText.includes(pattern)).length;
      if (matches > maxMatches) {
        maxMatches = matches;
        detectedLang = lang;
      }
    }
    
    return detectedLang;
  }

  async cleanup(): Promise<void> {
    if (this.worker) {
      await this.worker.terminate();
      this.worker = null;
      this.isInitialized = false;
    }
  }
}

export const ocrProcessor = OCRProcessor.getInstance();