import { Component, OnInit, OnDestroy, ViewChild, ElementRef } from '@angular/core';
import { Chart, registerables } from 'chart.js';
import { ApiService } from '../../../core/services/api.service';
import { AdminDashboardData } from '../../../core/models/models';

Chart.register(...registerables);

@Component({
  selector: 'app-admin-dashboard',
  templateUrl: './admin-dashboard.component.html'
})
export class AdminDashboardComponent implements OnInit, OnDestroy {
  @ViewChild('deptWorkloadChart') deptChartRef?: ElementRef<HTMLCanvasElement>;
  @ViewChild('projectStatusChart') projectChartRef?: ElementRef<HTMLCanvasElement>;

  data: AdminDashboardData | null = null;
  loading = true;

  private deptChart?: Chart;
  private projectChart?: Chart;

  constructor(private api: ApiService) {}

  ngOnInit(): void {
    this.loadData();
  }

  ngOnDestroy(): void {
    this.destroyCharts();
  }

  loadData(): void {
    this.loading = true;
    this.api.getAdminDashboard().subscribe({
      next: (res) => {
        this.loading = false;
        if (res.success && res.data) {
          this.data = res.data;
          setTimeout(() => this.renderCharts(), 0);
        }
      },
      error: () => {
        this.loading = false;
      }
    });
  }

  private destroyCharts(): void {
    this.deptChart?.destroy();
    this.projectChart?.destroy();
  }

  private renderCharts(): void {
    if (!this.data) return;
    this.destroyCharts();

    if (this.deptChartRef?.nativeElement) {
      const labels = this.data.departmentWorkloads.map(d => d.departmentName);
      this.deptChart = new Chart(this.deptChartRef.nativeElement, {
        type: 'bar',
        data: {
          labels,
          datasets: [
            {
              label: 'Employees',
              data: this.data.departmentWorkloads.map(d => d.employeeCount),
              backgroundColor: '#4f46e5',
              borderRadius: 6
            },
            {
              label: 'Active Projects',
              data: this.data.departmentWorkloads.map(d => d.activeProjectsCount),
              backgroundColor: '#0284c7',
              borderRadius: 6
            },
            {
              label: 'Pending Tasks',
              data: this.data.departmentWorkloads.map(d => d.pendingTasksCount),
              backgroundColor: '#f59e0b',
              borderRadius: 6
            }
          ]
        },
        options: {
          responsive: true,
          maintainAspectRatio: false,
          plugins: { legend: { position: 'bottom' } },
          scales: { y: { beginAtZero: true, ticks: { precision: 0 } } }
        }
      });
    }

    if (this.projectChartRef?.nativeElement) {
      const statusLabels = this.data.projectStatusCounts.map(p => p.status);
      const statusCounts = this.data.projectStatusCounts.map(p => p.count);
      this.projectChart = new Chart(this.projectChartRef.nativeElement, {
        type: 'doughnut',
        data: {
          labels: statusLabels.length ? statusLabels : ['No Projects'],
          datasets: [{
            data: statusCounts.length ? statusCounts : [1],
            backgroundColor: ['#6366f1', '#10b981', '#f59e0b', '#0ea5e9', '#ef4444'],
            borderWidth: 0
          }]
        },
        options: {
          responsive: true,
          maintainAspectRatio: false,
          cutout: '65%',
          plugins: { legend: { position: 'bottom' } }
        }
      });
    }
  }
}
