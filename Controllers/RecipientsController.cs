using Microsoft.AspNetCore.Mvc;
using MiniAlertBot.Models;
using MiniAlertBot.Services;

namespace MiniAlertBot.Controllers;

[ApiController]
[Route("api/recipients")]
public sealed class RecipientsController : ControllerBase
{
    private readonly RecipientStore _store;

    public RecipientsController(RecipientStore store) => _store = store;

    [HttpGet]
    public ActionResult<IReadOnlyCollection<Recipient>> GetAll() => Ok(_store.GetAll());

    [HttpPost]
    public IActionResult Add([FromBody] Recipient recipient)
    {
        if (!_store.Add(recipient))
            return Conflict(new { error = $"Identifiant déjà utilisé : {recipient.Id}" });

        return StatusCode(StatusCodes.Status201Created, recipient);
    }
}
