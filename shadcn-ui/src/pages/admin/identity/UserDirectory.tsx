import { useEffect, useState } from 'react';
import { ChevronLeft, ChevronRight, Search } from 'lucide-react';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Input } from '@/components/ui/input';
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from '@/components/ui/table';
import { apiFetch, apiUrl } from '@/lib/api';

const PAGE_SIZE = 50;

interface DirectoryUser {
  userId: string;
  displayName: string;
  email: string | null;
  platformRole: string;
  accountStatus: string;
  createdAtUtc: string;
}

interface UserDirectoryResponse {
  offset: number;
  limit: number;
  totalCount: number;
  users: DirectoryUser[];
}

function statusVariant(status: string): 'default' | 'destructive' | 'secondary' {
  if (status === 'ACTIVE') return 'default';
  if (status === 'SUSPENDED') return 'destructive';
  return 'secondary';
}

export default function UserDirectory() {
  const [search, setSearch] = useState('');
  const [offset, setOffset] = useState(0);
  const [directory, setDirectory] = useState<UserDirectoryResponse | null>(null);
  const [loading, setLoading] = useState(false);
  const [loadError, setLoadError] = useState<string | null>(null);

  useEffect(() => {
    const controller = new AbortController();
    const loadUsers = async () => {
      setLoading(true);
      setLoadError(null);
      const query = new URLSearchParams({ limit: String(PAGE_SIZE), offset: String(offset) });
      if (search.trim()) query.set('search', search.trim());

      try {
        const response = await apiFetch(apiUrl(`/api/v1/admin/identity/users?${query.toString()}`), {
          signal: controller.signal
        });
        if (!response.ok) {
          throw new Error(`User directory request failed with HTTP ${response.status}.`);
        }

        setDirectory(await response.json() as UserDirectoryResponse);
      } catch (error) {
        if (controller.signal.aborted) return;
        setDirectory(null);
        setLoadError(error instanceof Error ? error.message : 'User directory data is unavailable.');
      } finally {
        if (!controller.signal.aborted) setLoading(false);
      }
    };

    void loadUsers();
    return () => controller.abort();
  }, [offset, search]);

  const users = directory?.users ?? [];
  const canGoBack = offset > 0;
  const canGoForward = directory !== null && offset + users.length < directory.totalCount;

  return (
    <div className="space-y-6">
      <div>
        <h2 className="text-2xl font-bold text-slate-800">User Directory</h2>
        <p className="text-sm text-slate-500">Search persisted platform identities and account states.</p>
      </div>

      {loadError && (
        <div role="alert" className="rounded-lg border border-amber-300 bg-amber-50 p-4 text-sm text-amber-900">
          User directory data could not be loaded: {loadError}
        </div>
      )}

      <Card>
        <CardHeader>
          <CardTitle>Users {directory ? `(${directory.totalCount})` : ''}</CardTitle>
          <div className="relative mt-2 max-w-md">
            <Search className="absolute left-3 top-2.5 h-4 w-4 text-slate-400" />
            <Input
              placeholder="Search by name, email, role, or status..."
              className="pl-9"
              value={search}
              onChange={(event) => {
                setSearch(event.target.value);
                setOffset(0);
              }}
            />
          </div>
        </CardHeader>
        <CardContent>
          <Table>
            <TableHeader>
              <TableRow>
                <TableHead>Name</TableHead>
                <TableHead>Email</TableHead>
                <TableHead>Role</TableHead>
                <TableHead>Status</TableHead>
                <TableHead>Created</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {users.map((user) => (
                <TableRow key={user.userId}>
                  <TableCell className="font-medium">{user.displayName || 'Name not set'}</TableCell>
                  <TableCell>{user.email ?? '—'}</TableCell>
                  <TableCell>{user.platformRole}</TableCell>
                  <TableCell>
                    <Badge variant={statusVariant(user.accountStatus)}>{user.accountStatus}</Badge>
                  </TableCell>
                  <TableCell>{new Date(user.createdAtUtc).toLocaleDateString()}</TableCell>
                </TableRow>
              ))}
              {!loading && users.length === 0 && (
                <TableRow>
                  <TableCell colSpan={5} className="py-6 text-center text-slate-500">
                    {loadError ? 'User records are unavailable.' : 'No users match this search.'}
                  </TableCell>
                </TableRow>
              )}
              {loading && users.length === 0 && (
                <TableRow>
                  <TableCell colSpan={5} role="status" className="py-6 text-center text-slate-500">
                    Loading users…
                  </TableCell>
                </TableRow>
              )}
            </TableBody>
          </Table>
          <div className="mt-4 flex items-center justify-between">
            <p className="text-sm text-slate-500">
              {directory && directory.totalCount > 0
                ? `Showing ${offset + 1}–${offset + users.length} of ${directory.totalCount}`
                : 'No records'}
            </p>
            <div className="flex gap-2">
              <Button
                variant="outline"
                size="sm"
                onClick={() => setOffset(Math.max(0, offset - PAGE_SIZE))}
                disabled={!canGoBack || loading}
              >
                <ChevronLeft className="mr-1 h-4 w-4" /> Previous
              </Button>
              <Button
                variant="outline"
                size="sm"
                onClick={() => setOffset(offset + PAGE_SIZE)}
                disabled={!canGoForward || loading}
              >
                Next <ChevronRight className="ml-1 h-4 w-4" />
              </Button>
            </div>
          </div>
        </CardContent>
      </Card>
    </div>
  );
}
