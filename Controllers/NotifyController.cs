using Microsoft.AspNetCore.Mvc;
using MiniAlertBot.Models;
using MiniAlertBot.Services;

namespace MiniAlertBot.Controllers;

[ApiController]
[Route("api/notify")]
public class NotifyController : ControllerBase
{
    private readonly IEnumerable<INotificationService> _services;

    public NotifyController(
        IEnumerable<INotificationService> services)
    {
        _services = services;
    }

    [HttpPost]
    public async Task<IActionResult> Notify(
        [FromBody] AlertMessage alert,
        CancellationToken cancellationToken)
    {
        foreach (var service in _services)
        {
            await service.SendAsync(alert, cancellationToken);
        }

        return Ok();
    }
}