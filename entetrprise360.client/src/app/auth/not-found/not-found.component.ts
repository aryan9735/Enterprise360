import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-not-found',
  template: `
    <div class="d-flex align-items-center justify-content-center min-vh-100 bg-light p-4">
      <div class="text-center bg-white p-5 rounded-4 shadow-sm" style="max-width: 500px; width: 100%;">
        <div class="mb-4 text-warning">
          <i class="bi bi-compass" style="font-size: 4rem;"></i>
        </div>
        <h2 class="fw-bold text-dark">404 — Page Not Found</h2>
        <p class="text-muted mt-2 mb-4">
          The page or endpoint you requested does not exist or has been relocated.
        </p>
        <button class="btn btn-primary px-4 py-2" (click)="goToPortal()">
          <i class="bi bi-house-door me-2"></i>Go to Dashboard
        </button>
      </div>
    </div>
  `
})
export class NotFoundComponent {
  constructor(private authService: AuthService, private router: Router) {}

  goToPortal(): void {
    if (this.authService.isAuthenticated) {
      this.router.navigate([this.authService.getDashboardRoute()]);
    } else {
      this.router.navigate(['/login']);
    }
  }
}
