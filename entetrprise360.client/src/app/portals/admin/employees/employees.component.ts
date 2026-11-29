import { Component, OnInit } from '@angular/core';
import { ApiService } from '../../../core/services/api.service';
import { ToastService } from '../../../core/services/toast.service';
import { ConfirmService } from '../../../shared/services/confirm.service';
import { Employee, Department } from '../../../core/models/models';

@Component({
  selector: 'app-admin-employees',
  templateUrl: './employees.component.html'
})
export class AdminEmployeesComponent implements OnInit {
  employees: Employee[] = [];
  departments: Department[] = [];
  loading = true;
  searchTerm = '';
  selectedDeptId: number | null = null;
  selectedStatus: number | null = null;

  showCreateModal = false;
  showEditModal = false;
  submitting = false;

  formData: any = {
    firstName: '',
    lastName: '',
    email: '',
    phone: '',
    departmentId: null,
    position: '',
    salary: 85000,
    status: 1,
    managerId: null,
    location: '',
    skills: '',
    bio: ''
  };
  editingEmployeeId: number | null = null;

  statusFilterOptions = [
    { label: 'All Statuses', value: null },
    { label: 'Active', value: 1 },
    { label: 'On Leave', value: 2 },
    { label: 'Terminated', value: 3 },
    { label: 'Suspended', value: 4 }
  ];

  statusOptions = [
    { label: 'Active', value: 1, icon: 'bi-check-circle-fill' },
    { label: 'On Leave', value: 2, icon: 'bi-cup-hot-fill' },
    { label: 'Terminated', value: 3, icon: 'bi-x-circle-fill' },
    { label: 'Suspended', value: 4, icon: 'bi-slash-circle-fill' }
  ];

  get deptFilterOptions() {
    return [
      { label: 'All Departments', value: null },
      ...this.departments.map(d => ({ label: d.name, value: d.id }))
    ];
  }

  get deptFormOptions() {
    return this.departments.map(d => ({ label: d.name, value: d.id, sublabel: `Code: ${d.code}` }));
  }

  constructor(
    private api: ApiService, 
    private toast: ToastService,
    private confirmService: ConfirmService
  ) {}

  ngOnInit(): void {
    this.loadEmployees();
    this.loadDepartments();
  }

  loadEmployees(): void {
    this.loading = true;
    this.api.getEmployees({
      search: this.searchTerm,
      departmentId: this.selectedDeptId || undefined,
      status: this.selectedStatus || undefined
    }).subscribe({
      next: (res) => {
        this.loading = false;
        if (res.success && res.data) {
          this.employees = res.data;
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
      firstName: '',
      lastName: '',
      email: '',
      phone: '',
      departmentId: this.departments[0]?.id || null,
      position: '',
      salary: 90000,
      status: 1,
      managerId: null,
      location: 'New York HQ',
      skills: 'JavaScript, C#, SQL',
      bio: ''
    };
    this.showCreateModal = true;
  }

  openEditModal(e: Employee): void {
    this.editingEmployeeId = e.id;
    this.formData = {
      firstName: e.firstName,
      lastName: e.lastName,
      email: e.email,
      phone: e.phone,
      departmentId: e.departmentId,
      position: e.position,
      salary: e.salary,
      status: e.status,
      managerId: e.managerId,
      location: e.location,
      skills: e.skills,
      bio: e.bio
    };
    this.showEditModal = true;
  }

  closeModals(): void {
    this.showCreateModal = false;
    this.showEditModal = false;
  }

  createEmployee(): void {
    if (!this.formData.firstName || !this.formData.lastName || !this.formData.email || !this.formData.position) {
      this.toast.warning('Please fill in all required fields.');
      return;
    }

    this.submitting = true;
    this.api.createEmployee(this.formData).subscribe({
      next: (res) => {
        this.submitting = false;
        if (res.success) {
          this.toast.success('Employee created successfully.');
          this.closeModals();
          this.loadEmployees();
        }
      },
      error: (err) => {
        this.submitting = false;
        this.toast.error(err.error?.message || 'Failed to create employee.');
      }
    });
  }

  updateEmployee(): void {
    if (!this.editingEmployeeId) return;
    this.submitting = true;
    this.api.updateEmployee(this.editingEmployeeId, this.formData).subscribe({
      next: (res) => {
        this.submitting = false;
        if (res.success) {
          this.toast.success('Employee details updated.');
          this.closeModals();
          this.loadEmployees();
        }
      },
      error: (err) => {
        this.submitting = false;
        this.toast.error(err.error?.message || 'Failed to update employee.');
      }
    });
  }

  deleteEmployee(e: Employee): void {
    this.confirmService.confirm({
      title: 'Delete Employee Record',
      message: `Are you sure you want to delete employee record for ${e.fullName}?`,
      isDestructive: true,
      confirmText: 'Delete Employee'
    }).then((confirmed) => {
      if (confirmed) {
        this.api.deleteEmployee(e.id).subscribe({
          next: (res) => {
            if (res.success) {
              this.toast.success('Employee removed successfully.');
              this.loadEmployees();
            }
          }
        });
      }
    });
  }
}
