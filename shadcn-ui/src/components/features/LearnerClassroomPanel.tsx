import { lazy, Suspense, useCallback, useEffect, useState } from 'react';
import { CalendarDays, Video } from 'lucide-react';
import { toast } from 'sonner';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';
import { apiFetch, apiUrl } from '@/lib/api';
import { liveClassroomOrchestrator } from '@/lib/liveClassroomOrchestrator';
import type { LiveKitAdmission } from '@/lib/liveKitIntegrationService';
import { useAuth } from '@/contexts/AuthContext';

const LiveKitRoomPanel = lazy(() => import('@/components/features/LiveKitRoomPanel'));

interface LearnerInvitation {
  invitationId: string;
  subjectName: string;
  curriculum: string;
  curriculumVersion: string;
  grade: number;
  academicYear: number;
  status: string;
  expiresAtUtc: string;
}

interface EligibleClassroom {
  sessionId: string;
  title: string;
  subjectName: string;
  curriculum: string;
  curriculumVersion: string;
  grade: number;
  status: string;
  startsAtUtc: string;
  durationMinutes: number;
  admittedLearnerCount: number;
  maxLearners: number;
}

async function readList<T>(response: Response, action: string): Promise<T[]> {
  if (!response.ok) {
    throw new Error(`${action} failed (${response.status}).`);
  }
  return await response.json() as T[];
}

export default function LearnerClassroomPanel() {
  const { user } = useAuth();
  const [invitations, setInvitations] = useState<LearnerInvitation[]>([]);
  const [sessions, setSessions] = useState<EligibleClassroom[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [busyId, setBusyId] = useState<string | null>(null);
  const [admission, setAdmission] = useState<LiveKitAdmission | null>(null);

  const loadClassrooms = useCallback(async () => {
    setError(null);
    try {
      const [invitationsResponse, sessionsResponse] = await Promise.all([
        apiFetch(apiUrl('/api/v1/classroom/invitations/pending')),
        apiFetch(apiUrl('/api/v1/classroom/sessions/eligible'))
      ]);
      const loadErrors: string[] = [];
      if (invitationsResponse.ok) {
        setInvitations(await readList<LearnerInvitation>(invitationsResponse, 'Loading invitations'));
      } else {
        loadErrors.push(`invitations (${invitationsResponse.status})`);
      }
      if (sessionsResponse.ok) {
        setSessions(await readList<EligibleClassroom>(sessionsResponse, 'Loading eligible classrooms'));
      } else {
        loadErrors.push(`eligible classrooms (${sessionsResponse.status})`);
      }
      if (loadErrors.length) {
        setError(`Some classroom data is unavailable: ${loadErrors.join(', ')}.`);
      }
    } catch (loadError) {
      setError(loadError instanceof Error ? loadError.message : 'Unable to load classroom data.');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    void loadClassrooms();
  }, [loadClassrooms]);

  const respondToInvitation = async (invitationId: string, response: 'accept' | 'decline') => {
    setBusyId(invitationId);
    try {
      const result = await apiFetch(
        apiUrl(`/api/v1/classroom/invitations/${encodeURIComponent(invitationId)}/${response}`),
        { method: 'POST' }
      );
      if (!result.ok) {
        throw new Error(`Invitation ${response} failed (${result.status}).`);
      }
      toast.success(response === 'accept' ? 'Invitation accepted; the backend created the active assignment.' : 'Invitation declined.');
      await loadClassrooms();
    } catch (actionError) {
      toast.error(actionError instanceof Error ? actionError.message : `Unable to ${response} invitation.`);
    } finally {
      setBusyId(null);
    }
  };

  const joinClassroom = async (session: EligibleClassroom) => {
    setBusyId(session.sessionId);
    try {
      const grant = await liveClassroomOrchestrator.requestAdmission(session.sessionId);
      setAdmission(grant);
    } catch (admissionError) {
      toast.error(admissionError instanceof Error ? admissionError.message : 'Classroom admission was denied.');
    } finally {
      setBusyId(null);
    }
  };

  return (
    <section className="space-y-5" aria-labelledby="learner-classroom-heading">
      <div>
        <h2 id="learner-classroom-heading" className="text-xl font-bold">My classrooms</h2>
        <p className="text-sm text-muted-foreground">Invitations, enrolment, assignment, and room access are checked by the backend.</p>
      </div>
      {error && <p role="alert" className="rounded border border-amber-300 bg-amber-50 p-3 text-sm text-amber-950">{error}</p>}
      {loading && <p role="status" className="text-sm text-muted-foreground">Loading classroom data…</p>}

      <div className="grid gap-5 xl:grid-cols-2">
        <Card>
          <CardHeader>
            <CardTitle>Pending tutor invitations</CardTitle>
            <CardDescription>Accepting creates an assignment only after current official subject enrolment is revalidated.</CardDescription>
          </CardHeader>
          <CardContent className="space-y-3">
            {invitations.length === 0
              ? <p className="text-sm text-muted-foreground">{loading ? 'Loading invitations…' : 'No pending invitations.'}</p>
              : invitations.map(invitation => (
                <div key={invitation.invitationId} className="flex flex-wrap items-center justify-between gap-3 rounded border p-3">
                  <div>
                    <p className="font-medium">{invitation.subjectName} · Grade {invitation.grade}</p>
                    <p className="text-xs text-muted-foreground">{invitation.curriculum} {invitation.curriculumVersion} · expires {new Date(invitation.expiresAtUtc).toLocaleString()}</p>
                  </div>
                  <div className="flex gap-2">
                    <Button type="button" size="sm" disabled={busyId === invitation.invitationId} onClick={() => void respondToInvitation(invitation.invitationId, 'accept')}>Accept</Button>
                    <Button type="button" size="sm" variant="outline" disabled={busyId === invitation.invitationId} onClick={() => void respondToInvitation(invitation.invitationId, 'decline')}>Decline</Button>
                  </div>
                </div>
              ))}
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle className="flex items-center gap-2"><CalendarDays className="h-5 w-5" />Eligible classes</CardTitle>
            <CardDescription>Only current subject enrolments and active tutor assignments are listed.</CardDescription>
          </CardHeader>
          <CardContent className="space-y-3">
            {sessions.length === 0
              ? <p className="text-sm text-muted-foreground">{loading ? 'Loading eligible classes…' : 'No scheduled or live classes match your current enrolments and assignments.'}</p>
              : sessions.map(session => {
                const live = session.status.toUpperCase() === 'LIVE';
                return (
                  <div key={session.sessionId} className="flex flex-wrap items-center justify-between gap-3 rounded border p-3">
                    <div>
                      <p className="font-medium">{session.title}</p>
                      <p className="text-xs text-muted-foreground">{session.subjectName} · Grade {session.grade} · {session.curriculum} {session.curriculumVersion}</p>
                      <p className="text-xs text-muted-foreground">{new Date(session.startsAtUtc).toLocaleString()} · {session.admittedLearnerCount}/{session.maxLearners} admissions</p>
                    </div>
                    <Button type="button" size="sm" disabled={!live || busyId === session.sessionId} onClick={() => void joinClassroom(session)}>
                      <Video className="mr-1 h-4 w-4" />{live ? 'Join live room' : 'Not live yet'}
                    </Button>
                  </div>
                );
              })}
          </CardContent>
        </Card>
      </div>

      {admission && user?.id && (
        <Suspense fallback={<p role="status" className="text-sm text-muted-foreground">Loading secure classroom connection…</p>}>
          <LiveKitRoomPanel
            key={`${admission.sessionId}:${admission.participantIdentity}`}
            admission={admission}
            expectedIdentity={user.id}
            onLeave={() => setAdmission(null)}
          />
        </Suspense>
      )}
    </section>
  );
}
