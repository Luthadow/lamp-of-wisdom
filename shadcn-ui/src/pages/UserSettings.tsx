import React, { useState } from 'react';
import { Card, CardContent, CardHeader, CardTitle, CardDescription } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { Badge } from '@/components/ui/badge';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select';
import { Switch } from '@/components/ui/switch';
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@/components/ui/tabs';
import { User, Lock, Settings, Bell, ShieldCheck, CheckCircle2, Globe, Sparkles } from 'lucide-react';
import { useAuth } from '@/contexts/AuthContext';
import LampOfWisdomLogo from '@/components/common/LampOfWisdomLogo';
import { toast } from 'sonner';

export default function UserSettings() {
  const { user } = useAuth();
  const [name, setName] = useState(user?.name || '');
  const [email] = useState(user?.email || '');
  const [grade, setGrade] = useState(user?.grade || 'Grade 11');
  const [curriculum, setCurriculum] = useState('CAPS');
  const [language, setLanguage] = useState('English');

  const [currentPassword, setCurrentPassword] = useState('');
  const [newPassword, setNewPassword] = useState('');
  const [confirmPassword, setConfirmPassword] = useState('');

  const [enable20MinReminders, setEnable20MinReminders] = useState(true);
  const [enableEmailAlerts, setEnableEmailAlerts] = useState(true);

  const handleUpdateProfile = (e: React.FormEvent) => {
    e.preventDefault();
    toast.success('Account profile preferences updated successfully!');
  };

  const handleChangePassword = (e: React.FormEvent) => {
    e.preventDefault();
    if (!currentPassword || !newPassword || !confirmPassword) {
      toast.error('Please fill in all password fields.');
      return;
    }

    if (newPassword !== confirmPassword) {
      toast.error('New passwords do not match.');
      return;
    }

    if (newPassword.length < 6) {
      toast.error('Password must be at least 6 characters long.');
      return;
    }

    setCurrentPassword('');
    setNewPassword('');
    setConfirmPassword('');
    toast.success('Password updated successfully!');
  };

  return (
    <div className="space-y-6 text-[#11152B] font-sans">
      {/* Header */}
      <div className="flex items-center justify-between border-b border-slate-200 pb-4">
        <div className="space-y-1">
          <div className="flex items-center gap-2">
            <LampOfWisdomLogo height={36} />
            <Badge className="bg-[#44208C] text-white">Account & Security</Badge>
          </div>
          <h1 className="text-2xl sm:text-3xl font-extrabold text-[#11152B]">
            User Settings & Preferences
          </h1>
          <p className="text-xs text-slate-600">
            Manage your academic identity, security, notifications, and default curriculum settings.
          </p>
        </div>
      </div>

      <Tabs defaultValue="profile" className="w-full">
        <TabsList className="grid grid-cols-3 bg-white border border-slate-200 p-1 rounded-xl shadow-xs">
          <TabsTrigger value="profile" className="text-xs font-bold data-[state=active]:bg-[#44208C] data-[state=active]:text-white">
            Profile & Academic Setup
          </TabsTrigger>
          <TabsTrigger value="security" className="text-xs font-bold data-[state=active]:bg-[#44208C] data-[state=active]:text-white">
            Password & Security
          </TabsTrigger>
          <TabsTrigger value="notifications" className="text-xs font-bold data-[state=active]:bg-[#44208C] data-[state=active]:text-white">
            Notifications & Reminders
          </TabsTrigger>
        </TabsList>

        {/* Profile Tab */}
        <TabsContent value="profile" className="space-y-4 pt-4">
          <Card className="bg-white border-slate-200 shadow-sm">
            <CardHeader className="pb-3 border-b border-slate-100">
              <CardTitle className="text-sm font-bold text-[#11152B] flex items-center gap-2">
                <User className="h-4 w-4 text-[#44208C]" />
                Personal & Academic Preferences
              </CardTitle>
            </CardHeader>
            <CardContent className="p-6">
              <form onSubmit={handleUpdateProfile} className="space-y-4 text-xs">
                <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
                  <div className="space-y-1.5">
                    <Label className="font-bold text-slate-700">Full Name</Label>
                    <Input value={name} onChange={e => setName(e.target.value)} className="text-xs bg-slate-50" />
                  </div>
                  <div className="space-y-1.5">
                    <Label className="font-bold text-slate-700">Email Address (Read-only)</Label>
                    <Input value={email} disabled className="text-xs bg-slate-100 text-slate-500" />
                  </div>
                </div>

                <div className="grid grid-cols-1 sm:grid-cols-3 gap-4 border-t pt-4">
                  <div className="space-y-1.5">
                    <Label className="font-bold text-slate-700">Curriculum Framework</Label>
                    <Select value={curriculum} onValueChange={setCurriculum}>
                      <SelectTrigger className="bg-slate-50 text-xs"><SelectValue /></SelectTrigger>
                      <SelectContent>
                        <SelectItem value="CAPS">CAPS (National South Africa)</SelectItem>
                        <SelectItem value="IEB">IEB (Independent South Africa)</SelectItem>
                        <SelectItem value="Cambridge International">Cambridge International</SelectItem>
                        <SelectItem value="IB">International Baccalaureate</SelectItem>
                      </SelectContent>
                    </Select>
                  </div>

                  <div className="space-y-1.5">
                    <Label className="font-bold text-slate-700">Grade Level</Label>
                    <Select value={grade} onValueChange={setGrade}>
                      <SelectTrigger className="bg-slate-50 text-xs"><SelectValue /></SelectTrigger>
                      <SelectContent>
                        <SelectItem value="Grade 10">Grade 10</SelectItem>
                        <SelectItem value="Grade 11">Grade 11</SelectItem>
                        <SelectItem value="Grade 12">Grade 12 (Matric)</SelectItem>
                      </SelectContent>
                    </Select>
                  </div>

                  <div className="space-y-1.5">
                    <Label className="font-bold text-slate-700">Teaching Language</Label>
                    <Select value={language} onValueChange={setLanguage}>
                      <SelectTrigger className="bg-slate-50 text-xs"><SelectValue /></SelectTrigger>
                      <SelectContent>
                        <SelectItem value="English">English</SelectItem>
                        <SelectItem value="Afrikaans">Afrikaans</SelectItem>
                        <SelectItem value="isiZulu">isiZulu</SelectItem>
                        <SelectItem value="isiXhosa">isiXhosa</SelectItem>
                      </SelectContent>
                    </Select>
                  </div>
                </div>

                <div className="pt-2">
                  <Button type="submit" className="bg-[#44208C] hover:bg-[#33186B] text-white font-bold text-xs">
                    Save Profile Settings
                  </Button>
                </div>
              </form>
            </CardContent>
          </Card>
        </TabsContent>

        {/* Security Tab */}
        <TabsContent value="security" className="space-y-4 pt-4">
          <Card className="bg-white border-slate-200 shadow-sm">
            <CardHeader className="pb-3 border-b border-slate-100">
              <CardTitle className="text-sm font-bold text-[#11152B] flex items-center gap-2">
                <Lock className="h-4 w-4 text-[#44208C]" />
                Change Password & Authentication Security
              </CardTitle>
            </CardHeader>
            <CardContent className="p-6">
              <form onSubmit={handleChangePassword} className="space-y-4 text-xs max-w-md">
                <div className="space-y-1.5">
                  <Label className="font-bold text-slate-700">Current Password</Label>
                  <Input type="password" value={currentPassword} onChange={e => setCurrentPassword(e.target.value)} className="text-xs bg-slate-50" />
                </div>
                <div className="space-y-1.5">
                  <Label className="font-bold text-slate-700">New Password</Label>
                  <Input type="password" value={newPassword} onChange={e => setNewPassword(e.target.value)} className="text-xs bg-slate-50" />
                </div>
                <div className="space-y-1.5">
                  <Label className="font-bold text-slate-700">Confirm New Password</Label>
                  <Input type="password" value={confirmPassword} onChange={e => setConfirmPassword(e.target.value)} className="text-xs bg-slate-50" />
                </div>
                <Button type="submit" className="bg-[#44208C] hover:bg-[#33186B] text-white font-bold text-xs">
                  Update Password
                </Button>
              </form>
            </CardContent>
          </Card>
        </TabsContent>

        {/* Notifications Tab */}
        <TabsContent value="notifications" className="space-y-4 pt-4">
          <Card className="bg-white border-slate-200 shadow-sm">
            <CardHeader className="pb-3 border-b border-slate-100">
              <CardTitle className="text-sm font-bold text-[#11152B] flex items-center gap-2">
                <Bell className="h-4 w-4 text-[#44208C]" />
                Notification & Study Reminder Preferences
              </CardTitle>
            </CardHeader>
            <CardContent className="p-6 space-y-4 text-xs">
              <div className="flex items-center justify-between p-3 border rounded-lg bg-slate-50">
                <div>
                  <div className="font-bold text-[#11152B]">20-Minute Study Session Reminders</div>
                  <div className="text-slate-500 text-[11px]">Receive popup alerts 20 minutes prior to scheduled study sessions</div>
                </div>
                <Switch checked={enable20MinReminders} onCheckedChange={setEnable20MinReminders} />
              </div>

              <div className="flex items-center justify-between p-3 border rounded-lg bg-slate-50">
                <div>
                  <div className="font-bold text-[#11152B]">Email Study Digest & Reminders</div>
                  <div className="text-slate-500 text-[11px]">Receive weekly academic progress digests via email</div>
                </div>
                <Switch checked={enableEmailAlerts} onCheckedChange={setEnableEmailAlerts} />
              </div>
            </CardContent>
          </Card>
        </TabsContent>
      </Tabs>
    </div>
  );
}
