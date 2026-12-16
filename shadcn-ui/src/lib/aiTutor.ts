export interface AIPersonality {
  name: string;
  style: string;
  expertise: string[];
}

export const aiPersonalities: AIPersonality[] = [
  {
    name: "Professor Sarah",
    style: "encouraging and patient",
    expertise: ["Mathematics", "Physics", "Problem-solving strategies"]
  },
  {
    name: "Teacher Mike",
    style: "enthusiastic and interactive", 
    expertise: ["English", "Literature", "Creative writing"]
  },
  {
    name: "Dr. Nomsa",
    style: "methodical and thorough",
    expertise: ["Chemistry", "Biology", "Scientific method"]
  }
];

export class EducationalAI {
  private currentSubject: string = '';
  private studentLevel: string = '';
  private conversationHistory: string[] = [];

  setContext(subject: string, level: string) {
    this.currentSubject = subject;
    this.studentLevel = level;
  }

  addToHistory(message: string) {
    this.conversationHistory.push(message);
    // Keep only last 10 messages for context
    if (this.conversationHistory.length > 10) {
      this.conversationHistory = this.conversationHistory.slice(-10);
    }
  }

  generateResponse(userInput: string, messageType: 'text' | 'photo' | 'question_request' = 'text'): string {
    this.addToHistory(userInput);
    
    const responses = this.getContextualResponses(userInput, messageType);
    return this.selectBestResponse(responses, userInput);
  }

  private getContextualResponses(input: string, type: string): string[] {
    const baseResponses: string[] = [];
    
    // Subject-specific responses
    if (this.currentSubject.toLowerCase().includes('math')) {
      baseResponses.push(...this.getMathResponses(input, type));
    } else if (this.currentSubject.toLowerCase().includes('english')) {
      baseResponses.push(...this.getEnglishResponses(input, type));
    } else if (this.currentSubject.toLowerCase().includes('science')) {
      baseResponses.push(...this.getScienceResponses(input, type));
    } else if (this.currentSubject.toLowerCase().includes('afrikaans')) {
      baseResponses.push(...this.getAfrikaansResponses(input, type));
    }

    // General educational responses
    baseResponses.push(...this.getGeneralEducationalResponses(input, type));
    
    return baseResponses;
  }

  private getMathResponses(input: string, type: string): string[] {
    const responses = [];
    
    if (type === 'photo') {
      responses.push(
        "🔍 I can see your math problem! Let me analyze this step by step. Mathematics is all about breaking complex problems into smaller, manageable parts.",
        "📐 Looking at your equation, I notice we can use the BODMAS rule here. Let me guide you through each step so you understand the logic behind it.",
        "✨ Great question! This type of problem appears frequently in South African matric exams. Here's how we approach it systematically..."
      );
    } else if (input.toLowerCase().includes('help') || input.toLowerCase().includes('stuck')) {
      responses.push(
        "🤔 I understand you're feeling stuck! That's completely normal in mathematics. Let's break this down together. What specific part is confusing you?",
        "💡 Remember, every math problem has a logical path to the solution. Let's identify what we know and what we need to find. Can you tell me what information you have?",
        "🎯 Let's use George Polya's problem-solving method: 1) Understand the problem, 2) Make a plan, 3) Execute the plan, 4) Review. Which step are you on?"
      );
    } else if (input.toLowerCase().includes('formula') || input.toLowerCase().includes('equation')) {
      responses.push(
        "📚 Formulas are tools that help us solve problems efficiently! Let me explain not just WHAT this formula is, but WHY it works and WHEN to use it.",
        "🔢 This formula comes from fundamental mathematical principles. Understanding its derivation will help you remember and apply it correctly.",
        "⚡ Here's a memory trick for this formula, plus I'll show you how it connects to other concepts you've learned!"
      );
    }
    
    return responses;
  }

  private getEnglishResponses(input: string, type: string): string[] {
    const responses = [];
    
    if (type === 'photo') {
      responses.push(
        "📖 I can see your English text! Let me help you analyze this piece. Literature is about understanding human experiences and expressing ideas clearly.",
        "✍️ Looking at this passage, I notice several literary devices we can explore. Let's examine how the author creates meaning through language.",
        "🎭 This reminds me of themes we often see in South African literature. Let me connect this to works by authors like Nadine Gordimer or J.M. Coetzee."
      );
    } else if (input.toLowerCase().includes('essay') || input.toLowerCase().includes('write')) {
      responses.push(
        "✨ Essay writing is like building a house - you need a strong foundation (introduction), solid walls (body paragraphs), and a good roof (conclusion). What's your topic?",
        "📝 Great writing comes from clear thinking! Let's start by organizing your ideas. What's your main argument or thesis?",
        "🎯 Remember the PEEL method: Point, Evidence, Explanation, Link. This structure will make your essays much stronger!"
      );
    } else if (input.toLowerCase().includes('poem') || input.toLowerCase().includes('poetry')) {
      responses.push(
        "🌟 Poetry is the music of language! Let's explore how poets use rhythm, imagery, and metaphor to create emotional impact.",
        "🎵 When analyzing poetry, I always look for: What is the poet saying? How are they saying it? Why does it matter? Let's apply this framework.",
        "💫 This poem uses techniques that are common in both English and South African poetry. Let me show you the patterns!"
      );
    }
    
    return responses;
  }

  private getScienceResponses(input: string, type: string): string[] {
    const responses = [];
    
    if (type === 'photo') {
      responses.push(
        "🔬 Excellent! I can see your science problem. Science is about understanding how our world works through observation and experimentation.",
        "⚗️ Looking at this diagram/equation, I can help you understand the underlying principles. Let's connect theory to real-world applications!",
        "🌍 This concept appears in many South African contexts - from mining chemistry to renewable energy. Let me show you the connections!"
      );
    } else if (input.toLowerCase().includes('experiment') || input.toLowerCase().includes('practical')) {
      responses.push(
        "🧪 Experiments help us test our understanding! Let's think about what we're trying to prove and how we can measure it accurately.",
        "📊 Good science requires careful observation and measurement. What variables are we controlling, and what are we measuring?",
        "🔍 The scientific method is our guide: Question → Hypothesis → Experiment → Analysis → Conclusion. Where are we in this process?"
      );
    } else if (input.toLowerCase().includes('formula') || input.toLowerCase().includes('law')) {
      responses.push(
        "⚡ Scientific laws describe patterns in nature! Let me explain not just the formula, but the real-world phenomena it describes.",
        "🌟 This principle was discovered through careful experimentation. Understanding the history helps us appreciate its significance!",
        "🔧 Let's see how this law applies to everyday situations in South Africa - from load-shedding to water purification!"
      );
    }
    
    return responses;
  }

  private getAfrikaansResponses(input: string, type: string): string[] {
    const responses = [];
    
    if (type === 'photo') {
      responses.push(
        "📚 Ek kan jou Afrikaanse teks sien! Kom ons ontleed hierdie stuk saam. Afrikaans is 'n ryk taal met 'n unieke geskiedenis.",
        "✍️ Hierdie teks bevat interessante taalpatrone. Kom ons kyk na die grammatika en betekenis saam.",
        "🌍 Afrikaans literatuur weerspieël die Suid-Afrikaanse ervaring. Kom ons verbind dit met bekende skrywers soos Breyten Breytenbach."
      );
    } else if (input.toLowerCase().includes('grammatika') || input.toLowerCase().includes('grammar')) {
      responses.push(
        "📖 Afrikaanse grammatika het sy eie reëls en patrone. Kom ons maak dit eenvoudig en verstaanbaar!",
        "🎯 Onthou: Afrikaans het geen vervoeging van werkwoorde nie, wat dit makliker maak as ander tale. Kom ons gebruik dit tot ons voordeel!",
        "✨ Hierdie grammatikaregel kom gereeld in eksamen voor. Kom ons oefen met praktiese voorbeelde!"
      );
    }
    
    return responses;
  }

  private getGeneralEducationalResponses(input: string, type: string): string[] {
    const responses = [];
    
    // Motivational and encouraging responses
    if (input.toLowerCase().includes('difficult') || input.toLowerCase().includes('hard')) {
      responses.push(
        "💪 I understand this feels challenging right now! Remember, every expert was once a beginner. The fact that you're asking questions shows you're learning!",
        "🌱 Learning is like growing a plant - it takes time, patience, and the right conditions. You're doing great by seeking help!",
        "🎯 Difficulty is just another word for 'growth opportunity.' Let's break this into smaller steps that feel more manageable."
      );
    }
    
    // Study strategy responses
    if (input.toLowerCase().includes('study') || input.toLowerCase().includes('prepare')) {
      responses.push(
        "📚 Effective studying is about quality, not just quantity! Let me share some proven techniques that work well for South African students.",
        "🧠 Your brain learns best through active engagement. Let's create a study plan that includes practice, review, and application!",
        "⏰ Spaced repetition and active recall are your best friends! Here's how to use them effectively for your subjects."
      );
    }
    
    // Exam preparation
    if (input.toLowerCase().includes('exam') || input.toLowerCase().includes('test')) {
      responses.push(
        "🎯 Exam success comes from understanding concepts, not just memorizing! Let's focus on building your deep understanding.",
        "📋 Good exam technique is as important as knowledge. Let me share strategies for managing time and anxiety during tests.",
        "✅ Past papers are gold for exam prep! They show you exactly what examiners expect. Let's practice with real examples."
      );
    }
    
    // General encouragement
    responses.push(
      "🌟 You're asking excellent questions! Curiosity is the foundation of all learning. Keep that questioning spirit alive!",
      "🚀 I'm here to help you succeed! Together, we can tackle any academic challenge. What would you like to explore next?",
      "💡 Learning is a journey, not a destination. Every question you ask brings you closer to mastery!"
    );
    
    return responses;
  }

  private selectBestResponse(responses: string[], userInput: string): string {
    // Simple selection based on input keywords and randomization
    const keywordMatches = responses.filter(response => 
      this.hasRelevantKeywords(response, userInput)
    );
    
    if (keywordMatches.length > 0) {
      return keywordMatches[Math.floor(Math.random() * keywordMatches.length)];
    }
    
    return responses[Math.floor(Math.random() * responses.length)];
  }

  private hasRelevantKeywords(response: string, userInput: string): boolean {
    const inputWords = userInput.toLowerCase().split(' ');
    const responseWords = response.toLowerCase().split(' ');
    
    return inputWords.some(word => 
      word.length > 3 && responseWords.some(rWord => rWord.includes(word))
    );
  }

  generateQuestions(subject: string, module: string, difficulty: 'easy' | 'medium' | 'hard' = 'medium'): string[] {
    const questionBank = this.getQuestionBank(subject, module, difficulty);
    const selectedQuestions = [];
    
    // Select 5 random questions
    for (let i = 0; i < Math.min(5, questionBank.length); i++) {
      const randomIndex = Math.floor(Math.random() * questionBank.length);
      selectedQuestions.push(questionBank[randomIndex]);
      questionBank.splice(randomIndex, 1); // Remove to avoid duplicates
    }
    
    return selectedQuestions;
  }

  private getQuestionBank(subject: string, module: string, difficulty: string): string[] {
    // This would be expanded with a comprehensive question database
    const questions: Record<string, string[]> = {
      'math_algebra_easy': [
        'Solve for x: 2x + 5 = 13',
        'Simplify: 3(x + 4) - 2x',
        'If y = 2x + 1, find y when x = 3',
        'Factor: x² - 9',
        'Solve: x/3 = 4'
      ],
      'math_algebra_medium': [
        'Solve the system: 2x + y = 7, x - y = 2',
        'Find the vertex of y = x² - 4x + 3',
        'Solve: x² - 5x + 6 = 0',
        'Simplify: (x² - 4)/(x - 2)',
        'If f(x) = x² + 2x, find f(x+1)'
      ],
      'english_literature_medium': [
        'Identify the main theme in the poem you\'re studying',
        'Explain how the author uses symbolism in Chapter 3',
        'Compare the protagonist\'s character development',
        'Analyze the use of metaphor in the opening stanza',
        'Discuss the historical context of this literary work'
      ]
    };
    
    const key = `${subject.toLowerCase()}_${module.toLowerCase()}_${difficulty}`;
    return questions[key] || [
      `Here's a ${difficulty} question about ${module} in ${subject}:`,
      `Let's practice ${module} concepts with this ${difficulty} problem:`,
      `Try this ${difficulty} ${subject} question focusing on ${module}:`
    ];
  }
}

export const aiTutor = new EducationalAI();