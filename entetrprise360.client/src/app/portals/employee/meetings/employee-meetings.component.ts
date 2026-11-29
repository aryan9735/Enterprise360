import { Component, OnInit } from '@angular/core';
import { ApiService } from '../../../core/services/api.service';
import { ToastService } from '../../../core/services/toast.service';
import { Meeting } from '../../../core/models/models';

@Component({
  selector: 'app-employee-meetings',
  templateUrl: './employee-meetings.component.html'
})
export class EmployeeMeetingsComponent implements OnInit {
  meetings: Meeting[] = [];
  loading = true;

  constructor(private api: ApiService, private toast: ToastService) {}

  ngOnInit(): void {
    this.loadMeetings();
  }

  loadMeetings(): void {
    this.loading = true;
    this.api.getMeetings().subscribe({
      next: (res) => {
        this.loading = false;
        if (res.success && res.data) {
          this.meetings = res.data;
        }
      },
      error: () => this.loading = false
    });
  }

  respondRsvp(m: Meeting, status: number): void {
    this.api.updateMeetingRsvp(m.id, status).subscribe({
      next: (res) => {
        if (res.success) {
          const statusText = status === 2 ? 'Accepted' : status === 3 ? 'Declined' : 'Tentative';
          this.toast.success(`RSVP set to ${statusText}.`);
          this.loadMeetings();
        }
      }
    });
  }
}
