using Microsoft.Bot.Builder;
using MiniAlertBot.Models;

namespace MiniAlertBot.Services;

public sealed class TeamsNotificationService : INotificationService
{
    private readonly ConversationStore _conversations;
    private readonly BotAdapter _adapter;
    private readonly IConfiguration _configuration;

    // BotAdapter (et non IBotFrameworkHttpAdapter) : c'est lui qui expose ContinueConversationAsync.
    public TeamsNotificationService(ConversationStore conversations,
        BotAdapter adapter, IConfiguration configuration)
    {
        _conversations = conversations;
        _adapter = adapter;
        _configuration = configuration;
    }

    public async Task SendAsync(AlertMessage alert, CancellationToken cancellationToken)
    {
        if (!_conversations.TryGet(alert.RecipientId, out var reference))
            throw new KeyNotFoundException(
                $"Aucune conversation Teams enregistrée pour : {alert.RecipientId}");

        // Vide en local avec le Bot Framework Emulator (authentification désactivée),
        // renseigné avec l'App ID Azure en production.
        var appId = _configuration["MicrosoftAppId"] ?? string.Empty;

        await _adapter.ContinueConversationAsync(
            appId,
            reference,
            async (turnContext, ct) =>
            {
                var message = $"[{alert.Severity}] {alert.Source}\n" +
                    $"Serveur : {alert.Server}\n" +
                    $"Métrique : {alert.Metric} ({alert.Value} %)\n" +
                    alert.Message;
                await turnContext.SendActivityAsync(MessageFactory.Text(message), ct);
            },
            cancellationToken);
    }
}
