import { Component, OnInit } from '@angular/core';
import { ApiService } from '../../../core/services/api.service';
import { ToastService } from '../../../core/services/toast.service';
import { NotificationItem, Department } from '../../../core/models/models';

@Component({
  selector: 'app-admin-notifications',
  templateUrl: './notifications.component.html'
})
export class AdminNotificationsComponent implements OnInit {
  notifications: NotificationItem[] = [];
  filteredNotifications: NotificationItem[] = [];
  departments: Department[] = [];
  loading = true;
  showBroadcastModal = false;
  submitting = false;

  // Search & Filters
  searchQuery = '';
  selectedTypeFilter: number | null = null;

  formData: any = {
    title: '',
    message: '',
    type: 1,
    targetRole: '',
    targetDepartmentId: null,
    linkUrl: ''
  };

  typeOptions = [
    { label: 'Information', value: 1, icon: 'bi-info-circle-fill' },
    { label: 'Success Notice', value: 2, icon: 'bi-check-circle-fill' },
    { label: 'Warning', value: 3, icon: 'bi-exclamation-triangle-fill' },
    { label: 'Urgent Alert', value: 4, icon: 'bi-exclamation-octagon-fill' }
  ];

  targetRoleOptions = [
    { label: 'All Active Users (Organization-wide)', value: '' },
    { label: 'Administrators Only', value: 'Admin', icon: 'bi-shield-lock-fill' },
    { label: 'Managers & Department Heads', value: 'Manager', icon: 'bi-person-badge-fill' },
    { label: 'Individual Contributors', value: 'Employee', icon: 'bi-person-fill' }
  ];

  constructor(private api: ApiService, private toast: ToastService) {}

  ngOnInit(): void {
    this.loadNotifications();
    this.loadDepartments();
  }

  loadNotifications(): void {
    this.loading = true;
    // Pass all: true to fetch all corporate broadcast notices across the system
    this.api.getNotifications(undefined, true).subscribe({
      next: (res) => {
        this.loading = false;
        if (res.success && res.data) {
          this.notifications = res.data;
          this.applyFilters();
        }
      },
      error: (err) => {
        this.loading = false;
        this.toast.error(err.error?.message || 'Failed to load broadcasts.');
      }
    });
  }

  loadDepartments(): void {
    this.api.getDepartments().subscribe(res => {
      if (res.success && res.data) this.departments = res.data;
    });
  }

  applyFilters(): void {
    let list = [...this.notifications];
    if (this.selectedTypeFilter !== null) {
      list = list.filter(n => n.type === this.selectedTypeFilter);
    }
    if (this.searchQuery.trim()) {
      const q = this.searchQuery.toLowerCase().trim();
      list = list.filter(n =>
        n.title?.toLowerCase().includes(q) ||
        n.message?.toLowerCase().includes(q) ||
        n.recipientName?.toLowerCase().includes(q) ||
        n.recipientRole?.toLowerCase().includes(q)
      );
    }
    this.filteredNotifications = list;
  }

  setTypeFilter(type: number | null): void {
    this.selectedTypeFilter = type;
    this.applyFilters();
  }

  openBroadcastModal(): void {
    this.formData = {
      title: '',
      message: '',
      type: 1,
      targetRole: '',
      targetDepartmentId: null,
      linkUrl: ''
    };
    this.showBroadcastModal = true;
  }

  closeModal(): void {
    this.showBroadcastModal = false;
  }

  broadcastNotification(): void {
    if (!this.formData.title?.trim() || !this.formData.message?.trim()) {
      this.toast.warning('Title and message are required.');
      return;
    }

    this.submitting = true;
    this.api.broadcastNotification(this.formData).subscribe({
      next: (res) => {
        this.submitting = false;
        if (res.success) {
          this.toast.success(res.message || 'Corporate broadcast successfully dispatched.');
          this.closeModal();
          this.loadNotifications();
        }
      },
      error: (err) => {
        this.submitting = false;
        this.toast.error(err.error?.message || 'Failed to dispatch broadcast.');
      }
    });
  }

  deleteNotification(item: NotificationItem): void {
    if (!confirm(`Are you sure you want to delete this broadcast notification?`)) {
      return;
    }

    this.api.deleteNotification(item.id).subscribe({
      next: (res) => {
        if (res.success) {
          this.toast.success('Notification removed.');
          this.notifications = this.notifications.filter(n => n.id !== item.id);
          this.applyFilters();
        }
      },
      error: (err) => {
        this.toast.error(err.error?.message || 'Failed to delete notification.');
      }
    });
  }
}
