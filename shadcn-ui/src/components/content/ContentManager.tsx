import React, { useState, useEffect } from 'react';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Badge } from '@/components/ui/badge';
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@/components/ui/tabs';
import { ScrollArea } from '@/components/ui/scroll-area';
import { Separator } from '@/components/ui/separator';
import { 
  Search, 
  Filter, 
  Download, 
  Eye, 
  Trash2, 
  FileText, 
  BarChart3,
  Upload,
  FolderOpen,
  BookOpen,
  GraduationCap
} from 'lucide-react';
import { contentProcessor, ContentUtils, UploadedFile, ContentCategory } from '@/lib/contentProcessor';
import FileUploader from './FileUploader';
import { toast } from 'sonner';

export default function ContentManager() {
  const [files, setFiles] = useState<UploadedFile[]>([]);
  const [searchQuery, setSearchQuery] = useState('');
  const [selectedCategory, setSelectedCategory] = useState<ContentCategory | 'all'>('all');
  const [selectedFile, setSelectedFile] = useState<UploadedFile | null>(null);
  const [stats, setStats] = useState(contentProcessor.getUploadStats());

  useEffect(() => {
    loadFiles();
    const interval = setInterval(loadFiles, 2000); // Refresh every 2 seconds
    return () => clearInterval(interval);
  }, []);

  const loadFiles = () => {
    const allFiles = contentProcessor.getAllFiles();
    setFiles(allFiles);
    setStats(contentProcessor.getUploadStats());
  };

  const filteredFiles = files.filter(file => {
    const matchesSearch = searchQuery === '' || 
      file.name.toLowerCase().includes(searchQuery.toLowerCase()) ||
      file.extractedText?.toLowerCase().includes(searchQuery.toLowerCase()) ||
      file.metadata?.subject?.toLowerCase().includes(searchQuery.toLowerCase());
    
    const matchesCategory = selectedCategory === 'all' || file.category === selectedCategory;
    
    return matchesSearch && matchesCategory;
  });

  const handleFileUpload = (fileId: string) => {
    loadFiles();
    toast.success('File uploaded and processing started');
  };

  const handleDeleteFile = (fileId: string) => {
    if (contentProcessor.deleteFile(fileId)) {
      loadFiles();
      setSelectedFile(null);
      toast.success('File deleted successfully');
    } else {
      toast.error('Failed to delete file');
    }
  };

  const handleViewFile = (file: UploadedFile) => {
    setSelectedFile(file);
  };

  const categories: { value: ContentCategory | 'all'; label: string; icon: React.ReactNode }[] = [
    { value: 'all', label: 'All Content', icon: <FolderOpen className="h-4 w-4" /> },
    { value: 'dbe_caps', label: 'DBE CAPS', icon: <GraduationCap className="h-4 w-4" /> },
    { value: 'past_papers', label: 'Past Papers', icon: <FileText className="h-4 w-4" /> },
    { value: 'textbooks', label: 'Textbooks', icon: <BookOpen className="h-4 w-4" /> },
    { value: 'workbooks', label: 'Workbooks', icon: <FileText className="h-4 w-4" /> },
    { value: 'syllabi', label: 'Syllabi', icon: <FileText className="h-4 w-4" /> }
  ];

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-3xl font-bold bg-gradient-to-r from-blue-600 to-purple-600 bg-clip-text text-transparent">
            Content Manager
          </h1>
          <p className="text-muted-foreground">
            Upload, organize, and manage educational content for Lamp Of Wisdom
          </p>
        </div>
      </div>

      {/* Stats Overview */}
      <div className="grid grid-cols-1 md:grid-cols-4 gap-4">
        <Card>
          <CardContent className="p-4">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-sm text-muted-foreground">Total Files</p>
                <p className="text-2xl font-bold">{stats.totalFiles}</p>
              </div>
              <FileText className="h-8 w-8 text-blue-500" />
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardContent className="p-4">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-sm text-muted-foreground">Total Size</p>
                <p className="text-2xl font-bold">{ContentUtils.formatFileSize(stats.totalSize)}</p>
              </div>
              <BarChart3 className="h-8 w-8 text-green-500" />
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardContent className="p-4">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-sm text-muted-foreground">Processed</p>
                <p className="text-2xl font-bold">{stats.byStatus.completed}</p>
              </div>
              <Eye className="h-8 w-8 text-purple-500" />
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardContent className="p-4">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-sm text-muted-foreground">Processing</p>
                <p className="text-2xl font-bold">{stats.byStatus.processing}</p>
              </div>
              <Upload className="h-8 w-8 text-orange-500" />
            </div>
          </CardContent>
        </Card>
      </div>

      <Tabs defaultValue="upload" className="space-y-4">
        <TabsList>
          <TabsTrigger value="upload">Upload Content</TabsTrigger>
          <TabsTrigger value="manage">Manage Files</TabsTrigger>
          <TabsTrigger value="analytics">Analytics</TabsTrigger>
        </TabsList>

        <TabsContent value="upload" className="space-y-4">
          <FileUploader onUploadComplete={handleFileUpload} />
        </TabsContent>

        <TabsContent value="manage" className="space-y-4">
          {/* Search and Filter */}
          <Card>
            <CardContent className="p-4">
              <div className="flex flex-col md:flex-row gap-4">
                <div className="flex-1">
                  <div className="relative">
                    <Search className="absolute left-3 top-1/2 transform -translate-y-1/2 h-4 w-4 text-muted-foreground" />
                    <Input
                      placeholder="Search files, content, subjects..."
                      value={searchQuery}
                      onChange={(e) => setSearchQuery(e.target.value)}
                      className="pl-10"
                    />
                  </div>
                </div>
                <div className="flex gap-2 overflow-x-auto">
                  {categories.map(category => (
                    <Button
                      key={category.value}
                      variant={selectedCategory === category.value ? "default" : "outline"}
                      size="sm"
                      onClick={() => setSelectedCategory(category.value)}
                      className="flex items-center gap-2 whitespace-nowrap"
                    >
                      {category.icon}
                      {category.label}
                    </Button>
                  ))}
                </div>
              </div>
            </CardContent>
          </Card>

          {/* Files Grid */}
          <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
            {/* Files List */}
            <div className="lg:col-span-2">
              <Card>
                <CardHeader>
                  <CardTitle>Files ({filteredFiles.length})</CardTitle>
                </CardHeader>
                <CardContent className="p-0">
                  <ScrollArea className="h-[600px]">
                    <div className="space-y-2 p-4">
                      {filteredFiles.map((file) => (
                        <div
                          key={file.id}
                          className={`flex items-center gap-3 p-3 border rounded-lg cursor-pointer transition-colors hover:bg-gray-50 ${
                            selectedFile?.id === file.id ? 'border-blue-500 bg-blue-50' : ''
                          }`}
                          onClick={() => handleViewFile(file)}
                        >
                          <div className="text-2xl">
                            {ContentUtils.getFileIcon(file.type)}
                          </div>
                          
                          <div className="flex-1 min-w-0">
                            <div className="flex items-center gap-2 mb-1">
                              <p className="font-medium truncate">{file.name}</p>
                              <Badge 
                                variant={
                                  file.status === 'completed' ? 'default' :
                                  file.status === 'processing' ? 'secondary' :
                                  file.status === 'error' ? 'destructive' : 'outline'
                                }
                                className="text-xs"
                              >
                                {file.status}
                              </Badge>
                            </div>
                            
                            <div className="flex items-center gap-2 text-sm text-muted-foreground">
                              <span>{ContentUtils.formatFileSize(file.size)}</span>
                              {file.category && (
                                <Badge variant="outline" className="text-xs">
                                  {ContentUtils.getCategoryDisplayName(file.category)}
                                </Badge>
                              )}
                              {file.metadata?.subject && (
                                <Badge variant="secondary" className="text-xs">
                                  {file.metadata.subject}
                                </Badge>
                              )}
                            </div>
                          </div>
                          
                          <div className="flex items-center gap-1">
                            <Button
                              variant="ghost"
                              size="sm"
                              onClick={(e) => {
                                e.stopPropagation();
                                handleViewFile(file);
                              }}
                            >
                              <Eye className="h-4 w-4" />
                            </Button>
                            <Button
                              variant="ghost"
                              size="sm"
                              onClick={(e) => {
                                e.stopPropagation();
                                handleDeleteFile(file.id);
                              }}
                              className="text-red-500 hover:text-red-700"
                            >
                              <Trash2 className="h-4 w-4" />
                            </Button>
                          </div>
                        </div>
                      ))}
                      
                      {filteredFiles.length === 0 && (
                        <div className="text-center py-8">
                          <FileText className="h-12 w-12 text-muted-foreground mx-auto mb-3" />
                          <p className="text-muted-foreground">No files found</p>
                          <p className="text-sm text-muted-foreground">
                            {searchQuery ? 'Try adjusting your search' : 'Upload some files to get started'}
                          </p>
                        </div>
                      )}
                    </div>
                  </ScrollArea>
                </CardContent>
              </Card>
            </div>

            {/* File Preview */}
            <div className="lg:col-span-1">
              <Card>
                <CardHeader>
                  <CardTitle>File Details</CardTitle>
                </CardHeader>
                <CardContent>
                  {selectedFile ? (
                    <div className="space-y-4">
                      <div className="text-center">
                        <div className="text-4xl mb-2">
                          {ContentUtils.getFileIcon(selectedFile.type)}
                        </div>
                        <h3 className="font-medium">{selectedFile.name}</h3>
                        <p className="text-sm text-muted-foreground">
                          {ContentUtils.formatFileSize(selectedFile.size)}
                        </p>
                      </div>

                      <Separator />

                      <div className="space-y-3">
                        <div>
                          <p className="text-sm font-medium">Status</p>
                          <Badge variant={
                            selectedFile.status === 'completed' ? 'default' :
                            selectedFile.status === 'processing' ? 'secondary' :
                            selectedFile.status === 'error' ? 'destructive' : 'outline'
                          }>
                            {selectedFile.status}
                          </Badge>
                        </div>

                        {selectedFile.category && (
                          <div>
                            <p className="text-sm font-medium">Category</p>
                            <p className="text-sm text-muted-foreground">
                              {ContentUtils.getCategoryDisplayName(selectedFile.category)}
                            </p>
                          </div>
                        )}

                        {selectedFile.metadata?.subject && (
                          <div>
                            <p className="text-sm font-medium">Subject</p>
                            <p className="text-sm text-muted-foreground">
                              {selectedFile.metadata.subject}
                            </p>
                          </div>
                        )}

                        {selectedFile.metadata?.grade && (
                          <div>
                            <p className="text-sm font-medium">Grade</p>
                            <p className="text-sm text-muted-foreground">
                              {selectedFile.metadata.grade}
                            </p>
                          </div>
                        )}

                        {selectedFile.metadata?.language && (
                          <div>
                            <p className="text-sm font-medium">Language</p>
                            <p className="text-sm text-muted-foreground">
                              {selectedFile.metadata.language}
                            </p>
                          </div>
                        )}

                        <div>
                          <p className="text-sm font-medium">Uploaded</p>
                          <p className="text-sm text-muted-foreground">
                            {new Date(selectedFile.uploadedAt).toLocaleString()}
                          </p>
                        </div>

                        {selectedFile.extractedText && (
                          <div>
                            <p className="text-sm font-medium">Content Preview</p>
                            <ScrollArea className="h-32 border rounded p-2">
                              <p className="text-xs text-muted-foreground">
                                {selectedFile.extractedText.substring(0, 500)}
                                {selectedFile.extractedText.length > 500 ? '...' : ''}
                              </p>
                            </ScrollArea>
                          </div>
                        )}
                      </div>
                    </div>
                  ) : (
                    <div className="text-center py-8">
                      <Eye className="h-12 w-12 text-muted-foreground mx-auto mb-3" />
                      <p className="text-muted-foreground">Select a file to view details</p>
                    </div>
                  )}
                </CardContent>
              </Card>
            </div>
          </div>
        </TabsContent>

        <TabsContent value="analytics" className="space-y-4">
          <Card>
            <CardHeader>
              <CardTitle>Content Analytics</CardTitle>
            </CardHeader>
            <CardContent>
              <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
                <div>
                  <h4 className="font-medium mb-3">Files by Category</h4>
                  <div className="space-y-2">
                    {Object.entries(stats.byCategory).map(([category, count]) => (
                      count > 0 && (
                        <div key={category} className="flex items-center justify-between">
                          <span className="text-sm">{ContentUtils.getCategoryDisplayName(category as ContentCategory)}</span>
                          <Badge variant="secondary">{count}</Badge>
                        </div>
                      )
                    ))}
                  </div>
                </div>

                <div>
                  <h4 className="font-medium mb-3">Processing Status</h4>
                  <div className="space-y-2">
                    {Object.entries(stats.byStatus).map(([status, count]) => (
                      count > 0 && (
                        <div key={status} className="flex items-center justify-between">
                          <span className="text-sm capitalize">{status}</span>
                          <Badge variant={
                            status === 'completed' ? 'default' :
                            status === 'processing' ? 'secondary' :
                            status === 'error' ? 'destructive' : 'outline'
                          }>
                            {count}
                          </Badge>
                        </div>
                      )
                    ))}
                  </div>
                </div>
              </div>
            </CardContent>
          </Card>
        </TabsContent>
      </Tabs>
    </div>
  );
}