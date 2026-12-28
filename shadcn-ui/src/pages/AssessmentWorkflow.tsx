import { useEffect, useMemo, useState } from 'react';
import { Alert, AlertDescription, AlertTitle } from '@/components/ui/alert';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';
import { Checkbox } from '@/components/ui/checkbox';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { useAuth } from '@/contexts/AuthContext';
import { useLearnerOfficialSubjects } from '@/hooks/useLearnerOfficialSubjects';
import { apiFetch, apiUrl } from '@/lib/api';

type AssessmentQuestion = {
  questionId: string;
  outcomeId: string;
  questionType: string;
  prompt: string;
  stimulus: string;
  options: string[];
  marks: number;
  rubric: Array<{ criterionId: string; description: string; marks: number }> | null;
};

type AssessmentPaper = {
  paperId: string;
  institutionId: string;
  subjectId: string;
  learningMapId: string;
  curriculumVersion: string;
  academicYear: number;
  title: string;
  status: string;
  totalMarks: number;
  durationMinutes: number;
  assessmentType: string;
  questions: AssessmentQuestion[];
  createdByUserId: string;
  createdAtUtc: string;
  publishedAtUtc: string | null;
};

type InstitutionOption = { institutionId: string; name: string };
type OutcomeOption = { outcomeId: string; outcomeCode: string; description: string };
type MapOption = {
  learningMapId: string;
  subjectId: string;
  subjectName: string;
  grade: number;
  curriculumVersion: string;
  title: string;
  sourceDocument: string;
  outcomes: OutcomeOption[];
};
type Attempt = {
  attemptId: string;
  paperId: string;
  status: string;
  score: number | null;
  totalMarks: number;
  startedAtUtc: string;
  submittedAtUtc: string | null;
};
type AttemptDetails = {
  attempt: Attempt;
  answers: Record<string, string>;
  marking: Array<{
    questionId: string;
    learnerAnswer: string;
    isCorrect: boolean | null;
    marksAwarded: number;
    marksAvailable: number;
    markingStatus: string;
    feedback: string;
    rubricScores: Array<{ criterionId: string; marksAwarded: number; feedback: string }> | null;
  }>;
};
type AttemptReview = {
  learnerId: string;
  details: AttemptDetails;
  aiProposals: Array<{
    questionId: string;
    provider: string;
    model: string;
    generatedAtUtc: string;
    confidence: number;
    rationale: string;
    proposedMarks: number;
    criteria: Array<{ criterionId: string; marksAwarded: number; feedback: string }>;
  }> | null;
};

async function requestJson<T>(path: string, init?: RequestInit): Promise<T> {
  const response = await apiFetch(apiUrl(path), init);
  if (!response.ok) {
    const body = await response.json().catch(() => null) as { message?: string } | null;
    throw new Error(body?.message ?? `Assessment request failed (${response.status}).`);
  }
  return await response.json() as T;
}

function jsonBody(value: unknown): RequestInit {
  return {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(value)
  };
}

export default function AssessmentWorkflow() {
  const { user } = useAuth();
  const role = user?.role?.toLowerCase();
  const isEducator = role === 'teacher' || role === 'principal' || role === 'school_administrator';
  return isEducator ? <EducatorAssessmentPanel /> : <LearnerAssessmentPanel />;
}

function EducatorAssessmentPanel() {
  const { user } = useAuth();
  const [institutions, setInstitutions] = useState<InstitutionOption[]>([]);
  const [institutionId, setInstitutionId] = useState('');
  const [maps, setMaps] = useState<MapOption[]>([]);
  const [selectedMapId, setSelectedMapId] = useState('');
  const [selectedOutcomeIds, setSelectedOutcomeIds] = useState<string[]>([]);
  const [queue, setQueue] = useState<AssessmentPaper[]>([]);
  const [title, setTitle] = useState('');
  const [marks, setMarks] = useState(30);
  const [duration, setDuration] = useState(60);
  const [assessmentType, setAssessmentType] = useState('PRACTICE');
  const [memoMinimumScore, setMemoMinimumScore] = useState('60');
  const [memoDelayMinutes, setMemoDelayMinutes] = useState(0);
  const [moderationNotes, setModerationNotes] = useState('');
  const [reviewPaperId, setReviewPaperId] = useState('');
  const [reviewAttempts, setReviewAttempts] = useState<AttemptReview[]>([]);
  const [rubricScores, setRubricScores] = useState<Record<string, Record<string, Record<string, number>>>>({});
  const [reviewFeedback, setReviewFeedback] = useState<Record<string, Record<string, string>>>({});
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const academicYear = new Date().getFullYear();

  const selectedMap = maps.find(map => map.learningMapId === selectedMapId) ?? null;
  const reviewPaper = queue.find(paper => paper.paperId === reviewPaperId) ?? null;

  async function loadQueue() {
    setQueue(await requestJson<AssessmentPaper[]>('/api/v1/academic/paper/moderation/queue'));
  }

  useEffect(() => {
    let active = true;
    Promise.all([
      requestJson<InstitutionOption[]>('/api/v1/academic/paper/institutions'),
      requestJson<AssessmentPaper[]>('/api/v1/academic/paper/moderation/queue')
    ])
      .then(([availableInstitutions, papers]) => {
        if (!active) return;
        setInstitutions(availableInstitutions);
        setInstitutionId(availableInstitutions[0]?.institutionId ?? '');
        setQueue(papers);
      })
      .catch(cause => {
        if (active) setError(cause instanceof Error ? cause.message : 'Could not load assessment workflow.');
      });
    return () => { active = false; };
  }, []);

  useEffect(() => {
    if (!institutionId) {
      setMaps([]);
      setSelectedMapId('');
      setSelectedOutcomeIds([]);
      return;
    }
    let active = true;
    const query = new URLSearchParams({ institutionId, academicYear: String(academicYear) });
    requestJson<MapOption[]>(`/api/v1/academic/paper/maps?${query}`)
      .then(result => {
        if (!active) return;
        setMaps(result);
        setSelectedMapId('');
        setSelectedOutcomeIds([]);
      })
      .catch(cause => {
        if (active) setError(cause instanceof Error ? cause.message : 'Could not load approved learning maps.');
      });
    return () => { active = false; };
  }, [academicYear, institutionId]);

  async function generatePaper() {
    if (!selectedMap || !institutionId) return;
    setBusy(true);
    setError(null);
    try {
      await requestJson<AssessmentPaper>('/api/v1/academic/paper/generate', jsonBody({
        institutionId,
        subjectId: selectedMap.subjectId,
        learningMapId: selectedMap.learningMapId,
        outcomeIds: selectedOutcomeIds,
        academicYear,
        title,
        durationMinutes: duration,
        totalMarks: marks,
        difficulty: 'standard',
        assessmentType,
        memorandumMinimumScorePercentage: memoMinimumScore === '' ? null : Number(memoMinimumScore),
        memorandumReleaseDelayMinutes: memoDelayMinutes
      }));
      setTitle('');
      await loadQueue();
    } catch (cause) {
      setError(cause instanceof Error ? cause.message : 'Paper generation failed.');
    } finally {
      setBusy(false);
    }
  }

  async function moderate(paper: AssessmentPaper, action: 'approve' | 'publish') {
    setBusy(true);
    setError(null);
    try {
      await requestJson<AssessmentPaper>(`/api/v1/academic/paper/${action}`, jsonBody({
        paperId: paper.paperId,
        notes: moderationNotes
      }));
      setModerationNotes('');
      await loadQueue();
    } catch (cause) {
      setError(cause instanceof Error ? cause.message : `Could not ${action} this paper.`);
    } finally {
      setBusy(false);
    }
  }

  async function loadReviewAttempts(paper: AssessmentPaper) {
    setBusy(true);
    setError(null);
    try {
      const attempts = await requestJson<AttemptReview[]>(`/api/v1/academic/paper/${paper.paperId}/attempts`);
      setReviewPaperId(paper.paperId);
      setReviewAttempts(attempts);
    } catch (cause) {
      setError(cause instanceof Error ? cause.message : 'Could not load learner attempts.');
    } finally {
      setBusy(false);
    }
  }

  async function suggestMarking(attempt: AttemptReview, questionId: string, paper: AssessmentPaper) {
    setBusy(true);
    setError(null);
    try {
      await requestJson(`/api/v1/academic/paper/attempts/${attempt.details.attempt.attemptId}/questions/${encodeURIComponent(questionId)}/suggest-marking`, {
        method: 'POST'
      });
      await loadReviewAttempts(paper);
    } catch (cause) {
      setError(cause instanceof Error ? cause.message : 'Could not generate an AI marking proposal.');
    } finally {
      setBusy(false);
    }
  }

  function applyAiProposalToDraft(attempt: AttemptReview, proposal: NonNullable<AttemptReview['aiProposals']>[number]) {
    const attemptId = attempt.details.attempt.attemptId;
    setRubricScores(current => ({
      ...current,
      [attemptId]: {
        ...current[attemptId],
        [proposal.questionId]: Object.fromEntries(proposal.criteria.map(item => [item.criterionId, item.marksAwarded]))
      }
    }));
  }

  async function submitReview(attempt: AttemptReview, paper: AssessmentPaper) {
    setBusy(true);
    setError(null);
    try {
      const pending = attempt.details.marking.filter(item => item.markingStatus === 'PENDING_EDUCATOR_REVIEW');
      await requestJson<Attempt>(`/api/v1/academic/paper/attempts/${attempt.details.attempt.attemptId}/review`, jsonBody({
        questions: pending.map(result => {
          const question = paper.questions.find(item => item.questionId === result.questionId);
          return {
            questionId: result.questionId,
            feedback: reviewFeedback[attempt.details.attempt.attemptId]?.[result.questionId] ?? '',
            criteria: (question?.rubric ?? []).map(criterion => ({
              criterionId: criterion.criterionId,
              marksAwarded: rubricScores[attempt.details.attempt.attemptId]?.[result.questionId]?.[criterion.criterionId] ?? 0,
              feedback: ''
            }))
          };
        })
      }));
      await loadReviewAttempts(paper);
    } catch (cause) {
      setError(cause instanceof Error ? cause.message : 'Could not save educator marking.');
    } finally {
      setBusy(false);
    }
  }

  function toggleOutcome(outcomeId: string, checked: boolean) {
    setSelectedOutcomeIds(current => checked
      ? [...new Set([...current, outcomeId])]
      : current.filter(id => id !== outcomeId));
  }

  return (
    <main className="mx-auto max-w-5xl space-y-6 p-4 sm:p-6">
      <header>
        <p className="text-sm font-medium text-primary">CAPS assessments</p>
        <h1 className="text-2xl font-semibold">Paper generation and moderation</h1>
        <p className="mt-1 text-sm text-muted-foreground">Papers can only be generated from independently approved CAPS maps and outcomes.</p>
      </header>
      {error && <Alert variant="destructive"><AlertTitle>Assessment workflow error</AlertTitle><AlertDescription>{error}</AlertDescription></Alert>}
      {institutions.length === 0 && !error && (
        <Alert><AlertTitle>No active institution membership</AlertTitle><AlertDescription>Paper generation and moderation require an approved educator membership at a school.</AlertDescription></Alert>
      )}
      <Card>
        <CardHeader>
          <CardTitle>Generate a paper</CardTitle>
          <CardDescription>Generated papers remain drafts until a different educator approves them.</CardDescription>
        </CardHeader>
        <CardContent className="space-y-4">
          <div className="grid gap-4 sm:grid-cols-2">
            <div className="space-y-2">
              <Label htmlFor="institution">Institution</Label>
              <select id="institution" value={institutionId} onChange={event => setInstitutionId(event.target.value)} className="w-full rounded-md border bg-background p-2">
                {institutions.map(item => <option key={item.institutionId} value={item.institutionId}>{item.name}</option>)}
              </select>
            </div>
            <div className="space-y-2">
              <Label htmlFor="verified-map">Approved subject and map</Label>
              <select id="verified-map" value={selectedMapId} onChange={event => { setSelectedMapId(event.target.value); setSelectedOutcomeIds([]); }} className="w-full rounded-md border bg-background p-2">
                <option value="">Select an approved map</option>
                {maps.map(map => <option key={map.learningMapId} value={map.learningMapId}>Grade {map.grade} · {map.subjectName} · {map.curriculumVersion}</option>)}
              </select>
            </div>
            <div className="space-y-2 sm:col-span-2">
              <Label htmlFor="paper-title">Paper title</Label>
              <Input id="paper-title" value={title} onChange={event => setTitle(event.target.value)} maxLength={240} placeholder="e.g. Term 2 revision assessment" />
            </div>
            <div className="space-y-2">
              <Label htmlFor="paper-marks">Total marks</Label>
              <Input id="paper-marks" type="number" min={1} max={300} value={marks} onChange={event => setMarks(Number(event.target.value))} />
            </div>
            <div className="space-y-2">
              <Label htmlFor="paper-duration">Duration (minutes)</Label>
              <Input id="paper-duration" type="number" min={10} max={360} value={duration} onChange={event => setDuration(Number(event.target.value))} />
            </div>
            <div className="space-y-2">
              <Label htmlFor="assessment-type">Assessment type</Label>
              <select id="assessment-type" value={assessmentType} onChange={event => {
                setAssessmentType(event.target.value);
                setMemoMinimumScore(event.target.value === 'PRACTICE' ? '60' : '');
              }} className="w-full rounded-md border bg-background p-2">
                <option value="PRACTICE">Practice</option>
                <option value="DIAGNOSTIC">Diagnostic</option>
                <option value="REVISION">Revision</option>
                <option value="FORMAL_EXAM">Formal examination</option>
                <option value="TUTOR_ASSIGNED">Tutor assigned</option>
                <option value="HOMEWORK">Homework</option>
                <option value="ADAPTIVE">Adaptive</option>
              </select>
            </div>
            <div className="space-y-2">
              <Label htmlFor="memo-threshold">Memorandum minimum score (%)</Label>
              <Input id="memo-threshold" type="number" min={0} max={100} value={memoMinimumScore} onChange={event => setMemoMinimumScore(event.target.value)} placeholder="No score threshold" />
            </div>
            <div className="space-y-2">
              <Label htmlFor="memo-delay">Memorandum release delay (minutes)</Label>
              <Input id="memo-delay" type="number" min={0} max={10080} value={memoDelayMinutes} onChange={event => setMemoDelayMinutes(Number(event.target.value))} />
            </div>
          </div>
          {selectedMap && (
            <fieldset className="space-y-3 rounded-md border p-4">
              <legend className="px-1 text-sm font-medium">Verified outcomes — {selectedMap.title}</legend>
              <p className="text-xs text-muted-foreground">Source document: {selectedMap.sourceDocument}</p>
              {selectedMap.outcomes.map(outcome => (
                <label key={outcome.outcomeId} className="flex items-start gap-3 text-sm">
                  <Checkbox checked={selectedOutcomeIds.includes(outcome.outcomeId)} onCheckedChange={checked => toggleOutcome(outcome.outcomeId, checked === true)} />
                  <span><span className="font-medium">{outcome.outcomeCode}</span> — {outcome.description}</span>
                </label>
              ))}
            </fieldset>
          )}
          {institutionId && maps.length === 0 && (
            <Alert><AlertTitle>No approved learning maps are available</AlertTitle><AlertDescription>Import and independently approve verified CAPS map content before generating assessments for this institution.</AlertDescription></Alert>
          )}
          <Button disabled={busy || !title.trim() || !selectedMap || selectedOutcomeIds.length === 0} onClick={generatePaper}>
            {busy ? 'Working…' : 'Generate draft paper'}
          </Button>
        </CardContent>
      </Card>
      <Card>
        <CardHeader><CardTitle>Moderation queue</CardTitle><CardDescription>Independent review is mandatory before publication.</CardDescription></CardHeader>
        <CardContent className="space-y-4">
          <div className="space-y-2">
            <Label htmlFor="moderation-notes">Review notes</Label>
            <Input id="moderation-notes" value={moderationNotes} onChange={event => setModerationNotes(event.target.value)} maxLength={2000} placeholder="Required when approving a paper" />
          </div>
          {queue.length === 0 ? <p className="text-sm text-muted-foreground">There are no draft or approved papers to review.</p> : queue.map(paper => (
            <div key={paper.paperId} className="flex flex-col gap-3 rounded-md border p-4 sm:flex-row sm:items-center sm:justify-between">
              <div>
                <p className="font-medium">{paper.title}</p>
                <p className="text-sm text-muted-foreground">{paper.totalMarks} marks · {paper.durationMinutes} minutes</p>
                <Badge variant="outline" className="mt-2">{paper.status}</Badge>
              </div>
              <div className="flex gap-2">
                {paper.status === 'DRAFT' && (
                  <Button size="sm" disabled={busy || !moderationNotes.trim() || paper.createdByUserId === user?.id} onClick={() => moderate(paper, 'approve')}>Approve</Button>
                )}
                {paper.status === 'APPROVED' && <Button size="sm" disabled={busy} onClick={() => moderate(paper, 'publish')}>Publish</Button>}
                {paper.status === 'PUBLISHED' && <Button size="sm" variant="outline" disabled={busy} onClick={() => loadReviewAttempts(paper)}>Review learner attempts</Button>}
              </div>
            </div>
          ))}
        </CardContent>
      </Card>
      {reviewPaper && (
        <Card>
          <CardHeader>
            <CardTitle>Learner marking · {reviewPaper.title}</CardTitle>
            <CardDescription>Extended and other rubric-marked answers remain provisional until an educator reviews them.</CardDescription>
          </CardHeader>
          <CardContent className="space-y-5">
            {reviewAttempts.length === 0 && <p className="text-sm text-muted-foreground">No attempts are awaiting or have completed educator review.</p>}
            {reviewAttempts.map(item => {
              const attemptId = item.details.attempt.attemptId;
              const pending = item.details.marking.filter(mark => mark.markingStatus === 'PENDING_EDUCATOR_REVIEW');
              return (
                <section key={attemptId} className="space-y-4 rounded-md border p-4">
                  <div>
                    <h3 className="font-medium">Learner {item.learnerId}</h3>
                    <p className="text-sm text-muted-foreground">{item.details.attempt.status} · score {item.details.attempt.score ?? 'pending'}/{item.details.attempt.totalMarks}</p>
                  </div>
                  {pending.map(mark => {
                    const question = reviewPaper.questions.find(candidate => candidate.questionId === mark.questionId);
                    if (!question) return null;
                    const proposal = item.aiProposals?.find(candidate => candidate.questionId === mark.questionId);
                    return (
                      <div key={mark.questionId} className="space-y-3 border-t pt-3">
                        <p className="font-medium">{question.prompt} ({question.marks} marks)</p>
                        {question.stimulus && <pre className="whitespace-pre-wrap rounded bg-muted p-3 text-sm">{question.stimulus}</pre>}
                        <p className="whitespace-pre-wrap rounded bg-muted p-3 text-sm">Learner response: {mark.learnerAnswer || '(no response)'}</p>
                        {proposal ? (
                          <div className="space-y-2 rounded-md bg-muted p-3 text-sm">
                            <p>AI proposal only · {proposal.model} · {(proposal.confidence * 100).toFixed(0)}% confidence · {proposal.proposedMarks}/{question.marks}</p>
                            <p>{proposal.rationale}</p>
                            <Button size="sm" variant="outline" onClick={() => applyAiProposalToDraft(item, proposal)}>Use proposal as draft marks</Button>
                          </div>
                        ) : (
                          <Button size="sm" variant="outline" disabled={busy} onClick={() => suggestMarking(item, mark.questionId, reviewPaper)}>
                            Suggest marks with AI
                          </Button>
                        )}
                        {(question.rubric ?? []).map(criterion => (
                          <div key={criterion.criterionId} className="grid gap-2 sm:grid-cols-[1fr_8rem] sm:items-center">
                            <Label htmlFor={`${attemptId}-${mark.questionId}-${criterion.criterionId}`}>
                              {criterion.description} (up to {criterion.marks})
                            </Label>
                            <Input
                              id={`${attemptId}-${mark.questionId}-${criterion.criterionId}`}
                              type="number"
                              min={0}
                              max={criterion.marks}
                              value={rubricScores[attemptId]?.[mark.questionId]?.[criterion.criterionId] ?? 0}
                              onChange={event => {
                                const value = Number(event.target.value);
                                setRubricScores(current => ({
                                  ...current,
                                  [attemptId]: {
                                    ...current[attemptId],
                                    [mark.questionId]: {
                                      ...current[attemptId]?.[mark.questionId],
                                      [criterion.criterionId]: value
                                    }
                                  }
                                }));
                              }}
                            />
                          </div>
                        ))}
                        <textarea
                          className="min-h-20 w-full rounded-md border bg-background p-3 text-sm"
                          aria-label={`Educator feedback for ${mark.questionId}`}
                          placeholder="Feedback for the learner"
                          value={reviewFeedback[attemptId]?.[mark.questionId] ?? ''}
                          onChange={event => setReviewFeedback(current => ({
                            ...current,
                            [attemptId]: { ...current[attemptId], [mark.questionId]: event.target.value }
                          }))}
                        />
                      </div>
                    );
                  })}
                  {pending.length > 0 && <Button disabled={busy} onClick={() => submitReview(item, reviewPaper)}>Confirm educator marks</Button>}
                </section>
              );
            })}
          </CardContent>
        </Card>
      )}
    </main>
  );
}

function LearnerAssessmentPanel() {
  const { subjects, isLoading, error } = useLearnerOfficialSubjects();
  const [selectedSubjectId, setSelectedSubjectId] = useState('');
  const subject = subjects.find(item => item.subjectId === selectedSubjectId) ?? null;
  const [papers, setPapers] = useState<AssessmentPaper[]>([]);
  const [selectedPaper, setSelectedPaper] = useState<AssessmentPaper | null>(null);
  const [attempt, setAttempt] = useState<AttemptDetails | null>(null);
  const [answers, setAnswers] = useState<Record<string, string>>({});
  const [memorandum, setMemorandum] = useState<{
    title: string;
    questions: Array<{
      questionId: string;
      expectedAnswer: string;
      explanation: string;
      marks: number;
      rubric: Array<{ criterionId: string; description: string; marks: number }> | null;
    }>;
  } | null>(null);
  const [busy, setBusy] = useState(false);
  const [message, setMessage] = useState<string | null>(null);
  const [workflowError, setWorkflowError] = useState<string | null>(null);

  useEffect(() => {
    if (subjects.length > 0 && !subjects.some(item => item.subjectId === selectedSubjectId)) {
      setSelectedSubjectId(subjects[0].subjectId);
    }
  }, [selectedSubjectId, subjects]);

  useEffect(() => {
    setPapers([]);
    setSelectedPaper(null);
    setAttempt(null);
    setAnswers({});
    setMemorandum(null);
    if (!subject) return;
    let active = true;
    requestJson<AssessmentPaper[]>(`/api/v1/academic/paper/subject/${encodeURIComponent(subject.subjectId)}`)
      .then(result => { if (active) setPapers(result); })
      .catch(cause => { if (active) setWorkflowError(cause instanceof Error ? cause.message : 'Could not load assessments.'); });
    return () => { active = false; };
  }, [subject]);

  const markingByQuestion = useMemo(
    () => new Map((attempt?.marking ?? []).map(item => [item.questionId, item])),
    [attempt]
  );

  async function beginOrContinue(paper: AssessmentPaper) {
    setBusy(true);
    setWorkflowError(null);
    try {
      const started = await requestJson<Attempt>(`/api/v1/academic/paper/${paper.paperId}/attempts`, { method: 'POST' });
      const details = await requestJson<AttemptDetails>(`/api/v1/academic/paper/attempts/${started.attemptId}`);
      setSelectedPaper(paper);
      setAttempt(details);
      setAnswers(details.answers);
      setMemorandum(null);
      setMessage(null);
    } catch (cause) {
      setWorkflowError(cause instanceof Error ? cause.message : 'Could not start the assessment.');
    } finally {
      setBusy(false);
    }
  }

  async function saveAnswers() {
    if (!attempt) return;
    setBusy(true);
    setWorkflowError(null);
    try {
      await requestJson<Attempt>(`/api/v1/academic/paper/attempts/${attempt.attempt.attemptId}/answers`, jsonBody({ answers }));
      const refreshed = await requestJson<AttemptDetails>(`/api/v1/academic/paper/attempts/${attempt.attempt.attemptId}`);
      setAttempt(refreshed);
      setAnswers(refreshed.answers);
      setMessage(refreshed.attempt.status === 'AWAITING_REVIEW'
        ? 'The time limit elapsed; your saved responses are waiting for educator marking.'
        : refreshed.attempt.status === 'TIMED_OUT'
          ? 'The time limit elapsed; your saved answers were finalized.'
          : 'Your answers were saved.');
    } catch (cause) {
      setWorkflowError(cause instanceof Error ? cause.message : 'Could not save answers.');
    } finally {
      setBusy(false);
    }
  }

  async function submitAttempt() {
    if (!attempt || !selectedPaper) return;
    setBusy(true);
    setWorkflowError(null);
    try {
      const result = await requestJson<{
        attempt: Attempt;
        marking: AttemptDetails['marking'];
        memorandumUnlocked: boolean;
      }>(`/api/v1/academic/paper/attempts/${attempt.attempt.attemptId}/submit`, jsonBody({ answers }));
      setAttempt({ attempt: result.attempt, answers, marking: result.marking });
      setMessage(result.attempt.status === 'AWAITING_REVIEW'
        ? 'Your answers were submitted and are waiting for educator marking.'
        : result.memorandumUnlocked
          ? 'Your answers were submitted. The memorandum is available under this assessment’s release policy.'
          : 'Your answers were submitted. Memorandum access follows this assessment’s release policy.');
    } catch (cause) {
      setWorkflowError(cause instanceof Error ? cause.message : 'Could not submit the assessment.');
    } finally {
      setBusy(false);
    }
  }

  async function refreshAttempt() {
    if (!attempt) return;
    setBusy(true);
    setWorkflowError(null);
    try {
      const refreshed = await requestJson<AttemptDetails>(`/api/v1/academic/paper/attempts/${attempt.attempt.attemptId}`);
      setAttempt(refreshed);
      setAnswers(refreshed.answers);
      setMessage('Assessment feedback refreshed.');
    } catch (cause) {
      setWorkflowError(cause instanceof Error ? cause.message : 'Could not refresh marking.');
    } finally {
      setBusy(false);
    }
  }

  async function downloadDocument(documentType: 'QUESTION_PAPER' | 'MEMORANDUM' | 'MARKED_PAPER' | 'LEARNER_FEEDBACK') {
    if (!selectedPaper) return;
    setBusy(true);
    setWorkflowError(null);
    try {
      const query = attempt ? `?attemptId=${encodeURIComponent(attempt.attempt.attemptId)}` : '';
      const response = await apiFetch(apiUrl(
        `/api/v1/academic/paper/${selectedPaper.paperId}/documents/${documentType}${query}`
      ));
      if (!response.ok) {
        const body = await response.json().catch(() => null) as { message?: string } | null;
        throw new Error(body?.message ?? 'The requested document is not available.');
      }
      const blob = await response.blob();
      const objectUrl = URL.createObjectURL(blob);
      const link = document.createElement('a');
      link.href = objectUrl;
      link.download = `${documentType.toLowerCase()}.pdf`;
      link.click();
      URL.revokeObjectURL(objectUrl);
    } catch (cause) {
      setWorkflowError(cause instanceof Error ? cause.message : 'Could not download the document.');
    } finally {
      setBusy(false);
    }
  }

  async function loadMemorandum() {
    if (!attempt || !selectedPaper) return;
    setBusy(true);
    setWorkflowError(null);
    try {
      const query = new URLSearchParams({ attemptId: attempt.attempt.attemptId });
      const result = await requestJson<NonNullable<typeof memorandum>>(
        `/api/v1/academic/paper/${selectedPaper.paperId}/memorandum?${query}`
      );
      setMemorandum(result);
    } catch (cause) {
      setWorkflowError(cause instanceof Error ? cause.message : 'The memorandum is not available yet.');
    } finally {
      setBusy(false);
    }
  }

  if (isLoading) return <main className="p-6 text-muted-foreground" role="status">Checking official subject enrolment…</main>;
  if (error) {
    return (
      <main className="mx-auto max-w-3xl space-y-4 p-6">
        <Alert variant="destructive">
          <AlertTitle>Official subject enrolments could not be loaded</AlertTitle>
          <AlertDescription>{error}</AlertDescription>
        </Alert>
      </main>
    );
  }
  if (subjects.length === 0) {
    return <main className="mx-auto max-w-3xl p-6"><Alert><AlertTitle>No official subject enrolments</AlertTitle><AlertDescription>Assessment papers are available after your school confirms your CAPS subject enrolments.</AlertDescription></Alert></main>;
  }

  return (
    <main className="mx-auto max-w-5xl space-y-6 p-4 sm:p-6">
      <header>
        <p className="text-sm font-medium text-primary">Official CAPS subject enrolments</p>
        <h1 className="text-2xl font-semibold">Learner assessments</h1>
        <div className="mt-3 max-w-xl space-y-2">
          <Label htmlFor="learner-assessment-subject">Subject</Label>
          <select id="learner-assessment-subject" value={selectedSubjectId} onChange={event => setSelectedSubjectId(event.target.value)} className="w-full rounded-md border bg-background p-2">
            {subjects.map(item => <option key={`${item.subjectId}-${item.academicYear}`} value={item.subjectId}>{item.subjectName} · Grade {item.grade} · {item.academicYear}</option>)}
          </select>
        </div>
        <p className="mt-1 text-sm text-muted-foreground">Only papers published for your official subject enrolment are shown.</p>
      </header>
      {workflowError && <Alert variant="destructive"><AlertTitle>Assessment error</AlertTitle><AlertDescription>{workflowError}</AlertDescription></Alert>}
      {message && <Alert><AlertTitle>Attempt submitted</AlertTitle><AlertDescription>{message}</AlertDescription></Alert>}
      {subject && !selectedPaper && (
        <div className="grid gap-4 sm:grid-cols-2">
          {papers.length === 0 && <Alert><AlertTitle>No published papers</AlertTitle><AlertDescription>There are no published assessments available for this enrolled subject yet.</AlertDescription></Alert>}
          {papers.map(paper => (
            <Card key={paper.paperId}>
              <CardHeader>
                <CardTitle>{paper.title}</CardTitle>
                <CardDescription>{paper.assessmentType} · {paper.totalMarks} marks · {paper.durationMinutes} minutes</CardDescription>
              </CardHeader>
              <CardContent><Button disabled={busy} onClick={() => beginOrContinue(paper)}>Start or continue</Button></CardContent>
            </Card>
          ))}
        </div>
      )}
      {selectedPaper && attempt && (
        <Card>
          <CardHeader>
            <CardTitle>{selectedPaper.title}</CardTitle>
            <CardDescription>{selectedPaper.assessmentType} · {selectedPaper.totalMarks} marks · {selectedPaper.durationMinutes} minutes · {attempt.attempt.status}</CardDescription>
          </CardHeader>
          <CardContent className="space-y-6">
            {selectedPaper.questions.map((question, index) => {
              const mark = markingByQuestion.get(question.questionId);
              return (
                <section key={question.questionId} className="space-y-3 border-b pb-5">
                  <h2 className="font-medium">{index + 1}. {question.prompt} <span className="text-xs text-muted-foreground">({question.marks} marks)</span></h2>
                  {question.stimulus && <pre className="whitespace-pre-wrap rounded bg-muted p-3 text-sm">{question.stimulus}</pre>}
                  {question.questionType === 'MULTIPLE_CHOICE' ? (
                    <div className="space-y-2">
                      {question.options.map(option => (
                        <label key={option} className="flex items-center gap-2 text-sm">
                          <input
                            type="radio"
                            name={question.questionId}
                            value={option}
                            disabled={attempt.attempt.status !== 'IN_PROGRESS'}
                            checked={answers[question.questionId] === option}
                            onChange={event => setAnswers(current => ({ ...current, [question.questionId]: event.target.value }))}
                          />
                          {option}
                        </label>
                      ))}
                    </div>
                  ) : question.questionType === 'NUMERIC' || question.questionType === 'SHORT_ANSWER' ? (
                    <Input
                      value={answers[question.questionId] ?? ''}
                      disabled={attempt.attempt.status !== 'IN_PROGRESS'}
                      onChange={event => setAnswers(current => ({ ...current, [question.questionId]: event.target.value }))}
                      aria-label={`Answer for question ${index + 1}`}
                    />
                  ) : (
                    <textarea
                      className="min-h-28 w-full rounded-md border bg-background p-3 text-sm"
                      value={answers[question.questionId] ?? ''}
                      disabled={attempt.attempt.status !== 'IN_PROGRESS'}
                      maxLength={10000}
                      onChange={event => setAnswers(current => ({ ...current, [question.questionId]: event.target.value }))}
                      aria-label={`Answer for question ${index + 1}`}
                    />
                  )}
                  {mark && (
                    <p className={mark.markingStatus === 'PENDING_EDUCATOR_REVIEW'
                      ? 'text-sm text-muted-foreground'
                      : mark.isCorrect
                        ? 'text-sm text-green-700'
                        : 'text-sm text-destructive'}>
                      {mark.markingStatus === 'PENDING_EDUCATOR_REVIEW'
                        ? 'Awaiting educator review.'
                        : `${mark.isCorrect ? 'Correct' : 'Not correct'} — ${mark.marksAwarded}/${mark.marksAvailable} marks. ${mark.feedback}`}
                    </p>
                  )}
                </section>
              );
            })}
            {attempt.attempt.status === 'IN_PROGRESS' ? (
              <div className="flex flex-wrap gap-2">
                <Button variant="outline" disabled={busy} onClick={saveAnswers}>Save answers</Button>
                <Button disabled={busy} onClick={submitAttempt}>{busy ? 'Submitting…' : 'Submit assessment'}</Button>
                <Button variant="outline" disabled={busy} onClick={() => downloadDocument('QUESTION_PAPER')}>Download question paper</Button>
              </div>
            ) : (
              <div className="space-y-2">
                <p className="font-medium">
                  {attempt.attempt.status === 'AWAITING_REVIEW' ? 'Provisional objective score' : 'Score'}: {attempt.attempt.score}/{attempt.attempt.totalMarks}
                </p>
                {attempt.attempt.status === 'AWAITING_REVIEW' && <Button variant="outline" disabled={busy} onClick={refreshAttempt}>Refresh educator marking</Button>}
                <div className="flex flex-wrap gap-2">
                  <Button variant="outline" disabled={busy} onClick={loadMemorandum}>View memorandum</Button>
                  <Button variant="outline" disabled={busy} onClick={() => downloadDocument('MARKED_PAPER')}>Download marked paper</Button>
                  <Button variant="outline" disabled={busy} onClick={() => downloadDocument('LEARNER_FEEDBACK')}>Download feedback</Button>
                </div>
              </div>
            )}
            {memorandum && (
              <section className="space-y-3 rounded-md border p-4">
                <h2 className="text-lg font-semibold">Memorandum · {memorandum.title}</h2>
                <Button variant="outline" size="sm" disabled={busy} onClick={() => downloadDocument('MEMORANDUM')}>
                  Download memorandum PDF
                </Button>
                {memorandum.questions.map((answer, index) => (
                  <div key={answer.questionId} className="border-t pt-3">
                    <h3 className="font-medium">Question {index + 1} · {answer.marks} marks</h3>
                    <p>{answer.expectedAnswer || 'Use the approved rubric below.'}</p>
                    <p className="text-sm text-muted-foreground">{answer.explanation}</p>
                    {(answer.rubric ?? []).map(criterion => (
                      <p key={criterion.criterionId} className="text-sm text-muted-foreground">
                        {criterion.description} ({criterion.marks} marks)
                      </p>
                    ))}
                  </div>
                ))}
              </section>
            )}
            <Button variant="ghost" onClick={() => { setSelectedPaper(null); setAttempt(null); setAnswers({}); }}>Back to papers</Button>
          </CardContent>
        </Card>
      )}
    </main>
  );
}
