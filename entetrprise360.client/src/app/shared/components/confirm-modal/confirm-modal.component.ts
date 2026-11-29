import { Component, OnInit, OnDestroy } from '@angular/core';
import { Subscription } from 'rxjs';
import { ConfirmService, ConfirmOptions } from '../../services/confirm.service';

@Component({
  selector: 'app-confirm-modal',
  templateUrl: './confirm-modal.component.html'
})
export class ConfirmModalComponent implements OnInit, OnDestroy {
  activeDialog: { options: ConfirmOptions; resolve: (result: boolean) => void } | null = null;
  private sub!: Subscription;

  constructor(private confirmService: ConfirmService) {}

  ngOnInit(): void {
    this.sub = this.confirmService.dialog$.subscribe(dialog => {
      this.activeDialog = dialog;
    });
  }

  ngOnDestroy(): void {
    if (this.sub) {
      this.sub.unsubscribe();
    }
  }

  onConfirm(): void {
    this.confirmService.close(true);
  }

  onCancel(): void {
    this.confirmService.close(false);
  }
}
