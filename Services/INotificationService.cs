using MiniAlertBot.Models;

public interface INotificationService
{
     Task SendAsync(
        AlertMessage alert,
        CancellationToken cancellationToken);

}