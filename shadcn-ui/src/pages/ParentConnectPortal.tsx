import { useCallback, useEffect, useMemo, useState } from 'react';
import { AlertCircle, GraduationCap, Loader2, RefreshCw, ShieldCheck, UserPlus } from 'lucide-react';
import { toast } from 'sonner';
import { Avatar, AvatarFallback } from '@/components/ui/avatar';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';
import { useAuth } from '@/contexts/AuthContext';
import LampOfWisdomLogo from '@/components/common/LampOfWisdomLogo';
import { apiFetch, apiUrl } from '@/lib/api';

interface ParentLinkRelationship {
  relationshipId: string;
  learnerAccountNumber: string;
  learnerName: string;
  grade: string;
  school: string;
  status: 'ACTIVE' | 'PENDING_VERIFICATION' | 'REVOKED';
  linkedAtUtc: string;
}

interface ApiErrorResponse {
  message?: string;
  title?: string;
}

const apiRequest = async <T,>(endpoint: string, options: RequestInit = {}): Promise<T> => {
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
      // Retain the HTTP status when the server does not return JSON.
    }
    throw new Error(errorMessage);
  }

  if (response.status === 204) return undefined as T;
  return (await response.json()) as T;
};

function getInitials(name: string): string {
  return name.trim().split(/\s+/).slice(0, 2).map((part) => part.charAt(0).toUpperCase()).join('') || 'LW';
}

function formatLinkedAt(value: string): string {
  const date = new Date(value);
  if (Number.isNaN(date.getTime())) return 'Not available';
  return new Intl.DateTimeFormat('en-ZA', { dateStyle: 'medium', timeStyle: 'short' }).format(date);
}

function getGreeting(): string {
  const hour = new Date().getHours();
  if (hour < 12) return 'Good morning';
  if (hour < 17) return 'Good afternoon';
  return 'Good evening';
}

export default function ParentConnectPortal() {
  const { user } = useAuth();
  const parentId = user?.id;
  const [relationships, setRelationships] = useState<ParentLinkRelationship[] | null>(null);
  const [selectedLearnerId, setSelectedLearnerId] = useState<string | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [loadError, setLoadError] = useState<string | null>(null);
  const [isRevoking, setIsRevoking] = useState(false);

  const loadRelationships = useCallback(async () => {
    if (!parentId) {
      setRelationships(null);
      setLoadError('Your authenticated account identity is not available.');
      setIsLoading(false);
      return;
    }

    setIsLoading(true);
    setLoadError(null);
    try {
      const response = await apiRequest<ParentLinkRelationship[]>(`/api/v1/parent/children/${encodeURIComponent(parentId)}`);
      if (!Array.isArray(response)) {
        throw new Error('The parent relationship service returned an invalid response.');
      }

      setRelationships(response);
      setSelectedLearnerId((currentId) => {
        if (response.some((item) => item.learnerAccountNumber === currentId && item.status === 'ACTIVE')) return currentId;
        return response.find((item) => item.status === 'ACTIVE')?.learnerAccountNumber ?? null;
      });
    } catch (error) {
      setRelationships(null);
      setLoadError(error instanceof Error ? error.message : 'Unable to load verified learner relationships.');
    } finally {
      setIsLoading(false);
    }
  }, [parentId]);

  useEffect(() => {
    void loadRelationships();
  }, [loadRelationships]);

  const activeRelationships = useMemo(
    () => relationships?.filter((item) => item.status === 'ACTIVE') ?? [],
    [relationships]
  );
  const selectedRelationship = activeRelationships.find(
    (item) => item.learnerAccountNumber === selectedLearnerId
  ) ?? null;

  const handleRevokeRelationship = async () => {
    if (!parentId || !selectedRelationship || isRevoking) return;
    const confirmed = window.confirm(`Are you sure you want to revoke the relationship with ${selectedRelationship.learnerName}?`);
    if (!confirmed) return;

    setIsRevoking(true);
    try {
      await apiRequest('/api/v1/parent/link/revoke', {
        method: 'POST',
        body: JSON.stringify({
          parentId,
          learnerAccountNumber: selectedRelationship.learnerAccountNumber,
        }),
      });
      setSelectedLearnerId(null);
      await loadRelationships();
      toast.success('Guardian relationship revoked.');
    } catch (error) {
      toast.error(error instanceof Error ? error.message : 'Unable to revoke the relationship.');
    } finally {
      setIsRevoking(false);
    }
  };

  if (isLoading && relationships === null) {
    return (
      <main className="flex min-h-[60vh] flex-col items-center justify-center gap-3">
        <Loader2 className="h-8 w-8 animate-spin text-[#44208C]" />
        <p className="text-sm font-medium text-slate-600">Loading verified learner relationships…</p>
      </main>
    );
  }

  return (
    <main className="space-y-6 text-[#11152B]">
      <header className="flex flex-col justify-between gap-4 border-b border-slate-200 pb-5 xl:flex-row xl:items-center">
        <div className="space-y-2">
          <div className="flex flex-wrap items-center gap-3">
            <LampOfWisdomLogo height={40} />
            <Badge variant="outline" className="border-amber-400 bg-amber-50 text-amber-950">
              Parent &amp; Guardian Connect
            </Badge>
          </div>
          <h1 className="text-2xl font-extrabold sm:text-3xl">
            {getGreeting()}, {user?.name || 'Guardian'}
          </h1>
          <p className="max-w-2xl text-sm text-slate-600">
            View verified learner relationships. Academic records and school communication are not available through the current parent API.
          </p>
        </div>
        <Button type="button" variant="outline" onClick={() => void loadRelationships()} disabled={isLoading}>
          <RefreshCw className={`mr-2 h-4 w-4 ${isLoading ? 'animate-spin' : ''}`} />
          Refresh
        </Button>
      </header>

      {loadError && (
        <div role="alert" className="flex flex-col gap-3 rounded-lg border border-red-200 bg-red-50 p-4 text-sm text-red-900 sm:flex-row sm:items-center sm:justify-between">
          <div className="flex items-center gap-2">
            <AlertCircle className="h-4 w-4 shrink-0" />
            <span>Unable to load linked learners: {loadError}</span>
          </div>
          <Button type="button" variant="outline" size="sm" onClick={() => void loadRelationships()} disabled={isLoading}>
            Retry
          </Button>
        </div>
      )}

      <div className="grid grid-cols-1 gap-6 lg:grid-cols-3">
        <section className="space-y-6">
          <Card>
            <CardHeader>
              <CardTitle className="flex items-center gap-2 text-base">
                <UserPlus className="h-4 w-4 text-amber-700" />
                Link a learner
              </CardTitle>
              <CardDescription>
                New guardian linking is unavailable until verified OTP delivery is configured.
              </CardDescription>
            </CardHeader>
            <CardContent>
              <p className="text-sm text-slate-600">
                No link request is submitted or saved here. This avoids creating a pending relationship when no verification code can be delivered.
              </p>
            </CardContent>
          </Card>

          <Card>
            <CardHeader className="pb-3">
              <CardTitle className="flex items-center justify-between text-base">
                <span>Verified learners ({activeRelationships.length})</span>
                <ShieldCheck className="h-4 w-4 text-emerald-700" />
              </CardTitle>
            </CardHeader>
            <CardContent className="space-y-2">
              {isLoading && <p role="status" className="py-3 text-center text-sm text-slate-500">Loading relationships…</p>}
              {!isLoading && relationships && activeRelationships.length === 0 && (
                <p className="py-3 text-center text-sm text-slate-500">No verified learner relationships were returned.</p>
              )}
              {activeRelationships.map((relationship) => (
                <button
                  type="button"
                  key={relationship.relationshipId}
                  onClick={() => setSelectedLearnerId(relationship.learnerAccountNumber)}
                  className={`flex w-full items-center gap-3 rounded-xl border-2 p-3 text-left transition-colors ${
                    selectedLearnerId === relationship.learnerAccountNumber
                      ? 'border-[#44208C] bg-purple-50/60'
                      : 'border-slate-200 bg-white hover:border-slate-300'
                  }`}
                >
                  <Avatar className="h-10 w-10 border border-slate-200">
                    <AvatarFallback className="bg-[#44208C] text-xs font-bold text-white">
                      {getInitials(relationship.learnerName)}
                    </AvatarFallback>
                  </Avatar>
                  <span className="min-w-0 flex-1">
                    <span className="block truncate text-sm font-bold">{relationship.learnerName}</span>
                    <span className="block truncate text-xs text-slate-500">
                      {relationship.grade || 'Grade not provided'} · {relationship.learnerAccountNumber}
                    </span>
                  </span>
                </button>
              ))}
            </CardContent>
          </Card>
        </section>

        <section className="lg:col-span-2">
          {!selectedRelationship ? (
            <Card className="flex min-h-[360px] items-center justify-center">
              <CardContent className="max-w-md space-y-3 text-center">
                <GraduationCap className="mx-auto h-12 w-12 text-purple-300" />
                <h2 className="text-lg font-bold">Learner relationship details</h2>
                <p className="text-sm text-slate-500">
                  Select a verified learner relationship to view its stored details.
                </p>
              </CardContent>
            </Card>
          ) : (
            <Card className="overflow-hidden">
              <CardHeader className="border-b-2 border-[#C9A34E] bg-[#11152B] text-white">
                <div className="flex flex-col justify-between gap-4 sm:flex-row sm:items-center">
                  <div className="flex items-center gap-3">
                    <Avatar className="h-12 w-12 border-2 border-[#C9A34E]">
                      <AvatarFallback className="bg-[#44208C] font-bold text-white">
                        {getInitials(selectedRelationship.learnerName)}
                      </AvatarFallback>
                    </Avatar>
                    <div>
                      <CardTitle className="text-lg text-white">{selectedRelationship.learnerName}</CardTitle>
                      <CardDescription className="text-slate-300">
                        {selectedRelationship.grade || 'Grade not provided'} · {selectedRelationship.school || 'School not provided'}
                      </CardDescription>
                    </div>
                  </div>
                  <Button
                    type="button"
                    variant="destructive"
                    size="sm"
                    onClick={() => void handleRevokeRelationship()}
                    disabled={isRevoking}
                  >
                    {isRevoking && <Loader2 className="mr-2 h-4 w-4 animate-spin" />}
                    Revoke link
                  </Button>
                </div>
              </CardHeader>
              <CardContent className="space-y-4 p-6">
                <dl className="grid gap-4 text-sm sm:grid-cols-2">
                  <div>
                    <dt className="text-slate-500">Learner account</dt>
                    <dd className="font-medium">{selectedRelationship.learnerAccountNumber}</dd>
                  </div>
                  <div>
                    <dt className="text-slate-500">Relationship status</dt>
                    <dd><Badge className="bg-emerald-700 text-white">Verified</Badge></dd>
                  </div>
                  <div>
                    <dt className="text-slate-500">Linked at</dt>
                    <dd className="font-medium">{formatLinkedAt(selectedRelationship.linkedAtUtc)}</dd>
                  </div>
                </dl>
                <div className="rounded-lg border border-amber-200 bg-amber-50 p-4 text-sm text-amber-950">
                  Academic averages, attendance, study activity, upcoming assessments, and school messages are not returned by the current parent API.
                </div>
              </CardContent>
            </Card>
          )}
        </section>
      </div>
    </main>
  );
}
