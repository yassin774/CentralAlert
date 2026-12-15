using System.Net.Http.Json;
using MiniAlertBot.Models;

public class LogNotificationService : INotificationService
{
    private readonly HttpClient _httpClient;

    public LogNotificationService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task SendAsync(
        AlertMessage alert,
        CancellationToken cancellationToken)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "api/logs",
            new { message = alert.Message },
            cancellationToken);

        response.EnsureSuccessStatusCode();
    }
}