import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { catchError, Observable, throwError } from 'rxjs';

// --- Service (FR-A5, FR-A7) -----------------------------------------------------------

/**
 * BaseHttpService: API Abstraction Layer (Facade/Adapter Pattern).
 * All feature services should extend this to centralize API Gateway configuration,
 * error handling, and mandatory API versioning (FR-A7).
 */
@Injectable({
  providedIn: 'root'
})
export class BaseHttpService {
  protected http = inject(HttpClient);
  
  // Mandate API Versioning Adherence (FR-A7) and API Gateway usage (FR-A5)
  // This is the single, non-changing point of entry for the frontend.
  // Development: https://localhost:32768/api/v1
  // Production: Set via environment variables
  protected API_BASE_URL = this.getApiBaseUrl();

  private getApiBaseUrl(): string {
    const isDev = !this.isProduction();
    return isDev ? 'https://localhost:32768/api/v1' : 'https://api.enterprise-gateway.com/api/v1';
  }

  private isProduction(): boolean {
    return typeof document !== 'undefined' && document.location.hostname !== 'localhost';
  }

  /**
   * Standardized GET request with centralized error handling.
   * @param path - The resource path relative to the base URL (e.g., 'products/list').
   */
  protected get<T>(path: string): Observable<T> {
    const url = `${this.API_BASE_URL}/${path}`;
    return this.http.get<T>(url).pipe(
      catchError(error => {
        // Log the error using the dedicated logging tool (FR-A8)
        console.error(`[BaseHttpService] API Call failed for ${url}:`, error);
        
        let userMessage = 'An unexpected API error occurred.';
        if (error instanceof HttpErrorResponse) {
          // Translate error for consistent frontend display (FR-P5)
          userMessage = error.error?.message || `API Error: ${error.status}`;
        }
        return throwError(() => new Error(userMessage));
      })
    );
  }
  
  // Add post, put, delete, etc., methods here...
}
