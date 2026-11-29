import { Component, OnInit } from '@angular/core';
import { AuthService } from '../../../core/services/auth.service';
import { ApiService } from '../../../core/services/api.service';
import { Employee } from '../../../core/models/models';

@Component({
  selector: 'app-employee-profile',
  templateUrl: './profile.component.html'
})
export class EmployeeProfileComponent implements OnInit {
  profile: Employee | null = null;
  loading = true;

  constructor(public authService: AuthService, private api: ApiService) {}

  ngOnInit(): void {
    this.loadProfile();
  }

  loadProfile(): void {
    const empId = this.authService.currentUserValue?.employeeId;
    if (empId) {
      this.api.getEmployeeById(empId).subscribe({
        next: (res) => {
          this.loading = false;
          if (res.success && res.data) {
            this.profile = res.data;
          }
        },
        error: () => this.loading = false
      });
    } else {
      this.loading = false;
    }
  }
}
