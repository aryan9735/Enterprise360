import { Component, OnInit } from '@angular/core';
import { ApiService } from '../../../core/services/api.service';
import { ToastService } from '../../../core/services/toast.service';
import { ConfirmService } from '../../../shared/services/confirm.service';
import { DocumentItem, Department, Project } from '../../../core/models/models';

@Component({
  selector: 'app-admin-documents',
  templateUrl: './documents.component.html'
})
export class AdminDocumentsComponent implements OnInit {
  documents: DocumentItem[] = [];
  departments: Department[] = [];
  projects: Project[] = [];
  loading = true;
  searchTerm = '';
  selectedCategory = '';

  showUploadModal = false;
  showVersionModal = false;
  submitting = false;
  uploadingVersion = false;

  selectedFile: File | null = null;
  selectedFileName: string = '';
  selectedFileSize: number = 0;

  selectedDocForVersions: DocumentItem | null = null;
  versionFile: File | null = null;
  versionSummary: string = '';

  formData: any = {
    title: '',
    description: '',
    fileName: '',
    fileType: 'PDF',
    fileSizeBytes: 2048000,
    category: 'Policy',
    departmentId: null,
    projectId: null,
    isPublic: true
  };

  categoryFilterOptions = [
    { label: 'All Categories', value: '' },
    { label: 'Policy', value: 'Policy', icon: 'bi-shield-check' },
    { label: 'Architecture', value: 'Architecture', icon: 'bi-diagram-3' },
    { label: 'Roadmap', value: 'Roadmap', icon: 'bi-signpost-split' },
    { label: 'Report', value: 'Report', icon: 'bi-bar-chart' },
    { label: 'General', value: 'General', icon: 'bi-folder' }
  ];

  categoryOptions = [
    { label: 'Policy', value: 'Policy', icon: 'bi-shield-check' },
    { label: 'Architecture', value: 'Architecture', icon: 'bi-diagram-3' },
    { label: 'Roadmap', value: 'Roadmap', icon: 'bi-signpost-split' },
    { label: 'Report', value: 'Report', icon: 'bi-bar-chart' },
    { label: 'General', value: 'General', icon: 'bi-folder' }
  ];

  fileTypeOptions = [
    { label: 'PDF Document', value: 'PDF', icon: 'bi-file-pdf' },
    { label: 'Archive (ZIP)', value: 'ZIP', icon: 'bi-file-zip' },
    { label: 'Word Document', value: 'DOCX', icon: 'bi-file-word' },
    { label: 'Spreadsheet', value: 'XLSX', icon: 'bi-file-excel' }
  ];

  get deptOptions() {
    return [
      { label: 'Organization Wide', value: null },
      ...this.departments.map(d => ({ label: d.name, value: d.id }))
    ];
  }

  get projectOptions() {
    return [
      { label: 'None', value: null },
      ...this.projects.map(p => ({ label: p.name, value: p.id }))
    ];
  }

  constructor(
    private api: ApiService, 
    private toast: ToastService,
    private confirmService: ConfirmService
  ) {}

  ngOnInit(): void {
    this.loadDocuments();
    this.loadDepartments();
    this.loadProjects();
  }

  loadDocuments(): void {
    this.loading = true;
    this.api.getDocuments({ search: this.searchTerm, category: this.selectedCategory }).subscribe({
      next: (res) => {
        this.loading = false;
        if (res.success && res.data) {
          this.documents = res.data;
        }
      },
      error: () => this.loading = false
    });
  }

  loadDepartments(): void {
    this.api.getDepartments().subscribe(res => {
      if (res.success && res.data) this.departments = res.data;
    });
  }

  loadProjects(): void {
    this.api.getProjects().subscribe(res => {
      if (res.success && res.data) this.projects = res.data;
    });
  }

  openUploadModal(): void {
    this.selectedFile = null;
    this.selectedFileName = '';
    this.selectedFileSize = 0;
    this.formData = {
      title: '',
      description: '',
      fileName: '',
      fileType: 'PDF',
      fileSizeBytes: 2048000,
      category: 'Architecture',
      departmentId: this.departments[0]?.id || null,
      projectId: this.projects[0]?.id || null,
      isPublic: true
    };
    this.showUploadModal = true;
  }

  closeModal(): void {
    this.showUploadModal = false;
    this.showVersionModal = false;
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
      this.toast.warning('Please select a file from your computer and enter a document title.');
      return;
    }

    const fd = new FormData();
    fd.append('file', this.selectedFile);
    fd.append('title', this.formData.title);
    if (this.formData.description) fd.append('description', this.formData.description);
    fd.append('category', this.formData.category || 'General');
    if (this.formData.departmentId) fd.append('departmentId', this.formData.departmentId.toString());
    if (this.formData.projectId) fd.append('projectId', this.formData.projectId.toString());
    fd.append('isPublic', String(!!this.formData.isPublic));

    this.submitting = true;
    this.api.createDocument(fd).subscribe({
      next: (res) => {
        this.submitting = false;
        if (res.success) {
          this.toast.success('Document uploaded to Enterprise Vault.');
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

  downloadDocument(doc: DocumentItem, versionId?: number, fileNameOverride?: string): void {
    const targetName = fileNameOverride || doc.fileName || `${doc.title}`;
    this.toast.info(`Downloading '${targetName}'...`);
    this.api.downloadDocument(doc.id, versionId).subscribe({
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

  openVersionsModal(doc: DocumentItem): void {
    this.selectedDocForVersions = doc;
    this.versionFile = null;
    this.versionSummary = '';
    this.showVersionModal = true;
  }

  onVersionFileSelected(event: any): void {
    const file: File = event.target.files[0];
    if (file) {
      this.versionFile = file;
    }
  }

  uploadNewVersion(): void {
    if (!this.selectedDocForVersions || !this.versionFile) {
      this.toast.warning('Please select a file for the new version.');
      return;
    }

    const fd = new FormData();
    fd.append('file', this.versionFile);
    if (this.versionSummary) fd.append('changeSummary', this.versionSummary);

    this.uploadingVersion = true;
    this.api.uploadDocumentVersion(this.selectedDocForVersions.id, fd).subscribe({
      next: (res) => {
        this.uploadingVersion = false;
        if (res.success) {
          this.toast.success(`Uploaded version ${res.data?.versionNumber || ''} successfully.`);
          this.versionFile = null;
          this.versionSummary = '';
          this.closeModal();
          this.loadDocuments();
        }
      },
      error: (err) => {
        this.uploadingVersion = false;
        this.toast.error(err.error?.message || 'Failed to upload new version.');
      }
    });
  }

  deleteDocument(d: DocumentItem): void {
    this.confirmService.confirm({
      title: 'Delete Document',
      message: `Are you sure you want to delete document '${d.title}'?`,
      isDestructive: true,
      confirmText: 'Delete Document'
    }).then((confirmed) => {
      if (confirmed) {
        this.api.deleteDocument(d.id).subscribe({
          next: (res) => {
            if (res.success) {
              this.toast.success('Document removed.');
              this.loadDocuments();
            }
          }
        });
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
