import { useCallback, useEffect, useState } from 'react';
import { Card, CardHeader, CardTitle, CardDescription, CardContent } from '@/components/ui/card';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';
import { apiFetch, apiUrl } from '@/lib/api';
import { toast } from 'sonner';

interface TutorApplicationReview {
  reviewId: string;
  decision: string;
  notes: string;
  createdAtUtc: string;
}

interface TutorApplication {
  applicationId: string;
  userId: string;
  applicantName: string;
  applicantEmail: string;
  status: string;
  phoneNumber: string;
  country: string;
  region: string;
  preferredLanguage: string;
  qualificationsText: string;
  subjects: string[];
  gradeLevels: string[];
  curricula: string[];
  teachingLanguages: string[];
  experienceYears: number;
  teachingStyle: string;
  professionalIntroduction: string;
  introductionVideoUrl?: string | null;
  safeguardingDeclarationAccepted: boolean;
  identityVerificationStatus: string;
  qualificationVerificationStatus: string;
  safeguardingVerificationStatus: string;
  submittedAtUtc?: string | null;
  reviews: TutorApplicationReview[];
}

interface ReviewDraft {
  identityVerificationStatus: string;
  qualificationVerificationStatus: string;
  safeguardingVerificationStatus: string;
  notes: string;
}

const emptyReviewDraft: ReviewDraft = {
  identityVerificationStatus: 'PENDING',
  qualificationVerificationStatus: 'PENDING',
  safeguardingVerificationStatus: 'PENDING',
  notes: ''
};

async function responseError(response: Response): Promise<Error> {
  try {
    const body = await response.json() as { message?: string; detail?: string; title?: string };
    return new Error(body.message || body.detail || body.title || `Request failed (${response.status}).`);
  } catch (error) {
    if (error instanceof SyntaxError) {
      return new Error(`Request failed (${response.status}).`);
    }
    throw error;
  }
}

export default function TutorOperations() {
  const [applications, setApplications] = useState<TutorApplication[]>([]);
  const [drafts, setDrafts] = useState<Record<string, ReviewDraft>>({});
  const [statusFilter, setStatusFilter] = useState('OPEN');
  const [loading, setLoading] = useState(true);
  const [savingApplicationId, setSavingApplicationId] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);

  const loadApplications = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const response = await apiFetch(apiUrl(`/api/v1/tutor/admin/applications?status=${encodeURIComponent(statusFilter)}`));
      if (!response.ok) {
        throw await responseError(response);
      }

      const result = await response.json() as TutorApplication[];
      setApplications(result);
      setDrafts(current => {
        const next = { ...current };
        for (const application of result) {
          next[application.applicationId] ??= {
            identityVerificationStatus: application.identityVerificationStatus,
            qualificationVerificationStatus: application.qualificationVerificationStatus,
            safeguardingVerificationStatus: application.safeguardingVerificationStatus,
            notes: ''
          };
        }
        return next;
      });
    } catch (loadError) {
      const message = loadError instanceof Error ? loadError.message : 'Unable to load tutor applications.';
      setApplications([]);
      setError(message);
      toast.error(message);
    } finally {
      setLoading(false);
    }
  }, [statusFilter]);

  useEffect(() => {
    void loadApplications();
  }, [loadApplications]);

  const updateDraft = (applicationId: string, key: keyof ReviewDraft, value: string) => {
    setDrafts(current => ({
      ...current,
      [applicationId]: { ...(current[applicationId] ?? emptyReviewDraft), [key]: value }
    }));
  };

  const reviewApplication = async (applicationId: string, decision: string) => {
    const draft = drafts[applicationId] ?? emptyReviewDraft;
    if (draft.notes.trim().length < 5) {
      toast.error('Add a review note of at least five characters before recording a decision.');
      return;
    }

    setSavingApplicationId(applicationId);
    try {
      const response = await apiFetch(apiUrl(`/api/v1/tutor/admin/applications/${encodeURIComponent(applicationId)}/review`), {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          decision,
          identityVerificationStatus: draft.identityVerificationStatus,
          qualificationVerificationStatus: draft.qualificationVerificationStatus,
          safeguardingVerificationStatus: draft.safeguardingVerificationStatus,
          notes: draft.notes
        })
      });
      if (!response.ok) {
        throw await responseError(response);
      }

      toast.success(`Application review recorded: ${decision.replaceAll('_', ' ').toLowerCase()}.`);
      await loadApplications();
    } catch (reviewError) {
      toast.error(reviewError instanceof Error ? reviewError.message : 'Unable to record the application review.');
    } finally {
      setSavingApplicationId(null);
    }
  };

  return (
    <div className="space-y-6">
      <div>
        <h2 className="text-2xl font-bold tracking-tight text-[#11152B]">Tutor Operations</h2>
        <p className="text-sm text-slate-500">Review tutor applications and record identity, qualification, and safeguarding decisions.</p>
      </div>

      <Card className="bg-white">
        <CardHeader>
          <div className="flex flex-wrap items-center justify-between gap-3">
            <div>
              <CardTitle>Tutor application review queue</CardTitle>
              <CardDescription>Applications and verification decisions from authoritative backend records.</CardDescription>
            </div>
            <div className="flex items-center gap-2">
              <label htmlFor="tutor-application-status" className="text-sm font-medium">Status</label>
              <select
                id="tutor-application-status"
                value={statusFilter}
                onChange={event => setStatusFilter(event.target.value)}
                className="h-9 rounded-md border border-input bg-background px-3 text-sm"
              >
                <option value="OPEN">Open applications</option>
                <option value="ALL">All applications</option>
                <option value="SUBMITTED">Submitted</option>
                <option value="UNDER_REVIEW">Under review</option>
                <option value="VERIFICATION_PENDING">Verification pending</option>
                <option value="MORE_INFORMATION_REQUIRED">More information required</option>
                <option value="APPROVED">Approved</option>
                <option value="REJECTED">Rejected</option>
              </select>
              <Button variant="outline" size="sm" onClick={() => void loadApplications()} disabled={loading}>
                Refresh
              </Button>
            </div>
          </div>
        </CardHeader>
        <CardContent className="space-y-4">
          {error && <div role="alert" className="rounded-md border border-red-200 bg-red-50 p-3 text-sm text-red-800">{error}</div>}
          {loading ? (
            <p role="status" className="py-6 text-center text-sm text-slate-500">Loading tutor applications…</p>
          ) : applications.length === 0 ? (
            <p className="py-6 text-center text-sm text-slate-500">No applications match this filter.</p>
          ) : applications.map(application => {
            const draft = drafts[application.applicationId] ?? emptyReviewDraft;
            const finalDecision = application.status === 'APPROVED' || application.status === 'REJECTED';
            const reviewable = ['SUBMITTED', 'UNDER_REVIEW', 'VERIFICATION_PENDING'].includes(application.status);
            const busy = savingApplicationId === application.applicationId;

            return (
              <article key={application.applicationId} className="rounded-xl border p-4">
                <div className="flex flex-wrap items-start justify-between gap-3">
                  <div>
                    <h3 className="text-lg font-semibold text-slate-950">{application.applicantName}</h3>
                    <p className="text-sm text-slate-600">{application.applicantEmail} · {application.phoneNumber}</p>
                    <p className="text-xs text-slate-500">{application.country}, {application.region} · Applied {application.submittedAtUtc ? new Date(application.submittedAtUtc).toLocaleString() : 'not yet submitted'}</p>
                  </div>
                  <Badge variant={application.status === 'APPROVED' ? 'default' : 'outline'}>
                    {application.status.replaceAll('_', ' ')}
                  </Badge>
                </div>

                <div className="mt-4 grid gap-4 lg:grid-cols-2">
                  <div className="space-y-2 text-sm">
                    <p><strong>Subjects:</strong> {application.subjects.join(', ') || 'Not provided'}</p>
                    <p><strong>Grades:</strong> {application.gradeLevels.join(', ') || 'Not provided'}</p>
                    <p><strong>Curricula:</strong> {application.curricula.join(', ') || 'Not provided'}</p>
                    <p><strong>Languages:</strong> {application.teachingLanguages.join(', ') || 'Not provided'}</p>
                    <p><strong>Experience:</strong> {application.experienceYears} years · {application.teachingStyle || 'Teaching style not provided'}</p>
                    <p><strong>Qualifications:</strong> {application.qualificationsText || 'Not provided'}</p>
                    <p><strong>Safeguarding declaration:</strong> {application.safeguardingDeclarationAccepted ? 'Accepted' : 'Not accepted'}</p>
                    {application.introductionVideoUrl && (
                      <p><a className="text-purple-700 underline" href={application.introductionVideoUrl} target="_blank" rel="noreferrer">Open introduction video</a></p>
                    )}
                  </div>
                  <div className="rounded-md bg-slate-50 p-3 text-sm">
                    <h4 className="font-semibold">Professional introduction</h4>
                    <p className="mt-1 whitespace-pre-wrap text-slate-700">{application.professionalIntroduction || 'Not provided'}</p>
                  </div>
                </div>

                <div className="mt-4 grid gap-3 md:grid-cols-3">
                  {([
                    ['identityVerificationStatus', 'Identity'],
                    ['qualificationVerificationStatus', 'Qualifications'],
                    ['safeguardingVerificationStatus', 'Safeguarding']
                  ] as const).map(([field, label]) => (
                    <label key={field} className="space-y-1 text-sm font-medium">
                      {label} verification
                      <select
                        disabled={finalDecision || busy || !reviewable}
                        value={draft[field]}
                        onChange={event => updateDraft(application.applicationId, field, event.target.value)}
                        className="h-9 w-full rounded-md border border-input bg-background px-3"
                      >
                        <option value="PENDING">Pending</option>
                        <option value="VERIFIED">Verified</option>
                        <option value="FAILED">Failed</option>
                      </select>
                    </label>
                  ))}
                </div>

                {reviewable && (
                  <div className="mt-4 space-y-3">
                    <label className="block space-y-1 text-sm font-medium">
                      Review note (required)
                      <textarea
                        value={draft.notes}
                        onChange={event => updateDraft(application.applicationId, 'notes', event.target.value)}
                        maxLength={2000}
                        className="min-h-20 w-full rounded-md border border-input bg-background px-3 py-2"
                        placeholder="Record the verification performed, findings, or information requested."
                      />
                    </label>
                    <div className="flex flex-wrap gap-2">
                      <Button size="sm" variant="outline" disabled={busy} onClick={() => void reviewApplication(application.applicationId, 'UNDER_REVIEW')}>Start review</Button>
                      <Button size="sm" variant="outline" disabled={busy} onClick={() => void reviewApplication(application.applicationId, 'VERIFICATION_PENDING')}>Verification pending</Button>
                      <Button size="sm" variant="outline" disabled={busy} onClick={() => void reviewApplication(application.applicationId, 'MORE_INFORMATION_REQUIRED')}>Request information</Button>
                      <Button size="sm" variant="destructive" disabled={busy} onClick={() => void reviewApplication(application.applicationId, 'REJECTED')}>Reject</Button>
                      <Button size="sm" disabled={busy} onClick={() => void reviewApplication(application.applicationId, 'APPROVED')}>Approve tutor</Button>
                    </div>
                  </div>
                )}
                {!finalDecision && !reviewable && (
                  <p className="mt-4 rounded-md bg-amber-50 p-3 text-sm text-amber-900">
                    {application.status === 'MORE_INFORMATION_REQUIRED'
                      ? 'Waiting for the applicant to update and resubmit this application.'
                      : 'This draft has not been submitted and cannot be reviewed.'}
                  </p>
                )}

                {application.reviews.length > 0 && (
                  <div className="mt-4 border-t pt-3">
                    <h4 className="text-sm font-semibold">Review history</h4>
                    <ul className="mt-2 space-y-2">
                      {application.reviews.map(review => (
                        <li key={review.reviewId} className="rounded-md bg-slate-50 p-3 text-sm">
                          <p className="font-medium">{review.decision.replaceAll('_', ' ')} · {new Date(review.createdAtUtc).toLocaleString()}</p>
                          <p className="mt-1 whitespace-pre-wrap text-slate-700">{review.notes}</p>
                        </li>
                      ))}
                    </ul>
                  </div>
                )}
              </article>
            );
          })}
        </CardContent>
      </Card>
    </div>
  );
}