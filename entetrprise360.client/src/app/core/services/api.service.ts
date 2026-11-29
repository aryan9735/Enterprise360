import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  ApiResponse,
  PagedResult,
  Employee,
  Department,
  Project,
  Milestone,
  TaskItem,
  TaskComment,
  Meeting,
  DocumentItem,
  DocumentVersion,
  NotificationItem,
  AuditLogItem,
  SystemSettingItem,
  AdminDashboardData,
  ManagerDashboardData,
  EmployeeDashboardData,
  UserProfile
} from '../models/models';

@Injectable({
  providedIn: 'root'
})
export class ApiService {
  private baseUrl = '/api';

  constructor(private http: HttpClient) {}

  // Dashboard
  getAdminDashboard(): Observable<ApiResponse<AdminDashboardData>> {
    return this.http.get<ApiResponse<AdminDashboardData>>(`${this.baseUrl}/dashboard/admin`);
  }

  getManagerDashboard(): Observable<ApiResponse<ManagerDashboardData>> {
    return this.http.get<ApiResponse<ManagerDashboardData>>(`${this.baseUrl}/dashboard/manager`);
  }

  getEmployeeDashboard(): Observable<ApiResponse<EmployeeDashboardData>> {
    return this.http.get<ApiResponse<EmployeeDashboardData>>(`${this.baseUrl}/dashboard/employee`);
  }

  // Users
  getUsers(params?: { search?: string; role?: string; isActive?: boolean }): Observable<ApiResponse<UserProfile[]>> {
    let httpParams = new HttpParams();
    if (params?.search) httpParams = httpParams.set('search', params.search);
    if (params?.role) httpParams = httpParams.set('role', params.role);
    if (params?.isActive !== undefined) httpParams = httpParams.set('isActive', params.isActive.toString());
    return this.http.get<ApiResponse<UserProfile[]>>(`${this.baseUrl}/users`, { params: httpParams });
  }

  createUser(data: any): Observable<ApiResponse<UserProfile>> {
    return this.http.post<ApiResponse<UserProfile>>(`${this.baseUrl}/users`, data);
  }

  updateUser(id: number, data: any): Observable<ApiResponse<UserProfile>> {
    return this.http.put<ApiResponse<UserProfile>>(`${this.baseUrl}/users/${id}`, data);
  }

  deleteUser(id: number): Observable<ApiResponse<boolean>> {
    return this.http.delete<ApiResponse<boolean>>(`${this.baseUrl}/users/${id}`);
  }

  // Employees
  getEmployees(params?: { search?: string; departmentId?: number; status?: number }): Observable<ApiResponse<Employee[]>> {
    let httpParams = new HttpParams();
    if (params?.search) httpParams = httpParams.set('search', params.search);
    if (params?.departmentId) httpParams = httpParams.set('departmentId', params.departmentId.toString());
    if (params?.status) httpParams = httpParams.set('status', params.status.toString());
    return this.http.get<ApiResponse<Employee[]>>(`${this.baseUrl}/employees`, { params: httpParams });
  }

  getEmployeeById(id: number): Observable<ApiResponse<Employee>> {
    return this.http.get<ApiResponse<Employee>>(`${this.baseUrl}/employees/${id}`);
  }

  createEmployee(data: any): Observable<ApiResponse<Employee>> {
    return this.http.post<ApiResponse<Employee>>(`${this.baseUrl}/employees`, data);
  }

  updateEmployee(id: number, data: any): Observable<ApiResponse<Employee>> {
    return this.http.put<ApiResponse<Employee>>(`${this.baseUrl}/employees/${id}`, data);
  }

  deleteEmployee(id: number): Observable<ApiResponse<boolean>> {
    return this.http.delete<ApiResponse<boolean>>(`${this.baseUrl}/employees/${id}`);
  }

  // Departments
  getDepartments(search?: string): Observable<ApiResponse<Department[]>> {
    let params = new HttpParams();
    if (search) params = params.set('search', search);
    return this.http.get<ApiResponse<Department[]>>(`${this.baseUrl}/departments`, { params });
  }

  getDepartmentById(id: number): Observable<ApiResponse<Department>> {
    return this.http.get<ApiResponse<Department>>(`${this.baseUrl}/departments/${id}`);
  }

  createDepartment(data: any): Observable<ApiResponse<Department>> {
    return this.http.post<ApiResponse<Department>>(`${this.baseUrl}/departments`, data);
  }

  updateDepartment(id: number, data: any): Observable<ApiResponse<Department>> {
    return this.http.put<ApiResponse<Department>>(`${this.baseUrl}/departments/${id}`, data);
  }

  deleteDepartment(id: number): Observable<ApiResponse<boolean>> {
    return this.http.delete<ApiResponse<boolean>>(`${this.baseUrl}/departments/${id}`);
  }

  // Projects
  getProjects(params?: { search?: string; status?: number; departmentId?: number }): Observable<ApiResponse<Project[]>> {
    let httpParams = new HttpParams();
    if (params?.search) httpParams = httpParams.set('search', params.search);
    if (params?.status) httpParams = httpParams.set('status', params.status.toString());
    if (params?.departmentId) httpParams = httpParams.set('departmentId', params.departmentId.toString());
    return this.http.get<ApiResponse<Project[]>>(`${this.baseUrl}/projects`, { params: httpParams });
  }

  getProjectById(id: number): Observable<ApiResponse<Project>> {
    return this.http.get<ApiResponse<Project>>(`${this.baseUrl}/projects/${id}`);
  }

  createProject(data: any): Observable<ApiResponse<Project>> {
    return this.http.post<ApiResponse<Project>>(`${this.baseUrl}/projects`, data);
  }

  updateProject(id: number, data: any): Observable<ApiResponse<Project>> {
    return this.http.put<ApiResponse<Project>>(`${this.baseUrl}/projects/${id}`, data);
  }

  deleteProject(id: number): Observable<ApiResponse<boolean>> {
    return this.http.delete<ApiResponse<boolean>>(`${this.baseUrl}/projects/${id}`);
  }

  getProjectMilestones(projectId: number): Observable<ApiResponse<Milestone[]>> {
    return this.http.get<ApiResponse<Milestone[]>>(`${this.baseUrl}/projects/${projectId}/milestones`);
  }

  createMilestone(projectId: number, data: { title: string; description?: string; dueDate: string; status: string }): Observable<ApiResponse<Milestone>> {
    return this.http.post<ApiResponse<Milestone>>(`${this.baseUrl}/projects/${projectId}/milestones`, data);
  }

  updateMilestone(projectId: number, milestoneId: number, data: { title: string; description?: string; dueDate: string; status: string }): Observable<ApiResponse<Milestone>> {
    return this.http.put<ApiResponse<Milestone>>(`${this.baseUrl}/projects/${projectId}/milestones/${milestoneId}`, data);
  }

  deleteMilestone(projectId: number, milestoneId: number): Observable<ApiResponse<boolean>> {
    return this.http.delete<ApiResponse<boolean>>(`${this.baseUrl}/projects/${projectId}/milestones/${milestoneId}`);
  }

  // Tasks
  getTasks(params?: { search?: string; projectId?: number; assigneeId?: number; status?: number; priority?: number }): Observable<ApiResponse<TaskItem[]>> {
    let httpParams = new HttpParams();
    if (params?.search) httpParams = httpParams.set('search', params.search);
    if (params?.projectId) httpParams = httpParams.set('projectId', params.projectId.toString());
    if (params?.assigneeId) httpParams = httpParams.set('assigneeId', params.assigneeId.toString());
    if (params?.status) httpParams = httpParams.set('status', params.status.toString());
    if (params?.priority) httpParams = httpParams.set('priority', params.priority.toString());
    return this.http.get<ApiResponse<TaskItem[]>>(`${this.baseUrl}/tasks`, { params: httpParams });
  }

  getTaskById(id: number): Observable<ApiResponse<TaskItem>> {
    return this.http.get<ApiResponse<TaskItem>>(`${this.baseUrl}/tasks/${id}`);
  }

  createTask(data: any): Observable<ApiResponse<TaskItem>> {
    return this.http.post<ApiResponse<TaskItem>>(`${this.baseUrl}/tasks`, data);
  }

  updateTask(id: number, data: any): Observable<ApiResponse<TaskItem>> {
    return this.http.put<ApiResponse<TaskItem>>(`${this.baseUrl}/tasks/${id}`, data);
  }

  updateTaskStatus(id: number, status: number, actualHours?: number, notes?: string): Observable<ApiResponse<TaskItem>> {
    return this.http.put<ApiResponse<TaskItem>>(`${this.baseUrl}/tasks/${id}/status`, { status, actualHours, notes });
  }

  deleteTask(id: number): Observable<ApiResponse<boolean>> {
    return this.http.delete<ApiResponse<boolean>>(`${this.baseUrl}/tasks/${id}`);
  }

  getTaskComments(taskId: number): Observable<ApiResponse<TaskComment[]>> {
    return this.http.get<ApiResponse<TaskComment[]>>(`${this.baseUrl}/tasks/${taskId}/comments`);
  }

  addTaskComment(taskId: number, commentText: string): Observable<ApiResponse<TaskComment>> {
    return this.http.post<ApiResponse<TaskComment>>(`${this.baseUrl}/tasks/${taskId}/comments`, { commentText });
  }

  // Meetings
  getMeetings(params?: { search?: string; upcomingOnly?: boolean }): Observable<ApiResponse<Meeting[]>> {
    let httpParams = new HttpParams();
    if (params?.search) httpParams = httpParams.set('search', params.search);
    if (params?.upcomingOnly !== undefined) httpParams = httpParams.set('upcomingOnly', params.upcomingOnly.toString());
    return this.http.get<ApiResponse<Meeting[]>>(`${this.baseUrl}/meetings`, { params: httpParams });
  }

  getMeetingById(id: number): Observable<ApiResponse<Meeting>> {
    return this.http.get<ApiResponse<Meeting>>(`${this.baseUrl}/meetings/${id}`);
  }

  createMeeting(data: any): Observable<ApiResponse<Meeting>> {
    return this.http.post<ApiResponse<Meeting>>(`${this.baseUrl}/meetings`, data);
  }

  updateMeetingRsvp(id: number, status: number): Observable<ApiResponse<boolean>> {
    return this.http.put<ApiResponse<boolean>>(`${this.baseUrl}/meetings/${id}/rsvp`, status);
  }

  deleteMeeting(id: number): Observable<ApiResponse<boolean>> {
    return this.http.delete<ApiResponse<boolean>>(`${this.baseUrl}/meetings/${id}`);
  }

  // Documents
  getDocuments(params?: { search?: string; category?: string; departmentId?: number; projectId?: number }): Observable<ApiResponse<DocumentItem[]>> {
    let httpParams = new HttpParams();
    if (params?.search) httpParams = httpParams.set('search', params.search);
    if (params?.category) httpParams = httpParams.set('category', params.category);
    if (params?.departmentId) httpParams = httpParams.set('departmentId', params.departmentId.toString());
    if (params?.projectId) httpParams = httpParams.set('projectId', params.projectId.toString());
    return this.http.get<ApiResponse<DocumentItem[]>>(`${this.baseUrl}/documents`, { params: httpParams });
  }

  createDocument(formData: FormData): Observable<ApiResponse<DocumentItem>> {
    return this.http.post<ApiResponse<DocumentItem>>(`${this.baseUrl}/documents`, formData);
  }

  uploadDocumentVersion(id: number, formData: FormData): Observable<ApiResponse<DocumentVersion>> {
    return this.http.post<ApiResponse<DocumentVersion>>(`${this.baseUrl}/documents/${id}/versions`, formData);
  }

  downloadDocument(id: number, versionId?: number): Observable<Blob> {
    let params = new HttpParams();
    if (versionId) params = params.set('versionId', versionId.toString());
    return this.http.get(`${this.baseUrl}/documents/${id}/download`, {
      params,
      responseType: 'blob'
    });
  }

  deleteDocument(id: number): Observable<ApiResponse<boolean>> {
    return this.http.delete<ApiResponse<boolean>>(`${this.baseUrl}/documents/${id}`);
  }

  // Notifications
  getNotifications(unreadOnly?: boolean, all?: boolean): Observable<ApiResponse<NotificationItem[]>> {
    let params = new HttpParams();
    if (unreadOnly !== undefined) params = params.set('unreadOnly', unreadOnly.toString());
    if (all !== undefined) params = params.set('all', all.toString());
    return this.http.get<ApiResponse<NotificationItem[]>>(`${this.baseUrl}/notifications`, { params });
  }

  deleteNotification(id: number): Observable<ApiResponse<boolean>> {
    return this.http.delete<ApiResponse<boolean>>(`${this.baseUrl}/notifications/${id}`);
  }

  markNotificationAsRead(id: number): Observable<ApiResponse<boolean>> {
    return this.http.put<ApiResponse<boolean>>(`${this.baseUrl}/notifications/${id}/read`, {});
  }

  markAllNotificationsAsRead(): Observable<ApiResponse<boolean>> {
    return this.http.put<ApiResponse<boolean>>(`${this.baseUrl}/notifications/read-all`, {});
  }

  broadcastNotification(data: any): Observable<ApiResponse<boolean>> {
    return this.http.post<ApiResponse<boolean>>(`${this.baseUrl}/notifications/broadcast`, data);
  }

  // Audit Logs
  getAuditLogs(params?: { search?: string; action?: string; entityName?: string; page?: number; pageSize?: number }): Observable<ApiResponse<PagedResult<AuditLogItem>>> {
    let httpParams = new HttpParams();
    if (params?.search) httpParams = httpParams.set('search', params.search);
    if (params?.action) httpParams = httpParams.set('action', params.action);
    if (params?.entityName) httpParams = httpParams.set('entityName', params.entityName);
    if (params?.page) httpParams = httpParams.set('page', params.page.toString());
    if (params?.pageSize) httpParams = httpParams.set('pageSize', params.pageSize.toString());
    return this.http.get<ApiResponse<PagedResult<AuditLogItem>>>(`${this.baseUrl}/auditlogs`, { params: httpParams });
  }

  // Reports
  getReportsSummary(): Observable<ApiResponse<any>> {
    return this.http.get<ApiResponse<any>>(`${this.baseUrl}/reports/summary`);
  }

  // Settings
  getSystemSettings(): Observable<ApiResponse<SystemSettingItem[]>> {
    return this.http.get<ApiResponse<SystemSettingItem[]>>(`${this.baseUrl}/settings/system`);
  }

  updateSystemSetting(key: string, value: string): Observable<ApiResponse<boolean>> {
    return this.http.put<ApiResponse<boolean>>(`${this.baseUrl}/settings/system/${key}`, { value });
  }
}
