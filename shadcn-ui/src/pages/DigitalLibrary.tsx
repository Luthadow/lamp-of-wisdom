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
  AlertTriangle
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

export default function DigitalLibrary() {
  const [books, setBooks] = useState<Book[]>([]);
  const [myBooks, setMyBooks] = useState<Book[]>([]);
  const [selectedBook, setSelectedBook] = useState<Book | null>(null);
  const [readingContent, setReadingContent] = useState<ReadingContent | null>(null);
  const [activeTab, setActiveTab] = useState<'discover' | 'my_books' | 'reader'>('discover');
  const [searchQuery, setSearchQuery] = useState('');
  const [isLoading, setIsLoading] = useState(false);

  useEffect(() => {
    fetchCatalogue();
    fetchLearnerBooks();
  }, []);

  const fetchCatalogue = async () => {
    try {
      const res = await fetch(`${API_BASE_URL}/api/v1/academic/library/books`);
      if (res.ok) {
        const data = await res.json();
        setBooks(data);
      }
    } catch (err) {
      console.error('Failed to fetch library catalogue:', err);
    }
  };

  const fetchLearnerBooks = async () => {
    try {
      const res = await fetch(`${API_BASE_URL}/api/v1/academic/library/my-books/learner_001`);
      if (res.ok) {
        const data = await res.json();
        setMyBooks(data);
      }
    } catch (err) {
      console.error('Failed to fetch learner books:', err);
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
        await fetchLearnerBooks();
        setActiveTab('my_books');
      }
    } catch (err) {
      toast.error('Checkout failed. Please try again.');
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
        setActiveTab('reader');
      }
    } catch (err) {
      toast.error('Failed to load secure reader content.');
    } finally {
      setIsLoading(false);
    }
  };

  const filteredBooks = books.filter(b =>
    b.title.toLowerCase().includes(searchQuery.toLowerCase()) ||
    b.subject.toLowerCase().includes(searchQuery.toLowerCase()) ||
    b.author.toLowerCase().includes(searchQuery.toLowerCase())
  );

  return (
    <div className="min-h-screen bg-[#F8F6F1] p-4 md:p-6 text-[#11152B] space-y-6">
      {/* Header */}
      <div className="bg-[#11152B] text-white p-6 rounded-xl border-b-4 border-[#C9A34E] shadow-xl">
        <div className="flex flex-col md:flex-row md:items-center justify-between gap-4">
          <div>
            <div className="flex items-center gap-2 text-[#C9A34E] font-bold text-xs uppercase tracking-widest mb-1">
              <ShieldCheck className="h-4 w-4" />
              Digital Library & Publishing Department — Nkanyezi Tech Solutions
            </div>
            <h1 className="text-2xl md:text-3xl font-extrabold tracking-tight text-white flex items-center gap-3">
              <BookOpen className="h-8 w-8 text-[#C9A34E]" />
              Lamp of Wisdom™ Global Digital Library
            </h1>
            <p className="text-slate-300 text-xs mt-1">
              Secure online textbook reader with dynamic DRM watermarking & AI tutor guidance (Direct PDF file downloads strictly prohibited).
            </p>
          </div>

          <div className="flex items-center gap-3">
            <Badge className="bg-[#44208C] text-[#C9A34E] border border-[#C9A34E]/30 px-3 py-1.5 text-xs font-semibold">
              Annual Book Access: R150.00/year
            </Badge>
          </div>
        </div>
      </div>

      {/* Navigation Tabs */}
      <Tabs value={activeTab} onValueChange={(v: any) => setActiveTab(v)} className="w-full">
        <TabsList className="grid grid-cols-3 w-full sm:w-auto bg-white border">
          <TabsTrigger value="discover">Discover Catalogue ({books.length})</TabsTrigger>
          <TabsTrigger value="my_books">My Books ({myBooks.length})</TabsTrigger>
          <TabsTrigger value="reader" disabled={!selectedBook}>
            {selectedBook ? `Reader: ${selectedBook.title.substring(0, 20)}...` : 'Online Reader'}
          </TabsTrigger>
        </TabsList>

        {/* Tab 1: Discover Books */}
        <TabsContent value="discover" className="space-y-6 pt-4">
          <div className="relative max-w-md">
            <Search className="absolute left-3 top-3 h-4 w-4 text-slate-400" />
            <Input
              placeholder="Search by title, subject or author..."
              className="pl-9 bg-white"
              value={searchQuery}
              onChange={(e) => setSearchQuery(e.target.value)}
            />
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
            {filteredBooks.map((book) => (
              <Card key={book.bookId} className="bg-white border-slate-200 hover:shadow-lg transition-shadow flex flex-col justify-between">
                <CardHeader className="pb-3">
                  <div className="flex gap-4">
                    <img src={book.coverImageUrl} alt={book.title} className="w-20 h-28 object-cover rounded shadow-md border" />
                    <div>
                      <Badge variant="outline" className="text-[10px] mb-1">{book.curriculum} • {book.grade}</Badge>
                      <CardTitle className="text-base font-bold text-[#11152B] line-clamp-2">{book.title}</CardTitle>
                      <CardDescription className="text-xs text-slate-600 mt-1">By {book.author}</CardDescription>
                      <div className="mt-2 text-xs font-bold text-[#44208C]">
                        Subject: {book.subject}
                      </div>
                    </div>
                  </div>
                </CardHeader>
                <CardContent className="space-y-3 pt-0">
                  <p className="text-xs text-slate-600 line-clamp-2">{book.description}</p>
                  <div className="flex items-center justify-between pt-2 border-t text-xs">
                    <span className="font-extrabold text-[#11152B]">R{book.annualPriceZAR}.00 / year</span>
                    <Button
                      size="sm"
                      onClick={() => handlePurchaseAccess(book)}
                      disabled={isLoading}
                      className="bg-[#44208C] hover:bg-[#33186B] text-white text-xs font-semibold"
                    >
                      Buy Annual Access
                    </Button>
                  </div>
                </CardContent>
              </Card>
            ))}
          </div>
        </TabsContent>

        {/* Tab 2: My Books */}
        <TabsContent value="my_books" className="space-y-6 pt-4">
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
            {myBooks.map((book) => (
              <Card key={book.bookId} className="bg-white border-purple-200 shadow flex flex-col justify-between">
                <CardHeader className="pb-3">
                  <div className="flex gap-4">
                    <img src={book.coverImageUrl} alt={book.title} className="w-20 h-28 object-cover rounded shadow-md border" />
                    <div>
                      <Badge className="bg-green-600 text-white text-[10px] mb-1">ACTIVE LICENCE</Badge>
                      <CardTitle className="text-base font-bold text-[#11152B] line-clamp-2">{book.title}</CardTitle>
                      <CardDescription className="text-xs text-slate-600 mt-1">By {book.author}</CardDescription>
                    </div>
                  </div>
                </CardHeader>
                <CardContent className="space-y-3 pt-0">
                  <div className="p-2 bg-purple-50 rounded text-[11px] text-purple-900 border border-purple-100 flex items-center gap-1.5">
                    <Lock className="h-3.5 w-3.5 text-purple-700" />
                    Licensed for online reading. Direct PDF file downloads strictly disabled.
                  </div>
                  <Button
                    onClick={() => handleOpenReader(book)}
                    className="w-full bg-[#44208C] hover:bg-[#33186B] text-white text-xs font-bold"
                  >
                    <BookOpen className="h-3.5 w-3.5 mr-1.5" />
                    Open Online Reader
                  </Button>
                </CardContent>
              </Card>
            ))}
          </div>
        </TabsContent>

        {/* Tab 3: Online Reader */}
        <TabsContent value="reader" className="pt-4">
          {selectedBook && readingContent && (
            <Card className="bg-white border-slate-300 shadow-xl overflow-hidden">
              <CardHeader className="bg-[#11152B] text-white p-4 border-b-2 border-[#C9A34E]">
                <div className="flex items-center justify-between">
                  <div>
                    <CardTitle className="text-lg font-bold text-[#C9A34E]">{selectedBook.title}</CardTitle>
                    <CardDescription className="text-xs text-slate-300">
                      {readingContent.chapterTitle} • {selectedBook.subject} ({selectedBook.grade})
                    </CardDescription>
                  </div>
                  <Badge variant="outline" className="border-amber-400 bg-amber-950/60 text-amber-300 text-[10px] p-1.5">
                    <Lock className="h-3 w-3 mr-1" /> DRM SECURE READER
                  </Badge>
                </div>
              </CardHeader>

              {/* Watermark Notice */}
              <div className="bg-amber-100/80 border-b border-amber-300 px-4 py-2 text-[11px] font-mono text-amber-950 flex items-center justify-between">
                <span className="flex items-center gap-1.5">
                  <AlertTriangle className="h-3.5 w-3.5 text-amber-700" />
                  {readingContent.dynamicSecurityWatermark}
                </span>
                <span className="font-bold text-red-700">NO DOWNLOADS</span>
              </div>

              <CardContent className="p-6">
                <ScrollArea className="h-[550px] pr-4">
                  <div
                    className="prose max-w-none text-slate-800 text-sm leading-relaxed"
                    dangerouslySetInnerHTML={{ __html: readingContent.readingContentHtml }}
                  />
                </ScrollArea>
              </CardContent>
            </Card>
          )}
        </TabsContent>
      </Tabs>
    </div>
  );
}
