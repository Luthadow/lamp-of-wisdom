import React, { useState } from 'react';
import { Card, CardHeader, CardTitle, CardDescription, CardContent } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { CheckCircle2, Circle } from 'lucide-react';
import { Badge } from '@/components/ui/badge';

type Requirement = {
  id: string;
  title: string;
  description: string;
  status: 'pending' | 'approved';
  approvedBy?: string;
  approvedAt?: string;
};

const INITIAL_REQS: Requirement[] = [
  { id: 'payment', title: 'Payment Provider Verification', description: 'Confirm production API keys for PayFast and Ozow.', status: 'pending' },
  { id: 'recurring', title: 'Recurring Payment Tests', description: 'Verify monthly subscription chron jobs.', status: 'pending' },
  { id: 'refunds', title: 'Refund & Reconciliation Tests', description: 'Verify refund ledger atomicity.', status: 'pending' },
  { id: 'payout', title: 'Tutor Payout Readiness', description: 'Confirm banking integration for weekly payouts.', status: 'pending' },
  { id: 'security', title: 'Security & Privacy Approval', description: 'Complete final POPIA compliance audit.', status: 'pending' },
  { id: 'backup', title: 'Backup & Recovery Approval', description: 'Validate zero-data-loss PostgreSQL restore.', status: 'pending' },
  { id: 'owner', title: 'Final Owner Approval', description: 'Executive sign-off to unlock Commercial Launch Gate.', status: 'pending' },
];

export default function LaunchRequirements() {
  const [requirements, setRequirements] = useState<Requirement[]>(INITIAL_REQS);

  const toggleApproval = (id: string) => {
    setRequirements((prev) =>
      prev.map(req => {
        if (req.id === id) {
          const isApproving = req.status === 'pending';
          return {
            ...req,
            status: isApproving ? 'approved' : 'pending',
            approvedBy: isApproving ? 'Platform Owner' : undefined,
            approvedAt: isApproving ? new Date().toLocaleString() : undefined,
          };
        }
        return req;
      })
    );
  };

  const progress = Math.round((requirements.filter(r => r.status === 'approved').length / requirements.length) * 100);

  return (
    <div className="space-y-6">
      <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
        <div>
          <h2 className="text-2xl font-bold tracking-tight text-[#11152B]">Launch Requirements</h2>
          <p className="text-sm text-slate-500">Sign off on pre-flight checks to unlock commercial operations.</p>
        </div>
        <div className="flex items-center gap-3 bg-white px-4 py-2 rounded-xl border shadow-sm">
          <span className="text-sm font-semibold text-slate-700">Readiness:</span>
          <Badge variant={progress === 100 ? 'default' : 'secondary'} className={progress === 100 ? 'bg-emerald-600' : ''}>
            {progress}%
          </Badge>
        </div>
      </div>

      <Card className="bg-white">
        <CardHeader>
          <CardTitle>Pre-Flight Checklist</CardTitle>
          <CardDescription>All items must be signed off to activate the platform.</CardDescription>
        </CardHeader>
        <CardContent className="space-y-3">
          {requirements.map((req) => (
            <div key={req.id} className={`p-4 border rounded-xl flex items-center justify-between transition-colors ${req.status === 'approved' ? 'bg-emerald-50 border-emerald-200' : 'bg-slate-50'}`}>
              <div className="flex items-start gap-3">
                {req.status === 'approved' ? (
                  <CheckCircle2 className="w-5 h-5 text-emerald-600 mt-0.5" />
                ) : (
                  <Circle className="w-5 h-5 text-slate-400 mt-0.5" />
                )}
                <div>
                  <div className={`font-semibold text-sm ${req.status === 'approved' ? 'text-emerald-900' : 'text-slate-800'}`}>
                    {req.title}
                  </div>
                  <div className="text-xs text-slate-500">{req.description}</div>
                  {req.status === 'approved' && (
                    <div className="text-[10px] text-emerald-700 mt-1 font-mono">
                      Signed off by {req.approvedBy} at {req.approvedAt}
                    </div>
                  )}
                </div>
              </div>
              <Button
                variant={req.status === 'approved' ? 'outline' : 'default'}
                size="sm"
                className={req.status === 'approved' ? 'text-xs' : 'bg-[#44208C] hover:bg-[#33186B] text-xs'}
                onClick={() => toggleApproval(req.id)}
              >
                {req.status === 'approved' ? 'Revoke' : 'Sign Off'}
              </Button>
            </div>
          ))}
        </CardContent>
      </Card>
    </div>
  );
}
