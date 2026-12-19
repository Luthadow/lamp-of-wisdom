import React, { useState, useEffect } from 'react';
import { Card, CardContent, CardHeader, CardTitle, CardDescription } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Badge } from '@/components/ui/badge';
import { Avatar, AvatarFallback, AvatarImage } from '@/components/ui/avatar';
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@/components/ui/tabs';
import { Heart, UserPlus, CheckCircle2, BookOpen, Clock, ShieldCheck, Award, AlertCircle, Phone, Mail } from 'lucide-react';
import { useAuth } from '@/contexts/AuthContext';
import LampOfWisdomLogo from '@/components/common/LampOfWisdomLogo';
import { toast } from 'sonner';

interface LinkedChild {
  accountNumber: string;
  name: string;
  grade: string;
  school: string;
  avatar: string;
  overallAverage: number;
  studyHoursThisWeek: number;
  aiVoiceMinutesUsed: number;
  attendancePercentage: number;
  lastActive: string;
}

const STORAGE_KEY = 'lampofwisdom_linked_children';

const INITIAL_CHILDREN: LinkedChild[] = [
  {
    accountNumber: 'LRN-2026-9981',
    name: 'Sipho Ndlovu',
    grade: 'Grade 11',
    school: 'Parktown Boys\' High School',
    avatar: 'https://api.dicebear.com/7.x/avataaars/svg?seed=Sipho',
    overallAverage: 74,
    studyHoursThisWeek: 8.5,
    aiVoiceMinutesUsed: 22,
    attendancePercentage: 98,
    lastActive: 'Today at 14:30'
  }
];

export default function ParentConnectPortal() {
  const { user } = useAuth();
  const [linkedChildren, setLinkedChildren] = useState<LinkedChild[]>(() => {
    try {
      const saved = localStorage.getItem(STORAGE_KEY);
      return saved ? JSON.parse(saved) : INITIAL_CHILDREN;
    } catch {
      return INITIAL_CHILDREN;
    }
  });

  const [inputAccNo, setInputAccNo] = useState('');
  const [otpCode, setOtpCode] = useState('');
  const [linkStep, setLinkStep] = useState<1 | 2>(1);
  const [selectedChild, setSelectedChild] = useState<LinkedChild>(linkedChildren[0] || INITIAL_CHILDREN[0]);
  const [isLinking, setIsLinking] = useState(false);

  useEffect(() => {
    try {
      localStorage.setItem(STORAGE_KEY, JSON.stringify(linkedChildren));
    } catch {
      // Ignore storage errors
    }
  }, [linkedChildren]);

  const handleRequestOtp = (e: React.FormEvent) => {
    e.preventDefault();
    if (!inputAccNo.trim()) {
      toast.error('Please enter a valid Lamp Account Number (e.g. LRN-2026-9981)');
      return;
    }

    const accUpper = inputAccNo.trim().toUpperCase();
    if (linkedChildren.some(c => c.accountNumber.toUpperCase() === accUpper)) {
      toast.info('Child account is already linked.');
      return;
    }

    setIsLinking(true);
    setTimeout(() => {
      setIsLinking(false);
      setLinkStep(2);
      toast.info(`Verification code sent to learner/guardian email for ${accUpper}. Use test OTP: 123456`);
    }, 600);
  };

  const handleVerifyOtp = (e: React.FormEvent) => {
    e.preventDefault();
    if (otpCode.trim() !== '123456' && otpCode.trim().length !== 6) {
      toast.error('Invalid 6-digit OTP verification code. Try: 123456');
      return;
    }

    const accUpper = inputAccNo.trim().toUpperCase();
    setIsLinking(true);
    setTimeout(() => {
      const newChild: LinkedChild = {
        accountNumber: accUpper,
        name: `Learner (${accUpper})`,
        grade: 'Grade 10',
        school: 'St John\'s College',
        avatar: `https://api.dicebear.com/7.x/avataaars/svg?seed=${accUpper}`,
        overallAverage: 78,
        studyHoursThisWeek: 6.0,
        aiVoiceMinutesUsed: 15,
        attendancePercentage: 95,
        lastActive: 'Just now'
      };

      const updated = [...linkedChildren, newChild];
      setLinkedChildren(updated);
      setSelectedChild(newChild);
      setInputAccNo('');
      setOtpCode('');
      setLinkStep(1);
      setIsLinking(false);
      toast.success(`Child account ${accUpper} authorized and linked via 2-step verification!`);
    }, 600);
  };

  const handleRevokeRelationship = (accNo: string) => {
    const updated = linkedChildren.filter(c => c.accountNumber !== accNo);
    setLinkedChildren(updated);
    if (updated.length > 0) setSelectedChild(updated[0]);
    toast.info(`Guardian relationship for account ${accNo} has been revoked.`);
  };

  return (
    <div className="space-y-6 text-[#11152B] font-sans">
      {/* Header */}
      <div className="flex flex-col md:flex-row items-start md:items-center justify-between gap-4 border-b border-slate-200 pb-4">
        <div className="space-y-1">
          <div className="flex items-center gap-2">
            <LampOfWisdomLogo height={40} />
            <Badge className="bg-amber-600 text-white">Parent & Guardian Connect</Badge>
            <Badge variant="outline" className="border-amber-400 text-amber-900 bg-amber-50 font-bold">
              CAPS / IEB Guardian Oversight
            </Badge>
          </div>
          <h1 className="text-2xl sm:text-3xl font-extrabold text-[#11152B]">
            Guardian Command & Child Academic Portal
          </h1>
          <p className="text-xs text-slate-600">
            Monitor children's study progress, attendance, AI Voice session usage & term mastery reports.
          </p>
        </div>

        <div className="flex items-center gap-2 bg-white p-2 rounded-xl border border-slate-200 shadow-xs">
          <Heart className="h-5 w-5 text-amber-600 ml-2" />
          <div className="pr-2 text-right">
            <span className="text-xs font-bold text-[#11152B] block">{user?.name || 'Parent Guardian'}</span>
            <span className="text-[10px] text-slate-500">Linked Children: {linkedChildren.length}</span>
          </div>
        </div>
      </div>

      {/* Main Grid */}
      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        {/* Left Column: Link Child & Child Selector */}
        <div className="space-y-6">
          {/* Link Child Card */}
          <Card className="bg-white border-amber-200 shadow-sm">
            <CardHeader className="bg-amber-50/70 pb-3 border-b border-amber-100">
              <CardTitle className="text-sm font-bold text-amber-950 flex items-center gap-2">
                <UserPlus className="h-4 w-4 text-amber-700" />
                2-Step Guardian Learner Linking
              </CardTitle>
              <CardDescription className="text-xs text-slate-600">
                {linkStep === 1
                  ? 'Step 1: Enter Lamp Account Number to request 6-digit OTP code.'
                  : 'Step 2: Enter the 6-digit verification code sent to the account.'}
              </CardDescription>
            </CardHeader>
            <CardContent className="p-4 pt-4">
              {linkStep === 1 ? (
                <form onSubmit={handleRequestOtp} className="space-y-3">
                  <div className="space-y-1">
                    <label className="text-xs font-bold text-slate-700">Lamp Account Number</label>
                    <Input
                      placeholder="e.g. LRN-2026-9981"
                      value={inputAccNo}
                      onChange={(e) => setInputAccNo(e.target.value)}
                      className="text-xs uppercase bg-slate-50"
                    />
                  </div>
                  <Button type="submit" disabled={isLinking} className="w-full bg-amber-600 hover:bg-amber-700 text-white font-bold text-xs">
                    {isLinking ? 'Requesting OTP...' : 'Request Verification OTP'}
                  </Button>
                </form>
              ) : (
                <form onSubmit={handleVerifyOtp} className="space-y-3">
                  <div className="space-y-1">
                    <label className="text-xs font-bold text-slate-700">6-Digit Verification Code (OTP)</label>
                    <Input
                      placeholder="Enter 123456"
                      value={otpCode}
                      onChange={(e) => setOtpCode(e.target.value)}
                      className="text-xs text-center font-bold tracking-widest bg-slate-50"
                    />
                  </div>
                  <div className="flex gap-2">
                    <Button type="button" variant="outline" onClick={() => setLinkStep(1)} className="w-1/3 text-xs">
                      Back
                    </Button>
                    <Button type="submit" disabled={isLinking} className="w-2/3 bg-amber-600 hover:bg-amber-700 text-white font-bold text-xs">
                      {isLinking ? 'Verifying...' : 'Verify & Link Child'}
                    </Button>
                  </div>
                </form>
              )}
            </CardContent>
          </Card>

          {/* Linked Children List */}
          <Card className="bg-white border-slate-200 shadow-sm">
            <CardHeader className="pb-3 border-b border-slate-100">
              <CardTitle className="text-sm font-bold text-[#11152B] flex items-center justify-between">
                <span>Linked Children ({linkedChildren.length})</span>
                <ShieldCheck className="h-4 w-4 text-green-600" />
              </CardTitle>
            </CardHeader>
            <CardContent className="p-3 space-y-2">
              {linkedChildren.map((child) => (
                <div
                  key={child.accountNumber}
                  onClick={() => setSelectedChild(child)}
                  className={`p-3 rounded-xl border-2 cursor-pointer transition-all flex items-center gap-3 ${
                    selectedChild.accountNumber === child.accountNumber
                      ? 'border-[#44208C] bg-purple-50/60 shadow-xs'
                      : 'border-slate-200 hover:border-slate-300 bg-white'
                  }`}
                >
                  <Avatar className="h-10 w-10 border border-slate-200">
                    <AvatarImage src={child.avatar} alt={child.name} />
                    <AvatarFallback className="bg-[#44208C] text-white font-bold text-xs">{child.name[0]}</AvatarFallback>
                  </Avatar>
                  <div className="flex-1 min-w-0">
                    <p className="font-bold text-xs text-[#11152B] truncate">{child.name}</p>
                    <p className="text-[11px] text-slate-500">{child.grade} • {child.accountNumber}</p>
                  </div>
                  <Badge className="bg-[#44208C] text-white font-bold text-[10px]">
                    {child.overallAverage}% Avg
                  </Badge>
                </div>
              ))}
            </CardContent>
          </Card>
        </div>

        {/* Right Column: Selected Child Details & Analytics */}
        <div className="lg:col-span-2 space-y-6">
          {selectedChild && (
            <Card className="bg-white border-slate-200 shadow-md">
              <CardHeader className="bg-[#11152B] text-white rounded-t-xl border-b-2 border-[#C9A34E]">
                <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-3">
                  <div className="flex items-center gap-3">
                    <Avatar className="h-12 w-12 border-2 border-[#C9A34E]">
                      <AvatarImage src={selectedChild.avatar} />
                      <AvatarFallback className="bg-[#44208C] text-white font-bold">{selectedChild.name[0]}</AvatarFallback>
                    </Avatar>
                    <div>
                      <CardTitle className="text-lg font-extrabold text-white">{selectedChild.name}</CardTitle>
                      <CardDescription className="text-xs text-slate-300">
                        {selectedChild.grade} • {selectedChild.school} ({selectedChild.accountNumber})
                      </CardDescription>
                    </div>
                  </div>
                  <div className="flex items-center gap-2">
                    <Badge className="bg-green-600 text-white text-xs px-3 py-1 font-bold">
                      Active Learner • {selectedChild.lastActive}
                    </Badge>
                    <Button
                      variant="destructive"
                      size="sm"
                      onClick={() => handleRevokeRelationship(selectedChild.accountNumber)}
                      className="text-xs h-7 font-bold"
                    >
                      Revoke Link
                    </Button>
                  </div>
                </div>
              </CardHeader>

              <CardContent className="p-6 space-y-6 text-xs">
                {/* Stats Grid */}
                <div className="grid grid-cols-2 sm:grid-cols-4 gap-3">
                  <div className="p-3 bg-purple-50 rounded-xl border border-purple-100">
                    <p className="text-slate-500 text-[11px]">Term Average</p>
                    <p className="text-2xl font-extrabold text-[#44208C]">{selectedChild.overallAverage}%</p>
                  </div>
                  <div className="p-3 bg-amber-50 rounded-xl border border-amber-200">
                    <p className="text-slate-500 text-[11px]">Study Hours (Wk)</p>
                    <p className="text-2xl font-extrabold text-amber-900">{selectedChild.studyHoursThisWeek} hrs</p>
                  </div>
                  <div className="p-3 bg-blue-50 rounded-xl border border-blue-200">
                    <p className="text-slate-500 text-[11px]">AI Voice Minutes</p>
                    <p className="text-2xl font-extrabold text-blue-900">{selectedChild.aiVoiceMinutesUsed} mins</p>
                  </div>
                  <div className="p-3 bg-emerald-50 rounded-xl border border-emerald-200">
                    <p className="text-slate-500 text-[11px]">Attendance</p>
                    <p className="text-2xl font-extrabold text-emerald-900">{selectedChild.attendancePercentage}%</p>
                  </div>
                </div>

                {/* Performance & Guardian Oversight Tabs */}
                <Tabs defaultValue="overview" className="w-full">
                  <TabsList className="grid grid-cols-3 bg-slate-100 p-1 rounded-lg">
                    <TabsTrigger value="overview" className="text-xs font-semibold">Academic Overview</TabsTrigger>
                    <TabsTrigger value="voice_limits" className="text-xs font-semibold">AI Voice Controls</TabsTrigger>
                    <TabsTrigger value="school_comm" className="text-xs font-semibold">School Communication</TabsTrigger>
                  </TabsList>

                  <TabsContent value="overview" className="space-y-4 pt-4">
                    <div className="p-4 bg-slate-50 rounded-xl border border-slate-200 space-y-2">
                      <h4 className="font-bold text-xs text-[#11152B] uppercase tracking-wider">Subject Breakdown & Term Progress</h4>
                      <div className="space-y-2 text-xs">
                        <div className="flex justify-between items-center p-2 bg-white rounded border">
                          <span>Mathematics (CAPS Paper 1 & 2)</span>
                          <span className="font-bold text-[#44208C]">78% (Level 6)</span>
                        </div>
                        <div className="flex justify-between items-center p-2 bg-white rounded border">
                          <span>Physical Sciences (Physics & Chemistry)</span>
                          <span className="font-bold text-[#44208C]">71% (Level 6)</span>
                        </div>
                        <div className="flex justify-between items-center p-2 bg-white rounded border">
                          <span>Life Sciences</span>
                          <span className="font-bold text-[#44208C]">76% (Level 6)</span>
                        </div>
                        <div className="flex justify-between items-center p-2 bg-white rounded border">
                          <span>English Home Language</span>
                          <span className="font-bold text-[#44208C]">72% (Level 6)</span>
                        </div>
                      </div>
                    </div>
                  </TabsContent>

                  <TabsContent value="voice_limits" className="space-y-4 pt-4">
                    <div className="p-4 bg-purple-50/70 border border-purple-200 rounded-xl space-y-3">
                      <h4 className="font-bold text-xs text-[#44208C]">AI Voice Tutor Usage Controls</h4>
                      <p className="text-slate-600 text-[11px]">
                        As a parent guardian, you can set daily/monthly AI Voice Tutor limits for {selectedChild.name}.
                      </p>
                      <div className="flex items-center gap-3">
                        <span className="font-bold">Monthly Voice Allowance:</span>
                        <Badge className="bg-[#44208C] text-white font-bold">30 Minutes Included</Badge>
                      </div>
                      <Button size="sm" onClick={() => toast.success(`Voice limits updated for ${selectedChild.name}.`)} className="bg-[#44208C] text-white text-xs font-bold">
                        Update Voice Safeguards
                      </Button>
                    </div>
                  </TabsContent>

                  <TabsContent value="school_comm" className="space-y-4 pt-4">
                    <div className="p-4 bg-slate-50 border border-slate-200 rounded-xl space-y-2">
                      <h4 className="font-bold text-xs text-[#11152B]">School & Teacher Messages</h4>
                      <div className="p-3 bg-white rounded border space-y-1">
                        <div className="flex justify-between text-[11px]">
                          <span className="font-bold text-purple-900">Mr. Dlamini (Math Teacher)</span>
                          <span className="text-slate-400">Yesterday</span>
                        </div>
                        <p className="text-slate-700">Sipho performed excellently in the Term 1 Differential Calculus test!</p>
                      </div>
                    </div>
                  </TabsContent>
                </Tabs>
              </CardContent>
            </Card>
          )}
        </div>
      </div>
    </div>
  );
}
