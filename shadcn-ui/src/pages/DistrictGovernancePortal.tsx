import React, { useState } from 'react';
import { Card, CardContent, CardHeader, CardTitle, CardDescription } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Badge } from '@/components/ui/badge';
import { Input } from '@/components/ui/input';
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@/components/ui/tabs';
import { School, Building2, ShieldCheck, Award, BarChart3, FileText, CheckCircle2, Search, Download } from 'lucide-react';
import { useAuth } from '@/contexts/AuthContext';
import LampOfWisdomLogo from '@/components/common/LampOfWisdomLogo';
import { toast } from 'sonner';

interface DistrictSchool {
  emisNumber: string;
  name: string;
  circuit: string;
  matricPassRate: number;
  bachelorPassRate: number;
  totalLearners: number;
  status: 'EXCELLING' | 'GOOD_STANDING' | 'MONITORED';
}

const INITIAL_DISTRICT_SCHOOLS: DistrictSchool[] = [
  { emisNumber: '700100123', name: 'Parktown Boys\' High School', circuit: 'Circuit 1', matricPassRate: 98.4, bachelorPassRate: 84.2, totalLearners: 1240, status: 'EXCELLING' },
  { emisNumber: '700100124', name: 'Highlands North Boys\' High', circuit: 'Circuit 1', matricPassRate: 92.1, bachelorPassRate: 71.5, totalLearners: 980, status: 'GOOD_STANDING' },
  { emisNumber: '700100125', name: 'Waverley Girls\' High School', circuit: 'Circuit 2', matricPassRate: 96.8, bachelorPassRate: 80.1, totalLearners: 1100, status: 'EXCELLING' },
  { emisNumber: '700100126', name: 'Alexandra Secondary School', circuit: 'Circuit 3', matricPassRate: 88.5, bachelorPassRate: 62.4, totalLearners: 1450, status: 'MONITORED' }
];

export default function DistrictGovernancePortal() {
  const { user } = useAuth();
  const [schools, setSchools] = useState<DistrictSchool[]>(INITIAL_DISTRICT_SCHOOLS);
  const [searchQuery, setSearchQuery] = useState('');

  const filteredSchools = schools.filter(s =>
    s.name.toLowerCase().includes(searchQuery.toLowerCase()) ||
    s.emisNumber.includes(searchQuery) ||
    s.circuit.toLowerCase().includes(searchQuery.toLowerCase())
  );

  return (
    <div className="space-y-6 text-[#11152B] font-sans">
      {/* Header */}
      <div className="flex flex-col md:flex-row items-start md:items-center justify-between gap-4 border-b border-slate-200 pb-4">
        <div className="space-y-1">
          <div className="flex items-center gap-2">
            <LampOfWisdomLogo height={40} />
            <Badge className="bg-slate-800 text-white">District & Governance Oversight • Preview</Badge>
            <Badge variant="outline" className="border-slate-400 text-slate-800 bg-slate-100 font-bold">
              District profile not configured
            </Badge>
          </div>
          <h1 className="text-2xl sm:text-3xl font-extrabold text-[#11152B]">
            District Academic Performance & Compliance Portal
          </h1>
          <p className="text-xs text-slate-600">
            Multi-school performance oversight, EMIS compliance, district pass-rate analytics & privacy-preserving governance reports.
          </p>
        </div>

        <div className="flex items-center gap-2 bg-white p-2 rounded-xl border border-slate-200 shadow-xs">
          <School className="h-5 w-5 text-slate-700 ml-2" />
          <div className="pr-2 text-right">
            <span className="text-xs font-bold text-[#11152B] block">{user?.name || 'District Governance Director'}</span>
            <span className="text-[10px] text-slate-500">District Official Access</span>
          </div>
        </div>
      </div>

      <p className="rounded-lg border border-amber-200 bg-amber-50 p-3 text-xs text-amber-950" role="status">
        Preview data: school records, performance figures, and compliance statements are examples, not authoritative district reporting.
      </p>

      {/* KPI Stats */}
      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
        <Card className="bg-white border-l-4 border-l-slate-800 shadow-sm">
          <CardContent className="p-4">
            <div className="flex justify-between items-center">
              <div>
                <p className="text-slate-500 text-[11px] uppercase font-bold">District Schools</p>
                <p className="text-3xl font-extrabold text-[#11152B]">48 Schools</p>
              </div>
              <School className="h-8 w-8 text-slate-800" />
            </div>
            <p className="text-[11px] text-slate-500 mt-2">Circuits 1, 2, 3 & 4</p>
          </CardContent>
        </Card>

        <Card className="bg-white border-l-4 border-l-emerald-600 shadow-sm">
          <CardContent className="p-4">
            <div className="flex justify-between items-center">
              <div>
                <p className="text-slate-500 text-[11px] uppercase font-bold">District Average Pass</p>
                <p className="text-3xl font-extrabold text-emerald-900">93.9%</p>
              </div>
              <Award className="h-8 w-8 text-emerald-600" />
            </div>
            <p className="text-[11px] text-emerald-700 mt-2">+2.4% vs Previous Academic Year</p>
          </CardContent>
        </Card>

        <Card className="bg-white border-l-4 border-l-[#44208C] shadow-sm">
          <CardContent className="p-4">
            <div className="flex justify-between items-center">
              <div>
                <p className="text-slate-500 text-[11px] uppercase font-bold">Total District Learners</p>
                <p className="text-3xl font-extrabold text-[#11152B]">47,770</p>
              </div>
              <BarChart3 className="h-8 w-8 text-[#44208C]" />
            </div>
            <p className="text-[11px] text-slate-500 mt-2">Grade 8 through Grade 12</p>
          </CardContent>
        </Card>

        <Card className="bg-white border-l-4 border-l-amber-500 shadow-sm">
          <CardContent className="p-4">
            <div className="flex justify-between items-center">
              <div>
                <p className="text-slate-500 text-[11px] uppercase font-bold">Monitored Schools</p>
                <p className="text-3xl font-extrabold text-amber-900">3 Schools</p>
              </div>
              <ShieldCheck className="h-8 w-8 text-amber-600" />
            </div>
            <p className="text-[11px] text-amber-800 mt-2">Targeted Subject Interventions Active</p>
          </CardContent>
        </Card>
      </div>

      {/* Main Content Tabs */}
      <Tabs defaultValue="schools" className="w-full">
        <TabsList className="grid grid-cols-3 bg-white border border-slate-200 p-1 rounded-xl shadow-xs">
          <TabsTrigger value="schools" className="text-xs font-bold data-[state=active]:bg-[#44208C] data-[state=active]:text-white">
            District Schools Roster ({schools.length})
          </TabsTrigger>
          <TabsTrigger value="subjects" className="text-xs font-bold data-[state=active]:bg-[#44208C] data-[state=active]:text-white">
            Subject Department Pass Rates
          </TabsTrigger>
          <TabsTrigger value="compliance" className="text-xs font-bold data-[state=active]:bg-[#44208C] data-[state=active]:text-white">
            Statutory & POPIA Compliance
          </TabsTrigger>
        </TabsList>

        <TabsContent value="schools" className="space-y-4 pt-4">
          <Card className="bg-white border-slate-200 shadow-sm">
            <CardHeader className="pb-3 border-b border-slate-100 flex flex-col sm:flex-row sm:items-center justify-between gap-3">
              <CardTitle className="text-sm font-bold text-[#11152B]">District School Roster</CardTitle>
              <div className="relative w-64">
                <Search className="absolute left-2.5 top-2.5 h-3.5 w-3.5 text-slate-400" />
                <Input
                  placeholder="Search by school or EMIS..."
                  value={searchQuery}
                  onChange={e => setSearchQuery(e.target.value)}
                  className="pl-8 text-xs bg-slate-50 h-8"
                />
              </div>
            </CardHeader>

            <CardContent className="p-4 space-y-3 text-xs">
              {filteredSchools.length === 0 ? (
                <p className="py-6 text-center text-slate-500">No schools match this search.</p>
              ) : filteredSchools.map((s) => (
                <div key={s.emisNumber} className="p-4 border rounded-xl flex flex-col sm:flex-row sm:items-center justify-between gap-3 bg-slate-50">
                  <div className="space-y-0.5">
                    <div className="flex items-center gap-2">
                      <span className="font-extrabold text-[#11152B] text-sm">{s.name}</span>
                      <Badge variant="outline" className="text-[10px]">EMIS: {s.emisNumber}</Badge>
                    </div>
                    <p className="text-slate-500">{s.circuit} • {s.totalLearners} Total Enrolled Learners</p>
                  </div>

                  <div className="flex items-center gap-4">
                    <div className="text-right">
                      <span className="text-slate-500 text-[10px] block">Matric Pass Rate</span>
                      <span className="font-extrabold text-sm text-[#44208C]">{s.matricPassRate}%</span>
                    </div>
                    <div className="text-right">
                      <span className="text-slate-500 text-[10px] block">Bachelor Pass</span>
                      <span className="font-extrabold text-sm text-emerald-900">{s.bachelorPassRate}%</span>
                    </div>
                    <Badge className={
                      s.status === 'EXCELLING' ? 'bg-emerald-600 text-white' :
                      s.status === 'GOOD_STANDING' ? 'bg-blue-600 text-white' : 'bg-amber-600 text-white'
                    }>
                      {s.status}
                    </Badge>
                  </div>
                </div>
              ))}
            </CardContent>
          </Card>
        </TabsContent>

        <TabsContent value="subjects" className="pt-4">
          <Card className="bg-white border-slate-200 shadow-sm">
            <CardHeader className="pb-3 border-b border-slate-100">
              <CardTitle className="text-sm font-bold text-[#11152B]">District Subject Performance</CardTitle>
            </CardHeader>
            <CardContent className="p-4 text-xs space-y-3">
              <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
                <div className="p-4 border rounded-xl bg-purple-50/50 space-y-1">
                  <div className="font-bold text-sm text-[#44208C]">Mathematics (Grade 12 CAPS)</div>
                  <p className="text-slate-600">District Average: 72.4% • Distinction Rate: 18.5%</p>
                </div>
                <div className="p-4 border rounded-xl bg-purple-50/50 space-y-1">
                  <div className="font-bold text-sm text-[#44208C]">Physical Sciences (Grade 12 CAPS)</div>
                  <p className="text-slate-600">District Average: 69.8% • Distinction Rate: 16.2%</p>
                </div>
              </div>
            </CardContent>
          </Card>
        </TabsContent>

        <TabsContent value="compliance" className="pt-4">
          <Card className="bg-white border-slate-200 shadow-sm">
            <CardHeader className="pb-3 border-b border-slate-100">
              <CardTitle className="text-sm font-bold text-[#11152B]">Statutory Compliance & Governance Disclosures</CardTitle>
            </CardHeader>
            <CardContent className="p-4 text-xs space-y-3">
              <div className="p-3 bg-slate-100 border border-slate-200 rounded-lg text-slate-800">
                Compliance status is unavailable; no authoritative determination is configured.
              </div>
            </CardContent>
          </Card>
        </TabsContent>
      </Tabs>
    </div>
  );
}
