import { Component, OnInit } from '@angular/core';
import { ApiService } from '../../../core/services/api.service';
import { ToastService } from '../../../core/services/toast.service';
import { DocumentItem } from '../../../core/models/models';

@Component({
  selector: 'app-employee-documents',
  templateUrl: './employee-documents.component.html'
})
export class EmployeeDocumentsComponent implements OnInit {
  documents: DocumentItem[] = [];
  loading = true;
  searchTerm = '';

  showUploadModal = false;
  submitting = false;

  selectedFile: File | null = null;
  selectedFileName: string = '';
  selectedFileSize: number = 0;

  formData: any = {
    title: '',
    fileName: '',
    fileType: 'PDF',
    fileSizeBytes: 1048576,
    category: 'Architecture',
    description: '',
    isPublic: true
  };

  categoryOptions = [
    { label: 'Architecture', value: 'Architecture', icon: 'bi-diagram-3' },
    { label: 'Roadmap', value: 'Roadmap', icon: 'bi-signpost-split' },
    { label: 'Report', value: 'Report', icon: 'bi-bar-chart' },
    { label: 'General', value: 'General', icon: 'bi-folder' }
  ];

  fileTypeOptions = [
    { label: 'PDF Document', value: 'PDF', icon: 'bi-file-pdf' },
    { label: 'Archive (ZIP)', value: 'ZIP', icon: 'bi-file-zip' },
    { label: 'Word (DOCX)', value: 'DOCX', icon: 'bi-file-word' },
    { label: 'Spreadsheet (XLSX)', value: 'XLSX', icon: 'bi-file-excel' }
  ];

  constructor(private api: ApiService, private toast: ToastService) {}

  ngOnInit(): void {
    this.loadDocuments();
  }

  loadDocuments(): void {
    this.loading = true;
    this.api.getDocuments({ search: this.searchTerm }).subscribe({
      next: (res) => {
        this.loading = false;
        if (res.success && res.data) {
          this.documents = res.data;
        }
      },
      error: () => this.loading = false
    });
  }

  openUploadModal(): void {
    this.selectedFile = null;
    this.selectedFileName = '';
    this.selectedFileSize = 0;
    this.formData = {
      title: '',
      fileName: '',
      fileType: 'PDF',
      fileSizeBytes: 1048576,
      category: 'General',
      description: '',
      isPublic: false
    };
    this.showUploadModal = true;
  }

  closeModal(): void {
    this.showUploadModal = false;
  }

  onFileSelected(event: any): void {
    const file: File = event.target.files[0];
    if (file) {
      this.selectedFile = file;
      this.selectedFileName = file.name;
      this.selectedFileSize = file.size;
      this.formData.fileName = file.name;
      this.formData.fileSizeBytes = file.size;
      const ext = file.name.split('.').pop()?.toUpperCase() || 'PDF';
      this.formData.fileType = ext;
      if (!this.formData.title) {
        this.formData.title = file.name.replace(/\.[^/.]+$/, "").replace(/_/g, " ");
      }
    }
  }

  saveDocument(): void {
    if (!this.formData.title || !this.selectedFile) {
      this.toast.warning('Please select a file and enter a title.');
      return;
    }

    const fd = new FormData();
    fd.append('file', this.selectedFile);
    fd.append('title', this.formData.title);
    if (this.formData.description) fd.append('description', this.formData.description);
    fd.append('category', this.formData.category || 'General');
    fd.append('isPublic', String(!!this.formData.isPublic));

    this.submitting = true;
    this.api.createDocument(fd).subscribe({
      next: (res) => {
        this.submitting = false;
        if (res.success) {
          this.toast.success('Document uploaded.');
          this.closeModal();
          this.loadDocuments();
        }
      },
      error: (err) => {
        this.submitting = false;
        this.toast.error(err.error?.message || 'Failed to upload document.');
      }
    });
  }

  downloadDocument(doc: DocumentItem): void {
    const targetName = doc.fileName || doc.title;
    this.toast.info(`Downloading '${targetName}'...`);
    this.api.downloadDocument(doc.id).subscribe({
      next: (blob) => {
        const url = window.URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = targetName;
        a.click();
        window.URL.revokeObjectURL(url);
      },
      error: () => {
        this.toast.error('Failed to download document.');
      }
    });
  }

  formatSize(bytes: number): string {
    if (!bytes) return '0 B';
    if (bytes < 1024) return bytes + ' B';
    if (bytes < 1048576) return (bytes / 1024).toFixed(1) + ' KB';
    return (bytes / 1048576).toFixed(1) + ' MB';
  }
}
