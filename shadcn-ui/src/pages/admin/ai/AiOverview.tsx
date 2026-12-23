import React from 'react';
import { Card, CardHeader, CardTitle, CardDescription, CardContent } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Badge } from '@/components/ui/badge';
import { Cpu, DollarSign, Activity, Zap } from 'lucide-react';

export default function AiOverview() {
  return (
    <div className="space-y-6">
      <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
        <div>
          <h2 className="text-2xl font-bold tracking-tight text-[#11152B]">AI & API Control Centre</h2>
          <p className="text-sm text-slate-500">Manage LLM providers, token expenditure, and generation limits.</p>
        </div>
        <Button className="bg-[#44208C] hover:bg-[#33186B]">Configure API Keys</Button>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium text-slate-500 flex items-center gap-2">
              <Cpu className="w-4 h-4" /> Total AI Requests (30d)
            </CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold text-[#11152B]">1.4M</div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium text-slate-500 flex items-center gap-2">
              <Zap className="w-4 h-4 text-amber-500" /> Avg Latency
            </CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold text-[#11152B]">1.2s</div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium text-slate-500 flex items-center gap-2">
              <DollarSign className="w-4 h-4 text-emerald-600" /> Estimated Cost (30d)
            </CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold text-[#11152B]">$1,245.80</div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium text-slate-500 flex items-center gap-2">
              <Activity className="w-4 h-4" /> Current Provider
            </CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-xl font-bold text-[#11152B] mt-1">OpenAI GPT-4o</div>
            <p className="text-xs text-slate-500">Primary routing active</p>
          </CardContent>
        </Card>
      </div>

      <Card className="bg-white">
        <CardHeader>
          <CardTitle>Model Configuration & Routing</CardTitle>
          <CardDescription>Determine which Language Models handle specific platform tasks.</CardDescription>
        </CardHeader>
        <CardContent>
          <div className="space-y-4">
            <div className="flex flex-col sm:flex-row items-start sm:items-center justify-between p-4 border rounded-xl bg-slate-50 gap-4">
              <div>
                <h4 className="font-semibold text-[#11152B]">Ralph & Melisa AI Tutors (Chat)</h4>
                <p className="text-sm text-slate-500 mt-1">Currently mapped to <strong>GPT-4o-mini</strong> for high speed and low cost.</p>
              </div>
              <Button variant="outline" size="sm">Change Model</Button>
            </div>

            <div className="flex flex-col sm:flex-row items-start sm:items-center justify-between p-4 border rounded-xl bg-slate-50 gap-4">
              <div>
                <h4 className="font-semibold text-[#11152B]">Question Paper & LaTeX Generator</h4>
                <p className="text-sm text-slate-500 mt-1">Currently mapped to <strong>Claude 3.5 Sonnet</strong> for advanced coding/markup accuracy.</p>
              </div>
              <Button variant="outline" size="sm">Change Model</Button>
            </div>

            <div className="flex flex-col sm:flex-row items-start sm:items-center justify-between p-4 border rounded-xl bg-slate-50 gap-4">
              <div>
                <div className="flex items-center gap-2">
                  <h4 className="font-semibold text-[#11152B]">Photo Solver & OCR</h4>
                  <Badge className="bg-emerald-100 text-emerald-800 hover:bg-emerald-100">Vision Capable</Badge>
                </div>
                <p className="text-sm text-slate-500 mt-1">Currently mapped to <strong>GPT-4o</strong> for visual reasoning.</p>
              </div>
              <Button variant="outline" size="sm">Change Model</Button>
            </div>
          </div>
        </CardContent>
      </Card>
    </div>
  );
}