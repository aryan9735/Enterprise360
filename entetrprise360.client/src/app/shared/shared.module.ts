import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ConfirmModalComponent } from './components/confirm-modal/confirm-modal.component';
import { StatusBadgeComponent } from './components/status-badge/status-badge.component';
import { PageHeaderComponent } from './components/page-header/page-header.component';
import { PaginationComponent } from './components/pagination/pagination.component';
import { CustomSelectComponent } from './components/custom-select/custom-select.component';

@NgModule({
  declarations: [
    ConfirmModalComponent,
    StatusBadgeComponent,
    PageHeaderComponent,
    PaginationComponent,
    CustomSelectComponent
  ],
  imports: [
    CommonModule,
    FormsModule
  ],
  exports: [
    ConfirmModalComponent,
    StatusBadgeComponent,
    PageHeaderComponent,
    PaginationComponent,
    CustomSelectComponent,
    CommonModule,
    FormsModule
  ]
})
export class SharedModule { }
