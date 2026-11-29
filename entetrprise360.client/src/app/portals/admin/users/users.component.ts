import { Component, OnInit } from '@angular/core';
import { ApiService } from '../../../core/services/api.service';
import { ToastService } from '../../../core/services/toast.service';
import { ConfirmService } from '../../../shared/services/confirm.service';
import { UserProfile, Department } from '../../../core/models/models';

@Component({
  selector: 'app-admin-users',
  templateUrl: './users.component.html'
})
export class AdminUsersComponent implements OnInit {
  users: UserProfile[] = [];
  departments: Department[] = [];
  loading = true;
  searchTerm = '';
  selectedRole = '';
  showCreateModal = false;
  showEditModal = false;
  submitting = false;

  formData: any = {
    email: '',
    password: '',
    firstName: '',
    lastName: '',
    role: 'Employee',
    departmentId: null,
    position: '',
    isActive: true
  };
  editingUserId: number | null = null;

  roleFilterOptions = [
    { label: 'All Roles', value: '' },
    { label: 'Admin', value: 'Admin' },
    { label: 'Manager', value: 'Manager' },
    { label: 'Employee', value: 'Employee' }
  ];

  roleOptions = [
    { label: 'Employee', value: 'Employee', sublabel: 'Standard user workspace' },
    { label: 'Manager', value: 'Manager', sublabel: 'Team & department management' },
    { label: 'Admin', value: 'Admin', sublabel: 'Full system administration' }
  ];

  get departmentOptions() {
    return [
      { label: 'None / Organization-Wide', value: null },
      ...this.departments.map(d => ({
        label: d.name,
        value: d.id,
        sublabel: `Code: ${d.code}`
      }))
    ];
  }

  constructor(
    private api: ApiService, 
    private toast: ToastService,
    private confirmService: ConfirmService
  ) {}

  ngOnInit(): void {
    this.loadUsers();
    this.loadDepartments();
  }

  loadUsers(): void {
    this.loading = true;
    this.api.getUsers({ search: this.searchTerm, role: this.selectedRole }).subscribe({
      next: (res) => {
        this.loading = false;
        if (res.success && res.data) {
          this.users = res.data;
        }
      },
      error: () => this.loading = false
    });
  }

  loadDepartments(): void {
    this.api.getDepartments().subscribe({
      next: (res) => {
        if (res.success && res.data) {
          this.departments = res.data;
        }
      }
    });
  }

  openCreateModal(): void {
    this.formData = {
      email: '',
      password: '',
      firstName: '',
      lastName: '',
      role: 'Employee',
      departmentId: this.departments.length ? this.departments[0].id : null,
      position: '',
      phone: '',
      salary: 80000,
      isActive: true
    };
    this.showCreateModal = true;
  }

  openEditModal(u: UserProfile): void {
    this.editingUserId = u.id;
    this.formData = {
      firstName: u.firstName,
      lastName: u.lastName,
      role: u.role,
      departmentId: u.departmentId,
      position: u.position,
      isActive: true
    };
    this.showEditModal = true;
  }

  closeModals(): void {
    this.showCreateModal = false;
    this.showEditModal = false;
  }

  saveUser(): void {
    if (!this.formData.firstName || !this.formData.lastName || !this.formData.email || !this.formData.password) {
      this.toast.warning('Please fill in all required fields.');
      return;
    }

    this.submitting = true;
    this.api.createUser(this.formData).subscribe({
      next: (res) => {
        this.submitting = false;
        if (res.success) {
          this.toast.success('User account created successfully.');
          this.closeModals();
          this.loadUsers();
        }
      },
      error: (err) => {
        this.submitting = false;
        this.toast.error(err.error?.message || 'Failed to create user account.');
      }
    });
  }

  updateUser(): void {
    if (!this.editingUserId) return;
    this.submitting = true;
    this.api.updateUser(this.editingUserId, this.formData).subscribe({
      next: (res) => {
        this.submitting = false;
        if (res.success) {
          this.toast.success('User account updated successfully.');
          this.closeModals();
          this.loadUsers();
        }
      },
      error: (err) => {
        this.submitting = false;
        this.toast.error(err.error?.message || 'Failed to update user.');
      }
    });
  }

  deleteUser(u: UserProfile): void {
    this.confirmService.confirm({
      title: 'Delete User Account',
      message: `Are you sure you want to permanently delete user ${u.email}? This action cannot be undone.`,
      isDestructive: true,
      confirmText: 'Delete User'
    }).then((confirmed) => {
      if (confirmed) {
        this.api.deleteUser(u.id).subscribe({
          next: (res) => {
            if (res.success) {
              this.toast.success('User deleted successfully.');
              this.loadUsers();
            }
          }
        });
      }
    });
  }
}

