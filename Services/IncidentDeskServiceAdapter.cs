using MiniAlertBot.Models;

namespace MiniAlertBot.Services;

public sealed class IncidentDeskServiceAdapter : INotificationService
{
    public async Task SendAsync(
        AlertMessage alert,
        CancellationToken cancellationToken)
    {
       IncidentDeskService Incident= new IncidentDeskService();
       await Incident.CreateIncidentAsync(
            alert.Server,
            alert.Message,
            alert.Severity);

        await Task.Delay(300, cancellationToken);
    }
}
