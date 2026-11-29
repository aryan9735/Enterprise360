import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { AuthGuard } from './core/guards/auth.guard';
import { RoleGuard } from './core/guards/role.guard';

import { LoginComponent } from './auth/login/login.component';
import { ForbiddenComponent } from './auth/forbidden/forbidden.component';
import { NotFoundComponent } from './auth/not-found/not-found.component';

import { AdminLayoutComponent } from './layouts/admin-layout/admin-layout.component';
import { ManagerLayoutComponent } from './layouts/manager-layout/manager-layout.component';
import { EmployeeLayoutComponent } from './layouts/employee-layout/employee-layout.component';

// Admin Pages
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

// Manager Pages
import { ManagerDashboardComponent } from './portals/manager/dashboard/manager-dashboard.component';
import { ManagerTeamComponent } from './portals/manager/team/team.component';
import { ManagerProjectsComponent } from './portals/manager/projects/manager-projects.component';
import { ManagerTasksComponent } from './portals/manager/tasks/manager-tasks.component';
import { ManagerMeetingsComponent } from './portals/manager/meetings/manager-meetings.component';
import { ManagerDocumentsComponent } from './portals/manager/documents/manager-documents.component';
import { ManagerNotificationsComponent } from './portals/manager/notifications/manager-notifications.component';
import { ManagerReportsComponent } from './portals/manager/reports/manager-reports.component';

// Employee Pages
import { EmployeeDashboardComponent } from './portals/employee/dashboard/employee-dashboard.component';
import { EmployeeProfileComponent } from './portals/employee/profile/profile.component';
import { EmployeeProjectsComponent } from './portals/employee/projects/employee-projects.component';
import { EmployeeTasksComponent } from './portals/employee/tasks/employee-tasks.component';
import { EmployeeMeetingsComponent } from './portals/employee/meetings/employee-meetings.component';
import { EmployeeDocumentsComponent } from './portals/employee/documents/employee-documents.component';
import { EmployeeNotificationsComponent } from './portals/employee/notifications/employee-notifications.component';
import { EmployeeSettingsComponent } from './portals/employee/settings/employee-settings.component';

const routes: Routes = [
  { path: 'login', component: LoginComponent },
  { path: 'forbidden', component: ForbiddenComponent },
  { path: '404', component: NotFoundComponent },

  // Admin Portal Tree
  {
    path: 'admin',
    component: AdminLayoutComponent,
    canActivate: [AuthGuard, RoleGuard],
    data: { roles: ['Admin'] },
    children: [
      { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
      { path: 'dashboard', component: AdminDashboardComponent },
      { path: 'users', component: AdminUsersComponent },
      { path: 'employees', component: AdminEmployeesComponent },
      { path: 'departments', component: AdminDepartmentsComponent },
      { path: 'projects', component: AdminProjectsComponent },
      { path: 'tasks', component: AdminTasksComponent },
      { path: 'meetings', component: AdminMeetingsComponent },
      { path: 'documents', component: AdminDocumentsComponent },
      { path: 'notifications', component: AdminNotificationsComponent },
      { path: 'broadcasts', component: AdminNotificationsComponent },
      { path: 'reports', component: AdminReportsComponent },
      { path: 'audit-logs', component: AdminAuditLogsComponent },
      { path: 'settings', component: AdminSettingsComponent }
    ]
  },

  // Manager Portal Tree
  {
    path: 'manager',
    component: ManagerLayoutComponent,
    canActivate: [AuthGuard, RoleGuard],
    data: { roles: ['Manager'] },
    children: [
      { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
      { path: 'dashboard', component: ManagerDashboardComponent },
      { path: 'team', component: ManagerTeamComponent },
      { path: 'projects', component: ManagerProjectsComponent },
      { path: 'tasks', component: ManagerTasksComponent },
      { path: 'meetings', component: ManagerMeetingsComponent },
      { path: 'documents', component: ManagerDocumentsComponent },
      { path: 'notifications', component: ManagerNotificationsComponent },
      { path: 'broadcasts', redirectTo: 'notifications', pathMatch: 'full' },
      { path: 'reports', component: ManagerReportsComponent }
    ]
  },

  // Employee Portal Tree
  {
    path: 'employee',
    component: EmployeeLayoutComponent,
    canActivate: [AuthGuard, RoleGuard],
    data: { roles: ['Employee'] },
    children: [
      { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
      { path: 'dashboard', component: EmployeeDashboardComponent },
      { path: 'profile', component: EmployeeProfileComponent },
      { path: 'projects', component: EmployeeProjectsComponent },
      { path: 'tasks', component: EmployeeTasksComponent },
      { path: 'meetings', component: EmployeeMeetingsComponent },
      { path: 'documents', component: EmployeeDocumentsComponent },
      { path: 'notifications', component: EmployeeNotificationsComponent },
      { path: 'broadcasts', redirectTo: 'notifications', pathMatch: 'full' },
      { path: 'settings', component: EmployeeSettingsComponent }
    ]
  },

  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: '**', redirectTo: '404' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes, { useHash: false })],
  exports: [RouterModule]
})
export class AppRoutingModule { }
