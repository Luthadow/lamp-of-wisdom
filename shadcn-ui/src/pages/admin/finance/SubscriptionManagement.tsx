import { AlertCircle } from 'lucide-react';
import { Alert, AlertDescription, AlertTitle } from '@/components/ui/alert';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';

export default function SubscriptionManagement() {
  return (
    <div className="space-y-6">
      <div>
        <h2 className="text-2xl font-bold text-[#11152B]">Subscription Management</h2>
        <p className="text-sm text-slate-500">Subscription reporting requires verified, durable transaction records.</p>
      </div>

      <Card>
        <CardHeader>
          <CardTitle>No authoritative subscription records available</CardTitle>
          <CardDescription>
            Subscription history and financial metrics cannot be verified from the current backend.
          </CardDescription>
        </CardHeader>
        <CardContent className="space-y-4">
          <Alert>
            <AlertCircle className="h-4 w-4" />
            <AlertTitle>Subscription reporting is unavailable</AlertTitle>
            <AlertDescription>
              Subscriber details, plan status, monthly recurring revenue, active counts, and churn are not shown because
              a durable subscription and payment ledger is not configured.
            </AlertDescription>
          </Alert>
          <p className="text-sm text-slate-600">
            Export and filtering controls are unavailable because there is no verified subscription dataset to act on.
            Payment activation remains disabled.
          </p>
        </CardContent>
      </Card>
    </div>
  );
}
