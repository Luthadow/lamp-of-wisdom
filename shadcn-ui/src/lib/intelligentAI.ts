import { User, StudySession, UserProgress } from '@/types';
import { AdaptiveTeacher, createTeacher, TeachingMode } from './teachingModes';

export class IntelligentAITutor {
  private userName: string = '';
  private lastSession: StudySession | null = null;
  private userProgress: UserProgress[] = [];
  private conversationHistory: string[] = [];
  private currentSubject: string = '';
  private currentTeachingMode: TeachingMode = 'lecture';
  private teacher: AdaptiveTeacher | null = null;

  setUserContext(user: User, lastSession: StudySession | null, progress: UserProgress[]) {
    this.userName = user.name;
    this.lastSession = lastSession;
    this.userProgress = progress;
  }

  setCurrentSubject(subject: string) {
    this.currentSubject = subject;
    this.updateTeacher();
  }

  setTeachingMode(mode: TeachingMode) {
    this.currentTeachingMode = mode;
    this.updateTeacher();
  }

  private updateTeacher() {
    if (this.currentSubject && this.userName) {
      this.teacher = createTeacher({
        mode: this.currentTeachingMode,
        subject: this.currentSubject,
        topic: '',
        userName: this.userName,
        userLevel: 'intermediate'
      });
    }
  }

  generateResponse(userInput: string): string {
    const input = userInput.toLowerCase().trim();
    this.addToHistory(userInput);

    // Check for teaching mode switches
    const modeSwitch = this.detectModeSwitch(input);
    if (modeSwitch) {
      this.setTeachingMode(modeSwitch);
      return this.getModeChangeMessage(modeSwitch);
    }

    // Analyze user intent
    const intent = this.analyzeIntent(input);
    
    // Use adaptive teacher if available
    if (this.teacher) {
      return this.teacher.generateResponse(userInput, intent.type);
    }

    // Fallback to basic responses
    switch (intent.type) {
      case 'study_request':
        return this.handleStudyRequest(intent.subject, userInput);
      case 'math_question':
        return this.handleMathQuestion(input);
      case 'help_request':
        return this.handleHelpRequest(input);
      case 'explanation_request':
        return this.handleExplanationRequest(input);
      case 'greeting':
        return this.handleGreeting();
      case 'problem_solving':
        return this.handleProblemSolving(input);
      default:
        return this.handleGeneralQuery(input);
    }
  }

  private detectModeSwitch(input: string): TeachingMode | null {
    if (input.includes('lecture mode') || input.includes('teach me like') || input.includes('explain like a teacher')) {
      return 'lecture';
    }
    if (input.includes('socratic') || input.includes('ask me questions') || input.includes('guide me with questions')) {
      return 'socratic';
    }
    if (input.includes('exam mode') || input.includes('test me') || input.includes('assess me') || input.includes('practice exam')) {
      return 'exam_prep';
    }
    if (input.includes('motivate me') || input.includes('encourage me') || input.includes('boost confidence') || input.includes('struggling')) {
      return 'motivation';
    }
    if (input.includes('in isizulu') || input.includes('in afrikaans') || input.includes('in french') || input.includes('in spanish') || 
        input.includes('ngisizulu') || input.includes('teach me') && (input.includes('zulu') || input.includes('afrikaans'))) {
      return 'multilingual';
    }
    return null;
  }

  private getModeChangeMessage(mode: TeachingMode): string {
    switch (mode) {
      case 'lecture':
        return `📚 **Lecture Mode Activated** 📚

Perfect, ${this.userName}! I'm now in teacher mode - I'll explain concepts clearly and systematically, just like in a classroom.

**What I'll do:**
- Give structured explanations
- Provide step-by-step breakdowns
- Include examples and practice problems
- Offer comprehensive coverage of topics

What subject would you like me to teach you about today?`;

      case 'socratic':
        return `🤔 **Socratic Method Activated** 🤔

Excellent choice, ${this.userName}! I'll now guide you to discover knowledge through thoughtful questions rather than just giving you answers.

**How this works:**
- I'll ask you guiding questions
- You think through the problems
- We build understanding together
- You develop critical thinking skills

This method helps you truly understand concepts, not just memorize them. What topic shall we explore together?`;

      case 'exam_prep':
        return `⏰ **EXAM PREPARATION MODE ACTIVATED** ⏰

Ready for serious assessment, ${this.userName}? I'm now your strict examiner.

**Assessment Conditions:**
- Timed questions with deadlines
- Strict marking criteria
- No hints during tests
- Complete solutions required
- Formal feedback provided

**Available Assessments:**
- Mathematics (All levels)
- English (Literature & Writing)
- Sciences (Physics, Chemistry, Biology)

Which subject would you like to be formally assessed on? I'll provide exam-standard questions with time limits.`;

      case 'motivation':
        return `💪 **Motivation & Support Mode Activated** 💪

Hey there, amazing ${this.userName}! I'm now your personal learning cheerleader and confidence coach!

**What I'll provide:**
- Encouraging feedback and support
- Confidence-building strategies
- Positive reinforcement
- Help overcoming learning challenges
- Mental support for difficult topics

**Remember:** You're capable of incredible things! Every expert was once a beginner, and every mistake is a step toward mastery.

What's challenging you today? Let's tackle it together with positivity and determination! 🌟`;

      case 'multilingual':
        return `🌍 **Multilingual Teaching Mode Activated** 🌍

Wonderful, ${this.userName}! I can now teach you in multiple languages to enhance your understanding!

**Available Languages:**
- **English** - Full instruction in English
- **isiZulu** - "Ngifuna ukufunda ngesiZulu"
- **Afrikaans** - "Ek wil in Afrikaans leer"
- **Français** - "Je veux apprendre en français"
- **Español** - "Quiero aprender en español"

**How to use:** Simply tell me what you want to learn and in which language!

Example: "Teach me photosynthesis in isiZulu" or "Explain algebra in Afrikaans"

What subject would you like to explore, and in which language? 🌟`;

      default:
        return `Teaching mode updated to ${mode}. How can I help you learn today?`;
    }
  }

  private analyzeIntent(input: string): { type: string; subject?: string; topic?: string } {
    // Study requests
    if (input.includes('study') || input.includes('learn') || input.includes('practice')) {
      if (input.includes('math') || input.includes('mathematics')) {
        return { type: 'study_request', subject: 'mathematics' };
      }
      if (input.includes('english') || input.includes('literature')) {
        return { type: 'study_request', subject: 'english' };
      }
      if (input.includes('science') || input.includes('physics') || input.includes('chemistry')) {
        return { type: 'study_request', subject: 'science' };
      }
      return { type: 'study_request' };
    }

    // Math-specific queries
    if (input.includes('equation') || input.includes('solve') || input.includes('calculate') || 
        input.includes('algebra') || input.includes('geometry') || input.includes('calculus')) {
      return { type: 'math_question' };
    }

    // Help requests
    if (input.includes('help') || input.includes('stuck') || input.includes('confused') || 
        input.includes("don't understand")) {
      return { type: 'help_request' };
    }

    // Explanation requests
    if (input.includes('explain') || input.includes('what is') || input.includes('how does') || 
        input.includes('why') || input.includes('show me')) {
      return { type: 'explanation_request' };
    }

    // Greetings
    if (input.includes('hello') || input.includes('hi') || input.includes('good morning') || 
        input.includes('good afternoon') || input.includes('hey')) {
      return { type: 'greeting' };
    }

    // Problem solving
    if (input.includes('problem') || input.includes('question') || input.includes('exercise')) {
      return { type: 'problem_solving' };
    }

    return { type: 'general' };
  }

  private handleStudyRequest(subject?: string, originalInput?: string): string {
    if (subject === 'mathematics') {
      this.setCurrentSubject('mathematics');
      return `Perfect, ${this.userName}! Let's dive into mathematics together! 📐

Mathematics is such a fascinating subject - it's the language of the universe! Here's how we can start:

**What would you like to focus on today?**
• **Algebra** - Equations, functions, and problem-solving
• **Geometry** - Shapes, angles, and spatial relationships  
• **Calculus** - Derivatives and integrals (for advanced students)
• **Statistics** - Data analysis and probability

**Choose Your Learning Style:**
• **"Lecture mode"** - I'll teach like your classroom teacher
• **"Socratic mode"** - I'll guide you with questions to discover concepts
• **"Exam mode"** - Strict assessment with timed questions
• **"Motivate me"** - Encouraging support and confidence building

Or tell me about a specific math problem you're working on! I can help you understand the concepts step by step.

What math topic interests you most right now? 🤔`;
    }

    if (subject === 'english') {
      this.setCurrentSubject('english');
      return `Excellent choice, ${this.userName}! English opens up worlds of communication and creativity! 📚

Let's explore English together:

**What aspect would you like to work on?**
• **Literature Analysis** - Understanding poems, novels, and plays
• **Essay Writing** - Structuring arguments and expressing ideas clearly
• **Grammar & Language** - Perfecting your language mechanics
• **Reading Comprehension** - Analyzing and interpreting texts

**Choose Your Learning Style:**
• **"Lecture mode"** - Structured teaching like in class
• **"Socratic mode"** - Discovery through guided questions
• **"Exam mode"** - Formal assessment and practice
• **"Motivate me"** - Supportive and encouraging guidance

What specific English topic would you like to start with?`;
    }

    return `Great! I love your enthusiasm for learning, ${this.userName}! 🌟

Which subject would you like to study today?
• Mathematics
• English  
• Science
• Or tell me about any specific topic you have in mind!

**Pro Tip:** You can also choose how you want to learn:
• Say **"lecture mode"** for structured teaching
• Say **"ask me questions"** for Socratic method
• Say **"test me"** for exam preparation
• Say **"motivate me"** for encouraging support

I'm here to make learning engaging and help you truly understand the concepts!`;
  }

  private handleMathQuestion(input: string): string {
    if (input.includes('algebra') || input.includes('equation')) {
      return `Excellent, ${this.userName}! Algebra is like solving puzzles - very rewarding once you get the hang of it! 🧩

**Let's start with the fundamentals:**

1. **Linear Equations** (like 2x + 5 = 13)
   - Isolate the variable by doing the same operation to both sides
   - Example: 2x + 5 = 13 → 2x = 8 → x = 4

2. **Quadratic Equations** (like x² - 5x + 6 = 0)
   - Can be solved by factoring, completing the square, or quadratic formula

**Try this:** Solve for x: 3x - 7 = 14

Can you work through this step by step? I'll guide you if you get stuck! 

**Want different teaching styles?**
• Say **"lecture mode"** for detailed explanations
• Say **"ask me questions"** to discover the method yourself
• Say **"test me"** for timed practice problems

What's your first step?`;
    }

    if (input.includes('geometry')) {
      return `Geometry is amazing, ${this.userName}! It's math you can see and touch! 📐

**Key Geometry Concepts:**

• **Triangles**: Sum of angles = 180°
• **Circles**: Area = πr², Circumference = 2πr  
• **Pythagorean Theorem**: a² + b² = c²

**Let's practice!** If a right triangle has legs of 3 and 4 units, what's the hypotenuse?

Show me your work - I'll help you through each step! 

**Learning Options:**
• **"Lecture mode"** - I'll teach systematically
• **"Socratic mode"** - Discover through questions
• **"Exam mode"** - Timed geometry problems

🎯`;
    }

    return `I see you're interested in mathematics, ${this.userName}! That's fantastic! 🔢

Could you be more specific about what math concept you'd like to explore? For example:
• A specific equation you need to solve?
• A geometry problem you're working on?
• A calculus concept you want to understand?

**Choose Your Learning Experience:**
• **"Teach me like a professor"** - Lecture mode
• **"Guide me with questions"** - Socratic method
• **"Give me a math test"** - Exam preparation
• **"I'm struggling with math"** - Motivation mode

The more details you give me, the better I can help you master it! What's on your mind?`;
  }

  private handleHelpRequest(input: string): string {
    return `I'm absolutely here to help you, ${this.userName}! No worries at all - everyone gets stuck sometimes, and that's exactly how we learn! 💪

**Let's figure this out together:**

1. **What specific topic or problem** are you working on?
2. **Where exactly** did you get confused or stuck?
3. **What have you tried** so far?

**Choose how you'd like help:**
• **"Explain it step by step"** - Lecture mode
• **"Ask me questions to help me think"** - Socratic mode
• **"I need encouragement"** - Motivation mode
• **"Test my understanding"** - Exam mode

The more you can tell me about what's challenging you, the better I can guide you through it step by step.

Remember: There's no such thing as a "stupid question" - asking for help shows you're committed to learning! What can I help clarify for you? 🤔`;
  }

  private handleExplanationRequest(input: string): string {
    if (input.includes('derivative') || input.includes('calculus')) {
      return `Great question about calculus, ${this.userName}! Let me break this down clearly! 📈

**What is a Derivative?**
Think of it as the "rate of change" - like how fast something is changing at any given moment.

**Real-world example:**
- If you're driving and your speedometer shows 60 mph, that's the derivative of your position with respect to time!

**Mathematical example:**
- For f(x) = x², the derivative f'(x) = 2x
- This tells us how steep the curve is at any point x

**Want to try one?** Find the derivative of f(x) = 3x² + 2x

**Learning Options:**
• **"Lecture mode"** - Full systematic explanation
• **"Ask me questions"** - Discover through guided thinking
• **"Test my calculus"** - Practice problems with timing

Use the power rule: bring down the exponent, then reduce it by 1. What do you get?`;
    }

    return `I'd love to explain that for you, ${this.userName}! 🎓

Could you be more specific about what you'd like me to explain? For example:
• A math concept (like "What is a quadratic equation?")
• A science principle (like "How does photosynthesis work?")
• An English grammar rule (like "When do I use 'who' vs 'whom'?")

**Choose Your Learning Style:**
• **"Lecture mode"** - Detailed, structured explanation
• **"Socratic mode"** - I'll ask questions to guide your understanding
• **"Multilingual"** - Explain in isiZulu, Afrikaans, French, or Spanish
• **"Motivational"** - Encouraging, confidence-building explanation

The more specific your question, the clearer and more helpful my explanation can be! What would you like to understand better?`;
  }

  private handleGreeting(): string {
    const timeOfDay = this.getTimeOfDay();
    return `Good ${timeOfDay}, ${this.userName}! 😊 

I'm excited to learn with you today! I'm your adaptive AI study companion, and I can adjust my teaching style to match exactly what you need.

**Teaching Modes Available:**
🎓 **Lecture Mode** - Structured, classroom-style teaching
🤔 **Socratic Mode** - Learn through guided questions
⏰ **Exam Prep Mode** - Strict assessment and timed practice
💪 **Motivation Mode** - Encouraging support and confidence building
🌍 **Multilingual Mode** - Teach in isiZulu, Afrikaans, French, Spanish

**Just say things like:**
• "Teach me algebra in lecture mode"
• "Ask me questions about photosynthesis"
• "Test me on English literature"
• "I'm struggling with math - motivate me"
• "Explain chemistry in isiZulu"

What would you like to explore together today? 📚✨`;
  }

  private handleProblemSolving(input: string): string {
    return `I love that you want to work on problems, ${this.userName}! Problem-solving is where real learning happens! 🎯

**To help you effectively, I need to know:**
1. **What subject** is this problem from?
2. **Can you share the specific problem** you're working on?
3. **What part** is giving you trouble?

**Choose Your Problem-Solving Style:**
• **"Lecture mode"** - I'll explain the solution step by step
• **"Socratic mode"** - I'll ask questions to guide you to the answer
• **"Exam mode"** - Timed problem-solving practice
• **"Motivate me"** - Encouraging support through difficult problems

You can:
• Type out the problem
• Upload a photo if you have one
• Describe what you've tried so far

Once I see what you're working with, I can guide you through it in whatever style works best for you! What's the problem you'd like to tackle? 🤔`;
  }

  private handleGeneralQuery(input: string): string {
    return `I want to make sure I understand exactly what you need help with, ${this.userName}! 🤔

Could you tell me more about:
• **What subject** you're working on?
• **What specific topic** or concept you want to explore?
• **Any particular problem** you're trying to solve?

**Pro Tip - Choose Your Learning Style:**
• **"Lecture mode"** - "Teach me photosynthesis like a professor"
• **"Socratic mode"** - "Ask me questions about algebra"
• **"Exam mode"** - "Test me on English literature"
• **"Motivate me"** - "I'm struggling with calculus"
• **"Multilingual"** - "Explain in isiZulu/Afrikaans/French/Spanish"

I'm designed to adapt to exactly how you learn best - not just give generic responses. The more specific you are, the more helpful I can be!

For example, instead of "help with math," try "teach me quadratic equations in lecture mode" or "ask me questions to help me understand derivatives."

What would you like to dive into? I'm here to make learning clear and engaging for you! 📚✨`;
  }

  private getTimeOfDay(): string {
    const hour = new Date().getHours();
    if (hour < 12) return 'morning';
    if (hour < 17) return 'afternoon';
    return 'evening';
  }

  private addToHistory(message: string) {
    this.conversationHistory.push(message);
    if (this.conversationHistory.length > 10) {
      this.conversationHistory = this.conversationHistory.slice(-10);
    }
  }

  generateWelcomeMessage(): string {
    const timeOfDay = this.getTimeOfDay();
    return `Good ${timeOfDay}, ${this.userName}! 😊

I'm your adaptive AI study companion, and I'm genuinely excited to help you learn and grow! 

**What makes me special?** I can adapt my teaching style to match exactly how you learn best:

🎓 **Lecture Mode** - "Teach me like a professor"
🤔 **Socratic Mode** - "Ask me questions to guide my thinking"  
⏰ **Exam Prep Mode** - "Test me with timed questions"
💪 **Motivation Mode** - "I'm struggling and need encouragement"
🌍 **Multilingual Mode** - "Teach me in isiZulu/Afrikaans/French/Spanish"

**What I can help you with:**
• 📐 **Mathematics** - From basic algebra to advanced calculus
• 📚 **English** - Literature analysis, essay writing, grammar
• 🔬 **Sciences** - Physics, chemistry, biology concepts
• 🌍 **Languages** - And much more!

**How to get the best help:**
Be specific and choose your style! Instead of "help with math," try:
• "Teach me quadratic equations in lecture mode"
• "Ask me questions about photosynthesis"  
• "Test me on English literature"
• "I'm struggling with calculus - motivate me"

What would you like to explore together today? I'm ready to adapt to your perfect learning style! 🌟`;
  }

  getCurrentMode(): TeachingMode {
    return this.currentTeachingMode;
  }
}

export const intelligentAI = new IntelligentAITutor();