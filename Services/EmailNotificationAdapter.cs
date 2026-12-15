using MiniAlertBot.Models;
using Asplenz.EmailService;

namespace MiniAlertBot.Services;

public class EmailNotificationAdapter : INotificationService
{
    private readonly EmailService _emailService;

    public EmailNotificationAdapter(EmailService emailService)
    {
        _emailService = emailService;
    }

    public Task SendAsync(AlertMessage alert,
                          CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return _emailService.SendEmailAsync(
            "yassin.moali@gmail.com",
            "Alerte infrastructure",
            alert.Message);
    }
}
