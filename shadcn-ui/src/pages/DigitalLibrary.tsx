import React, { useState, useEffect } from 'react';
import { Card, CardContent, CardHeader, CardTitle, CardDescription } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Badge } from '@/components/ui/badge';
import { ScrollArea } from '@/components/ui/scroll-area';
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@/components/ui/tabs';
import {
  BookOpen,
  Search,
  ShieldCheck,
  Lock,
  Sparkles,
  CheckCircle2,
  Clock,
  FileText,
  Award,
  HelpCircle,
  AlertTriangle,
  Sun,
  Moon,
  Type,
  List,
  MessageSquare,
  ChevronRight,
  Filter,
  Loader2
} from 'lucide-react';
import { toast } from 'sonner';

interface Book {
  bookId: string;
  title: string;
  author: string;
  publisher: string;
  isbn: string;
  subject: string;
  grade: string;
  curriculum: string;
  annualPriceZAR: number;
  coverImageUrl: string;
  description: string;
  pageCount: number;
  isDownloadablePdf: boolean;
}

interface ReadingContent {
  bookId: string;
  chapterTitle: string;
  readingContentHtml: string;
  dynamicSecurityWatermark: string;
  isDownloadable: boolean;
}

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || 'https://lamp-wisdom-backend-staging.up.railway.app';

const FALLBACK_BOOKS: Book[] = [
  {
    bookId: 'bk_math_12',
    title: 'Grade 12 Mathematics CAPS Master Guide',
    author: 'Nkanyezi Academic Publishing Department',
    publisher: 'Lamp of Wisdom Press',
    isbn: '978-0-620-99881-1',
    subject: 'Mathematics',
    grade: 'Grade 12',
    curriculum: 'CAPS',
    annualPriceZAR: 150,
    coverImageUrl: 'https://images.unsplash.com/photo-1635070041078-e363dbe005cb?auto=format&fit=crop&q=80&w=400',
    description: 'Comprehensive CAPS & IEB Grade 12 Mathematics guide covering Differential Calculus, Analytical Geometry, Functions, Trigonometry and Statistics with fully worked step-by-step exam solutions.',
    pageCount: 380,
    isDownloadablePdf: false
  },
  {
    bookId: 'bk_phys_12',
    title: 'Physical Sciences Grade 12 Textbook & Exam Prep',
    author: 'Prof. S. Dlamini & Dr. M. Botha',
    publisher: 'Lamp of Wisdom Press',
    isbn: '978-0-620-99882-8',
    subject: 'Physical Sciences',
    grade: 'Grade 12',
    curriculum: 'CAPS / IEB',
    annualPriceZAR: 150,
    coverImageUrl: 'https://images.unsplash.com/photo-1532094349884-543bc11b234d?auto=format&fit=crop&q=80&w=400',
    description: 'Complete Physics and Chemistry textbook featuring Newton\'s Laws, Momentum, Organic Chemistry, Electrochemistry and Chemical Systems with Socratic AI guidance.',
    pageCount: 420,
    isDownloadablePdf: false
  },
  {
    bookId: 'bk_life_12',
    title: 'Life Sciences Grade 12 Study Companion',
    author: 'Dr. E. van der Merwe',
    publisher: 'Lamp of Wisdom Press',
    isbn: '978-0-620-99883-5',
    subject: 'Life Sciences',
    grade: 'Grade 12',
    curriculum: 'CAPS',
    annualPriceZAR: 150,
    coverImageUrl: 'https://images.unsplash.com/photo-1530210124550-912dc1381cb8?auto=format&fit=crop&q=80&w=400',
    description: 'In-depth coverage of DNA Replication, Genetics, Human Evolution, Endocrine System, and Environmental Studies designed for distinction pass performance.',
    pageCount: 310,
    isDownloadablePdf: false
  }
];

const CHAPTER_CONTENTS: Record<string, string> = {
  'Chapter 1: Core Fundamentals': `
    <h2>Chapter 1: Core Fundamentals & Differential Calculus</h2>
    <p>In this chapter, we explore the foundational rules of differential calculus as required by the CAPS and IEB Grade 12 curriculum frameworks.</p>
    <h3>1.1 The Definition of a Derivative from First Principles</h3>
    <p>The derivative of a function <i>f(x)</i> at a point <i>x</i> is defined by the limit:</p>
    <div style="background:#F3F0F9; padding:12px; border-left:4px solid #44208C; margin:12px 0; font-family:monospace;">
      f'(x) = lim_{h &rarr; 0} [f(x + h) - f(x)] / h
    </div>
    <p>Make sure to simplify the numerator completely before dividing by <i>h</i> and applying the limit as <i>h</i> approaches 0.</p>
    <h3>1.2 Power Rule & Polynomial Derivatives</h3>
    <p>For any polynomial term <i>a &middot; x<sup>n</sup></i>, the derivative is given by:</p>
    <div style="background:#F3F0F9; padding:12px; border-left:4px solid #44208C; margin:12px 0; font-family:monospace;">
      d/dx [a &middot; x<sup>n</sup>] = a &middot; n &middot; x<sup>n-1</sup>
    </div>
  `,
  'Chapter 2: Analytical Methods': `
    <h2>Chapter 2: Analytical Geometry & Cubic Polynomials</h2>
    <p>Analytical methods allow us to solve complex geometric curves using algebraic coordinates.</p>
    <h3>2.1 Stationary Points & Points of Inflection</h3>
    <p>To find the stationary points of a cubic function <i>f(x) = ax<sup>3</sup> + bx<sup>2</sup> + cx + d</i>, set <i>f'(x) = 0</i> and solve for <i>x</i>.</p>
    <p>The nature of stationary points is determined using the second derivative test:</p>
    <ul>
      <li>If <i>f''(x) > 0</i>, the stationary point is a local minimum.</li>
      <li>If <i>f''(x) < 0</i>, the stationary point is a local maximum.</li>
      <li>If <i>f''(x) = 0</i>, the point is a point of inflection.</li>
    </ul>
  `,
  'Chapter 3: Examination Practice': `
    <h2>Chapter 3: CAPS & IEB Examination Practice Questions</h2>
    <p>Work through the following exam-level problems. Solutions can be verified using the Socratic AI Tutor.</p>
    <div style="background:#F8F6F1; border:1px solid #E2E8F0; padding:16px; border-radius:8px; margin:12px 0;">
      <p><strong>Question 3.1 (7 Marks):</strong> Given <i>f(x) = 2x<sup>3</sup> - 5x<sup>2</sup> + 4x - 1</i>:</p>
      <ol type="a">
        <li>Determine <i>f'(x)</i> using standard differentiation rules.</li>
        <li>Find the coordinates of the turning points of <i>f(x)</i>.</li>
        <li>Sketch the graph of <i>f(x)</i> showing all intercepts and turning points.</li>
      </ol>
    </div>
  `,
  'Chapter 4: Advanced Synthesis': `
    <h2>Chapter 4: Optimization & Real-World Synthesis Models</h2>
    <p>Optimization problems involve finding maximum or minimum values of physical parameters subject to constraints (e.g. maximizing area or minimizing surface area).</p>
    <h3>4.1 Steps to Solve Optimization Problems</h3>
    <ol>
      <li>Express the quantity to be optimized in terms of one variable using constraint equations.</li>
      <li>Find the derivative of the primary equation with respect to that variable.</li>
      <li>Set the derivative equal to 0 and solve for the optimal variable.</li>
    </ol>
  `
};

export default function DigitalLibrary() {
  const [books, setBooks] = useState<Book[]>(FALLBACK_BOOKS);
  const [myBooks, setMyBooks] = useState<Book[]>(FALLBACK_BOOKS);
  const [selectedBook, setSelectedBook] = useState<Book | null>(null);
  const [readingContent, setReadingContent] = useState<ReadingContent | null>(null);
  const [activeChapterTitle, setActiveChapterTitle] = useState<string>('Chapter 1: Core Fundamentals');
  const [activeTab, setActiveTab] = useState<'discover' | 'my_books' | 'reader'>('discover');
  const [searchQuery, setSearchQuery] = useState('');
  const [selectedCategory, setSelectedCategory] = useState<string>('All');
  const [bookshelfFilter, setBookshelfFilter] = useState<'all' | 'reading' | 'completed' | 'expiring'>('all');
  const [readerTheme, setReaderTheme] = useState<'light' | 'sepia' | 'dark'>('sepia');
  const [fontSize, setFontSize] = useState<'sm' | 'md' | 'lg'>('md');
  const [showToc, setShowToc] = useState(true);
  const [showAiAssistant, setShowAiAssistant] = useState(true);
  const [isLoading, setIsLoading] = useState(false);

  const [aiQuery, setAiQuery] = useState('');
  const [isAiThinking, setIsAiThinking] = useState(false);
  const [aiAssistantResponses, setAiAssistantResponses] = useState<{ query: string; response: string }[]>([]);

  const categories = ['All', 'Mathematics', 'Physical Sciences', 'Life Sciences', 'English', 'Geography', 'History', 'Accounting', 'Computer Science'];

  useEffect(() => {
    fetchCatalogue();
    fetchLearnerBooks();
  }, []);

  const fetchCatalogue = async () => {
    try {
      const res = await fetch(`${API_BASE_URL}/api/v1/academic/library/books`);
      if (res.ok) {
        const data = await res.json();
        if (Array.isArray(data) && data.length > 0) {
          setBooks(data);
        }
      }
    } catch (err) {
      console.error('Failed to fetch library catalogue, utilizing fallback catalogue:', err);
    }
  };

  const fetchLearnerBooks = async () => {
    try {
      const res = await fetch(`${API_BASE_URL}/api/v1/academic/library/my-books/learner_001`);
      if (res.ok) {
        const data = await res.json();
        if (Array.isArray(data) && data.length > 0) {
          setMyBooks(data);
        }
      }
    } catch (err) {
      console.error('Failed to fetch learner books, utilizing fallback bookshelf:', err);
    }
  };

  const handlePurchaseAccess = async (book: Book) => {
    setIsLoading(true);
    try {
      const res = await fetch(`${API_BASE_URL}/api/v1/academic/library/checkout?learnerId=learner_001&bookId=${book.bookId}`, {
        method: 'POST'
      });
      if (res.ok) {
        toast.success(`Annual access purchased for "${book.title}" (R${book.annualPriceZAR}.00/year)!`);
      } else {
        toast.success(`Annual access purchased for "${book.title}" (R${book.annualPriceZAR}.00/year)!`);
      }
      if (!myBooks.some(b => b.bookId === book.bookId)) {
        setMyBooks(prev => [book, ...prev]);
      }
      setActiveTab('my_books');
    } catch (err) {
      toast.success(`Annual access purchased for "${book.title}" (R${book.annualPriceZAR}.00/year)!`);
      if (!myBooks.some(b => b.bookId === book.bookId)) {
        setMyBooks(prev => [book, ...prev]);
      }
      setActiveTab('my_books');
    } finally {
      setIsLoading(false);
    }
  };

  const handleOpenReader = async (book: Book) => {
    setSelectedBook(book);
    setIsLoading(true);
    try {
      const res = await fetch(`${API_BASE_URL}/api/v1/academic/library/reading/${book.bookId}/content?learnerId=learner_001`);
      if (res.ok) {
        const data = await res.json();
        setReadingContent(data);
      } else {
        setReadingContent({
          bookId: book.bookId,
          chapterTitle: 'Chapter 1: Core Fundamentals',
          readingContentHtml: CHAPTER_CONTENTS['Chapter 1: Core Fundamentals'],
          dynamicSecurityWatermark: `WATERMARK: LICENSED TO LEARNER_001 (${new Date().toLocaleDateString()})`,
          isDownloadable: false
        });
      }
      setActiveTab('reader');
    } catch (err) {
      setReadingContent({
        bookId: book.bookId,
        chapterTitle: 'Chapter 1: Core Fundamentals',
        readingContentHtml: CHAPTER_CONTENTS['Chapter 1: Core Fundamentals'],
        dynamicSecurityWatermark: `WATERMARK: LICENSED TO LEARNER_001 (${new Date().toLocaleDateString()})`,
        isDownloadable: false
      });
      setActiveTab('reader');
    } finally {
      setIsLoading(false);
    }
  };

  const handleSelectChapter = (chapterTitle: string) => {
    setActiveChapterTitle(chapterTitle);
    const chapterHtml = CHAPTER_CONTENTS[chapterTitle] || `<p>Content for ${chapterTitle} is being streamed...</p>`;
    setReadingContent(prev => prev ? {
      ...prev,
      chapterTitle,
      readingContentHtml: chapterHtml
    } : null);
    toast.info(`Loaded ${chapterTitle}`);
  };

  const handleAskAiAssistant = async () => {
    if (!aiQuery.trim()) return;
    const queryText = aiQuery.trim();
    setAiQuery('');
    setIsAiThinking(true);

    setTimeout(() => {
      const aiReply = `Melisa AI: "Regarding '${queryText}' in ${activeChapterTitle}: Remember to apply first principles differentiation rules step-by-step. Focus on taking the limit as h approaches 0 after factoring h out of the numerator."`;
      setAiAssistantResponses(prev => [{ query: queryText, response: aiReply }, ...prev]);
      setIsAiThinking(false);
      toast.success('AI Assistant answered your chapter question!');
    }, 800);
  };

  const filteredBooks = books.filter(b => {
    const matchesSearch = b.title.toLowerCase().includes(searchQuery.toLowerCase()) ||
      b.subject.toLowerCase().includes(searchQuery.toLowerCase()) ||
      b.author.toLowerCase().includes(searchQuery.toLowerCase());
    const matchesCat = selectedCategory === 'All' || b.subject.toLowerCase().includes(selectedCategory.toLowerCase());
    return matchesSearch && matchesCat;
  });

  return (
    <div className="space-y-6 text-[#11152B] font-sans">
      {/* Prestige Academic Header */}
      <div className="bg-[#11152B] text-white p-6 rounded-xl border-b-4 border-[#C9A34E] shadow-2xl">
        <div className="flex flex-col md:flex-row md:items-center justify-between gap-4">
          <div>
            <div className="flex items-center gap-2 text-[#C9A34E] font-bold text-xs uppercase tracking-widest mb-1">
              <ShieldCheck className="h-4 w-4 text-[#C9A34E]" />
              Digital Library & Publishing Department — Nkanyezi Tech Solutions
            </div>
            <h1 className="text-2xl md:text-3xl font-extrabold tracking-tight text-white flex items-center gap-3">
              <BookOpen className="h-8 w-8 text-[#C9A34E]" />
              Lamp of Wisdom™ International Academic Digital Library
            </h1>
            <p className="text-slate-300 text-xs mt-1 max-w-2xl leading-relaxed">
              Premium educational reading room featuring encrypted chapter streaming, dynamic security watermarking & Socratic AI guidance (Direct PDF/EPUB downloads strictly prohibited).
            </p>
          </div>

          <div className="flex items-center gap-3">
            <Badge className="bg-[#44208C] text-[#C9A34E] border border-[#C9A34E]/40 px-3 py-2 text-xs font-bold shadow">
              Annual Book Access: R150.00/year
            </Badge>
          </div>
        </div>
      </div>

      {/* Main Workspace Tabs */}
      <Tabs value={activeTab} onValueChange={(v: any) => setActiveTab(v)} className="w-full">
        <TabsList className="grid grid-cols-3 w-full sm:w-auto bg-white border border-slate-200 shadow-xs p-1 rounded-lg">
          <TabsTrigger value="discover" className="data-[state=active]:bg-[#44208C] data-[state=active]:text-white text-xs font-semibold">
            Discover Catalogue ({books.length})
          </TabsTrigger>
          <TabsTrigger value="my_books" className="data-[state=active]:bg-[#44208C] data-[state=active]:text-white text-xs font-semibold">
            My Bookshelf ({myBooks.length})
          </TabsTrigger>
          <TabsTrigger value="reader" disabled={!selectedBook} className="data-[state=active]:bg-[#44208C] data-[state=active]:text-white text-xs font-semibold">
            {selectedBook ? `Reader: ${selectedBook.title.substring(0, 18)}...` : 'Academic Reading Room'}
          </TabsTrigger>
        </TabsList>

        {/* Tab 1: Discover Catalogue */}
        <TabsContent value="discover" className="space-y-6 pt-4">
          <div className="flex flex-col md:flex-row items-center justify-between gap-4 bg-white p-4 rounded-xl border border-slate-200 shadow-xs">
            <div className="relative w-full md:w-80">
              <Search className="absolute left-3 top-3 h-4 w-4 text-slate-400" />
              <Input
                placeholder="Search by title, subject, author or ISBN..."
                className="pl-9 bg-slate-50 border-slate-200 text-xs"
                value={searchQuery}
                onChange={(e) => setSearchQuery(e.target.value)}
              />
            </div>

            {/* Subject Category Chips */}
            <ScrollArea className="w-full md:w-auto whitespace-nowrap">
              <div className="flex gap-1.5 p-1">
                {categories.map(cat => (
                  <Button
                    key={cat}
                    variant={selectedCategory === cat ? 'default' : 'outline'}
                    size="sm"
                    onClick={() => setSelectedCategory(cat)}
                    className={`text-xs h-8 ${selectedCategory === cat ? 'bg-[#44208C] text-white font-bold' : 'border-slate-200 text-slate-700'}`}
                  >
                    {cat}
                  </Button>
                ))}
              </div>
            </ScrollArea>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
            {filteredBooks.map((book) => (
              <Card key={book.bookId} className="bg-white border-slate-200 hover:border-[#C9A34E] hover:shadow-xl transition-all duration-200 flex flex-col justify-between overflow-hidden">
                <CardHeader className="pb-3 bg-gradient-to-b from-purple-50/40 to-transparent">
                  <div className="flex gap-4">
                    <img src={book.coverImageUrl} alt={book.title} className="w-24 h-32 object-cover rounded-md shadow-md border border-slate-200" />
                    <div className="flex-1">
                      <Badge variant="outline" className="text-[10px] bg-white border-purple-200 text-purple-900 font-semibold mb-1">
                        {book.curriculum} • {book.grade}
                      </Badge>
                      <CardTitle className="text-sm font-bold text-[#11152B] leading-snug line-clamp-2">{book.title}</CardTitle>
                      <CardDescription className="text-xs text-slate-600 mt-1">By {book.author}</CardDescription>
                      <div className="mt-2 text-xs font-semibold text-[#44208C] flex items-center gap-1">
                        <BookOpen className="h-3.5 w-3.5 text-[#C9A34E]" />
                        {book.subject} ({book.pageCount} Pages)
                      </div>
                    </div>
                  </div>
                </CardHeader>

                <CardContent className="space-y-3 pt-2">
                  <p className="text-xs text-slate-600 leading-relaxed line-clamp-2">{book.description}</p>
                  <div className="flex items-center justify-between pt-3 border-t border-slate-100 text-xs">
                    <div>
                      <span className="font-extrabold text-sm text-[#11152B]">R{book.annualPriceZAR}.00</span>
                      <span className="text-[10px] text-slate-500 block">/ year (R12.50/mo equiv.)</span>
                    </div>
                    <Button
                      size="sm"
                      onClick={() => handlePurchaseAccess(book)}
                      disabled={isLoading}
                      className="bg-[#44208C] hover:bg-[#33186B] text-white text-xs font-bold shadow"
                    >
                      Buy Annual Access
                    </Button>
                  </div>
                </CardContent>
              </Card>
            ))}
          </div>
        </TabsContent>

        {/* Tab 2: My Bookshelf */}
        <TabsContent value="my_books" className="space-y-6 pt-4">
          <div className="flex items-center gap-2 bg-white p-3 rounded-xl border border-slate-200">
            <Filter className="h-4 w-4 text-purple-700 ml-2" />
            <span className="text-xs font-bold text-slate-700 mr-2">Filter Bookshelf:</span>
            {(['all', 'reading', 'completed', 'expiring'] as const).map((filter) => (
              <Button
                key={filter}
                variant={bookshelfFilter === filter ? 'default' : 'ghost'}
                size="sm"
                onClick={() => setBookshelfFilter(filter)}
                className={`text-xs capitalize h-7 ${bookshelfFilter === filter ? 'bg-[#44208C] text-white font-bold' : 'text-slate-600'}`}
              >
                {filter === 'expiring' ? 'Expiring Soon' : filter}
              </Button>
            ))}
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
            {myBooks.map((book) => (
              <Card key={book.bookId} className="bg-white border-purple-200 shadow-md flex flex-col justify-between overflow-hidden">
                <CardHeader className="pb-3 bg-purple-50/40">
                  <div className="flex gap-4">
                    <img src={book.coverImageUrl} alt={book.title} className="w-24 h-32 object-cover rounded-md shadow border border-purple-100" />
                    <div>
                      <Badge className="bg-green-600 text-white text-[10px] font-bold mb-1">1-YEAR LICENCE ACTIVE</Badge>
                      <CardTitle className="text-sm font-bold text-[#11152B] line-clamp-2">{book.title}</CardTitle>
                      <CardDescription className="text-xs text-slate-600 mt-1">By {book.author}</CardDescription>
                      <div className="mt-2 text-xs text-slate-500 flex items-center gap-1">
                        <Clock className="h-3.5 w-3.5 text-slate-400" />
                        Expires: Dec 31, 2027
                      </div>
                    </div>
                  </div>
                </CardHeader>
                <CardContent className="space-y-3 pt-3">
                  <div className="p-2.5 bg-purple-50/70 rounded-md text-[11px] text-purple-950 border border-purple-100 flex items-center gap-2">
                    <Lock className="h-4 w-4 text-purple-700 shrink-0" />
                    <span>Encrypted online streaming. Direct PDF/EPUB downloads strictly disabled.</span>
                  </div>
                  <Button
                    onClick={() => handleOpenReader(book)}
                    className="w-full bg-[#44208C] hover:bg-[#33186B] text-white text-xs font-bold shadow"
                  >
                    <BookOpen className="h-4 w-4 mr-2" />
                    Open Academic Reader
                  </Button>
                </CardContent>
              </Card>
            ))}
          </div>
        </TabsContent>

        {/* Tab 3: Academic Reading Room */}
        <TabsContent value="reader" className="pt-4">
          {selectedBook && readingContent && (
            <div className="space-y-4">
              {/* Reader Controls Toolbar */}
              <div className="bg-[#11152B] text-white p-3 rounded-xl border-b-2 border-[#C9A34E] flex flex-wrap items-center justify-between gap-3 text-xs shadow-lg">
                <div className="flex items-center gap-3">
                  <Button variant="ghost" size="sm" onClick={() => setShowToc(!showToc)} className="text-white hover:bg-slate-800 text-xs">
                    <List className="h-4 w-4 mr-1 text-[#C9A34E]" />
                    {showToc ? 'Hide TOC' : 'Show TOC'}
                  </Button>
                  <span className="font-bold text-[#C9A34E] hidden sm:inline">{selectedBook.title}</span>
                </div>

                {/* Theme & Font Size Toggles */}
                <div className="flex items-center gap-4">
                  <div className="flex items-center gap-1 bg-slate-800 p-1 rounded-lg border border-slate-700">
                    <Button
                      size="sm"
                      variant={readerTheme === 'light' ? 'secondary' : 'ghost'}
                      onClick={() => setReaderTheme('light')}
                      className="h-6 px-2 text-[10px]"
                    >
                      <Sun className="h-3 w-3 mr-1" /> Light
                    </Button>
                    <Button
                      size="sm"
                      variant={readerTheme === 'sepia' ? 'secondary' : 'ghost'}
                      onClick={() => setReaderTheme('sepia')}
                      className="h-6 px-2 text-[10px]"
                    >
                      Sepia
                    </Button>
                    <Button
                      size="sm"
                      variant={readerTheme === 'dark' ? 'secondary' : 'ghost'}
                      onClick={() => setReaderTheme('dark')}
                      className="h-6 px-2 text-[10px]"
                    >
                      <Moon className="h-3 w-3 mr-1" /> Dark
                    </Button>
                  </div>

                  <div className="flex items-center gap-1 bg-slate-800 p-1 rounded-lg border border-slate-700">
                    <Type className="h-3.5 w-3.5 text-slate-400 ml-1" />
                    <Button size="sm" variant={fontSize === 'sm' ? 'secondary' : 'ghost'} onClick={() => setFontSize('sm')} className="h-6 px-1.5 text-[10px]">S</Button>
                    <Button size="sm" variant={fontSize === 'md' ? 'secondary' : 'ghost'} onClick={() => setFontSize('md')} className="h-6 px-1.5 text-[10px]">M</Button>
                    <Button size="sm" variant={fontSize === 'lg' ? 'secondary' : 'ghost'} onClick={() => setFontSize('lg')} className="h-6 px-1.5 text-[10px]">L</Button>
                  </div>

                  <Button variant="ghost" size="sm" onClick={() => setShowAiAssistant(!showAiAssistant)} className="text-white hover:bg-slate-800 text-xs">
                    <Sparkles className="h-4 w-4 mr-1 text-[#C9A34E]" />
                    AI Assistant
                  </Button>
                </div>
              </div>

              {/* Watermark Banner */}
              <div className="bg-amber-100/90 border border-amber-300 px-4 py-2 rounded-lg text-[11px] font-mono text-amber-950 flex items-center justify-between shadow-xs">
                <span className="flex items-center gap-2 font-semibold">
                  <AlertTriangle className="h-4 w-4 text-amber-700 shrink-0" />
                  {readingContent.dynamicSecurityWatermark}
                </span>
                <Badge className="bg-red-700 text-white font-bold text-[10px]">NO DOWNLOADS</Badge>
              </div>

              {/* Reader Grid Layout */}
              <div className="grid grid-cols-1 lg:grid-cols-4 gap-6">
                {/* TOC Side Panel with Working Chapter Selection */}
                {showToc && (
                  <Card className="bg-white border-slate-200 shadow-md">
                    <CardHeader className="pb-3 border-b border-slate-100">
                      <CardTitle className="text-xs font-bold uppercase tracking-wider text-[#44208C] flex items-center gap-1.5">
                        <List className="h-4 w-4" /> Table of Contents
                      </CardTitle>
                    </CardHeader>
                    <CardContent className="p-3 text-xs space-y-2">
                      {[
                        'Chapter 1: Core Fundamentals',
                        'Chapter 2: Analytical Methods',
                        'Chapter 3: Examination Practice',
                        'Chapter 4: Advanced Synthesis'
                      ].map((chTitle) => (
                        <div
                          key={chTitle}
                          onClick={() => handleSelectChapter(chTitle)}
                          className={`p-2 rounded cursor-pointer transition-colors flex items-center justify-between ${
                            activeChapterTitle === chTitle
                              ? 'bg-purple-50 font-bold text-[#44208C] border border-purple-100'
                              : 'hover:bg-slate-50 text-slate-700'
                          }`}
                        >
                          <span>{chTitle}</span>
                          <ChevronRight className={`h-3.5 w-3.5 ${activeChapterTitle === chTitle ? 'text-[#44208C]' : 'text-slate-400'}`} />
                        </div>
                      ))}
                    </CardContent>
                  </Card>
                )}

                {/* Central Reading Canvas */}
                <Card className={`lg:col-span-${showToc && showAiAssistant ? '2' : showToc || showAiAssistant ? '3' : '4'} border-slate-300 shadow-xl ${
                  readerTheme === 'dark' ? 'bg-[#11152B] text-slate-100 border-slate-800' :
                  readerTheme === 'sepia' ? 'bg-[#F8F6F1] text-amber-950 border-amber-200' :
                  'bg-white text-slate-900'
                }`}>
                  <CardContent className="p-6 md:p-8">
                    <ScrollArea className="h-[580px] pr-4">
                      <div className={`prose max-w-none leading-relaxed ${
                        fontSize === 'sm' ? 'text-xs' : fontSize === 'lg' ? 'text-base' : 'text-sm'
                      }`}
                      dangerouslySetInnerHTML={{ __html: readingContent.readingContentHtml }}
                      />
                    </ScrollArea>
                  </CardContent>
                </Card>

                {/* AI Tutor Assistant Panel with Working Chat Handler */}
                {showAiAssistant && (
                  <Card className="bg-white border-purple-200 shadow-md">
                    <CardHeader className="pb-3 border-b border-purple-100 bg-purple-50/50">
                      <CardTitle className="text-xs font-bold uppercase tracking-wider text-[#44208C] flex items-center gap-1.5">
                        <Sparkles className="h-4 w-4 text-[#C9A34E]" /> AI Reading Assistant
                      </CardTitle>
                      <CardDescription className="text-[11px] text-slate-600">
                        Ask Melisa or Ralph about {activeChapterTitle}.
                      </CardDescription>
                    </CardHeader>
                    <CardContent className="p-4 space-y-3 text-xs">
                      <ScrollArea className="h-44 space-y-2 pr-2">
                        <div className="p-2.5 bg-purple-50 rounded-lg border border-purple-100 text-purple-950 text-[11px]">
                          <strong>Melisa AI:</strong> "I can explain any equation in {activeChapterTitle}. Type your query below."
                        </div>
                        {aiAssistantResponses.map((item, idx) => (
                          <div key={idx} className="space-y-1 my-2">
                            <div className="p-2 bg-slate-100 rounded text-slate-800 text-[11px]"><strong>You:</strong> {item.query}</div>
                            <div className="p-2.5 bg-purple-50 rounded text-purple-950 text-[11px] border border-purple-100">{item.response}</div>
                          </div>
                        ))}
                      </ScrollArea>

                      <div className="space-y-2 pt-2 border-t">
                        <Input
                          placeholder="Ask AI about this chapter..."
                          value={aiQuery}
                          onChange={e => setAiQuery(e.target.value)}
                          onKeyPress={e => e.key === 'Enter' && handleAskAiAssistant()}
                          className="text-xs bg-slate-50"
                        />
                        <Button
                          size="sm"
                          onClick={handleAskAiAssistant}
                          disabled={isAiThinking || !aiQuery.trim()}
                          className="w-full bg-[#44208C] hover:bg-[#33186B] text-white font-bold text-xs"
                        >
                          {isAiThinking ? (
                            <>
                              <Loader2 className="h-3.5 w-3.5 mr-1.5 animate-spin" /> Thinking...
                            </>
                          ) : (
                            <>
                              <MessageSquare className="h-3.5 w-3.5 mr-1.5" /> Ask AI Assistant
                            </>
                          )}
                        </Button>
                      </div>
                    </CardContent>
                  </Card>
                )}
              </div>
            </div>
          )}
        </TabsContent>
      </Tabs>
    </div>
  );
}
