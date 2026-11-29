import { Injectable } from '@angular/core';
import { CanActivate, ActivatedRouteSnapshot, RouterStateSnapshot, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';
import { ToastService } from '../services/toast.service';

@Injectable({
  providedIn: 'root'
})
export class RoleGuard implements CanActivate {
  constructor(
    private authService: AuthService,
    private router: Router,
    private toastService: ToastService
  ) {}

  canActivate(route: ActivatedRouteSnapshot, state: RouterStateSnapshot): boolean {
    if (!this.authService.isAuthenticated) {
      this.router.navigate(['/login'], { queryParams: { returnUrl: state.url } });
      return false;
    }

    const expectedRoles = route.data['roles'] as Array<string>;
    const userRole = this.authService.role;

    if (!expectedRoles || expectedRoles.length === 0 || (userRole && expectedRoles.includes(userRole))) {
      return true;
    }

    // Role mismatch: block unauthorized access
    this.toastService.warning(
      `Access Denied: Your account role (${userRole}) does not have permission to access this portal area.`,
      'Unauthorized Access'
    );

    // Redirect to their own dashboard
    const userDashboard = this.authService.getDashboardRoute();
    this.router.navigate([userDashboard]);
    return false;
  }
}
