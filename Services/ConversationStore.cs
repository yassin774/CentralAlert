using System.Collections.Concurrent;
using Microsoft.Bot.Schema;

namespace MiniAlertBot.Services;

// Une seule instance partagée entre TeamsBot et TeamsNotificationService.
public sealed class ConversationStore
{
    private readonly ConcurrentDictionary<string, ConversationReference> _conversations =
        new(StringComparer.OrdinalIgnoreCase);

    public void Save(string recipientId, ConversationReference reference) =>
        _conversations[recipientId] = reference;

    public bool TryGet(string recipientId, out ConversationReference reference) =>
        _conversations.TryGetValue(recipientId, out reference!);
}
