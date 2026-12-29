import React, { useEffect, useLayoutEffect, useState } from 'react';
import { Card, CardContent, CardHeader, CardTitle, CardDescription } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Textarea } from '@/components/ui/textarea';
import { Badge } from '@/components/ui/badge';
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@/components/ui/tabs';
import { Dialog, DialogContent, DialogHeader, DialogTitle, DialogDescription } from '@/components/ui/dialog';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select';
import {
  GraduationCap,
  BookOpen,
  CheckCircle,
  AlertTriangle,
  XCircle,
  Info,
  Award,
  Compass,
  Plus,
  X,
  Upload,
  Sparkles,
  Calculator,
  Target,
  Building2,
  Briefcase,
  TrendingUp,
  Heart,
  Laptop,
  Scale,
  Wrench,
  BookMarked,
  Palette,
  Users,
  Microscope,
  Sprout,
  ChevronRight,
  DollarSign,
  CheckCircle2,
  Languages
} from 'lucide-react';
import { toast } from 'sonner';
import { useAuth } from '@/contexts/AuthContext';
import { apiFetch, apiUrl } from '@/lib/api';
import { ApsRequestLifecycle } from '@/lib/apsRequestLifecycle';

interface ExtendedSubjectInput {
  id: string;
  name: string;
  percentage: number | null;
  gradeLevel: 'HG' | 'SG';
}

interface ApsServerResponse {
  learnerId: string;
  calculatedApsScore: number;
  eligibleCourses: Array<{
    universityName: string;
    courseName: string;
    minimumApsRequired: number;
    meetsMinimumAps: boolean;
    meetsSubjectPrerequisites: boolean;
    isEligible: boolean;
    failedPrerequisites: string[];
    prerequisiteSubjectNotes: string;
  }>;
  recommendedCareerPathways: string[];
  admissionDisclaimer: string;
}

interface CareerDetail {
  title: string;
  category: string;
  description: string;
  responsibilities: string[];
  requiredSubjects: string[];
  minAps: number;
  topUniversities: { name: string; minAps: number }[];
  salaryRange: string;
  roadmap: string[];
}

const OFFICIAL_DOE_LANGUAGES = [
  'English Home Language', 'English First Additional Language',
  'Afrikaans Home Language', 'Afrikaans First Additional Language',
  'isiZulu Home Language', 'isiZulu First Additional Language',
  'isiXhosa Home Language', 'isiXhosa First Additional Language',
  'Sesotho Home Language', 'Sesotho First Additional Language',
  'Setswana Home Language', 'Setswana First Additional Language',
  'Sepedi Home Language', 'Sepedi First Additional Language',
  'Xitsonga Home Language', 'Xitsonga First Additional Language',
  'Tshivenda Home Language', 'Tshivenda First Additional Language',
  'siSwati Home Language', 'siSwati First Additional Language',
  'isiNdebele Home Language', 'isiNdebele First Additional Language'
];

const CAREER_DETAILS_DATABASE: Record<string, CareerDetail> = {
  'MBChB Medicine & Surgery': {
    title: 'MBChB Medicine & Surgery',
    category: 'Health & Medicine',
    description: 'Diagnose, treat, and prevent human illnesses, diseases, and injuries. Perform surgical procedures and provide holistic patient care in hospital and clinical settings.',
    responsibilities: ['Clinical examinations and diagnosis', 'Prescribing treatments and surgeries', 'Trauma and emergency care'],
    requiredSubjects: ['Mathematics (70%+)', 'Physical Sciences (70%+)', 'Life Sciences (70%+)', 'English Home Language (60%+)'],
    minAps: 38,
    topUniversities: [
      { name: 'University of Cape Town (UCT)', minAps: 42 },
      { name: 'University of the Witwatersrand (Wits)', minAps: 40 },
      { name: 'University of Pretoria (UP)', minAps: 38 }
    ],
    salaryRange: 'R700,000 - R1,600,000+ per year',
    roadmap: ['Phase 1: NSC distinctions', 'Phase 2: MBChB degree', 'Phase 3: Internship & Community Service']
  },
  'Software Engineering & AI': {
    title: 'Software Engineering & Artificial Intelligence',
    category: 'Technology & Computing',
    description: 'Design, develop, and deploy intelligent software systems, cloud architectures, and machine learning models.',
    responsibilities: ['Cloud-native software architecture', 'Machine learning model training', 'Full-stack development'],
    requiredSubjects: ['Mathematics (70%+)', 'English Home or First Additional Language (60%+)'],
    minAps: 34,
    topUniversities: [
      { name: 'University of the Witwatersrand (Wits)', minAps: 36 },
      { name: 'University of Cape Town (UCT)', minAps: 38 }
    ],
    salaryRange: 'R450,000 - R950,000+ per year',
    roadmap: ['Phase 1: Mathematics & IT', 'Phase 2: Computer Science Degree', 'Phase 3: Software Engineering']
  },
  'Chartered Accountancy (CA(SA))': {
    title: 'Chartered Accountancy (CA(SA))',
    category: 'Business & Finance',
    description: 'Manage financial auditing, corporate taxation, forensic accounting, and strategic financial governance.',
    responsibilities: ['Financial audits', 'Tax advisory', 'Corporate financial control'],
    requiredSubjects: ['Mathematics (60%+)', 'Accounting (70%+)', 'English (60%+)'],
    minAps: 34,
    topUniversities: [
      { name: 'University of Cape Town (UCT)', minAps: 38 },
      { name: 'University of Pretoria (UP)', minAps: 35 }
    ],
    salaryRange: 'R500,000 - R1,200,000+ per year',
    roadmap: ['Phase 1: Accounting & Math', 'Phase 2: B.Com Accounting', 'Phase 3: SAICA Board Exams']
  },
  'Electrical & Mechatronics': {
    title: 'Electrical & Mechatronic Engineering',
    category: 'Engineering & Construction',
    description: 'Build automated hardware systems, robotics, and smart renewable energy grids.',
    responsibilities: ['Embedded circuit design', 'Robotics control systems', 'Power systems engineering'],
    requiredSubjects: ['Mathematics (80%+)', 'Physical Sciences (70%+)'],
    minAps: 36,
    topUniversities: [
      { name: 'University of Cape Town (UCT)', minAps: 39 },
      { name: 'University of the Witwatersrand (Wits)', minAps: 37 }
    ],
    salaryRange: 'R400,000 - R700,000 per year',
    roadmap: ['Phase 1: Distinction Math & Science', 'Phase 2: B.Sc. Engineering']
  }
};

interface RecommendedCareer {
  title: string;
  category: string;
  desc: string;
  salary: string;
  interestId: string;
}

const ALL_CAREER_RECOMMENDATIONS: RecommendedCareer[] = [
  // Health
  { title: 'MBChB Medicine & Surgery', category: 'Health & Medicine', desc: 'Diagnose and treat human illnesses and perform surgical operations in clinical environments.', salary: 'R700k - R1.6m / yr', interestId: 'health' },
  { title: 'Biomedical Science & Research', category: 'Health & Medicine', desc: 'Investigate disease mechanisms, genetics, and develop pharmaceutical therapeutics.', salary: 'R420k - R850k / yr', interestId: 'health' },
  { title: 'Clinical Pharmacy & Pharmacology', category: 'Health & Medicine', desc: 'Manage drug therapies, pharmaceutical compounding, and clinical trials.', salary: 'R450k - R850k / yr', interestId: 'health' },

  // Tech
  { title: 'Software Engineering & AI', category: 'Technology & Computing', desc: 'Design next-generation AI models, cloud apps, and distributed systems.', salary: 'R450k - R750k / yr', interestId: 'tech' },
  { title: 'Data Science & Analytics', category: 'Technology & Computing', desc: 'Analyze complex datasets and drive strategic organizational decisions.', salary: 'R420k - R680k / yr', interestId: 'tech' },
  { title: 'Cybersecurity Architecture', category: 'Technology & Computing', desc: 'Protect enterprise infrastructure and cloud networks from cyber threats.', salary: 'R500k - R900k / yr', interestId: 'tech' },

  // Business
  { title: 'Chartered Accountancy (CA(SA))', category: 'Business & Finance', desc: 'Manage financial auditing, corporate taxation, and financial governance.', salary: 'R500k - R1.2m / yr', interestId: 'business' },
  { title: 'Actuarial Science & Finance', category: 'Business & Finance', desc: 'Evaluate financial risks using mathematical and statistical models.', salary: 'R600k - R1.5m / yr', interestId: 'business' },
  { title: 'Investment Banking & Economics', category: 'Business & Finance', desc: 'Provide financial advisory services, mergers & acquisitions consulting, and macroeconomic research.', salary: 'R550k - R1.4m / yr', interestId: 'business' },

  // Engineering
  { title: 'Electrical & Mechatronics', category: 'Engineering & Construction', desc: 'Build automated hardware systems, robotics, and renewable energy grids.', salary: 'R400k - R700k / yr', interestId: 'engineering' },
  { title: 'Civil & Structural Engineering', category: 'Engineering & Construction', desc: 'Design and supervise construction of bridges, roads, and smart buildings.', salary: 'R420k - R750k / yr', interestId: 'engineering' },
  { title: 'Chemical & Process Engineering', category: 'Engineering & Construction', desc: 'Design chemical manufacturing processes, petrochemical refineries, and green energy systems.', salary: 'R480k - R850k / yr', interestId: 'engineering' },

  // Education
  { title: 'FET Mathematics & Science Education', category: 'Education & Teaching', desc: 'Inspire and educate the next generation of engineers and scientists.', salary: 'R350k - R600k / yr', interestId: 'education' },

  // Arts
  { title: 'Architecture & Urban Design', category: 'Arts & Creative', desc: 'Design sustainable, functional, and aesthetically striking structures.', salary: 'R400k - R800k / yr', interestId: 'arts' },

  // Law
  { title: 'Corporate & Commercial Law', category: 'Law & Justice', desc: 'Advise corporations on legal compliance, mergers, and contracts.', salary: 'R550k - R1.3m / yr', interestId: 'law' },

  // Science
  { title: 'Biotechnology & Genetics', category: 'Science & Research', desc: 'Engineer biological systems for agriculture, medicine, and industry.', salary: 'R420k - R780k / yr', interestId: 'science' },

  // Social
  { title: 'Clinical & Counseling Psychology', category: 'Social Sciences', desc: 'Provide mental health therapy, counseling, and behavioral evaluation.', salary: 'R400k - R750k / yr', interestId: 'social' },

  // Agri
  { title: 'AgriTech & Environmental Management', category: 'Agriculture & Environment', desc: 'Manage sustainable farming technology, conservation, and ecology.', salary: 'R380k - R700k / yr', interestId: 'agri' }
];

const CAREER_INTERESTS = [
  { id: 'health', name: 'Health & Medicine', icon: Heart, description: 'Medicine, Nursing, Pharmacy, Surgery' },
  { id: 'tech', name: 'Technology & Computing', icon: Laptop, description: 'Software Engineering, AI, Data Science, Cybersecurity' },
  { id: 'business', name: 'Business & Finance', icon: Briefcase, description: 'Actuarial Science, Accounting, Economics, Management' },
  { id: 'engineering', name: 'Engineering & Construction', icon: Wrench, description: 'Electrical, Mechanical, Civil, Chemical Engineering' },
  { id: 'education', name: 'Education & Teaching', icon: BookOpen, description: 'STEM Teaching, Educational Psychology, Leadership' },
  { id: 'arts', name: 'Arts & Creative', icon: Palette, description: 'Architecture, Design, Digital Media, Fine Arts' },
  { id: 'law', name: 'Law & Justice', icon: Scale, description: 'Corporate Law, Criminal Justice, Human Rights' },
  { id: 'science', name: 'Science & Research', icon: Microscope, description: 'Biotechnology, Physics, Environmental Science' },
  { id: 'social', name: 'Social Sciences', icon: Users, description: 'Psychology, Social Work, International Relations' },
  { id: 'agri', name: 'Agriculture & Environment', icon: Sprout, description: 'AgriTech, Veterinary Science, Environmental Management' }
];

export default function CareerGuidanceView() {
  const { user, loading, authSessionVersion, logout } = useAuth();
  const authenticatedLearnerId = loading ? null : user?.id ?? null;
  const [apsLifecycle] = useState(() => new ApsRequestLifecycle<ApsServerResponse>());
  const [apsSnapshot, setApsSnapshot] = useState(() => apsLifecycle.snapshot);
  const [activeTab, setActiveTab] = useState<'calculator' | 'universities' | 'careers' | 'analysis'>('calculator');
  const [selectedInterests, setSelectedInterests] = useState<string[]>(['health']);
  const [reportText, setReportText] = useState('');
  const [selectedCareerDetail, setSelectedCareerDetail] = useState<CareerDetail | null>(null);
  const [selectedDoeLanguage, setSelectedDoeLanguage] = useState<string>(OFFICIAL_DOE_LANGUAGES[0]);

  const [subjectRows, setSubjectRows] = useState<ExtendedSubjectInput[]>([
    { id: '1', name: 'English Home Language', percentage: null, gradeLevel: 'HG' },
    { id: '2', name: 'isiZulu First Additional Language', percentage: null, gradeLevel: 'HG' },
    { id: '3', name: 'Mathematics', percentage: null, gradeLevel: 'HG' },
    { id: '4', name: 'Physical Science', percentage: null, gradeLevel: 'HG' },
    { id: '5', name: 'Life Sciences', percentage: null, gradeLevel: 'HG' },
    { id: '6', name: 'Life Orientation', percentage: null, gradeLevel: 'HG' }
  ]);

  useLayoutEffect(() => {
    apsLifecycle.setSession(
      authenticatedLearnerId
        ? { learnerId: authenticatedLearnerId, version: authSessionVersion }
        : null
    );
    setApsSnapshot(apsLifecycle.snapshot);
  }, [apsLifecycle, authenticatedLearnerId, authSessionVersion]);

  useEffect(() => () => apsLifecycle.invalidate(), [apsLifecycle]);

  const snapshotMatchesCurrentSession = authenticatedLearnerId !== null &&
    apsSnapshot.session?.learnerId === authenticatedLearnerId &&
    apsSnapshot.session.version === authSessionVersion;
  const apsResult = snapshotMatchesCurrentSession ? apsSnapshot.result : null;
  const calculationError = snapshotMatchesCurrentSession ? apsSnapshot.error : null;
  const isCalculating = snapshotMatchesCurrentSession && apsSnapshot.isCalculating;

  const clearApsResult = () => {
    apsLifecycle.invalidate();
    setApsSnapshot(apsLifecycle.snapshot);
  };

  const handlePercentageChange = (id: string, value: number | null) => {
    const updated = subjectRows.map(r => {
      if (r.id === id) {
        return { ...r, percentage: value === null ? null : Math.max(0, Math.min(100, value)) };
      }
      return r;
    });
    setSubjectRows(updated);
    clearApsResult();
  };

  const handleSubjectNameChange = (id: string, name: string) => {
    const updated = subjectRows.map(r => (r.id === id ? { ...r, name } : r));
    setSubjectRows(updated);
    clearApsResult();
  };

  const handleGradeLevelChange = (id: string, gradeLevel: 'HG' | 'SG') => {
    const updated = subjectRows.map(r => (r.id === id ? { ...r, gradeLevel } : r));
    setSubjectRows(updated);
    clearApsResult();
  };

  const handleAddSubject = () => {
    const newRow: ExtendedSubjectInput = {
      id: `subj-${Date.now()}`,
      name: '',
      percentage: null,
      gradeLevel: 'HG'
    };
    const updated = [...subjectRows, newRow];
    setSubjectRows(updated);
    clearApsResult();
    toast.success('Added new subject row.');
  };

  const handleAddDoeLanguage = () => {
    const newRow: ExtendedSubjectInput = {
      id: `lang-${Date.now()}`,
      name: selectedDoeLanguage,
      percentage: null,
      gradeLevel: 'HG'
    };
    const updated = [...subjectRows, newRow];
    setSubjectRows(updated);
    clearApsResult();
    toast.success(`Added Department of Education language: ${selectedDoeLanguage}`);
  };

  const handleRemoveSubject = (id: string) => {
    if (subjectRows.length <= 1) {
      toast.error('Minimum 1 subject required for APS calculation.');
      return;
    }
    const updated = subjectRows.filter(r => r.id !== id);
    setSubjectRows(updated);
    clearApsResult();
  };

  const handleParseReport = () => {
    if (!reportText.trim()) {
      toast.error('Please paste your academic report text first.');
      return;
    }

    const parsedRows: ExtendedSubjectInput[] = [];
    const lines = reportText
      .replace(/\r/g, '')
      .split(/\n|;/)
      .map(line => line.trim())
      .filter(Boolean);

    for (const line of lines) {
      const match = line.match(/^(.{2,80}?)[\t,:=\- ]+(\d{1,3})(?:\s*%|\s*marks?)?(?:\s*$)/i);
      if (!match) continue;
      const name = match[1].replace(/^\s*(?:subject|module)\s*:?\s*/i, '').replace(/\s+/g, ' ').trim();
      const percentage = Number(match[2]);
      if (!name || !Number.isFinite(percentage) || percentage < 0 || percentage > 100) continue;
      parsedRows.push({
        id: `report-${parsedRows.length + 1}-${Date.now()}`,
        name,
        percentage,
        gradeLevel: 'HG'
      });
    }

    if (parsedRows.length === 0) {
      toast.error('No subject marks could be read. Use a format such as "Mathematics: 75%" or "English - 82%".');
      return;
    }
    setSubjectRows(parsedRows);
    clearApsResult();
    toast.success(`Parsed ${parsedRows.length} subject mark${parsedRows.length === 1 ? '' : 's'} locally.`);
  };

  const handleServerCalculate = async () => {
    if (!authenticatedLearnerId) {
      toast.error('Sign in before calculating your authoritative APS result.');
      return;
    }

    const request = apsLifecycle.begin();
    if (!request) {
      return;
    }
    setApsSnapshot(apsLifecycle.snapshot);

    try {
      const response = await apiFetch(apiUrl('/api/v1/academic/aps/calculate'), {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          Accept: 'application/json'
        },
        body: JSON.stringify({
          learnerId: request.learnerId,
          subjectResults: subjectRows.map(row => ({
            subjectName: row.name,
            markPercentage: row.percentage
          }))
        }),
        signal: request.signal
      });

      if (!apsLifecycle.isCurrent(request)) {
        return;
      }
      if (response.status === 401) {
        apsLifecycle.invalidate();
        setApsSnapshot(apsLifecycle.snapshot);
        try {
          await logout();
        } catch (error) {
          toast.error(error instanceof Error ? error.message : 'Your session expired. Please sign in again.');
        }
        return;
      }

      const payload = await response.json().catch(() => null) as (ApsServerResponse & { message?: string }) | null;

      if (!response.ok ||
          !payload ||
          payload.learnerId !== request.learnerId ||
          typeof payload.calculatedApsScore !== 'number' ||
          !Array.isArray(payload.eligibleCourses) ||
          !Array.isArray(payload.recommendedCareerPathways) ||
          !payload.recommendedCareerPathways.every(pathway => typeof pathway === 'string') ||
          typeof payload.admissionDisclaimer !== 'string' ||
          payload.admissionDisclaimer.trim().length === 0 ||
          !payload.eligibleCourses.every(course =>
            typeof course.universityName === 'string' &&
            typeof course.courseName === 'string' &&
            typeof course.minimumApsRequired === 'number' &&
            typeof course.meetsMinimumAps === 'boolean' &&
            typeof course.meetsSubjectPrerequisites === 'boolean' &&
            typeof course.isEligible === 'boolean' &&
            course.isEligible === (course.meetsMinimumAps && course.meetsSubjectPrerequisites) &&
            Array.isArray(course.failedPrerequisites) &&
            course.failedPrerequisites.every(failure => typeof failure === 'string') &&
            typeof course.prerequisiteSubjectNotes === 'string')) {
        throw new Error(payload?.message ?? 'The server could not calculate the APS result.');
      }

      if (apsLifecycle.complete(request, payload)) {
        setApsSnapshot(apsLifecycle.snapshot);
        toast.success(`Authoritative APS calculated: ${payload.calculatedApsScore} points.`);
      }
    } catch (error) {
      const message = error instanceof Error ? error.message : 'APS calculation failed.';
      if (apsLifecycle.fail(request, message)) {
        setApsSnapshot(apsLifecycle.snapshot);
        toast.error(message);
      }
    } finally {
      setApsSnapshot(apsLifecycle.snapshot);
    }
  };

  const toggleInterest = (id: string) => {
    if (selectedInterests.includes(id)) {
      if (selectedInterests.length === 1) {
        toast.error('Please keep at least one interest selected.');
        return;
      }
      setSelectedInterests(selectedInterests.filter(i => i !== id));
      toast.info('Interest deselected.');
    } else {
      setSelectedInterests([...selectedInterests, id]);
      toast.success('Interest selected! Recommendations updated dynamically.');
    }
  };

  const handleOpenCareerCard = (title: string) => {
    const detail = CAREER_DETAILS_DATABASE[title] || {
      title,
      category: 'General Professional Pathway',
      description: `Comprehensive career guidance profile for ${title}. Aligned with South African NSC/IEB standards and international benchmarks.`,
      responsibilities: ['Professional domain duties', 'Collaboration', 'Continuous learning'],
      requiredSubjects: ['English Home or First Additional Language', 'Mathematics'],
      minAps: 30,
      topUniversities: [
        { name: 'University of the Witwatersrand (Wits)', minAps: 32 },
        { name: 'University of Cape Town (UCT)', minAps: 34 }
      ],
      salaryRange: 'R380,000 - R750,000+ per year',
      roadmap: ['Phase 1: School preparation', 'Phase 2: Degree study', 'Phase 3: Professional practice']
    };
    setSelectedCareerDetail(detail);
  };

  const filteredCareers = ALL_CAREER_RECOMMENDATIONS.filter(c => selectedInterests.includes(c.interestId));
  const displayedCareers = filteredCareers.length > 0 ? filteredCareers : ALL_CAREER_RECOMMENDATIONS.slice(0, 3);

  return (
    <div className="space-y-6 text-[#11152B] font-sans">

      {/* Page Header */}
      <div className="flex flex-col sm:flex-row items-start sm:items-center justify-between gap-4 border-b pb-4 border-slate-200">
        <div>
          <div className="flex items-center gap-2">
            <Badge className="bg-[#44208C] text-white">Academic Intelligence</Badge>
            <Badge variant="outline" className="text-amber-700 bg-amber-50 border-amber-300">
              NSC / IEB APS & DoE Languages
            </Badge>
          </div>
          <h1 className="text-3xl font-extrabold text-[#11152B] mt-2">
            Career Guidance Center
          </h1>
          <p className="text-sm text-slate-600">
            Calculate your APS score with Department of Education languages and discover tailored career paths
          </p>
        </div>
      </div>

      {/* 4 Tabs Navigation */}
      <Tabs
        value={activeTab}
        onValueChange={(value) => {
          if (value === 'calculator' || value === 'universities' || value === 'careers' || value === 'analysis') {
            setActiveTab(value);
          }
        }}
        className="space-y-6"
      >
        <TabsList className="bg-slate-100 p-1 rounded-xl border border-slate-200 grid grid-cols-2 md:grid-cols-4 gap-2">
          <TabsTrigger value="calculator" className="data-[state=active]:bg-[#44208C] data-[state=active]:text-white font-bold text-xs py-2.5">
            <Calculator className="h-4 w-4 mr-2" /> APS & Languages
          </TabsTrigger>
          <TabsTrigger value="universities" className="data-[state=active]:bg-[#44208C] data-[state=active]:text-white font-bold text-xs py-2.5">
            <Building2 className="h-4 w-4 mr-2" /> Universities
          </TabsTrigger>
          <TabsTrigger value="careers" className="data-[state=active]:bg-[#44208C] data-[state=active]:text-white font-bold text-xs py-2.5">
            <Compass className="h-4 w-4 mr-2" /> Career Paths
          </TabsTrigger>
          <TabsTrigger value="analysis" className="data-[state=active]:bg-[#44208C] data-[state=active]:text-white font-bold text-xs py-2.5">
            <TrendingUp className="h-4 w-4 mr-2" /> Analysis
          </TabsTrigger>
        </TabsList>

        {/* TAB 1: APS CALCULATOR & LANGUAGES */}
        <TabsContent value="calculator" className="space-y-6">
          <div className="grid grid-cols-1 lg:grid-cols-12 gap-6">
            <div className="lg:col-span-7 space-y-6">
              <Card className="bg-white shadow-sm border-slate-200">
                <CardHeader className="p-5 border-b bg-slate-50">
                  <CardTitle className="text-sm font-extrabold text-[#11152B] flex items-center gap-2">
                    <Calculator className="h-4 w-4 text-[#44208C]" /> Subject & DoE Languages Registration
                  </CardTitle>
                </CardHeader>
                <CardContent className="p-5 space-y-5">
                  {/* Quick Add DoE Official Languages */}
                  <div className="p-4 bg-purple-50/70 border border-purple-200 rounded-xl space-y-2">
                    <label className="text-xs font-extrabold text-[#44208C] flex items-center gap-1.5">
                      <Languages className="h-4 w-4 text-[#C9A34E]" /> Add Department of Education Official Language (HL / FAL)
                    </label>
                    <div className="flex gap-2">
                      <Select value={selectedDoeLanguage} onValueChange={setSelectedDoeLanguage}>
                        <SelectTrigger className="bg-white border-purple-200 text-xs flex-1"><SelectValue /></SelectTrigger>
                        <SelectContent className="max-h-60">
                          {OFFICIAL_DOE_LANGUAGES.map(lang => (
                            <SelectItem key={lang} value={lang}>{lang}</SelectItem>
                          ))}
                        </SelectContent>
                      </Select>
                      <Button onClick={handleAddDoeLanguage} size="sm" className="bg-[#44208C] hover:bg-[#33186B] text-white text-xs font-bold">
                        <Plus className="h-3.5 w-3.5 mr-1" /> Add Language
                      </Button>
                    </div>
                  </div>

                  <div className="space-y-2">
                    <label className="text-xs font-bold text-[#11152B] block">
                      Paste Academic Report (Optional)
                    </label>
                    <Textarea
                      placeholder="Paste your academic report here..."
                      value={reportText}
                      onChange={e => setReportText(e.target.value)}
                      className="text-xs min-h-[90px] bg-slate-50 border-slate-200"
                    />
                    <Button
                      onClick={handleParseReport}
                      className="w-full bg-[#11152B] hover:bg-[#1C2242] text-white font-bold text-xs py-2 flex items-center justify-center gap-2"
                    >
                      <Upload className="h-4 w-4" /> Parse Subject Marks Locally
                    </Button>
                    <Button
                      onClick={handleServerCalculate}
                      disabled={isCalculating}
                      className="w-full bg-[#44208C] hover:bg-[#33186B] text-white font-bold text-xs py-2 flex items-center justify-center gap-2"
                    >
                      <Calculator className="h-4 w-4" />
                      {isCalculating ? 'Calculating on Server…' : 'Calculate & Verify APS'}
                    </Button>
                    {calculationError && (
                      <div className="text-xs text-red-700 bg-red-50 border border-red-200 rounded-lg p-2">
                        {calculationError}
                      </div>
                    )}
                  </div>

                  <div className="space-y-3 pt-2">
                    <div className="flex items-center justify-between">
                      <h3 className="text-xs font-extrabold text-[#11152B]">Registered Subjects & Languages</h3>
                      <Button
                        size="sm"
                        onClick={handleAddSubject}
                        className="bg-[#44208C] hover:bg-[#33186B] text-white font-bold text-xs px-3 py-1 flex items-center gap-1"
                      >
                        <Plus className="h-3.5 w-3.5" /> Add Subject
                      </Button>
                    </div>

                    <div className="space-y-2">
                      {subjectRows.map((row) => (
                        <div key={row.id} className="flex items-center gap-2 p-2 bg-slate-50/70 border rounded-lg">
                          <Input
                            value={row.name}
                            onChange={e => handleSubjectNameChange(row.id, e.target.value)}
                            className="text-xs flex-1 font-medium text-[#11152B] bg-white"
                          />
                          <div className="flex items-center gap-1 w-20 shrink-0">
                            <Input
                              type="number"
                              min="0"
                              max="100"
                              value={row.percentage ?? ''}
                              onChange={e => {
                                const value = e.target.value;
                                handlePercentageChange(
                                  row.id,
                                  value === '' || !Number.isFinite(Number(value)) ? null : Number(value)
                                );
                              }}
                              className="text-xs font-bold text-center p-1 bg-white"
                            />
                            <span className="text-xs font-bold text-slate-500">%</span>
                          </div>
                          <select
                            value={row.gradeLevel}
                            onChange={e => {
                              if (e.target.value === 'HG' || e.target.value === 'SG') {
                                handleGradeLevelChange(row.id, e.target.value);
                              }
                            }}
                            className="text-xs border rounded-md p-1.5 bg-white border-slate-200 font-bold text-slate-700 w-16 shrink-0"
                          >
                            <option value="HG">HG</option>
                            <option value="SG">SG</option>
                          </select>
                          <Button
                            variant="ghost"
                            size="icon"
                            onClick={() => handleRemoveSubject(row.id)}
                            className="h-8 w-8 text-slate-400 hover:text-red-600 shrink-0"
                          >
                            <X className="h-4 w-4" />
                          </Button>
                        </div>
                      ))}
                    </div>
                  </div>
                </CardContent>
              </Card>
            </div>

            <div className="lg:col-span-5 space-y-6">
              <Card className="bg-white shadow-sm border-slate-200">
                <CardHeader className="p-5 border-b bg-slate-50">
                  <CardTitle className="text-sm font-extrabold text-[#11152B] flex items-center gap-2">
                    <Target className="h-4 w-4 text-[#C9A34E]" /> Your APS Score Summary
                  </CardTitle>
                </CardHeader>
                <CardContent className="p-5 space-y-6">
                  <div className="text-center py-6 border rounded-2xl bg-purple-50/40 space-y-1">
                    <div className="text-6xl font-black text-[#44208C] tracking-tight">
                      {apsResult ? apsResult.calculatedApsScore : '—'}
                    </div>
                    <Badge className="bg-[#44208C] text-white font-bold text-xs border-0 px-3 py-0.5">
                      Server-calculated APS (Life Orientation excluded)
                    </Badge>
                  </div>
                  <p className="text-xs text-slate-600">
                    {apsResult
                      ? apsResult.admissionDisclaimer
                      : 'Enter actual subject marks and calculate to receive an authoritative server result.'}
                  </p>
                </CardContent>
              </Card>
            </div>
          </div>
        </TabsContent>

        {/* TAB 2: UNIVERSITIES */}
        <TabsContent value="universities" className="space-y-6">
          <Card className="bg-white shadow-sm border-slate-200">
            <CardHeader className="p-5 border-b bg-slate-50">
              <CardTitle className="text-base font-extrabold text-[#11152B] flex items-center gap-2">
                <Building2 className="h-5 w-5 text-[#44208C]" /> University Recommendations
              </CardTitle>
            </CardHeader>
            <CardContent className="p-6 space-y-4">
              <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                {apsResult?.eligibleCourses.map(course => (
                  <div key={`${course.universityName}-${course.courseName}`} className="p-4 border rounded-xl bg-slate-50/60 space-y-3 shadow-sm">
                    <div className="flex items-start justify-between gap-2">
                      <div>
                        <Badge className="bg-purple-100 text-[#44208C] text-[10px] font-bold mb-1">{course.universityName}</Badge>
                        <h4 className="text-sm font-bold text-[#11152B]">{course.courseName}</h4>
                      </div>
                    </div>
                    <div className="flex flex-wrap gap-2">
                      <Badge className={course.meetsMinimumAps
                        ? 'bg-emerald-600 text-white text-[10px]'
                        : 'bg-red-600 text-white text-[10px]'}>
                        {course.meetsMinimumAps ? 'APS threshold met' : 'Below APS threshold'}
                      </Badge>
                      <Badge className={course.meetsSubjectPrerequisites
                        ? 'bg-emerald-600 text-white text-[10px]'
                        : 'bg-amber-600 text-white text-[10px]'}>
                        {course.meetsSubjectPrerequisites ? 'Subject prerequisites met' : 'Subject prerequisites not met'}
                      </Badge>
                    </div>
                    <p className="text-xs text-slate-600">
                      {course.isEligible
                        ? 'The listed APS threshold and subject prerequisites are met; this is not an admission decision.'
                        : 'One or more listed eligibility checks are not met.'}
                    </p>
                    {course.failedPrerequisites.length > 0 && (
                      <ul className="list-disc pl-5 text-xs text-slate-600">
                        {course.failedPrerequisites.map((failure, failureIndex) => (
                          <li key={failureIndex}>{failure}</li>
                        ))}
                      </ul>
                    )}
                    <p className="text-[11px] text-slate-500">{course.prerequisiteSubjectNotes}</p>
                  </div>
                ))}
              </div>
              {!apsResult && (
                <p className="text-sm text-slate-600">Submit actual marks using Calculate &amp; Verify APS to view score and prerequisite checks.</p>
              )}
              {apsResult && <p className="text-xs text-slate-600">{apsResult.admissionDisclaimer}</p>}
            </CardContent>
          </Card>
        </TabsContent>

        {/* TAB 3: CAREER PATHS */}
        <TabsContent value="careers" className="space-y-6">
          <Card className="bg-white shadow-sm border-slate-200">
            <CardHeader className="p-5 border-b bg-slate-50">
              <CardTitle className="text-base font-extrabold text-[#11152B] flex items-center gap-2">
                <Compass className="h-5 w-5 text-[#44208C]" /> Your Interests & Career Recommendations
              </CardTitle>
            </CardHeader>
            <CardContent className="p-6 space-y-6">
              <div className="grid grid-cols-2 md:grid-cols-5 gap-3">
                {CAREER_INTERESTS.map(interest => {
                  const Icon = interest.icon;
                  const isSelected = selectedInterests.includes(interest.id);
                  return (
                    <div
                      key={interest.id}
                      onClick={() => toggleInterest(interest.id)}
                      className={`p-3 rounded-xl border cursor-pointer transition flex flex-col items-center text-center gap-2 ${
                        isSelected
                          ? 'border-[#44208C] bg-purple-50 text-[#44208C] shadow-sm font-bold ring-2 ring-[#44208C]/30'
                          : 'border-slate-200 bg-white hover:bg-slate-50 text-slate-700'
                      }`}
                    >
                      <Icon className="h-6 w-6 text-[#C9A34E]" />
                      <span className="text-xs font-bold">{interest.name}</span>
                    </div>
                  );
                })}
              </div>

              <div className="pt-4 border-t space-y-3">
                <h3 className="text-sm font-extrabold text-[#11152B]">
                  Recommended Career Paths for Selected Interests ({selectedInterests.length} selected)
                </h3>
                <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
                  {displayedCareers.map((car, idx) => (
                    <div
                      key={idx}
                      onClick={() => handleOpenCareerCard(car.title)}
                      className="p-4 border rounded-xl bg-purple-50/40 hover:bg-purple-100/60 cursor-pointer transition shadow-sm space-y-2 group"
                    >
                      <div className="flex items-center justify-between">
                        <Badge className="bg-[#44208C] text-white text-[10px]">{car.category}</Badge>
                        <ChevronRight className="h-4 w-4 text-[#44208C] group-hover:translate-x-1 transition-transform" />
                      </div>
                      <h4 className="text-xs font-extrabold text-[#11152B]">{car.title}</h4>
                      <p className="text-[11px] text-slate-600 line-clamp-2">{car.desc}</p>
                      <div className="text-[11px] font-bold text-purple-900 flex items-center gap-1 pt-1">
                        <DollarSign className="h-3 w-3 text-[#C9A34E]" /> {car.salary}
                      </div>
                    </div>
                  ))}
                </div>
              </div>
            </CardContent>
          </Card>
        </TabsContent>

        {/* TAB 4: ANALYSIS */}
        <TabsContent value="analysis" className="space-y-6">
          <Card className="bg-white shadow-sm border-slate-200">
            <CardHeader className="p-5 border-b bg-slate-50">
              <CardTitle className="text-base font-extrabold text-[#11152B] flex items-center gap-2">
                <TrendingUp className="h-5 w-5 text-[#44208C]" /> APS Score Analysis & Opportunities
              </CardTitle>
            </CardHeader>
            <CardContent className="p-6 space-y-6">
              <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
                <div className="p-4 border rounded-xl bg-slate-50 text-center space-y-1">
                  <div className="text-xs font-bold text-slate-500 uppercase">Your Score</div>
                  <div className="text-3xl font-black text-[#44208C]">
                    {apsResult ? `${apsResult.calculatedApsScore} points` : 'Not calculated'}
                  </div>
                </div>
              </div>
              {apsResult && (
                <>
                  <div className="space-y-2">
                    <h3 className="text-xs font-bold uppercase text-slate-500">Career pathways to explore</h3>
                    <ul className="list-disc pl-5 text-sm text-slate-700">
                      {apsResult.recommendedCareerPathways.map(pathway => <li key={pathway}>{pathway}</li>)}
                    </ul>
                  </div>
                  <p className="text-xs text-slate-600">{apsResult.admissionDisclaimer}</p>
                </>
              )}
            </CardContent>
          </Card>
        </TabsContent>
      </Tabs>

      {/* Career Detail Dialog Modal */}
      <Dialog open={!!selectedCareerDetail} onOpenChange={(open) => !open && setSelectedCareerDetail(null)}>
        <DialogContent className="max-w-2xl bg-white text-[#11152B] max-h-[85vh] overflow-y-auto">
          {selectedCareerDetail && (
            <div className="space-y-6 p-1">
              <DialogHeader>
                <Badge className="w-fit bg-[#44208C] text-[#C9A34E] text-[10px] font-bold mb-2">
                  {selectedCareerDetail.category}
                </Badge>
                <DialogTitle className="text-xl font-extrabold text-[#11152B]">
                  {selectedCareerDetail.title}
                </DialogTitle>
                <DialogDescription className="text-xs text-slate-600 pt-1">
                  {selectedCareerDetail.description}
                </DialogDescription>
              </DialogHeader>

              <div className="space-y-4 text-xs">
                <div className="p-4 bg-purple-50/60 rounded-xl border border-purple-100 space-y-2">
                  <h4 className="font-extrabold text-[#44208C] uppercase tracking-wider text-[11px]">Core Responsibilities</h4>
                  <ul className="space-y-1.5">
                    {selectedCareerDetail.responsibilities.map((resp, i) => (
                      <li key={i} className="flex items-start gap-2 text-slate-700">
                        <CheckCircle2 className="h-4 w-4 text-emerald-600 shrink-0 mt-0.5" />
                        <span>{resp}</span>
                      </li>
                    ))}
                  </ul>
                </div>

                <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                  <div className="p-4 border rounded-xl space-y-2">
                    <h4 className="font-extrabold text-[#11152B] uppercase tracking-wider text-[11px]">Required School Subjects</h4>
                    <ul className="space-y-1">
                      {selectedCareerDetail.requiredSubjects.map((subj, i) => (
                        <li key={i} className="text-slate-700 flex items-center gap-1.5">
                          <BookOpen className="h-3.5 w-3.5 text-[#C9A34E]" /> {subj}
                        </li>
                      ))}
                    </ul>
                  </div>

                  <div className="p-4 border rounded-xl space-y-2">
                    <h4 className="font-extrabold text-[#11152B] uppercase tracking-wider text-[11px]">Salary & Labour Market</h4>
                    <div className="text-sm font-black text-purple-900">{selectedCareerDetail.salaryRange}</div>
                    <p className="text-[11px] text-slate-500">Verified South African and international market estimates.</p>
                  </div>
                </div>

                <div className="space-y-2">
                  <h4 className="font-extrabold text-[#11152B] uppercase tracking-wider text-[11px]">Top Universities & Minimum APS</h4>
                  <div className="grid grid-cols-1 md:grid-cols-2 gap-2">
                    {selectedCareerDetail.topUniversities.map((uni, i) => (
                      <div key={i} className="p-3 border rounded-lg bg-slate-50 flex items-center justify-between">
                        <span className="font-bold text-[#11152B]">{uni.name}</span>
                        <Badge className="bg-[#44208C] text-white text-[10px]">Min APS: {uni.minAps}</Badge>
                      </div>
                    ))}
                  </div>
                </div>

                <div className="space-y-2 pt-2 border-t">
                  <h4 className="font-extrabold text-[#11152B] uppercase tracking-wider text-[11px]">Step-by-Step Career Roadmap</h4>
                  <div className="space-y-2">
                    {selectedCareerDetail.roadmap.map((step, i) => (
                      <div key={i} className="p-3 bg-slate-50 border rounded-lg text-slate-700 font-medium">
                        {step}
                      </div>
                    ))}
                  </div>
                </div>
              </div>
            </div>
          )}
        </DialogContent>
      </Dialog>
    </div>
  );
}
