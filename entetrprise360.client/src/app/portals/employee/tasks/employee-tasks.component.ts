import { Component, OnInit } from '@angular/core';
import { CdkDragDrop, moveItemInArray, transferArrayItem } from '@angular/cdk/drag-drop';
import { ApiService } from '../../../core/services/api.service';
import { ToastService } from '../../../core/services/toast.service';
import { TaskItem, TaskComment } from '../../../core/models/models';

@Component({
  selector: 'app-employee-tasks',
  templateUrl: './employee-tasks.component.html'
})
export class EmployeeTasksComponent implements OnInit {
  tasks: TaskItem[] = [];
  todoTasks: TaskItem[] = [];
  inProgressTasks: TaskItem[] = [];
  reviewTasks: TaskItem[] = [];
  completedTasks: TaskItem[] = [];
  viewMode: 'kanban' | 'table' = 'kanban';

  loading = true;
  selectedTask: TaskItem | null = null;
  statusModalOpen = false;
  commentsModalOpen = false;
  submitting = false;

  comments: TaskComment[] = [];
  loadingComments = false;
  postingComment = false;
  newCommentText = '';

  statusForm = {
    status: 2,
    actualHours: 0,
    notes: ''
  };

  statusOptions = [
    { label: 'To Do', value: 1, icon: 'bi-circle' },
    { label: 'In Progress', value: 2, icon: 'bi-arrow-repeat' },
    { label: 'Under Review', value: 3, icon: 'bi-eye' },
    { label: 'Completed', value: 4, icon: 'bi-check-circle-fill' },
    { label: 'Blocked', value: 5, icon: 'bi-slash-circle' }
  ];

  constructor(private api: ApiService, private toast: ToastService) {}

  ngOnInit(): void {
    this.loadTasks();
  }

  loadTasks(): void {
    this.loading = true;
    this.api.getTasks().subscribe({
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

  openStatusModal(t: TaskItem): void {
    this.selectedTask = t;
    this.statusForm = {
      status: t.status,
      actualHours: t.actualHours || 0,
      notes: t.notes || ''
    };
    this.statusModalOpen = true;
  }

  closeModal(): void {
    this.statusModalOpen = false;
    this.commentsModalOpen = false;
    this.selectedTask = null;
  }

  openCommentsModal(t: TaskItem): void {
    this.selectedTask = t;
    this.comments = [];
    this.newCommentText = '';
    this.commentsModalOpen = true;
    this.loadingComments = true;
    this.api.getTaskComments(t.id).subscribe({
      next: (res) => {
        this.loadingComments = false;
        if (res.success && res.data) {
          this.comments = res.data;
        }
      },
      error: () => this.loadingComments = false
    });
  }

  postComment(): void {
    if (!this.selectedTask || !this.newCommentText.trim()) return;
    this.postingComment = true;
    this.api.addTaskComment(this.selectedTask.id, this.newCommentText.trim()).subscribe({
      next: (res) => {
        this.postingComment = false;
        if (res.success && res.data) {
          this.comments.push(res.data);
          this.newCommentText = '';
          this.toast.success('Comment posted.');
        }
      },
      error: () => {
        this.postingComment = false;
        this.toast.error('Failed to post comment.');
      }
    });
  }

  updateTaskStatus(): void {
    if (!this.selectedTask) return;

    this.submitting = true;
    this.api.updateTaskStatus(
      this.selectedTask.id,
      this.statusForm.status,
      this.statusForm.actualHours,
      this.statusForm.notes
    ).subscribe({
      next: (res) => {
        this.submitting = false;
        if (res.success) {
          this.toast.success('Task status and notes updated.');
          this.closeModal();
          this.loadTasks();
        }
      },
      error: (err) => {
        this.submitting = false;
        this.toast.error(err.error?.message || 'Failed to update task.');
      }
    });
  }
}
