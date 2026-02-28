namespace EnterpriseApp.Core.Settings;

/// <summary>
/// SMTP configuration for outgoing email.
/// Bound from appsettings.json "Email" section.
///
/// Dev:        Host=mailhog, Port=1025, UseSsl=false â€” all mail caught by MailHog, none delivered
/// Gmail:      Host=smtp.gmail.com, Port=587, UseSsl=true, Username=you@gmail.com, Password=app-password
/// Outlook:    Host=smtp.office365.com, Port=587, UseSsl=true, Username=you@outlook.com, Password=app-password
/// SendGrid:   Host=smtp.sendgrid.net, Port=587, UseSsl=true, Username=apikey, Password=SG.xxxx
///
/// GROWTH NOTE: When a user wants to send FROM their own Gmail/Outlook account (not the system),
/// that requires OAuth2 per-user authorisation â€” a different implementation class, same interface.
/// </summary>
public class EmailSettings
{
    public string Host        { get; set; } = "mailhog";
    public int    Port        { get; set; } = 1025;
    public bool   UseSsl      { get; set; } = false;
    public string FromAddress { get; set; } = "noreply@ENTERPRISEAPP.local";
    public string FromName    { get; set; } = "ENTERPRISEAPP System";
    public string? Username   { get; set; }
    public string? Password   { get; set; }

    /// <summary>
    /// Base URL of the frontend â€” used to build clickable links in emails.
    /// e.g. https://app.ENTERPRISEAPP.co.za
    /// </summary>
    public string AppBaseUrl  { get; set; } = "http://localhost:4200";
}
