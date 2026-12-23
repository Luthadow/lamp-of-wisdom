import React from 'react';
import { Card, CardHeader, CardTitle, CardDescription, CardContent } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { DollarSign } from 'lucide-react';

interface Props {
  title: string;
  description: string;
  metricLabel: string;
  metricValue: string;
}

export default function GenericFinanceSettings({ title, description, metricLabel, metricValue }: Props) {
  return (
    <div className="space-y-6">
      <div>
        <h2 className="text-2xl font-bold tracking-tight text-[#11152B]">{title}</h2>
        <p className="text-sm text-slate-500">{description}</p>
      </div>

      <Card className="bg-white max-w-2xl">
        <CardHeader>
          <CardTitle className="flex items-center gap-2">
            <DollarSign className="h-5 w-5 text-[#44208C]" />
            {metricLabel}
          </CardTitle>
          <CardDescription>Real-time financial data ledger.</CardDescription>
        </CardHeader>
        <CardContent>
          <div className="text-4xl font-bold text-[#11152B]">{metricValue}</div>
          <div className="mt-6 flex gap-3">
            <Button className="bg-[#44208C] hover:bg-[#33186B]">Export CSV Ledger</Button>
            <Button variant="outline">Sync with Payment Provider</Button>
          </div>
        </CardContent>
      </Card>
    </div>
  );
}