import { Component, OnInit } from '@angular/core';
import { ApiService } from '../../../core/services/api.service';
import { ToastService } from '../../../core/services/toast.service';
import { NotificationItem } from '../../../core/models/models';

@Component({
  selector: 'app-employee-notifications',
  templateUrl: './employee-notifications.component.html'
})
export class EmployeeNotificationsComponent implements OnInit {
  notifications: NotificationItem[] = [];
  loading = true;

  constructor(private api: ApiService, private toast: ToastService) {}

  ngOnInit(): void {
    this.loadNotifications();
  }

  loadNotifications(): void {
    this.loading = true;
    this.api.getNotifications().subscribe({
      next: (res) => {
        this.loading = false;
        if (res.success && res.data) {
          this.notifications = res.data;
        }
      },
      error: () => this.loading = false
    });
  }

  markAsRead(n: NotificationItem): void {
    this.api.markNotificationAsRead(n.id).subscribe({
      next: () => {
        n.isRead = true;
      }
    });
  }

  markAllRead(): void {
    this.api.markAllNotificationsAsRead().subscribe({
      next: () => {
        this.notifications.forEach(n => n.isRead = true);
        this.toast.success('All notifications marked as read.');
      }
    });
  }
}
