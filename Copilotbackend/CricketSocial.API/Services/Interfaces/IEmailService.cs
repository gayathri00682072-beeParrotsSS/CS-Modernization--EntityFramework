namespace CricketSocial.API.Services.Interfaces;

public interface IEmailService
{
    Task<bool> SendInvitationEmailAsync(string toEmail, string boardName, string inviterName, string invitationToken, string? message = null);
    Task<bool> SendWelcomeEmailAsync(string toEmail, string userName);
    Task<bool> SendPasswordResetEmailAsync(string toEmail, string resetCode);
}
