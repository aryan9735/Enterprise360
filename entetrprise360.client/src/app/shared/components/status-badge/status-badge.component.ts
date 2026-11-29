import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-status-badge',
  templateUrl: './status-badge.component.html'
})
export class StatusBadgeComponent {
  @Input() status: string | undefined | null = '';
  @Input() type: 'status' | 'priority' | 'role' = 'status';

  getBadgeClass(): string {
    const val = (this.status || '').toLowerCase().trim();
    
    if (this.type === 'role') {
      if (val === 'admin') return 'role-badge-admin';
      if (val === 'manager') return 'role-badge-manager';
      if (val === 'employee') return 'role-badge-employee';
      return 'ent-badge-secondary';
    }

    if (this.type === 'priority') {
      if (val === 'critical' || val === 'high') return 'ent-badge-danger';
      if (val === 'medium') return 'ent-badge-warning';
      if (val === 'low') return 'ent-badge-info';
      return 'ent-badge-secondary';
    }

    // Default status types
    switch (val) {
      case 'active':
      case 'completed':
      case 'approved':
      case 'open':
        return 'ent-badge-success';

      case 'in progress':
      case 'in_progress':
      case 'inprogress':
      case 'pending':
      case 'medium':
        return 'ent-badge-warning';

      case 'inactive':
      case 'rejected':
      case 'overdue':
      case 'cancelled':
      case 'closed':
        return 'ent-badge-danger';

      case 'draft':
      case 'on hold':
      case 'on_hold':
        return 'ent-badge-info';

      default:
        return 'ent-badge-secondary';
    }
  }

  getDotClass(): string {
    const val = (this.status || '').toLowerCase().trim();
    if (val === 'active' || val === 'completed' || val === 'approved') return 'bg-success';
    if (val === 'in progress' || val === 'in_progress' || val === 'pending') return 'bg-warning';
    if (val === 'inactive' || val === 'rejected' || val === 'overdue' || val === 'high' || val === 'critical') return 'bg-danger';
    return 'bg-secondary';
  }
}
