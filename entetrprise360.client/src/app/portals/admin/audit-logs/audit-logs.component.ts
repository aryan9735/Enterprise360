import { Component, OnInit } from '@angular/core';
import { ApiService } from '../../../core/services/api.service';
import { AuditLogItem, PagedResult } from '../../../core/models/models';

@Component({
  selector: 'app-admin-audit-logs',
  templateUrl: './audit-logs.component.html'
})
export class AdminAuditLogsComponent implements OnInit {
  logs: AuditLogItem[] = [];
  pagedResult: PagedResult<AuditLogItem> | null = null;
  loading = true;
  searchTerm = '';
  selectedAction = '';
  currentPage = 1;
  pageSize = 15;

  actionOptions = [
    { label: 'All Actions', value: '' },
    { label: 'LOGIN_SUCCESS', value: 'LOGIN_SUCCESS', icon: 'bi-box-arrow-in-right' },
    { label: 'LOGIN_FAILED', value: 'LOGIN_FAILED', icon: 'bi-shield-x' },
    { label: 'LOGOUT', value: 'LOGOUT', icon: 'bi-box-arrow-right' },
    { label: 'CREATE_USER', value: 'CREATE_USER', icon: 'bi-person-plus' },
    { label: 'UPDATE_USER', value: 'UPDATE_USER', icon: 'bi-person-gear' },
    { label: 'CREATE_EMPLOYEE', value: 'CREATE_EMPLOYEE', icon: 'bi-person-badge' },
    { label: 'CREATE_PROJECT', value: 'CREATE_PROJECT', icon: 'bi-folder-plus' },
    { label: 'CREATE_TASK', value: 'CREATE_TASK', icon: 'bi-check2-square' }
  ];

  constructor(private api: ApiService) {}

  ngOnInit(): void {
    this.loadLogs();
  }

  loadLogs(page: number = 1): void {
    this.currentPage = page;
    this.loading = true;
    this.api.getAuditLogs({
      search: this.searchTerm,
      action: this.selectedAction,
      page: this.currentPage,
      pageSize: this.pageSize
    }).subscribe({
      next: (res) => {
        this.loading = false;
        if (res.success && res.data) {
          this.pagedResult = res.data;
          this.logs = res.data.items;
        }
      },
      error: () => this.loading = false
    });
  }

  onSearch(): void {
    this.loadLogs(1);
  }
}
