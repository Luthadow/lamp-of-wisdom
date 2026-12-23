import React from 'react';
import { Card, CardHeader, CardTitle, CardDescription, CardContent } from '@/components/ui/card';
import { Server, Activity, ArrowUpRight, HardDrive, Cpu, Network } from 'lucide-react';

export default function InfrastructureOverview() {
  return (
    <div className="space-y-6">
      <div>
        <h2 className="text-2xl font-bold tracking-tight text-[#11152B]">Infrastructure Overview</h2>
        <p className="text-sm text-slate-500">High-level capacity and performance metrics across Railway deployments.</p>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium text-slate-500 flex items-center gap-2">
              <Cpu className="w-4 h-4" /> CPU Utilization (Global)
            </CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold text-[#11152B]">42.8%</div>
            <p className="text-xs text-emerald-600 flex items-center mt-1">
              <ArrowUpRight className="w-3 h-3 mr-1" /> +2.4% from last hour
            </p>
            <div className="w-full bg-slate-100 h-2 rounded-full mt-4">
              <div className="bg-[#44208C] h-2 rounded-full w-[42.8%]"></div>
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium text-slate-500 flex items-center gap-2">
              <HardDrive className="w-4 h-4" /> Memory Usage (Global)
            </CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold text-[#11152B]">14.2 GB <span className="text-sm text-slate-400 font-normal">/ 32 GB</span></div>
            <p className="text-xs text-slate-500 flex items-center mt-1">
              Stable across 6 primary nodes
            </p>
            <div className="w-full bg-slate-100 h-2 rounded-full mt-4">
              <div className="bg-[#C9A34E] h-2 rounded-full w-[45%]"></div>
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium text-slate-500 flex items-center gap-2">
              <Network className="w-4 h-4" /> Active Connections
            </CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold text-[#11152B]">2,491</div>
            <p className="text-xs text-amber-600 flex items-center mt-1">
              <ArrowUpRight className="w-3 h-3 mr-1" /> Peak load approaching
            </p>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium text-slate-500 flex items-center gap-2">
              <Activity className="w-4 h-4" /> API Request Rate
            </CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold text-[#11152B]">342 <span className="text-sm text-slate-400 font-normal">req/s</span></div>
            <p className="text-xs text-emerald-600 flex items-center mt-1">
              P99 Latency: 112ms
            </p>
          </CardContent>
        </Card>
      </div>
    </div>
  );
}
