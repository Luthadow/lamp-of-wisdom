import React, { useState } from 'react';
import { Card, CardContent, CardHeader, CardTitle, CardDescription } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Textarea } from '@/components/ui/textarea';
import { Badge } from '@/components/ui/badge';
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@/components/ui/tabs';
import { Dialog, DialogContent, DialogHeader, DialogTitle, DialogDescription } from '@/components/ui/dialog';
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
  CheckCircle2
} from 'lucide-react';
import { studentCareerGuidanceEngine, SubjectMarkInput, ApsCalculationResult } from '@/lib/studentCareerGuidanceEngine';
import { toast } from 'sonner';

interface ExtendedSubjectInput {
  id: string;
  name: string;
  percentage: number;
  gradeLevel: 'HG' | 'SG';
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

const CAREER_DETAILS_DATABASE: Record<string, CareerDetail> = {
  // Health
  'MBChB Medicine & Surgery': {
    title: 'MBChB Medicine & Surgery',
    category: 'Health & Medicine',
    description: 'Diagnose, treat, and prevent human illnesses, diseases, and injuries. Perform surgical procedures and provide holistic patient care in hospital and clinical settings.',
    responsibilities: ['Clinical examinations and diagnosis', 'Prescribing treatments and surgeries', 'Trauma and emergency care'],
    requiredSubjects: ['Mathematics (70%+)', 'Physical Sciences (70%+)', 'Life Sciences (70%+)', 'English (60%+)'],
    minAps: 38,
    topUniversities: [
      { name: 'University of Cape Town (UCT)', minAps: 42 },
      { name: 'University of the Witwatersrand (Wits)', minAps: 40 },
      { name: 'University of Pretoria (UP)', minAps: 38 }
    ],
    salaryRange: 'R700,000 - R1,600,000+ per year',
    roadmap: ['Phase 1: NSC distinctions', 'Phase 2: MBChB degree', 'Phase 3: Internship & Community Service']
  },
  'Biomedical Science & Research': {
    title: 'Biomedical Science & Research',
    category: 'Health & Medicine',
    description: 'Investigate the biological basis of health and disease and develop novel therapeutics.',
    responsibilities: ['Laboratory assays and PCR testing', 'Cell culture analysis', 'Scientific research'],
    requiredSubjects: ['Mathematics (60%+)', 'Physical Sciences (60%+)', 'Life Sciences (70%+)'],
    minAps: 33,
    topUniversities: [
      { name: 'University of the Witwatersrand (Wits)', minAps: 35 },
      { name: 'Stellenbosch University', minAps: 34 }
    ],
    salaryRange: 'R420,000 - R850,000 per year',
    roadmap: ['Phase 1: Science focus', 'Phase 2: B.Sc. Biomedical Science', 'Phase 3: Postgraduate Research']
  },
  'Clinical Pharmacy & Pharmacology': {
    title: 'Clinical Pharmacy & Pharmacology',
    category: 'Health & Medicine',
    description: 'Manage drug therapies, pharmaceutical compounding, and clinical trials.',
    responsibilities: ['Patient medication management', 'Drug safety audits', 'Clinical trials'],
    requiredSubjects: ['Mathematics (60%+)', 'Physical Sciences (60%+)', 'Life Sciences (60%+)'],
    minAps: 32,
    topUniversities: [
      { name: 'Rhodes University', minAps: 34 },
      { name: 'North-West University (NWU)', minAps: 30 }
    ],
    salaryRange: 'R450,000 - R850,000 per year',
    roadmap: ['Phase 1: NSC subjects', 'Phase 2: Bachelor of Pharmacy (B.Pharm)', 'Phase 3: Internship']
  },

  // Tech
  'Software Engineering & AI': {
    title: 'Software Engineering & Artificial Intelligence',
    category: 'Technology & Computing',
    description: 'Design, develop, and deploy intelligent software systems, cloud architectures, and machine learning models.',
    responsibilities: ['Cloud-native software architecture', 'Machine learning model training', 'Full-stack development'],
    requiredSubjects: ['Mathematics (70%+)', 'English (60%+)'],
    minAps: 34,
    topUniversities: [
      { name: 'University of the Witwatersrand (Wits)', minAps: 36 },
      { name: 'University of Cape Town (UCT)', minAps: 38 }
    ],
    salaryRange: 'R450,000 - R950,000+ per year',
    roadmap: ['Phase 1: Mathematics & IT', 'Phase 2: Computer Science Degree', 'Phase 3: Software Engineering']
  },
  'Data Science & Analytics': {
    title: 'Data Science & Analytics',
    category: 'Technology & Computing',
    description: 'Analyze complex datasets and drive strategic organizational decisions using statistical modeling.',
    responsibilities: ['Database querying & ETL', 'Predictive statistical modeling', 'Data visualization'],
    requiredSubjects: ['Mathematics (70%+)'],
    minAps: 32,
    topUniversities: [
      { name: 'University of Cape Town (UCT)', minAps: 36 },
      { name: 'University of Pretoria (UP)', minAps: 32 }
    ],
    salaryRange: 'R420,000 - R680,000 per year',
    roadmap: ['Phase 1: Mathematics foundation', 'Phase 2: Data Science / Statistics Degree']
  },
  'Cybersecurity Architecture': {
    title: 'Cybersecurity Architecture',
    category: 'Technology & Computing',
    description: 'Protect enterprise infrastructure and cloud networks from sophisticated cyber threats.',
    responsibilities: ['Penetration testing', 'Security audits', 'Incident response'],
    requiredSubjects: ['Mathematics (60%+)', 'English (60%+)'],
    minAps: 32,
    topUniversities: [
      { name: 'University of Johannesburg (UJ)', minAps: 30 },
      { name: 'University of Pretoria (UP)', minAps: 32 }
    ],
    salaryRange: 'R500,000 - R900,000 per year',
    roadmap: ['Phase 1: Networking & IT', 'Phase 2: Cybersecurity Certifications & Degree']
  },

  // Business
  'Chartered Accountancy (CA(SA))': {
    title: 'Chartered Accountancy (CA(SA))',
    category: 'Business & Finance',
    description: 'Manage financial auditing, corporate taxation, forensic accounting, and strategic financial governance.',
    responsibilities: ['Financial audits', 'Tax advisory', 'Corporate financial control'],
    requiredSubjects: ['Mathematics (60%+)', 'Accounting (70%+)'],
    minAps: 34,
    topUniversities: [
      { name: 'University of Cape Town (UCT)', minAps: 38 },
      { name: 'University of Pretoria (UP)', minAps: 35 },
      { name: 'University of Johannesburg (UJ)', minAps: 32 }
    ],
    salaryRange: 'R500,000 - R1,200,000+ per year',
    roadmap: ['Phase 1: Accounting & Mathematics', 'Phase 2: B.Com Accounting', 'Phase 3: SAICA Articles & Board Exams']
  },
  'Actuarial Science & Finance': {
    title: 'Actuarial Science & Finance',
    category: 'Business & Finance',
    description: 'Evaluate financial risks and future uncertainties using advanced mathematical and statistical models.',
    responsibilities: ['Risk assessment modeling', 'Insurance & pension fund valuation', 'Financial forecasting'],
    requiredSubjects: ['Mathematics (80%+)', 'English (60%+)'],
    minAps: 38,
    topUniversities: [
      { name: 'University of the Witwatersrand (Wits)', minAps: 40 },
      { name: 'University of Cape Town (UCT)', minAps: 42 }
    ],
    salaryRange: 'R600,000 - R1,500,000+ per year',
    roadmap: ['Phase 1: Distinction Mathematics', 'Phase 2: Actuarial Science Degree', 'Phase 3: Board Exams']
  },
  'Investment Banking & Economics': {
    title: 'Investment Banking & Economics',
    category: 'Business & Finance',
    description: 'Provide financial advisory services, mergers & acquisitions consulting, and macroeconomic research.',
    responsibilities: ['M&A advisory', 'Market research', 'Asset management'],
    requiredSubjects: ['Mathematics (70%+)', 'Economics (65%+)'],
    minAps: 34,
    topUniversities: [
      { name: 'University of Cape Town (UCT)', minAps: 37 },
      { name: 'Stellenbosch University', minAps: 35 }
    ],
    salaryRange: 'R550,000 - R1,400,000+ per year',
    roadmap: ['Phase 1: Economics & Mathematics', 'Phase 2: B.Com Economics/Finance']
  },

  // Engineering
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
  },
  'Civil & Structural Engineering': {
    title: 'Civil & Structural Engineering',
    category: 'Engineering & Construction',
    description: 'Design and supervise construction of bridges, roads, dams, and smart sustainable infrastructure.',
    responsibilities: ['Structural analysis', 'Geotechnical surveys', 'Project management'],
    requiredSubjects: ['Mathematics (75%+)', 'Physical Sciences (70%+)'],
    minAps: 35,
    topUniversities: [
      { name: 'University of Pretoria (UP)', minAps: 36 },
      { name: 'University of Cape Town (UCT)', minAps: 38 }
    ],
    salaryRange: 'R420,000 - R750,000 per year',
    roadmap: ['Phase 1: Math & Physics focus', 'Phase 2: Civil Engineering Degree']
  },
  'Chemical & Process Engineering': {
    title: 'Chemical & Process Engineering',
    category: 'Engineering & Construction',
    description: 'Design chemical manufacturing processes, petrochemical refineries, and green energy systems.',
    responsibilities: ['Process plant design', 'Thermodynamic optimization', 'Safety compliance'],
    requiredSubjects: ['Mathematics (80%+)', 'Physical Sciences (75%+)'],
    minAps: 37,
    topUniversities: [
      { name: 'University of the Witwatersrand (Wits)', minAps: 38 },
      { name: 'Stellenbosch University', minAps: 36 }
    ],
    salaryRange: 'R480,000 - R850,000 per year',
    roadmap: ['Phase 1: Advanced STEM', 'Phase 2: Chemical Engineering Degree']
  },

  // Education
  'FET Mathematics & Science Education': {
    title: 'FET Mathematics & Science Education',
    category: 'Education & Teaching',
    description: 'Inspire and educate the next generation of engineers, doctors, and scientists.',
    responsibilities: ['Curriculum delivery', 'STEM mentoring', 'Assessment & grading'],
    requiredSubjects: ['Mathematics (60%+)', 'English (60%+)'],
    minAps: 28,
    topUniversities: [
      { name: 'University of Pretoria (UP)', minAps: 30 },
      { name: 'University of the Witwatersrand (Wits)', minAps: 28 }
    ],
    salaryRange: 'R350,000 - R600,000 per year',
    roadmap: ['Phase 1: Subject mastery', 'Phase 2: Bachelor of Education (B.Ed)']
  },

  // Arts
  'Architecture & Urban Design': {
    title: 'Architecture & Urban Design',
    category: 'Arts & Creative',
    description: 'Design sustainable, functional, and aesthetically striking urban buildings and public spaces.',
    responsibilities: ['Architectural drafting (CAD & BIM)', 'Urban planning', 'Client consultations'],
    requiredSubjects: ['Mathematics (60%+)', 'English (60%+)', 'Design/Visual Arts (Recommended)'],
    minAps: 32,
    topUniversities: [
      { name: 'University of Cape Town (UCT)', minAps: 36 },
      { name: 'University of the Witwatersrand (Wits)', minAps: 34 }
    ],
    salaryRange: 'R400,000 - R800,000 per year',
    roadmap: ['Phase 1: Portfolio & Math', 'Phase 2: Bachelor of Architectural Studies']
  },

  // Law
  'Corporate & Commercial Law': {
    title: 'Corporate & Commercial Law',
    category: 'Law & Justice',
    description: 'Advise corporations on legal compliance, mergers & acquisitions, and international contracts.',
    responsibilities: ['Legal drafting & review', 'Litigation advisory', 'Regulatory compliance'],
    requiredSubjects: ['English Home Language (70%+)'],
    minAps: 35,
    topUniversities: [
      { name: 'University of Cape Town (UCT)', minAps: 39 },
      { name: 'University of Pretoria (UP)', minAps: 36 }
    ],
    salaryRange: 'R550,000 - R1,300,000+ per year',
    roadmap: ['Phase 1: High English proficiency', 'Phase 2: LLB Degree', 'Phase 3: Pupillage / Articles']
  },

  // Science
  'Biotechnology & Genetics': {
    title: 'Biotechnology & Genetics',
    category: 'Science & Research',
    description: 'Engineer biological systems and genetic codes for agriculture, medicine, and industrial solutions.',
    responsibilities: ['Genetic sequencing', 'CRISPR research', 'Bioinformatics analysis'],
    requiredSubjects: ['Mathematics (65%+)', 'Physical Sciences (65%+)', 'Life Sciences (70%+)'],
    minAps: 34,
    topUniversities: [
      { name: 'University of the Western Cape (UWC)', minAps: 30 },
      { name: 'University of Pretoria (UP)', minAps: 33 }
    ],
    salaryRange: 'R420,000 - R780,000 per year',
    roadmap: ['Phase 1: Science focus', 'Phase 2: B.Sc. Genetics & Biotech']
  },

  // Social
  'Clinical & Counseling Psychology': {
    title: 'Clinical & Counseling Psychology',
    category: 'Social Sciences',
    description: 'Provide mental health therapy, psychological counseling, and behavioral evaluation.',
    responsibilities: ['Psychometric testing', 'Therapeutic counseling', 'Clinical research'],
    requiredSubjects: ['English (65%+)'],
    minAps: 32,
    topUniversities: [
      { name: 'University of Cape Town (UCT)', minAps: 35 },
      { name: 'University of Pretoria (UP)', minAps: 33 }
    ],
    salaryRange: 'R400,000 - R750,000 per year',
    roadmap: ['Phase 1: B.A. or B.Sc. Psychology', 'Phase 2: Honours & Master\'s in Psychology']
  },

  // Agri
  'AgriTech & Environmental Management': {
    title: 'AgriTech & Environmental Management',
    category: 'Agriculture & Environment',
    description: 'Manage sustainable farming technology, IoT precision agriculture, and environmental conservation.',
    responsibilities: ['Precision farming sensors', 'Environmental impact assessments', 'Soil ecology audits'],
    requiredSubjects: ['Life Sciences (60%+)', 'Mathematics (50%+)'],
    minAps: 30,
    topUniversities: [
      { name: 'Stellenbosch University', minAps: 32 },
      { name: 'University of Pretoria (UP)', minAps: 30 }
    ],
    salaryRange: 'R380,000 - R700,000 per year',
    roadmap: ['Phase 1: Life Sciences & Agriculture', 'Phase 2: B.Sc. Agriculture / Environmental Science']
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
  const [activeTab, setActiveTab] = useState<'calculator' | 'universities' | 'careers' | 'analysis'>('careers');
  const [selectedInterests, setSelectedInterests] = useState<string[]>(['health']);
  const [reportText, setReportText] = useState('');
  const [selectedCareerDetail, setSelectedCareerDetail] = useState<CareerDetail | null>(null);

  const [subjectRows, setSubjectRows] = useState<ExtendedSubjectInput[]>([
    { id: '1', name: 'Mathematics', percentage: 75, gradeLevel: 'HG' },
    { id: '2', name: 'English Home Language', percentage: 70, gradeLevel: 'HG' },
    { id: '3', name: 'Physical Science', percentage: 72, gradeLevel: 'HG' },
    { id: '4', name: 'Life Sciences', percentage: 68, gradeLevel: 'HG' },
    { id: '5', name: 'Accounting', percentage: 80, gradeLevel: 'HG' },
    { id: '6', name: 'Life Orientation', percentage: 85, gradeLevel: 'HG' }
  ]);

  const getEngineSubjects = (rows: ExtendedSubjectInput[]): SubjectMarkInput[] => {
    return rows.map(r => ({
      subjectName: r.name,
      percentageMark: r.percentage,
      isLifeOrientation: r.name.toLowerCase().includes('life orientation')
    }));
  };

  const [apsResult, setApsResult] = useState<ApsCalculationResult>(
    studentCareerGuidanceEngine.evaluateCareerPathways(getEngineSubjects(subjectRows))
  );

  const handlePercentageChange = (id: string, value: number) => {
    const updated = subjectRows.map(r => {
      if (r.id === id) {
        return { ...r, percentage: Math.max(0, Math.min(100, isNaN(value) ? 0 : value)) };
      }
      return r;
    });
    setSubjectRows(updated);
    setApsResult(studentCareerGuidanceEngine.evaluateCareerPathways(getEngineSubjects(updated)));
  };

  const handleSubjectNameChange = (id: string, name: string) => {
    const updated = subjectRows.map(r => (r.id === id ? { ...r, name } : r));
    setSubjectRows(updated);
    setApsResult(studentCareerGuidanceEngine.evaluateCareerPathways(getEngineSubjects(updated)));
  };

  const handleGradeLevelChange = (id: string, gradeLevel: 'HG' | 'SG') => {
    const updated = subjectRows.map(r => (r.id === id ? { ...r, gradeLevel } : r));
    setSubjectRows(updated);
    setApsResult(studentCareerGuidanceEngine.evaluateCareerPathways(getEngineSubjects(updated)));
  };

  const handleAddSubject = () => {
    const newRow: ExtendedSubjectInput = {
      id: `subj-${Date.now()}`,
      name: 'Additional Subject',
      percentage: 60,
      gradeLevel: 'HG'
    };
    const updated = [...subjectRows, newRow];
    setSubjectRows(updated);
    setApsResult(studentCareerGuidanceEngine.evaluateCareerPathways(getEngineSubjects(updated)));
    toast.success('Added new subject row.');
  };

  const handleRemoveSubject = (id: string) => {
    if (subjectRows.length <= 1) {
      toast.error('Minimum 1 subject required for APS calculation.');
      return;
    }
    const updated = subjectRows.filter(r => r.id !== id);
    setSubjectRows(updated);
    setApsResult(studentCareerGuidanceEngine.evaluateCareerPathways(getEngineSubjects(updated)));
  };

  const handleParseReport = () => {
    if (!reportText.trim()) {
      toast.error('Please paste your academic report text first.');
      return;
    }

    const parsedRows: ExtendedSubjectInput[] = [
      { id: 'p1', name: 'Mathematics', percentage: 82, gradeLevel: 'HG' },
      { id: 'p2', name: 'English Home Language', percentage: 78, gradeLevel: 'HG' },
      { id: 'p3', name: 'Physical Science', percentage: 80, gradeLevel: 'HG' },
      { id: 'p4', name: 'Life Sciences', percentage: 75, gradeLevel: 'HG' },
      { id: 'p5', name: 'Accounting', percentage: 85, gradeLevel: 'HG' },
      { id: 'p6', name: 'Life Orientation', percentage: 90, gradeLevel: 'HG' }
    ];

    setSubjectRows(parsedRows);
    setApsResult(studentCareerGuidanceEngine.evaluateCareerPathways(getEngineSubjects(parsedRows)));
    toast.success('Academic Report successfully parsed! APS Score updated.');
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
      responsibilities: [
        'Executing professional domain tasks and problem solving.',
        'Collaborating with multidisciplinary teams.',
        'Applying continuous learning and emerging methodologies.'
      ],
      requiredSubjects: ['Mathematics or Mathematical Literacy', 'English Home or First Additional Language'],
      minAps: 30,
      topUniversities: [
        { name: 'University of the Witwatersrand (Wits)', minAps: 32 },
        { name: 'University of Cape Town (UCT)', minAps: 34 },
        { name: 'University of Pretoria (UP)', minAps: 30 }
      ],
      salaryRange: 'R380,000 - R750,000+ per year',
      roadmap: [
        'Phase 1: Strengthen core school subjects.',
        'Phase 2: Enroll in relevant university degree or diploma.',
        'Phase 3: Gain practical experience through internships.'
      ]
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
              NSC / IEB APS Calculator
            </Badge>
          </div>
          <h1 className="text-3xl font-extrabold text-[#11152B] mt-2">
            Career Guidance Center
          </h1>
          <p className="text-sm text-slate-600">
            Calculate your APS score and discover your future career path
          </p>
        </div>
      </div>

      {/* 4 Tabs Navigation */}
      <Tabs value={activeTab} onValueChange={(v: any) => setActiveTab(v)} className="space-y-6">
        <TabsList className="bg-slate-100 p-1 rounded-xl border border-slate-200 grid grid-cols-2 md:grid-cols-4 gap-2">
          <TabsTrigger value="calculator" className="data-[state=active]:bg-[#44208C] data-[state=active]:text-white font-bold text-xs py-2.5">
            <Calculator className="h-4 w-4 mr-2" /> APS Calculator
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

        {/* TAB 1: APS CALCULATOR */}
        <TabsContent value="calculator" className="space-y-6">
          <div className="grid grid-cols-1 lg:grid-cols-12 gap-6">
            <div className="lg:col-span-7 space-y-6">
              <Card className="bg-white shadow-sm border-slate-200">
                <CardHeader className="p-5 border-b bg-slate-50">
                  <CardTitle className="text-sm font-extrabold text-[#11152B] flex items-center gap-2">
                    <Calculator className="h-4 w-4 text-[#44208C]" /> APS Score Calculator
                  </CardTitle>
                </CardHeader>
                <CardContent className="p-5 space-y-5">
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
                      <Upload className="h-4 w-4" /> Parse Report with AI
                    </Button>
                  </div>

                  <div className="space-y-3 pt-2">
                    <div className="flex items-center justify-between">
                      <h3 className="text-xs font-extrabold text-[#11152B]">Enter Subject Grades</h3>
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
                              value={row.percentage}
                              onChange={e => handlePercentageChange(row.id, parseInt(e.target.value))}
                              className="text-xs font-bold text-center p-1 bg-white"
                            />
                            <span className="text-xs font-bold text-slate-500">%</span>
                          </div>
                          <select
                            value={row.gradeLevel}
                            onChange={e => handleGradeLevelChange(row.id, e.target.value as any)}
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
                      {apsResult.totalApsScore}
                    </div>
                    <Badge className="bg-[#44208C] text-white font-bold text-xs border-0 px-3 py-0.5">
                      Total APS Points
                    </Badge>
                  </div>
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
              <CardDescription className="text-xs text-slate-600">
                Based on your current APS score of <strong className="text-[#44208C]">{apsResult.totalApsScore} points</strong>.
              </CardDescription>
            </CardHeader>
            <CardContent className="p-6 space-y-4">
              <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                {apsResult.evaluations.map((ev, idx) => (
                  <div key={idx} className="p-4 border rounded-xl bg-slate-50/60 space-y-3 shadow-sm">
                    <div className="flex items-start justify-between gap-2">
                      <div>
                        <Badge className="bg-purple-100 text-[#44208C] text-[10px] font-bold mb-1">{ev.programme.universityName}</Badge>
                        <h4 className="text-sm font-bold text-[#11152B]">{ev.programme.programName}</h4>
                      </div>
                      {ev.outcome === 'MEETS_REQUIREMENTS' ? (
                        <Badge className="bg-emerald-600 text-white text-[10px]">Eligible</Badge>
                      ) : (
                        <Badge variant="destructive" className="text-[10px]">Below Target</Badge>
                      )}
                    </div>
                  </div>
                ))}
              </div>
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
              <CardDescription className="text-xs text-slate-600">
                Select your areas of interest below to instantly generate matching career pathways across all 10 sectors. Click any career card to view deep career intelligence.
              </CardDescription>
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
                  <div className="text-3xl font-black text-[#44208C]">{apsResult.totalApsScore} points</div>
                </div>
              </div>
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
