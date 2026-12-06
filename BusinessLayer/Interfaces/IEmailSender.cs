namespace BusinessLayer.Interfaces;

public interface IEmailSender
{
    Task SendPasswordResetEmailAsync(
        string email,
        string resetLink);
}