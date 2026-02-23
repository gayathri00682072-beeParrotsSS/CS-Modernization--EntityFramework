using Azure;
using Azure.Communication.Email;
using CricketSocial.API.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace CricketSocial.API.Services.Implementations;

public class EmailService : IEmailService
{
    private readonly EmailClient? _emailClient;
    private readonly string? _senderEmail;
    private readonly bool _isEnabled;
    private readonly ILogger<EmailService> _logger;
    private readonly IConfiguration _config;

    public EmailService(IConfiguration config, ILogger<EmailService> logger)
    {
        _config = config;
        _logger = logger;
        _isEnabled = config.GetValue<bool>("AzureCommunicationServices:Enabled");
        
        if (_isEnabled)
        {
            var connectionString = config["AzureCommunicationServices:ConnectionString"];
            _senderEmail = config["AzureCommunicationServices:SenderEmail"];
            
            if (!string.IsNullOrEmpty(connectionString) && !connectionString.Contains("YOUR_"))
            {
                _emailClient = new EmailClient(connectionString);
                _logger.LogInformation("Azure Communication Services Email initialized successfully");
            }
            else
            {
                _logger.LogWarning("Azure Communication Services not configured. Email sending disabled.");
                _isEnabled = false;
            }
        }
        else
        {
            _logger.LogInformation("Azure Communication Services Email is disabled in configuration");
        }
    }

    public async Task<bool> SendInvitationEmailAsync(string toEmail, string boardName, string inviterName, string invitationToken, string? message = null)
    {
        if (!_isEnabled || _emailClient == null)
        {
            _logger.LogWarning("Email not sent - Azure Communication Services is not enabled. Invitation link: https://localhost:5174/invitations/{Token}", invitationToken);
            Console.WriteLine($"╔════════════════════════════════════════════════════════════════");
            Console.WriteLine($"║ 📧 INVITATION EMAIL (Email Service Disabled)");
            Console.WriteLine($"╠════════════════════════════════════════════════════════════════");
            Console.WriteLine($"║ To: {toEmail}");
            Console.WriteLine($"║ Board: {boardName}");
            Console.WriteLine($"║ Invited By: {inviterName}");
            Console.WriteLine($"║ Message: {message ?? "(none)"}");
            Console.WriteLine($"╠════════════════════════════════════════════════════════════════");
            Console.WriteLine($"║ 🔗 Invitation Link:");
            Console.WriteLine($"║ http://localhost:5174/invitations/{invitationToken}");
            Console.WriteLine($"╚════════════════════════════════════════════════════════════════");
            return false; // Email not actually sent
        }

        try
        {
            var frontendUrl = _config["FrontendUrl"] ?? "http://localhost:5174";
            var invitationLink = $"{frontendUrl}/invitations/{invitationToken}";

            var subject = $"You're invited to join {boardName} on CricketSocial!";
            var htmlContent = GenerateInvitationEmailHtml(boardName, inviterName, invitationLink, message);

            var emailMessage = new EmailMessage(
                senderAddress: _senderEmail!,
                content: new EmailContent(subject)
                {
                    Html = htmlContent
                },
                recipients: new EmailRecipients(new List<EmailAddress> { new EmailAddress(toEmail) })
            );

            var emailSendOperation = await _emailClient.SendAsync(
                WaitUntil.Completed,
                emailMessage
            );

            _logger.LogInformation("Invitation email sent successfully to {Email} for board {BoardName}", toEmail, boardName);
            Console.WriteLine($"✅ Invitation email sent to {toEmail} | Board: {boardName}");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send invitation email to {Email}", toEmail);
            Console.WriteLine($"❌ Failed to send email to {toEmail}: {ex.Message}");
            
            // Fallback: Log the invitation link
            Console.WriteLine($"🔗 Invitation link (email failed): http://localhost:5174/invitations/{invitationToken}");
            return false;
        }
    }

    public async Task<bool> SendWelcomeEmailAsync(string toEmail, string userName)
    {
        if (!_isEnabled || _emailClient == null)
        {
            _logger.LogWarning("Welcome email not sent - service disabled");
            return false;
        }

        try
        {
            var subject = "Welcome to CricketSocial!";
            var htmlContent = GenerateWelcomeEmailHtml(userName);

            var emailMessage = new EmailMessage(
                senderAddress: _senderEmail!,
                content: new EmailContent(subject) { Html = htmlContent },
                recipients: new EmailRecipients(new List<EmailAddress> { new EmailAddress(toEmail) })
            );

            await _emailClient.SendAsync(WaitUntil.Completed, emailMessage);
            _logger.LogInformation("Welcome email sent to {Email}", toEmail);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send welcome email to {Email}", toEmail);
            return false;
        }
    }

    public async Task<bool> SendPasswordResetEmailAsync(string toEmail, string resetCode)
    {
        if (!_isEnabled || _emailClient == null)
        {
            _logger.LogWarning("Password reset email not sent - service disabled. Reset code: {ResetCode}", resetCode);
            Console.WriteLine($"🔑 Password Reset Code for {toEmail}: {resetCode}");
            return false;
        }

        try
        {
            var subject = "Reset Your CricketSocial Password";
            var htmlContent = GeneratePasswordResetEmailHtml(resetCode);

            var emailMessage = new EmailMessage(
                senderAddress: _senderEmail!,
                content: new EmailContent(subject) { Html = htmlContent },
                recipients: new EmailRecipients(new List<EmailAddress> { new EmailAddress(toEmail) })
            );

            await _emailClient.SendAsync(WaitUntil.Completed, emailMessage);
            _logger.LogInformation("Password reset email sent to {Email}", toEmail);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send password reset email to {Email}", toEmail);
            return false;
        }
    }

    private string GenerateInvitationEmailHtml(string boardName, string inviterName, string invitationLink, string? message)
    {
        return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
</head>
<body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333; max-width: 600px; margin: 0 auto; padding: 20px;'>
    <div style='background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); padding: 30px; text-align: center; border-radius: 10px 10px 0 0;'>
        <h1 style='color: white; margin: 0;'>🏏 CricketSocial</h1>
    </div>
    
    <div style='background: #f9f9f9; padding: 30px; border: 1px solid #ddd; border-top: none; border-radius: 0 0 10px 10px;'>
        <h2 style='color: #667eea; margin-top: 0;'>You've Been Invited!</h2>
        
        <p style='font-size: 16px;'><strong>{inviterName}</strong> has invited you to join the board:</p>
        
        <div style='background: white; padding: 20px; border-left: 4px solid #667eea; margin: 20px 0;'>
            <h3 style='margin: 0; color: #333;'>{boardName}</h3>
        </div>
        
        {(string.IsNullOrEmpty(message) ? "" : $@"
        <div style='background: #fff3cd; padding: 15px; border-left: 4px solid #ffc107; margin: 20px 0;'>
            <p style='margin: 0;'><strong>Message from {inviterName}:</strong></p>
            <p style='margin: 10px 0 0 0;'>{message}</p>
        </div>
        ")}
        
        <p style='font-size: 16px;'>Click the button below to accept the invitation and join the board:</p>
        
        <div style='text-align: center; margin: 30px 0;'>
            <a href='{invitationLink}' 
               style='display: inline-block; padding: 15px 40px; background: #667eea; color: white; text-decoration: none; border-radius: 5px; font-size: 16px; font-weight: bold;'>
                Accept Invitation
            </a>
        </div>
        
        <p style='font-size: 14px; color: #666;'>Or copy and paste this link into your browser:</p>
        <p style='font-size: 12px; color: #999; word-break: break-all; background: white; padding: 10px; border: 1px solid #ddd; border-radius: 5px;'>
            {invitationLink}
        </p>
        
        <p style='font-size: 14px; color: #666; margin-top: 30px;'>This invitation will expire in 7 days.</p>
        
        <hr style='border: none; border-top: 1px solid #ddd; margin: 30px 0;'>
        
        <p style='font-size: 12px; color: #999; text-align: center;'>
            If you didn't expect this invitation, you can safely ignore this email.
        </p>
    </div>
    
    <div style='text-align: center; padding: 20px; color: #999; font-size: 12px;'>
        <p>&copy; 2026 CricketSocial. All rights reserved.</p>
    </div>
</body>
</html>";
    }

    private string GenerateWelcomeEmailHtml(string userName)
    {
        return $@"
<!DOCTYPE html>
<html>
<body style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px;'>
    <h1 style='color: #667eea;'>Welcome to CricketSocial, {userName}!</h1>
    <p>We're excited to have you join our cricket community.</p>
    <p>Start by creating your first board or joining existing ones!</p>
</body>
</html>";
    }

    private string GeneratePasswordResetEmailHtml(string resetCode)
    {
        return $@"
<!DOCTYPE html>
<html>
<body style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px;'>
    <h1 style='color: #667eea;'>Reset Your Password</h1>
    <p>Your password reset code is:</p>
    <div style='background: #f0f0f0; padding: 20px; text-align: center; font-size: 24px; font-weight: bold; letter-spacing: 5px;'>
        {resetCode}
    </div>
    <p>This code will expire in 15 minutes.</p>
</body>
</html>";
    }
}
