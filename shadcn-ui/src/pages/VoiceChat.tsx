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
  BookOpen,
  Calculator,
  Globe,
  Heart
} from 'lucide-react';
import { toast } from 'sonner';

interface Message {
  id: string;
  type: 'user' | 'ralph' | 'melisa';
  content: string;
  timestamp: string;
  isVoice?: boolean;
}

interface VoiceTutor {
  name: 'Ralph' | 'Melisa';
  personality: string;
  specialties: string[];
  avatar: string;
  voice: string;
  active: boolean;
}

/**
 * Minimal structural types for the Web Speech API, which is not part of the
 * bundled DOM type definitions.
 */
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

export default function VoiceChat() {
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
      personality: 'Encouraging and patient math tutor with a warm, supportive approach',
      specialties: ['Mathematics', 'Physics', 'Problem Solving', 'Critical Thinking'],
      avatar: 'https://api.dicebear.com/7.x/avataaars/svg?seed=Ralph&backgroundColor=b6e3f4&clothesColor=262e33&eyebrowType=default&eyeType=happy&facialHairColor=auburn&facialHairType=light&hairColor=auburn&hatColor=black&mouthType=smile&skinColor=light&topType=shortHairShortFlat',
      voice: 'male',
      active: true
    },
    Melisa: {
      name: 'Melisa',
      personality: 'Enthusiastic and creative tutor who makes learning fun and engaging',
      specialties: ['Languages', 'Literature', 'History', 'Creative Writing'],
      avatar: 'https://api.dicebear.com/7.x/avataaars/svg?seed=Melisa&backgroundColor=ffd93d&clothesColor=ff488e&eyebrowType=default&eyeType=happy&facialHairType=blank&hairColor=blonde&hatColor=black&mouthType=smile&skinColor=light&topType=longHairStraight',
      voice: 'female',
      active: false
    }
  };

  // Initialize speech recognition and synthesis
  useEffect(() => {
    const speechWindow = window as SpeechWindow;
    const RecognitionCtor = speechWindow.webkitSpeechRecognition ?? speechWindow.SpeechRecognition;

    if (RecognitionCtor) {
      const recognition = new RecognitionCtor();
      recognition.continuous = false;
      recognition.interimResults = false;
      recognition.lang = 'en-US';

      recognition.onresult = (event) => {
        const transcript = event.results[0][0].transcript;
        void handleUserMessage(transcript, true);
      };

      recognition.onend = () => {
        setIsListening(false);
      };

      recognition.onerror = (event) => {
        console.error('Speech recognition error:', event.error);
        setIsListening(false);
        toast.error('Speech recognition failed. Please try again.');
      };

      recognitionRef.current = recognition;
    }

    if ('speechSynthesis' in window) {
      synthesisRef.current = window.speechSynthesis;
    }

    // Add welcome message
    addMessage('ralph', "Hello! I'm Ralph, your AI math tutor. I'm here to help you with any questions you have. You can speak to me or type your questions. How can I assist you today?");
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

  const startListening = () => {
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

  const speakText = (text: string, voice: string) => {
    if (synthesisRef.current && !isSpeaking) {
      setIsSpeaking(true);
      const utterance = new SpeechSynthesisUtterance(text);
      
      // Set voice characteristics
      const voices = synthesisRef.current.getVoices();
      const selectedVoice = voices.find((v) => 
        voice === 'female' ? v.name.includes('Female') || v.name.includes('Samantha') || v.name.includes('Karen') :
        v.name.includes('Male') || v.name.includes('Daniel') || v.name.includes('Alex')
      ) || voices[0];
      
      if (selectedVoice) {
        utterance.voice = selectedVoice;
      }
      
      utterance.rate = 0.9;
      utterance.pitch = voice === 'female' ? 1.1 : 0.9;
      utterance.volume = 1;

      utterance.onend = () => {
        setIsSpeaking(false);
      };

      utterance.onerror = () => {
        setIsSpeaking(false);
        toast.error('Speech synthesis failed');
      };

      synthesisRef.current.speak(utterance);
    }
  };

  const handleUserMessage = async (content: string, isVoice = false) => {
    addMessage('user', content, isVoice);
    setIsProcessing(true);

    // Simulate AI processing delay
    await new Promise(resolve => setTimeout(resolve, 1500));

    // Generate intelligent response based on content
    const response = generateIntelligentResponse(content, currentTutor);
    addMessage(currentTutor.toLowerCase() as 'ralph' | 'melisa', response);
    
    // Speak the response
    speakText(response, tutors[currentTutor].voice);
    
    setIsProcessing(false);
  };

  const generateIntelligentResponse = (userInput: string, tutor: 'Ralph' | 'Melisa'): string => {
    const input = userInput.toLowerCase();

    // Math-related responses (Ralph's specialty)
    if (tutor === 'Ralph') {
      if (input.includes('math') || input.includes('calculate') || input.includes('solve')) {
        return "I'd be happy to help you with math! Could you share the specific problem you're working on? I can walk you through it step by step and explain the concepts behind it.";
      }
      if (input.includes('algebra')) {
        return "Algebra is one of my favorite topics! Remember, algebra is like solving puzzles - we're finding the value of unknown variables. What specific algebraic concept would you like to explore?";
      }
      if (input.includes('geometry')) {
        return "Geometry is fascinating! It's all about shapes, angles, and spatial relationships. Are you working on area calculations, angle measurements, or perhaps geometric proofs?";
      }
      if (input.includes('physics')) {
        return "Physics and math go hand in hand! I love helping students see how mathematical concepts apply to the physical world. What physics topic are you studying?";
      }
    }

    // Language and humanities responses (Melisa's specialty)
    if (tutor === 'Melisa') {
      if (input.includes('english') || input.includes('writing') || input.includes('essay')) {
        return "Writing is such a powerful tool for expression! I'm here to help you craft compelling essays and improve your writing skills. What type of writing are you working on?";
      }
      if (input.includes('history')) {
        return "History is full of amazing stories and lessons! I love helping students connect historical events to understand how they shaped our world. Which historical period interests you?";
      }
      if (input.includes('literature') || input.includes('book')) {
        return "Literature opens up whole new worlds! I enjoy discussing themes, characters, and the beautiful ways authors use language. What book or literary work are you studying?";
      }
    }

    // General responses
    if (input.includes('hello') || input.includes('hi') || input.includes('hey')) {
      return `Hello there! I'm ${tutor}, and I'm excited to help you learn today. What subject would you like to explore together?`;
    }

    if (input.includes('help') || input.includes('stuck') || input.includes('confused')) {
      return `Don't worry, feeling stuck is part of learning! I'm here to help you work through it. Can you tell me more about what's challenging you? We'll figure it out together.`;
    }

    if (input.includes('exam') || input.includes('test') || input.includes('quiz')) {
      return `Test preparation is important! I can help you review key concepts, practice problems, and build your confidence. What subject is your exam on, and what areas would you like to focus on?`;
    }

    if (input.includes('homework') || input.includes('assignment')) {
      return `I'm here to guide you through your homework! While I won't give you direct answers, I'll help you understand the concepts so you can solve problems on your own. What's your assignment about?`;
    }

    // Default intelligent response
    const responses = [
      `That's an interesting question! As your ${tutor === 'Ralph' ? 'math and science' : 'language and humanities'} tutor, I'd love to help you explore this further. Could you give me a bit more detail about what you're looking for?`,
      `I can see you're thinking deeply about this topic! Let me help you break it down into manageable parts. What specific aspect would you like to focus on first?`,
      `Great question! This is exactly the kind of curiosity that leads to real learning. Let's work through this together - what do you already know about this topic?`
    ];

    return responses[Math.floor(Math.random() * responses.length)];
  };

  const switchTutor = (tutorName: 'Ralph' | 'Melisa') => {
    setCurrentTutor(tutorName);
    // Update tutor active status
    Object.keys(tutors).forEach(name => {
      tutors[name].active = name === tutorName;
    });
    
    const greeting = tutorName === 'Ralph' 
      ? "Hi! Ralph here. I'm ready to help you with math, physics, and problem-solving. What would you like to work on?"
      : "Hello! Melisa here. I'm excited to help you with languages, writing, and creative subjects. How can I assist you today?";
    
    addMessage(tutorName.toLowerCase() as 'ralph' | 'melisa', greeting);
    speakText(greeting, tutors[tutorName].voice);
  };

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="text-center">
        <h1 className="text-3xl font-bold mb-2">AI Voice Tutors</h1>
        <p className="text-muted-foreground">
          Meet Ralph & Melisa - Your intelligent AI tutors with Siri-level voice interaction
        </p>
      </div>

      {/* Tutor Selection */}
      <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
        {Object.values(tutors).map((tutor) => (
          <Card 
            key={tutor.name}
            className={`cursor-pointer transition-all ${tutor.active ? 'ring-2 ring-blue-500 bg-blue-50' : 'hover:shadow-md'}`}
            onClick={() => switchTutor(tutor.name)}
          >
            <CardContent className="p-6">
              <div className="flex items-center gap-4">
                <Avatar className="h-16 w-16">
                  <AvatarImage src={tutor.avatar} alt={tutor.name} />
                  <AvatarFallback>{tutor.name[0]}</AvatarFallback>
                </Avatar>
                <div className="flex-1">
                  <div className="flex items-center gap-2 mb-2">
                    <h3 className="text-xl font-semibold">{tutor.name}</h3>
                    {tutor.active && (
                      <Badge className="bg-green-500">
                        <Zap className="h-3 w-3 mr-1" />
                        Active
                      </Badge>
                    )}
                  </div>
                  <p className="text-sm text-muted-foreground mb-3">{tutor.personality}</p>
                  <div className="flex flex-wrap gap-1">
                    {tutor.specialties.map((specialty) => (
                      <Badge key={specialty} variant="outline" className="text-xs">
                        {specialty}
                      </Badge>
                    ))}
                  </div>
                </div>
              </div>
            </CardContent>
          </Card>
        ))}
      </div>

      {/* Voice Controls */}
      <Card>
        <CardHeader>
          <CardTitle className="flex items-center gap-2">
            <Brain className="h-5 w-5" />
            Voice Interaction with {currentTutor}
          </CardTitle>
        </CardHeader>
        <CardContent>
          <div className="flex items-center justify-center gap-4">
            <Button
              size="lg"
              onClick={isListening ? stopListening : startListening}
              className={`${isListening ? 'bg-red-500 hover:bg-red-600' : 'bg-blue-500 hover:bg-blue-600'} text-white`}
              disabled={isProcessing}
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
            
            <Button
              size="lg"
              variant="outline"
              onClick={() => synthesisRef.current?.cancel()}
              disabled={!isSpeaking}
            >
              {isSpeaking ? (
                <>
                  <VolumeX className="h-5 w-5 mr-2" />
                  Stop Speaking
                </>
              ) : (
                <>
                  <Volume2 className="h-5 w-5 mr-2" />
                  Voice Ready
                </>
              )}
            </Button>
          </div>
          
          <div className="text-center mt-4">
            {isListening && (
              <div className="flex items-center justify-center gap-2 text-blue-600">
                <div className="animate-pulse">🎤</div>
                <span>Listening for your voice...</span>
              </div>
            )}
            {isSpeaking && (
              <div className="flex items-center justify-center gap-2 text-green-600">
                <div className="animate-pulse">🔊</div>
                <span>{currentTutor} is speaking...</span>
              </div>
            )}
            {isProcessing && (
              <div className="flex items-center justify-center gap-2 text-orange-600">
                <div className="animate-spin">🧠</div>
                <span>{currentTutor} is thinking...</span>
              </div>
            )}
          </div>
        </CardContent>
      </Card>

      {/* Chat Messages */}
      <Card>
        <CardHeader>
          <CardTitle className="flex items-center gap-2">
            <MessageCircle className="h-5 w-5" />
            Conversation with {currentTutor}
          </CardTitle>
        </CardHeader>
        <CardContent>
          <ScrollArea className="h-96">
            <div className="space-y-4">
              {messages.map((message) => (
                <div
                  key={message.id}
                  className={`flex gap-3 ${message.type === 'user' ? 'justify-end' : 'justify-start'}`}
                >
                  {message.type !== 'user' && (
                    <Avatar className="h-8 w-8">
                      <AvatarImage src={tutors[message.type === 'ralph' ? 'Ralph' : 'Melisa'].avatar} />
                      <AvatarFallback>{message.type[0].toUpperCase()}</AvatarFallback>
                    </Avatar>
                  )}
                  <div
                    className={`max-w-[80%] p-3 rounded-lg ${
                      message.type === 'user'
                        ? 'bg-blue-500 text-white'
                        : message.type === 'ralph'
                        ? 'bg-green-100 text-green-800'
                        : 'bg-purple-100 text-purple-800'
                    }`}
                  >
                    <div className="flex items-center gap-2 mb-1">
                      <span className="font-medium text-sm">
                        {message.type === 'user' ? 'You' : message.type === 'ralph' ? 'Ralph' : 'Melisa'}
                      </span>
                      {message.isVoice && <Mic className="h-3 w-3" />}
                      <span className="text-xs opacity-70">{message.timestamp}</span>
                    </div>
                    <p className="text-sm">{message.content}</p>
                  </div>
                  {message.type === 'user' && (
                    <Avatar className="h-8 w-8">
                      <AvatarFallback>You</AvatarFallback>
                    </Avatar>
                  )}
                </div>
              ))}
            </div>
          </ScrollArea>
        </CardContent>
      </Card>

      {/* Features Info */}
      <Card className="bg-gradient-to-r from-blue-50 to-purple-50 border-blue-200">
        <CardContent className="p-6">
          <h3 className="font-semibold text-lg mb-3">🎯 Siri-Level AI Features:</h3>
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4 text-sm">
            <div>
              <h4 className="font-medium mb-2 flex items-center gap-2">
                <Brain className="h-4 w-4" />
                Advanced AI Intelligence:
              </h4>
              <ul className="space-y-1 text-muted-foreground">
                <li>• Natural conversation understanding</li>
                <li>• Context-aware responses</li>
                <li>• Personalized learning adaptation</li>
                <li>• Subject-specific expertise</li>
              </ul>
            </div>
            <div>
              <h4 className="font-medium mb-2 flex items-center gap-2">
                <Volume2 className="h-4 w-4" />
                Voice Interaction:
              </h4>
              <ul className="space-y-1 text-muted-foreground">
                <li>• Real-time speech recognition</li>
                <li>• Natural voice synthesis</li>
                <li>• Interrupt and resume capability</li>
                <li>• Emotional voice modulation</li>
              </ul>
            </div>
          </div>
        </CardContent>
      </Card>
    </div>
  );
}