import { Injectable, signal, computed } from '@angular/core';

// --- Service (FR-P3: Global Loading State) --------------------------------------------

/**
 * LoaderService: Manages a centralized, application-wide loading state (FR-P3).
 * It uses a counter to ensure multiple concurrent API calls are handled correctly.
 */
@Injectable({
  providedIn: 'root'
})
export class LoaderService {
  // Tracks the number of active HTTP requests
  private readonly _activeRequests = signal(0);

  // Public computed signal: true if any request is active
  public readonly isLoading = computed(() => this._activeRequests() > 0);

  /**
   * Called at the start of an HTTP request.
   */
  startRequest() {
    this._activeRequests.update(count => count + 1);
    console.log(`[LoaderService] Request started. Active: ${this._activeRequests()}`);
  }

  /**
   * Called when an HTTP request completes (success or error).
   */
  stopRequest() {
    // Ensure the count never drops below zero
    this._activeRequests.update(count => Math.max(0, count - 1));
    console.log(`[LoaderService] Request finished. Active: ${this._activeRequests()}`);
  }
}
