import { Component, OnInit } from '@angular/core';
import { ApiService } from '../../../core/services/api.service';
import { EmployeeDashboardData, TaskItem } from '../../../core/models/models';
import { ToastService } from '../../../core/services/toast.service';

@Component({
  selector: 'app-employee-dashboard',
  templateUrl: './employee-dashboard.component.html'
})
export class EmployeeDashboardComponent implements OnInit {
  data: EmployeeDashboardData | null = null;
  loading = true;

  constructor(private api: ApiService, private toast: ToastService) {}

  ngOnInit(): void {
    this.loadData();
  }

  loadData(): void {
    this.loading = true;
    this.api.getEmployeeDashboard().subscribe({
      next: (res) => {
        this.loading = false;
        if (res.success && res.data) {
          this.data = res.data;
        }
      },
      error: () => {
        this.loading = false;
      }
    });
  }

  markTaskComplete(task: TaskItem): void {
    this.api.updateTaskStatus(task.id, 4).subscribe({
      next: (res) => {
        if (res.success) {
          this.toast.success(`Marked '${task.title}' as completed!`);
          this.loadData();
        }
      }
    });
  }
}
