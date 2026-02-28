import { inject } from '@angular/core';
import { Router, Routes } from '@angular/router';
import { AuthService } from './core/services/auth.service';
import { roleGuard } from './core/guards/role.guard';

const authGuard = () => {
  const authService = inject(AuthService);
  const router      = inject(Router);
  if (authService.isAuthenticated()) return true;
  return router.createUrlTree(['/login']);
};

export const routes: Routes = [
  // ── Public routes (no shell) ──────────────────────────────────────
  {
    path: 'login',
    loadComponent: () => import('./views/auth/login/login.component').then(m => m.LoginComponent),
  },
  {
    path: 'forgot-password',
    loadComponent: () => import('./views/auth/forgot-password/forgot-password.component').then(m => m.ForgotPasswordComponent),
  },
  {
    path: 'reset-password',
    loadComponent: () => import('./views/auth/reset-password/reset-password.component').then(m => m.ResetPasswordComponent),
  },

  // ── Protected routes (inside AppShell) ───────────────────────────
  {
    path: '',
    loadComponent: () => import('./core/layouts/shell/shell.component').then(m => m.ShellComponent),
    canActivate: [authGuard],
    children: [
      { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
      {
        path: 'dashboard',
        loadComponent: () => import('./views/dashboard/dashboard.component').then(m => m.DashboardComponent),
      },
      {
        path: 'files',
        loadComponent: () => import('./views/files/files.component').then(m => m.FilesComponent),
        canActivate: [roleGuard(['SysAdmin', 'Admin', 'Manager', 'User'])],
      },
      {
        path: 'admin',
        loadComponent: () => import('./views/admin/admin.component').then(m => m.AdminComponent),
        canActivate: [roleGuard(['SysAdmin', 'Admin'])],
      },
    ],
  },

  // ── Fallback ──────────────────────────────────────────────────────
  {
    path: '**',
    loadComponent: () => import('./views/not-found/not-found.component').then(m => m.NotFoundComponent),
  },
];

