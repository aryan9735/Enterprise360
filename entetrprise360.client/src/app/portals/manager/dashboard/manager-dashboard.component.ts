import { Component, OnInit, OnDestroy, ViewChild, ElementRef } from '@angular/core';
import { Chart, registerables } from 'chart.js';
import { ApiService } from '../../../core/services/api.service';
import { ManagerDashboardData } from '../../../core/models/models';

Chart.register(...registerables);

@Component({
  selector: 'app-manager-dashboard',
  templateUrl: './manager-dashboard.component.html'
})
export class ManagerDashboardComponent implements OnInit, OnDestroy {
  @ViewChild('projectProgressChart') projectChartRef?: ElementRef<HTMLCanvasElement>;
  @ViewChild('teamWorkloadChart') teamChartRef?: ElementRef<HTMLCanvasElement>;

  data: ManagerDashboardData | null = null;
  loading = true;

  private projectChart?: Chart;
  private teamChart?: Chart;

  constructor(private api: ApiService) {}

  ngOnInit(): void {
    this.loadData();
  }

  ngOnDestroy(): void {
    this.destroyCharts();
  }

  loadData(): void {
    this.loading = true;
    this.api.getManagerDashboard().subscribe({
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
    this.projectChart?.destroy();
    this.teamChart?.destroy();
  }

  private renderCharts(): void {
    if (!this.data) return;
    this.destroyCharts();

    if (this.projectChartRef?.nativeElement) {
      this.projectChart = new Chart(this.projectChartRef.nativeElement, {
        type: 'bar',
        data: {
          labels: this.data.managedProjects.map(p => p.name),
          datasets: [{
            label: 'Completion (%)',
            data: this.data.managedProjects.map(p => p.progressPercentage),
            backgroundColor: '#0284c7',
            borderRadius: 6
          }]
        },
        options: {
          responsive: true,
          maintainAspectRatio: false,
          plugins: { legend: { display: false } },
          scales: { y: { beginAtZero: true, max: 100 } }
        }
      });
    }

    if (this.teamChartRef?.nativeElement) {
      this.teamChart = new Chart(this.teamChartRef.nativeElement, {
        type: 'doughnut',
        data: {
          labels: this.data.teamMembers.map(m => m.fullName),
          datasets: [{
            label: 'Pending Tasks',
            data: this.data.teamMembers.map(m => m.pendingTasksCount || 0),
            backgroundColor: ['#0284c7', '#6366f1', '#10b981', '#f59e0b', '#ec4899'],
            borderWidth: 0
          }]
        },
        options: {
          responsive: true,
          maintainAspectRatio: false,
          cutout: '60%',
          plugins: { legend: { position: 'bottom' } }
        }
      });
    }
  }
}
