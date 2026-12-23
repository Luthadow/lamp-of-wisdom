import React from 'react';
import { Card, CardHeader, CardTitle, CardDescription, CardContent } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Badge } from '@/components/ui/badge';
import { Video, Users, AlertTriangle, PlayCircle } from 'lucide-react';

export default function ActiveClassrooms() {
  return (
    <div className="space-y-6">
      <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
        <div>
          <h2 className="text-2xl font-bold tracking-tight text-[#11152B]">Active Live Classrooms</h2>
          <p className="text-sm text-slate-500">Real-time monitoring of WebRTC (LiveKit) study rooms and live classes.</p>
        </div>
        <Button variant="outline" className="border-red-200 text-red-600 hover:bg-red-50">
          <AlertTriangle className="w-4 h-4 mr-2" /> Global Broadcast Override
        </Button>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium text-slate-500 flex items-center gap-2">
              <Video className="w-4 h-4" /> Active Rooms
            </CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold text-[#11152B]">142</div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium text-slate-500 flex items-center gap-2">
              <Users className="w-4 h-4" /> Current Participants
            </CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold text-[#11152B]">1,845</div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium text-slate-500 flex items-center gap-2">
              <Video className="w-4 h-4 text-emerald-600" /> Avg Video Bitrate
            </CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold text-[#11152B]">1.2 <span className="text-sm font-normal text-slate-500">Mbps</span></div>
          </CardContent>
        </Card>
      </div>

      <Card className="bg-white">
        <CardHeader>
          <CardTitle>Live Sessions</CardTitle>
          <CardDescription>Top active rooms by participant count.</CardDescription>
        </CardHeader>
        <CardContent>
          <div className="space-y-4">
            {/* Mock Session 1 */}
            <div className="p-4 border rounded-xl flex flex-col sm:flex-row items-start sm:items-center justify-between gap-4 bg-slate-50">
              <div className="flex items-start gap-3">
                <div className="p-2 bg-red-100 text-red-600 rounded-lg animate-pulse">
                  <PlayCircle className="w-5 h-5" />
                </div>
                <div>
                  <h4 className="font-semibold text-[#11152B]">Grade 12 Physics Masterclass</h4>
                  <div className="text-xs text-slate-500 mt-1">Host: Dr. Sarah Jenkins (Premium Tutor)</div>
                  <div className="flex items-center gap-2 mt-2">
                    <Badge variant="outline" className="bg-white text-slate-600"><Users className="w-3 h-3 mr-1"/> 245 Participants</Badge>
                    <Badge variant="outline" className="bg-emerald-50 text-emerald-700 border-emerald-200">Recording Active</Badge>
                  </div>
                </div>
              </div>
              <Button size="sm" variant="outline">Join as Spectator</Button>
            </div>

            {/* Mock Session 2 */}
            <div className="p-4 border rounded-xl flex flex-col sm:flex-row items-start sm:items-center justify-between gap-4 bg-slate-50">
              <div className="flex items-start gap-3">
                <div className="p-2 bg-red-100 text-red-600 rounded-lg animate-pulse">
                  <PlayCircle className="w-5 h-5" />
                </div>
                <div>
                  <h4 className="font-semibold text-[#11152B]">Math Paper 1 Revision</h4>
                  <div className="text-xs text-slate-500 mt-1">Host: John Doe (Standard Tutor)</div>
                  <div className="flex items-center gap-2 mt-2">
                    <Badge variant="outline" className="bg-white text-slate-600"><Users className="w-3 h-3 mr-1"/> 120 Participants</Badge>
                  </div>
                </div>
              </div>
              <Button size="sm" variant="outline">Join as Spectator</Button>
            </div>

          </div>
        </CardContent>
      </Card>
    </div>
  );
}