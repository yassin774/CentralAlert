using System.Collections.Concurrent;
using MiniAlertBot.Models;

namespace MiniAlertBot.Services;

public sealed class RecipientStore
{
    private readonly ConcurrentDictionary<string, Recipient> _recipients =
        new(StringComparer.OrdinalIgnoreCase);

    public bool Add(Recipient recipient) => _recipients.TryAdd(recipient.Id, recipient);

    public bool Exists(string id) => _recipients.ContainsKey(id);

    public IReadOnlyCollection<Recipient> GetAll() =>
        _recipients.Values.OrderBy(r => r.Id).ToArray();
}
