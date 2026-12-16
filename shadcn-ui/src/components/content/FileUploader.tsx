import React, { useState, useCallback } from 'react';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select';
import { Badge } from '@/components/ui/badge';
import { Progress } from '@/components/ui/progress';
import { Separator } from '@/components/ui/separator';
import { Upload, FileText, Image, Video, X, CheckCircle, AlertCircle, Clock } from 'lucide-react';
import { contentProcessor, ContentUtils, UploadedFile, FileMetadata, ContentCategory } from '@/lib/contentProcessor';
import { toast } from 'sonner';

interface FileUploaderProps {
  onUploadComplete?: (fileId: string) => void;
  acceptedCategories?: ContentCategory[];
  maxFiles?: number;
}

export default function FileUploader({ onUploadComplete, acceptedCategories, maxFiles = 10 }: FileUploaderProps) {
  const [dragActive, setDragActive] = useState(false);
  const [uploadedFiles, setUploadedFiles] = useState<UploadedFile[]>([]);
  const [currentMetadata, setCurrentMetadata] = useState<Partial<FileMetadata>>({});
  const [selectedCategory, setSelectedCategory] = useState<ContentCategory>('textbooks');

  const handleDrag = useCallback((e: React.DragEvent) => {
    e.preventDefault();
    e.stopPropagation();
    if (e.type === "dragenter" || e.type === "dragover") {
      setDragActive(true);
    } else if (e.type === "dragleave") {
      setDragActive(false);
    }
  }, []);

  const handleDrop = useCallback((e: React.DragEvent) => {
    e.preventDefault();
    e.stopPropagation();
    setDragActive(false);
    
    if (e.dataTransfer.files && e.dataTransfer.files[0]) {
      handleFiles(Array.from(e.dataTransfer.files));
    }
  }, []);

  const handleFileInput = (e: React.ChangeEvent<HTMLInputElement>) => {
    if (e.target.files) {
      handleFiles(Array.from(e.target.files));
    }
  };

  const handleFiles = async (files: File[]) => {
    if (uploadedFiles.length + files.length > maxFiles) {
      toast.error(`Maximum ${maxFiles} files allowed`);
      return;
    }

    for (const file of files) {
      const validation = ContentUtils.validateFile(file);
      if (!validation.valid) {
        toast.error(`${file.name}: ${validation.error}`);
        continue;
      }

      try {
        const fileId = await contentProcessor.uploadFile(file, {
          ...currentMetadata,
          documentType: currentMetadata.documentType || 'other'
        });

        // Add to local state for UI updates
        const uploadedFile = contentProcessor.getFile(fileId);
        if (uploadedFile) {
          uploadedFile.category = selectedCategory;
          setUploadedFiles(prev => [...prev, uploadedFile]);
          
          // Monitor processing status
          monitorFileProcessing(fileId);
        }

        toast.success(`${file.name} uploaded successfully`);
        
        if (onUploadComplete) {
          onUploadComplete(fileId);
        }
      } catch (error) {
        toast.error(`Failed to upload ${file.name}: ${error}`);
      }
    }
  };

  const monitorFileProcessing = (fileId: string) => {
    const checkStatus = () => {
      const file = contentProcessor.getFile(fileId);
      if (!file) return;

      setUploadedFiles(prev => 
        prev.map(f => f.id === fileId ? file : f)
      );

      if (file.status === 'processing') {
        setTimeout(checkStatus, 1000);
      } else if (file.status === 'completed') {
        toast.success(`${file.name} processed successfully`);
      } else if (file.status === 'error') {
        toast.error(`Failed to process ${file.name}`);
      }
    };

    setTimeout(checkStatus, 500);
  };

  const removeFile = (fileId: string) => {
    contentProcessor.deleteFile(fileId);
    setUploadedFiles(prev => prev.filter(f => f.id !== fileId));
    toast.info('File removed');
  };

  const getStatusIcon = (status: UploadedFile['status']) => {
    switch (status) {
      case 'uploading':
        return <Clock className="h-4 w-4 text-blue-500 animate-spin" />;
      case 'processing':
        return <Clock className="h-4 w-4 text-yellow-500 animate-pulse" />;
      case 'completed':
        return <CheckCircle className="h-4 w-4 text-green-500" />;
      case 'error':
        return <AlertCircle className="h-4 w-4 text-red-500" />;
    }
  };

  const getStatusColor = (status: UploadedFile['status']) => {
    switch (status) {
      case 'uploading': return 'bg-blue-500';
      case 'processing': return 'bg-yellow-500';
      case 'completed': return 'bg-green-500';
      case 'error': return 'bg-red-500';
    }
  };

  const categories: { value: ContentCategory; label: string }[] = [
    { value: 'dbe_caps', label: 'DBE CAPS Documents' },
    { value: 'provincial_curriculum', label: 'Provincial Curriculum' },
    { value: 'past_papers', label: 'Past Exam Papers' },
    { value: 'textbooks', label: 'Textbooks & Guides' },
    { value: 'syllabi', label: 'Course Syllabi' },
    { value: 'workbooks', label: 'Workbooks & Worksheets' },
    { value: 'specimen_papers', label: 'Specimen Papers' },
    { value: 'video_transcripts', label: 'Video Transcripts' },
    { value: 'oer', label: 'Open Educational Resources' },
    { value: 'local_language', label: 'Local Language Resources' }
  ];

  const filteredCategories = acceptedCategories 
    ? categories.filter(cat => acceptedCategories.includes(cat.value))
    : categories;

  return (
    <div className="space-y-6">
      {/* Upload Area */}
      <Card>
        <CardHeader>
          <CardTitle className="flex items-center gap-2">
            <Upload className="h-5 w-5" />
            Upload Educational Content
          </CardTitle>
        </CardHeader>
        <CardContent className="space-y-4">
          {/* Metadata Form */}
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
            <div>
              <Label htmlFor="category">Content Category</Label>
              <Select value={selectedCategory} onValueChange={(value: ContentCategory) => setSelectedCategory(value)}>
                <SelectTrigger>
                  <SelectValue />
                </SelectTrigger>
                <SelectContent>
                  {filteredCategories.map(cat => (
                    <SelectItem key={cat.value} value={cat.value}>
                      {cat.label}
                    </SelectItem>
                  ))}
                </SelectContent>
              </Select>
            </div>

            <div>
              <Label htmlFor="subject">Subject</Label>
              <Input
                id="subject"
                placeholder="e.g., Mathematics"
                value={currentMetadata.subject || ''}
                onChange={(e) => setCurrentMetadata(prev => ({ ...prev, subject: e.target.value }))}
              />
            </div>

            <div>
              <Label htmlFor="grade">Grade</Label>
              <Select value={currentMetadata.grade || ''} onValueChange={(value) => setCurrentMetadata(prev => ({ ...prev, grade: value }))}>
                <SelectTrigger>
                  <SelectValue placeholder="Select grade" />
                </SelectTrigger>
                <SelectContent>
                  {Array.from({ length: 12 }, (_, i) => (
                    <SelectItem key={i + 1} value={`Grade ${i + 1}`}>
                      Grade {i + 1}
                    </SelectItem>
                  ))}
                  <SelectItem value="University">University</SelectItem>
                  <SelectItem value="College">College</SelectItem>
                </SelectContent>
              </Select>
            </div>

            <div>
              <Label htmlFor="language">Language</Label>
              <Select value={currentMetadata.language || ''} onValueChange={(value) => setCurrentMetadata(prev => ({ ...prev, language: value }))}>
                <SelectTrigger>
                  <SelectValue placeholder="Select language" />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value="English">English</SelectItem>
                  <SelectItem value="Afrikaans">Afrikaans</SelectItem>
                  <SelectItem value="isiZulu">isiZulu</SelectItem>
                  <SelectItem value="isiXhosa">isiXhosa</SelectItem>
                  <SelectItem value="Sesotho">Sesotho</SelectItem>
                  <SelectItem value="Setswana">Setswana</SelectItem>
                  <SelectItem value="Sepedi">Sepedi</SelectItem>
                  <SelectItem value="Xitsonga">Xitsonga</SelectItem>
                  <SelectItem value="siSwati">siSwati</SelectItem>
                  <SelectItem value="Tshivenda">Tshivenda</SelectItem>
                  <SelectItem value="isiNdebele">isiNdebele</SelectItem>
                </SelectContent>
              </Select>
            </div>
          </div>

          <Separator />

          {/* Drag and Drop Area */}
          <div
            className={`border-2 border-dashed rounded-lg p-8 text-center transition-colors ${
              dragActive 
                ? 'border-blue-500 bg-blue-50' 
                : 'border-gray-300 hover:border-gray-400'
            }`}
            onDragEnter={handleDrag}
            onDragLeave={handleDrag}
            onDragOver={handleDrag}
            onDrop={handleDrop}
          >
            <Upload className="h-12 w-12 text-gray-400 mx-auto mb-4" />
            <p className="text-lg font-medium mb-2">
              Drag and drop files here, or click to select
            </p>
            <p className="text-sm text-muted-foreground mb-4">
              Supported: PDF, DOC, DOCX, TXT, EPUB, HTML, PPTX, CSV, JPG, PNG, MP4
            </p>
            <input
              type="file"
              multiple
              accept=".pdf,.doc,.docx,.txt,.epub,.html,.pptx,.csv,.jpg,.jpeg,.png,.gif,.webp,.mp4,.webm,.ogg,.vtt,.srt"
              onChange={handleFileInput}
              className="hidden"
              id="file-upload"
            />
            <Button asChild>
              <label htmlFor="file-upload" className="cursor-pointer">
                Select Files
              </label>
            </Button>
          </div>

          {/* File Type Guide */}
          <div className="grid grid-cols-1 md:grid-cols-3 gap-4 text-sm">
            <div className="flex items-center gap-2">
              <FileText className="h-4 w-4 text-blue-500" />
              <span>Documents: PDF, DOC, TXT, EPUB</span>
            </div>
            <div className="flex items-center gap-2">
              <Image className="h-4 w-4 text-green-500" />
              <span>Images: JPG, PNG (with OCR)</span>
            </div>
            <div className="flex items-center gap-2">
              <Video className="h-4 w-4 text-purple-500" />
              <span>Videos: MP4 + Transcripts</span>
            </div>
          </div>
        </CardContent>
      </Card>

      {/* Uploaded Files List */}
      {uploadedFiles.length > 0 && (
        <Card>
          <CardHeader>
            <CardTitle>Uploaded Files ({uploadedFiles.length}/{maxFiles})</CardTitle>
          </CardHeader>
          <CardContent>
            <div className="space-y-3">
              {uploadedFiles.map((file) => (
                <div key={file.id} className="flex items-center gap-3 p-3 border rounded-lg">
                  <div className="text-2xl">
                    {ContentUtils.getFileIcon(file.type)}
                  </div>
                  
                  <div className="flex-1 min-w-0">
                    <div className="flex items-center gap-2 mb-1">
                      <p className="font-medium truncate">{file.name}</p>
                      {getStatusIcon(file.status)}
                    </div>
                    
                    <div className="flex items-center gap-2 text-sm text-muted-foreground">
                      <span>{ContentUtils.formatFileSize(file.size)}</span>
                      <Badge variant="outline" className="text-xs">
                        {ContentUtils.getCategoryDisplayName(file.category || 'textbooks')}
                      </Badge>
                      {file.metadata?.subject && (
                        <Badge variant="secondary" className="text-xs">
                          {file.metadata.subject}
                        </Badge>
                      )}
                      {file.metadata?.grade && (
                        <Badge variant="secondary" className="text-xs">
                          {file.metadata.grade}
                        </Badge>
                      )}
                    </div>
                    
                    {(file.status === 'uploading' || file.status === 'processing') && (
                      <Progress value={file.status === 'uploading' ? 30 : 70} className="mt-2 h-1" />
                    )}
                  </div>
                  
                  <Button
                    variant="ghost"
                    size="sm"
                    onClick={() => removeFile(file.id)}
                    className="text-red-500 hover:text-red-700"
                  >
                    <X className="h-4 w-4" />
                  </Button>
                </div>
              ))}
            </div>
          </CardContent>
        </Card>
      )}
    </div>
  );
}