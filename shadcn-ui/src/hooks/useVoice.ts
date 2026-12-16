import { useState, useEffect, useCallback } from 'react';
import { voiceSystem, VoiceMessage, VoiceConfig, VoiceUtils } from '@/lib/voiceSystem';

export interface UseVoiceOptions {
  autoSpeak?: boolean;
  defaultVoice?: 'ralph' | 'melisa';
  onTranscript?: (transcript: string) => void;
  onError?: (error: string) => void;
}

export function useVoice(options: UseVoiceOptions = {}) {
  const [isListening, setIsListening] = useState(false);
  const [isSpeaking, setIsSpeaking] = useState(false);
  const [messages, setMessages] = useState<VoiceMessage[]>([]);
  const [currentVoice, setCurrentVoice] = useState<'ralph' | 'melisa'>(options.defaultVoice || 'melisa');
  const [config, setConfig] = useState<VoiceConfig>({
    voice: options.defaultVoice || 'melisa',
    rate: 1,
    pitch: 1,
    volume: 1
  });
  const [browserSupport] = useState(VoiceUtils.checkBrowserSupport());

  useEffect(() => {
    voiceSystem.updateConfig(config);
  }, [config]);

  const speak = useCallback(async (text: string, voice?: 'ralph' | 'melisa') => {
    if (!browserSupport.speechSynthesis) {
      throw new Error('Speech synthesis not supported');
    }

    try {
      setIsSpeaking(true);
      await voiceSystem.speak(VoiceUtils.formatTextForSpeech(text), voice || currentVoice);
    } finally {
      setIsSpeaking(false);
    }
  }, [browserSupport.speechSynthesis, currentVoice]);

  const startListening = useCallback(() => {
    if (!browserSupport.speechRecognition) {
      if (options.onError) {
        options.onError('Speech recognition not supported');
      }
      return false;
    }

    const success = voiceSystem.startListening(
      (transcript) => {
        if (options.onTranscript) {
          options.onTranscript(transcript);
        }
      },
      (error) => {
        setIsListening(false);
        if (options.onError) {
          options.onError(error);
        }
      }
    );

    if (success) {
      setIsListening(true);
    }

    return success;
  }, [browserSupport.speechRecognition, options]);

  const stopListening = useCallback(() => {
    voiceSystem.stopListening();
    setIsListening(false);
  }, []);

  const stopSpeaking = useCallback(() => {
    voiceSystem.stopSpeaking();
    setIsSpeaking(false);
  }, []);

  const addMessage = useCallback((text: string, isUser: boolean, voice?: 'ralph' | 'melisa') => {
    const message = VoiceUtils.createVoiceMessage(text, isUser, voice);
    setMessages(prev => [...prev, message]);
    return message;
  }, []);

  const clearMessages = useCallback(() => {
    setMessages([]);
  }, []);

  const updateConfig = useCallback((newConfig: Partial<VoiceConfig>) => {
    setConfig(prev => ({ ...prev, ...newConfig }));
  }, []);

  const changeVoice = useCallback((voice: 'ralph' | 'melisa') => {
    setCurrentVoice(voice);
    setConfig(prev => ({ ...prev, voice }));
  }, []);

  const getAvailableVoices = useCallback(() => {
    return voiceSystem.getAvailableVoices();
  }, []);

  const getRecommendedVoices = useCallback(() => {
    return voiceSystem.getRecommendedVoices();
  }, []);

  return {
    // State
    isListening,
    isSpeaking,
    messages,
    currentVoice,
    config,
    browserSupport,
    
    // Actions
    speak,
    startListening,
    stopListening,
    stopSpeaking,
    addMessage,
    clearMessages,
    updateConfig,
    changeVoice,
    
    // Utilities
    getAvailableVoices,
    getRecommendedVoices,
    
    // Voice system utilities
    isCurrentlyListening: () => voiceSystem.isCurrentlyListening(),
    isCurrentlySpeaking: () => voiceSystem.isSpeaking()
  };
}