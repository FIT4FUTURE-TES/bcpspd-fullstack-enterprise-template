/// <reference types="cypress" />

/**
 * Login page E2E tests.
 *
 * These tests run against the full Docker stack (Angular + API).
 * The login page must have data-cy attributes on its inputs:
 *   data-cy="email"      â†’ email input
 *   data-cy="password"   â†’ password input
 *   data-cy="login-btn"  â†’ submit button
 *   data-cy="error-msg"  â†’ error message container (shown on failed login)
 */
describe('Login Page', () => {
  beforeEach(() => {
    cy.visit('/login');
  });

  it('shows the login form', () => {
    cy.get('[data-cy="email"]').should('be.visible');
    cy.get('[data-cy="password"]').should('be.visible');
    cy.get('[data-cy="login-btn"]').should('be.visible');
  });

  it('logs in with valid admin credentials and redirects to dashboard', () => {
    cy.get('[data-cy="email"]').type('admin@ENTERPRISEAPP.local');
    cy.get('[data-cy="password"]').type('Admin@123');
    cy.get('[data-cy="login-btn"]').click();

    // Should leave the /login route
    cy.url().should('not.include', '/login');
  });

  it('shows an error message with wrong password', () => {
    cy.get('[data-cy="email"]').type('admin@ENTERPRISEAPP.local');
    cy.get('[data-cy="password"]').type('WrongPassword!');
    cy.get('[data-cy="login-btn"]').click();

    cy.get('[data-cy="error-msg"]').should('be.visible');
    // Should stay on login page
    cy.url().should('include', '/login');
  });

  it('shows an error with an unrecognised email', () => {
    cy.get('[data-cy="email"]').type('nobody@example.com');
    cy.get('[data-cy="password"]').type('Password@123');
    cy.get('[data-cy="login-btn"]').click();

    cy.get('[data-cy="error-msg"]').should('be.visible');
  });

  it('disables the submit button when fields are empty', () => {
    cy.get('[data-cy="login-btn"]').should('be.disabled');
  });
});
