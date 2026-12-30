import { useCallback, useEffect, useState } from 'react';
import { Activity, RefreshCw, Users, Video } from 'lucide-react';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';
import { apiFetch, apiUrl } from '@/lib/api';

interface ClassroomSession {
  sessionId: string;
  subjectName: string;
  grade: number;
  academicYear: number;
  title: string;
  status: string;
  startsAtUtc: string;
  durationMinutes: number;
  maxLearners: number;
  admittedLearnerCount: number;
}

async function getSessions(): Promise<ClassroomSession[]> {
  const response = await apiFetch(apiUrl('/api/v1/classroom/sessions'));
  if (!response.ok) {
    throw new Error(`Classroom monitoring request failed with HTTP ${response.status}.`);
  }

  return response.json() as Promise<ClassroomSession[]>;
}

export default function ActiveClassrooms() {
  const [sessions, setSessions] = useState<ClassroomSession[]>([]);
  const [loading, setLoading] = useState(false);
  const [loadError, setLoadError] = useState<string | null>(null);

  const refresh = useCallback(async () => {
    setLoading(true);
    setLoadError(null);
    try {
      setSessions(await getSessions());
    } catch (error) {
      setSessions([]);
      setLoadError(error instanceof Error ? error.message : 'Classroom monitoring data is unavailable.');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    void refresh();
  }, [refresh]);

  const liveSessions = sessions.filter((session) => session.status === 'LIVE');
  const admittedLearners = sessions.reduce((count, session) => count + session.admittedLearnerCount, 0);

  return (
    <div className="space-y-6">
      <div className="flex flex-wrap items-start justify-between gap-4">
        <div>
          <h2 className="text-2xl font-bold tracking-tight text-[#11152B]">Active Live Classrooms</h2>
          <p className="text-sm text-slate-500">Scheduled and live sessions reported by the classroom service.</p>
        </div>
        <Button variant="outline" onClick={() => void refresh()} disabled={loading}>
          <RefreshCw className={`mr-2 h-4 w-4 ${loading ? 'animate-spin' : ''}`} />
          Refresh
        </Button>
      </div>

      {loadError && (
        <div role="alert" className="rounded-lg border border-amber-300 bg-amber-50 p-4 text-sm text-amber-900">
          Classroom data could not be loaded: {loadError}
        </div>
      )}

      <div className="grid grid-cols-1 gap-6 md:grid-cols-3">
        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="flex items-center gap-2 text-sm font-medium text-slate-500">
              <Video className="h-4 w-4" /> Live Rooms
            </CardTitle>
          </CardHeader>
          <CardContent className="text-3xl font-bold text-[#11152B]">{liveSessions.length}</CardContent>
        </Card>
        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="flex items-center gap-2 text-sm font-medium text-slate-500">
              <Activity className="h-4 w-4" /> Scheduled or Live
            </CardTitle>
          </CardHeader>
          <CardContent className="text-3xl font-bold text-[#11152B]">{sessions.length}</CardContent>
        </Card>
        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="flex items-center gap-2 text-sm font-medium text-slate-500">
              <Users className="h-4 w-4" /> Admitted Learners
            </CardTitle>
          </CardHeader>
          <CardContent className="text-3xl font-bold text-[#11152B]">{admittedLearners}</CardContent>
        </Card>
      </div>

      <Card>
        <CardHeader>
          <CardTitle>Sessions</CardTitle>
          <CardDescription>Session and admission counts from the persisted classroom workflow.</CardDescription>
        </CardHeader>
        <CardContent>
          {loading && sessions.length === 0 ? (
            <p role="status" className="text-sm text-slate-500">Loading classroom sessions…</p>
          ) : sessions.length === 0 ? (
            <p className="rounded-lg border border-dashed p-6 text-center text-sm text-slate-500">
              No scheduled or live classroom sessions were returned.
            </p>
          ) : (
            <div className="space-y-3">
              {sessions.map((session) => (
                <div
                  key={session.sessionId}
                  className="flex flex-col justify-between gap-3 rounded-xl border bg-slate-50 p-4 sm:flex-row sm:items-center"
                >
                  <div className="space-y-1">
                    <div className="flex flex-wrap items-center gap-2">
                      <h3 className="font-semibold text-[#11152B]">{session.title}</h3>
                      <Badge variant="outline">{session.status}</Badge>
                    </div>
                    <p className="text-sm text-slate-600">
                      {session.subjectName} · Grade {session.grade} · {session.academicYear}
                    </p>
                    <p className="text-xs text-slate-500">
                      Starts {new Date(session.startsAtUtc).toLocaleString()} · {session.durationMinutes} minutes
                    </p>
                  </div>
                  <div className="text-sm text-slate-600">
                    {session.admittedLearnerCount} admitted · capacity {session.maxLearners}
                  </div>
                </div>
              ))}
            </div>
          )}
        </CardContent>
      </Card>
    </div>
  );
}
