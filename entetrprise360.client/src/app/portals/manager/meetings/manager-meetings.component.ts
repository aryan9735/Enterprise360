import { Component, OnInit } from '@angular/core';
import { ApiService } from '../../../core/services/api.service';
import { ToastService } from '../../../core/services/toast.service';
import { Meeting, Employee } from '../../../core/models/models';

@Component({
  selector: 'app-manager-meetings',
  templateUrl: './manager-meetings.component.html'
})
export class ManagerMeetingsComponent implements OnInit {
  meetings: Meeting[] = [];
  teamMembers: Employee[] = [];
  loading = true;
  searchTerm = '';
  showCreateModal = false;
  submitting = false;

  formData: any = {
    title: '',
    description: '',
    startTime: '',
    endTime: '',
    location: 'Conference Room 3B',
    meetingLink: 'https://teams.microsoft.com/meet/team-sync',
    attendeeEmployeeIds: []
  };

  constructor(private api: ApiService, private toast: ToastService) {}

  ngOnInit(): void {
    this.loadMeetings();
    this.loadTeam();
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

  loadTeam(): void {
    this.api.getEmployees().subscribe(res => {
      if (res.success && res.data) this.teamMembers = res.data;
    });
  }

  openCreateModal(): void {
    const tomorrow = new Date(Date.now() + 86400000);
    tomorrow.setHours(11, 0, 0, 0);
    const tomorrowEnd = new Date(tomorrow.getTime() + 3600000);

    this.formData = {
      title: '',
      description: '',
      startTime: tomorrow.toISOString().substring(0, 16),
      endTime: tomorrowEnd.toISOString().substring(0, 16),
      location: 'Team Room / Microsoft Teams',
      meetingLink: 'https://teams.microsoft.com/meet/team-sync',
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
          this.toast.success('Team sync scheduled.');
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
}
