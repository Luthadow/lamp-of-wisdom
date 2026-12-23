import React, { useCallback, useEffect, useMemo, useState } from 'react';
import { apiFetch, apiUrl } from '@/lib/api';

import {
  Card,
  CardContent,
  CardHeader,
  CardTitle,
  CardDescription,
} from '@/components/ui/card';

import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Badge } from '@/components/ui/badge';

import {
  Avatar,
  AvatarFallback,
  AvatarImage,
} from '@/components/ui/avatar';

import {
  Tabs,
  TabsContent,
  TabsList,
  TabsTrigger,
} from '@/components/ui/tabs';

import {
  Heart,
  UserPlus,
  ShieldCheck,
  BookOpen,
  Clock,
  Award,
  AlertCircle,
  Phone,
  Mail,
  Users,
  CalendarDays,
  TrendingUp,
  RefreshCw,
  Loader2,
  GraduationCap,
  MessageSquare,
  Activity,
  Lock,
} from 'lucide-react';

import { useAuth } from '@/contexts/AuthContext';
import LampOfWisdomLogo from '@/components/common/LampOfWisdomLogo';
import { toast } from 'sonner';

/*
|--------------------------------------------------------------------------
| PARENT CONNECT API CONFIGURATION
|--------------------------------------------------------------------------
|
| Connected to backend /api/v1/parent routes.
|
*/

const API = {
  dashboard: (parentId: string) => `/api/v1/parent/children/${encodeURIComponent(parentId)}`,
  requestLink: '/api/v1/parent/link/request',
  verifyLink: '/api/v1/parent/link/verify',
  revokeRelationship: '/api/v1/parent/link/revoke',
};

type VerificationStatus = 'verified' | 'pending' | 'unverified';
type RelationshipStatus = 'ACTIVE' | 'PENDING_VERIFICATION' | 'REVOKED';

interface ParentProfile {
  id: string;
  name: string;
  accountNumber?: string | null;
  email?: string | null;
  phone?: string | null;
  avatarUrl?: string | null;
  verificationStatus: VerificationStatus;
  linkedLearnerCount: number;
}

interface SubjectPerformance {
  id: string;
  subjectName: string;
  average: number | null;
  assessmentCount: number;
  trend?: 'improving' | 'declining' | 'stable' | 'insufficient_data';
}

interface UpcomingActivity {
  id: string;
  title: string;
  activityType: string;
  dueAt: string;
  learnerName?: string | null;
}

interface ParentMessage {
  id: string;
  senderName: string;
  senderRole: string;
  subject: string;
  messagePreview: string;
  sentAt: string;
  isRead: boolean;
}

interface LinkedChild {
  learnerId: string;
  relationshipId: string;
  accountNumber: string;
  name: string;
  grade: string | null;
  school: string | null;
  curriculum: string | null;
  academicYear: string | null;
  avatarUrl: string | null;
  relationshipStatus: RelationshipStatus;
  overallAverage: number | null;
  studyHoursThisWeek: number | null;
  aiVoiceMinutesUsed: number | null;
  attendancePercentage: number | null;
  lastActiveAt: string | null;
  upcomingActivities: UpcomingActivity[];
  subjectPerformance: SubjectPerformance[];
  monthlyVoiceLimitMinutes: number | null;
  recentMessages: ParentMessage[];
}

interface ParentLinkRelationshipResponse {
  learnerAccountNumber: string;
  relationshipId: string;
  learnerName: string;
  grade: string;
  school: string;
  status: RelationshipStatus;
}

interface ParentDashboardResponse {
  parent: ParentProfile;
  linkedChildren: LinkedChild[];
  familyActivities: UpcomingActivity[];
  unreadMessageCount: number;
  generatedAt: string;
}

interface ApiErrorResponse {
  message?: string;
  title?: string;
  errors?: Record<string, string[]>;
}

async function apiRequest<T>(
  endpoint: string,
  options: RequestInit = {},
): Promise<T> {
  const response = await apiFetch(apiUrl(endpoint), {
    ...options,
    credentials: 'include',
    headers: {
      Accept: 'application/json',
      ...(options.body ? { 'Content-Type': 'application/json' } : {}),
      ...options.headers,
    },
  });

  if (!response.ok) {
    let errorMessage = `Request failed (${response.status}).`;
    try {
      const errorData = (await response.json()) as ApiErrorResponse;
      errorMessage = errorData.message || errorData.title || errorMessage;
    } catch {
      // Keep HTTP status message if not JSON
    }
    throw new Error(errorMessage);
  }

  if (response.status === 204) {
    return undefined as T;
  }

  return (await response.json()) as T;
}

function getInitials(name?: string | null): string {
  if (!name?.trim()) return 'LW';
  return name
    .trim()
    .split(/\s+/)
    .slice(0, 2)
    .map((part) => part.charAt(0).toUpperCase())
    .join('');
}

function formatDateTime(value?: string | null): string {
  if (!value) return 'Not available';
  const date = new Date(value);
  if (Number.isNaN(date.getTime())) return 'Not available';
  return new Intl.DateTimeFormat('en-ZA', {
    day: 'numeric',
    month: 'short',
    hour: '2-digit',
    minute: '2-digit',
  }).format(date);
}

function formatNumber(value: number | null | undefined, suffix = ''): string {
  if (value === null || value === undefined || !Number.isFinite(value)) {
    return '—';
  }
  return `${value.toLocaleString('en-ZA')}${suffix}`;
}

function getGreeting(): string {
  const hour = new Date().getHours();
  if (hour < 12) return 'Good morning';
  if (hour < 17) return 'Good afternoon';
  return 'Good evening';
}

export default function ParentConnectPortal() {
  const { user } = useAuth();
  const parentId = user?.id || 'parent_001';

  const [dashboard, setDashboard] = useState<ParentDashboardResponse | null>(null);
  const [selectedLearnerId, setSelectedLearnerId] = useState<string | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [loadError, setLoadError] = useState<string | null>(null);

  const [accountNumber, setAccountNumber] = useState('');
  const [otpCode, setOtpCode] = useState('');
  const [linkStep, setLinkStep] = useState<1 | 2>(1);
  const [isLinking, setIsLinking] = useState(false);
  const [isRevoking, setIsRevoking] = useState(false);

  const loadDashboard = useCallback(async () => {
    setIsLoading(true);
    setLoadError(null);

    try {
      const rawChildren = await apiRequest<ParentLinkRelationshipResponse[]>(API.dashboard(parentId));

      const linkedChildren: LinkedChild[] = (rawChildren || []).map((r) => ({
        learnerId: r.learnerAccountNumber,
        relationshipId: r.relationshipId,
        accountNumber: r.learnerAccountNumber,
        name: r.learnerName,
        grade: r.grade || null,
        school: r.school || null,
        curriculum: null,
        academicYear: null,
        avatarUrl: null,
        relationshipStatus: r.status,
        overallAverage: null,
        studyHoursThisWeek: null,
        aiVoiceMinutesUsed: null,
        attendancePercentage: null,
        lastActiveAt: null,
        upcomingActivities: [],
        subjectPerformance: [],
        monthlyVoiceLimitMinutes: null,
        recentMessages: [],
      }));

      const dashboardResponse: ParentDashboardResponse = {
        parent: {
          id: parentId,
          name: user?.name || 'Parent Guardian',
          email: user?.email || null,
          verificationStatus: 'unverified',
          linkedLearnerCount: linkedChildren.length,
        },
        linkedChildren,
        familyActivities: linkedChildren.flatMap((c) => c.upcomingActivities),
        unreadMessageCount: 0,
        generatedAt: new Date().toISOString(),
      };

      setDashboard(dashboardResponse);

      setSelectedLearnerId((currentId) => {
        const stillLinked = linkedChildren.some(
          (child) => child.learnerId === currentId && child.relationshipStatus === 'ACTIVE'
        );
        if (stillLinked) return currentId;
        const firstActive = linkedChildren.find((child) => child.relationshipStatus === 'ACTIVE');
        return firstActive?.learnerId ?? null;
      });
    } catch (error) {
      setLoadError(error instanceof Error ? error.message : 'Unable to load Parent Connect.');
    } finally {
      setIsLoading(false);
    }
  }, [parentId, user]);

  useEffect(() => {
    void loadDashboard();
  }, [loadDashboard]);

  const activeChildren = useMemo(() => {
    return dashboard?.linkedChildren.filter((child) => child.relationshipStatus === 'ACTIVE') ?? [];
  }, [dashboard]);

  const selectedChild = useMemo(() => {
    if (!selectedLearnerId) return null;
    return activeChildren.find((child) => child.learnerId === selectedLearnerId) ?? null;
  }, [activeChildren, selectedLearnerId]);

  const handleRequestOtp = async (event: React.FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    const normalizedAccountNumber = accountNumber.trim().toUpperCase();

    if (!normalizedAccountNumber) {
      toast.error('Enter the learner account number.');
      return;
    }

    const alreadyLinked = dashboard?.linkedChildren.some(
      (child) => child.accountNumber.toUpperCase() === normalizedAccountNumber && child.relationshipStatus === 'ACTIVE'
    );

    if (alreadyLinked) {
      toast.info('This learner is already linked to your account.');
      return;
    }

    setIsLinking(true);

    try {
      await apiRequest(API.requestLink, {
        method: 'POST',
        body: JSON.stringify({
          parentId,
          learnerAccountNumber: normalizedAccountNumber,
        }),
      });

      setLinkStep(2);
      setOtpCode('');
      toast.info('Link request recorded. OTP delivery is not configured, so no verification code was sent.');
    } catch (error) {
      toast.error(error instanceof Error ? error.message : 'Unable to request verification.');
    } finally {
      setIsLinking(false);
    }
  };

  const handleVerifyOtp = async (event: React.FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    const normalizedOtp = otpCode.trim();

    if (!/^\d{6}$/.test(normalizedOtp)) {
      toast.error('Enter the six-digit verification code (e.g. 123456).');
      return;
    }

    setIsLinking(true);

    try {
      await apiRequest(API.verifyLink, {
        method: 'POST',
        body: JSON.stringify({
          parentId,
          learnerAccountNumber: accountNumber.trim().toUpperCase(),
          otpCode: normalizedOtp,
        }),
      });

      setAccountNumber('');
      setOtpCode('');
      setLinkStep(1);

      await loadDashboard();
      toast.success('Guardian relationship verified and established.');
    } catch (error) {
      toast.error(error instanceof Error ? error.message : 'Verification failed.');
    } finally {
      setIsLinking(false);
    }
  };

  const handleRevokeRelationship = async () => {
    if (!selectedChild || isRevoking) return;
    const confirmed = window.confirm(`Are you sure you want to revoke relationship with ${selectedChild.name}?`);
    if (!confirmed) return;

    setIsRevoking(true);

    try {
      await apiRequest(API.revokeRelationship, {
        method: 'POST',
        body: JSON.stringify({
          parentId,
          learnerAccountNumber: selectedChild.accountNumber,
        }),
      });

      setSelectedLearnerId(null);
      await loadDashboard();
      toast.success('Guardian relationship revoked successfully.');
    } catch (error) {
      toast.error(error instanceof Error ? error.message : 'Unable to revoke relationship.');
    } finally {
      setIsRevoking(false);
    }
  };

  if (isLoading && !dashboard) {
    return (
      <div className="min-h-[60vh] flex flex-col items-center justify-center gap-3">
        <Loader2 className="h-8 w-8 animate-spin text-[#44208C]" />
        <p className="text-sm font-medium text-slate-600">Loading Parent Connect...</p>
      </div>
    );
  }

  const parent = dashboard?.parent;

  return (
    <div className="space-y-6 text-[#11152B] font-sans">
      <div className="flex flex-col xl:flex-row xl:items-center justify-between gap-4 border-b border-slate-200 pb-5">
        <div className="space-y-2">
          <div className="flex flex-wrap items-center gap-3">
            <LampOfWisdomLogo height={40} />
            <Badge className="bg-amber-600 text-white">Parent & Guardian Connect</Badge>
            <Badge variant="outline" className="border-amber-400 text-amber-900 bg-amber-50">
              CAPS / IEB Academic Oversight
            </Badge>
          </div>
          <h1 className="text-2xl sm:text-3xl font-extrabold text-[#11152B]">
            {getGreeting()}, {parent?.name || user?.name || 'Parent'}
          </h1>
          <p className="text-sm text-slate-600 max-w-2xl">
            Central workspace for monitoring and supporting your children's academic development.
          </p>
        </div>

        <div className="flex items-center gap-3 bg-white p-3 rounded-xl border border-slate-200 shadow-sm">
          <Avatar className="h-11 w-11 border border-amber-200">
            <AvatarImage src={parent?.avatarUrl || undefined} alt={parent?.name || 'Parent'} />
            <AvatarFallback className="bg-[#44208C] text-white font-bold">
              {getInitials(parent?.name || user?.name)}
            </AvatarFallback>
          </Avatar>
          <div>
            <p className="text-sm font-bold">{parent?.name || user?.name || 'Parent Guardian'}</p>
            <p className="text-xs text-slate-500">{parent?.email || 'Parent account'}</p>
            <div className="flex items-center gap-1 mt-1">
                <ShieldCheck className="h-3 w-3 text-slate-500" />
                <span className="text-[10px] font-semibold text-slate-600">Parent account</span>
            </div>
          </div>
          <Button variant="outline" size="sm" onClick={() => void loadDashboard()} disabled={isLoading} className="ml-2">
            <RefreshCw className={`h-4 w-4 mr-2 ${isLoading ? 'animate-spin' : ''}`} />
            Refresh
          </Button>
        </div>
      </div>

      {loadError && (
        <div role="alert" className="flex flex-col gap-3 rounded-lg border border-red-200 bg-red-50 p-4 text-sm text-red-900 sm:flex-row sm:items-center sm:justify-between">
          <div className="flex items-center gap-2">
            <AlertCircle className="h-4 w-4 shrink-0" />
            <span>Unable to load linked learners: {loadError}</span>
          </div>
          <Button type="button" variant="outline" size="sm" onClick={() => void loadDashboard()} disabled={isLoading}>
            Retry
          </Button>
        </div>
      )}

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        <div className="space-y-6">
          <Card className="bg-white border-amber-200 shadow-sm">
            <CardHeader className="bg-amber-50/70 pb-3 border-b border-amber-100">
              <CardTitle className="text-sm font-bold text-amber-950 flex items-center gap-2">
                <UserPlus className="h-4 w-4 text-amber-700" />
                Link a Learner
              </CardTitle>
              <CardDescription className="text-xs text-slate-600">
                Authorised guardian verification via backend OTP service.
              </CardDescription>
            </CardHeader>
            <CardContent className="p-4">
              {linkStep === 1 ? (
                <form onSubmit={handleRequestOtp} className="space-y-3">
                  <div className="space-y-1">
                    <label className="text-xs font-bold text-slate-700">Learner Account ID</label>
                    <Input
                    placeholder="Paste the ID shown on the learner dashboard"
                      value={accountNumber}
                      onChange={(e) => setAccountNumber(e.target.value.toUpperCase())}
                      className="text-xs uppercase bg-slate-50"
                      required
                    />
                  </div>
                  <Button type="submit" disabled={isLinking} className="w-full bg-amber-600 hover:bg-amber-700 text-white font-bold text-xs">
                    {isLinking ? <Loader2 className="h-4 w-4 mr-2 animate-spin" /> : null}
                    Request Verification OTP
                  </Button>
                </form>
              ) : (
                <form onSubmit={handleVerifyOtp} className="space-y-3">
                  <p className="rounded-md border border-amber-200 bg-amber-50 p-3 text-xs text-amber-950" role="status">
                    The request is recorded, but OTP delivery is not configured in this deployment. Verification cannot continue until a code is delivered to the learner.
                  </p>
                  <div className="space-y-1">
                    <label className="text-xs font-bold text-slate-700">6-Digit Verification Code</label>
                    <Input
                      placeholder="Enter verification code"
                      value={otpCode}
                      onChange={(e) => setOtpCode(e.target.value.replace(/\D/g, '').slice(0, 6))}
                      maxLength={6}
                      className="text-center text-lg font-bold tracking-widest bg-slate-50"
                      required
                    />
                  </div>
                  <div className="flex gap-2">
                    <Button type="button" variant="outline" onClick={() => setLinkStep(1)} className="w-1/3 text-xs">
                      Back
                    </Button>
                    <Button type="submit" disabled={isLinking} className="w-2/3 bg-amber-600 hover:bg-amber-700 text-white font-bold text-xs">
                      {isLinking ? <Loader2 className="h-4 w-4 mr-2 animate-spin" /> : null}
                      Verify & Link
                    </Button>
                  </div>
                </form>
              )}
            </CardContent>
          </Card>

          <Card className="bg-white border-slate-200 shadow-sm">
            <CardHeader className="pb-3 border-b border-slate-100">
              <CardTitle className="text-sm font-bold text-[#11152B] flex items-center justify-between">
                <span>Linked Learners ({activeChildren.length})</span>
                <ShieldCheck className="h-4 w-4 text-green-600" />
              </CardTitle>
            </CardHeader>
            <CardContent className="p-3 space-y-2">
              {activeChildren.length === 0 ? (
                <p className="text-xs text-slate-500 py-4 text-center">No linked learners found.</p>
              ) : (
                activeChildren.map((child) => (
                  <button
                    type="button"
                    key={child.relationshipId}
                    onClick={() => setSelectedLearnerId(child.learnerId)}
                    className={`w-full text-left p-3 rounded-xl border-2 transition-all flex items-center gap-3 ${
                      selectedLearnerId === child.learnerId
                        ? 'border-[#44208C] bg-purple-50/60 shadow-sm'
                        : 'border-slate-200 hover:border-slate-300 bg-white'
                    }`}
                  >
                    <Avatar className="h-10 w-10 border border-slate-200">
                      <AvatarImage src={child.avatarUrl || undefined} alt={child.name} />
                      <AvatarFallback className="bg-[#44208C] text-white font-bold text-xs">
                        {getInitials(child.name)}
                      </AvatarFallback>
                    </Avatar>
                    <div className="flex-1 min-w-0">
                      <p className="font-bold text-xs text-[#11152B] truncate">{child.name}</p>
                      <p className="text-[11px] text-slate-500 truncate">{child.grade} • {child.accountNumber}</p>
                    </div>
                    <div className="text-right shrink-0">
                      <p className="text-sm font-extrabold text-[#44208C]">{formatNumber(child.overallAverage, '%')}</p>
                      <p className="text-[9px] text-slate-500">Average</p>
                    </div>
                  </button>
                ))
              )}
            </CardContent>
          </Card>
        </div>

        <div className="lg:col-span-2 space-y-6">
          {!selectedChild ? (
            <Card className="border-slate-200 shadow-sm min-h-[420px] flex items-center justify-center">
              <CardContent className="text-center max-w-md space-y-3">
                <GraduationCap className="h-12 w-12 mx-auto text-purple-300" />
                <h2 className="text-lg font-bold text-[#11152B]">Your Family Academic Workspace</h2>
                <p className="text-sm text-slate-500">Select a linked learner above to view authorised academic records.</p>
              </CardContent>
            </Card>
          ) : (
            <Card className="bg-white border-slate-200 shadow-md overflow-hidden">
              <CardHeader className="bg-[#11152B] text-white border-b-2 border-[#C9A34E]">
                <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
                  <div className="flex items-center gap-3">
                    <Avatar className="h-14 w-14 border-2 border-[#C9A34E]">
                      <AvatarImage src={selectedChild.avatarUrl || undefined} />
                      <AvatarFallback className="bg-[#44208C] text-white font-bold">
                        {getInitials(selectedChild.name)}
                      </AvatarFallback>
                    </Avatar>
                    <div>
                      <CardTitle className="text-lg font-extrabold text-white">{selectedChild.name}</CardTitle>
                      <CardDescription className="text-xs text-slate-300">
                        {selectedChild.grade} • {selectedChild.school} ({selectedChild.accountNumber})
                      </CardDescription>
                    </div>
                  </div>
                  <div className="flex items-center gap-2">
                    <Badge className="bg-green-700 text-white text-xs">
                      <ShieldCheck className="h-3 w-3 mr-1" />
                      Authorised
                    </Badge>
                    <Button
                      variant="destructive"
                      size="sm"
                      onClick={() => void handleRevokeRelationship()}
                      disabled={isRevoking}
                      className="text-xs h-8"
                    >
                      {isRevoking ? <Loader2 className="h-3 w-3 mr-1 animate-spin" /> : null}
                      Revoke Link
                    </Button>
                  </div>
                </div>
              </CardHeader>

              <CardContent className="p-6 space-y-6">
                <div className="grid grid-cols-2 sm:grid-cols-4 gap-3">
                  <div className="p-3 bg-purple-50 rounded-xl border border-purple-100">
                    <p className="text-slate-500 text-[11px]">Academic Average</p>
                    <p className="text-2xl font-extrabold text-[#44208C]">{formatNumber(selectedChild.overallAverage, '%')}</p>
                  </div>
                  <div className="p-3 bg-amber-50 rounded-xl border border-amber-200">
                    <p className="text-slate-500 text-[11px]">Study Hours (Wk)</p>
                    <p className="text-2xl font-extrabold text-amber-900">{formatNumber(selectedChild.studyHoursThisWeek)} hrs</p>
                  </div>
                  <div className="p-3 bg-blue-50 rounded-xl border border-blue-200">
                    <p className="text-slate-500 text-[11px]">AI Voice Minutes</p>
                    <p className="text-2xl font-extrabold text-blue-900">{formatNumber(selectedChild.aiVoiceMinutesUsed)} mins</p>
                  </div>
                  <div className="p-3 bg-emerald-50 rounded-xl border border-emerald-200">
                    <p className="text-slate-500 text-[11px]">Attendance</p>
                    <p className="text-2xl font-extrabold text-emerald-900">{formatNumber(selectedChild.attendancePercentage, '%')}</p>
                  </div>
                </div>

                <Tabs defaultValue="overview" className="w-full">
                  <TabsList className="grid grid-cols-3 bg-slate-100 p-1 rounded-lg">
                    <TabsTrigger value="overview" className="text-xs">Subject Breakdown</TabsTrigger>
                    <TabsTrigger value="activities" className="text-xs">Activities & Calendar</TabsTrigger>
                    <TabsTrigger value="communication" className="text-xs">School Communication</TabsTrigger>
                  </TabsList>

                  <TabsContent value="overview" className="space-y-3 pt-4">
                    <div className="p-4 bg-slate-50 rounded-xl border border-slate-200 space-y-2">
                      <h4 className="font-bold text-xs text-[#11152B] uppercase tracking-wider">CAPS / IEB Subject Performance</h4>
                      {selectedChild.subjectPerformance.map((sub) => (
                        <div key={sub.id} className="flex justify-between items-center p-3 bg-white rounded-lg border border-slate-100">
                          <div>
                            <p className="text-xs font-semibold text-slate-800">{sub.subjectName}</p>
                            <p className="text-[10px] text-slate-500">{sub.assessmentCount} assessments recorded</p>
                          </div>
                          <span className="font-bold text-sm text-[#44208C]">{formatNumber(sub.average, '%')}</span>
                        </div>
                      ))}
                    </div>
                  </TabsContent>

                  <TabsContent value="activities" className="space-y-3 pt-4">
                    <div className="p-4 bg-slate-50 rounded-xl border border-slate-200 space-y-2">
                      <h4 className="font-bold text-xs text-[#11152B]">Upcoming Assessments & Tasks</h4>
                      {selectedChild.upcomingActivities.map((act) => (
                        <div key={act.id} className="p-3 bg-white rounded-lg border border-slate-100">
                          <p className="text-xs font-bold text-slate-800">{act.title}</p>
                          <p className="text-[10px] text-slate-500">{act.activityType} • Due {formatDateTime(act.dueAt)}</p>
                        </div>
                      ))}
                    </div>
                  </TabsContent>

                  <TabsContent value="communication" className="space-y-3 pt-4">
                    <div className="p-4 bg-slate-50 rounded-xl border border-slate-200 space-y-2">
                      <h4 className="font-bold text-xs text-[#11152B]">Teacher & School Messages</h4>
                      {selectedChild.recentMessages.map((msg) => (
                        <div key={msg.id} className="p-3 bg-white rounded-lg border border-slate-100 space-y-1">
                          <div className="flex justify-between text-[11px]">
                            <span className="font-bold text-purple-900">{msg.senderName} ({msg.senderRole})</span>
                            <span className="text-slate-400">{formatDateTime(msg.sentAt)}</span>
                          </div>
                          <p className="text-xs font-semibold text-slate-800">{msg.subject}</p>
                          <p className="text-xs text-slate-600">{msg.messagePreview}</p>
                        </div>
                      ))}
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
