import React, { useState } from 'react';
import { Card, CardHeader, CardTitle, CardDescription, CardContent } from '@/components/ui/card';
import { Switch } from '@/components/ui/switch';
import { Badge } from '@/components/ui/badge';
import { ShieldAlert, AlertTriangle, ShieldCheck } from 'lucide-react';

export default function LaunchGateOverview() {
  const [switches, setSwitches] = useState({
    subscriptionPayments: false,
    tutorPayouts: false,
    refunds: false,
    libraryPurchases: false,
    externalApis: false,
  });

  const toggleSwitch = (key: keyof typeof switches) => {
    // Force false in UI to reflect "BLOCKED" state policy for prototype
    setSwitches((prev) => ({ ...prev, [key]: false }));
    alert("Commercial Launch Gate is STRICTLY BLOCKED by platform policy. Final Owner Approval required to toggle.");
  };

  return (
    <div className="space-y-6">
      <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
        <div>
          <h2 className="text-2xl font-bold tracking-tight text-[#11152B]">Launch Gate Overview</h2>
          <p className="text-sm text-slate-500">Manage the 5 commercial activation master switches.</p>
        </div>
        <Badge variant="destructive" className="bg-red-100 text-red-800 border-red-200 py-1.5 px-3">
          <ShieldAlert className="w-4 h-4 mr-1.5" /> STRICTLY BLOCKED
        </Badge>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
        <Card className="bg-white">
          <CardHeader>
            <CardTitle className="text-lg flex items-center gap-2">
              <AlertTriangle className="w-5 h-5 text-amber-500" />
              Master Activation Switches
            </CardTitle>
            <CardDescription>All commercial switches remain blocked until final owner sign-off.</CardDescription>
          </CardHeader>
          <CardContent className="space-y-4">
            <div className="flex items-center justify-between p-3 border rounded-xl bg-slate-50">
              <div>
                <div className="font-semibold text-sm">Live Subscription Payments</div>
                <div className="text-xs text-slate-500">Enable PayFast & Ozow production billing</div>
              </div>
              <Switch checked={switches.subscriptionPayments} onCheckedChange={() => toggleSwitch('subscriptionPayments')} />
            </div>

            <div className="flex items-center justify-between p-3 border rounded-xl bg-slate-50">
              <div>
                <div className="font-semibold text-sm">Tutor Wallet Payouts</div>
                <div className="text-xs text-slate-500">Enable real bank transfers to tutors</div>
              </div>
              <Switch checked={switches.tutorPayouts} onCheckedChange={() => toggleSwitch('tutorPayouts')} />
            </div>

            <div className="flex items-center justify-between p-3 border rounded-xl bg-slate-50">
              <div>
                <div className="font-semibold text-sm">Automated Refunds</div>
                <div className="text-xs text-slate-500">Enable automated API refunds to clients</div>
              </div>
              <Switch checked={switches.refunds} onCheckedChange={() => toggleSwitch('refunds')} />
            </div>

            <div className="flex items-center justify-between p-3 border rounded-xl bg-slate-50">
              <div>
                <div className="font-semibold text-sm">Digital Library Purchases</div>
                <div className="text-xs text-slate-500">Enable single-title book transactions</div>
              </div>
              <Switch checked={switches.libraryPurchases} onCheckedChange={() => toggleSwitch('libraryPurchases')} />
            </div>

            <div className="flex items-center justify-between p-3 border rounded-xl bg-slate-50">
              <div>
                <div className="font-semibold text-sm">3rd-Party Live APIs</div>
                <div className="text-xs text-slate-500">Production AI and SMS billing integration</div>
              </div>
              <Switch checked={switches.externalApis} onCheckedChange={() => toggleSwitch('externalApis')} />
            </div>
          </CardContent>
        </Card>

        <Card className="bg-emerald-50 border-emerald-200">
          <CardHeader>
            <CardTitle className="text-lg flex items-center gap-2 text-emerald-900">
              <ShieldCheck className="w-5 h-5" />
              Safety Protocols Active
            </CardTitle>
          </CardHeader>
          <CardContent className="text-sm text-emerald-800 space-y-4">
            <p>The platform is currently operating in <strong>Safe Mode</strong>.</p>
            <ul className="list-disc pl-5 space-y-2">
              <li>All payments are routed to Sandbox gateways.</li>
              <li>Tutor earnings are simulated in test wallets.</li>
              <li>External APIs (OpenAI, Postmark) use development keys or strict rate-limits.</li>
            </ul>
            <p className="font-semibold mt-4">Required Action:</p>
            <p>Complete all Launch Requirements sign-offs before these switches can be unlocked by the Platform Owner.</p>
          </CardContent>
        </Card>
      </div>
    </div>
  );
}
