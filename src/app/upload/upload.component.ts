import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';

interface FileMetadata {
  name: string;
  size: string;
  records: number;
  columns: number;
  passRate: string;
  dateRange: string;
  downloadUrl?: string;
}

interface UploadResponse {
  success: boolean;
  metadata: FileMetadata;
  message?: string;
  error?: string;
}

@Component({
  selector: 'app-upload',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './upload.component.html',
  styleUrls: ['./upload.component.scss']
})
export class UploadComponent {
  currentStep = signal(1);
  totalSteps = 4;
  
  // File upload state
  selectedFile = signal<File | null>(null);
  isFileUploaded = signal(false);
  isUploading = signal(false);
  uploadError = signal<string | null>(null);
  
  // Parsed file data
  uploadedFile = signal<FileMetadata>({
    name: '',
    size: '',
    records: 0,
    columns: 0,
    passRate: '0%',
    dateRange: ''
  });

  constructor(private http: HttpClient, private router: Router) {}

  getSteps() {
    return [
      { number: 1, title: 'Upload Dataset', active: this.currentStep() === 1 },
      { number: 2, title: 'Date Ranges', active: this.currentStep() === 2 },
      { number: 3, title: 'Model Training', active: this.currentStep() === 3 },
      { number: 4, title: 'Simulation', active: this.currentStep() === 4 }
    ];
  }

  onFileSelected(event: any) {
    const file = event.target.files[0];
    if (file) {
      this.validateAndUploadFile(file);
    }
  }

  onDragOver(event: DragEvent) {
    event.preventDefault();
    event.stopPropagation();
  }

  onDragLeave(event: DragEvent) {
    event.preventDefault();
    event.stopPropagation();
  }

  onDrop(event: DragEvent) {
    event.preventDefault();
    event.stopPropagation();
    
    const files = event.dataTransfer?.files;
    if (files && files.length > 0) {
      const file = files[0];
      this.validateAndUploadFile(file);
    }
  }

  validateAndUploadFile(file: File) {
    // Reset states
    this.uploadError.set(null);
    this.isUploading.set(true);
    
    // Validate file type
    if (!this.isValidCSVFile(file)) {
      this.uploadError.set('Please select a valid CSV file.');
      this.isUploading.set(false);
      return;
    }

    this.selectedFile.set(file);
    this.uploadFileToBackend(file);
  }

  isValidCSVFile(file: File): boolean {
    const validTypes = ['text/csv', 'application/csv', 'text/comma-separated-values'];
    const validExtensions = ['.csv'];
    
    // Check MIME type
    if (validTypes.includes(file.type)) {
      return true;
    }
    
    // Check file extension
    const fileName = file.name.toLowerCase();
    return validExtensions.some(ext => fileName.endsWith(ext));
  }

  uploadFileToBackend(file: File) {
    const formData = new FormData();
    formData.append('file', file);

    // Use the ASP.NET Core API endpoint
    this.http.post<UploadResponse>('http://localhost:5000/api/upload/dataset', formData)
      .subscribe({
        next: (response) => {
          if (response.success) {
            this.uploadedFile.set(response.metadata);
            this.isFileUploaded.set(true);
            this.uploadError.set(null);
          } else {
            this.uploadError.set(response.error || 'Failed to process file');
          }
          this.isUploading.set(false);
        },
        error: (error) => {
          console.error('Upload error:', error);
          this.uploadError.set('Failed to upload file. Please ensure the API server is running on http://localhost:5000');
          this.isUploading.set(false);
        }
      });
  }

  downloadOriginalFile() {
    if (this.uploadedFile().downloadUrl) {
      window.open(`http://localhost:5000${this.uploadedFile().downloadUrl}`, '_blank');
    } else {
      console.log('Download functionality would be implemented in production');
    }
  }

  nextStep() {
    if (this.currentStep() < this.totalSteps && this.isFileUploaded()) {
      // Store uploaded file data for next steps
      localStorage.setItem('uploadedFile', JSON.stringify(this.uploadedFile()));
      this.router.navigate(['/date-ranges']);
    }
  }
}
