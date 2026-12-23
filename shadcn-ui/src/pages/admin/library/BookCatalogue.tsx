import React, { useState } from 'react';
import { Card, CardHeader, CardTitle, CardDescription, CardContent } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Search, Filter, MoreHorizontal, CheckCircle2, Lock } from 'lucide-react';
import { Badge } from '@/components/ui/badge';
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";

const MOCK_BOOKS = [
  { id: 'ISBN-978-0199044458', title: 'Oxford Successful Mathematics Grade 12', publisher: 'Oxford', type: 'Textbook', status: 'Active', price: 'R 289.00' },
  { id: 'ISBN-978-1431014167', title: 'Focus Life Sciences Grade 11', publisher: 'Maskew Miller Longman', type: 'Textbook', status: 'Active', price: 'R 245.00' },
  { id: 'ISBN-978-0636146122', title: 'Platinum Physical Sciences Grade 10', publisher: 'Pearson', type: 'Study Guide', status: 'Restricted', price: 'R 195.00' },
  { id: 'ISBN-978-1431006124', title: 'Spot On English First Additional Language', publisher: 'Pearson', type: 'Textbook', status: 'Active', price: 'R 210.00' },
  { id: 'ISBN-978-1107694931', title: 'Cambridge IGCSE Physics', publisher: 'Cambridge', type: 'Textbook', status: 'Active', price: 'R 420.00' },
];

export default function BookCatalogue() {
  const [search, setSearch] = useState('');

  const filteredBooks = MOCK_BOOKS.filter(b =>
    b.title.toLowerCase().includes(search.toLowerCase()) ||
    b.id.toLowerCase().includes(search.toLowerCase())
  );

  return (
    <div className="space-y-6">
      <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
        <div>
          <h2 className="text-2xl font-bold tracking-tight text-[#11152B]">Book Catalogue Governance</h2>
          <p className="text-sm text-slate-500">Manage digital inventory, ISBN metadata, and availability status.</p>
        </div>
        <Button className="bg-[#44208C] hover:bg-[#33186B]">Add New Title</Button>
      </div>

      <Card className="bg-white">
        <CardHeader>
          <div className="flex flex-col sm:flex-row justify-between gap-4">
            <div>
              <CardTitle>Master Inventory</CardTitle>
              <CardDescription>Search and filter across all 4,192 integrated titles.</CardDescription>
            </div>
            <div className="flex items-center gap-2">
              <div className="relative w-64">
                <Search className="absolute left-2.5 top-2.5 h-4 w-4 text-slate-500" />
                <Input
                  placeholder="Search by Title or ISBN..."
                  className="pl-9 bg-slate-50"
                  value={search}
                  onChange={(e) => setSearch(e.target.value)}
                />
              </div>
              <Button variant="outline" size="icon"><Filter className="h-4 w-4" /></Button>
            </div>
          </div>
        </CardHeader>
        <CardContent>
          <div className="rounded-md border">
            <Table>
              <TableHeader className="bg-slate-50">
                <TableRow>
                  <TableHead>ISBN / Identifier</TableHead>
                  <TableHead>Title & Type</TableHead>
                  <TableHead>Publisher</TableHead>
                  <TableHead>Price (ZAR)</TableHead>
                  <TableHead>Availability</TableHead>
                  <TableHead className="text-right">Actions</TableHead>
                </TableRow>
              </TableHeader>
              <TableBody>
                {filteredBooks.map((book) => (
                  <TableRow key={book.id}>
                    <TableCell className="font-mono text-xs text-slate-600">{book.id}</TableCell>
                    <TableCell>
                      <div className="font-medium text-[#11152B]">{book.title}</div>
                      <div className="text-xs text-slate-500">{book.type}</div>
                    </TableCell>
                    <TableCell>{book.publisher}</TableCell>
                    <TableCell>{book.price}</TableCell>
                    <TableCell>
                      {book.status === 'Active' ? (
                        <Badge variant="outline" className="bg-emerald-50 text-emerald-700 border-emerald-200">
                          <CheckCircle2 className="w-3 h-3 mr-1" /> Active
                        </Badge>
                      ) : (
                        <Badge variant="outline" className="bg-amber-50 text-amber-700 border-amber-200">
                          <Lock className="w-3 h-3 mr-1" /> Restricted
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