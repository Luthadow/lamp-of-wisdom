import { lazy, Suspense, useCallback, useEffect, useState } from 'react';
import type { FormEvent } from 'react';
import { CalendarDays, RefreshCw, Users, Video } from 'lucide-react';
import { toast } from 'sonner';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';
import { apiFetch, apiUrl } from '@/lib/api';
import { liveClassroomOrchestrator } from '@/lib/liveClassroomOrchestrator';
import type { LiveKitAdmission } from '@/lib/liveKitIntegrationService';
import { useAuth } from '@/contexts/AuthContext';

const LiveKitRoomPanel = lazy(() => import('@/components/features/LiveKitRoomPanel'));

interface ClassroomSession {
  sessionId: string;
  subjectId: string;
  subjectName: string;
  curriculum: string;
  curriculumVersion: string;
  grade: number;
  academicYear: number;
  title: string;
  status: string;
  startsAtUtc: string;
  durationMinutes: number;
  maxLearners: number;
  admittedLearnerCount: number;
}

interface TutorSubject {
  subjectId: string;
  subjectName: string;
  curriculum: string;
  curriculumVersion: string;
  grade: number;
  academicYear: number;
}

interface TutorInvitation {
  invitationId: string;
  learnerId: string;
  subjectName: string;
  grade: number;
  status: string;
  createdAtUtc: string;
}

interface TutorAssignment {
  assignmentId: string;
  learnerId: string;
  learnerName: string;
  subjectName: string;
  curriculum: string;
  grade: number;
  academicYear: number;
  status: string;
}

interface AdmissionRecord {
  participantId: string;
  userId: string;
  displayName: string;
  role: string;
  firstAdmittedAtUtc: string;
  lastTokenIssuedAtUtc: string;
  tokenIssuanceCount: number;
  revokedAtUtc: string | null;
  revocationReason: string | null;
}

interface AttendanceParticipant {
  participantId: string;
  userId: string;
  displayName: string;
  role: string;
  verifiedConnectedSeconds: number;
  verifiedConnectedMinutes: number;
  requiredTutorMinutes: number | null;
  meetsTutorAttendanceThreshold: boolean | null;
  revokedAtUtc: string | null;
}

interface AttendanceRegister {
  sessionId: string;
  sessionStatus: string;
  durationMinutes: number;
  participants: AttendanceParticipant[];
}

interface LessonQuestion {
  questionId: string;
  learnerId: string;
  questionText: string;
  createdAtUtc: string;
}

interface LessonWorkspace {
  sessionId: string;
  title: string;
  subjectId: string;
  canonicalSubjectId: string;
  curriculum: string;
  curriculumVersion: string;
  grade: number;
  academicYear: number;
  sessionStatus: string;
  startsAtUtc: string;
  durationMinutes: number;
  lessonPlan: {
    topic: string;
    subtopic: string;
    teachingLanguage: string;
    learningObjectives: string[];
    preparationInstructions: string;
    status: string;
    updatedAtUtc: string;
    publishedAtUtc: string | null;
  } | null;
  questions: LessonQuestion[];
}

interface LessonPlanDraft {
  topic: string;
  subtopic: string;
  teachingLanguage: string;
  learningObjectives: string;
  preparationInstructions: string;
}

const academicYear = new Date().getFullYear();

function localDateTimeValue(date: Date): string {
  const local = new Date(date.getTime() - date.getTimezoneOffset() * 60_000);
  return local.toISOString().slice(0, 16);
}

async function readResponse<T>(response: Response, action: string): Promise<T> {
  if (!response.ok) {
    throw new Error(`${action} failed (${response.status}).`);
  }
  return await response.json() as T;
}

export default function TutorClassroomWorkspace() {
  const { user } = useAuth();
  const [sessions, setSessions] = useState<ClassroomSession[]>([]);
  const [subjects, setSubjects] = useState<TutorSubject[]>([]);
  const [invitations, setInvitations] = useState<TutorInvitation[]>([]);
  const [assignments, setAssignments] = useState<TutorAssignment[]>([]);
  const [participants, setParticipants] = useState<Record<string, AdmissionRecord[]>>({});
  const [attendance, setAttendance] = useState<Record<string, AttendanceRegister>>({});
  const [lessonWorkspaces, setLessonWorkspaces] = useState<Record<string, LessonWorkspace>>({});
  const [lessonDrafts, setLessonDrafts] = useState<Record<string, LessonPlanDraft>>({});
  const [loading, setLoading] = useState(true);
  const [refreshing, setRefreshing] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [creating, setCreating] = useState(false);
  const [inviting, setInviting] = useState(false);
  const [busySessionId, setBusySessionId] = useState<string | null>(null);
  const [participantSessionId, setParticipantSessionId] = useState<string | null>(null);
  const [attendanceSessionId, setAttendanceSessionId] = useState<string | null>(null);
  const [lessonBusyId, setLessonBusyId] = useState<string | null>(null);
  const [revokingUserId, setRevokingUserId] = useState<string | null>(null);
  const [admission, setAdmission] = useState<LiveKitAdmission | null>(null);
  const [subjectId, setSubjectId] = useState('');
  const [title, setTitle] = useState('');
  const [startsAtLocal, setStartsAtLocal] = useState(() => localDateTimeValue(new Date(Date.now() + 60 * 60_000)));
  const [durationMinutes, setDurationMinutes] = useState(60);
  const [maxLearners, setMaxLearners] = useState(20);
  const [inviteLearnerId, setInviteLearnerId] = useState('');
  const [inviteSubjectId, setInviteSubjectId] = useState('');

  const loadWorkspace = useCallback(async () => {
    setRefreshing(true);
    setError(null);
    try {
      const [sessionsResponse, subjectsResponse, invitationsResponse, assignmentsResponse] = await Promise.all([
        apiFetch(apiUrl('/api/v1/classroom/sessions/mine')),
        apiFetch(apiUrl(`/api/v1/classroom/tutor/eligible-subjects?academicYear=${academicYear}`)),
        apiFetch(apiUrl('/api/v1/classroom/invitations/mine')),
        apiFetch(apiUrl('/api/v1/classroom/assignments/mine'))
      ]);

      const failures: string[] = [];
      if (sessionsResponse.ok) setSessions(await readResponse<ClassroomSession[]>(sessionsResponse, 'Loading sessions'));
      else failures.push(`sessions (${sessionsResponse.status})`);
      if (subjectsResponse.ok) {
        const loadedSubjects = await readResponse<TutorSubject[]>(subjectsResponse, 'Loading eligible subjects');
        setSubjects(loadedSubjects);
        setSubjectId(current => current || loadedSubjects[0]?.subjectId || '');
        setInviteSubjectId(current => current || loadedSubjects[0]?.subjectId || '');
      } else failures.push(`eligible subjects (${subjectsResponse.status})`);
      if (invitationsResponse.ok) setInvitations(await readResponse<TutorInvitation[]>(invitationsResponse, 'Loading invitations'));
      else failures.push(`invitations (${invitationsResponse.status})`);
      if (assignmentsResponse.ok) setAssignments(await readResponse<TutorAssignment[]>(assignmentsResponse, 'Loading assigned learners'));
      else failures.push(`assignments (${assignmentsResponse.status})`);

      if (failures.length) {
        setError(`Some classroom data is unavailable: ${failures.join(', ')}.`);
      }
    } catch (loadError) {
      const message = loadError instanceof Error ? loadError.message : 'Unable to load classroom data.';
      setError(message);
    } finally {
      setLoading(false);
      setRefreshing(false);
    }
  }, []);

  useEffect(() => {
    void loadWorkspace();
  }, [loadWorkspace]);

  const createSession = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    if (!subjectId || !title.trim() || !startsAtLocal) {
      toast.error('Select an eligible subject, enter a title, and choose a scheduled time.');
      return;
    }

    const startsAtUtc = new Date(startsAtLocal);
    if (!Number.isFinite(startsAtUtc.getTime()) || startsAtUtc.getTime() <= Date.now()) {
      toast.error('Choose a valid future start time.');
      return;
    }

    setCreating(true);
    try {
      const response = await apiFetch(apiUrl('/api/v1/classroom/sessions'), {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          title: title.trim(),
          subjectId,
          academicYear,
          startsAtUtc: startsAtUtc.toISOString(),
          durationMinutes,
          maxLearners
        })
      });
      const created = await readResponse<ClassroomSession>(response, 'Creating classroom');
      setTitle('');
      toast.success(`Scheduled "${created.title}".`);
      await loadWorkspace();
    } catch (createError) {
      toast.error(createError instanceof Error ? createError.message : 'Unable to create classroom.');
    } finally {
      setCreating(false);
    }
  };

  const inviteLearner = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    if (!inviteLearnerId.trim() || !inviteSubjectId) {
      toast.error('Enter a learner account ID and select an eligible subject.');
      return;
    }
    setInviting(true);
    try {
      const response = await apiFetch(apiUrl('/api/v1/classroom/invitations'), {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          learnerId: inviteLearnerId.trim(),
          subjectId: inviteSubjectId,
          academicYear
        })
      });
      await readResponse<TutorInvitation>(response, 'Creating learner invitation');
      setInviteLearnerId('');
      toast.success('Invitation created after backend enrolment and tutor-eligibility checks.');
      await loadWorkspace();
    } catch (inviteError) {
      toast.error(inviteError instanceof Error ? inviteError.message : 'Unable to create learner invitation.');
    } finally {
      setInviting(false);
    }
  };

  const transitionSession = async (session: ClassroomSession, action: 'start' | 'end' | 'cancel') => {
    setBusySessionId(session.sessionId);
    try {
      const updated = action === 'start'
        ? await liveClassroomOrchestrator.startSession(session.sessionId)
        : action === 'end'
          ? await liveClassroomOrchestrator.endSession(session.sessionId)
          : await liveClassroomOrchestrator.cancelSession(session.sessionId);
      toast.success(`Classroom status is now ${updated.status}.`);
      await loadWorkspace();
    } catch (actionError) {
      toast.error(actionError instanceof Error ? actionError.message : `Unable to ${action} classroom.`);
      await loadWorkspace();
    } finally {
      setBusySessionId(null);
    }
  };

  const joinSession = async (session: ClassroomSession) => {
    setBusySessionId(session.sessionId);
    try {
      const tokenGrant = await liveClassroomOrchestrator.requestAdmission(session.sessionId);
      setAdmission(tokenGrant);
    } catch (joinError) {
      toast.error(joinError instanceof Error ? joinError.message : 'Classroom admission was denied.');
    } finally {
      setBusySessionId(null);
    }
  };

  const loadParticipants = async (sessionId: string) => {
    setParticipantSessionId(sessionId);
    try {
      const response = await apiFetch(apiUrl(`/api/v1/classroom/sessions/${encodeURIComponent(sessionId)}/participants`));
      const records = await readResponse<AdmissionRecord[]>(response, 'Loading admission records');
      setParticipants(current => ({ ...current, [sessionId]: records }));
    } catch (participantError) {
      toast.error(participantError instanceof Error ? participantError.message : 'Unable to load admission records.');
    } finally {
      setParticipantSessionId(null);
    }
  };

  const loadAttendance = async (sessionId: string) => {
    setAttendanceSessionId(sessionId);
    try {
      const response = await apiFetch(apiUrl(`/api/v1/classroom/sessions/${encodeURIComponent(sessionId)}/attendance`));
      const register = await readResponse<AttendanceRegister>(response, 'Loading verified attendance');
      setAttendance(current => ({ ...current, [sessionId]: register }));
    } catch (attendanceError) {
      toast.error(attendanceError instanceof Error ? attendanceError.message : 'Unable to load verified attendance.');
    } finally {
      setAttendanceSessionId(null);
    }
  };

  const loadLessonWorkspace = async (sessionId: string) => {
    setLessonBusyId(sessionId);
    try {
      const response = await apiFetch(apiUrl(`/api/v1/classroom/sessions/${encodeURIComponent(sessionId)}/lesson`));
      const workspace = await readResponse<LessonWorkspace>(response, 'Loading lesson workspace');
      setLessonWorkspaces(current => ({ ...current, [sessionId]: workspace }));
      setLessonDrafts(current => ({
        ...current,
        [sessionId]: workspace.lessonPlan
          ? {
            topic: workspace.lessonPlan.topic,
            subtopic: workspace.lessonPlan.subtopic,
            teachingLanguage: workspace.lessonPlan.teachingLanguage,
            learningObjectives: workspace.lessonPlan.learningObjectives.join('\n'),
            preparationInstructions: workspace.lessonPlan.preparationInstructions
          }
          : current[sessionId] ?? {
            topic: '',
            subtopic: '',
            teachingLanguage: 'English',
            learningObjectives: '',
            preparationInstructions: ''
          }
      }));
    } catch (lessonError) {
      toast.error(lessonError instanceof Error ? lessonError.message : 'Unable to load lesson workspace.');
    } finally {
      setLessonBusyId(null);
    }
  };

  const saveLessonPlan = async (sessionId: string) => {
    const draft = lessonDrafts[sessionId];
    if (!draft) return;
    setLessonBusyId(sessionId);
    try {
      const response = await apiFetch(apiUrl(`/api/v1/classroom/sessions/${encodeURIComponent(sessionId)}/lesson/plan`), {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          topic: draft.topic,
          subtopic: draft.subtopic,
          teachingLanguage: draft.teachingLanguage,
          learningObjectives: draft.learningObjectives.split('\n').map(item => item.trim()).filter(Boolean),
          preparationInstructions: draft.preparationInstructions
        })
      });
      const workspace = await readResponse<LessonWorkspace>(response, 'Saving lesson plan');
      setLessonWorkspaces(current => ({ ...current, [sessionId]: workspace }));
      toast.success('Draft saved. Learners will not see it until you publish.');
    } catch (lessonError) {
      toast.error(lessonError instanceof Error ? lessonError.message : 'Unable to save lesson plan.');
    } finally {
      setLessonBusyId(null);
    }
  };

  const publishLessonPlan = async (sessionId: string) => {
    setLessonBusyId(sessionId);
    try {
      const response = await apiFetch(apiUrl(`/api/v1/classroom/sessions/${encodeURIComponent(sessionId)}/lesson/publish`), {
        method: 'POST'
      });
      const workspace = await readResponse<LessonWorkspace>(response, 'Publishing lesson plan');
      setLessonWorkspaces(current => ({ ...current, [sessionId]: workspace }));
      toast.success('Lesson plan published to assigned learners.');
    } catch (lessonError) {
      toast.error(lessonError instanceof Error ? lessonError.message : 'Unable to publish lesson plan.');
    } finally {
      setLessonBusyId(null);
    }
  };

  const revokeParticipant = async (sessionId: string, learnerId: string) => {
    setRevokingUserId(learnerId);
    try {
      const response = await apiFetch(apiUrl(
        `/api/v1/classroom/sessions/${encodeURIComponent(sessionId)}/participants/${encodeURIComponent(learnerId)}/revoke`
      ), { method: 'POST' });
      await readResponse<AdmissionRecord>(response, 'Revoking classroom admission');
      toast.success('Admission revoked. Existing LiveKit access was removed or queued for retry.');
      await Promise.all([loadParticipants(sessionId), loadAttendance(sessionId)]);
    } catch (revokeError) {
      toast.error(revokeError instanceof Error ? revokeError.message : 'Unable to revoke classroom admission.');
      await Promise.all([
        loadWorkspace(),
        loadParticipants(sessionId),
        loadAttendance(sessionId)
      ]);
    } finally {
      setRevokingUserId(null);
    }
  };

  return (
    <div className="space-y-6">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div>
          <h2 className="text-xl font-bold">Persisted classroom workspace</h2>
          <p className="text-sm text-muted-foreground">Subject choices, authorization, and lifecycle are resolved by the backend.</p>
        </div>
        <Button type="button" variant="outline" onClick={() => void loadWorkspace()} disabled={refreshing}>
          <RefreshCw className={`mr-2 h-4 w-4 ${refreshing ? 'animate-spin' : ''}`} />
          Refresh
        </Button>
      </div>

      {error && <p role="alert" className="rounded border border-amber-300 bg-amber-50 p-3 text-sm text-amber-950">{error}</p>}
      {loading && <p role="status" className="text-sm text-muted-foreground">Loading persisted classroom data…</p>}

      <div className="grid gap-6 xl:grid-cols-2">
        <Card>
          <CardHeader>
            <CardTitle>Create classroom</CardTitle>
            <CardDescription>The backend validates your approved subject and curriculum before saving the session.</CardDescription>
          </CardHeader>
          <CardContent>
            {subjects.length === 0 ? (
              <p role="status" className="text-sm text-muted-foreground">
                No currently approved subject and grade combinations are available for this tutor account.
              </p>
            ) : (
              <form className="grid gap-3 sm:grid-cols-2" onSubmit={createSession}>
                <label className="grid gap-1 text-sm sm:col-span-2">
                  Eligible subject and grade
                  <select className="h-10 rounded-md border bg-background px-3" value={subjectId} onChange={event => setSubjectId(event.target.value)} required>
                    {subjects.map(subject => (
                      <option key={subject.subjectId} value={subject.subjectId}>
                        {subject.subjectName} · Grade {subject.grade} · {subject.curriculum} ({subject.curriculumVersion})
                      </option>
                    ))}
                  </select>
                </label>
                <label className="grid gap-1 text-sm sm:col-span-2">
                  Classroom title
                  <input className="h-10 rounded-md border bg-background px-3" value={title} onChange={event => setTitle(event.target.value)} minLength={3} maxLength={180} required />
                </label>
                <label className="grid gap-1 text-sm">
                  Scheduled start (your local time)
                  <input className="h-10 rounded-md border bg-background px-3" type="datetime-local" value={startsAtLocal} onChange={event => setStartsAtLocal(event.target.value)} required />
                </label>
                <label className="grid gap-1 text-sm">
                  Duration (minutes)
                  <input className="h-10 rounded-md border bg-background px-3" type="number" min={15} max={180} value={durationMinutes} onChange={event => setDurationMinutes(Number(event.target.value))} required />
                </label>
                <label className="grid gap-1 text-sm">
                  Learner capacity
                  <input className="h-10 rounded-md border bg-background px-3" type="number" min={1} max={400} value={maxLearners} onChange={event => setMaxLearners(Number(event.target.value))} required />
                </label>
                <div className="flex items-end">
                  <Button className="w-full" type="submit" disabled={creating || loading}>
                    {creating ? 'Saving…' : 'Save scheduled classroom'}
                  </Button>
                </div>
              </form>
            )}
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle>Invite an enrolled learner</CardTitle>
            <CardDescription>Invitation and official subject enrolment are revalidated on the server.</CardDescription>
          </CardHeader>
          <CardContent>
            <form className="grid gap-3" onSubmit={inviteLearner}>
              <label className="grid gap-1 text-sm">
                Learner account ID
                <input className="h-10 rounded-md border bg-background px-3" value={inviteLearnerId} onChange={event => setInviteLearnerId(event.target.value)} maxLength={450} required />
              </label>
              <label className="grid gap-1 text-sm">
                Eligible subject
                <select className="h-10 rounded-md border bg-background px-3" value={inviteSubjectId} onChange={event => setInviteSubjectId(event.target.value)} required>
                  {subjects.map(subject => (
                    <option key={subject.subjectId} value={subject.subjectId}>
                      {subject.subjectName} · Grade {subject.grade} · {subject.curriculum}
                    </option>
                  ))}
                </select>
              </label>
              <Button type="submit" disabled={inviting || loading || subjects.length === 0}>
                {inviting ? 'Sending…' : 'Send invitation'}
              </Button>
            </form>
          </CardContent>
        </Card>
      </div>

      <Card>
        <CardHeader>
          <CardTitle className="flex items-center gap-2"><CalendarDays className="h-5 w-5" />My live classes and history</CardTitle>
          <CardDescription>These rows come from persisted classroom sessions; no demo schedule or participant count is used.</CardDescription>
        </CardHeader>
        <CardContent className="space-y-4">
          {sessions.length === 0
            ? <p className="text-sm text-muted-foreground">{loading ? 'Loading sessions…' : 'No persisted classrooms are available.'}</p>
            : sessions.map(session => {
              const status = session.status.toUpperCase();
              return (
                <div key={session.sessionId} className="rounded-lg border p-4">
                  <div className="flex flex-wrap items-start justify-between gap-3">
                    <div>
                      <h3 className="font-semibold">{session.title}</h3>
                      <p className="text-sm text-muted-foreground">
                        {session.subjectName} · Grade {session.grade} · {session.curriculum} {session.curriculumVersion}
                      </p>
                      <p className="mt-1 text-xs text-muted-foreground">
                        {new Date(session.startsAtUtc).toLocaleString()} · {session.durationMinutes} min · capacity {session.maxLearners}
                      </p>
                      <p className="mt-1 text-xs text-muted-foreground">Persisted status: {status}</p>
                    </div>
                    <div className="flex flex-wrap gap-2">
                      {status === 'SCHEDULED' && (
                        <>
                          <Button type="button" size="sm" disabled={busySessionId === session.sessionId} onClick={() => void transitionSession(session, 'start')}>Start</Button>
                          <Button type="button" size="sm" variant="outline" disabled={busySessionId === session.sessionId} onClick={() => void transitionSession(session, 'cancel')}>Cancel</Button>
                        </>
                      )}
                      {status === 'LIVE' && (
                        <>
                          <Button type="button" size="sm" disabled={busySessionId === session.sessionId} onClick={() => void joinSession(session)}>
                            <Video className="mr-1 h-4 w-4" />Join room
                          </Button>
                          <Button type="button" size="sm" variant="outline" disabled={busySessionId === session.sessionId} onClick={() => void transitionSession(session, 'end')}>End</Button>
                        </>
                      )}
                      <Button type="button" size="sm" variant="outline" disabled={participantSessionId === session.sessionId} onClick={() => void loadParticipants(session.sessionId)}>
                        <Users className="mr-1 h-4 w-4" />Admission records
                      </Button>
                      <Button type="button" size="sm" variant="outline" disabled={attendanceSessionId === session.sessionId} onClick={() => void loadAttendance(session.sessionId)}>
                        {attendanceSessionId === session.sessionId ? 'Loading attendance…' : 'Attendance register'}
                      </Button>
                    </div>
                  </div>
                  {participants[session.sessionId] && (
                    <div className="mt-3 rounded bg-muted p-3 text-sm">
                      <strong>Admission grants issued — not an attendance register.</strong>
                      {participants[session.sessionId].length === 0
                        ? <p className="mt-1 text-muted-foreground">No admission records.</p>
                        : <ul className="mt-1 list-inside list-disc">{participants[session.sessionId].map(person => (
                          <li key={person.participantId} className="py-1">
                            {person.displayName} ({person.role}) · {person.tokenIssuanceCount} token issue(s)
                            {person.revokedAtUtc ? ` · Revoked ${new Date(person.revokedAtUtc).toLocaleString()}` : ''}
                            {status === 'LIVE' && person.role === 'LEARNER' && !person.revokedAtUtc && (
                              <Button
                                type="button"
                                size="sm"
                                variant="ghost"
                                className="ml-2 h-7"
                                disabled={revokingUserId === person.userId}
                                onClick={() => void revokeParticipant(session.sessionId, person.userId)}
                              >
                                {revokingUserId === person.userId ? 'Revoking…' : 'Revoke admission'}
                              </Button>
                            )}
                          </li>
                        ))}</ul>}
                    </div>
                  )}
                  {attendance[session.sessionId] && (
                    <div className="mt-3 rounded border p-3 text-sm">
                      <strong>Verified LiveKit attendance</strong>
                      {attendance[session.sessionId].participants.length === 0
                        ? <p className="mt-1 text-muted-foreground">No persisted admission records to reconcile.</p>
                        : <ul className="mt-1 space-y-1">
                          {attendance[session.sessionId].participants.map(person => (
                            <li key={person.participantId}>
                              {person.displayName} ({person.role}): {person.verifiedConnectedMinutes} verified minute(s)
                              {person.requiredTutorMinutes !== null
                                ? ` · ${person.meetsTutorAttendanceThreshold ? 'meets' : 'does not meet'} the ${person.requiredTutorMinutes}-minute tutor threshold`
                                : person.role === 'TUTOR' ? ' · no attendance threshold configured for this duration' : ''}
                            </li>
                          ))}
                        </ul>}
                      <p className="mt-2 text-xs text-muted-foreground">
                        Only signed server join/leave events count. Admission grants and browser activity are not attendance or compensation records.
                      </p>
                    </div>
                  )}
                  <div className="mt-4 border-t pt-4">
                    <div className="flex flex-wrap items-center justify-between gap-2">
                      <div>
                        <h4 className="font-medium">Shared lesson preparation</h4>
                        <p className="text-xs text-muted-foreground">
                          Plan topics and objectives here; learners can view the same published plan and submit their own questions.
                        </p>
                      </div>
                      <Button type="button" size="sm" variant="outline" disabled={lessonBusyId === session.sessionId} onClick={() => void loadLessonWorkspace(session.sessionId)}>
                        {lessonBusyId === session.sessionId ? 'Loading…' : lessonWorkspaces[session.sessionId] ? 'Reload lesson' : 'Open lesson plan'}
                      </Button>
                    </div>
                    {lessonWorkspaces[session.sessionId] && lessonDrafts[session.sessionId] && (() => {
                      const workspace = lessonWorkspaces[session.sessionId];
                      const draft = lessonDrafts[session.sessionId];
                      const published = workspace.lessonPlan?.status === 'PUBLISHED';
                      const setDraftField = (field: keyof LessonPlanDraft, value: string) => {
                        setLessonDrafts(current => ({
                          ...current,
                          [session.sessionId]: { ...current[session.sessionId], [field]: value }
                        }));
                      };
                      return (
                        <div className="mt-3 space-y-3 rounded-md bg-muted/40 p-3">
                          {published && <p className="text-sm font-medium text-green-700">Published to assigned learners</p>}
                          {published && workspace.lessonPlan && (
                            <div className="rounded border bg-background p-3 text-sm">
                              <p className="font-medium">
                                {workspace.lessonPlan.topic}
                                {workspace.lessonPlan.subtopic ? ` · ${workspace.lessonPlan.subtopic}` : ''}
                              </p>
                              <p className="text-xs text-muted-foreground">Teaching language: {workspace.lessonPlan.teachingLanguage}</p>
                              <ul className="ml-5 mt-2 list-disc">
                                {workspace.lessonPlan.learningObjectives.map((objective, index) => (
                                  <li key={`${session.sessionId}-published-objective-${index}`}>{objective}</li>
                                ))}
                              </ul>
                              {workspace.lessonPlan.preparationInstructions && (
                                <p className="mt-2 whitespace-pre-wrap">{workspace.lessonPlan.preparationInstructions}</p>
                              )}
                            </div>
                          )}
                          {!published && (
                            <>
                              <label className="grid gap-1 text-sm">
                                Topic
                                <input className="h-9 rounded-md border bg-background px-3" value={draft.topic} onChange={event => setDraftField('topic', event.target.value)} maxLength={180} />
                              </label>
                              <label className="grid gap-1 text-sm">
                                Lesson or subtopic
                                <input className="h-9 rounded-md border bg-background px-3" value={draft.subtopic} onChange={event => setDraftField('subtopic', event.target.value)} maxLength={180} />
                              </label>
                              <label className="grid gap-1 text-sm">
                                Teaching language
                                <input className="h-9 rounded-md border bg-background px-3" value={draft.teachingLanguage} onChange={event => setDraftField('teachingLanguage', event.target.value)} maxLength={80} />
                              </label>
                              <label className="grid gap-1 text-sm">
                                Learning objectives (one per line; tutor-authored)
                                <textarea className="min-h-24 rounded-md border bg-background p-3" value={draft.learningObjectives} onChange={event => setDraftField('learningObjectives', event.target.value)} />
                              </label>
                              <label className="grid gap-1 text-sm">
                                Learner preparation instructions
                                <textarea className="min-h-20 rounded-md border bg-background p-3" value={draft.preparationInstructions} onChange={event => setDraftField('preparationInstructions', event.target.value)} maxLength={4000} />
                              </label>
                              <div className="flex flex-wrap gap-2">
                                <Button type="button" size="sm" variant="outline" disabled={lessonBusyId === session.sessionId} onClick={() => void saveLessonPlan(session.sessionId)}>Save draft</Button>
                                <Button type="button" size="sm" disabled={lessonBusyId === session.sessionId || !workspace.lessonPlan} onClick={() => void publishLessonPlan(session.sessionId)}>Publish to learners</Button>
                              </div>
                            </>
                          )}
                          {workspace.questions.length > 0 && (
                            <div>
                              <h5 className="text-sm font-medium">Learner questions</h5>
                              <ul className="mt-1 space-y-2 text-sm">
                                {workspace.questions.map(question => (
                                  <li key={question.questionId} className="rounded border bg-background p-2">
                                    <p>{question.questionText}</p>
                                    <p className="mt-1 text-xs text-muted-foreground">Submitted {new Date(question.createdAtUtc).toLocaleString()}</p>
                                  </li>
                                ))}
                              </ul>
                            </div>
                          )}
                          <p className="text-xs text-muted-foreground">
                            Curriculum map recommendations and licensed library resources are not shown unless authoritative records and access rights are available.
                          </p>
                        </div>
                      );
                    })()}
                  </div>
                </div>
              );
            })}
        </CardContent>
      </Card>

      <div className="grid gap-6 xl:grid-cols-3">
        <Card>
          <CardHeader><CardTitle>Invitations</CardTitle></CardHeader>
          <CardContent>
            {invitations.length === 0
              ? <p className="text-sm text-muted-foreground">No persisted invitations.</p>
              : <ul className="space-y-2 text-sm">{invitations.map(invitation => (
                <li key={invitation.invitationId} className="rounded border p-2">
                  Learner {invitation.learnerId} · {invitation.subjectName}, Grade {invitation.grade} · {invitation.status}
                </li>
              ))}</ul>}
          </CardContent>
        </Card>
        <Card>
          <CardHeader><CardTitle>Assigned learners</CardTitle></CardHeader>
          <CardContent>
            {assignments.length === 0
              ? <p className="text-sm text-muted-foreground">No persisted tutor–learner assignments.</p>
              : <ul className="space-y-2 text-sm">{assignments.map(assignment => (
                <li key={assignment.assignmentId} className="rounded border p-2">
                  {assignment.learnerName} · {assignment.subjectName}, Grade {assignment.grade} · {assignment.status}
                </li>
              ))}</ul>}
          </CardContent>
        </Card>
        <Card>
          <CardHeader><CardTitle>Attendance and diagnostics</CardTitle></CardHeader>
          <CardContent className="space-y-2 text-sm">
            <p>Attendance uses signed LiveKit server events and is shown per session.</p>
            <p>For standard 60-minute sessions, the tutor threshold is 30 verified connected minutes. Other durations show evidence without a threshold.</p>
            <p>Last API load: {error ? 'one or more endpoints unavailable' : 'completed'}</p>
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
    </div>
  );
}
