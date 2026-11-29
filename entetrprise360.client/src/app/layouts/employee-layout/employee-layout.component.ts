import { Component, OnInit } from '@angular/core';
import { AuthService } from '../../core/services/auth.service';
import { ApiService } from '../../core/services/api.service';
import { UserProfile, NotificationItem } from '../../core/models/models';

@Component({
  selector: 'app-employee-layout',
  templateUrl: './employee-layout.component.html'
})
export class EmployeeLayoutComponent implements OnInit {
  currentUser: UserProfile | null = null;
  mobileMenuOpen = false;
  notifications: NotificationItem[] = [];
  unreadCount = 0;
  showNotificationsDropdown = false;

  constructor(public authService: AuthService, private api: ApiService) {}

  ngOnInit(): void {
    this.authService.currentUser$.subscribe(u => this.currentUser = u);
    this.loadNotifications();
  }

  loadNotifications(): void {
    this.api.getNotifications(true).subscribe({
      next: (res) => {
        if (res.success && res.data) {
          this.notifications = res.data;
          this.unreadCount = res.data.length;
        }
      }
    });
  }

  toggleMobileMenu(): void {
    this.mobileMenuOpen = !this.mobileMenuOpen;
  }

  closeMobileMenu(): void {
    this.mobileMenuOpen = false;
  }

  toggleNotifications(): void {
    this.showNotificationsDropdown = !this.showNotificationsDropdown;
  }

  markAllRead(): void {
    this.api.markAllNotificationsAsRead().subscribe({
      next: () => {
        this.unreadCount = 0;
        this.notifications.forEach(n => n.isRead = true);
      }
    });
  }

  logout(): void {
    this.authService.logout();
  }
}
