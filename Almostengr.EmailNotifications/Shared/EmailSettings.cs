namespace Almostengr.EmailNotifications.Shared;

public class EmailSettings
{
    public string Hostname { get; init; } = string.Empty;
    public string UserName { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public int ImapPortNumber { get; init; } = 993;
    public int SmtpPortNumber { get; init; } = 25;
    public bool UseSsl { get; init; } = true;
}
