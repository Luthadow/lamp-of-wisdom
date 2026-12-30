import { lazy, Suspense, useCallback, useEffect, useState } from 'react';
import { CalendarDays, RefreshCw, Video } from 'lucide-react';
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
  questions: Array<{
    questionId: string;
    learnerId: string;
    questionText: string;
    createdAtUtc: string;
  }>;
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
  const [lessonWorkspaces, setLessonWorkspaces] = useState<Record<string, LessonWorkspace>>({});
  const [lessonQuestions, setLessonQuestions] = useState<Record<string, string>>({});
  const [lessonQuestionRequestIds, setLessonQuestionRequestIds] = useState<Record<string, string>>({});
  const [lessonBusyId, setLessonBusyId] = useState<string | null>(null);
  const [lessonAiPrompts, setLessonAiPrompts] = useState<Record<string, string>>({});
  const [lessonAiResponses, setLessonAiResponses] = useState<Record<string, string>>({});
  const [lessonAiBusyId, setLessonAiBusyId] = useState<string | null>(null);

  const loadClassrooms = useCallback(async () => {
    setLoading(true);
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

  const loadLessonWorkspace = async (sessionId: string) => {
    setLessonBusyId(sessionId);
    try {
      const response = await apiFetch(apiUrl(`/api/v1/classroom/sessions/${encodeURIComponent(sessionId)}/lesson`));
      if (!response.ok) throw new Error(`Loading lesson preparation failed (${response.status}).`);
      const workspace = await response.json() as LessonWorkspace;
      setLessonWorkspaces(current => ({ ...current, [sessionId]: workspace }));
    } catch (lessonError) {
      toast.error(lessonError instanceof Error ? lessonError.message : 'Unable to load lesson preparation.');
    } finally {
      setLessonBusyId(null);
    }
  };

  const submitLessonQuestion = async (sessionId: string) => {
    const questionText = lessonQuestions[sessionId]?.trim();
    if (!questionText) {
      toast.error('Write a question before submitting it to your tutor.');
      return;
    }
    setLessonBusyId(sessionId);
    const questionId = lessonQuestionRequestIds[sessionId] ?? crypto.randomUUID();
    if (!lessonQuestionRequestIds[sessionId]) {
      setLessonQuestionRequestIds(current => ({ ...current, [sessionId]: questionId }));
    }
    try {
      const response = await apiFetch(apiUrl(`/api/v1/classroom/sessions/${encodeURIComponent(sessionId)}/lesson/questions`), {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ questionId, questionText })
      });
      if (!response.ok) throw new Error(`Submitting your question failed (${response.status}).`);
      const workspace = await response.json() as LessonWorkspace;
      setLessonWorkspaces(current => ({ ...current, [sessionId]: workspace }));
      setLessonQuestions(current => ({ ...current, [sessionId]: '' }));
      setLessonQuestionRequestIds(current => {
        const remaining = { ...current };
        delete remaining[sessionId];
        return remaining;
      });
      toast.success('Your question was shared with the tutor for this lesson.');
    } catch (lessonError) {
      toast.error(lessonError instanceof Error ? lessonError.message : 'Unable to submit your question.');
    } finally {
      setLessonBusyId(null);
    }
  };

  const askLessonAi = async (sessionId: string) => {
    const workspace = lessonWorkspaces[sessionId];
    const prompt = lessonAiPrompts[sessionId]?.trim();
    if (!user?.id || !workspace || !prompt) {
      toast.error('Load the lesson and enter a question for the AI assistant.');
      return;
    }
    setLessonAiBusyId(sessionId);
    try {
      const response = await apiFetch(apiUrl('/api/v1/ai/completion'), {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          learnerId: user.id,
          subjectId: workspace.subjectId,
          canonicalSubjectId: workspace.canonicalSubjectId,
          academicYear: workspace.academicYear,
          serviceName: 'LESSON_AI_ASSISTANT',
          maxTokens: 400,
          idempotencyKey: crypto.randomUUID(),
          prompt: [
            `Lesson: ${workspace.title}; ${workspace.curriculum} Grade ${workspace.grade}.`,
            `Tutor-published topic: ${workspace.lessonPlan?.topic ?? 'not supplied'}.`,
            `Tutor-published objectives: ${workspace.lessonPlan?.learningObjectives.join('; ') ?? 'not supplied'}.`,
            'Give a short, age-appropriate explanation or a hint. Do not invent official curriculum requirements or claim mastery.',
            'If this is assigned work, guide the learner to attempt it rather than giving a complete answer.',
            `Learner question: ${prompt}`
          ].join('\n')
        })
      });
      const result = await response.json() as { success?: boolean; generatedText?: string; error?: string };
      const generatedText = result.generatedText;
      if (!response.ok || !result.success || !generatedText) {
        throw new Error(result.error || `AI help failed (${response.status}).`);
      }
      setLessonAiResponses(current => ({ ...current, [sessionId]: generatedText }));
    } catch (aiError) {
      toast.error(aiError instanceof Error ? aiError.message : 'AI help is currently unavailable.');
    } finally {
      setLessonAiBusyId(null);
    }
  };

  return (
    <section className="space-y-5" aria-labelledby="learner-classroom-heading">
      <div>
        <h2 id="learner-classroom-heading" className="text-xl font-bold">My classrooms</h2>
        <p className="text-sm text-muted-foreground">Invitations, enrolment, assignment, and room access are checked by the backend.</p>
      </div>
      <Button type="button" variant="outline" size="sm" onClick={() => void loadClassrooms()} disabled={loading}>
        <RefreshCw className={`mr-2 h-4 w-4 ${loading ? 'animate-spin' : ''}`} />
        Refresh classrooms
      </Button>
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
                  <div key={session.sessionId} className="space-y-3 rounded border p-3">
                  <div className="flex flex-wrap items-center justify-between gap-3">
                    <div>
                      <p className="font-medium">{session.title}</p>
                      <p className="text-xs text-muted-foreground">{session.subjectName} · Grade {session.grade} · {session.curriculum} {session.curriculumVersion}</p>
                      <p className="text-xs text-muted-foreground">{new Date(session.startsAtUtc).toLocaleString()} · {session.admittedLearnerCount}/{session.maxLearners} admissions</p>
                    </div>
                    <Button type="button" size="sm" disabled={!live || busyId === session.sessionId} onClick={() => void joinClassroom(session)}>
                      <Video className="mr-1 h-4 w-4" />{live ? 'Join live room' : 'Not live yet'}
                    </Button>
                    <Button type="button" size="sm" variant="outline" disabled={lessonBusyId === session.sessionId} onClick={() => void loadLessonWorkspace(session.sessionId)}>
                      {lessonBusyId === session.sessionId ? 'Loading…' : lessonWorkspaces[session.sessionId] ? 'Refresh preparation' : 'Lesson preparation'}
                    </Button>
                  </div>
                  {lessonWorkspaces[session.sessionId] && (
                    <div className="rounded-md bg-muted/50 p-3 text-sm">
                      {lessonWorkspaces[session.sessionId].lessonPlan ? (
                        <>
                          <h4 className="font-semibold">
                            {lessonWorkspaces[session.sessionId].lessonPlan?.topic}
                            {lessonWorkspaces[session.sessionId].lessonPlan?.subtopic
                              ? ` · ${lessonWorkspaces[session.sessionId].lessonPlan?.subtopic}`
                              : ''}
                          </h4>
                          <p className="text-xs text-muted-foreground">
                            {session.curriculum} Grade {session.grade} · taught in {lessonWorkspaces[session.sessionId].lessonPlan?.teachingLanguage}
                          </p>
                          <h5 className="mt-3 font-medium">Learning objectives</h5>
                          <ul className="ml-5 list-disc">
                            {lessonWorkspaces[session.sessionId].lessonPlan?.learningObjectives.map((objective, index) => (
                              <li key={`${session.sessionId}-objective-${index}`}>{objective}</li>
                            ))}
                          </ul>
                          {lessonWorkspaces[session.sessionId].lessonPlan?.preparationInstructions && (
                            <>
                              <h5 className="mt-3 font-medium">Prepare before class</h5>
                              <p className="whitespace-pre-wrap">{lessonWorkspaces[session.sessionId].lessonPlan?.preparationInstructions}</p>
                            </>
                          )}
                          <div className="mt-3 grid gap-2">
                            <label className="font-medium" htmlFor={`lesson-question-${session.sessionId}`}>Ask your tutor a question</label>
                            <textarea
                              id={`lesson-question-${session.sessionId}`}
                              className="min-h-20 rounded-md border bg-background p-3"
                              value={lessonQuestions[session.sessionId] ?? ''}
                              onChange={event => {
                                setLessonQuestions(current => ({ ...current, [session.sessionId]: event.target.value }));
                                setLessonQuestionRequestIds(current => ({ ...current, [session.sessionId]: crypto.randomUUID() }));
                              }}
                              maxLength={2000}
                              placeholder="What would you like help understanding?"
                            />
                            <Button type="button" size="sm" className="w-fit" disabled={lessonBusyId === session.sessionId} onClick={() => void submitLessonQuestion(session.sessionId)}>
                              Send question to tutor
                            </Button>
                          </div>
                          <div className="mt-4 grid gap-2 border-t pt-3">
                            <label className="font-medium" htmlFor={`lesson-ai-${session.sessionId}`}>AI explanation (optional)</label>
                            <textarea
                              id={`lesson-ai-${session.sessionId}`}
                              className="min-h-20 rounded-md border bg-background p-3"
                              value={lessonAiPrompts[session.sessionId] ?? ''}
                              onChange={event => setLessonAiPrompts(current => ({ ...current, [session.sessionId]: event.target.value }))}
                              maxLength={2000}
                              placeholder="Ask for a hint or a simpler explanation."
                            />
                            <Button type="button" size="sm" variant="outline" className="w-fit" disabled={lessonAiBusyId === session.sessionId} onClick={() => void askLessonAi(session.sessionId)}>
                              {lessonAiBusyId === session.sessionId ? 'Thinking…' : 'Ask lesson AI'}
                            </Button>
                            {lessonAiResponses[session.sessionId] && (
                              <div className="rounded border bg-background p-3">
                                <p className="mb-1 text-xs font-medium text-muted-foreground">AI-assisted explanation</p>
                                <p className="whitespace-pre-wrap">{lessonAiResponses[session.sessionId]}</p>
                              </div>
                            )}
                            <p className="text-xs text-muted-foreground">AI replies are supplementary and do not replace tutor guidance or count as independent mastery.</p>
                          </div>
                          {lessonWorkspaces[session.sessionId].questions.length > 0 && (
                            <div className="mt-3">
                              <h5 className="font-medium">Your questions for this lesson</h5>
                              <ul className="mt-1 space-y-1">
                                {lessonWorkspaces[session.sessionId].questions.map(question => (
                                  <li key={question.questionId} className="rounded border bg-background p-2">{question.questionText}</li>
                                ))}
                              </ul>
                            </div>
                          )}
                        </>
                      ) : (
                        <p>The tutor has not published lesson preparation yet.</p>
                      )}
                      <p className="mt-3 text-xs text-muted-foreground">Your questions are shown only to you and the tutor assigned to this classroom.</p>
                    </div>
                  )}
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
