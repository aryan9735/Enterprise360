import { Component, OnInit } from '@angular/core';
import { ApiService } from '../../../core/services/api.service';
import { ToastService } from '../../../core/services/toast.service';
import { ConfirmService } from '../../../shared/services/confirm.service';
import { Meeting, Employee } from '../../../core/models/models';

@Component({
  selector: 'app-admin-meetings',
  templateUrl: './meetings.component.html'
})
export class AdminMeetingsComponent implements OnInit {
  meetings: Meeting[] = [];
  employees: Employee[] = [];
  loading = true;
  searchTerm = '';
  showCreateModal = false;
  submitting = false;

  formData: any = {
    title: '',
    description: '',
    startTime: '',
    endTime: '',
    location: 'Conference Room 4A',
    meetingLink: 'https://teams.microsoft.com/meet',
    attendeeEmployeeIds: []
  };

  constructor(
    private api: ApiService, 
    private toast: ToastService,
    private confirmService: ConfirmService
  ) {}

  ngOnInit(): void {
    this.loadMeetings();
    this.loadEmployees();
  }

  loadMeetings(): void {
    this.loading = true;
    this.api.getMeetings({ search: this.searchTerm }).subscribe({
      next: (res) => {
        this.loading = false;
        if (res.success && res.data) {
          this.meetings = res.data;
        }
      },
      error: () => this.loading = false
    });
  }

  loadEmployees(): void {
    this.api.getEmployees().subscribe(res => {
      if (res.success && res.data) this.employees = res.data;
    });
  }

  openCreateModal(): void {
    const tomorrow = new Date(Date.now() + 86400000);
    tomorrow.setHours(10, 0, 0, 0);
    const tomorrowEnd = new Date(tomorrow.getTime() + 3600000);

    this.formData = {
      title: '',
      description: '',
      startTime: tomorrow.toISOString().substring(0, 16),
      endTime: tomorrowEnd.toISOString().substring(0, 16),
      location: 'Main Executive Boardroom / Teams',
      meetingLink: 'https://teams.microsoft.com/meet/enterprise360',
      attendeeEmployeeIds: []
    };
    this.showCreateModal = true;
  }

  closeModal(): void {
    this.showCreateModal = false;
  }

  toggleAttendee(empId: number): void {
    const idx = this.formData.attendeeEmployeeIds.indexOf(empId);
    if (idx > -1) {
      this.formData.attendeeEmployeeIds.splice(idx, 1);
    } else {
      this.formData.attendeeEmployeeIds.push(empId);
    }
  }

  isAttendeeSelected(empId: number): boolean {
    return this.formData.attendeeEmployeeIds.includes(empId);
  }

  saveMeeting(): void {
    if (!this.formData.title || !this.formData.startTime || !this.formData.endTime) {
      this.toast.warning('Title, start time, and end time are required.');
      return;
    }

    this.submitting = true;
    this.api.createMeeting(this.formData).subscribe({
      next: (res) => {
        this.submitting = false;
        if (res.success) {
          this.toast.success('Meeting scheduled.');
          this.closeModal();
          this.loadMeetings();
        }
      },
      error: (err) => {
        this.submitting = false;
        this.toast.error(err.error?.message || 'Failed to schedule meeting.');
      }
    });
  }

  deleteMeeting(m: Meeting): void {
    this.confirmService.confirm({
      title: 'Cancel Meeting',
      message: `Are you sure you want to cancel and delete meeting '${m.title}'?`,
      isDestructive: true,
      confirmText: 'Cancel Meeting'
    }).then((confirmed) => {
      if (confirmed) {
        this.api.deleteMeeting(m.id).subscribe({
          next: (res) => {
            if (res.success) {
              this.toast.success('Meeting cancelled.');
              this.loadMeetings();
            }
          }
        });
      }
    });
  }
}
