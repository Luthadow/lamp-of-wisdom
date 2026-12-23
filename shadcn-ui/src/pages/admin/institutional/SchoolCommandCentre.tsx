import React, { useState } from 'react';
import { Card, CardHeader, CardTitle, CardDescription, CardContent } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Badge } from '@/components/ui/badge';
import { Search, Building, MoreHorizontal, CheckCircle2, GraduationCap } from 'lucide-react';
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";

const MOCK_SCHOOLS = [
  { id: 'SCH-001', name: 'Springfield High School', district: 'Tshwane South', type: 'Public', students: 1240, status: 'Active' },
  { id: 'SCH-002', name: 'Pretoria Boys High', district: 'Tshwane South', type: 'Public', students: 1520, status: 'Active' },
  { id: 'SCH-003', name: 'Crawford College', district: 'Sandton', type: 'Private', students: 850, status: 'Active' },
  { id: 'SCH-004', name: 'Mamelodi Secondary', district: 'Tshwane East', type: 'Public', students: 1800, status: 'Onboarding' },
];

export default function SchoolCommandCentre() {
  const [search, setSearch] = useState('');

  const filteredSchools = MOCK_SCHOOLS.filter(s =>
    s.name.toLowerCase().includes(search.toLowerCase()) ||
    s.district.toLowerCase().includes(search.toLowerCase())
  );

  return (
    <div className="space-y-6">
      <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
        <div>
          <h2 className="text-2xl font-bold tracking-tight text-[#11152B]">School Command Centre</h2>
          <p className="text-sm text-slate-500">Directory and management of all onboarded schools and institutions.</p>
        </div>
        <Button className="bg-[#44208C] hover:bg-[#33186B]">Onboard New School</Button>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium text-slate-500 flex items-center gap-2">
              <Building className="w-4 h-4" /> Total Schools
            </CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold text-[#11152B]">428</div>
          </CardContent>
        </Card>
        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium text-slate-500 flex items-center gap-2">
              <GraduationCap className="w-4 h-4" /> Total Enrolled Students
            </CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold text-[#11152B]">145,290</div>
          </CardContent>
        </Card>
        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium text-slate-500 flex items-center gap-2">
              <CheckCircle2 className="w-4 h-4 text-emerald-600" /> Active Platform Utilization
            </CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold text-[#11152B]">87%</div>
          </CardContent>
        </Card>
      </div>

      <Card className="bg-white">
        <CardHeader>
          <div className="flex flex-col sm:flex-row justify-between gap-4">
            <div>
              <CardTitle>School Directory</CardTitle>
              <CardDescription>Manage individual school portals and administrative access.</CardDescription>
            </div>
            <div className="relative w-64">
              <Search className="absolute left-2.5 top-2.5 h-4 w-4 text-slate-500" />
              <Input
                placeholder="Search schools or districts..."
                className="pl-9 bg-slate-50"
                value={search}
                onChange={(e) => setSearch(e.target.value)}
              />
            </div>
          </div>
        </CardHeader>
        <CardContent>
          <div className="rounded-md border">
            <Table>
              <TableHeader className="bg-slate-50">
                <TableRow>
                  <TableHead>Registration ID</TableHead>
                  <TableHead>Institution Name</TableHead>
                  <TableHead>District</TableHead>
                  <TableHead>Type</TableHead>
                  <TableHead>Students</TableHead>
                  <TableHead>Status</TableHead>
                  <TableHead className="text-right">Actions</TableHead>
                </TableRow>
              </TableHeader>
              <TableBody>
                {filteredSchools.map((school) => (
                  <TableRow key={school.id}>
                    <TableCell className="font-mono text-xs text-slate-600">{school.id}</TableCell>
                    <TableCell className="font-medium text-[#11152B]">{school.name}</TableCell>
                    <TableCell>{school.district}</TableCell>
                    <TableCell>
                      <Badge variant="outline">{school.type}</Badge>
                    </TableCell>
                    <TableCell>{school.students.toLocaleString()}</TableCell>
                    <TableCell>
                      {school.status === 'Active' ? (
                        <Badge variant="outline" className="bg-emerald-50 text-emerald-700 border-emerald-200">
                          Active
                        </Badge>
                      ) : (
                        <Badge variant="outline" className="bg-blue-50 text-blue-700 border-blue-200">
                          {school.status}
                        </Badge>
                      )}
                    </TableCell>
                    <TableCell className="text-right">
                      <Button variant="ghost" size="icon"><MoreHorizontal className="h-4 w-4" /></Button>
                    </TableCell>
                  </TableRow>
                ))}
              </TableBody>
            </Table>
          </div>
        </CardContent>
      </Card>
    </div>
  );
}