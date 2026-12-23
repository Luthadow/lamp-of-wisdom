import React from 'react';
import { Card, CardHeader, CardTitle, CardDescription, CardContent, CardFooter } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Checkbox } from '@/components/ui/checkbox';
import { KeyRound, AlertTriangle } from 'lucide-react';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';

export default function FinalOwnerApproval() {
  return (
    <div className="space-y-6">
      <div>
        <h2 className="text-2xl font-bold tracking-tight text-[#11152B]">Final Owner Approval</h2>
        <p className="text-sm text-slate-500">The final cryptographic sign-off to unlock the commercial launch gate.</p>
      </div>

      <div className="bg-red-50 border-l-4 border-red-600 p-4 rounded-r-xl text-red-900 text-sm flex items-start gap-3">
        <AlertTriangle className="w-5 h-5 shrink-0 mt-0.5" />
        <div>
          <strong className="block mb-1">Point of No Return</strong>
          Executing this approval will push the platform from Sandbox mode into Production mode. Real fiat currency will be captured, and actual legal liabilities will apply.
        </div>
      </div>

      <Card className="bg-white border-2 border-[#44208C]/20 shadow-lg">
        <CardHeader className="bg-slate-50 border-b">
          <CardTitle className="flex items-center gap-2">
            <KeyRound className="w-5 h-5 text-[#44208C]" />
            Cryptographic Sign-Off
          </CardTitle>
          <CardDescription>All 6 preceding launch requirements must be approved before this form activates.</CardDescription>
        </CardHeader>
        <CardContent className="space-y-6 pt-6 opacity-60 pointer-events-none">

          <div className="space-y-4">
            <div className="flex items-start space-x-2">
              <Checkbox id="terms1" />
              <div className="grid gap-1.5 leading-none">
                <label htmlFor="terms1" className="text-sm font-medium leading-none peer-disabled:cursor-not-allowed peer-disabled:opacity-70">
                  I confirm that all financial integrations have been verified.
                </label>
              </div>
            </div>
            <div className="flex items-start space-x-2">
              <Checkbox id="terms2" />
              <div className="grid gap-1.5 leading-none">
                <label htmlFor="terms2" className="text-sm font-medium leading-none peer-disabled:cursor-not-allowed peer-disabled:opacity-70">
                  I assume legal responsibility for the live deployment of this platform.
                </label>
              </div>
            </div>
          </div>

          <div className="space-y-2 pt-4 border-t">
            <Label htmlFor="master-password">Owner Master Password</Label>
            <Input id="master-password" type="password" placeholder="Enter your super-admin password..." className="max-w-md" />
          </div>

        </CardContent>
        <CardFooter className="bg-slate-50 border-t flex justify-end gap-3 py-4">
           <div className="text-xs text-slate-500 mr-auto mt-2">Locked: 6/6 prerequisites missing.</div>
           <Button variant="outline">Cancel</Button>
           <Button className="bg-red-600 hover:bg-red-700" disabled>Unlock Commercial Gates</Button>
        </CardFooter>
      </Card>
    </div>
  );
}