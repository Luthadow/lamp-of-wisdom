import React from 'react';
import { Card, CardHeader, CardTitle, CardDescription, CardContent } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Badge } from '@/components/ui/badge';
import { CheckCircle2, ShieldAlert } from 'lucide-react';

interface Props {
  title: string;
  description: string;
  checkType: string;
  details: string;
  status?: 'Pending' | 'Approved';
}

export default function GenericLaunchApproval({ title, description, checkType, details, status = 'Pending' }: Props) {
  return (
    <div className="space-y-6">
      <div className="flex justify-between items-start">
        <div>
          <h2 className="text-2xl font-bold tracking-tight text-[#11152B]">{title}</h2>
          <p className="text-sm text-slate-500">{description}</p>
        </div>
        <Badge variant={status === 'Approved' ? 'default' : 'destructive'} className={status === 'Approved' ? 'bg-emerald-600' : 'bg-amber-100 text-amber-800'}>
          {status === 'Approved' ? <CheckCircle2 className="w-3 h-3 mr-1"/> : <ShieldAlert className="w-3 h-3 mr-1"/>}
          {status}
        </Badge>
      </div>

      <Card className="bg-white">
        <CardHeader>
          <CardTitle>Launch Protocol: {checkType}</CardTitle>
          <CardDescription>Strict enforcement policy rules.</CardDescription>
        </CardHeader>
        <CardContent>
          <div className="p-6 border-2 border-dashed rounded-xl bg-slate-50 text-slate-600 text-sm">
            {details}
          </div>
        </CardContent>
      </Card>

      <div className="flex justify-end gap-3">
        <Button variant="outline">Run Automated Tests</Button>
        <Button className="bg-[#44208C] hover:bg-[#33186B]">Sign Off Requirement</Button>
      </div>
    </div>
  );
}