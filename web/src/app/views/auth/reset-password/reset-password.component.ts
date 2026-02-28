import { Component, ChangeDetectionStrategy, inject, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink, ActivatedRoute } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../../environments/environment';

@Component({
  selector: 'app-reset-password',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './reset-password.component.html',
  styleUrl: './reset-password.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ResetPasswordComponent implements OnInit {
  private http  = inject(HttpClient);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private readonly apiUrl = `${environment.apiUrl}/auth`;

  email       = '';
  token       = '';
  newPassword = '';
  isLoading   = signal(false);
  success     = signal(false);
  error       = signal<string | null>(null);

  ngOnInit(): void {
    this.token = this.route.snapshot.queryParamMap.get('token') ?? '';
    this.email = this.route.snapshot.queryParamMap.get('email') ?? '';
  }

  onSubmit(): void {
    if (!this.newPassword || this.newPassword.length < 8) return;
    this.isLoading.set(true);
    this.error.set(null);

    this.http.post(`${this.apiUrl}/reset-password`, {
      email:       this.email,
      token:       this.token,
      newPassword: this.newPassword
    }).subscribe({
      next: () => {
        this.isLoading.set(false);
        this.success.set(true);
        setTimeout(() => this.router.navigate(['/login']), 2000);
      },
      error: err => {
        this.isLoading.set(false);
        this.error.set(err.error?.message ?? 'Reset failed. The link may have expired.');
      }
    });
  }
}
