import React from 'react';
import { Card, CardHeader, CardTitle, CardContent, CardDescription } from '@/components/ui/card';
import { Checkbox } from '@/components/ui/checkbox';
import { Button } from '@/components/ui/button';

export default function RolesPermissions() {
  const roles = [
    {
      name: 'Super Admin',
      permissions: ['Manage Users', 'Manage Billing', 'Edit Platform Settings', 'View All Reports']
    },
    {
      name: 'School Principal',
      permissions: ['View School Reports', 'Manage Teachers', 'View Learner Progress']
    },
    {
      name: 'Teacher',
      permissions: ['Manage Classes', 'Create Assessments', 'View Learner Progress']
    }
  ];

  const allPermissions = [
    'Manage Users',
    'Manage Billing',
    'Edit Platform Settings',
    'View All Reports',
    'View School Reports',
    'Manage Teachers',
    'Manage Classes',
    'Create Assessments',
    'View Learner Progress',
  ];

  return (
    <div className="space-y-6">
      <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
        <div>
          <h2 className="text-2xl font-bold text-slate-800">Roles & Permissions</h2>
          <p className="text-sm text-slate-500">Configure access levels and permissions for various roles.</p>
        </div>
        <Button>Create New Role</Button>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 xl:grid-cols-3 gap-6">
        {roles.map((role, idx) => (
          <Card key={idx} className="flex flex-col">
            <CardHeader>
              <CardTitle>{role.name}</CardTitle>
              <CardDescription>Configure permissions for this role</CardDescription>
            </CardHeader>
            <CardContent className="flex-1 flex flex-col">
              <div className="space-y-4 flex-1">
                {allPermissions.map((permission, pIdx) => (
                  <div key={pIdx} className="flex items-center space-x-3">
                    <Checkbox
                      id={`${role.name}-${permission}`}
                      defaultChecked={role.permissions.includes(permission)}
                    />
                    <label
                      htmlFor={`${role.name}-${permission}`}
                      className="text-sm font-medium leading-none peer-disabled:cursor-not-allowed peer-disabled:opacity-70 cursor-pointer select-none"
                    >
                      {permission}
                    </label>
                  </div>
                ))}
              </div>
              <div className="mt-6 pt-4 border-t border-slate-100">
                <Button variant="outline" className="w-full">Save Changes</Button>
              </div>
            </CardContent>
          </Card>
        ))}
      </div>
    </div>
  );
}
