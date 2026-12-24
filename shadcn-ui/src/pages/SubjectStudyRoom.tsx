import { useState, type FormEvent } from 'react';
import { Link } from 'react-router-dom';
import { ArrowLeft, LoaderCircle, Send } from 'lucide-react';
import { Alert, AlertDescription, AlertTitle } from '@/components/ui/alert';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Textarea } from '@/components/ui/textarea';
import { useAuth } from '@/contexts/AuthContext';
import { useCurrentLearnerSubject } from '@/hooks/useLearnerOfficialSubjects';
import { apiFetch, apiUrl } from '@/lib/api';

interface TutorMessage {
  role: 'learner' | 'tutor';
  content: string;
}

interface AiCompletionResponse {
  success: boolean;
  generatedText?: string;
  error?: string;
}

export default function SubjectStudyRoom() {
  const { user } = useAuth();
  const { subject, isLoading, error, hasContextParameters } = useCurrentLearnerSubject();
  const [messages, setMessages] = useState<TutorMessage[]>([]);
  const [prompt, setPrompt] = useState('');
  const [isSending, setIsSending] = useState(false);
  const [requestError, setRequestError] = useState<string | null>(null);

  const handleSend = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    const question = prompt.trim();
    if (!question || !subject || !user?.id || isSending) return;

    setPrompt('');
    setRequestError(null);
    setMessages((current) => [...current, { role: 'learner', content: question }]);
    setIsSending(true);

    try {
      const response = await apiFetch(apiUrl('/api/v1/ai/completion'), {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          learnerId: user.id,
          subjectId: subject.subjectId,
          canonicalSubjectId: subject.canonicalSubjectId,
          academicYear: subject.academicYear,
          prompt: question,
          serviceName: 'AI_TUTOR',
          maxTokens: 500
        })
      });

      const result = await response.json() as AiCompletionResponse;
      if (!response.ok || !result.success || !result.generatedText) {
        throw new Error(result.error ?? `AI Tutor request failed (${response.status}).`);
      }

      setMessages((current) => [...current, { role: 'tutor', content: result.generatedText! }]);
    } catch (cause: unknown) {
      setRequestError(cause instanceof Error ? cause.message : 'AI Tutor request failed.');
    } finally {
      setIsSending(false);
    }
  };

  if (isLoading) return <main className="mx-auto max-w-3xl p-6 text-slate-600" role="status">Checking approved subject context…</main>;
  if (error || !subject) {
    return (
      <main className="mx-auto max-w-3xl space-y-4 p-6">
        <Alert variant="destructive">
          <AlertTitle>{hasContextParameters ? 'Subject context could not be verified' : 'Choose an enrolled subject first'}</AlertTitle>
          <AlertDescription>{error ?? 'Open the AI Tutor from an approved subject workspace. Subject IDs in a URL are not authorization.'}</AlertDescription>
        </Alert>
        <Button asChild variant="outline"><Link to="/learner/dashboard">My enrolled subjects</Link></Button>
      </main>
    );
  }

  return (
    <main className="mx-auto max-w-4xl space-y-5 p-4 sm:p-6">
      <Button asChild variant="outline">
        <Link to={`/learner/subjects/${encodeURIComponent(subject.subjectId)}?${new URLSearchParams({
          subjectId: subject.subjectId,
          canonicalSubjectId: subject.canonicalSubjectId,
          academicYear: String(subject.academicYear)
        }).toString()}`}>
          <ArrowLeft className="mr-2 h-4 w-4" />Back to {subject.subjectName}
        </Link>
      </Button>

      <Card>
        <CardHeader>
          <CardTitle>{subject.subjectName} AI Tutor</CardTitle>
          <p className="text-sm text-slate-600">
            {subject.curriculum} {subject.curriculumVersion} · Grade {subject.grade} · Academic year {subject.academicYear}
          </p>
        </CardHeader>
        <CardContent className="space-y-4">
          <Alert>
            <AlertTitle>Subject context verified; curriculum outcomes are not yet connected</AlertTitle>
            <AlertDescription>
              The server validates your official enrolment. Tutoring is general subject support and must not be treated as verified CAPS topic or assessment alignment.
            </AlertDescription>
          </Alert>

          <div className="max-h-[50vh] min-h-48 space-y-3 overflow-y-auto rounded-lg border bg-slate-50 p-4" aria-live="polite">
            {messages.length === 0 && <p className="text-sm text-slate-500">Ask a question about {subject.subjectName}.</p>}
            {messages.map((message, index) => (
              <div key={`${message.role}-${index}`} className={`rounded-lg p-3 text-sm ${message.role === 'learner' ? 'ml-8 bg-purple-100' : 'mr-8 bg-white'}`}>
                <p className="mb-1 text-xs font-semibold uppercase text-slate-500">{message.role === 'learner' ? 'You' : 'AI Tutor'}</p>
                <p className="whitespace-pre-wrap">{message.content}</p>
              </div>
            ))}
            {isSending && <p className="flex items-center gap-2 text-sm text-slate-600"><LoaderCircle className="h-4 w-4 animate-spin" />AI Tutor is responding…</p>}
          </div>

          {requestError && <p className="text-sm text-red-700" role="alert">{requestError}</p>}

          <form onSubmit={handleSend} className="space-y-3">
            <Textarea value={prompt} onChange={(event) => setPrompt(event.target.value)} maxLength={4000} placeholder={`Ask about ${subject.subjectName}…`} />
            <Button type="submit" disabled={!prompt.trim() || isSending || !user?.id}>
              <Send className="mr-2 h-4 w-4" />Send question
            </Button>
          </form>
        </CardContent>
      </Card>
    </main>
  );
}
