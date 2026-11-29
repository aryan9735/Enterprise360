import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})
export class LoginComponent implements OnInit {
  loginForm!: FormGroup;
  loading = false;
  showPassword = false;
  errorMessage: string | null = null;
  returnUrl: string | null = null;

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private router: Router,
    private route: ActivatedRoute,
    private toastService: ToastService
  ) {}

  ngOnInit(): void {
    if (this.authService.isAuthenticated) {
      this.router.navigate([this.authService.getDashboardRoute()]);
      return;
    }

    this.returnUrl = this.route.snapshot.queryParams['returnUrl'] || null;

    this.loginForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(6)]],
      rememberMe: [true]
    });
  }

  togglePasswordVisibility(): void {
    this.showPassword = !this.showPassword;
  }

  fillDemo(role: 'admin' | 'manager' | 'employee'): void {
    switch (role) {
      case 'admin':
        this.loginForm.patchValue({
          email: 'admin@bharattech.in',
          password: 'Admin@123456'
        });
        break;
      case 'manager':
        this.loginForm.patchValue({
          email: 'rohan.deshmukh@bharattech.in',
          password: 'Manager@123456'
        });
        break;
      case 'employee':
        this.loginForm.patchValue({
          email: 'priya.sharma@bharattech.in',
          password: 'Employee@123456'
        });
        break;
    }
  }

  onSubmit(): void {
    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }

    this.loading = true;
    this.errorMessage = null;

    const { email, password } = this.loginForm.value;

    this.authService.login({ email, password }).subscribe({
      next: (res) => {
        this.loading = false;
        if (res.success && res.data) {
          this.toastService.success(`Welcome back, ${res.data.user.firstName}!`, 'Authenticated');
          const targetUrl = this.returnUrl || this.authService.getDashboardRoute();
          this.router.navigateByUrl(targetUrl);
        } else {
          this.errorMessage = res.message || 'Login failed.';
        }
      },
      error: (err) => {
        this.loading = false;
        this.errorMessage = err.error?.message || 'Invalid email or password. Please check your credentials.';
      }
    });
  }
}
