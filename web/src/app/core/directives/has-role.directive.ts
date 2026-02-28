import { Directive, inject, Input, OnInit, TemplateRef, ViewContainerRef } from '@angular/core';
import { AuthService } from '../services/auth.service';

/**
 * Structural directive for role-based template rendering.
 * Usage: *appHasRole="['Admin', 'SysAdmin']"
 * Renders the host element only when the authenticated user's role is in the allowed list.
 */
@Directive({
  selector: '[appHasRole]',
  standalone: true
})
export class HasRoleDirective implements OnInit {
  private templateRef   = inject(TemplateRef<unknown>);
  private viewContainer = inject(ViewContainerRef);
  private authService   = inject(AuthService);

  @Input() appHasRole: string[] = [];

  ngOnInit(): void {
    const userRole = this.authService.userRole();
    if (userRole && this.appHasRole.includes(userRole)) {
      this.viewContainer.createEmbeddedView(this.templateRef);
    } else {
      this.viewContainer.clear();
    }
  }
}
