using Microsoft.Bot.Builder;
using Microsoft.Bot.Schema;
using MiniAlertBot.Models;
using MiniAlertBot.Services;

namespace MiniAlertBot.Bots;

public sealed class TeamsBot : ActivityHandler
{
    private readonly ConversationStore _conversations;
    private readonly RecipientStore _recipients;

    public TeamsBot(ConversationStore conversations, RecipientStore recipients)
    {
        _conversations = conversations;
        _recipients = recipients;
    }

    protected override async Task OnMessageActivityAsync(
        ITurnContext<IMessageActivity> turnContext, CancellationToken cancellationToken)
    {
        Register(turnContext);
        await base.OnMessageActivityAsync(turnContext, cancellationToken);
    }

    protected override async Task OnConversationUpdateActivityAsync(
        ITurnContext<IConversationUpdateActivity> turnContext, CancellationToken cancellationToken)
    {
        // L'installation du bot dans Teams peut déclencher cet événement.
        Register(turnContext);
        await base.OnConversationUpdateActivityAsync(turnContext, cancellationToken);
    }

    private void Register(ITurnContext turnContext)
    {
        var activity = turnContext.Activity;
        var recipientId = activity.From?.Id;
        if (string.IsNullOrWhiteSpace(recipientId) ||
            recipientId == activity.Recipient?.Id ||
            activity.Conversation?.ConversationType == "channel")
            return;

        _conversations.Save(recipientId, activity.GetConversationReference());
        _recipients.Add(new Recipient
        {
            Id = recipientId,
            Name = activity.From?.Name ?? recipientId,
            Channel = "teams"
        });
    }
}
