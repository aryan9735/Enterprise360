import { Component, OnInit } from '@angular/core';
import { ApiService } from '../../../core/services/api.service';
import { ToastService } from '../../../core/services/toast.service';
import { ConfirmService } from '../../../shared/services/confirm.service';
import { Project, Department, Employee } from '../../../core/models/models';

@Component({
  selector: 'app-admin-projects',
  templateUrl: './projects.component.html'
})
export class AdminProjectsComponent implements OnInit {
  projects: Project[] = [];
  departments: Department[] = [];
  employees: Employee[] = [];
  loading = true;
  searchTerm = '';
  selectedStatus: number | null = null;
  selectedDeptId: number | null = null;

  showCreateModal = false;
  showEditModal = false;
  submitting = false;

  formData: any = {
    name: '',
    code: '',
    description: '',
    departmentId: null,
    managerId: null,
    status: 2,
    priority: 2,
    startDate: new Date().toISOString().substring(0, 10),
    endDate: '',
    budget: 100000,
    progressPercentage: 10,
    memberEmployeeIds: []
  };
  editingProjectId: number | null = null;

  statusFilterOptions = [
    { label: 'All Statuses', value: null },
    { label: 'Planning', value: 1 },
    { label: 'Active', value: 2 },
    { label: 'On Hold', value: 3 },
    { label: 'Completed', value: 4 },
    { label: 'Cancelled', value: 5 }
  ];

  statusOptions = [
    { label: 'Planning', value: 1, icon: 'bi-calendar-event' },
    { label: 'Active', value: 2, icon: 'bi-play-circle-fill' },
    { label: 'On Hold', value: 3, icon: 'bi-pause-circle-fill' },
    { label: 'Completed', value: 4, icon: 'bi-check-circle-fill' },
    { label: 'Cancelled', value: 5, icon: 'bi-x-circle-fill' }
  ];

  priorityOptions = [
    { label: 'Low', value: 1, badge: 'Low' },
    { label: 'Medium', value: 2, badge: 'Medium' },
    { label: 'High', value: 3, badge: 'High' },
    { label: 'Urgent', value: 4, badge: 'Critical' }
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

  get managerFormOptions() {
    return [
      { label: 'No Manager Assigned', value: null },
      ...this.employees.map(e => ({ label: e.fullName, value: e.id, sublabel: e.position }))
    ];
  }

  constructor(
    private api: ApiService, 
    private toast: ToastService,
    private confirmService: ConfirmService
  ) {}

  ngOnInit(): void {
    this.loadProjects();
    this.loadDepartments();
    this.loadEmployees();
  }

  loadProjects(): void {
    this.loading = true;
    this.api.getProjects({
      search: this.searchTerm,
      status: this.selectedStatus || undefined,
      departmentId: this.selectedDeptId || undefined
    }).subscribe({
      next: (res) => {
        this.loading = false;
        if (res.success && res.data) {
          this.projects = res.data;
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

  loadEmployees(): void {
    this.api.getEmployees().subscribe(res => {
      if (res.success && res.data) this.employees = res.data;
    });
  }

  openCreateModal(): void {
    this.formData = {
      name: '',
      code: '',
      description: '',
      departmentId: this.departments[0]?.id || null,
      managerId: null,
      status: 2,
      priority: 2,
      startDate: new Date().toISOString().substring(0, 10),
      endDate: '',
      budget: 150000,
      progressPercentage: 15,
      memberEmployeeIds: []
    };
    this.showCreateModal = true;
  }

  openEditModal(p: Project): void {
    this.editingProjectId = p.id;
    this.formData = {
      name: p.name,
      code: p.code,
      description: p.description,
      departmentId: p.departmentId,
      managerId: p.managerId,
      status: p.status,
      priority: p.priority,
      startDate: p.startDate ? p.startDate.substring(0, 10) : '',
      endDate: p.endDate ? p.endDate.substring(0, 10) : '',
      budget: p.budget,
      progressPercentage: p.progressPercentage,
      memberEmployeeIds: p.members ? p.members.map(m => m.employeeId) : []
    };
    this.showEditModal = true;
  }

  toggleMember(empId: number): void {
    const idx = this.formData.memberEmployeeIds.indexOf(empId);
    if (idx > -1) {
      this.formData.memberEmployeeIds.splice(idx, 1);
    } else {
      this.formData.memberEmployeeIds.push(empId);
    }
  }

  isMemberSelected(empId: number): boolean {
    return this.formData.memberEmployeeIds?.includes(empId);
  }

  closeModals(): void {
    this.showCreateModal = false;
    this.showEditModal = false;
  }

  saveProject(): void {
    if (!this.formData.name || !this.formData.code) {
      this.toast.warning('Project Name and Code are required.');
      return;
    }

    this.submitting = true;
    this.api.createProject(this.formData).subscribe({
      next: (res) => {
        this.submitting = false;
        if (res.success) {
          this.toast.success('Project created successfully.');
          this.closeModals();
          this.loadProjects();
        }
      },
      error: (err) => {
        this.submitting = false;
        this.toast.error(err.error?.message || 'Failed to create project.');
      }
    });
  }

  updateProject(): void {
    if (!this.editingProjectId) return;
    this.submitting = true;
    this.api.updateProject(this.editingProjectId, this.formData).subscribe({
      next: (res) => {
        this.submitting = false;
        if (res.success) {
          this.toast.success('Project updated.');
          this.closeModals();
          this.loadProjects();
        }
      },
      error: (err) => {
        this.submitting = false;
        this.toast.error(err.error?.message || 'Failed to update project.');
      }
    });
  }

  deleteProject(p: Project): void {
    this.confirmService.confirm({
      title: 'Delete Project',
      message: `Are you sure you want to delete project '${p.name}'? All associated tasks will be affected.`,
      isDestructive: true,
      confirmText: 'Delete Project'
    }).then((confirmed) => {
      if (confirmed) {
        this.api.deleteProject(p.id).subscribe({
          next: (res) => {
            if (res.success) {
              this.toast.success('Project removed.');
              this.loadProjects();
            }
          }
        });
      }
    });
  }
}
