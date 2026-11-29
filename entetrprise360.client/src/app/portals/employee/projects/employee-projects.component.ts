import { Component, OnInit } from '@angular/core';
import { ApiService } from '../../../core/services/api.service';
import { Project } from '../../../core/models/models';

@Component({
  selector: 'app-employee-projects',
  templateUrl: './employee-projects.component.html'
})
export class EmployeeProjectsComponent implements OnInit {
  projects: Project[] = [];
  loading = true;

  constructor(private api: ApiService) {}

  ngOnInit(): void {
    this.loadProjects();
  }

  loadProjects(): void {
    this.loading = true;
    this.api.getProjects().subscribe({
      next: (res) => {
        this.loading = false;
        if (res.success && res.data) {
          this.projects = res.data;
        }
      },
      error: () => this.loading = false
    });
  }
}
