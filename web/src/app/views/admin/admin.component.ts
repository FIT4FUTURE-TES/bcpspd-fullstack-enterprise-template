import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AdminService, AdminUser } from '../../core/services/admin.service';
import { ToastService } from '../../shared/services/toast.service';
import { PaginationComponent } from '../../shared/components/pagination/pagination.component';
import { EmptyStateComponent } from '../../shared/components/empty-state/empty-state.component';
import { ConfirmDialogComponent } from '../../shared/components/confirm-dialog/confirm-dialog.component';

@Component({
  selector: 'app-admin',
  standalone: true,
  imports: [CommonModule, FormsModule, PaginationComponent, EmptyStateComponent, ConfirmDialogComponent],
  templateUrl: './admin.component.html',
  styleUrl: './admin.component.css',
})
export class AdminComponent implements OnInit {
  private adminService = inject(AdminService);
  private toast        = inject(ToastService);

  readonly ROLES = ['SysAdmin', 'Admin', 'Manager', 'User', 'ReadOnly'];

  activeTab = signal<'users' | 'invite'>('users');

  users         = signal<AdminUser[]>([]);
  totalUsers    = signal(0);
  page          = signal(1);
  readonly pageSize = 20;
  isLoading     = signal(false);
  listError     = signal<string | null>(null);
  pendingAction = signal<string | null>(null);

  // Confirm dialog state
  confirmPending = signal<{ user: AdminUser; action: 'deactivate' } | null>(null);

  inviteEmail   = '';
  inviteRole    = 'User';
  inviteLoading = signal(false);
  inviteLink    = signal<string | null>(null);
  inviteError   = signal<string | null>(null);
  linkCopied    = signal(false);

  readonly totalPages = computed(() => Math.ceil(this.totalUsers() / this.pageSize));

  ngOnInit(): void { this.loadUsers(); }

  loadUsers(): void {
    this.isLoading.set(true);
    this.listError.set(null);
    this.adminService.getUsers(this.page(), this.pageSize).subscribe({
      next: res => { this.users.set(res.users); this.totalUsers.set(res.total); this.isLoading.set(false); },
      error: () => { this.listError.set('Failed to load users.'); this.isLoading.set(false); }
    });
  }

  requestToggleStatus(user: AdminUser): void {
    if (user.isActive) {
      this.confirmPending.set({ user, action: 'deactivate' });
    } else {
      this.setStatus(user, true);
    }
  }

  onConfirmDeactivate(): void {
    const pending = this.confirmPending();
    if (!pending) return;
    this.confirmPending.set(null);
    this.setStatus(pending.user, false);
  }

  private setStatus(user: AdminUser, isActive: boolean): void {
    this.pendingAction.set(user.id + '-status');
    this.adminService.setUserStatus(user.id, isActive).subscribe({
      next: () => {
        this.toast.success(`${user.firstName} ${user.lastName} ${isActive ? 'activated' : 'deactivated'}.`);
        this.loadUsers(); this.pendingAction.set(null);
      },
      error: () => { this.toast.error('Failed to update status.'); this.pendingAction.set(null); }
    });
  }

  changeRole(user: AdminUser, event: Event): void {
    const role = (event.target as HTMLSelectElement).value;
    if (role === user.role) return;
    this.pendingAction.set(user.id + '-role');
    this.adminService.setUserRole(user.id, role).subscribe({
      next: () => {
        this.toast.success(`${user.firstName} ${user.lastName} role changed to ${role}.`);
        this.loadUsers(); this.pendingAction.set(null);
      },
      error: () => { this.toast.error('Failed to change role.'); this.pendingAction.set(null); }
    });
  }

  unlock(user: AdminUser): void {
    this.pendingAction.set(user.id + '-unlock');
    this.adminService.unlockUser(user.id).subscribe({
      next: () => {
        this.toast.success(`${user.email} unlocked.`);
        this.loadUsers(); this.pendingAction.set(null);
      },
      error: () => { this.toast.error('Failed to unlock account.'); this.pendingAction.set(null); }
    });
  }

  prevPage(): void { if (this.page() > 1) { this.page.update(p => p - 1); this.loadUsers(); } }
  nextPage(): void { if (this.page() < this.totalPages()) { this.page.update(p => p + 1); this.loadUsers(); } }

  sendInvite(): void {
    if (!this.inviteEmail) return;
    this.inviteLoading.set(true);
    this.inviteLink.set(null);
    this.inviteError.set(null);
    this.linkCopied.set(false);
    this.adminService.createInvite(this.inviteEmail, this.inviteRole).subscribe({
      next: res => {
        const link = `${window.location.origin}/register?token=${res.token}&email=${encodeURIComponent(res.email)}`;
        this.inviteLink.set(link);
        this.inviteEmail = '';
        this.inviteLoading.set(false);
        this.toast.success('Invite link generated.');
      },
      error: () => { this.inviteError.set('Failed to generate invite.'); this.inviteLoading.set(false); }
    });
  }

  copyLink(): void {
    const link = this.inviteLink();
    if (!link) return;
    navigator.clipboard.writeText(link).then(() => {
      this.linkCopied.set(true);
      this.toast.success('Link copied to clipboard.');
      setTimeout(() => this.linkCopied.set(false), 2000);
    });
  }
}
