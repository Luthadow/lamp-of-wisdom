// Voice-related type definitions for Basic23

declare global {
  interface Window {
    SpeechRecognition: typeof SpeechRecognition;
    webkitSpeechRecognition: typeof SpeechRecognition;
  }
}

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

export interface VoiceSystemStatus {
  isListening: boolean;
  isSpeaking: boolean;
  isSupported: boolean;
  currentVoice: 'ralph' | 'melisa';
}

export interface BrowserSupport {
  speechSynthesis: boolean;
  speechRecognition: boolean;
  details: string[];
}

export interface VoiceTutorSession {
  id: string;
  userId: string;
  subject: string;
  topic: string;
  startTime: string;
  endTime?: string;
  messages: VoiceMessage[];
  voiceUsed: 'ralph' | 'melisa';
  duration?: number;
}

export interface VoiceSettings {
  defaultVoice: 'ralph' | 'melisa';
  autoSpeak: boolean;
  speechRate: number;
  speechPitch: number;
  speechVolume: number;
  language: string;
}

export interface VoiceAnalytics {
  totalSessions: number;
  totalDuration: number;
  preferredVoice: 'ralph' | 'melisa';
  averageSessionLength: number;
  topSubjects: string[];
  voiceInteractionCount: number;
}