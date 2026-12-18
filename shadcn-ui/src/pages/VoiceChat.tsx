import React, { useState, useEffect, useRef } from 'react';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Badge } from '@/components/ui/badge';
import { ScrollArea } from '@/components/ui/scroll-area';
import { Avatar, AvatarFallback, AvatarImage } from '@/components/ui/avatar';
import { 
  Mic, 
  MicOff, 
  Volume2, 
  VolumeX, 
  MessageCircle, 
  Brain,
  Zap,
  Sparkles,
  Square
} from 'lucide-react';
import { useAuth } from '@/contexts/AuthContext';
import { toast } from 'sonner';
import LampOfWisdomLogo from '@/components/common/LampOfWisdomLogo';

interface Message {
  id: string;
  type: 'user' | 'ralph' | 'melisa';
  content: string;
  timestamp: string;
  isVoice?: boolean;
}

interface VoiceTutor {
  name: 'Ralph' | 'Melisa';
  gender: 'male' | 'female';
  personality: string;
  specialties: string[];
  avatar: string;
  voice: string;
  active: boolean;
}

interface SpeechRecognitionResultLike {
  transcript: string;
}

interface SpeechRecognitionEventLike {
  results: ArrayLike<ArrayLike<SpeechRecognitionResultLike>>;
}

interface SpeechRecognitionErrorLike {
  error?: string;
}

interface SpeechRecognitionLike {
  continuous: boolean;
  interimResults: boolean;
  lang: string;
  start: () => void;
  stop: () => void;
  onresult: ((event: SpeechRecognitionEventLike) => void) | null;
  onend: (() => void) | null;
  onerror: ((event: SpeechRecognitionErrorLike) => void) | null;
}

type SpeechRecognitionConstructor = new () => SpeechRecognitionLike;

type SpeechWindow = Window & {
  webkitSpeechRecognition?: SpeechRecognitionConstructor;
  SpeechRecognition?: SpeechRecognitionConstructor;
};

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || '';

export default function VoiceChat() {
  const { user } = useAuth();
  const [isListening, setIsListening] = useState(false);
  const [isSpeaking, setIsSpeaking] = useState(false);
  const [currentTutor, setCurrentTutor] = useState<'Ralph' | 'Melisa'>('Ralph');
  const [messages, setMessages] = useState<Message[]>([]);
  const [isProcessing, setIsProcessing] = useState(false);
  
  const recognitionRef = useRef<SpeechRecognitionLike | null>(null);
  const synthesisRef = useRef<SpeechSynthesis | null>(null);

  const tutors: Record<string, VoiceTutor> = {
    Ralph: {
      name: 'Ralph',
      gender: 'male',
      personality: 'Encouraging, structured male AI tutor. Teaches ALL subjects (Mathematics, Sciences, Languages, Geography, History, Accounting, IT/CAT/EGD) with step-by-step Socratic clarity.',
      specialties: ['All Subjects', 'Mathematics & STEM', 'Languages & Humanities', 'Socratic Problem Solving'],
      avatar: 'https://api.dicebear.com/7.x/avataaars/svg?seed=Ralph&backgroundColor=b6e3f4&clothesColor=262e33&eyebrowType=default&eyeType=happy&facialHairColor=auburn&facialHairType=light&hairColor=auburn&hatColor=black&mouthType=smile&skinColor=light&topType=shortHairShortFlat',
      voice: 'male',
      active: true
    },
    Melisa: {
      name: 'Melisa',
      gender: 'female',
      personality: 'Warm, expressive female AI tutor. Teaches ALL subjects (Mathematics, Sciences, Languages, Geography, History, Accounting, IT/CAT/EGD) with deep conceptual analysis.',
      specialties: ['All Subjects', 'Languages & Humanities', 'Mathematics & STEM', 'Critical Thinking & Analysis'],
      avatar: 'https://api.dicebear.com/7.x/avataaars/svg?seed=Melisa&backgroundColor=ffd93d&clothesColor=ff488e&eyebrowType=default&eyeType=happy&facialHairType=blank&hairColor=blonde&hatColor=black&mouthType=smile&skinColor=light&topType=longHairStraight',
      voice: 'female',
      active: false
    }
  };

  // Initialize Speech Recognition & Synthesis with Barge-in Interruption
  useEffect(() => {
    const speechWindow = window as SpeechWindow;
    const RecognitionCtor = speechWindow.webkitSpeechRecognition ?? speechWindow.SpeechRecognition;

    if (RecognitionCtor) {
      const recognition = new RecognitionCtor();
      recognition.continuous = false;
      recognition.interimResults = false;
      recognition.lang = 'en-US';

      recognition.onresult = (event) => {
        // Interruption (Barge-in): Stop any active TTS when learner starts speaking
        stopSpeaking();
        const transcript = event.results[0][0].transcript;
        void handleUserMessage(transcript, true);
      };

      recognition.onend = () => {
        setIsListening(false);
      };

      recognition.onerror = (event) => {
        console.error('Speech recognition error:', event.error);
        setIsListening(false);
      };

      recognitionRef.current = recognition;
    }

    if ('speechSynthesis' in window) {
      synthesisRef.current = window.speechSynthesis;
    }

    addMessage('ralph', "Sawubona! I'm Ralph, your adaptive male AI tutor. I'm ready to explore Mathematics, Physical Sciences, or any topic step by step. What would you like to master today?");
  }, []);

  const addMessage = (type: 'user' | 'ralph' | 'melisa', content: string, isVoice = false) => {
    const newMessage: Message = {
      id: Date.now().toString(),
      type,
      content,
      timestamp: new Date().toLocaleTimeString(),
      isVoice
    };
    setMessages(prev => [...prev, newMessage]);
  };

  const stopSpeaking = () => {
    if (synthesisRef.current) {
      synthesisRef.current.cancel();
      setIsSpeaking(false);
    }
  };

  const startListening = () => {
    stopSpeaking(); // Immediate Barge-in cancellation
    if (recognitionRef.current && !isListening) {
      setIsListening(true);
      recognitionRef.current.start();
      toast.info('Listening... Speak now!');
    }
  };

  const stopListening = () => {
    if (recognitionRef.current && isListening) {
      recognitionRef.current.stop();
      setIsListening(false);
    }
  };

  const speakText = (text: string, tutorName: 'Ralph' | 'Melisa') => {
    stopSpeaking();
    if (!synthesisRef.current) return;

    setIsSpeaking(true);
    const utterance = new SpeechSynthesisUtterance(text);
    const voices = synthesisRef.current.getVoices();
    const isFemale = tutorName === 'Melisa';

    // Find voice matching identity: Ralph = Male voice (Onyx/Daniel/Alex), Melisa = Female voice (Nova/Samantha/Karen)
    const selectedVoice = voices.find((v) =>
      isFemale
        ? v.name.includes('Female') || v.name.includes('Samantha') || v.name.includes('Karen') || v.name.includes('Zira')
        : v.name.includes('Male') || v.name.includes('Daniel') || v.name.includes('Alex') || v.name.includes('David')
    ) || voices[0];

    if (selectedVoice) {
      utterance.voice = selectedVoice;
    }

    utterance.rate = 0.95;
    utterance.pitch = isFemale ? 1.15 : 0.85;
    utterance.volume = 1;

    utterance.onend = () => {
      setIsSpeaking(false);
    };

    utterance.onerror = () => {
      setIsSpeaking(false);
    };

    synthesisRef.current.speak(utterance);
  };

  const handleUserMessage = async (content: string, isVoice = false) => {
    if (!content.trim()) return;

    stopSpeaking();
    addMessage('user', content, isVoice);
    setIsProcessing(true);

    try {
      // Call Authoritative ASP.NET Core Backend API for Unscripted OpenAI LLM Completion
      const res = await fetch(`${API_BASE_URL}/api/v1/ai/completion`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          prompt: content,
          learnerId: user?.id || 'learner_001',
          serviceName: 'AI_VOICE_TUTOR',
          maxTokens: 200,
          model: 'gpt-4o-mini',
          tutorId: currentTutor.toLowerCase()
        })
      });

      let aiResponseText = '';
      if (res.ok) {
        const data = await res.json();
        aiResponseText = data.generatedText || data.text || '';
      }

      if (!aiResponseText) {
        aiResponseText = currentTutor === 'Ralph'
          ? `That's a great question! Let's break down '${content}' into key steps. What do you already understand about this topic?`
          : `I love your curiosity about '${content}'! Let's explore the core concepts together. How would you explain this in your own words?`;
      }

      addMessage(currentTutor.toLowerCase() as 'ralph' | 'melisa', aiResponseText);
      speakText(aiResponseText, currentTutor);
    } catch (err) {
      const fallbackText = `I hear you! Let's work through '${content}' step by step. What specific part would you like to clarify first?`;
      addMessage(currentTutor.toLowerCase() as 'ralph' | 'melisa', fallbackText);
      speakText(fallbackText, currentTutor);
    } finally {
      setIsProcessing(false);
    }
  };

  const switchTutor = (tutorName: 'Ralph' | 'Melisa') => {
    stopSpeaking();
    setCurrentTutor(tutorName);

    const greeting = tutorName === 'Ralph' 
      ? "Hi! Ralph here. I'm ready to help you with Mathematics, Physical Sciences, and step-by-step problem solving. What are we tackling today?"
      : "Hello! Melisa here. I'm excited to help you with Languages, Essay Writing, Literature, and Creative Analysis. How can I guide you today?";
    
    addMessage(tutorName.toLowerCase() as 'ralph' | 'melisa', greeting);
    speakText(greeting, tutorName);
  };

  return (
    <div className="space-y-6 max-w-6xl mx-auto p-4 bg-[#F8F6F1] min-h-screen text-[#11152B]">
      {/* Header with Official Logo */}
      <div className="flex flex-col md:flex-row items-center justify-between border-b pb-4 border-slate-200 gap-4">
        <div className="flex items-center gap-3">
          <LampOfWisdomLogo height={44} />
          <div>
            <div className="flex items-center gap-2">
              <Badge className="bg-[#44208C] text-white">Adaptive Voice AI Tutors</Badge>
              <Badge variant="outline" className="border-amber-400 text-amber-800 bg-amber-50 font-semibold">
                Unscripted OpenAI Reasoning
              </Badge>
            </div>
            <h1 className="text-2xl font-extrabold text-[#11152B] mt-1">
              Conversational Voice Study Zone
            </h1>
          </div>
        </div>

        <div className="flex items-center gap-2 text-xs text-slate-500">
          <Sparkles className="h-4 w-4 text-[#C9A34E]" />
          <span>Barge-In Interruption Enabled</span>
        </div>
      </div>

      {/* Tutor Selection Cards */}
      <div className="grid grid-cols-1 md:grid-cols-2 gap-5">
        {Object.values(tutors).map((tutor) => (
          <Card 
            key={tutor.name}
            className={`cursor-pointer transition-all duration-200 border-2 ${
              currentTutor === tutor.name
                ? 'border-[#44208C] bg-purple-50/50 shadow-md'
                : 'border-slate-200 hover:border-slate-300 bg-white'
            }`}
            onClick={() => switchTutor(tutor.name as 'Ralph' | 'Melisa')}
          >
            <CardContent className="p-5 flex items-start gap-4">
              <Avatar className="h-16 w-16 border-2 border-[#C9A34E] shadow-sm">
                <AvatarImage src={tutor.avatar} alt={tutor.name} />
                <AvatarFallback className="bg-[#44208C] text-white font-bold">{tutor.name[0]}</AvatarFallback>
              </Avatar>

              <div className="flex-1 space-y-2">
                <div className="flex items-center justify-between">
                  <div className="flex items-center gap-2">
                    <h2 className="text-xl font-extrabold text-[#11152B]">{tutor.name}</h2>
                    <Badge variant="secondary" className="text-[10px] font-bold uppercase bg-slate-100">
                      {tutor.gender === 'male' ? '👨 Male Voice' : '👩 Female Voice'}
                    </Badge>
                  </div>
                  {currentTutor === tutor.name && (
                    <Badge className="bg-[#44208C] text-white">
                      <Zap className="h-3 w-3 mr-1 text-[#C9A34E]" />
                      Active Tutor
                    </Badge>
                  )}
                </div>

                <p className="text-xs text-slate-600 leading-relaxed">
                  {tutor.personality}
                </p>

                <div className="flex flex-wrap gap-1 pt-1">
                  {tutor.specialties.map((spec) => (
                    <Badge key={spec} variant="outline" className="text-[10px] bg-white border-slate-300">
                      {spec}
                    </Badge>
                  ))}
                </div>
              </div>
            </CardContent>
          </Card>
        ))}
      </div>

      {/* Voice Controls with Barge-in Interrupt */}
      <Card className="border border-slate-200 bg-white shadow-sm">
        <CardHeader className="pb-3 border-b border-slate-100">
          <CardTitle className="flex items-center justify-between text-base font-bold text-[#11152B]">
            <div className="flex items-center gap-2">
              <Brain className="h-5 w-5 text-[#44208C]" />
              Voice Session with {currentTutor} ({tutors[currentTutor].gender === 'male' ? 'Male Voice' : 'Female Voice'})
            </div>
            {isSpeaking && (
              <Button
                variant="destructive"
                size="sm"
                onClick={stopSpeaking}
                className="text-xs flex items-center gap-1"
              >
                <Square className="h-3.5 w-3.5" />
                Interrupt (Barge-in)
              </Button>
            )}
          </CardTitle>
        </CardHeader>
        <CardContent className="pt-5">
          <div className="flex flex-wrap items-center justify-center gap-4">
            <Button
              size="lg"
              onClick={isListening ? stopListening : startListening}
              className={`${
                isListening ? 'bg-red-600 hover:bg-red-700' : 'bg-[#44208C] hover:bg-[#33186B]'
              } text-white font-bold px-8 shadow-md`}
              disabled={isProcessing}
            >
              {isListening ? (
                <>
                  <MicOff className="h-5 w-5 mr-2" />
                  Stop Listening
                </>
              ) : (
                <>
                  <Mic className="h-5 w-5 mr-2 text-[#C9A34E]" />
                  Start Voice Session
                </>
              )}
            </Button>
            
            <Button
              size="lg"
              variant="outline"
              onClick={stopSpeaking}
              disabled={!isSpeaking}
              className="border-slate-300"
            >
              {isSpeaking ? (
                <>
                  <VolumeX className="h-5 w-5 mr-2 text-red-500" />
                  Silence Voice
                </>
              ) : (
                <>
                  <Volume2 className="h-5 w-5 mr-2 text-slate-400" />
                  Voice Standby
                </>
              )}
            </Button>
          </div>
          
          <div className="text-center mt-4 text-xs font-semibold">
            {isListening && (
              <div className="flex items-center justify-center gap-2 text-red-600 animate-pulse">
                <span>🎤 Listening to your voice... Speak now!</span>
              </div>
            )}
            {isSpeaking && (
              <div className="flex items-center justify-center gap-2 text-[#44208C] animate-pulse">
                <span>🔊 {currentTutor} is speaking ({tutors[currentTutor].gender === 'male' ? 'Male Voice' : 'Female Voice'})... Tap 'Interrupt' to interrupt.</span>
              </div>
            )}
            {isProcessing && (
              <div className="flex items-center justify-center gap-2 text-amber-700 animate-pulse">
                <span>🧠 {currentTutor} is reasoning with OpenAI LLM...</span>
              </div>
            )}
          </div>
        </CardContent>
      </Card>

      {/* Chat History */}
      <Card className="border border-slate-200 bg-white shadow-sm">
        <CardHeader className="pb-3 border-b border-slate-100">
          <CardTitle className="flex items-center gap-2 text-base font-bold text-[#11152B]">
            <MessageCircle className="h-4 w-4 text-[#44208C]" />
            Conversational Stream with {currentTutor}
          </CardTitle>
        </CardHeader>
        <CardContent className="pt-4">
          <ScrollArea className="h-96 pr-4">
            <div className="space-y-4">
              {messages.map((message) => (
                <div
                  key={message.id}
                  className={`flex gap-3 ${message.type === 'user' ? 'justify-end' : 'justify-start'}`}
                >
                  {message.type !== 'user' && (
                    <Avatar className="h-8 w-8 border border-[#C9A34E]">
                      <AvatarImage src={tutors[message.type === 'ralph' ? 'Ralph' : 'Melisa'].avatar} />
                      <AvatarFallback className="bg-[#44208C] text-white font-bold">{message.type[0].toUpperCase()}</AvatarFallback>
                    </Avatar>
                  )}
                  <div
                    className={`max-w-[80%] p-4 rounded-xl text-sm leading-relaxed ${
                      message.type === 'user'
                        ? 'bg-[#44208C] text-white rounded-br-none shadow-sm'
                        : message.type === 'ralph'
                        ? 'bg-purple-50 text-[#11152B] border border-purple-100 rounded-bl-none shadow-sm'
                        : 'bg-amber-50 text-[#11152B] border border-amber-100 rounded-bl-none shadow-sm'
                    }`}
                  >
                    <div className="flex items-center justify-between gap-3 mb-1 border-b pb-1 border-slate-200/40 text-xs opacity-80">
                      <span className="font-bold">
                        {message.type === 'user' ? 'You' : message.type === 'ralph' ? 'Ralph (Male Tutor)' : 'Melisa (Female Tutor)'}
                      </span>
                      {message.isVoice && <Mic className="h-3 w-3" />}
                    </div>
                    <p className="whitespace-pre-wrap">{message.content}</p>
                  </div>
                </div>
              ))}
            </div>
          </ScrollArea>
        </CardContent>
      </Card>
    </div>
  );
}
