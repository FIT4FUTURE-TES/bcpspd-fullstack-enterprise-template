using EnterpriseApp.Core.Entities;
using EnterpriseApp.Core.Service_Interfaces;
using EnterpriseApp.Core.Settings;
using EnterpriseApp.Infrastructure.Data;
using HandlebarsDotNet;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;

namespace EnterpriseApp.Infrastructure.Services;

/// <summary>
/// Sends email via SMTP using MailKit.
///
/// Works with any SMTP server â€” just change EmailSettings in appsettings.json:
///   Dev:       MailHog  (Host=mailhog, Port=1025, no auth, no SSL)
///   Gmail:     smtp.gmail.com:587, StartTLS, app-password auth
///   Outlook:   smtp.office365.com:587, StartTLS, username+password auth
///   SendGrid:  smtp.sendgrid.net:587, StartTLS, apikey auth
///
/// FUTURE: To let users send FROM their own Gmail/Outlook inbox, implement a
/// separate GmailOAuthEmailService / GraphEmailService. Register it alongside
/// this one and inject by key. This service (system email) remains unchanged.
/// </summary>
public class MailKitEmailService : IEmailService
{
    private readonly EmailSettings _settings;
    private readonly ApplicationDbContext _db;
    private readonly ILogger<MailKitEmailService> _logger;

    // Hardcoded system email templates â€” compiled Handlebars functions, created once at startup
    private static readonly HandlebarsTemplate<object, object> _passwordResetTemplate;
    private static readonly HandlebarsTemplate<object, object> _welcomeTemplate;
    private static readonly HandlebarsTemplate<object, object> _inviteTemplate;

    static MailKitEmailService()
    {
        _passwordResetTemplate = Handlebars.Compile(PasswordResetHtml);
        _welcomeTemplate       = Handlebars.Compile(WelcomeHtml);
        _inviteTemplate        = Handlebars.Compile(InviteHtml);
    }

    public MailKitEmailService(
        IOptions<EmailSettings> settings,
        ApplicationDbContext db,
        ILogger<MailKitEmailService> logger)
    {
        _settings = settings.Value;
        _db       = db;
        _logger   = logger;
    }

    // -------------------------------------------------------------------------
    // Public interface methods
    // -------------------------------------------------------------------------

    public async Task SendEmailAsync(
        string toEmail, string toName, string subject, string htmlBody, string? plainTextBody = null)
    {
        var message = BuildMessage(toEmail, toName, subject, htmlBody, plainTextBody);
        await SendAsync(message, toEmail);
    }

    public async Task SendPasswordResetEmailAsync(string toEmail, string firstName, string resetToken)
    {
        var resetUrl = $"{_settings.AppBaseUrl}/auth/reset-password?token={Uri.EscapeDataString(resetToken)}";
        var html     = _passwordResetTemplate(new { firstName, resetUrl, appName = _settings.FromName });

        var message = BuildMessage(toEmail, firstName, "Password Reset Request", html);
        await SendAsync(message, toEmail);
    }

    public async Task SendWelcomeEmailAsync(string toEmail, string firstName)
    {
        var loginUrl = $"{_settings.AppBaseUrl}/auth/login";
        var html     = _welcomeTemplate(new { firstName, loginUrl, appName = _settings.FromName });

        var message = BuildMessage(toEmail, firstName, $"Welcome to {_settings.FromName}", html);
        await SendAsync(message, toEmail);
    }

    public async Task SendInviteEmailAsync(string toEmail, string inviteToken, string invitedByName)
    {
        var inviteUrl = $"{_settings.AppBaseUrl}/auth/register?token={Uri.EscapeDataString(inviteToken)}&email={Uri.EscapeDataString(toEmail)}";
        var html      = _inviteTemplate(new { inviteUrl, invitedByName, appName = _settings.FromName });

        var message = BuildMessage(toEmail, toEmail, $"You've been invited to {_settings.FromName}", html);
        await SendAsync(message, toEmail);
    }

    public async Task SendFromUserTemplateAsync(string toEmail, string toName, string templateSlug, object variables)
    {
        var template = await _db.Set<EmailTemplate>()
            .FirstOrDefaultAsync(t => t.Slug == templateSlug && t.IsActive);

        if (template is null)
        {
            _logger.LogWarning("Email template '{Slug}' not found or inactive â€” email not sent", templateSlug);
            return;
        }

        // Compile and render subject + body with provided variables
        var subjectFn = Handlebars.Compile(template.SubjectTemplate);
        var bodyFn    = Handlebars.Compile(template.HtmlBodyTemplate);

        var subject = subjectFn(variables);
        var html    = bodyFn(variables);

        string? plainText = null;
        if (!string.IsNullOrEmpty(template.PlainTextTemplate))
        {
            var plainFn = Handlebars.Compile(template.PlainTextTemplate);
            plainText   = plainFn(variables);
        }

        var message = BuildMessage(toEmail, toName, subject, html, plainText);
        await SendAsync(message, toEmail);
    }

    // -------------------------------------------------------------------------
    // Private helpers
    // -------------------------------------------------------------------------

    private MimeMessage BuildMessage(
        string toEmail, string toName, string subject, string htmlBody, string? plainTextBody = null)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_settings.FromName, _settings.FromAddress));
        message.To.Add(new MailboxAddress(toName, toEmail));
        message.Subject = subject;

        var builder = new BodyBuilder { HtmlBody = htmlBody };
        if (!string.IsNullOrEmpty(plainTextBody))
            builder.TextBody = plainTextBody;

        message.Body = builder.ToMessageBody();
        return message;
    }

    private async Task SendAsync(MimeMessage message, string toEmail)
    {
        try
        {
            using var client = new SmtpClient();

            var secureOption = _settings.UseSsl
                ? SecureSocketOptions.StartTls
                : SecureSocketOptions.None;

            await client.ConnectAsync(_settings.Host, _settings.Port, secureOption);

            if (!string.IsNullOrEmpty(_settings.Username))
                await client.AuthenticateAsync(_settings.Username, _settings.Password);

            await client.SendAsync(message);
            await client.DisconnectAsync(quit: true);

            _logger.LogInformation("Email '{Subject}' sent to {Email}", message.Subject, toEmail);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send email '{Subject}' to {Email}", message.Subject, toEmail);
            throw;
        }
    }

    // -------------------------------------------------------------------------
    // Hardcoded HTML templates (Handlebars syntax)
    // Variables: {{firstName}}, {{resetUrl}}, {{loginUrl}}, {{inviteUrl}}, {{appName}}, {{invitedByName}}
    // -------------------------------------------------------------------------

    private const string BaseStyle = """
        font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; color: #333;
        """;

    private const string ButtonStyle = """
        background-color: #1a73e8; color: #ffffff; padding: 14px 28px;
        text-decoration: none; border-radius: 6px; display: inline-block;
        font-size: 16px; font-weight: bold; margin: 20px 0;
        """;

    private const string PasswordResetHtml = """
        <!DOCTYPE html><html><body style="{{baseStyle}}">
          <h2>Password Reset Request</h2>
          <p>Hi {{firstName}},</p>
          <p>We received a request to reset the password for your {{appName}} account.</p>
          <p>Click the button below to reset your password. This link expires in <strong>1 hour</strong>.</p>
          <p><a href="{{resetUrl}}" style="background-color:#1a73e8;color:#fff;padding:14px 28px;text-decoration:none;border-radius:6px;display:inline-block;font-size:16px;font-weight:bold;margin:20px 0;">Reset My Password</a></p>
          <p style="color:#666;font-size:0.9em;">If the button doesn't work, paste this link into your browser:<br><a href="{{resetUrl}}">{{resetUrl}}</a></p>
          <hr style="border:none;border-top:1px solid #eee;margin:20px 0;">
          <p style="color:#999;font-size:0.8em;">If you did not request a password reset, please ignore this email. Your password will not change.</p>
        </body></html>
        """;

    private const string WelcomeHtml = """
        <!DOCTYPE html><html><body style="font-family:Arial,sans-serif;max-width:600px;margin:0 auto;padding:20px;color:#333;">
          <h2>Welcome to {{appName}}!</h2>
          <p>Hi {{firstName}},</p>
          <p>Your account has been set up. You can now log in and get started.</p>
          <p><a href="{{loginUrl}}" style="background-color:#1a73e8;color:#fff;padding:14px 28px;text-decoration:none;border-radius:6px;display:inline-block;font-size:16px;font-weight:bold;margin:20px 0;">Log In Now</a></p>
          <hr style="border:none;border-top:1px solid #eee;margin:20px 0;">
          <p style="color:#999;font-size:0.8em;">If you did not expect this email, please contact your administrator.</p>
        </body></html>
        """;

    private const string InviteHtml = """
        <!DOCTYPE html><html><body style="font-family:Arial,sans-serif;max-width:600px;margin:0 auto;padding:20px;color:#333;">
          <h2>You've been invited to {{appName}}</h2>
          <p>{{invitedByName}} has invited you to join <strong>{{appName}}</strong>.</p>
          <p>Click the button below to create your account. This invitation expires in <strong>48 hours</strong>.</p>
          <p><a href="{{inviteUrl}}" style="background-color:#1a73e8;color:#fff;padding:14px 28px;text-decoration:none;border-radius:6px;display:inline-block;font-size:16px;font-weight:bold;margin:20px 0;">Accept Invitation</a></p>
          <p style="color:#666;font-size:0.9em;">If the button doesn't work, paste this link into your browser:<br><a href="{{inviteUrl}}">{{inviteUrl}}</a></p>
          <hr style="border:none;border-top:1px solid #eee;margin:20px 0;">
          <p style="color:#999;font-size:0.8em;">If you were not expecting this invitation, you can safely ignore this email.</p>
        </body></html>
        """;
}
