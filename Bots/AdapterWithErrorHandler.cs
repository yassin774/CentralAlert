using Microsoft.Bot.Builder;
using Microsoft.Bot.Builder.Integration.AspNet.Core;
using Microsoft.Bot.Connector.Authentication;

namespace MiniAlertBot.Bots;

// CloudAdapter lit MicrosoftAppType / AppId / Password / TenantId depuis la configuration.
// Il gère donc les bots SingleTenant (obligatoires depuis juillet 2025) et,
// si l'AppId est vide, désactive l'authentification pour les tests avec le Bot Framework Emulator.
public sealed class AdapterWithErrorHandler : CloudAdapter
{
    public AdapterWithErrorHandler(BotFrameworkAuthentication auth, ILogger<IBotFrameworkHttpAdapter> logger)
        : base(auth, logger)
    {
        OnTurnError = async (context, exception) =>
        {
            logger.LogError(exception, "Erreur pendant le traitement du bot Teams");
            await context.SendActivityAsync("Une erreur est survenue.");
        };
    }
}
