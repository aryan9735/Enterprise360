import { Component, OnInit, OnDestroy, ViewChild, ElementRef } from '@angular/core';
import { Chart, registerables } from 'chart.js';
import { ApiService } from '../../../core/services/api.service';

Chart.register(...registerables);

@Component({
  selector: 'app-admin-reports',
  templateUrl: './reports.component.html'
})
export class AdminReportsComponent implements OnInit, OnDestroy {
  @ViewChild('deptTasksChart') tasksChartRef?: ElementRef<HTMLCanvasElement>;
  @ViewChild('deptBudgetChart') budgetChartRef?: ElementRef<HTMLCanvasElement>;

  reportData: any = null;
  loading = true;

  private tasksChart?: Chart;
  private budgetChart?: Chart;

  constructor(private api: ApiService) {}

  ngOnInit(): void {
    this.loadReports();
  }

  ngOnDestroy(): void {
    this.destroyCharts();
  }

  loadReports(): void {
    this.loading = true;
    this.api.getReportsSummary().subscribe({
      next: (res) => {
        this.loading = false;
        if (res.success && res.data) {
          this.reportData = res.data;
          setTimeout(() => this.renderCharts(), 0);
        }
      },
      error: () => this.loading = false
    });
  }

  exportCsv(): void {
    if (!this.reportData?.departmentStats) return;
    const rows = [
      ['Department', 'Code', 'Employees', 'Projects', 'Budget', 'Completed Tasks', 'Pending Tasks'],
      ...this.reportData.departmentStats.map((d: any) => [
        `"${d.name}"`, d.code, d.employeeCount, d.projectCount, d.budget, d.completedTasks, d.pendingTasks
      ])
    ];
    const csv = rows.map(r => r.join(',')).join('\n');
    const blob = new Blob([csv], { type: 'text/csv' });
    const url = window.URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = `Enterprise360_Report_${new Date().toISOString().substring(0, 10)}.csv`;
    a.click();
    window.URL.revokeObjectURL(url);
  }

  private destroyCharts(): void {
    this.tasksChart?.destroy();
    this.budgetChart?.destroy();
  }

  private renderCharts(): void {
    if (!this.reportData?.departmentStats) return;
    this.destroyCharts();

    const depts = this.reportData.departmentStats;

    if (this.tasksChartRef?.nativeElement) {
      this.tasksChart = new Chart(this.tasksChartRef.nativeElement, {
        type: 'bar',
        data: {
          labels: depts.map((d: any) => d.name),
          datasets: [
            {
              label: 'Completed Tasks',
              data: depts.map((d: any) => d.completedTasks),
              backgroundColor: '#10b981',
              borderRadius: 6
            },
            {
              label: 'Pending Tasks',
              data: depts.map((d: any) => d.pendingTasks),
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

    if (this.budgetChartRef?.nativeElement) {
      this.budgetChart = new Chart(this.budgetChartRef.nativeElement, {
        type: 'doughnut',
        data: {
          labels: depts.map((d: any) => d.name),
          datasets: [{
            data: depts.map((d: any) => d.budget),
            backgroundColor: ['#4f46e5', '#0284c7', '#10b981', '#f59e0b', '#8b5cf6'],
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
