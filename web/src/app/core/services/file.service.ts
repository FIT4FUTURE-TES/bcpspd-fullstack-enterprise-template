import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpEventType, HttpRequest } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface FileItem {
  id: string;
  originalFileName: string;
  contentType: string;
  sizeBytes: number;
  uploadedAt: string;
  uploadedBy: string;
}

export interface FileListResponse {
  items: FileItem[];
  totalCount: number;
  page: number;
  pageSize: number;
}

export interface DownloadResponse {
  downloadUrl: string;
  originalFileName: string;
  expiresAt: string;
}

export interface UploadProgress {
  progress: number;
  done: boolean;
  fileId?: string;
}

@Injectable({ providedIn: 'root' })
export class FileService {
  private http    = inject(HttpClient);
  private baseUrl = `${environment.apiUrl}/v1/files`;

  list(page = 1, pageSize = 20): Observable<FileListResponse> {
    return this.http.get<FileListResponse>(`${this.baseUrl}?page=${page}&pageSize=${pageSize}`);
  }

  upload(file: File): Observable<UploadProgress> {
    const formData = new FormData();
    formData.append('file', file);
    const req = new HttpRequest('POST', `${this.baseUrl}/upload`, formData, { reportProgress: true });
    return this.http.request(req).pipe(
      map(event => {
        if (event.type === HttpEventType.UploadProgress) {
          return { progress: event.total ? Math.round(100 * event.loaded / event.total) : 0, done: false };
        }
        if (event.type === HttpEventType.Response) {
          return { progress: 100, done: true, fileId: (event.body as { id?: string })?.id };
        }
        return { progress: 0, done: false };
      })
    );
  }

  getDownloadUrl(fileId: string): Observable<DownloadResponse> {
    return this.http.get<DownloadResponse>(`${this.baseUrl}/${fileId}/download`);
  }

  delete(fileId: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${fileId}`);
  }
}
