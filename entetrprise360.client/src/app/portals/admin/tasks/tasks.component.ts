import { Component, OnInit } from '@angular/core';
import { CdkDragDrop, moveItemInArray, transferArrayItem } from '@angular/cdk/drag-drop';
import { ApiService } from '../../../core/services/api.service';
import { ToastService } from '../../../core/services/toast.service';
import { ConfirmService } from '../../../shared/services/confirm.service';
import { TaskItem, Project, Employee } from '../../../core/models/models';

@Component({
  selector: 'app-admin-tasks',
  templateUrl: './tasks.component.html'
})
export class AdminTasksComponent implements OnInit {
  tasks: TaskItem[] = [];
  todoTasks: TaskItem[] = [];
  inProgressTasks: TaskItem[] = [];
  reviewTasks: TaskItem[] = [];
  completedTasks: TaskItem[] = [];
  viewMode: 'kanban' | 'table' = 'kanban';

  projects: Project[] = [];
  employees: Employee[] = [];
  loading = true;
  searchTerm = '';
  selectedProjectId: number | null = null;
  selectedAssigneeId: number | null = null;
  selectedStatus: number | null = null;
  selectedPriority: number | null = null;

  showCreateModal = false;
  showEditModal = false;
  submitting = false;

  formData: any = {
    title: '',
    description: '',
    projectId: null,
    assigneeId: null,
    status: 1,
    priority: 2,
    dueDate: '',
    estimatedHours: 8,
    notes: ''
  };
  editingTaskId: number | null = null;

  statusFilterOptions = [
    { label: 'All Statuses', value: null },
    { label: 'To Do', value: 1 },
    { label: 'In Progress', value: 2 },
    { label: 'Under Review', value: 3 },
    { label: 'Completed', value: 4 },
    { label: 'Blocked', value: 5 }
  ];

  statusOptions = [
    { label: 'To Do', value: 1, icon: 'bi-circle' },
    { label: 'In Progress', value: 2, icon: 'bi-arrow-repeat' },
    { label: 'Under Review', value: 3, icon: 'bi-eye' },
    { label: 'Completed', value: 4, icon: 'bi-check-circle-fill' },
    { label: 'Blocked', value: 5, icon: 'bi-slash-circle' }
  ];

  priorityOptions = [
    { label: 'Low', value: 1, badge: 'Low' },
    { label: 'Medium', value: 2, badge: 'Normal' },
    { label: 'High', value: 3, badge: 'High' },
    { label: 'Urgent / Critical', value: 4, badge: 'Urgent' }
  ];

  get projectFilterOptions() {
    return [
      { label: 'All Projects', value: null },
      ...this.projects.map(p => ({ label: p.name, value: p.id }))
    ];
  }

  get projectFormOptions() {
    return this.projects.map(p => ({ label: p.name, value: p.id, sublabel: `Code: ${p.code}` }));
  }

  get assigneeFilterOptions() {
    return [
      { label: 'All Assignees', value: null },
      ...this.employees.map(e => ({ label: e.fullName, value: e.id }))
    ];
  }

  get assigneeFormOptions() {
    return [
      { label: 'Unassigned', value: null },
      ...this.employees.map(e => ({ label: e.fullName, value: e.id, sublabel: e.position }))
    ];
  }

  constructor(
    private api: ApiService, 
    private toast: ToastService,
    private confirmService: ConfirmService
  ) {}

  ngOnInit(): void {
    this.loadTasks();
    this.loadProjects();
    this.loadEmployees();
  }

  loadTasks(): void {
    this.loading = true;
    this.api.getTasks({
      search: this.searchTerm,
      projectId: this.selectedProjectId || undefined,
      assigneeId: this.selectedAssigneeId || undefined,
      status: this.selectedStatus || undefined,
      priority: this.selectedPriority || undefined
    }).subscribe({
      next: (res) => {
        this.loading = false;
        if (res.success && res.data) {
          this.tasks = res.data;
          this.syncKanbanColumns();
        }
      },
      error: () => this.loading = false
    });
  }

  syncKanbanColumns(): void {
    this.todoTasks = this.tasks.filter(t => t.status === 1);
    this.inProgressTasks = this.tasks.filter(t => t.status === 2);
    this.reviewTasks = this.tasks.filter(t => t.status === 3);
    this.completedTasks = this.tasks.filter(t => t.status === 4);
  }

  onDrop(event: CdkDragDrop<TaskItem[]>, targetStatus: 1 | 2 | 3 | 4): void {
    if (event.previousContainer === event.container) {
      moveItemInArray(event.container.data, event.previousIndex, event.currentIndex);
    } else {
      transferArrayItem(
        event.previousContainer.data,
        event.container.data,
        event.previousIndex,
        event.currentIndex
      );
      const task = event.container.data[event.currentIndex];
      const previousStatus = task.status;
      task.status = targetStatus;

      this.api.updateTaskStatus(task.id, targetStatus).subscribe({
        next: (res) => {
          if (res.success) {
            const label = targetStatus === 1 ? 'To Do' : targetStatus === 2 ? 'In Progress' : targetStatus === 3 ? 'Under Review' : 'Completed';
            this.toast.success(`Moved '${task.title}' to ${label}`);
          } else {
            task.status = previousStatus;
            this.syncKanbanColumns();
          }
        },
        error: () => {
          task.status = previousStatus;
          this.syncKanbanColumns();
          this.toast.error('Failed to update task status.');
        }
      });
    }
  }

  loadProjects(): void {
    this.api.getProjects().subscribe(res => {
      if (res.success && res.data) this.projects = res.data;
    });
  }

  loadEmployees(): void {
    this.api.getEmployees().subscribe(res => {
      if (res.success && res.data) this.employees = res.data;
    });
  }

  openCreateModal(): void {
    this.formData = {
      title: '',
      description: '',
      projectId: this.projects[0]?.id || null,
      assigneeId: null,
      status: 1,
      priority: 2,
      dueDate: new Date(Date.now() + 7 * 86400000).toISOString().substring(0, 10),
      estimatedHours: 8,
      notes: ''
    };
    this.showCreateModal = true;
  }

  openEditModal(t: TaskItem): void {
    this.editingTaskId = t.id;
    this.formData = {
      title: t.title,
      description: t.description,
      projectId: t.projectId,
      assigneeId: t.assigneeId,
      status: t.status,
      priority: t.priority,
      dueDate: t.dueDate ? t.dueDate.substring(0, 10) : '',
      estimatedHours: t.estimatedHours,
      actualHours: t.actualHours,
      notes: t.notes
    };
    this.showEditModal = true;
  }

  closeModals(): void {
    this.showCreateModal = false;
    this.showEditModal = false;
  }

  saveTask(): void {
    if (!this.formData.title || !this.formData.projectId) {
      this.toast.warning('Task Title and Project are required.');
      return;
    }

    this.submitting = true;
    this.api.createTask(this.formData).subscribe({
      next: (res) => {
        this.submitting = false;
        if (res.success) {
          this.toast.success('Task created successfully.');
          this.closeModals();
          this.loadTasks();
        }
      },
      error: (err) => {
        this.submitting = false;
        this.toast.error(err.error?.message || 'Failed to create task.');
      }
    });
  }

  updateTask(): void {
    if (!this.editingTaskId) return;
    this.submitting = true;
    this.api.updateTask(this.editingTaskId, this.formData).subscribe({
      next: (res) => {
        this.submitting = false;
        if (res.success) {
          this.toast.success('Task updated.');
          this.closeModals();
          this.loadTasks();
        }
      },
      error: (err) => {
        this.submitting = false;
        this.toast.error(err.error?.message || 'Failed to update task.');
      }
    });
  }

  deleteTask(t: TaskItem): void {
    this.confirmService.confirm({
      title: 'Delete Task',
      message: `Are you sure you want to delete task '${t.title}'?`,
      isDestructive: true,
      confirmText: 'Delete Task'
    }).then((confirmed) => {
      if (confirmed) {
        this.api.deleteTask(t.id).subscribe({
          next: (res) => {
            if (res.success) {
              this.toast.success('Task deleted.');
              this.loadTasks();
            }
          }
        });
      }
    });
  }
}
