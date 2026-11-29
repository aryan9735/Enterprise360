import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable } from 'rxjs';

export interface ConfirmOptions {
  title: string;
  message: string;
  confirmText?: string;
  cancelText?: string;
  isDestructive?: boolean;
}

@Injectable({
  providedIn: 'root'
})
export class ConfirmService {
  private dialogSubject = new BehaviorSubject<{ options: ConfirmOptions; resolve: (result: boolean) => void } | null>(null);
  public dialog$ = this.dialogSubject.asObservable();

  confirm(options: ConfirmOptions): Promise<boolean> {
    return new Promise((resolve) => {
      this.dialogSubject.next({ options, resolve });
    });
  }

  close(result: boolean) {
    const current = this.dialogSubject.value;
    if (current) {
      current.resolve(result);
      this.dialogSubject.next(null);
    }
  }
}
