import React from 'react';
import { Card, CardHeader, CardTitle, CardDescription, CardContent } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Badge } from '@/components/ui/badge';
import { ShieldCheck, AlertTriangle } from 'lucide-react';

export default function PaymentProviderApproval() {
  return (
    <div className="space-y-6">
      <div>
        <h2 className="text-2xl font-bold tracking-tight text-[#11152B]">Payment Provider Verification</h2>
        <p className="text-sm text-slate-500">Launch Gate pre-flight check for PayFast and Ozow production APIs.</p>
      </div>

      <Card className="bg-white">
        <CardHeader>
          <CardTitle>API Key Verification Status</CardTitle>
          <CardDescription>Live credentials must be verified against the provider endpoints before launch.</CardDescription>
        </CardHeader>
        <CardContent className="space-y-4">
          <div className="p-4 border rounded-xl flex justify-between items-center bg-slate-50">
            <div>
              <div className="flex items-center gap-2">
                <h4 className="font-semibold text-[#11152B]">PayFast Production API</h4>
                <Badge variant="outline" className="bg-amber-50 text-amber-700 border-amber-200">Unverified</Badge>
              </div>
              <p className="text-sm text-slate-600 mt-1">Merchant ID and Passphrase require verification ping.</p>
            </div>
            <Button variant="outline" size="sm">Run Ping Test</Button>
          </div>

          <div className="p-4 border rounded-xl flex justify-between items-center bg-slate-50">
            <div>
              <div className="flex items-center gap-2">
                <h4 className="font-semibold text-[#11152B]">Ozow Production API</h4>
                <Badge variant="outline" className="bg-amber-50 text-amber-700 border-amber-200">Unverified</Badge>
              </div>
              <p className="text-sm text-slate-600 mt-1">Site Code and Private Key require verification ping.</p>
            </div>
            <Button variant="outline" size="sm">Run Ping Test</Button>
          </div>
        </CardContent>
      </Card>

      <div className="flex justify-end gap-3">
        <Button variant="outline">Cancel</Button>
        <Button className="bg-[#44208C] hover:bg-[#33186B]" disabled>Sign Off (Requires Verification)</Button>
      </div>
    </div>
  );
}