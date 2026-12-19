import React, { useState } from 'react';
import { Card, CardContent, CardHeader, CardTitle, CardDescription } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { Textarea } from '@/components/ui/textarea';
import { Badge } from '@/components/ui/badge';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select';
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@/components/ui/tabs';
import { BookOpen, Upload, ShieldCheck, DollarSign, FileText, CheckCircle2, AlertTriangle, Clock, Lock } from 'lucide-react';
import { useAuth } from '@/contexts/AuthContext';
import LampOfWisdomLogo from '@/components/common/LampOfWisdomLogo';
import { toast } from 'sonner';

interface PublisherBookSubmission {
  bookId: string;
  title: string;
  author: string;
  isbn: string;
  subject: string;
  grade: string;
  curriculum: string;
  individualPriceZAR: number;
  accessDurationMonths: number;
  uploadState: string; // DRAFT, UPLOADED, QUARANTINED, VALIDATING, PROCESSING, RIGHTS_VERIFICATION, READY_FOR_REVIEW, APPROVED, PUBLISHED
  uploadedAt: string;
}

const INITIAL_SUBMISSIONS: PublisherBookSubmission[] = [
  {
    bookId: 'bk_pub_001',
    title: 'Advanced Mathematics Grade 12 Exemplar',
    author: 'Nkanyezi Mathematics Panel',
    isbn: '978-0-620-88112-0',
    subject: 'Mathematics',
    grade: 'Grade 12',
    curriculum: 'CAPS',
    individualPriceZAR: 195.00,
    accessDurationMonths: 12,
    uploadState: 'READY_FOR_REVIEW',
    uploadedAt: 'Today at 09:15'
  }
];

export default function PublisherStudioPage() {
  const { user } = useAuth();
  const [submissions, setSubmissions] = useState<PublisherBookSubmission[]>(INITIAL_SUBMISSIONS);
  const [title, setTitle] = useState('');
  const [author, setAuthor] = useState('');
  const [isbn, setIsbn] = useState('');
  const [subject, setSubject] = useState('Mathematics');
  const [grade, setGrade] = useState('Grade 12');
  const [curriculum, setCurriculum] = useState('CAPS');
  const [proposedPrice, setProposedPrice] = useState(180);
  const [accessDuration, setAccessDuration] = useState(12);
  const [description, setDescription] = useState('');
  const [isSubmitting, setIsSubmitting] = useState(false);

  const handleUploadSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    if (!title.trim() || !author.trim() || !isbn.trim()) {
      toast.error('Please complete book title, author, and ISBN.');
      return;
    }

    setIsSubmitting(true);
    setTimeout(() => {
      const newSubmission: PublisherBookSubmission = {
        bookId: `bk_pub_${Date.now()}`,
        title: title.trim(),
        author: author.trim(),
        isbn: isbn.trim(),
        subject,
        grade,
        curriculum,
        individualPriceZAR: proposedPrice,
        accessDurationMonths: accessDuration,
        uploadState: 'RIGHTS_VERIFICATION',
        uploadedAt: 'Just now'
      };

      setSubmissions(prev => [newSubmission, ...prev]);
      setTitle('');
      setAuthor('');
      setIsbn('');
      setDescription('');
      setIsSubmitting(false);
      toast.success(`Book "${newSubmission.title}" submitted for rights verification & review!`);
    }, 800);
  };

  return (
    <div className="space-y-6 text-[#11152B] font-sans">
      {/* Header */}
      <div className="flex flex-col md:flex-row items-start md:items-center justify-between gap-4 border-b border-slate-200 pb-4">
        <div className="space-y-1">
          <div className="flex items-center gap-2">
            <LampOfWisdomLogo height={40} />
            <Badge className="bg-[#44208C] text-white">Publisher Publishing Studio</Badge>
            <Badge variant="outline" className="border-amber-400 text-amber-900 bg-amber-50 font-bold">
              Model B Individual Book Pricing
            </Badge>
          </div>
          <h1 className="text-2xl sm:text-3xl font-extrabold text-[#11152B]">
            Verified Publisher & Rights Holder Portal
          </h1>
          <p className="text-xs text-slate-600">
            Upload educational books, configure individual pricing (ZAR), submit rights documentation & track 14-state review pipeline.
          </p>
        </div>

        <div className="flex items-center gap-2 bg-white p-2 rounded-xl border border-slate-200 shadow-xs">
          <ShieldCheck className="h-5 w-5 text-emerald-600 ml-2" />
          <div className="pr-2 text-right">
            <span className="text-xs font-bold text-[#11152B] block">{user?.name || 'Verified Publisher'}</span>
            <span className="text-[10px] text-slate-500">Model B Commercial Partner</span>
          </div>
        </div>
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        {/* Book Upload Form */}
        <Card className="lg:col-span-1 bg-white border-slate-200 shadow-sm">
          <CardHeader className="bg-purple-50/70 pb-3 border-b border-purple-100">
            <CardTitle className="text-sm font-bold text-[#44208C] flex items-center gap-2">
              <Upload className="h-4 w-4 text-[#C9A34E]" />
              Upload New Book (PDF/EPUB)
            </CardTitle>
            <CardDescription className="text-xs text-slate-600">
              Submit original book asset and configure Model B individual commercial terms.
            </CardDescription>
          </CardHeader>
          <CardContent className="p-4 pt-4">
            <form onSubmit={handleUploadSubmit} className="space-y-3 text-xs">
              <div className="space-y-1">
                <Label className="font-bold text-slate-700">Book Title *</Label>
                <Input placeholder="e.g. Physical Sciences Grade 12 Exemplar" value={title} onChange={e => setTitle(e.target.value)} className="text-xs bg-slate-50" />
              </div>

              <div className="space-y-1">
                <Label className="font-bold text-slate-700">Author(s) *</Label>
                <Input placeholder="e.g. Dr. S. Dlamini" value={author} onChange={e => setAuthor(e.target.value)} className="text-xs bg-slate-50" />
              </div>

              <div className="space-y-1">
                <Label className="font-bold text-slate-700">ISBN / Identifier *</Label>
                <Input placeholder="e.g. 978-0-620-99881-1" value={isbn} onChange={e => setIsbn(e.target.value)} className="text-xs bg-slate-50" />
              </div>

              <div className="grid grid-cols-2 gap-2">
                <div className="space-y-1">
                  <Label className="font-bold text-slate-700">Subject</Label>
                  <Select value={subject} onValueChange={setSubject}>
                    <SelectTrigger className="text-xs bg-slate-50"><SelectValue /></SelectTrigger>
                    <SelectContent>
                      <SelectItem value="Mathematics">Mathematics</SelectItem>
                      <SelectItem value="Physical Sciences">Physical Sciences</SelectItem>
                      <SelectItem value="Life Sciences">Life Sciences</SelectItem>
                      <SelectItem value="English">English</SelectItem>
                      <SelectItem value="Accounting">Accounting</SelectItem>
                    </SelectContent>
                  </Select>
                </div>

                <div className="space-y-1">
                  <Label className="font-bold text-slate-700">Grade</Label>
                  <Select value={grade} onValueChange={setGrade}>
                    <SelectTrigger className="text-xs bg-slate-50"><SelectValue /></SelectTrigger>
                    <SelectContent>
                      <SelectItem value="Grade 10">Grade 10</SelectItem>
                      <SelectItem value="Grade 11">Grade 11</SelectItem>
                      <SelectItem value="Grade 12">Grade 12</SelectItem>
                    </SelectContent>
                  </Select>
                </div>
              </div>

              <div className="grid grid-cols-2 gap-2">
                <div className="space-y-1">
                  <Label className="font-bold text-slate-700">Individual Price (ZAR)</Label>
                  <Input type="number" value={proposedPrice} onChange={e => setProposedPrice(Number(e.target.value))} className="text-xs bg-slate-50 font-bold text-[#44208C]" />
                </div>

                <div className="space-y-1">
                  <Label className="font-bold text-slate-700">Access Period</Label>
                  <Select value={String(accessDuration)} onValueChange={v => setAccessDuration(Number(v))}>
                    <SelectTrigger className="text-xs bg-slate-50"><SelectValue /></SelectTrigger>
                    <SelectContent>
                      <SelectItem value="6">6 Months</SelectItem>
                      <SelectItem value="12">12 Months (1 Year)</SelectItem>
                    </SelectContent>
                  </Select>
                </div>
              </div>

              <div className="space-y-1">
                <Label className="font-bold text-slate-700">Description</Label>
                <Textarea placeholder="Summary of chapters and CAPS/IEB coverage..." value={description} onChange={e => setDescription(e.target.value)} className="text-xs bg-slate-50 min-h-[60px]" />
              </div>

              <Button type="submit" disabled={isSubmitting} className="w-full bg-[#44208C] hover:bg-[#33186B] text-white font-bold text-xs">
                {isSubmitting ? 'Uploading Asset...' : 'Upload & Submit for Review'}
              </Button>
            </form>
          </CardContent>
        </Card>

        {/* Submissions & Rights Review Queue */}
        <div className="lg:col-span-2 space-y-4">
          <Card className="bg-white border-slate-200 shadow-sm">
            <CardHeader className="pb-3 border-b border-slate-100">
              <CardTitle className="text-sm font-bold text-[#11152B] flex items-center justify-between">
                <span>Submitted Publisher Catalogue ({submissions.length})</span>
                <ShieldCheck className="h-4 w-4 text-emerald-600" />
              </CardTitle>
            </CardHeader>
            <CardContent className="p-4 space-y-3 text-xs">
              {submissions.map((sub) => (
                <div key={sub.bookId} className="p-4 border rounded-xl space-y-2 bg-slate-50">
                  <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-2">
                    <div>
                      <p className="font-bold text-sm text-[#11152B]">{sub.title}</p>
                      <p className="text-slate-500">{sub.author} • ISBN: {sub.isbn}</p>
                    </div>
                    <Badge className={
                      sub.uploadState === 'PUBLISHED' ? 'bg-emerald-600 text-white' :
                      sub.uploadState === 'APPROVED' ? 'bg-blue-600 text-white' : 'bg-amber-600 text-white'
                    }>
                      {sub.uploadState}
                    </Badge>
                  </div>

                  <div className="flex items-center justify-between pt-2 border-t text-[11px] text-slate-600">
                    <span>Target: {sub.curriculum} ({sub.grade}) • {sub.subject}</span>
                    <span className="font-bold text-[#44208C]">Individual Price: R{sub.individualPriceZAR}.00 ZAR / {sub.accessDurationMonths} mo</span>
                  </div>
                </div>
              ))}
            </CardContent>
          </Card>
        </div>
      </div>
    </div>
  );
}
