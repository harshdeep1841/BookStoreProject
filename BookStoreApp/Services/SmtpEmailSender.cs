
using System.Net;
using System.Net.Mail;
using BusinessLayer.Interfaces;

namespace BookStoreApp.Services;

public class SmtpEmailSender : IEmailSender
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<SmtpEmailSender> _logger;

    public SmtpEmailSender(
        IConfiguration configuration,
        ILogger<SmtpEmailSender> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SendPasswordResetEmailAsync(
        string email,
        string resetToken)
    {
        var host = _configuration["Email:SmtpHost"]
            ?? throw new InvalidOperationException("SMTP host missing.");

        var port = int.Parse(
            _configuration["Email:SmtpPort"] ?? "587");

        var username = _configuration["Email:Username"]
            ?? throw new InvalidOperationException("SMTP username missing.");

        var password = _configuration["Email:Password"]
            ?? throw new InvalidOperationException("SMTP password missing.");

        var from = _configuration["Email:From"]
            ?? username;

        var safeToken = WebUtility.HtmlEncode(resetToken);

        using var message = new MailMessage(from, email)
        {
            Subject = "BookStore - Password Reset",
            IsBodyHtml = true,
            Body = $"""
                <h2>BookStore Password Reset</h2>

                <p>We received a request to reset your password.</p>

                <p>Copy the following reset token and paste it into
                the Swagger reset-password endpoint:</p>

                <p style="font-weight:bold; word-break:break-all;">
                    {safeToken}
                </p>

                <p>This token expires in 15 minutes.</p>

                <p>The token can only be used once.</p>

                <p>If you did not request this, you can ignore this email.</p>
                """
        };

        using var client = new SmtpClient(host, port)
        {
            Credentials = new NetworkCredential(username, password),
            EnableSsl = true
        };

        try
        {
            await client.SendMailAsync(message);

            _logger.LogInformation(
                "Password reset email sent successfully to {Email}.",
                email);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to send password reset email to {Email}.",
                email);

            throw;
        }
    }
}
