using MiniAlertBot.Models;

namespace MiniAlertBot.Services;

public sealed class ConsoleNotificationService : INotificationService
{
    public async Task SendAsync(AlertMessage alert, CancellationToken cancellationToken = default)
    {
        // Simulation d'une opération réseau asynchrone.
        await Task.Delay(300, cancellationToken);
        Console.WriteLine("================================");
        Console.WriteLine("         NOUVELLE ALERTE");
        Console.WriteLine("================================");
        Console.WriteLine($"Source       : {alert.Source}");
        Console.WriteLine($"Serveur      : {alert.Server}");
        Console.WriteLine($"Métrique     : {alert.Metric}");
        Console.WriteLine($"Valeur       : {alert.Value} %");
        Console.WriteLine($"Priorité     : {alert.Severity}");
        Console.WriteLine($"Destinataire : {alert.RecipientId}");
        Console.WriteLine($"Message      : {alert.Message}");
        Console.WriteLine("================================");
    }
}
