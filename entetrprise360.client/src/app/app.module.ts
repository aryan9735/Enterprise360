import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { HttpClientModule, HTTP_INTERCEPTORS } from '@angular/common/http';
import { DragDropModule } from '@angular/cdk/drag-drop';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { SharedModule } from './shared/shared.module';

// Interceptors & Guards
import { JwtInterceptor } from './core/interceptors/jwt.interceptor';

// Auth Pages
import { LoginComponent } from './auth/login/login.component';
import { ForbiddenComponent } from './auth/forbidden/forbidden.component';
import { NotFoundComponent } from './auth/not-found/not-found.component';

// Layouts
import { AdminLayoutComponent } from './layouts/admin-layout/admin-layout.component';
import { ManagerLayoutComponent } from './layouts/manager-layout/manager-layout.component';
import { EmployeeLayoutComponent } from './layouts/employee-layout/employee-layout.component';

// Admin Portal Pages
import { AdminDashboardComponent } from './portals/admin/dashboard/admin-dashboard.component';
import { AdminUsersComponent } from './portals/admin/users/users.component';
import { AdminEmployeesComponent } from './portals/admin/employees/employees.component';
import { AdminDepartmentsComponent } from './portals/admin/departments/departments.component';
import { AdminProjectsComponent } from './portals/admin/projects/projects.component';
import { AdminTasksComponent } from './portals/admin/tasks/tasks.component';
import { AdminMeetingsComponent } from './portals/admin/meetings/meetings.component';
import { AdminDocumentsComponent } from './portals/admin/documents/documents.component';
import { AdminNotificationsComponent } from './portals/admin/notifications/notifications.component';
import { AdminReportsComponent } from './portals/admin/reports/reports.component';
import { AdminAuditLogsComponent } from './portals/admin/audit-logs/audit-logs.component';
import { AdminSettingsComponent } from './portals/admin/settings/settings.component';

// Manager Portal Pages
import { ManagerDashboardComponent } from './portals/manager/dashboard/manager-dashboard.component';
import { ManagerTeamComponent } from './portals/manager/team/team.component';
import { ManagerProjectsComponent } from './portals/manager/projects/manager-projects.component';
import { ManagerTasksComponent } from './portals/manager/tasks/manager-tasks.component';
import { ManagerMeetingsComponent } from './portals/manager/meetings/manager-meetings.component';
import { ManagerDocumentsComponent } from './portals/manager/documents/manager-documents.component';
import { ManagerNotificationsComponent } from './portals/manager/notifications/manager-notifications.component';
import { ManagerReportsComponent } from './portals/manager/reports/manager-reports.component';

// Employee Portal Pages
import { EmployeeDashboardComponent } from './portals/employee/dashboard/employee-dashboard.component';
import { EmployeeProfileComponent } from './portals/employee/profile/profile.component';
import { EmployeeProjectsComponent } from './portals/employee/projects/employee-projects.component';
import { EmployeeTasksComponent } from './portals/employee/tasks/employee-tasks.component';
import { EmployeeMeetingsComponent } from './portals/employee/meetings/employee-meetings.component';
import { EmployeeDocumentsComponent } from './portals/employee/documents/employee-documents.component';
import { EmployeeNotificationsComponent } from './portals/employee/notifications/employee-notifications.component';
import { EmployeeSettingsComponent } from './portals/employee/settings/employee-settings.component';

@NgModule({
  declarations: [
    AppComponent,

    // Auth & Error Pages
    LoginComponent,
    ForbiddenComponent,
    NotFoundComponent,

    // Layouts
    AdminLayoutComponent,
    ManagerLayoutComponent,
    EmployeeLayoutComponent,

    // Admin Portal
    AdminDashboardComponent,
    AdminUsersComponent,
    AdminEmployeesComponent,
    AdminDepartmentsComponent,
    AdminProjectsComponent,
    AdminTasksComponent,
    AdminMeetingsComponent,
    AdminDocumentsComponent,
    AdminNotificationsComponent,
    AdminReportsComponent,
    AdminAuditLogsComponent,
    AdminSettingsComponent,

    // Manager Portal
    ManagerDashboardComponent,
    ManagerTeamComponent,
    ManagerProjectsComponent,
    ManagerTasksComponent,
    ManagerMeetingsComponent,
    ManagerDocumentsComponent,
    ManagerNotificationsComponent,
    ManagerReportsComponent,

    // Employee Portal
    EmployeeDashboardComponent,
    EmployeeProfileComponent,
    EmployeeProjectsComponent,
    EmployeeTasksComponent,
    EmployeeMeetingsComponent,
    EmployeeDocumentsComponent,
    EmployeeNotificationsComponent,
    EmployeeSettingsComponent
  ],
  imports: [
    BrowserModule,
    FormsModule,
    ReactiveFormsModule,
    HttpClientModule,
    AppRoutingModule,
    SharedModule,
    DragDropModule
  ],
  providers: [
    {
      provide: HTTP_INTERCEPTORS,
      useClass: JwtInterceptor,
      multi: true
    }
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
