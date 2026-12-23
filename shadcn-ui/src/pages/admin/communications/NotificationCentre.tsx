import React from 'react';
import { Card, CardHeader, CardTitle, CardDescription, CardContent } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Mail, MessageSquare, Send } from 'lucide-react';
import { Badge } from '@/components/ui/badge';

export default function NotificationCentre() {
  return (
    <div className="space-y-6">
      <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
        <div>
          <h2 className="text-2xl font-bold tracking-tight text-[#11152B]">Communication Governance</h2>
          <p className="text-sm text-slate-500">Manage global announcements, transactional emails, and push notifications.</p>
        </div>
        <Button className="bg-[#44208C] hover:bg-[#33186B]">
          <Send className="w-4 h-4 mr-2" /> New Broadcast
        </Button>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium text-slate-500 flex items-center gap-2">
              <Mail className="w-4 h-4" /> Transactional Emails (30d)
            </CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold text-[#11152B]">48.2k</div>
            <p className="text-xs text-emerald-600 mt-1">99.8% Delivery Rate</p>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium text-slate-500 flex items-center gap-2">
              <MessageSquare className="w-4 h-4" /> SMS Sent (30d)
            </CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold text-[#11152B]">12.4k</div>
            <p className="text-xs text-emerald-600 mt-1">100% Delivery Rate</p>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium text-slate-500 flex items-center gap-2">
              <Send className="w-4 h-4" /> Push Notifications
            </CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold text-[#11152B]">245k</div>
            <p className="text-xs text-amber-600 mt-1">68% Open Rate</p>
          </CardContent>
        </Card>
      </div>

      <Card className="bg-white">
        <CardHeader>
          <CardTitle>Recent Global Broadcasts</CardTitle>
          <CardDescription>Platform-wide announcements sent to specific user roles.</CardDescription>
        </CardHeader>
        <CardContent>
          <div className="space-y-4">
            <div className="p-4 border rounded-xl flex justify-between items-start sm:items-center bg-slate-50 flex-col sm:flex-row gap-4">
              <div>
                <div className="flex items-center gap-2">
                  <Badge variant="outline" className="bg-blue-50 text-blue-700 border-blue-200">System Maintenance</Badge>
                  <span className="text-xs text-slate-500">Sent: Oct 24, 2023</span>
                </div>
                <h4 className="font-semibold text-[#11152B] mt-2">Scheduled Downtime for PostgreSQL Upgrade</h4>
                <p className="text-sm text-slate-600 mt-1">Target Audience: All Users</p>
              </div>
              <Button variant="ghost" size="sm">View Stats</Button>
            </div>

            <div className="p-4 border rounded-xl flex justify-between items-start sm:items-center bg-slate-50 flex-col sm:flex-row gap-4">
              <div>
                <div className="flex items-center gap-2">
                  <Badge variant="outline" className="bg-purple-50 text-purple-700 border-purple-200">New Feature</Badge>
                  <span className="text-xs text-slate-500">Sent: Oct 12, 2023</span>
                </div>
                <h4 className="font-semibold text-[#11152B] mt-2">Introducing the Group Study Hub</h4>
                <p className="text-sm text-slate-600 mt-1">Target Audience: Learners & Tutors</p>
              </div>
              <Button variant="ghost" size="sm">View Stats</Button>
            </div>
          </div>
        </CardContent>
      </Card>
    </div>
  );
}