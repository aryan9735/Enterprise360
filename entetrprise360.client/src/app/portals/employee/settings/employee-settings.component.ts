import { Component } from '@angular/core';
import { AuthService } from '../../../core/services/auth.service';
import { ToastService } from '../../../core/services/toast.service';

@Component({
  selector: 'app-employee-settings',
  templateUrl: './employee-settings.component.html'
})
export class EmployeeSettingsComponent {
  currentPassword = '';
  newPassword = '';
  confirmPassword = '';
  submitting = false;

  constructor(public authService: AuthService, private toast: ToastService) {}

  updatePassword(): void {
    if (!this.currentPassword || !this.newPassword) {
      this.toast.warning('Please provide both current and new password.');
      return;
    }

    if (this.newPassword !== this.confirmPassword) {
      this.toast.warning('New password and confirmation do not match.');
      return;
    }

    if (this.newPassword.length < 6) {
      this.toast.warning('New password must be at least 6 characters.');
      return;
    }

    this.submitting = true;
    this.authService.changePassword({
      currentPassword: this.currentPassword,
      newPassword: this.newPassword
    }).subscribe({
      next: (res) => {
        this.submitting = false;
        if (res.success) {
          this.toast.success('Your password has been changed successfully.');
          this.currentPassword = '';
          this.newPassword = '';
          this.confirmPassword = '';
        } else {
          this.toast.error(res.message || 'Password update failed.');
        }
      },
      error: (err) => {
        this.submitting = false;
        this.toast.error(err.error?.message || 'Current password incorrect.');
      }
    });
  }
}
