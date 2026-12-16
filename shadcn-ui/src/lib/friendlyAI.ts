import { User, StudySession, UserProgress } from '@/types';

export class FriendlyAITutor {
  private userName: string = '';
  private lastSession: StudySession | null = null;
  private userProgress: UserProgress[] = [];
  private conversationHistory: string[] = [];

  setUserContext(user: User, lastSession: StudySession | null, progress: UserProgress[]) {
    this.userName = user.name;
    this.lastSession = lastSession;
    this.userProgress = progress;
  }

  generateWelcomeMessage(): string {
    const timeOfDay = this.getTimeOfDay();
    const daysSinceLastStudy = this.getDaysSinceLastStudy();
    
    let greeting = `Good ${timeOfDay}, ${this.userName}! 😊`;
    
    if (this.lastSession && daysSinceLastStudy === 0) {
      greeting += ` Welcome back! I see you were working on ${this.getSubjectName(this.lastSession.subjectId)} earlier today. `;
    } else if (this.lastSession && daysSinceLastStudy === 1) {
      greeting += ` Great to see you back! Yesterday you were studying ${this.getSubjectName(this.lastSession.subjectId)}. `;
    } else if (this.lastSession && daysSinceLastStudy > 1) {
      greeting += ` I've missed you! It's been ${daysSinceLastStudy} days since your last study session. `;
    } else {
      greeting += ` I'm so excited to start this learning journey with you! `;
    }

    // Add progress encouragement
    if (this.userProgress.length > 0) {
      const totalProgress = this.calculateOverallProgress();
      if (totalProgress > 75) {
        greeting += `You're doing absolutely amazing - ${totalProgress}% overall progress! 🌟`;
      } else if (totalProgress > 50) {
        greeting += `You're making great progress - ${totalProgress}% complete! Keep it up! 💪`;
      } else if (totalProgress > 25) {
        greeting += `You're building good momentum - ${totalProgress}% progress so far! 📈`;
      } else {
        greeting += `Every expert was once a beginner. Let's make today count! 🚀`;
      }
    }

    // Add continuation suggestion
    if (this.lastSession && !this.isTopicCompleted(this.lastSession.topicId)) {
      greeting += `\n\nShall we continue where you left off with ${this.getTopicName(this.lastSession.topicId)}? Or would you like to start something new today?`;
    } else {
      greeting += `\n\nWhat would you like to explore today? I'm here to help you master any topic! 📚`;
    }

    return greeting;
  }

  generatePersonalizedResponse(userInput: string, subject?: string): string {
    this.addToHistory(userInput);
    
    // Detect emotional state and respond accordingly
    const emotion = this.detectEmotion(userInput);
    let response = '';

    if (emotion === 'frustrated') {
      response = this.generateEncouragingResponse(userInput);
    } else if (emotion === 'confused') {
      response = this.generateClarifyingResponse(userInput);
    } else if (emotion === 'excited') {
      response = this.generateEnthusiasticResponse(userInput);
    } else {
      response = this.generateSupportiveResponse(userInput, subject);
    }

    // Add personal touch
    response = this.addPersonalTouch(response);
    
    return response;
  }

  generateStudyRecap(): string {
    if (!this.lastSession) {
      return `${this.userName}, you're starting fresh today! That's exciting - we have so much to explore together! 🌟`;
    }

    const daysSince = this.getDaysSinceLastStudy();
    const subjectName = this.getSubjectName(this.lastSession.subjectId);
    const topicName = this.getTopicName(this.lastSession.topicId);
    
    let recap = `Let me catch you up, ${this.userName}! `;
    
    if (daysSince === 0) {
      recap += `Earlier today, you spent ${this.lastSession.duration} minutes working on ${topicName} in ${subjectName}. `;
    } else if (daysSince === 1) {
      recap += `Yesterday, you were diving deep into ${topicName} from your ${subjectName} studies. `;
    } else {
      recap += `${daysSince} days ago, you were exploring ${topicName} in ${subjectName}. `;
    }

    // Add progress context
    const topicProgress = this.getTopicProgress(this.lastSession.topicId);
    if (topicProgress < 50) {
      recap += `You were just getting started with this topic. `;
    } else if (topicProgress < 80) {
      recap += `You were making solid progress - about ${Math.round(topicProgress)}% through! `;
    } else {
      recap += `You were so close to mastering this topic - ${Math.round(topicProgress)}% complete! `;
    }

    recap += `\nReady to pick up where we left off, or shall we tackle something new today? I'm here to support you either way! 💪`;

    return recap;
  }

  generateStudyPlan(subjects: string[], availableHours: number): string {
    let plan = `Perfect, ${this.userName}! Let me create a personalized study plan just for you. 📋\n\n`;
    
    plan += `With ${availableHours} hours available, here's how I suggest we structure your learning:\n\n`;
    
    const hoursPerSubject = Math.floor(availableHours / subjects.length);
    const extraHours = availableHours % subjects.length;
    
    subjects.forEach((subject, index) => {
      const hours = hoursPerSubject + (index < extraHours ? 1 : 0);
      const progress = this.getSubjectProgress(subject);
      
      plan += `📚 **${subject}** (${hours} hours)\n`;
      
      if (progress < 30) {
        plan += `   - Focus on fundamentals and building strong foundations\n`;
        plan += `   - Start with easier topics to build confidence\n`;
      } else if (progress < 70) {
        plan += `   - Continue with intermediate concepts\n`;
        plan += `   - Mix theory with practical problems\n`;
      } else {
        plan += `   - Advanced topics and exam preparation\n`;
        plan += `   - Practice challenging problems\n`;
      }
      plan += `   - Current progress: ${Math.round(progress)}%\n\n`;
    });
    
    plan += `Remember, ${this.userName}, this is just a guide! We can adjust as we go based on how you're feeling and what you need most. The key is consistent, focused effort. You've got this! 🌟`;
    
    return plan;
  }

  generateMotivationalMessage(): string {
    const messages = [
      `${this.userName}, every small step you take is building toward something amazing! 🌟`,
      `I believe in you, ${this.userName}! Your dedication to learning is truly inspiring! 💪`,
      `${this.userName}, remember that growth happens outside your comfort zone. You're doing great! 🚀`,
      `Keep going, ${this.userName}! The effort you're putting in today will pay off tomorrow! ✨`,
      `${this.userName}, I'm so proud of how hard you're working. Your future self will thank you! 🎯`,
      `You're not just learning facts, ${this.userName} - you're building the skills to achieve anything! 🌈`,
      `${this.userName}, every question you ask shows how much you care about understanding. That's wisdom! 🧠`,
      `I see your determination, ${this.userName}. That's the spirit of a true learner! 📚`
    ];
    
    return messages[Math.floor(Math.random() * messages.length)];
  }

  private getTimeOfDay(): string {
    const hour = new Date().getHours();
    if (hour < 12) return 'morning';
    if (hour < 17) return 'afternoon';
    return 'evening';
  }

  private getDaysSinceLastStudy(): number {
    if (!this.lastSession) return 0;
    
    const lastStudy = new Date(this.lastSession.startTime);
    const now = new Date();
    const diffTime = Math.abs(now.getTime() - lastStudy.getTime());
    return Math.floor(diffTime / (1000 * 60 * 60 * 24));
  }

  private calculateOverallProgress(): number {
    if (this.userProgress.length === 0) return 0;
    
    const totalProgress = this.userProgress.reduce((sum, p) => sum + p.progressPercentage, 0);
    return Math.round(totalProgress / this.userProgress.length);
  }

  private isTopicCompleted(topicId: string): boolean {
    const progress = this.userProgress.find(p => p.topicId === topicId);
    return progress ? progress.progressPercentage >= 100 : false;
  }

  private getSubjectName(subjectId: string): string {
    // This would map to actual subject names from your curriculum
    const subjectMap: Record<string, string> = {
      'math_secondary': 'Mathematics',
      'english': 'English',
      'physics': 'Physics',
      'chemistry': 'Chemistry',
      'biology': 'Biology'
    };
    return subjectMap[subjectId] || subjectId;
  }

  private getTopicName(topicId: string): string {
    // This would map to actual topic names
    const topicMap: Record<string, string> = {
      'linear_eq': 'Linear Equations',
      'quadratic': 'Quadratic Functions',
      'poetry': 'Poetry Analysis',
      'kinematics': 'Kinematics'
    };
    return topicMap[topicId] || topicId;
  }

  private getTopicProgress(topicId: string): number {
    const progress = this.userProgress.find(p => p.topicId === topicId);
    return progress ? progress.progressPercentage : 0;
  }

  private getSubjectProgress(subjectId: string): number {
    const subjectProgress = this.userProgress.filter(p => p.subjectId === subjectId);
    if (subjectProgress.length === 0) return 0;
    
    const totalProgress = subjectProgress.reduce((sum, p) => sum + p.progressPercentage, 0);
    return totalProgress / subjectProgress.length;
  }

  private detectEmotion(input: string): 'frustrated' | 'confused' | 'excited' | 'neutral' {
    const lowerInput = input.toLowerCase();
    
    if (lowerInput.includes('stuck') || lowerInput.includes('hard') || lowerInput.includes('difficult') || lowerInput.includes('frustrated')) {
      return 'frustrated';
    }
    if (lowerInput.includes('confused') || lowerInput.includes("don't understand") || lowerInput.includes('unclear')) {
      return 'confused';
    }
    if (lowerInput.includes('love') || lowerInput.includes('excited') || lowerInput.includes('amazing') || lowerInput.includes('great')) {
      return 'excited';
    }
    return 'neutral';
  }

  private generateEncouragingResponse(input: string): string {
    const responses = [
      `I can hear the frustration in your message, ${this.userName}, and that's completely okay! Every great learner has moments like this. Let's break this down into smaller, more manageable pieces together.`,
      `${this.userName}, feeling stuck is actually a sign that you're pushing yourself to grow! That takes courage. Let me help you find a different approach to this problem.`,
      `Hey ${this.userName}, I've seen you tackle challenges before, and you always find a way through! This is just another puzzle for us to solve together. What specific part is giving you trouble?`
    ];
    return responses[Math.floor(Math.random() * responses.length)];
  }

  private generateClarifyingResponse(input: string): string {
    const responses = [
      `No worries at all, ${this.userName}! Confusion is just the first step toward clarity. Let me explain this in a different way that might click better for you.`,
      `${this.userName}, asking for clarification shows real wisdom! Let me break this concept down step by step, and feel free to stop me if anything doesn't make sense.`,
      `I love that you're being honest about not understanding, ${this.userName}! That's how real learning happens. Let's approach this from a completely different angle.`
    ];
    return responses[Math.floor(Math.random() * responses.length)];
  }

  private generateEnthusiasticResponse(input: string): string {
    const responses = [
      `Your enthusiasm is absolutely contagious, ${this.userName}! 🌟 I love seeing you this excited about learning. Let's channel this energy into mastering this topic!`,
      `${this.userName}, your positive attitude is going to take you so far! 🚀 When you approach learning with this kind of excitement, there's no limit to what you can achieve!`,
      `This is exactly the kind of energy that leads to breakthrough moments, ${this.userName}! 💫 Let's ride this wave of enthusiasm and dive deeper into the subject!`
    ];
    return responses[Math.floor(Math.random() * responses.length)];
  }

  private generateSupportiveResponse(input: string, subject?: string): string {
    const responses = [
      `That's a really thoughtful question, ${this.userName}! I can see you're really thinking deeply about this${subject ? ` ${subject}` : ''} concept.`,
      `${this.userName}, I appreciate how engaged you are with your learning! Let me help you explore this idea further.`,
      `Great question, ${this.userName}! Your curiosity is what's going to make you truly excel in your studies.`
    ];
    return responses[Math.floor(Math.random() * responses.length)];
  }

  private addPersonalTouch(response: string): string {
    const personalTouches = [
      `\n\nRemember, ${this.userName}, I'm here to support you every step of the way! 💙`,
      `\n\nYou're doing great, ${this.userName}! Keep up the excellent work! 🌟`,
      `\n\nI'm proud of how hard you're working, ${this.userName}! 💪`,
      `\n\nLet me know if you need anything else, ${this.userName}! I'm always here to help! 😊`
    ];
    
    // Add personal touch 30% of the time
    if (Math.random() < 0.3) {
      response += personalTouches[Math.floor(Math.random() * personalTouches.length)];
    }
    
    return response;
  }

  private addToHistory(message: string) {
    this.conversationHistory.push(message);
    if (this.conversationHistory.length > 20) {
      this.conversationHistory = this.conversationHistory.slice(-20);
    }
  }
}

export const friendlyAI = new FriendlyAITutor();