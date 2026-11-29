import { Component, OnInit } from '@angular/core';
import { ApiService } from '../../../core/services/api.service';
import { Employee } from '../../../core/models/models';

@Component({
  selector: 'app-manager-team',
  templateUrl: './team.component.html'
})
export class ManagerTeamComponent implements OnInit {
  teamMembers: Employee[] = [];
  loading = true;
  searchTerm = '';
  selectedMember: Employee | null = null;

  constructor(private api: ApiService) {}

  ngOnInit(): void {
    this.loadTeam();
  }

  loadTeam(): void {
    this.loading = true;
    this.api.getEmployees({ search: this.searchTerm }).subscribe({
      next: (res) => {
        this.loading = false;
        if (res.success && res.data) {
          this.teamMembers = res.data;
        }
      },
      error: () => this.loading = false
    });
  }

  viewMember(e: Employee): void {
    this.selectedMember = e;
  }

  closeModal(): void {
    this.selectedMember = null;
  }
}
