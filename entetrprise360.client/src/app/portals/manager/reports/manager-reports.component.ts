import { Component, OnInit, OnDestroy, ViewChild, ElementRef } from '@angular/core';
import { Chart, registerables } from 'chart.js';
import { ApiService } from '../../../core/services/api.service';

Chart.register(...registerables);

@Component({
  selector: 'app-manager-reports',
  templateUrl: './manager-reports.component.html'
})
export class ManagerReportsComponent implements OnInit, OnDestroy {
  @ViewChild('teamThroughputChart') chartRef?: ElementRef<HTMLCanvasElement>;

  reportData: any = null;
  loading = true;

  private chart?: Chart;

  constructor(private api: ApiService) {}

  ngOnInit(): void {
    this.loadReports();
  }

  ngOnDestroy(): void {
    this.chart?.destroy();
  }

  loadReports(): void {
    this.loading = true;
    this.api.getReportsSummary().subscribe({
      next: (res) => {
        this.loading = false;
        if (res.success && res.data) {
          this.reportData = res.data;
          setTimeout(() => this.renderChart(), 0);
        }
      },
      error: () => this.loading = false
    });
  }

  exportCsv(): void {
    if (!this.reportData?.teamPerformance) return;
    const rows = [
      ['Name', 'Email', 'Position', 'Total Tasks', 'Completed', 'Pending', 'Overdue'],
      ...this.reportData.teamPerformance.map((m: any) => [
        `"${m.fullName}"`, m.email, `"${m.position}"`, m.totalTasks, m.completedTasks, m.pendingTasks, m.overdueTasks
      ])
    ];
    const csv = rows.map(r => r.join(',')).join('\n');
    const blob = new Blob([csv], { type: 'text/csv' });
    const url = window.URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = `Team_Performance_${new Date().toISOString().substring(0, 10)}.csv`;
    a.click();
    window.URL.revokeObjectURL(url);
  }

  private renderChart(): void {
    if (!this.reportData?.teamPerformance || !this.chartRef?.nativeElement) return;
    this.chart?.destroy();

    const team = this.reportData.teamPerformance;
    this.chart = new Chart(this.chartRef.nativeElement, {
      type: 'bar',
      data: {
        labels: team.map((m: any) => m.fullName),
        datasets: [
          {
            label: 'Completed',
            data: team.map((m: any) => m.completedTasks),
            backgroundColor: '#10b981',
            borderRadius: 6
          },
          {
            label: 'Pending',
            data: team.map((m: any) => m.pendingTasks),
            backgroundColor: '#f59e0b',
            borderRadius: 6
          },
          {
            label: 'Overdue',
            data: team.map((m: any) => m.overdueTasks),
            backgroundColor: '#ef4444',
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
}
