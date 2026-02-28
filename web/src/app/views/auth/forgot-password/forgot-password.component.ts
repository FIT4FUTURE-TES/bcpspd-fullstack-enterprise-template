import { Component, ChangeDetectionStrategy, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../../environments/environment';

@Component({
  selector: 'app-forgot-password',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './forgot-password.component.html',
  styleUrl: './forgot-password.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ForgotPasswordComponent {
  private http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/auth`;

  email     = '';
  isLoading = signal(false);
  submitted = signal(false);

  onSubmit(): void {
    if (!this.email) return;
    this.isLoading.set(true);

    this.http.post(`${this.apiUrl}/forgot-password`, { email: this.email }).subscribe({
      next:  () => { this.isLoading.set(false); this.submitted.set(true); },
      error: () => { this.isLoading.set(false); this.submitted.set(true); } // always show success
    });
  }
}
