namespace EnterpriseApp.Core.Service_Interfaces;

/// <summary>
/// Sends transactional emails from the application.
///
/// Three sending modes:
///   1. SendEmailAsync          â€” raw send, maximum flexibility for future use cases
///   2. SendXxxEmailAsync       â€” hardcoded system emails (password reset, welcome, invite)
///                                compiled into the app, always available, rendered with Handlebars
///   3. SendFromUserTemplateAsync â€” user-created templates stored in DB (EmailTemplates table),
///                                  rendered with Handlebars, managed via admin panel
///
/// PROVIDER SWAPPING (zero controller code changes):
///   Dev:         MailKitEmailService â†’ MailHog (catches all mail locally)
///   Production:  MailKitEmailService â†’ Gmail SMTP / Outlook SMTP / SendGrid SMTP
///   Future:      GmailOAuthEmailService â†’ sends FROM user's own Gmail inbox (OAuth2 per user)
///   Future:      GraphEmailService    â†’ sends FROM user's own Outlook inbox (Microsoft Graph API)
///
/// The interface is registered in DI â€” controllers only ever see IEmailService.
/// Swapping providers is a one-line DI registration change.
/// </summary>
public interface IEmailService
{
    /// <summary>Raw send â€” use when no template applies.</summary>
    Task SendEmailAsync(string toEmail, string toName, string subject, string htmlBody, string? plainTextBody = null);

    /// <summary>System email: password reset link. Always uses hardcoded template.</summary>
    Task SendPasswordResetEmailAsync(string toEmail, string firstName, string resetToken);

    /// <summary>System email: welcome message sent on first login / registration.</summary>
    Task SendWelcomeEmailAsync(string toEmail, string firstName);

    /// <summary>System email: sends an invite link to a new user.</summary>
    Task SendInviteEmailAsync(string toEmail, string inviteToken, string invitedByName);

    /// <summary>
    /// Renders a user-created template from the EmailTemplates DB table and sends it.
    /// templateSlug identifies the template (e.g. "monthly-report", "project-update").
    /// variables is an anonymous object whose properties map to {{variableName}} in the template.
    /// </summary>
    Task SendFromUserTemplateAsync(string toEmail, string toName, string templateSlug, object variables);
}
