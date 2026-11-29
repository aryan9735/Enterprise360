export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data?: T;
  errors?: string[];
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  pageIndex: number;
  pageSize: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

export interface UserProfile {
  id: number;
  email: string;
  firstName: string;
  lastName: string;
  role: 'Admin' | 'Manager' | 'Employee';
  departmentId?: number;
  departmentName?: string;
  position?: string;
  employeeId?: number;
  avatarUrl?: string;
}

export interface AuthResponse {
  accessToken: string;
  refreshToken: string;
  expiresAt: string;
  user: UserProfile;
}

export interface Employee {
  id: number;
  code?: string;
  userId: number;
  firstName: string;
  lastName: string;
  fullName: string;
  email: string;
  phone?: string;
  departmentId?: number;
  departmentName?: string;
  position: string;
  hireDate: string;
  status: 1 | 2 | 3; // 1: Active, 2: OnLeave, 3: Inactive
  salary?: number;
  managerId?: number;
  managerName?: string;
  avatarUrl?: string;
  location?: string;
  skills?: string;
  bio?: string;
  activeProjectsCount: number;
  pendingTasksCount: number;
}

export interface Department {
  id: number;
  name: string;
  code: string;
  description?: string;
  managerId?: number;
  managerName?: string;
  budget?: number;
  location?: string;
  createdAt: string;
  employeeCount: number;
  projectCount: number;
}

export interface Project {
  id: number;
  name: string;
  code: string;
  description?: string;
  departmentId?: number;
  departmentName?: string;
  managerId?: number;
  managerName?: string;
  status: 1 | 2 | 3 | 4 | 5; // 1: Planning, 2: Active, 3: OnHold, 4: Completed, 5: Cancelled
  priority: 1 | 2 | 3 | 4; // 1: Low, 2: Medium, 3: High, 4: Urgent
  startDate: string;
  endDate?: string;
  budget?: number;
  progressPercentage: number;
  createdAt: string;
  memberCount: number;
  taskCount: number;
  completedTaskCount: number;
  members?: ProjectMember[];
  milestones?: Milestone[];
}

export interface Milestone {
  id: number;
  projectId: number;
  title: string;
  description?: string;
  dueDate: string;
  status: 'Pending' | 'InProgress' | 'Completed';
  createdAt: string;
}

export interface ProjectMember {
  id: number;
  projectId: number;
  employeeId: number;
  employeeName: string;
  employeeEmail: string;
  position: string;
  roleInProject: string;
  joinedDate: string;
}

export interface TaskItem {
  id: number;
  title: string;
  description?: string;
  projectId: number;
  projectName: string;
  assigneeId?: number;
  assigneeName?: string;
  assigneeEmail?: string;
  creatorId?: number;
  creatorName?: string;
  status: 1 | 2 | 3 | 4; // 1: ToDo, 2: InProgress, 3: InReview, 4: Completed
  priority: 1 | 2 | 3 | 4; // 1: Low, 2: Medium, 3: High, 4: Urgent
  dueDate?: string;
  estimatedHours: number;
  actualHours: number;
  completedAt?: string;
  createdAt: string;
  notes?: string;
  isOverdue?: boolean;
  commentsCount?: number;
  comments?: TaskComment[];
}

export interface TaskComment {
  id: number;
  taskId: number;
  authorId: number;
  authorName: string;
  authorEmail?: string;
  authorAvatarUrl?: string;
  commentText: string;
  createdAt: string;
}

export interface Meeting {
  id: number;
  title: string;
  description?: string;
  organizerId: number;
  organizerName: string;
  startTime: string;
  endTime: string;
  location?: string;
  meetingLink?: string;
  status: 1 | 2 | 3 | 4; // 1: Scheduled, 2: InProgress, 3: Completed, 4: Cancelled
  createdAt: string;
  attendees: MeetingAttendee[];
}

export interface MeetingAttendee {
  id: number;
  meetingId: number;
  employeeId: number;
  employeeName: string;
  employeeEmail: string;
  status: 1 | 2 | 3 | 4; // 1: Pending, 2: Accepted, 3: Declined, 4: Tentative
}

export interface DocumentItem {
  id: number;
  title: string;
  description?: string;
  fileName: string;
  filePath: string;
  fileSizeBytes: number;
  fileType: string;
  category: string;
  departmentId?: number;
  departmentName?: string;
  projectId?: number;
  projectName?: string;
  taskId?: number;
  taskTitle?: string;
  meetingId?: number;
  meetingTitle?: string;
  uploadedById: number;
  uploadedByName: string;
  isPublic: boolean;
  createdAt: string;
  versions?: DocumentVersion[];
}

export interface DocumentVersion {
  id: number;
  documentId: number;
  versionNumber: number;
  fileName: string;
  filePath: string;
  fileSizeBytes: number;
  uploadedById: number;
  uploadedByName: string;
  changeSummary?: string;
  uploadedAt: string;
}

export interface NotificationItem {
  id: number;
  userId?: number;
  recipientName?: string;
  recipientRole?: string;
  title: string;
  message: string;
  type: 1 | 2 | 3 | 4; // 1: Info, 2: Success, 3: Warning, 4: Alert
  linkUrl?: string;
  isRead: boolean;
  createdAt: string;
}

export interface AuditLogItem {
  id: number;
  userId?: number;
  userEmail: string;
  action: string;
  entityName: string;
  entityId?: string;
  details?: string;
  ipAddress?: string;
  timestamp: string;
}

export interface SystemSettingItem {
  key: string;
  value: string;
  description: string;
  category: string;
  updatedAt: string;
  updatedBy?: string;
}

export interface AdminDashboardData {
  totalEmployees: number;
  activeEmployees: number;
  totalDepartments: number;
  totalProjects: number;
  activeProjects: number;
  totalTasks: number;
  pendingTasks: number;
  completedTasks: number;
  upcomingMeetings: number;
  totalDocuments: number;
  recentActivities: { title: string; description: string; timeAgo: string; timestamp: string; type: string; }[];
  departmentWorkloads: { departmentName: string; employeeCount: number; activeProjectsCount: number; pendingTasksCount: number; }[];
  projectStatusCounts: { status: string; count: number; }[];
}

export interface ManagerDashboardData {
  teamSize: number;
  activeProjects: number;
  pendingTasks: number;
  overdueTasks: number;
  upcomingMeetings: number;
  departmentName: string;
  teamMembers: Employee[];
  managedProjects: Project[];
  priorityTeamTasks: TaskItem[];
  upcomingTeamMeetings: Meeting[];
}

export interface EmployeeDashboardData {
  activeProjectsCount: number;
  pendingTasksCount: number;
  overdueTasksCount: number;
  completedTasksCount: number;
  upcomingMeetingsCount: number;
  unreadNotificationsCount: number;
  myTasks: TaskItem[];
  myProjects: Project[];
  myMeetings: Meeting[];
  recentDocuments: DocumentItem[];
  recentNotifications: NotificationItem[];
}
