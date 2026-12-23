import React, { useState } from 'react';
import { Card, CardHeader, CardTitle, CardDescription, CardContent } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Switch } from '@/components/ui/switch';
import { GraduationCap, ShieldCheck, Download } from 'lucide-react';
import { Badge } from '@/components/ui/badge';

export default function CurriculumFrameworks() {
  const [frameworks, setFrameworks] = useState([
    { id: 'caps', name: 'CAPS (National Curriculum)', region: 'South Africa', active: true, subjects: 42, lastUpdated: '2023-11-15' },
    { id: 'ieb', name: 'IEB (Independent Examinations Board)', region: 'South Africa', active: true, subjects: 38, lastUpdated: '2024-01-10' },
    { id: 'cambridge', name: 'Cambridge IGCSE / AS / A Levels', region: 'Global', active: false, subjects: 55, lastUpdated: '2023-08-22' },
    { id: 'zimsec', name: 'ZIMSEC (O/A Level)', region: 'Zimbabwe', active: false, subjects: 28, lastUpdated: '2022-12-05' },
  ]);

  const toggleFramework = (id: string) => {
    setFrameworks(prev => prev.map(f => f.id === id ? { ...f, active: !f.active } : f));
  };

  return (
    <div className="space-y-6">
      <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
        <div>
          <h2 className="text-2xl font-bold tracking-tight text-[#11152B]">Curriculum Frameworks</h2>
          <p className="text-sm text-slate-500">Manage active educational boards and their associated learning outcomes.</p>
        </div>
        <Button className="bg-[#44208C] hover:bg-[#33186B]">Import Framework (XML/JSON)</Button>
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        <div className="lg:col-span-2 space-y-6">
          {frameworks.map(f => (
            <Card key={f.id} className={f.active ? 'border-[#44208C]/20 shadow-sm' : 'opacity-75'}>
              <CardContent className="p-6">
                <div className="flex items-start justify-between">
                  <div className="flex gap-4">
                    <div className={`p-3 rounded-xl ${f.active ? 'bg-[#44208C]/10 text-[#44208C]' : 'bg-slate-100 text-slate-400'}`}>
                      <GraduationCap className="w-6 h-6" />
                    </div>
                    <div>
                      <h3 className="font-bold text-lg text-[#11152B]">{f.name}</h3>
                      <div className="flex items-center gap-2 mt-1">
                        <Badge variant="outline">{f.region}</Badge>
                        <span className="text-xs text-slate-500">• {f.subjects} Subjects Mapped</span>
                      </div>
                      <div className="text-xs text-slate-400 mt-2">
                        Last taxonomy synchronization: {f.lastUpdated}
                      </div>
                    </div>
                  </div>
                  <div className="flex flex-col items-end gap-3">
                    <Switch checked={f.active} onCheckedChange={() => toggleFramework(f.id)} />
                    <Button variant="ghost" size="sm" className="text-xs h-8">
                      <Download className="w-3 h-3 mr-1" /> Export Taxonomy
                    </Button>
                  </div>
                </div>
              </CardContent>
            </Card>
          ))}
        </div>

        <div className="space-y-6">
          <Card className="bg-emerald-50 border-emerald-200">
            <CardHeader>
              <CardTitle className="text-sm flex items-center gap-2 text-emerald-900">
                <ShieldCheck className="w-4 h-4" /> Assessment Integrity
              </CardTitle>
            </CardHeader>
            <CardContent className="text-sm text-emerald-800 space-y-3">
              <p>All active frameworks are continuously verified against the central <strong>Learning Outcomes Ledger</strong>.</p>
              <p>When a framework is activated, all AI generation tools (Question Papers, Memos, Voice Tutors) automatically enforce its specific cognitive level distributions (e.g., Bloom's Taxonomy) and terminology.</p>
            </CardContent>
          </Card>
        </div>
      </div>
    </div>
  );
}