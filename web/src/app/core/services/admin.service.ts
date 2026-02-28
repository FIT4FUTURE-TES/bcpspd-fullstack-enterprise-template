import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface AdminUser {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  role: string;
  isActive: boolean;
  twoFactorEnabled: boolean;
  isLockedOut: boolean;
  createdAt: string;
}

export interface UserListResponse {
  users: AdminUser[];
  total: number;
  page: number;
  pageSize: number;
}

export interface InviteResponse {
  token: string;
  email: string;
  role: string;
  expiresAt: string;
}

@Injectable({ providedIn: 'root' })
export class AdminService {
  private http    = inject(HttpClient);
  private baseUrl = `${environment.apiUrl}/v1`;

  getUsers(page = 1, pageSize = 20): Observable<UserListResponse> {
    return this.http.get<UserListResponse>(`${this.baseUrl}/user?page=${page}&pageSize=${pageSize}`);
  }

  setUserStatus(userId: string, isActive: boolean): Observable<{ message: string }> {
    return this.http.patch<{ message: string }>(`${this.baseUrl}/user/${userId}/status`, { isActive });
  }

  setUserRole(userId: string, role: string): Observable<{ message: string }> {
    return this.http.patch<{ message: string }>(`${this.baseUrl}/user/${userId}/role`, { role });
  }

  unlockUser(userId: string): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(`${this.baseUrl}/user/${userId}/unlock`, {});
  }

  createInvite(email: string, role: string): Observable<InviteResponse> {
    return this.http.post<InviteResponse>(`${this.baseUrl}/invites`, { email, role });
  }
}
