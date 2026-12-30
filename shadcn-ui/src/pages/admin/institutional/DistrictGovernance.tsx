import { AlertCircle } from 'lucide-react';
import { Alert, AlertDescription, AlertTitle } from '@/components/ui/alert';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';

export default function DistrictGovernance() {
  return (
    <div className="space-y-6">
      <div>
        <h2 className="text-2xl font-bold tracking-tight text-[#11152B]">District Governance</h2>
        <p className="text-sm text-slate-500">District administration and reporting status.</p>
      </div>

      <Card>
        <CardHeader>
          <CardTitle>District workflows unavailable</CardTitle>
          <CardDescription>
            No authoritative district directory, assignment workflow, or district analytics API is configured.
          </CardDescription>
        </CardHeader>
        <CardContent>
          <Alert>
            <AlertCircle className="h-4 w-4" />
            <AlertTitle>District data is not verified</AlertTitle>
            <AlertDescription>
              District counts, engagement metrics, performance comparisons, administrator totals, and privacy-control
              status are not displayed because there is no persisted source to verify them. Adding district
              administrators is also unavailable until an authorized assignment workflow exists.
            </AlertDescription>
          </Alert>
        </CardContent>
      </Card>
    </div>
  );
}
