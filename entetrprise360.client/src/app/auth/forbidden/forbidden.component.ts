import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-forbidden',
  template: `
    <div class="d-flex align-items-center justify-content-center min-vh-100 bg-light p-4">
      <div class="text-center bg-white p-5 rounded-4 shadow-sm" style="max-width: 520px; width: 100%;">
        <div class="mb-4 text-danger">
          <i class="bi bi-shield-x" style="font-size: 4rem;"></i>
        </div>
        <h2 class="fw-bold text-dark">403 — Access Forbidden</h2>
        <p class="text-muted mt-2 mb-4">
          You do not have the required role or authorization to access this area.
          Enterprise access policies restrict this resource to authorized roles only.
        </p>
        <div class="d-flex gap-2 justify-content-center">
          <button class="btn btn-primary px-4 py-2" (click)="goToPortal()">
            <i class="bi bi-arrow-left me-2"></i>Return to My Portal
          </button>
          <button class="btn btn-outline-secondary px-4 py-2" (click)="logout()">
            <i class="bi bi-box-arrow-right me-2"></i>Sign In with Different Role
          </button>
        </div>
      </div>
    </div>
  `
})
export class ForbiddenComponent {
  constructor(private authService: AuthService, private router: Router) {}

  goToPortal(): void {
    this.router.navigate([this.authService.getDashboardRoute()]);
  }

  logout(): void {
    this.authService.logout();
  }
}
