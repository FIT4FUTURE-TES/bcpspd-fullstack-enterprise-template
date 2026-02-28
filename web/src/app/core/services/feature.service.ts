import { computed, Injectable, signal } from '@angular/core';
import { finalize } from 'rxjs';
import { BaseHttpService } from './base-http.service';

// --- Interfaces -----------------------------------------------------------------------

export interface FeatureState<T> {
  data: T | null;
  isLoading: boolean;
  error: string | null;
}

// --- Service (FR-A5, FR-A3.4) ---------------------------------------------------------

/**
 * FeatureService: Demonstrates consuming the BaseHttpService and implementing Feature State (FR-A3.4).
 */
@Injectable()
export class FeatureService extends BaseHttpService {
  private readonly _dataState = signal<FeatureState<any>>({ data: null, isLoading: false, error: null });
  public readonly dataState = this._dataState.asReadonly();

  loadFeatureData() {
    this._dataState.set({ data: null, isLoading: true, error: null });
    
    // Example: fetching a resource from the API Gateway (FR-A5)
    this.get<any>('products/list').pipe(
      finalize(() => this._dataState.update(s => ({ ...s, isLoading: false }))),
    ).subscribe({
      next: (data) => {
        // Simulate received data for demonstration
        const simulatedData = [
          { name: 'Product A', role: 'USER', id: 1 },
          { name: 'Product B (Admin Only)', role: 'ADMIN', id: 2 },
        ];
        this._dataState.update(s => ({ ...s, data: simulatedData }));
        console.log('[FeatureService] Feature data loaded successfully.');
      },
      error: (error: Error) => {
        this._dataState.update(s => ({ ...s, error: error.message }));
        console.error('[FeatureService] Failed to load feature data.');
      }
    });
  }
}
