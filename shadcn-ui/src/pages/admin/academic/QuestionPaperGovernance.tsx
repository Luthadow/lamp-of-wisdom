import React from 'react';
import { Card, CardHeader, CardTitle, CardDescription, CardContent } from '@/components/ui/card';
import { Badge } from '@/components/ui/badge';
import { FileText, FileCheck2, AlertCircle } from 'lucide-react';
import { Button } from '@/components/ui/button';

export default function QuestionPaperGovernance() {
  return (
    <div className="space-y-6">
      <div>
        <h2 className="text-2xl font-bold tracking-tight text-[#11152B]">Question Paper Governance</h2>
        <p className="text-sm text-slate-500">Oversight and quality control for AI-generated examination materials.</p>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
        <Card className="bg-white">
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium text-slate-500 flex items-center gap-2">
              <FileText className="w-4 h-4" /> Papers Generated (30d)
            </CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold text-[#11152B]">14,285</div>
          </CardContent>
        </Card>

        <Card className="bg-white">
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium text-slate-500 flex items-center gap-2">
              <FileCheck2 className="w-4 h-4 text-emerald-600" /> Passed Formatting Checks
            </CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold text-[#11152B]">99.2%</div>
          </CardContent>
        </Card>

        <Card className="bg-white">
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium text-slate-500 flex items-center gap-2">
              <AlertCircle className="w-4 h-4 text-amber-500" /> Flagged for Review
            </CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold text-[#11152B]">112</div>
          </CardContent>
        </Card>
      </div>

      <Card className="bg-white">
        <CardHeader>
          <CardTitle>Generation Pipeline Configuration</CardTitle>
          <CardDescription>Global parameters for the LaTeX and Markdown compilation engine.</CardDescription>
        </CardHeader>
        <CardContent className="space-y-6">
           <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
             <div className="p-4 border rounded-xl bg-slate-50 space-y-2">
               <div className="font-semibold text-sm">Primary LLM Engine</div>
               <div className="text-xs text-slate-500">The model responsible for question generation and cognitive level mapping.</div>
               <Badge className="bg-blue-100 text-blue-800 hover:bg-blue-100 mt-2">GPT-4o (Strict Schema)</Badge>
             </div>

             <div className="p-4 border rounded-xl bg-slate-50 space-y-2">
               <div className="font-semibold text-sm">Document Compiler</div>
               <div className="text-xs text-slate-500">The engine converting Markdown/LaTeX arrays into final PDF artifacts.</div>
               <Badge className="bg-purple-100 text-purple-800 hover:bg-purple-100 mt-2">Lamp Tectonic v2.1</Badge>
             </div>
           </div>

           <div className="flex items-center justify-end border-t pt-4">
             <Button variant="outline" className="mr-2">Flush Compilation Cache</Button>
             <Button className="bg-[#44208C] hover:bg-[#33186B]">Update Global Settings</Button>
           </div>
        </CardContent>
      </Card>
    </div>
  );
}