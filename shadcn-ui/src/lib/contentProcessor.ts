// Content Upload and Processing System for Lamp Of Wisdom
import { toast } from 'sonner';

export interface UploadedFile {
  id: string;
  name: string;
  type: string;
  size: number;
  content?: string;
  extractedText?: string;
  metadata?: FileMetadata;
  uploadedAt: string;
  processedAt?: string;
  status: 'uploading' | 'processing' | 'completed' | 'error';
  category?: ContentCategory;
}

export interface FileMetadata {
  subject?: string;
  grade?: string;
  topic?: string;
  language?: string;
  documentType?: 'textbook' | 'exam_paper' | 'memo' | 'syllabus' | 'worksheet' | 'notes' | 'other';
  pageCount?: number;
  author?: string;
  institution?: string;
}

export type ContentCategory = 
  | 'dbe_caps' 
  | 'provincial_curriculum' 
  | 'past_papers' 
  | 'textbooks' 
  | 'syllabi' 
  | 'workbooks' 
  | 'specimen_papers' 
  | 'video_transcripts' 
  | 'oer' 
  | 'local_language';

export interface ProcessingResult {
  success: boolean;
  extractedText?: string;
  metadata?: FileMetadata;
  error?: string;
  processingTime?: number;
}

export class ContentProcessor {
  private static instance: ContentProcessor;
  private uploadedFiles: Map<string, UploadedFile> = new Map();
  private processingQueue: string[] = [];
  private isProcessing = false;

  static getInstance(): ContentProcessor {
    if (!ContentProcessor.instance) {
      ContentProcessor.instance = new ContentProcessor();
    }
    return ContentProcessor.instance;
  }

  // Supported file types
  private supportedTypes = {
    documents: [
      'application/pdf',
      'application/msword',
      'application/vnd.openxmlformats-officedocument.wordprocessingml.document',
      'text/plain',
      'application/epub+zip',
      'text/html',
      'application/vnd.ms-powerpoint',
      'application/vnd.openxmlformats-officedocument.presentationml.presentation',
      'text/csv'
    ],
    images: ['image/jpeg', 'image/png', 'image/gif', 'image/webp'],
    videos: ['video/mp4', 'video/webm', 'video/ogg'],
    subtitles: ['text/vtt', 'application/x-subrip']
  };

  async uploadFile(file: File, metadata?: Partial<FileMetadata>): Promise<string> {
    const fileId = `file_${Date.now()}_${Math.random().toString(36).substr(2, 9)}`;
    
    if (!this.isFileTypeSupported(file.type)) {
      throw new Error(`Unsupported file type: ${file.type}`);
    }

    const uploadedFile: UploadedFile = {
      id: fileId,
      name: file.name,
      type: file.type,
      size: file.size,
      uploadedAt: new Date().toISOString(),
      status: 'uploading',
      metadata: metadata || {}
    };

    this.uploadedFiles.set(fileId, uploadedFile);

    try {
      // Read file content
      const content = await this.readFileContent(file);
      uploadedFile.content = content;
      uploadedFile.status = 'processing';
      
      // Add to processing queue
      this.processingQueue.push(fileId);
      this.processQueue();
      
      return fileId;
    } catch (error) {
      uploadedFile.status = 'error';
      throw new Error(`Failed to upload file: ${error}`);
    }
  }

  private async readFileContent(file: File): Promise<string> {
    return new Promise((resolve, reject) => {
      const reader = new FileReader();
      
      reader.onload = (event) => {
        const result = event.target?.result;
        if (typeof result === 'string') {
          resolve(result);
        } else if (result instanceof ArrayBuffer) {
          // Convert ArrayBuffer to base64 for binary files
          const base64 = btoa(String.fromCharCode(...new Uint8Array(result)));
          resolve(base64);
        } else {
          reject(new Error('Failed to read file content'));
        }
      };
      
      reader.onerror = () => reject(new Error('File reading failed'));
      
      // Read as text for text files, as ArrayBuffer for binary files
      if (this.isTextFile(file.type)) {
        reader.readAsText(file);
      } else {
        reader.readAsArrayBuffer(file);
      }
    });
  }

  private async processQueue(): Promise<void> {
    if (this.isProcessing || this.processingQueue.length === 0) {
      return;
    }

    this.isProcessing = true;

    while (this.processingQueue.length > 0) {
      const fileId = this.processingQueue.shift()!;
      const file = this.uploadedFiles.get(fileId);
      
      if (!file) continue;

      try {
        const result = await this.processFile(file);
        
        if (result.success) {
          file.extractedText = result.extractedText;
          file.metadata = { ...file.metadata, ...result.metadata };
          file.status = 'completed';
          file.processedAt = new Date().toISOString();
        } else {
          file.status = 'error';
        }
      } catch (error) {
        console.error(`Error processing file ${fileId}:`, error);
        file.status = 'error';
      }
    }

    this.isProcessing = false;
  }

  private async processFile(file: UploadedFile): Promise<ProcessingResult> {
    const startTime = Date.now();

    try {
      let extractedText = '';
      let metadata: FileMetadata = { ...file.metadata };

      // Process based on file type
      if (this.isTextFile(file.type)) {
        extractedText = file.content || '';
      } else if (this.isImageFile(file.type)) {
        // For images, we'll implement OCR later
        extractedText = await this.processImage(file);
      } else if (this.isPDFFile(file.type)) {
        extractedText = await this.processPDF(file);
      } else if (this.isDocumentFile(file.type)) {
        extractedText = await this.processDocument(file);
      }

      // Extract metadata from content
      metadata = await this.extractMetadata(extractedText, file.name, metadata);

      // Categorize content
      const category = this.categorizeContent(file.name, extractedText, metadata);
      
      return {
        success: true,
        extractedText,
        metadata: { ...metadata, documentType: metadata.documentType || 'other' },
        processingTime: Date.now() - startTime
      };
    } catch (error) {
      return {
        success: false,
        error: error instanceof Error ? error.message : 'Unknown processing error',
        processingTime: Date.now() - startTime
      };
    }
  }

  private async processImage(file: UploadedFile): Promise<string> {
    // Placeholder for OCR implementation
    // In a real implementation, this would use Tesseract.js or similar
    return `[Image content: ${file.name}]\nOCR processing will be implemented in the next phase.`;
  }

  private async processPDF(file: UploadedFile): Promise<string> {
    // Placeholder for PDF processing
    // In a real implementation, this would use PDF.js or similar
    return `[PDF content: ${file.name}]\nPDF text extraction will be implemented with PDF.js library.`;
  }

  private async processDocument(file: UploadedFile): Promise<string> {
    // For plain text files, return content directly
    if (file.type === 'text/plain') {
      return file.content || '';
    }
    
    // Placeholder for other document types (DOC, DOCX, etc.)
    return `[Document content: ${file.name}]\nDocument processing will be implemented with appropriate libraries.`;
  }

  private async extractMetadata(content: string, filename: string, existingMetadata: FileMetadata): Promise<FileMetadata> {
    const metadata: FileMetadata = { ...existingMetadata };

    // Extract grade information
    const gradeMatch = filename.match(/grade?\s*(\d+|1[0-2])/i) || content.match(/grade?\s*(\d+|1[0-2])/i);
    if (gradeMatch && !metadata.grade) {
      metadata.grade = `Grade ${gradeMatch[1]}`;
    }

    // Extract subject information
    const subjects = [
      'mathematics', 'math', 'english', 'afrikaans', 'zulu', 'xhosa', 'sotho',
      'physics', 'chemistry', 'biology', 'life sciences', 'natural sciences',
      'history', 'geography', 'economics', 'accounting', 'business studies',
      'computer science', 'information technology', 'art', 'music'
    ];

    for (const subject of subjects) {
      if ((filename.toLowerCase().includes(subject) || content.toLowerCase().includes(subject)) && !metadata.subject) {
        metadata.subject = subject.charAt(0).toUpperCase() + subject.slice(1);
        break;
      }
    }

    // Extract document type
    if (filename.toLowerCase().includes('memo') || content.toLowerCase().includes('memorandum')) {
      metadata.documentType = 'memo';
    } else if (filename.toLowerCase().includes('exam') || filename.toLowerCase().includes('test')) {
      metadata.documentType = 'exam_paper';
    } else if (filename.toLowerCase().includes('syllabus')) {
      metadata.documentType = 'syllabus';
    } else if (filename.toLowerCase().includes('worksheet') || filename.toLowerCase().includes('activity')) {
      metadata.documentType = 'worksheet';
    }

    // Extract language
    const languages = ['english', 'afrikaans', 'zulu', 'xhosa', 'sotho', 'tswana', 'venda', 'tsonga', 'ndebele', 'swati', 'french', 'spanish'];
    for (const lang of languages) {
      if (filename.toLowerCase().includes(lang) || content.toLowerCase().includes(lang)) {
        metadata.language = lang.charAt(0).toUpperCase() + lang.slice(1);
        break;
      }
    }

    return metadata;
  }

  private categorizeContent(filename: string, content: string, metadata: FileMetadata): ContentCategory {
    const lower = filename.toLowerCase() + ' ' + content.toLowerCase();

    if (lower.includes('caps') || lower.includes('curriculum assessment policy')) {
      return 'dbe_caps';
    } else if (lower.includes('provincial') || lower.includes('department of education')) {
      return 'provincial_curriculum';
    } else if (lower.includes('past paper') || lower.includes('previous exam') || metadata.documentType === 'exam_paper') {
      return 'past_papers';
    } else if (lower.includes('textbook') || lower.includes('learner book')) {
      return 'textbooks';
    } else if (lower.includes('syllabus') || lower.includes('course outline')) {
      return 'syllabi';
    } else if (lower.includes('workbook') || lower.includes('worksheet') || lower.includes('activity book')) {
      return 'workbooks';
    } else if (lower.includes('specimen') || lower.includes('sample paper')) {
      return 'specimen_papers';
    } else if (lower.includes('transcript') || lower.includes('subtitle')) {
      return 'video_transcripts';
    } else if (lower.includes('oer') || lower.includes('open educational')) {
      return 'oer';
    } else if (metadata.language && !['english'].includes(metadata.language.toLowerCase())) {
      return 'local_language';
    }

    return 'textbooks'; // Default category
  }

  // File type checking methods
  private isFileTypeSupported(type: string): boolean {
    return Object.values(this.supportedTypes).some(types => types.includes(type));
  }

  private isTextFile(type: string): boolean {
    return type.startsWith('text/') || type === 'application/json';
  }

  private isImageFile(type: string): boolean {
    return this.supportedTypes.images.includes(type);
  }

  private isPDFFile(type: string): boolean {
    return type === 'application/pdf';
  }

  private isDocumentFile(type: string): boolean {
    return this.supportedTypes.documents.includes(type);
  }

  // Public methods for retrieving files
  getFile(id: string): UploadedFile | undefined {
    return this.uploadedFiles.get(id);
  }

  getAllFiles(): UploadedFile[] {
    return Array.from(this.uploadedFiles.values());
  }

  getFilesByCategory(category: ContentCategory): UploadedFile[] {
    return this.getAllFiles().filter(file => file.category === category);
  }

  getFilesByStatus(status: UploadedFile['status']): UploadedFile[] {
    return this.getAllFiles().filter(file => file.status === status);
  }

  searchFiles(query: string): UploadedFile[] {
    const lowerQuery = query.toLowerCase();
    return this.getAllFiles().filter(file => 
      file.name.toLowerCase().includes(lowerQuery) ||
      file.extractedText?.toLowerCase().includes(lowerQuery) ||
      file.metadata?.subject?.toLowerCase().includes(lowerQuery) ||
      file.metadata?.topic?.toLowerCase().includes(lowerQuery)
    );
  }

  deleteFile(id: string): boolean {
    return this.uploadedFiles.delete(id);
  }

  // Statistics
  getUploadStats(): {
    totalFiles: number;
    totalSize: number;
    byCategory: Record<ContentCategory, number>;
    byStatus: Record<UploadedFile['status'], number>;
  } {
    const files = this.getAllFiles();
    const stats = {
      totalFiles: files.length,
      totalSize: files.reduce((sum, file) => sum + file.size, 0),
      byCategory: {} as Record<ContentCategory, number>,
      byStatus: {} as Record<UploadedFile['status'], number>
    };

    // Initialize counters
    const categories: ContentCategory[] = ['dbe_caps', 'provincial_curriculum', 'past_papers', 'textbooks', 'syllabi', 'workbooks', 'specimen_papers', 'video_transcripts', 'oer', 'local_language'];
    const statuses: UploadedFile['status'][] = ['uploading', 'processing', 'completed', 'error'];

    categories.forEach(cat => stats.byCategory[cat] = 0);
    statuses.forEach(status => stats.byStatus[status] = 0);

    // Count files
    files.forEach(file => {
      if (file.category) {
        stats.byCategory[file.category]++;
      }
      stats.byStatus[file.status]++;
    });

    return stats;
  }
}

// Export singleton instance
export const contentProcessor = ContentProcessor.getInstance();

// Utility functions
export const ContentUtils = {
  formatFileSize(bytes: number): string {
    if (bytes === 0) return '0 Bytes';
    const k = 1024;
    const sizes = ['Bytes', 'KB', 'MB', 'GB'];
    const i = Math.floor(Math.log(bytes) / Math.log(k));
    return parseFloat((bytes / Math.pow(k, i)).toFixed(2)) + ' ' + sizes[i];
  },

  getFileIcon(type: string): string {
    if (type.includes('pdf')) return '📄';
    if (type.includes('word') || type.includes('document')) return '📝';
    if (type.includes('image')) return '🖼️';
    if (type.includes('video')) return '🎥';
    if (type.includes('text')) return '📃';
    if (type.includes('presentation')) return '📊';
    return '📁';
  },

  getCategoryDisplayName(category: ContentCategory): string {
    const names: Record<ContentCategory, string> = {
      dbe_caps: 'DBE CAPS Documents',
      provincial_curriculum: 'Provincial Curriculum',
      past_papers: 'Past Exam Papers',
      textbooks: 'Textbooks & Guides',
      syllabi: 'Course Syllabi',
      workbooks: 'Workbooks & Worksheets',
      specimen_papers: 'Specimen Papers',
      video_transcripts: 'Video Transcripts',
      oer: 'Open Educational Resources',
      local_language: 'Local Language Resources'
    };
    return names[category] || category;
  },

  validateFile(file: File): { valid: boolean; error?: string } {
    const maxSize = 50 * 1024 * 1024; // 50MB
    
    if (file.size > maxSize) {
      return { valid: false, error: 'File size exceeds 50MB limit' };
    }

    const processor = ContentProcessor.getInstance();
    if (!processor['isFileTypeSupported'](file.type)) {
      return { valid: false, error: `Unsupported file type: ${file.type}` };
    }

    return { valid: true };
  }
};