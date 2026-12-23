import React, { useState } from 'react';
import { Card, CardContent, CardHeader, CardTitle, CardDescription } from '@/components/ui/card';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from '@/components/ui/table';
import { Search, TrendingUp, Users, DollarSign, Download, Filter } from 'lucide-react';
import { toast } from 'sonner';

interface SubscriptionData {
  id: string;
  user: string;
  email: string;
  plan: string;
  status: 'Active' | 'Cancelled' | 'Past Due';
  mrr: number;
  joinedDate: string;
}

const mockSubscriptions: SubscriptionData[] = [
  { id: 'sub_101', user: 'Alice Johnson', email: 'alice@example.com', plan: 'Pro', status: 'Active', mrr: 29.99, joinedDate: '2023-09-15' },
  { id: 'sub_102', user: 'Bob Smith', email: 'bob@example.com', plan: 'Enterprise', status: 'Active', mrr: 199.99, joinedDate: '2023-10-02' },
  { id: 'sub_103', user: 'Charlie Davis', email: 'charlie@example.com', plan: 'Basic', status: 'Cancelled', mrr: 0, joinedDate: '2023-11-20' },
  { id: 'sub_104', user: 'Diana Prince', email: 'diana@example.com', plan: 'Pro', status: 'Active', mrr: 29.99, joinedDate: '2024-01-05' },
  { id: 'sub_105', user: 'Evan Wright', email: 'evan@example.com', plan: 'Enterprise', status: 'Past Due', mrr: 199.99, joinedDate: '2023-08-11' },
];

export default function SubscriptionManagement() {
  const [searchQuery, setSearchQuery] = useState('');

  const filteredSubscriptions = mockSubscriptions.filter(sub =>
    sub.user.toLowerCase().includes(searchQuery.toLowerCase()) ||
    sub.email.toLowerCase().includes(searchQuery.toLowerCase())
  );

  const totalMRR = mockSubscriptions.reduce((acc, curr) => acc + curr.mrr, 0);
  const activeCount = mockSubscriptions.filter(s => s.status === 'Active').length;

  const handleExport = () => {
    toast.success('Subscription data exported successfully.');
  };

  return (
    <div className="space-y-6 animate-in fade-in slide-in-from-bottom-4 duration-500">
      <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
        <div>
          <h2 className="text-2xl font-bold text-[#11152B]">Subscription Management</h2>
          <p className="text-sm text-slate-500">Monitor active subscriptions, cancellations, and monthly recurring revenue (MRR).</p>
        </div>
        <Button onClick={handleExport} className="bg-[#44208C] hover:bg-[#33186B] text-white">
          <Download className="mr-2 h-4 w-4" />
          Export CSV
        </Button>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
        <Card className="border-slate-200 shadow-sm">
          <CardHeader className="flex flex-row items-center justify-between pb-2">
            <CardTitle className="text-sm font-medium text-slate-600">Total MRR</CardTitle>
            <DollarSign className="h-4 w-4 text-emerald-600" />
          </CardHeader>
          <CardContent>
            <div className="text-2xl font-bold text-[#11152B]">${totalMRR.toFixed(2)}</div>
            <p className="text-xs text-emerald-600 flex items-center mt-1">
              <TrendingUp className="h-3 w-3 mr-1" /> +12.5% from last month
            </p>
          </CardContent>
        </Card>
        <Card className="border-slate-200 shadow-sm">
          <CardHeader className="flex flex-row items-center justify-between pb-2">
            <CardTitle className="text-sm font-medium text-slate-600">Active Subscribers</CardTitle>
            <Users className="h-4 w-4 text-blue-600" />
          </CardHeader>
          <CardContent>
            <div className="text-2xl font-bold text-[#11152B]">{activeCount}</div>
            <p className="text-xs text-blue-600 flex items-center mt-1">
              <TrendingUp className="h-3 w-3 mr-1" /> +4 new this week
            </p>
          </CardContent>
        </Card>
        <Card className="border-slate-200 shadow-sm">
          <CardHeader className="flex flex-row items-center justify-between pb-2">
            <CardTitle className="text-sm font-medium text-slate-600">Churn Rate</CardTitle>
            <TrendingUp className="h-4 w-4 text-red-500" />
          </CardHeader>
          <CardContent>
            <div className="text-2xl font-bold text-[#11152B]">2.4%</div>
            <p className="text-xs text-slate-500 mt-1">
              Target: &lt; 3.0%
            </p>
          </CardContent>
        </Card>
      </div>

      <Card className="border-slate-200 shadow-sm">
        <CardHeader>
          <CardTitle>Recent Subscriptions</CardTitle>
          <CardDescription>A detailed view of customer subscriptions and statuses.</CardDescription>
        </CardHeader>
        <CardContent>
          <div className="flex justify-between items-center mb-6 gap-4">
            <div className="relative w-full max-w-sm">
              <Search className="absolute left-3 top-2.5 h-4 w-4 text-slate-400" />
              <Input
                placeholder="Search by name or email..."
                value={searchQuery}
                onChange={(e) => setSearchQuery(e.target.value)}
                className="pl-9 bg-slate-50 border-slate-200"
              />
            </div>
            <Button variant="outline" size="sm" className="text-slate-600">
              <Filter className="mr-2 h-4 w-4" />
              Filters
            </Button>
          </div>

          <div className="rounded-md border border-slate-200 overflow-hidden">
            <Table>
              <TableHeader className="bg-slate-50">
                <TableRow>
                  <TableHead className="font-semibold text-slate-700">Subscriber</TableHead>
                  <TableHead className="font-semibold text-slate-700">Plan</TableHead>
                  <TableHead className="font-semibold text-slate-700">Status</TableHead>
                  <TableHead className="font-semibold text-slate-700">MRR</TableHead>
                  <TableHead className="font-semibold text-slate-700 text-right">Joined</TableHead>
                </TableRow>
              </TableHeader>
              <TableBody>
                {filteredSubscriptions.map((sub) => (
                  <TableRow key={sub.id}>
                    <TableCell>
                      <div className="font-medium text-[#11152B]">{sub.user}</div>
                      <div className="text-xs text-slate-500">{sub.email}</div>
                    </TableCell>
                    <TableCell>
                      <Badge variant="outline" className="bg-slate-50">{sub.plan}</Badge>
                    </TableCell>
                    <TableCell>
                      <Badge
                        variant="secondary"
                        className={
                          sub.status === 'Active' ? 'bg-emerald-100 text-emerald-800' :
                          sub.status === 'Cancelled' ? 'bg-slate-100 text-slate-800' :
                          'bg-amber-100 text-amber-800'
                        }
                      >
                        {sub.status}
                      </Badge>
                    </TableCell>
                    <TableCell className="font-medium text-[#11152B]">
                      ${sub.mrr.toFixed(2)}
                    </TableCell>
                    <TableCell className="text-right text-sm text-slate-600">
                      {sub.joinedDate}
                    </TableCell>
                  </TableRow>
                ))}
                {filteredSubscriptions.length === 0 && (
                  <TableRow>
                    <TableCell colSpan={5} className="text-center py-6 text-slate-500">
                      No subscriptions found matching your search.
                    </TableCell>
                  </TableRow>
                )}
              </TableBody>
            </Table>
          </div>
        </CardContent>
      </Card>
    </div>
  );
}
