import { Component, OnInit } from '@angular/core';
import { ApiService } from '../../../core/services/api.service';
import { ToastService } from '../../../core/services/toast.service';
import { SystemSettingItem } from '../../../core/models/models';

@Component({
  selector: 'app-admin-settings',
  templateUrl: './settings.component.html'
})
export class AdminSettingsComponent implements OnInit {
  settings: SystemSettingItem[] = [];
  loading = true;
  savingKey: string | null = null;

  constructor(private api: ApiService, private toast: ToastService) {}

  ngOnInit(): void {
    this.loadSettings();
  }

  loadSettings(): void {
    this.loading = true;
    this.api.getSystemSettings().subscribe({
      next: (res) => {
        this.loading = false;
        if (res.success && res.data) {
          this.settings = res.data;
        }
      },
      error: () => this.loading = false
    });
  }

  saveSetting(s: SystemSettingItem): void {
    this.savingKey = s.key;
    this.api.updateSystemSetting(s.key, s.value).subscribe({
      next: (res) => {
        this.savingKey = null;
        if (res.success) {
          this.toast.success(`Setting '${s.key}' updated.`);
        }
      },
      error: () => {
        this.savingKey = null;
        this.toast.error(`Failed to update '${s.key}'.`);
      }
    });
  }
}
