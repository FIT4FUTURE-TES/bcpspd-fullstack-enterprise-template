import { Component, ChangeDetectionStrategy, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class LoginComponent {
  authService  = inject(AuthService);
  router       = inject(Router);

  email        = '';
  password     = '';
  mfaCode      = '';
  showPassword = signal(false);

  onLogin(): void {
    if (!this.email || !this.password) return;
    this.authService.login({ email: this.email, password: this.password }).subscribe({
      next: response => {
        if (!('mfaRequired' in response)) {
          this.router.navigate(['/dashboard']);
        }
        // mfaRequired=true: template automatically shows MFA step via authService.mfaRequired()
      },
      error: () => {}
    });
  }

  onVerifyMfa(): void {
    if (!this.mfaCode || this.mfaCode.length !== 6) return;
    this.authService.verifyMfa(this.mfaCode).subscribe({
      next: () => this.router.navigate(['/dashboard']),
      error: () => {}
    });
  }

  togglePassword(): void {
    this.showPassword.update(v => !v);
  }
}
