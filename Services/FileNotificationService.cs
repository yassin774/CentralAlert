using MiniAlertBot.Models;

namespace MiniAlertBot.Services;

public sealed class FileNotificationService : INotificationService
{
    public async Task SendAsync(
        AlertMessage alert,
        CancellationToken cancellationToken)
    {
        var line =
            $"{DateTimeOffset.Now:O} | " +
            $"Source={alert.Source} | " +
            $"Serveur={alert.Server} | " +
            $"Métrique={alert.Metric} | " +
            $"Valeur={alert.Value} | " +
            $"Sévérité={alert.Severity} | " +
            $"Destinataire={alert.RecipientId} | " +
            $"Message={alert.Message}";

        var path = Path.Combine(
            AppContext.BaseDirectory,
            "notifications.txt");

        await File.AppendAllTextAsync(
            path,
            line + Environment.NewLine,
            cancellationToken);
    }
}
