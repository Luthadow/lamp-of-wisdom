import React, { useState } from 'react';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@/components/ui/tabs';
import { Badge } from '@/components/ui/badge';
import { ScrollArea } from '@/components/ui/scroll-area';
import { 
  Upload, 
  FileText, 
  Image, 
  Video, 
  Music, 
  File, 
  Search,
  Filter,
  Download,
  Trash2,
  Eye
} from 'lucide-react';
import { toast } from 'sonner';

export default function ContentManager() {
  const [uploadedFiles, setUploadedFiles] = useState([
    {
      id: '1',
      name: 'Mathematics_Notes.pdf',
      type: 'pdf',
      size: '2.4 MB',
      uploadDate: '2024-01-15',
      subject: 'Mathematics',
      grade: 'Grade 11'
    },
    {
      id: '2',
      name: 'Physics_Formulas.jpg',
      type: 'image',
      size: '1.2 MB',
      uploadDate: '2024-01-14',
      subject: 'Physical Sciences',
      grade: 'Grade 11'
    },
    {
      id: '3',
      name: 'History_Essay.docx',
      type: 'document',
      size: '856 KB',
      uploadDate: '2024-01-13',
      subject: 'History',
      grade: 'Grade 11'
    }
  ]);

  const [searchTerm, setSearchTerm] = useState('');
  const [selectedSubject, setSelectedSubject] = useState('all');

  const handleFileUpload = (event: React.ChangeEvent<HTMLInputElement>) => {
    const files = event.target.files;
    if (files) {
      Array.from(files).forEach(file => {
        const newFile = {
          id: Date.now().toString() + Math.random(),
          name: file.name,
          type: file.type.includes('image') ? 'image' : 
                file.type.includes('video') ? 'video' :
                file.type.includes('audio') ? 'audio' : 'document',
          size: `${(file.size / 1024 / 1024).toFixed(1)} MB`,
          uploadDate: new Date().toISOString().split('T')[0],
          subject: 'Uncategorized',
          grade: 'Grade 11'
        };
        setUploadedFiles(prev => [newFile, ...prev]);
      });
      toast.success(`${files.length} file(s) uploaded successfully!`);
    }
  };

  const getFileIcon = (type: string) => {
    switch (type) {
      case 'image': return <Image className="h-8 w-8 text-blue-500" />;
      case 'video': return <Video className="h-8 w-8 text-red-500" />;
      case 'audio': return <Music className="h-8 w-8 text-green-500" />;
      case 'pdf': return <FileText className="h-8 w-8 text-red-600" />;
      default: return <File className="h-8 w-8 text-gray-500" />;
    }
  };

  const filteredFiles = uploadedFiles.filter(file => {
    const matchesSearch = file.name.toLowerCase().includes(searchTerm.toLowerCase()) ||
                         file.subject.toLowerCase().includes(searchTerm.toLowerCase());
    const matchesSubject = selectedSubject === 'all' || file.subject === selectedSubject;
    return matchesSearch && matchesSubject;
  });

  const subjects = ['all', 'Mathematics', 'Physical Sciences', 'Life Sciences', 'English', 'History', 'Geography'];

  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-3xl font-bold">Content Manager</h1>
          <p className="text-muted-foreground">Upload, organize, and manage your study materials</p>
        </div>
        <div className="flex items-center gap-2">
          <input
            type="file"
            multiple
            onChange={handleFileUpload}
            className="hidden"
            id="file-upload"
            accept=".pdf,.doc,.docx,.txt,.jpg,.jpeg,.png,.gif,.mp4,.mp3,.wav"
          />
          <Button onClick={() => document.getElementById('file-upload')?.click()}>
            <Upload className="h-4 w-4 mr-2" />
            Upload Files
          </Button>
        </div>
      </div>

      <Tabs defaultValue="all-files" className="space-y-6">
        <TabsList>
          <TabsTrigger value="all-files">All Files</TabsTrigger>
          <TabsTrigger value="documents">Documents</TabsTrigger>
          <TabsTrigger value="images">Images</TabsTrigger>
          <TabsTrigger value="videos">Videos</TabsTrigger>
          <TabsTrigger value="audio">Audio</TabsTrigger>
        </TabsList>

        <div className="flex items-center gap-4">
          <div className="flex-1">
            <div className="relative">
              <Search className="absolute left-3 top-1/2 transform -translate-y-1/2 h-4 w-4 text-muted-foreground" />
              <Input
                placeholder="Search files..."
                value={searchTerm}
                onChange={(e) => setSearchTerm(e.target.value)}
                className="pl-10"
              />
            </div>
          </div>
          <div className="flex items-center gap-2">
            <Filter className="h-4 w-4" />
            <select
              value={selectedSubject}
              onChange={(e) => setSelectedSubject(e.target.value)}
              className="px-3 py-2 border rounded-md"
            >
              {subjects.map(subject => (
                <option key={subject} value={subject}>
                  {subject === 'all' ? 'All Subjects' : subject}
                </option>
              ))}
            </select>
          </div>
        </div>

        <TabsContent value="all-files" className="space-y-4">
          <div className="grid grid-cols-1 gap-4">
            {filteredFiles.length === 0 ? (
              <Card>
                <CardContent className="flex items-center justify-center py-12">
                  <div className="text-center">
                    <Upload className="h-12 w-12 text-muted-foreground mx-auto mb-4" />
                    <h3 className="text-lg font-medium mb-2">No files found</h3>
                    <p className="text-muted-foreground mb-4">
                      {searchTerm || selectedSubject !== 'all' 
                        ? 'Try adjusting your search or filter criteria'
                        : 'Upload your first study material to get started'
                      }
                    </p>
                    <Button onClick={() => document.getElementById('file-upload')?.click()}>
                      <Upload className="h-4 w-4 mr-2" />
                      Upload Files
                    </Button>
                  </div>
                </CardContent>
              </Card>
            ) : (
              filteredFiles.map((file) => (
                <Card key={file.id} className="hover:shadow-md transition-shadow">
                  <CardContent className="p-4">
                    <div className="flex items-center justify-between">
                      <div className="flex items-center gap-4">
                        {getFileIcon(file.type)}
                        <div>
                          <h3 className="font-medium">{file.name}</h3>
                          <div className="flex items-center gap-2 text-sm text-muted-foreground">
                            <span>{file.size}</span>
                            <span>•</span>
                            <span>{file.uploadDate}</span>
                            <span>•</span>
                            <Badge variant="secondary" className="text-xs">
                              {file.subject}
                            </Badge>
                            <Badge variant="outline" className="text-xs">
                              {file.grade}
                            </Badge>
                          </div>
                        </div>
                      </div>
                      <div className="flex items-center gap-2">
                        <Button variant="ghost" size="sm">
                          <Eye className="h-4 w-4" />
                        </Button>
                        <Button variant="ghost" size="sm">
                          <Download className="h-4 w-4" />
                        </Button>
                        <Button variant="ghost" size="sm" className="text-red-500 hover:text-red-700">
                          <Trash2 className="h-4 w-4" />
                        </Button>
                      </div>
                    </div>
                  </CardContent>
                </Card>
              ))
            )}
          </div>
        </TabsContent>

        <TabsContent value="documents">
          <div className="grid grid-cols-1 gap-4">
            {filteredFiles.filter(f => f.type === 'document' || f.type === 'pdf').map((file) => (
              <Card key={file.id}>
                <CardContent className="p-4">
                  <div className="flex items-center gap-4">
                    {getFileIcon(file.type)}
                    <div>
                      <h3 className="font-medium">{file.name}</h3>
                      <p className="text-sm text-muted-foreground">{file.size} • {file.uploadDate}</p>
                    </div>
                  </div>
                </CardContent>
              </Card>
            ))}
          </div>
        </TabsContent>

        <TabsContent value="images">
          <div className="grid grid-cols-2 md:grid-cols-4 gap-4">
            {filteredFiles.filter(f => f.type === 'image').map((file) => (
              <Card key={file.id}>
                <CardContent className="p-4">
                  <div className="aspect-square bg-gray-100 rounded-lg mb-2 flex items-center justify-center">
                    <Image className="h-12 w-12 text-gray-400" />
                  </div>
                  <h3 className="font-medium text-sm truncate">{file.name}</h3>
                  <p className="text-xs text-muted-foreground">{file.size}</p>
                </CardContent>
              </Card>
            ))}
          </div>
        </TabsContent>

        <TabsContent value="videos">
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            {filteredFiles.filter(f => f.type === 'video').map((file) => (
              <Card key={file.id}>
                <CardContent className="p-4">
                  <div className="aspect-video bg-gray-100 rounded-lg mb-2 flex items-center justify-center">
                    <Video className="h-12 w-12 text-gray-400" />
                  </div>
                  <h3 className="font-medium">{file.name}</h3>
                  <p className="text-sm text-muted-foreground">{file.size} • {file.uploadDate}</p>
                </CardContent>
              </Card>
            ))}
          </div>
        </TabsContent>

        <TabsContent value="audio">
          <div className="grid grid-cols-1 gap-4">
            {filteredFiles.filter(f => f.type === 'audio').map((file) => (
              <Card key={file.id}>
                <CardContent className="p-4">
                  <div className="flex items-center gap-4">
                    <Music className="h-8 w-8 text-green-500" />
                    <div>
                      <h3 className="font-medium">{file.name}</h3>
                      <p className="text-sm text-muted-foreground">{file.size} • {file.uploadDate}</p>
                    </div>
                  </div>
                </CardContent>
              </Card>
            ))}
          </div>
        </TabsContent>
      </Tabs>

      {/* Upload Area */}
      <Card className="border-2 border-dashed border-gray-300 hover:border-gray-400 transition-colors">
        <CardContent className="p-8">
          <div className="text-center">
            <Upload className="h-12 w-12 text-muted-foreground mx-auto mb-4" />
            <h3 className="text-lg font-medium mb-2">Drop files here to upload</h3>
            <p className="text-muted-foreground mb-4">
              Supports PDF, DOC, DOCX, TXT, JPG, PNG, MP4, MP3, and more
            </p>
            <Button onClick={() => document.getElementById('file-upload')?.click()}>
              Choose Files
            </Button>
          </div>
        </CardContent>
      </Card>
    </div>
  );
}