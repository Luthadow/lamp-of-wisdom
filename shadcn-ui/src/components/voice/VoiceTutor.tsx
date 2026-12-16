import React, { useState, useEffect, useRef } from 'react';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Badge } from '@/components/ui/badge';
import { ScrollArea } from '@/components/ui/scroll-area';
import { Separator } from '@/components/ui/separator';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select';
import { Slider } from '@/components/ui/slider';
import { Switch } from '@/components/ui/switch';
import { Label } from '@/components/ui/label';
import { Mic, MicOff, Volume2, VolumeX, Settings, User, Bot } from 'lucide-react';
import { voiceSystem, VoiceMessage, VoiceConfig, VoiceUtils } from '@/lib/voiceSystem';
import { useAI } from '@/hooks/useAI';
import { toast } from 'sonner';

interface VoiceTutorProps {
  subject?: string;
  topic?: string;
  onClose?: () => void;
}

export default function VoiceTutor({ subject = 'General', topic = 'Study Session', onClose }: VoiceTutorProps) {
  const [messages, setMessages] = useState<VoiceMessage[]>([]);
  const [isListening, setIsListening] = useState(false);
  const [isSpeaking, setIsSpeaking] = useState(false);
  const [currentVoice, setCurrentVoice] = useState<'ralph' | 'melisa'>('melisa');
  const [showSettings, setShowSettings] = useState(false);
  const [voiceConfig, setVoiceConfig] = useState<VoiceConfig>({
    voice: 'melisa',
    rate: 1,
    pitch: 1,
    volume: 1
  });
  const [autoSpeak, setAutoSpeak] = useState(true);
  const [browserSupport, setBrowserSupport] = useState(VoiceUtils.checkBrowserSupport());
  
  const { sendMessage, isLoading } = useAI();
  const messagesEndRef = useRef<HTMLDivElement>(null);
  const [availableVoices, setAvailableVoices] = useState<SpeechSynthesisVoice[]>([]);

  useEffect(() => {
    // Load available voices
    const loadVoices = () => {
      const voices = voiceSystem.getAvailableVoices();
      setAvailableVoices(voices);
    };

    loadVoices();
    if (window.speechSynthesis) {
      window.speechSynthesis.onvoiceschanged = loadVoices;
    }

    // Welcome message
    const welcomeMessage = VoiceUtils.createVoiceMessage(
      `Hello! I'm your AI tutor ${currentVoice === 'melisa' ? 'Melisa' : 'Ralph'}. I'm here to help you with ${subject}${topic !== 'General' ? ` - ${topic}` : ''}. You can speak to me directly or type your questions. How can I assist you today?`,
      false,
      currentVoice
    );
    setMessages([welcomeMessage]);

    if (autoSpeak && browserSupport.speechSynthesis) {
      setTimeout(() => {
        handleSpeak(welcomeMessage.text, currentVoice);
      }, 1000);
    }

    return () => {
      voiceSystem.stopListening();
      voiceSystem.stopSpeaking();
    };
  }, []);

  useEffect(() => {
    messagesEndRef.current?.scrollIntoView({ behavior: 'smooth' });
  }, [messages]);

  useEffect(() => {
    voiceSystem.updateConfig(voiceConfig);
  }, [voiceConfig]);

  const handleSpeak = async (text: string, voice: 'ralph' | 'melisa') => {
    if (!browserSupport.speechSynthesis) {
      toast.error('Speech synthesis not supported in this browser');
      return;
    }

    try {
      setIsSpeaking(true);
      await voiceSystem.speak(VoiceUtils.formatTextForSpeech(text), voice);
    } catch (error) {
      console.error('Speech error:', error);
      toast.error('Failed to speak message');
    } finally {
      setIsSpeaking(false);
    }
  };

  const handleStartListening = () => {
    if (!browserSupport.speechRecognition) {
      toast.error('Speech recognition not supported in this browser');
      return;
    }

    const success = voiceSystem.startListening(
      (transcript) => {
        handleVoiceInput(transcript);
      },
      (error) => {
        toast.error(error);
        setIsListening(false);
      }
    );

    if (success) {
      setIsListening(true);
      toast.success('Listening... Speak now!');
    }
  };

  const handleStopListening = () => {
    voiceSystem.stopListening();
    setIsListening(false);
    toast.info('Stopped listening');
  };

  const handleVoiceInput = async (transcript: string) => {
    if (!transcript.trim()) return;

    // Add user message
    const userMessage = VoiceUtils.createVoiceMessage(transcript, true);
    setMessages(prev => [...prev, userMessage]);

    // Stop listening while processing
    handleStopListening();

    try {
      // Get AI response
      const aiResponse = await sendMessage(transcript, {
        context: `Voice conversation in ${subject}${topic !== 'General' ? ` about ${topic}` : ''}`,
        mode: 'conversational'
      });

      // Add AI message
      const aiMessage = VoiceUtils.createVoiceMessage(aiResponse, false, currentVoice);
      setMessages(prev => [...prev, aiMessage]);

      // Auto-speak AI response
      if (autoSpeak) {
        await handleSpeak(aiResponse, currentVoice);
      }
    } catch (error) {
      console.error('AI response error:', error);
      const errorMessage = VoiceUtils.createVoiceMessage(
        "I'm sorry, I encountered an error. Could you please try again?",
        false,
        currentVoice
      );
      setMessages(prev => [...prev, errorMessage]);
      toast.error('Failed to get AI response');
    }
  };

  const handleStopSpeaking = () => {
    voiceSystem.stopSpeaking();
    setIsSpeaking(false);
  };

  const handleVoiceChange = (newVoice: 'ralph' | 'melisa') => {
    setCurrentVoice(newVoice);
    setVoiceConfig(prev => ({ ...prev, voice: newVoice }));
    
    const changeMessage = VoiceUtils.createVoiceMessage(
      `Voice changed to ${newVoice === 'melisa' ? 'Melisa' : 'Ralph'}. How can I help you?`,
      false,
      newVoice
    );
    setMessages(prev => [...prev, changeMessage]);

    if (autoSpeak) {
      handleSpeak(changeMessage.text, newVoice);
    }
  };

  const getVoiceIcon = (voice: 'ralph' | 'melisa') => {
    return voice === 'melisa' ? '👩‍🏫' : '👨‍🏫';
  };

  return (
    <div className="flex flex-col h-full max-h-[600px]">
      {/* Header */}
      <CardHeader className="pb-3">
        <div className="flex items-center justify-between">
          <CardTitle className="flex items-center gap-2">
            <Volume2 className="h-5 w-5" />
            Voice Tutor - {currentVoice === 'melisa' ? 'Melisa' : 'Ralph'} {getVoiceIcon(currentVoice)}
          </CardTitle>
          <div className="flex items-center gap-2">
            <Button
              variant="outline"
              size="sm"
              onClick={() => setShowSettings(!showSettings)}
            >
              <Settings className="h-4 w-4" />
            </Button>
            {onClose && (
              <Button variant="outline" size="sm" onClick={onClose}>
                ✕
              </Button>
            )}
          </div>
        </div>
        <div className="flex items-center gap-2 text-sm text-muted-foreground">
          <Badge variant="secondary">{subject}</Badge>
          {topic !== 'General' && <Badge variant="outline">{topic}</Badge>}
        </div>
      </CardHeader>

      {/* Settings Panel */}
      {showSettings && (
        <CardContent className="border-b">
          <div className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <div>
                <Label>Voice Selection</Label>
                <Select value={currentVoice} onValueChange={handleVoiceChange}>
                  <SelectTrigger>
                    <SelectValue />
                  </SelectTrigger>
                  <SelectContent>
                    <SelectItem value="melisa">👩‍🏫 Melisa (Female)</SelectItem>
                    <SelectItem value="ralph">👨‍🏫 Ralph (Male)</SelectItem>
                  </SelectContent>
                </Select>
              </div>
              <div className="flex items-center space-x-2">
                <Switch
                  id="auto-speak"
                  checked={autoSpeak}
                  onCheckedChange={setAutoSpeak}
                />
                <Label htmlFor="auto-speak">Auto-speak responses</Label>
              </div>
            </div>

            <div className="space-y-3">
              <div>
                <Label>Speech Rate: {voiceConfig.rate}</Label>
                <Slider
                  value={[voiceConfig.rate]}
                  onValueChange={([value]) => setVoiceConfig(prev => ({ ...prev, rate: value }))}
                  min={0.5}
                  max={2}
                  step={0.1}
                  className="mt-2"
                />
              </div>
              <div>
                <Label>Pitch: {voiceConfig.pitch}</Label>
                <Slider
                  value={[voiceConfig.pitch]}
                  onValueChange={([value]) => setVoiceConfig(prev => ({ ...prev, pitch: value }))}
                  min={0.5}
                  max={2}
                  step={0.1}
                  className="mt-2"
                />
              </div>
              <div>
                <Label>Volume: {voiceConfig.volume}</Label>
                <Slider
                  value={[voiceConfig.volume]}
                  onValueChange={([value]) => setVoiceConfig(prev => ({ ...prev, volume: value }))}
                  min={0}
                  max={1}
                  step={0.1}
                  className="mt-2"
                />
              </div>
            </div>
          </div>
        </CardContent>
      )}

      {/* Browser Support Warning */}
      {(!browserSupport.speechSynthesis || !browserSupport.speechRecognition) && (
        <CardContent className="border-b">
          <div className="bg-yellow-50 border border-yellow-200 rounded-lg p-3">
            <p className="text-sm text-yellow-800 font-medium">Limited Browser Support</p>
            <ul className="text-sm text-yellow-700 mt-1">
              {browserSupport.details.map((detail, index) => (
                <li key={index}>• {detail}</li>
              ))}
            </ul>
          </div>
        </CardContent>
      )}

      {/* Messages */}
      <CardContent className="flex-1 p-0">
        <ScrollArea className="h-full p-4">
          <div className="space-y-4">
            {messages.map((message) => (
              <div
                key={message.id}
                className={`flex items-start gap-3 ${
                  message.isUser ? 'flex-row-reverse' : 'flex-row'
                }`}
              >
                <div className={`flex-shrink-0 w-8 h-8 rounded-full flex items-center justify-center ${
                  message.isUser 
                    ? 'bg-blue-500 text-white' 
                    : 'bg-gradient-to-r from-purple-500 to-pink-500 text-white'
                }`}>
                  {message.isUser ? <User className="h-4 w-4" /> : <Bot className="h-4 w-4" />}
                </div>
                <div className={`flex-1 max-w-[80%] ${message.isUser ? 'text-right' : 'text-left'}`}>
                  <div className={`inline-block p-3 rounded-lg ${
                    message.isUser
                      ? 'bg-blue-500 text-white'
                      : 'bg-gray-100 text-gray-900'
                  }`}>
                    <p className="text-sm">{message.text}</p>
                    {!message.isUser && message.voice && (
                      <div className="flex items-center gap-2 mt-2 pt-2 border-t border-gray-200">
                        <span className="text-xs opacity-70">
                          {getVoiceIcon(message.voice)} {message.voice === 'melisa' ? 'Melisa' : 'Ralph'}
                        </span>
                        <Button
                          size="sm"
                          variant="ghost"
                          className="h-6 px-2 text-xs"
                          onClick={() => handleSpeak(message.text, message.voice!)}
                          disabled={isSpeaking}
                        >
                          <Volume2 className="h-3 w-3" />
                        </Button>
                      </div>
                    )}
                  </div>
                  <p className="text-xs text-muted-foreground mt-1">
                    {new Date(message.timestamp).toLocaleTimeString()}
                  </p>
                </div>
              </div>
            ))}
            {isLoading && (
              <div className="flex items-center gap-3">
                <div className="w-8 h-8 rounded-full bg-gradient-to-r from-purple-500 to-pink-500 flex items-center justify-center">
                  <Bot className="h-4 w-4 text-white" />
                </div>
                <div className="bg-gray-100 rounded-lg p-3">
                  <div className="flex items-center gap-2">
                    <div className="w-2 h-2 bg-gray-400 rounded-full animate-bounce"></div>
                    <div className="w-2 h-2 bg-gray-400 rounded-full animate-bounce" style={{ animationDelay: '0.1s' }}></div>
                    <div className="w-2 h-2 bg-gray-400 rounded-full animate-bounce" style={{ animationDelay: '0.2s' }}></div>
                  </div>
                </div>
              </div>
            )}
          </div>
          <div ref={messagesEndRef} />
        </ScrollArea>
      </CardContent>

      {/* Voice Controls */}
      <CardContent className="border-t p-4">
        <div className="flex items-center justify-center gap-4">
          {browserSupport.speechRecognition && (
            <Button
              size="lg"
              variant={isListening ? "destructive" : "default"}
              onClick={isListening ? handleStopListening : handleStartListening}
              disabled={isLoading || isSpeaking}
              className="flex-1 max-w-xs"
            >
              {isListening ? (
                <>
                  <MicOff className="h-5 w-5 mr-2" />
                  Stop Listening
                </>
              ) : (
                <>
                  <Mic className="h-5 w-5 mr-2" />
                  Start Voice Chat
                </>
              )}
            </Button>
          )}
          
          {isSpeaking && (
            <Button
              size="lg"
              variant="outline"
              onClick={handleStopSpeaking}
              className="flex-1 max-w-xs"
            >
              <VolumeX className="h-5 w-5 mr-2" />
              Stop Speaking
            </Button>
          )}
        </div>
        
        <div className="flex items-center justify-center gap-2 mt-3 text-sm text-muted-foreground">
          {isListening && (
            <Badge variant="secondary" className="animate-pulse">
              🎤 Listening...
            </Badge>
          )}
          {isSpeaking && (
            <Badge variant="secondary" className="animate-pulse">
              🔊 Speaking...
            </Badge>
          )}
          {!isListening && !isSpeaking && (
            <span>Click "Start Voice Chat" to begin speaking with {currentVoice === 'melisa' ? 'Melisa' : 'Ralph'}</span>
          )}
        </div>
      </CardContent>
    </div>
  );
}