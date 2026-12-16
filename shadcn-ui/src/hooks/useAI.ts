import { useState, useCallback } from 'react';
import { AIMessage } from '@/types';
import { intelligentAI } from '@/lib/intelligentAI';

export const useAI = () => {
  const [isProcessing, setIsProcessing] = useState(false);

  const sendMessage = useCallback(async (
    content: string, 
    subject?: string, 
    module?: string,
    imageUrl?: string
  ): Promise<AIMessage> => {
    setIsProcessing(true);
    
    // Set AI context if subject is provided
    if (subject) {
      intelligentAI.setCurrentSubject(subject);
    }

    // Simulate realistic AI processing time
    const processingTime = imageUrl ? 1500 : 800;
    
    return new Promise((resolve) => {
      setTimeout(() => {
        let aiResponse: string;
        
        if (imageUrl) {
          aiResponse = `I can see your uploaded image! Let me analyze this problem for you.

Based on what I can observe in your photo, I'll help you work through this step by step. 

Could you tell me:
1. What subject is this from?
2. What specific part are you having trouble with?
3. What have you tried so far?

This will help me give you the most targeted assistance! 📸✨`;
        } else {
          // Use the intelligent AI to generate contextual responses
          aiResponse = intelligentAI.generateResponse(content);
        }
        
        const response: AIMessage = {
          id: Date.now().toString(),
          type: 'ai',
          content: aiResponse,
          timestamp: new Date().toISOString()
        };
        
        setIsProcessing(false);
        resolve(response);
      }, processingTime);
    });
  }, []);

  const generateQuestions = useCallback(async (
    subject: string, 
    module: string, 
    difficulty: 'easy' | 'medium' | 'hard' = 'medium'
  ): Promise<AIMessage> => {
    setIsProcessing(true);
    
    return new Promise((resolve) => {
      setTimeout(() => {
        let questions: string[] = [];
        
        // Generate subject-specific questions
        if (subject.toLowerCase().includes('math')) {
          if (difficulty === 'easy') {
            questions = [
              'Solve for x: 2x + 8 = 20',
              'What is 15% of 80?',
              'Find the area of a rectangle with length 12 and width 8',
              'Simplify: 3(x + 4) - 2x',
              'If y = 2x + 3, find y when x = 5'
            ];
          } else if (difficulty === 'medium') {
            questions = [
              'Solve the quadratic equation: x² - 5x + 6 = 0',
              'Find the slope of the line passing through (2,3) and (6,11)',
              'A triangle has angles of 45° and 60°. What is the third angle?',
              'Solve the system: 2x + y = 7, x - y = 2',
              'Find the derivative of f(x) = 3x² + 2x - 1'
            ];
          } else {
            questions = [
              'Integrate: ∫(2x³ + 4x - 1)dx',
              'Find the limit: lim(x→2) (x² - 4)/(x - 2)',
              'Solve: log₂(x + 3) + log₂(x - 1) = 3',
              'Find the equation of the tangent line to y = x³ at x = 2',
              'Evaluate: ∫₀² (x² + 1)dx'
            ];
          }
        } else if (subject.toLowerCase().includes('english')) {
          questions = [
            'Identify the main theme in Shakespeare\'s Romeo and Juliet',
            'What is the difference between a metaphor and a simile? Give examples.',
            'Analyze the use of symbolism in the poem you\'re currently studying',
            'Write a thesis statement for an essay about climate change',
            'Explain the narrative perspective in your current novel'
          ];
        } else {
          questions = [
            `What are the key concepts in ${module}?`,
            `How would you apply ${module} principles to real-world situations?`,
            `What are the most challenging aspects of ${module}?`,
            `Can you explain the relationship between different topics in ${module}?`,
            `What practical applications does ${module} have?`
          ];
        }
        
        const response: AIMessage = {
          id: Date.now().toString(),
          type: 'ai',
          content: `🎯 Here are ${difficulty} practice questions for ${subject} - ${module}:

${questions.map((q, i) => `**${i + 1}.** ${q}`).join('\n\n')}

**How to use these questions:**
• Work through them step by step
• Don't worry if you get stuck - that's how you learn!
• Ask me to explain any concept you don't understand
• I can walk you through the solutions when you're ready

Which question would you like to start with? I'm here to guide you through each one! 💪`,
          timestamp: new Date().toISOString()
        };
        
        setIsProcessing(false);
        resolve(response);
      }, 1000);
    });
  }, []);

  const analyzePhoto = useCallback(async (
    imageUrl: string, 
    subject?: string
  ): Promise<AIMessage> => {
    setIsProcessing(true);
    
    return new Promise((resolve) => {
      setTimeout(() => {
        let analysis = `I can see your uploaded problem clearly! 📸

**What I can help you with:**
• Break down the problem step by step
• Explain the concepts involved
• Guide you through the solution process
• Help you understand the underlying principles

**To give you the best help, please tell me:**
1. What subject is this from?
2. What specific part is confusing you?
3. What approach have you tried?

This way, I can provide targeted guidance that really helps you understand! 🎯`;

        if (subject) {
          if (subject.toLowerCase().includes('math')) {
            analysis = `Perfect! I can see this is a mathematics problem. 📐

**Let me help you solve this step by step:**

1. **First, let's identify** what type of problem this is
2. **Then we'll determine** what method to use
3. **Finally, we'll work through** the solution together

**What I notice:**
Looking at your problem, I can guide you through the solution process. 

**Next steps:**
Tell me what part you're finding challenging, and I'll break it down into manageable steps. Remember, every expert was once a beginner!

What would you like me to explain first? 🤔`;
          } else if (subject.toLowerCase().includes('english')) {
            analysis = `Great! I can see this is an English text or assignment. 📚

**I can help you with:**
• Analyzing literary devices and themes
• Understanding grammar and sentence structure
• Developing essay arguments
• Interpreting meaning and context

**Let's work together:**
What specific aspect of this text would you like help with? Are you looking for analysis, comprehension, or help with writing?

I'm here to make English clear and engaging for you! ✨`;
          }
        }
        
        const response: AIMessage = {
          id: Date.now().toString(),
          type: 'ai',
          content: analysis,
          timestamp: new Date().toISOString()
        };
        
        setIsProcessing(false);
        resolve(response);
      }, 1500);
    });
  }, []);

  return {
    sendMessage,
    generateQuestions,
    analyzePhoto,
    isProcessing
  };
};