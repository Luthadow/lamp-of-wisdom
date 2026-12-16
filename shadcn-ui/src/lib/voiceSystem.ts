// Voice System for Basic23 - Speech Recognition and Synthesis
export interface VoiceConfig {
  voice: 'ralph' | 'melisa';
  rate: number;
  pitch: number;
  volume: number;
}

export interface VoiceMessage {
  id: string;
  text: string;
  isUser: boolean;
  timestamp: string;
  voice?: 'ralph' | 'melisa';
}

export class VoiceSystem {
  private synthesis: SpeechSynthesis;
  private recognition: SpeechRecognition | null = null;
  private isListening: boolean = false;
  private config: VoiceConfig;
  private onTranscriptCallback?: (transcript: string) => void;
  private onErrorCallback?: (error: string) => void;

  constructor(config: VoiceConfig = { voice: 'melisa', rate: 1, pitch: 1, volume: 1 }) {
    this.synthesis = window.speechSynthesis;
    this.config = config;
    this.initializeSpeechRecognition();
  }

  private initializeSpeechRecognition() {
    if ('webkitSpeechRecognition' in window || 'SpeechRecognition' in window) {
      const SpeechRecognition = window.SpeechRecognition || window.webkitSpeechRecognition;
      this.recognition = new SpeechRecognition();
      
      this.recognition.continuous = true;
      this.recognition.interimResults = true;
      this.recognition.lang = 'en-US';
      
      this.recognition.onresult = (event) => {
        let finalTranscript = '';
        
        for (let i = event.resultIndex; i < event.results.length; i++) {
          const transcript = event.results[i][0].transcript;
          if (event.results[i].isFinal) {
            finalTranscript += transcript;
          }
        }
        
        if (finalTranscript && this.onTranscriptCallback) {
          this.onTranscriptCallback(finalTranscript.trim());
        }
      };
      
      this.recognition.onerror = (event) => {
        console.error('Speech recognition error:', event.error);
        this.isListening = false;
        if (this.onErrorCallback) {
          this.onErrorCallback(`Speech recognition error: ${event.error}`);
        }
      };
      
      this.recognition.onend = () => {
        this.isListening = false;
      };
    }
  }

  private getVoiceByName(voiceName: string): SpeechSynthesisVoice | null {
    const voices = this.synthesis.getVoices();
    
    // Try to find exact match first
    let voice = voices.find(v => 
      v.name.toLowerCase().includes(voiceName.toLowerCase())
    );
    
    // Fallback to gender-based selection
    if (!voice) {
      if (voiceName === 'ralph') {
        // Look for male voices
        voice = voices.find(v => 
          v.name.toLowerCase().includes('male') || 
          v.name.toLowerCase().includes('david') ||
          v.name.toLowerCase().includes('mark') ||
          v.name.toLowerCase().includes('daniel')
        );
      } else if (voiceName === 'melisa') {
        // Look for female voices
        voice = voices.find(v => 
          v.name.toLowerCase().includes('female') || 
          v.name.toLowerCase().includes('samantha') ||
          v.name.toLowerCase().includes('karen') ||
          v.name.toLowerCase().includes('susan')
        );
      }
    }
    
    // Final fallback to default voice
    return voice || voices[0] || null;
  }

  async speak(text: string, voiceName?: 'ralph' | 'melisa'): Promise<void> {
    return new Promise((resolve, reject) => {
      if (!text.trim()) {
        resolve();
        return;
      }

      // Stop any current speech
      this.synthesis.cancel();

      const utterance = new SpeechSynthesisUtterance(text);
      const selectedVoice = voiceName || this.config.voice;
      
      // Wait for voices to load if needed
      const setVoiceAndSpeak = () => {
        const voice = this.getVoiceByName(selectedVoice);
        if (voice) {
          utterance.voice = voice;
        }
        
        utterance.rate = this.config.rate;
        utterance.pitch = this.config.pitch;
        utterance.volume = this.config.volume;
        
        utterance.onend = () => resolve();
        utterance.onerror = (event) => reject(new Error(`Speech synthesis error: ${event.error}`));
        
        this.synthesis.speak(utterance);
      };

      // Check if voices are loaded
      const voices = this.synthesis.getVoices();
      if (voices.length > 0) {
        setVoiceAndSpeak();
      } else {
        // Wait for voices to load
        this.synthesis.onvoiceschanged = () => {
          setVoiceAndSpeak();
        };
      }
    });
  }

  startListening(
    onTranscript: (transcript: string) => void,
    onError?: (error: string) => void
  ): boolean {
    if (!this.recognition) {
      if (onError) onError('Speech recognition not supported in this browser');
      return false;
    }

    if (this.isListening) {
      return true;
    }

    this.onTranscriptCallback = onTranscript;
    this.onErrorCallback = onError;
    
    try {
      this.recognition.start();
      this.isListening = true;
      return true;
    } catch (error) {
      console.error('Error starting speech recognition:', error);
      if (onError) onError('Failed to start speech recognition');
      return false;
    }
  }

  stopListening(): void {
    if (this.recognition && this.isListening) {
      this.recognition.stop();
      this.isListening = false;
    }
  }

  stopSpeaking(): void {
    this.synthesis.cancel();
  }

  isCurrentlyListening(): boolean {
    return this.isListening;
  }

  isSpeaking(): boolean {
    return this.synthesis.speaking;
  }

  updateConfig(newConfig: Partial<VoiceConfig>): void {
    this.config = { ...this.config, ...newConfig };
  }

  getAvailableVoices(): SpeechSynthesisVoice[] {
    return this.synthesis.getVoices();
  }

  // Get recommended voices for Ralph and Melisa
  getRecommendedVoices(): { ralph: SpeechSynthesisVoice | null; melisa: SpeechSynthesisVoice | null } {
    return {
      ralph: this.getVoiceByName('ralph'),
      melisa: this.getVoiceByName('melisa')
    };
  }
}

// Global voice system instance
export const voiceSystem = new VoiceSystem();

// Voice system utilities
export const VoiceUtils = {
  // Check if browser supports speech features
  checkBrowserSupport(): { 
    speechSynthesis: boolean; 
    speechRecognition: boolean; 
    details: string[] 
  } {
    const details: string[] = [];
    
    const speechSynthesis = 'speechSynthesis' in window;
    if (!speechSynthesis) {
      details.push('Speech synthesis not supported');
    }
    
    const speechRecognition = 'webkitSpeechRecognition' in window || 'SpeechRecognition' in window;
    if (!speechRecognition) {
      details.push('Speech recognition not supported');
    }
    
    return { speechSynthesis, speechRecognition, details };
  },

  // Format text for better speech synthesis
  formatTextForSpeech(text: string): string {
    return text
      .replace(/([.!?])\s*$/g, '$1') // Ensure proper ending punctuation
      .replace(/\s+/g, ' ') // Normalize whitespace
      .trim();
  },

  // Create voice message object
  createVoiceMessage(text: string, isUser: boolean, voice?: 'ralph' | 'melisa'): VoiceMessage {
    return {
      id: `voice-${Date.now()}-${Math.random().toString(36).substr(2, 9)}`,
      text,
      isUser,
      timestamp: new Date().toISOString(),
      voice
    };
  }
};