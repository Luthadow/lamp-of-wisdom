import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { toast } from 'sonner';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';
import { Input } from '@/components/ui/input';
import { useAuth } from '@/contexts/AuthContext';
import { apiFetch, apiUrl } from '@/lib/api';

interface TutorApplicationReview {
  reviewId: string;
  decision: string;
  notes: string;
  createdAtUtc: string;
}

interface TutorApplication {
  applicationId: string;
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
  reviews: TutorApplicationReview[];
}

interface TutorApplicationDraft {
  phoneNumber: string;
  country: string;
  region: string;
  preferredLanguage: string;
  qualificationsText: string;
  subjects: string;
  gradeLevels: string;
  curricula: string;
  teachingLanguages: string;
  experienceYears: string;
  teachingStyle: string;
  professionalIntroduction: string;
  introductionVideoUrl: string;
  safeguardingDeclarationAccepted: boolean;
}

const emptyDraft: TutorApplicationDraft = {
  phoneNumber: '',
  country: 'South Africa',
  region: '',
  preferredLanguage: 'English',
  qualificationsText: '',
  subjects: '',
  gradeLevels: '',
  curricula: '',
  teachingLanguages: '',
  experienceYears: '0',
  teachingStyle: '',
  professionalIntroduction: '',
  introductionVideoUrl: '',
  safeguardingDeclarationAccepted: false
};

function splitList(value: string): string[] {
  return value.split(',').map(item => item.trim()).filter(Boolean);
}

function draftFromApplication(application: TutorApplication): TutorApplicationDraft {
  return {
    phoneNumber: application.phoneNumber,
    country: application.country,
    region: application.region,
    preferredLanguage: application.preferredLanguage,
    qualificationsText: application.qualificationsText,
    subjects: application.subjects.join(', '),
    gradeLevels: application.gradeLevels.join(', '),
    curricula: application.curricula.join(', '),
    teachingLanguages: application.teachingLanguages.join(', '),
    experienceYears: String(application.experienceYears),
    teachingStyle: application.teachingStyle,
    professionalIntroduction: application.professionalIntroduction,
    introductionVideoUrl: application.introductionVideoUrl ?? '',
    safeguardingDeclarationAccepted: application.safeguardingDeclarationAccepted
  };
}

async function getResponseError(response: Response, fallback: string): Promise<Error> {
  try {
    const body = await response.json() as {
      message?: string;
      title?: string;
      detail?: string;
      errors?: Record<string, string[]>;
    };
    const validationMessage = body.errors ? Object.values(body.errors).flat().join(' ') : undefined;
    return new Error(body.message || validationMessage || body.detail || body.title || fallback);
  } catch (error) {
    if (error instanceof SyntaxError) {
      return new Error(fallback);
    }
    throw error;
  }
}

export default function TutorApplicationView() {
  const { user } = useAuth();
  const navigate = useNavigate();
  const [application, setApplication] = useState<TutorApplication | null>(null);
  const [draft, setDraft] = useState<TutorApplicationDraft>(emptyDraft);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    let active = true;

    const loadApplication = async () => {
      setLoading(true);
      setError(null);
      try {
        const response = await apiFetch(apiUrl('/api/v1/tutor/application/me'));
        if (response.status === 404) {
          if (active) {
            setApplication(null);
            setDraft(emptyDraft);
          }
          return;
        }
        if (!response.ok) {
          throw await getResponseError(response, `Application request failed (${response.status}).`);
        }

        const result = await response.json() as TutorApplication;
        if (active) {
          setApplication(result);
          setDraft(draftFromApplication(result));
        }
      } catch (loadError) {
        const message = loadError instanceof Error ? loadError.message : 'Unable to load your tutor application.';
        if (active) {
          setError(message);
        }
      } finally {
        if (active) {
          setLoading(false);
        }
      }
    };

    void loadApplication();
    return () => {
      active = false;
    };
  }, []);

  const canEdit = !application || application.status === 'DRAFT' || application.status === 'MORE_INFORMATION_REQUIRED';
  const updateDraft = <K extends keyof TutorApplicationDraft>(key: K, value: TutorApplicationDraft[K]) => {
    setDraft(current => ({ ...current, [key]: value }));
  };

  const persistApplication = async (submit: boolean) => {
    setSaving(true);
    setError(null);
    try {
      const payload = {
        phoneNumber: draft.phoneNumber,
        country: draft.country,
        region: draft.region,
        preferredLanguage: draft.preferredLanguage,
        qualificationsText: draft.qualificationsText,
        subjects: splitList(draft.subjects),
        gradeLevels: splitList(draft.gradeLevels),
        curricula: splitList(draft.curricula),
        teachingLanguages: splitList(draft.teachingLanguages),
        experienceYears: Number(draft.experienceYears),
        teachingStyle: draft.teachingStyle,
        professionalIntroduction: draft.professionalIntroduction,
        introductionVideoUrl: draft.introductionVideoUrl || null,
        safeguardingDeclarationAccepted: draft.safeguardingDeclarationAccepted
      };
      const response = await apiFetch(apiUrl(submit
        ? '/api/v1/tutor/application/me/submit'
        : '/api/v1/tutor/application/me'), {
        method: submit ? 'POST' : 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(payload)
      });
      if (!response.ok) {
        throw await getResponseError(response, `Application could not be ${submit ? 'submitted' : 'saved'} (${response.status}).`);
      }

      const result = await response.json() as TutorApplication;
      setApplication(result);
      setDraft(draftFromApplication(result));
      toast.success(submit ? 'Your tutor application was submitted for review.' : 'Your application draft was saved.');
    } catch (saveError) {
      const message = saveError instanceof Error ? saveError.message : 'Unable to save your tutor application.';
      setError(message);
      toast.error(message);
    } finally {
      setSaving(false);
    }
  };

  return (
    <div className="mx-auto max-w-5xl space-y-6 p-4 md:p-8">
      <div>
        <p className="text-sm font-semibold uppercase tracking-wide text-purple-700">Lamp of Wisdom Tutor Network</p>
        <h1 className="mt-1 text-3xl font-bold text-slate-950">Tutor application and onboarding</h1>
        <p className="mt-2 text-sm text-slate-600">
          Submit your teaching profile for review. Teaching access is granted only after an owner verifies your eligibility.
        </p>
      </div>

      {application && (
        <Card>
          <CardHeader>
            <div className="flex flex-wrap items-center justify-between gap-3">
              <div>
                <CardTitle>Application status</CardTitle>
                <CardDescription>Application reference {application.applicationId}</CardDescription>
              </div>
              <Badge variant={application.status === 'APPROVED' ? 'default' : 'outline'}>
                {application.status.replaceAll('_', ' ')}
              </Badge>
            </div>
          </CardHeader>
          <CardContent className="space-y-3">
            <div className="grid gap-3 text-sm sm:grid-cols-3">
              <p>Identity: <strong>{application.identityVerificationStatus}</strong></p>
              <p>Qualifications: <strong>{application.qualificationVerificationStatus}</strong></p>
              <p>Safeguarding: <strong>{application.safeguardingVerificationStatus}</strong></p>
            </div>
            {application.reviews.length > 0 && (
              <div className="space-y-2 border-t pt-3">
                <h2 className="font-semibold">Review updates</h2>
                {application.reviews.map(review => (
                  <div key={review.reviewId} className="rounded-md bg-slate-50 p-3 text-sm">
                    <p className="font-medium">{review.decision.replaceAll('_', ' ')} · {new Date(review.createdAtUtc).toLocaleString()}</p>
                    <p className="mt-1 whitespace-pre-wrap text-slate-700">{review.notes}</p>
                  </div>
                ))}
              </div>
            )}
            {application.status === 'APPROVED' && user?.role?.toLowerCase() === 'tutor' && (
              <Button onClick={() => navigate('/tutor/dashboard')}>Open Tutor Command Centre</Button>
            )}
          </CardContent>
        </Card>
      )}

      {error && <div role="alert" className="rounded-md border border-red-200 bg-red-50 p-3 text-sm text-red-800">{error}</div>}
      {loading ? (
        <p role="status" className="text-sm text-slate-600">Loading your application…</p>
      ) : (
        <Card>
          <CardHeader>
            <CardTitle>{application ? 'Professional application' : 'Start your tutor application'}</CardTitle>
            <CardDescription>
              Save an in-progress application, then submit it when the required information is complete.
            </CardDescription>
          </CardHeader>
          <CardContent>
            {canEdit ? (
              <div className="space-y-5">
                <section className="grid gap-4 md:grid-cols-2">
                  <label className="space-y-1 text-sm font-medium">Mobile number
                    <Input value={draft.phoneNumber} maxLength={30} onChange={event => updateDraft('phoneNumber', event.target.value)} />
                  </label>
                  <label className="space-y-1 text-sm font-medium">Preferred communication language
                    <Input value={draft.preferredLanguage} maxLength={80} onChange={event => updateDraft('preferredLanguage', event.target.value)} />
                  </label>
                  <label className="space-y-1 text-sm font-medium">Country
                    <Input value={draft.country} maxLength={80} onChange={event => updateDraft('country', event.target.value)} />
                  </label>
                  <label className="space-y-1 text-sm font-medium">Residential region
                    <Input value={draft.region} maxLength={120} onChange={event => updateDraft('region', event.target.value)} />
                  </label>
                  <label className="space-y-1 text-sm font-medium">Years of teaching experience
                    <Input type="number" min={0} max={60} value={draft.experienceYears} onChange={event => updateDraft('experienceYears', event.target.value)} />
                  </label>
                  <label className="space-y-1 text-sm font-medium">Teaching style
                    <Input value={draft.teachingStyle} maxLength={500} onChange={event => updateDraft('teachingStyle', event.target.value)} placeholder="Individual, group, exam preparation..." />
                  </label>
                </section>

                <section className="grid gap-4 md:grid-cols-2">
                  <label className="space-y-1 text-sm font-medium">Subjects (comma separated)
                    <Input value={draft.subjects} onChange={event => updateDraft('subjects', event.target.value)} placeholder="Mathematics, Physical Sciences" />
                  </label>
                  <label className="space-y-1 text-sm font-medium">Grade levels (comma separated)
                    <Input value={draft.gradeLevels} onChange={event => updateDraft('gradeLevels', event.target.value)} placeholder="Grade 10, Grade 11, Grade 12" />
                  </label>
                  <label className="space-y-1 text-sm font-medium">Curricula (comma separated)
                    <Input value={draft.curricula} onChange={event => updateDraft('curricula', event.target.value)} placeholder="CAPS, IEB" />
                  </label>
                  <label className="space-y-1 text-sm font-medium">Teaching languages (comma separated)
                    <Input value={draft.teachingLanguages} onChange={event => updateDraft('teachingLanguages', event.target.value)} placeholder="English, isiZulu" />
                  </label>
                </section>

                <label className="block space-y-1 text-sm font-medium">Qualifications and relevant experience
                  <textarea
                    value={draft.qualificationsText}
                    maxLength={4000}
                    onChange={event => updateDraft('qualificationsText', event.target.value)}
                    className="min-h-28 w-full rounded-md border border-input bg-background px-3 py-2 text-sm"
                    placeholder="List qualifications, institutions, completion dates, teaching experience, and references."
                  />
                </label>

                <label className="block space-y-1 text-sm font-medium">Professional introduction
                  <textarea
                    value={draft.professionalIntroduction}
                    maxLength={4000}
                    onChange={event => updateDraft('professionalIntroduction', event.target.value)}
                    className="min-h-28 w-full rounded-md border border-input bg-background px-3 py-2 text-sm"
                    placeholder="Introduce yourself and explain how you support learners."
                  />
                </label>

                <label className="block space-y-1 text-sm font-medium">Introduction video URL (optional)
                  <Input type="url" maxLength={2048} value={draft.introductionVideoUrl} onChange={event => updateDraft('introductionVideoUrl', event.target.value)} />
                </label>

                <label className="flex items-start gap-3 rounded-md border p-3 text-sm">
                  <input
                    type="checkbox"
                    checked={draft.safeguardingDeclarationAccepted}
                    onChange={event => updateDraft('safeguardingDeclarationAccepted', event.target.checked)}
                    className="mt-1"
                  />
                  <span>I agree to follow Lamp of Wisdom safeguarding requirements and understand that verification is required before I can teach.</span>
                </label>

                <div className="rounded-md border border-amber-200 bg-amber-50 p-3 text-sm text-amber-950">
                  Identity and qualification verification remain pending until an owner reviews evidence. Secure identity-document upload and banking collection are not enabled in this phase; do not enter sensitive document or bank details here.
                </div>

                <div className="flex flex-wrap gap-3">
                  <Button variant="outline" disabled={saving} onClick={() => void persistApplication(false)}>
                    {saving ? 'Saving…' : 'Save draft'}
                  </Button>
                  <Button disabled={saving} onClick={() => void persistApplication(true)}>
                    {saving ? 'Submitting…' : 'Submit for review'}
                  </Button>
                </div>
              </div>
            ) : (
              <p className="text-sm text-slate-700">
                {application?.status === 'APPROVED'
                  ? 'Your application is approved. Sign in again if your Tutor Command Centre access has not updated.'
                  : 'Your application is awaiting review and can no longer be edited unless the owner requests more information.'}
              </p>
            )}
          </CardContent>
        </Card>
      )}
    </div>
  );
}
