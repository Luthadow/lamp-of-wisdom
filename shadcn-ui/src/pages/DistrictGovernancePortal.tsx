import { AlertCircle } from 'lucide-react';
import { Badge } from '@/components/ui/badge';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';
import LampOfWisdomLogo from '@/components/common/LampOfWisdomLogo';
import { useAuth } from '@/contexts/AuthContext';

export default function DistrictGovernancePortal() {
  const { user } = useAuth();

  return (
    <main className="mx-auto max-w-5xl space-y-6 p-4 text-[#11152B] sm:p-6">
      <header className="flex flex-col justify-between gap-4 border-b border-slate-200 pb-4 sm:flex-row sm:items-center">
        <div className="space-y-2">
          <div className="flex items-center gap-3">
            <LampOfWisdomLogo height={40} />
            <Badge variant="outline" className="border-amber-300 bg-amber-50 text-amber-950">
              Reporting unavailable
            </Badge>
          </div>
          <h1 className="text-2xl font-extrabold sm:text-3xl">District Governance</h1>
          <p className="max-w-2xl text-sm text-slate-600">
            District reporting requires verified district assignments and tenant-scoped academic records.
          </p>
        </div>
        {user?.name && (
          <p className="text-sm text-slate-600">
            Signed in as <span className="font-semibold text-[#11152B]">{user.name}</span>
          </p>
        )}
      </header>

      <Card>
        <CardHeader>
          <CardTitle className="flex items-center gap-2">
            <AlertCircle className="h-5 w-5 text-amber-600" />
            No authoritative district data is available
          </CardTitle>
          <CardDescription>
            The district reporting API is not configured for tenant-scoped data and persistence.
          </CardDescription>
        </CardHeader>
        <CardContent className="space-y-3 text-sm text-slate-600">
          <p>
            School rosters, learner totals, subject results, pass rates, and compliance determinations are not displayed
            because this application cannot currently verify them for your district.
          </p>
          <p>
            No example figures, school records, or compliance claims are being presented as live reporting.
          </p>
        </CardContent>
      </Card>
    </main>
  );
}
