import React, { useState } from 'react';
import { Card, CardContent, CardHeader, CardTitle, CardDescription, CardFooter } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Badge } from '@/components/ui/badge';
import { Mic, MicOff, Volume2, Globe, Sparkles, MessageSquare, Play, Square, Pause, ShieldCheck, RefreshCw, AlertCircle } from 'lucide-react';
import { aiVoiceTutorEngine, VoiceTutorMode, SupportedLanguage, VoiceTutorSessionResult, VoiceConversationTurn } from '@/lib/aiVoiceTutorEngine';
import { subscriptionEntitlementService } from '@/lib/subscriptionEntitlementService';
import { toast } from 'sonner';

export default function VoiceTutorView() {
  const [selectedLanguage, setSelectedLanguage] = useState<SupportedLanguage>('English');
  const [selectedMode, setSelectedMode] = useState<VoiceTutorMode>('CONVERSATION_MODE');
  const [subjectContext, setSubjectContext] = useState<string>('Mathematics');
  const [isListening, setIsListening] = useState<boolean>(false);
  const [isSpeaking, setIsSpeaking] = useState<boolean>(false);
  const [spokenInput, setSpokenInput] = useState<string>('');
  const [session, setSession] = useState<VoiceTutorSessionResult | null>(null);

  const handleStartSession = () => {
    try {
      // Register Plus subscription for testing voice entitlement
      subscriptionEntitlementService.registerSubscription({
        subscriptionId: 'sub_plus_voice_01',
        learnerId: 'learner_plus_01',
        payerId: 'parent_01',
        productTier: 'plus',
        productName: 'Lamp Plus',
        billingFrequency: 'monthly',
        status: 'ACTIVE',
        activeSubjects: ['Mathematics'],
        startDate: new Date().toISOString(),
        validUntil: new Date(Date.now() + 30 * 24 * 3600 * 1000).toISOString()
      });

      const res = aiVoiceTutorEngine.startVoiceSession({
        learnerId: 'learner_plus_01',
        subjectContext,
        selectedLanguage,
        selectedMode
      });

      setSession(res);
      setIsSpeaking(true);
      toast.success(`Voice session started in ${selectedLanguage} (${selectedMode}).`);
    } catch (e: any) {
      toast.error(e.message || 'Failed to start AI Voice Tutor session.');
    }
  };

  const handleSendSpokenTurn = (isBargeIn: boolean = false) => {
    if (!session || !spokenInput.trim()) return;

    const learnerTurn: VoiceConversationTurn = {
      turnId: `turn_${Date.now()}_learner`,
      speaker: 'learner',
      transcribedText: spokenInput,
      timestamp: new Date().toISOString()
    };

    const tutorTurn = aiVoiceTutorEngine.processSpokenTurn(session.sessionId, spokenInput, isBargeIn);

    setSession(prev => prev ? ({
      ...prev,
      conversationTurns: [...prev.conversationTurns, learnerTurn, tutorTurn]
    }) : null);

    setSpokenInput('');
    setIsSpeaking(true);
    if (isBargeIn) {
      toast.info('Barge-in interruption detected! Tutor switched focus.');
    }
  };

  return (
    <div className="max-w-4xl mx-auto p-6 space-y-6 bg-[#F8F6F1] min-h-screen text-[#25213A]">
      {/* Header */}
      <div className="flex flex-col md:flex-row items-start md:items-center justify-between gap-4 border-b pb-4 border-slate-200">
        <div>
          <div className="flex items-center gap-2">
            <Badge className="bg-[#44208C] text-white">Conversational AI</Badge>
            <Badge variant="outline" className="text-amber-700 bg-amber-50 border-amber-300">
              Advanced AI Voice Tutor
            </Badge>
          </div>
          <h1 className="text-3xl font-extrabold text-[#11152B] mt-2">
            Multilingual AI Voice Learning Companion
          </h1>
          <p className="text-sm text-slate-600">
            Speak naturally, ask academic questions, interrupt explanations, and receive streaming voice guidance.
          </p>
        </div>

        <div className="flex items-center gap-2">
          <Badge className="bg-[#C9A34E] text-[#11152B] font-bold text-xs px-3 py-1.5 flex items-center gap-1">
            <Globe className="h-3.5 w-3.5" />
            Language: {selectedLanguage}
          </Badge>
        </div>
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        {/* Voice Session Controls */}
        <div className="space-y-4">
          <Card className="bg-white shadow-sm">
            <CardHeader className="py-3 bg-slate-50 border-b">
              <CardTitle className="text-sm font-bold text-[#11152B] flex items-center gap-2">
                <Mic className="h-4 w-4 text-[#44208C]" />
                Voice Session Configuration
              </CardTitle>
            </CardHeader>
            <CardContent className="p-4 space-y-3 text-xs">
              <div className="space-y-1">
                <label className="font-semibold text-slate-700">Subject Context:</label>
                <Input
                  value={subjectContext}
                  onChange={e => setSubjectContext(e.target.value)}
                  className="text-xs"
                />
              </div>

              <div className="space-y-1">
                <label className="font-semibold text-slate-700">Language Selection:</label>
                <select
                  className="w-full p-2 border rounded text-xs bg-white"
                  value={selectedLanguage}
                  onChange={e => setSelectedLanguage(e.target.value as SupportedLanguage)}
                >
                  <option value="English">English</option>
                  <option value="isiZulu">isiZulu</option>
                  <option value="isiXhosa">isiXhosa</option>
                  <option value="Afrikaans">Afrikaans</option>
                  <option value="Sesotho">Sesotho</option>
                  <option value="Setswana">Setswana</option>
                  <option value="Sepedi">Sepedi</option>
                  <option value="Xitsonga">Xitsonga</option>
                  <option value="siSwati">siSwati</option>
                  <option value="Tshivenda">Tshivenda</option>
                </select>
              </div>

              <div className="space-y-1">
                <label className="font-semibold text-slate-700">Learning Mode:</label>
                <div className="grid grid-cols-3 gap-1">
                  <Button
                    size="sm"
                    variant={selectedMode === 'CONVERSATION_MODE' ? 'default' : 'outline'}
                    className={`text-[10px] px-1 ${selectedMode === 'CONVERSATION_MODE' ? 'bg-[#44208C] text-white' : ''}`}
                    onClick={() => setSelectedMode('CONVERSATION_MODE')}
                  >
                    Discuss
                  </Button>
                  <Button
                    size="sm"
                    variant={selectedMode === 'TEACHING_MODE' ? 'default' : 'outline'}
                    className={`text-[10px] px-1 ${selectedMode === 'TEACHING_MODE' ? 'bg-[#44208C] text-white' : ''}`}
                    onClick={() => setSelectedMode('TEACHING_MODE')}
                  >
                    Teach
                  </Button>
                  <Button
                    size="sm"
                    variant={selectedMode === 'PRACTICE_MODE' ? 'default' : 'outline'}
                    className={`text-[10px] px-1 ${selectedMode === 'PRACTICE_MODE' ? 'bg-[#44208C] text-white' : ''}`}
                    onClick={() => setSelectedMode('PRACTICE_MODE')}
                  >
                    Practice
                  </Button>
                </div>
              </div>

              {!session ? (
                <Button
                  className="w-full bg-[#44208C] hover:bg-[#33186B] text-white font-bold text-xs mt-2"
                  onClick={handleStartSession}
                >
                  <Sparkles className="h-3.5 w-3.5 mr-2 text-[#C9A34E]" />
                  Start AI Voice Session
                </Button>
              ) : (
                <Button
                  variant="destructive"
                  className="w-full text-xs font-bold"
                  onClick={() => {
                    setSession(null);
                    setIsSpeaking(false);
                    toast.info('Voice session ended.');
                  }}
                >
                  End Voice Session
                </Button>
              )}
            </CardContent>
          </Card>

          {/* Interactive Mic & Barge-In Indicator */}
          {session && (
            <Card className="bg-white shadow-sm border-l-4 border-l-emerald-600">
              <CardHeader className="py-3 bg-slate-50 border-b">
                <CardTitle className="text-xs font-bold text-slate-700 flex items-center justify-between">
                  <span>Voice Status & Barge-In Controls</span>
                  <Volume2 className="h-4 w-4 text-emerald-600 animate-pulse" />
                </CardTitle>
              </CardHeader>
              <CardContent className="p-4 space-y-3 text-xs">
                <div className="p-3 bg-emerald-50 border border-emerald-200 rounded-lg text-center space-y-1">
                  <div className="font-bold text-emerald-900">Audio Stream Active</div>
                  <div className="text-[11px] text-emerald-700">Rate: R3.00 ZAR / min • 15 Mins Allowance</div>
                </div>

                <div className="space-y-1">
                  <label className="font-semibold text-slate-700">Speak or Type Query:</label>
                  <Input
                    value={spokenInput}
                    onChange={e => setSpokenInput(e.target.value)}
                    placeholder="e.g. Explain how to factorise quadratics..."
                    className="text-xs"
                  />
                </div>

                <div className="grid grid-cols-2 gap-2">
                  <Button
                    size="sm"
                    className="bg-emerald-600 hover:bg-emerald-700 text-white text-xs font-semibold"
                    onClick={() => handleSendSpokenTurn(false)}
                  >
                    <Mic className="h-3 w-3 mr-1" /> Speak Query
                  </Button>
                  <Button
                    size="sm"
                    variant="outline"
                    className="text-amber-700 border-amber-300 bg-amber-50 text-xs font-semibold"
                    onClick={() => handleSendSpokenTurn(true)}
                  >
                    ⚡ Interrupt (Barge-In)
                  </Button>
                </div>
              </CardContent>
            </Card>
          )}
        </div>

        {/* Real-Time Transcript Display */}
        <div className="lg:col-span-2 space-y-4">
          <Card className="bg-white shadow-sm border-l-4 border-l-[#44208C]">
            <CardHeader className="py-3 border-b bg-slate-50 flex flex-row items-center justify-between">
              <div>
                <CardTitle className="text-base font-bold text-[#11152B] flex items-center gap-2">
                  <MessageSquare className="h-5 w-5 text-[#44208C]" />
                  Real-Time Voice Transcript ({selectedLanguage})
                </CardTitle>
                <CardDescription className="text-xs">
                  Streaming audio transcription & multi-turn academic conversation.
                </CardDescription>
              </div>
              {session && (
                <Badge className="bg-emerald-600 text-white text-xs">
                  {session.currentMode}
                </Badge>
              )}
            </CardHeader>

            <CardContent className="p-4 space-y-3 min-h-[300px] text-xs">
              {!session ? (
                <div className="text-center py-12 text-slate-400 space-y-2">
                  <Mic className="h-10 w-10 mx-auto text-slate-300" />
                  <p className="font-semibold">No Voice Session Active</p>
                  <p className="text-[11px] text-slate-400 max-w-sm mx-auto">
                    Select your preferred language and learning mode on the left, then click "Start AI Voice Session".
                  </p>
                </div>
              ) : (
                session.conversationTurns.map(turn => (
                  <div
                    key={turn.turnId}
                    className={`p-3 rounded-lg space-y-1 ${
                      turn.speaker === 'tutor' ? 'bg-indigo-50 border border-indigo-200 ml-4' : 'bg-slate-100 border border-slate-200 mr-4'
                    }`}
                  >
                    <div className="flex items-center justify-between text-[11px] font-bold">
                      <span className={turn.speaker === 'tutor' ? 'text-[#44208C]' : 'text-slate-800'}>
                        {turn.speaker === 'tutor' ? 'AI Voice Tutor' : 'Learner'}
                      </span>
                      <span className="text-slate-400 font-normal">{turn.timestamp.substring(11, 19)}</span>
                    </div>
                    <p className="text-xs text-slate-800 leading-relaxed">{turn.transcribedText}</p>
                    {turn.isInterrupted && (
                      <Badge className="bg-amber-600 text-white text-[10px] mt-1">
                        ⚡ Barge-In Interrupted
                      </Badge>
                    )}
                  </div>
                ))
              )}
            </CardContent>
          </Card>
        </div>
      </div>
    </div>
  );
}
