import { Component, OnInit } from '@angular/core';
import { ApiService } from '../../../core/services/api.service';
import { ToastService } from '../../../core/services/toast.service';
import { ConfirmService } from '../../../shared/services/confirm.service';
import { Department, Employee } from '../../../core/models/models';

@Component({
  selector: 'app-admin-departments',
  templateUrl: './departments.component.html'
})
export class AdminDepartmentsComponent implements OnInit {
  departments: Department[] = [];
  employees: Employee[] = [];
  loading = true;
  searchTerm = '';
  showCreateModal = false;
  showEditModal = false;
  submitting = false;

  formData: any = {
    name: '',
    code: '',
    description: '',
    managerId: null,
    budget: 500000,
    location: ''
  };
  editingDeptId: number | null = null;

  get managerOptions() {
    return [
      { label: 'Unassigned', value: null },
      ...this.employees.map(e => ({ label: `${e.fullName} (${e.position || 'Staff'})`, value: e.id, icon: 'bi-person-badge' }))
    ];
  }

  constructor(
    private api: ApiService, 
    private toast: ToastService,
    private confirmService: ConfirmService
  ) {}

  ngOnInit(): void {
    this.loadDepartments();
    this.loadEmployees();
  }

  loadDepartments(): void {
    this.loading = true;
    this.api.getDepartments(this.searchTerm).subscribe({
      next: (res) => {
        this.loading = false;
        if (res.success && res.data) {
          this.departments = res.data;
        }
      },
      error: () => this.loading = false
    });
  }

  loadEmployees(): void {
    this.api.getEmployees().subscribe({
      next: (res) => {
        if (res.success && res.data) {
          this.employees = res.data;
        }
      }
    });
  }

  openCreateModal(): void {
    this.formData = {
      name: '',
      code: '',
      description: '',
      managerId: null,
      budget: 500000,
      location: 'Floor 3, Bldg A'
    };
    this.showCreateModal = true;
  }

  openEditModal(d: Department): void {
    this.editingDeptId = d.id;
    this.formData = {
      name: d.name,
      code: d.code,
      description: d.description,
      managerId: d.managerId,
      budget: d.budget,
      location: d.location
    };
    this.showEditModal = true;
  }

  closeModals(): void {
    this.showCreateModal = false;
    this.showEditModal = false;
  }

  saveDepartment(): void {
    if (!this.formData.name || !this.formData.code) {
      this.toast.warning('Name and Department Code are required.');
      return;
    }

    this.submitting = true;
    this.api.createDepartment(this.formData).subscribe({
      next: (res) => {
        this.submitting = false;
        if (res.success) {
          this.toast.success('Department created.');
          this.closeModals();
          this.loadDepartments();
        }
      },
      error: (err) => {
        this.submitting = false;
        this.toast.error(err.error?.message || 'Failed to create department.');
      }
    });
  }

  updateDepartment(): void {
    if (!this.editingDeptId) return;
    this.submitting = true;
    this.api.updateDepartment(this.editingDeptId, this.formData).subscribe({
      next: (res) => {
        this.submitting = false;
        if (res.success) {
          this.toast.success('Department updated.');
          this.closeModals();
          this.loadDepartments();
        }
      },
      error: (err) => {
        this.submitting = false;
        this.toast.error(err.error?.message || 'Failed to update department.');
      }
    });
  }

  deleteDepartment(d: Department): void {
    this.confirmService.confirm({
      title: 'Delete Department',
      message: `Are you sure you want to delete department '${d.name}'?`,
      isDestructive: true,
      confirmText: 'Delete Department'
    }).then((confirmed) => {
      if (confirmed) {
        this.api.deleteDepartment(d.id).subscribe({
          next: (res) => {
            if (res.success) {
              this.toast.success('Department deleted.');
              this.loadDepartments();
            }
          },
          error: (err) => {
            this.toast.error(err.error?.message || 'Cannot delete department.');
          }
        });
      }
    });
  }
}
