import { Component, OnInit } from '@angular/core';
import { ApiService } from '../../../core/services/api.service';
import { ToastService } from '../../../core/services/toast.service';
import { Project, Employee, Milestone } from '../../../core/models/models';

@Component({
  selector: 'app-manager-projects',
  templateUrl: './manager-projects.component.html'
})
export class ManagerProjectsComponent implements OnInit {
  projects: Project[] = [];
  teamMembers: Employee[] = [];
  loading = true;
  searchTerm = '';
  showCreateModal = false;
  showEditModal = false;
  showMilestonesModal = false;
  submitting = false;

  selectedProjectForMilestones: Project | null = null;
  milestones: Milestone[] = [];
  loadingMilestones = false;
  milestoneForm = {
    title: '',
    description: '',
    dueDate: new Date(Date.now() + 14 * 86400000).toISOString().substring(0, 10),
    status: 'Pending'
  };

  formData: any = {
    name: '',
    code: '',
    description: '',
    status: 2,
    priority: 2,
    startDate: new Date().toISOString().substring(0, 10),
    endDate: '',
    budget: 50000,
    progressPercentage: 10,
    memberEmployeeIds: []
  };
  editingProjectId: number | null = null;

  statusOptions = [
    { label: 'Planning', value: 1, icon: 'bi-calendar-range' },
    { label: 'Active', value: 2, icon: 'bi-play-circle-fill' },
    { label: 'On Hold', value: 3, icon: 'bi-pause-circle-fill' },
    { label: 'Completed', value: 4, icon: 'bi-check-circle-fill' }
  ];

  priorityOptions = [
    { label: 'Low', value: 1, badgeClass: 'bg-secondary' },
    { label: 'Medium', value: 2, badgeClass: 'bg-info text-dark' },
    { label: 'High', value: 3, badgeClass: 'bg-warning text-dark' },
    { label: 'Urgent', value: 4, badgeClass: 'bg-danger' }
  ];

  constructor(private api: ApiService, private toast: ToastService) {}

  ngOnInit(): void {
    this.loadProjects();
    this.loadTeam();
  }

  loadProjects(): void {
    this.loading = true;
    this.api.getProjects({ search: this.searchTerm }).subscribe({
      next: (res) => {
        this.loading = false;
        if (res.success && res.data) {
          this.projects = res.data;
        }
      },
      error: () => this.loading = false
    });
  }

  loadTeam(): void {
    this.api.getEmployees().subscribe(res => {
      if (res.success && res.data) this.teamMembers = res.data;
    });
  }

  openCreateModal(): void {
    this.formData = {
      name: '',
      code: '',
      description: '',
      status: 2,
      priority: 2,
      startDate: new Date().toISOString().substring(0, 10),
      endDate: '',
      budget: 80000,
      progressPercentage: 10,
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
    this.showMilestonesModal = false;
    this.selectedProjectForMilestones = null;
  }

  openMilestonesModal(p: Project): void {
    this.selectedProjectForMilestones = p;
    this.milestones = [];
    this.milestoneForm = {
      title: '',
      description: '',
      dueDate: new Date(Date.now() + 14 * 86400000).toISOString().substring(0, 10),
      status: 'Pending'
    };
    this.showMilestonesModal = true;
    this.loadingMilestones = true;
    this.api.getProjectMilestones(p.id).subscribe({
      next: (res) => {
        this.loadingMilestones = false;
        if (res.success && res.data) {
          this.milestones = res.data;
        }
      },
      error: () => this.loadingMilestones = false
    });
  }

  addMilestone(): void {
    if (!this.selectedProjectForMilestones || !this.milestoneForm.title.trim()) {
      this.toast.warning('Milestone title is required.');
      return;
    }
    this.submitting = true;
    this.api.createMilestone(this.selectedProjectForMilestones.id, {
      title: this.milestoneForm.title.trim(),
      description: this.milestoneForm.description,
      dueDate: this.milestoneForm.dueDate,
      status: this.milestoneForm.status
    }).subscribe({
      next: (res) => {
        this.submitting = false;
        if (res.success && res.data) {
          this.milestones.push(res.data);
          this.milestoneForm.title = '';
          this.milestoneForm.description = '';
          this.toast.success('Milestone added.');
        }
      },
      error: () => {
        this.submitting = false;
        this.toast.error('Failed to add milestone.');
      }
    });
  }

  cycleMilestoneStatus(m: Milestone): void {
    if (!this.selectedProjectForMilestones) return;
    const nextStatus = m.status === 'Pending' ? 'InProgress' : m.status === 'InProgress' ? 'Completed' : 'Pending';
    this.api.updateMilestone(this.selectedProjectForMilestones.id, m.id, {
      title: m.title,
      description: m.description,
      dueDate: m.dueDate,
      status: nextStatus
    }).subscribe({
      next: (res) => {
        if (res.success && res.data) {
          m.status = res.data.status;
          this.toast.success(`Milestone marked as ${nextStatus}`);
        }
      }
    });
  }

  deleteMilestone(m: Milestone): void {
    if (!this.selectedProjectForMilestones) return;
    this.api.deleteMilestone(this.selectedProjectForMilestones.id, m.id).subscribe({
      next: (res) => {
        if (res.success) {
          this.milestones = this.milestones.filter(x => x.id !== m.id);
          this.toast.success('Milestone deleted.');
        }
      }
    });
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
          this.toast.success('Project deliverable created.');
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
          this.toast.success('Project status updated.');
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
}
