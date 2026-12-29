import { useEffect, useState } from 'react';
import { Building, Search } from 'lucide-react';
import { Badge } from '@/components/ui/badge';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';
import { Input } from '@/components/ui/input';
import { Button } from '@/components/ui/button';
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from '@/components/ui/table';
import { apiFetch, apiUrl } from '@/lib/api';

interface InstitutionRecord {
  institutionId: string;
  name: string;
  institutionType: string;
  registrationNumber: string | null;
  status: string;
  learnersWithActiveSubjectEnrollments: number;
}

interface InstitutionDirectory {
  totalCount: number;
  institutions: InstitutionRecord[];
}

const PAGE_SIZE = 50;

export default function SchoolCommandCentre() {
  const [search, setSearch] = useState('');
  const [offset, setOffset] = useState(0);
  const [directory, setDirectory] = useState<InstitutionDirectory | null>(null);
  const [loading, setLoading] = useState(true);
  const [loadError, setLoadError] = useState<string | null>(null);

  useEffect(() => {
    let cancelled = false;
    const timer = window.setTimeout(() => {
      const load = async () => {
        setLoading(true);
        setLoadError(null);
        const query = new URLSearchParams({
          limit: String(PAGE_SIZE),
          offset: String(offset),
        });
        if (search.trim()) query.set('search', search.trim());

        try {
          const response = await apiFetch(apiUrl(`/api/v1/admin/institutions?${query.toString()}`));
          if (!response.ok) {
            throw new Error(`Institution directory request failed with HTTP ${response.status}.`);
          }
          const result = await response.json() as InstitutionDirectory;
          if (!cancelled) setDirectory(result);
        } catch (error) {
          if (!cancelled) {
            setDirectory(null);
            setLoadError(error instanceof Error ? error.message : 'Institution directory is unavailable.');
          }
        } finally {
          if (!cancelled) setLoading(false);
        }
      };

      void load();
    }, 250);

    return () => {
      cancelled = true;
      window.clearTimeout(timer);
    };
  }, [offset, search]);

  const institutions = directory?.institutions ?? [];
  const totalCount = directory?.totalCount ?? 0;

  return (
    <div className="space-y-6">
      <div>
        <h2 className="text-2xl font-bold tracking-tight text-[#11152B]">School Command Centre</h2>
        <p className="text-sm text-slate-500">Read-only institution directory from the platform records.</p>
      </div>

      <div role="status" className="rounded-lg border border-amber-300 bg-amber-50 p-4 text-sm text-amber-900">
        School onboarding and institution edits are unavailable until a verified approval workflow is implemented.
      </div>

      {loadError && (
        <div role="alert" className="rounded-lg border border-red-300 bg-red-50 p-4 text-sm text-red-800">
          Institution records could not be loaded: {loadError}
        </div>
      )}

      <Card>
        <CardHeader>
          <div className="flex flex-col justify-between gap-4 sm:flex-row">
            <div>
              <CardTitle className="flex items-center gap-2">
                <Building className="h-5 w-5 text-[#44208C]" />
                Institution Directory
              </CardTitle>
              <CardDescription>
                {loading ? 'Loading authoritative institution records…' : `${totalCount.toLocaleString()} institutions`}
              </CardDescription>
            </div>
            <div className="relative w-full sm:w-72">
              <Search className="absolute left-2.5 top-2.5 h-4 w-4 text-slate-500" />
              <Input
                placeholder="Search name, type, or status"
                className="pl-9 bg-slate-50"
                value={search}
                onChange={(event) => {
                  setSearch(event.target.value);
                  setOffset(0);
                }}
              />
            </div>
          </div>
        </CardHeader>
        <CardContent>
          <div className="rounded-md border">
            <Table>
              <TableHeader className="bg-slate-50">
                <TableRow>
                  <TableHead>Institution ID</TableHead>
                  <TableHead>Institution</TableHead>
                  <TableHead>Type</TableHead>
                  <TableHead>Learners with active subject enrolments</TableHead>
                  <TableHead>Status</TableHead>
                </TableRow>
              </TableHeader>
              <TableBody>
                {institutions.map((institution) => (
                  <TableRow key={institution.institutionId}>
                    <TableCell className="font-mono text-xs text-slate-600">
                      {institution.registrationNumber || institution.institutionId}
                    </TableCell>
                    <TableCell className="font-medium text-[#11152B]">{institution.name}</TableCell>
                    <TableCell>{institution.institutionType || 'Not recorded'}</TableCell>
                    <TableCell>{institution.learnersWithActiveSubjectEnrollments.toLocaleString()}</TableCell>
                    <TableCell><Badge variant="outline">{institution.status}</Badge></TableCell>
                  </TableRow>
                ))}
                {!loading && institutions.length === 0 && (
                  <TableRow>
                    <TableCell colSpan={5} className="py-8 text-center text-slate-500">
                      {loadError ? 'Institution records are unavailable.' : 'No institutions match this search.'}
                    </TableCell>
                  </TableRow>
                )}
              </TableBody>
            </Table>
          </div>
          <div className="mt-4 flex items-center justify-between">
            <span className="text-xs text-slate-500">
              {totalCount === 0 ? 'No records' : `Showing ${offset + 1}–${Math.min(offset + institutions.length, totalCount)} of ${totalCount}`}
            </span>
            <div className="flex gap-2">
              <Button
                variant="outline"
                size="sm"
                onClick={() => setOffset(Math.max(0, offset - PAGE_SIZE))}
                disabled={loading || offset === 0}
              >
                Previous
              </Button>
              <Button
                variant="outline"
                size="sm"
                onClick={() => setOffset(offset + PAGE_SIZE)}
                disabled={loading || offset + PAGE_SIZE >= totalCount}
              >
                Next
              </Button>
            </div>
          </div>
        </CardContent>
      </Card>
    </div>
  );
}
