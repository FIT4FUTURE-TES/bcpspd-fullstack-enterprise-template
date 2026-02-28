// cypress/support/commands.ts
// Add custom Cypress commands here. Each command is available as cy.<command>().

/// <reference types="cypress" />

/**
 * Login via the UI and wait for redirect to the dashboard.
 * Usage: cy.login('admin@ENTERPRISEAPP.local', 'Admin@123')
 */
Cypress.Commands.add('login', (email: string, password: string) => {
  cy.visit('/login');
  cy.get('[data-cy="email"]').type(email);
  cy.get('[data-cy="password"]').type(password);
  cy.get('[data-cy="login-btn"]').click();
  cy.url().should('not.include', '/login');
});

/**
 * Login directly via the API (faster than UI login â€” skips Angular rendering).
 * Stores the JWT in localStorage so the Angular auth guard passes.
 * Usage: cy.apiLogin('admin@ENTERPRISEAPP.local', 'Admin@123')
 */
Cypress.Commands.add('apiLogin', (email: string, password: string) => {
  cy.request('POST', `${Cypress.env('apiUrl') || 'http://localhost/api'}/auth/login`, {
    email,
    password,
  }).then(({ body }) => {
    window.localStorage.setItem('accessToken', body.accessToken);
    window.localStorage.setItem('refreshToken', body.refreshToken);
  });
});

// Extend the Cypress namespace so TypeScript knows about these commands
declare global {
  namespace Cypress {
    interface Chainable {
      login(email: string, password: string): Chainable<void>;
      apiLogin(email: string, password: string): Chainable<void>;
    }
  }
}
