/// <reference types="cypress" />

/**
 * Auth Guard E2E tests.
 *
 * Verifies that protected routes redirect unauthenticated users to /login
 * and that logging out clears the session.
 */
describe('Auth Guard', () => {
  it('redirects to /login when accessing a protected route without a token', () => {
    // Clear any existing session
    cy.clearLocalStorage();

    cy.visit('/dashboard');
    cy.url().should('include', '/login');
  });

  it('allows access to protected route after login', () => {
    cy.apiLogin('admin@ENTERPRISEAPP.local', 'Admin@123');
    cy.visit('/dashboard');
    cy.url().should('include', '/dashboard');
  });

  it('redirects to /login after logout', () => {
    cy.apiLogin('admin@ENTERPRISEAPP.local', 'Admin@123');
    cy.visit('/dashboard');

    // Click the logout button â€” update the selector to match your UI
    cy.get('[data-cy="logout-btn"]').click();

    cy.url().should('include', '/login');
    // Token should be cleared from storage
    cy.window().its('localStorage').invoke('getItem', 'accessToken').should('be.null');
  });
});
