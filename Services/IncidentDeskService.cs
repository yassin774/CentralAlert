using MiniAlertBot.Models;

namespace MiniAlertBot.Services;
public class IncidentDeskService
{
    public Task CreateIncidentAsync(
        string machineName,
        string description,
        string severity)
    {
        Console.WriteLine("=== INCIDENT DESK ===");
        Console.WriteLine($"Machine : {machineName}");
        Console.WriteLine($"Description : {description}");
        Console.WriteLine($"Sévérité : {severity}");

        return Task.CompletedTask;
    }
}