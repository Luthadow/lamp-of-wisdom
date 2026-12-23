import React from 'react';
import { Card, CardHeader, CardTitle, CardDescription, CardContent } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Map, Activity, ArrowUpRight, ShieldCheck } from 'lucide-react';
import { Badge } from '@/components/ui/badge';

export default function DistrictGovernance() {
  return (
    <div className="space-y-6">
      <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
        <div>
          <h2 className="text-2xl font-bold tracking-tight text-[#11152B]">District Governance</h2>
          <p className="text-sm text-slate-500">Macro-level analytics and control for educational districts.</p>
        </div>
        <Button className="bg-[#44208C] hover:bg-[#33186B]">Add District Admin</Button>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium text-slate-500 flex items-center gap-2">
              <Map className="w-4 h-4" /> Active Districts
            </CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold text-[#11152B]">14</div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium text-slate-500 flex items-center gap-2">
              <Activity className="w-4 h-4" /> Overall District Engagement
            </CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold text-[#11152B]">76%</div>
            <p className="text-xs text-emerald-600 flex items-center mt-1">
              <ArrowUpRight className="w-3 h-3 mr-1" /> +3.2% vs last month
            </p>
          </CardContent>
        </Card>
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
        <Card className="bg-white">
          <CardHeader>
            <CardTitle>District Performance Matrix</CardTitle>
            <CardDescription>Average academic performance and platform usage across top districts.</CardDescription>
          </CardHeader>
          <CardContent>
            <div className="space-y-4">
              <div className="space-y-2">
                <div className="flex items-center justify-between text-sm">
                  <span className="font-medium">Tshwane South</span>
                  <span className="text-slate-500">82% Avg Performance</span>
                </div>
                <div className="w-full bg-slate-100 h-2 rounded-full">
                  <div className="bg-[#44208C] h-2 rounded-full w-[82%]"></div>
                </div>
              </div>
              <div className="space-y-2">
                <div className="flex items-center justify-between text-sm">
                  <span className="font-medium">Johannesburg Central</span>
                  <span className="text-slate-500">75% Avg Performance</span>
                </div>
                <div className="w-full bg-slate-100 h-2 rounded-full">
                  <div className="bg-[#C9A34E] h-2 rounded-full w-[75%]"></div>
                </div>
              </div>
              <div className="space-y-2">
                <div className="flex items-center justify-between text-sm">
                  <span className="font-medium">Ekurhuleni North</span>
                  <span className="text-slate-500">68% Avg Performance</span>
                </div>
                <div className="w-full bg-slate-100 h-2 rounded-full">
                  <div className="bg-emerald-600 h-2 rounded-full w-[68%]"></div>
                </div>
              </div>
            </div>
          </CardContent>
        </Card>

        <Card className="bg-emerald-50 border-emerald-200">
          <CardHeader>
            <CardTitle className="text-lg flex items-center gap-2 text-emerald-900">
              <ShieldCheck className="w-5 h-5" />
              District Data Privacy Enforced
            </CardTitle>
          </CardHeader>
          <CardContent className="text-sm text-emerald-800 space-y-4">
            <p><strong>POPIA Compliance Active:</strong> District Administrators are strictly sandboxed. They can only view aggregated data and student performance metrics for schools explicitly assigned to their district.</p>
            <div className="p-3 bg-white/60 rounded-lg border border-emerald-100">
              <p className="font-semibold text-emerald-900">Current Role Authorizations:</p>
              <ul className="list-disc pl-5 mt-2 space-y-1">
                <li>34 Active District Administrators</li>
                <li>0 Cross-District violations detected</li>
              </ul>
            </div>
          </CardContent>
        </Card>
      </div>
    </div>
  );
}